using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace stamps
{
    public class DatabaseHelper
    {
        private string connectionString = "server=localhost;database=stamp_collection;uid=root;pwd=1234;";

        public void CheckDatabaseStructure()
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Получаем список всех таблиц
                    string showTablesQuery = "SHOW TABLES";
                    using (MySqlCommand command = new MySqlCommand(showTablesQuery, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            MessageBox.Show("Таблицы в базе данных:", "Структура БД");
                            StringBuilder tables = new StringBuilder();
                            while (reader.Read())
                            {
                                tables.AppendLine(reader.GetString(0));
                            }
                            MessageBox.Show(tables.ToString(), "Список таблиц");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при проверке структуры БД: {ex.Message}");
                }
            }
        }
        public bool ClearAllStamps()
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // ✅ Сначала проверим, есть ли таблица пользователей и сколько в ней записей
                    int userCountBefore = 0;
                    string checkUsersQuery = "SELECT COUNT(*) FROM users"; // попробуем стандартное имя
                    try
                    {
                        using (MySqlCommand checkCmd = new MySqlCommand(checkUsersQuery, connection))
                        {
                            userCountBefore = Convert.ToInt32(checkCmd.ExecuteScalar());
                        }
                    }
                    catch
                    {
                        // Если таблица users не существует, попробуем другие варианты
                        MessageBox.Show("Таблица 'users' не найдена. Ищем таблицу пользователей...", "Информация");

                        // Проверим другие возможные имена таблиц пользователей
                        string[] possibleUserTables = { "user", "app_users", "system_users", "accounts" };
                        foreach (string tableName in possibleUserTables)
                        {
                            try
                            {
                                string testQuery = $"SELECT COUNT(*) FROM {tableName}";
                                using (MySqlCommand testCmd = new MySqlCommand(testQuery, connection))
                                {
                                    userCountBefore = Convert.ToInt32(testCmd.ExecuteScalar());
                                    MessageBox.Show($"Найдена таблица пользователей: {tableName} с {userCountBefore} записями", "Информация");
                                    break;
                                }
                            }
                            catch
                            {
                                continue;
                            }
                        }
                    }

                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // ✅ ВАЖНО: Отключаем внешние ключи на время очистки
                            string disableFKQuery = "SET FOREIGN_KEY_CHECKS = 0";
                            using (MySqlCommand disableCmd = new MySqlCommand(disableFKQuery, connection, transaction))
                            {
                                disableCmd.ExecuteNonQuery();
                            }

                            // ✅ Очищаем ТОЛЬКО таблицы, связанные с марками
                            string clearLocationsQuery = "DELETE FROM Locations";
                            using (MySqlCommand clearLocationsCmd = new MySqlCommand(clearLocationsQuery, connection, transaction))
                            {
                                clearLocationsCmd.ExecuteNonQuery();
                            }

                            string clearStampsQuery = "DELETE FROM Stamps";
                            using (MySqlCommand clearStampsCmd = new MySqlCommand(clearStampsQuery, connection, transaction))
                            {
                                clearStampsCmd.ExecuteNonQuery();
                            }

                            // ✅ Включаем внешние ключи обратно
                            string enableFKQuery = "SET FOREIGN_KEY_CHECKS = 1";
                            using (MySqlCommand enableCmd = new MySqlCommand(enableFKQuery, connection, transaction))
                            {
                                enableCmd.ExecuteNonQuery();
                            }

                            // ✅ Сбрасываем AUTO_INCREMENT
                            string resetStampsQuery = "ALTER TABLE Stamps AUTO_INCREMENT = 1";
                            using (MySqlCommand resetStampsCommand = new MySqlCommand(resetStampsQuery, connection, transaction))
                            {
                                resetStampsCommand.ExecuteNonQuery();
                            }

                            string resetLocationsQuery = "ALTER TABLE Locations AUTO_INCREMENT = 1";
                            using (MySqlCommand resetLocationsCommand = new MySqlCommand(resetLocationsQuery, connection, transaction))
                            {
                                resetLocationsCommand.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            // ✅ Проверяем, что пользователи остались
                            int userCountAfter = 0;
                            try
                            {
                                using (MySqlCommand checkCmd = new MySqlCommand(checkUsersQuery, connection))
                                {
                                    userCountAfter = Convert.ToInt32(checkCmd.ExecuteScalar());
                                }
                            }
                            catch
                            {
                                // Игнорируем ошибки проверки
                            }

                            MessageBox.Show($"✅ База данных марок успешно очищена!\n\n" +
                                          $"Удалены:\n" +
                                          $"• Все марки из таблицы Stamps\n" +
                                          $"• Все местоположения из таблицы Locations\n\n" +
                                          $"Сохранены:\n" +
                                          $"• Пользователи: {userCountBefore} → {userCountAfter} записей\n" +
                                          $"• Все системные таблицы",
                                          "Очистка завершена",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return true;
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            MessageBox.Show($"❌ Ошибка при очистке базы данных: {ex.Message}", "Ошибка",
                                          MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"❌ Ошибка подключения к базе данных: {ex.Message}", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }
        public DataTable GetStampLocationInfo(int stampId)
        {
            DataTable dataTable = new DataTable();

            string query = @"
        SELECT 
            s.StampId,
            v.Number as VolumeNumber,
            v.VolumeId,
            l.PageNumber,
            l.PositionOnPage,
            sec.Title as SectionTitle,
            t.Name as ThemeName,
            c.Name as CountryName
        FROM Stamps s
        LEFT JOIN Locations l ON s.StampId = l.StampId
        LEFT JOIN volumes v ON l.VolumeId = v.VolumeId
        LEFT JOIN sections sec ON v.SectionId = sec.SectionId
        LEFT JOIN themes t ON v.ThemeId = t.ThemeId
        LEFT JOIN countries c ON v.CountryId = c.CountryId
        WHERE s.StampId = @StampId";

            using (MySqlConnection connection = new MySqlConnection(GetConnectionString()))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@StampId", stampId);
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при получении информации о местоположении: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return dataTable;
        }

        public DataTable GetAllStampsWithFullInfo()
        {
            DataTable dataTable = new DataTable();

            string query = @"
        SELECT 
            s.StampId,
            s.CatalogNumber,
            s.SeriesNumber,
            s.SeriesTheme,
            s.YearOfIssue,
            s.Color,
            s.Width,
            s.Height,
            s.Price,
            c.Name as CountryName,
            t.Name as ThemeName
        FROM Stamps s
        LEFT JOIN Countries c ON s.CountryId = c.CountryId
        LEFT JOIN Themes t ON s.StampThemeId = t.ThemeId
        ORDER BY s.StampId DESC";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке коллекции марок: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return dataTable;
        }

        public bool AddStamp(Stamp stamp)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO Stamps 
                    (CatalogNumber, SeriesNumber, SeriesTheme, YearOfIssue, Color, Width, Height, Price, StampThemeId, CountryId)
                    VALUES 
                    (@CatalogNumber, @SeriesNumber, @SeriesTheme, @YearOfIssue, @Color, @Width, @Height, @Price, @StampThemeId, @CountryId)";

                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CatalogNumber", stamp.CatalogNumber);
                        command.Parameters.AddWithValue("@SeriesNumber", (object)stamp.SeriesNumber ?? DBNull.Value);
                        command.Parameters.AddWithValue("@SeriesTheme", (object)stamp.SeriesTheme ?? DBNull.Value);
                        command.Parameters.AddWithValue("@YearOfIssue", (object)stamp.YearOfIssue ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Color", (object)stamp.Color ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Width", (object)stamp.Width ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Height", (object)stamp.Height ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Price", (object)stamp.Price ?? DBNull.Value);
                        command.Parameters.AddWithValue("@StampThemeId", (object)stamp.StampThemeId ?? DBNull.Value);
                        command.Parameters.AddWithValue("@CountryId", (object)stamp.CountryId ?? DBNull.Value);

                        int result = command.ExecuteNonQuery();
                        return result > 0;
                    }
                }
                catch (MySqlException ex)
                {
                    if (ex.Number == 1062)
                    {
                        MessageBox.Show($"Марка с каталожным номером {stamp.CatalogNumber} уже существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show($"Ошибка при добавлении марки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    return false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении марки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        public DataTable GetRecentStamps(int count = 5)
        {
            DataTable dataTable = new DataTable();

            string query = @"
                SELECT 
                    s.CatalogNumber,
                    s.SeriesTheme,
                    s.YearOfIssue,
                    c.Name as Country,
                    t.Name as Theme,
                    s.Price
                FROM Stamps s
                LEFT JOIN Countries c ON s.CountryId = c.CountryId
                LEFT JOIN Themes t ON s.StampThemeId = t.ThemeId
                ORDER BY s.StampId DESC
                LIMIT @Count";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Count", count);
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}");
                }
            }

            return dataTable;
        }

        public DataTable GetStatistics()
        {
            DataTable dataTable = new DataTable();

            string query = @"
                SELECT 
                    (SELECT COUNT(*) FROM Stamps) as TotalStamps,
                    (SELECT COUNT(*) FROM Themes) as TotalThemes,
                    (SELECT COUNT(*) FROM Countries) as TotalCountries,
                    (SELECT COUNT(*) FROM Volumes) as TotalVolumes,
                    (SELECT MAX(YearOfIssue) FROM Stamps) as LatestYear";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке статистики: {ex.Message}");
                }
            }

            return dataTable;
        }
        public DataTable GetAllLocationsWithDetails()
{
    DataTable dataTable = new DataTable();
    
    string query = @"
        SELECT 
            l.LocationId,
            l.StampId,
            l.VolumeId,
            l.PageNumber,
            l.PositionOnPage,
            s.CatalogNumber,
            CONCAT('Том ', v.Number, ' - ', sec.Title, ' - ', t.Name, ' - ', c.Name) as VolumeInfo
        FROM locations l
        JOIN stamps s ON l.StampId = s.StampId
        JOIN volumes v ON l.VolumeId = v.VolumeId
        JOIN sections sec ON v.SectionId = sec.SectionId
        JOIN themes t ON v.ThemeId = t.ThemeId
        JOIN countries c ON v.CountryId = c.CountryId
        ORDER BY s.CatalogNumber";

    using (MySqlConnection connection = new MySqlConnection(GetConnectionString()))
    {
        try
        {
            connection.Open();
            using (var command = new MySqlCommand(query, connection))
            {
                using (var reader = command.ExecuteReader())
                {
                    dataTable.Load(reader);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при загрузке местоположений: {ex.Message}", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    return dataTable;
}

public DataTable GetCurrentLocationByStampId(int stampId)
{
    DataTable dataTable = new DataTable();
    
    string query = @"
        SELECT 
            l.LocationId,
            l.StampId,
            l.VolumeId,
            l.PageNumber,
            l.PositionOnPage,
            CONCAT('Том ', v.Number, ' - ', sec.Title, ' - ', t.Name, ' - ', c.Name) as VolumeInfo
        FROM locations l
        JOIN volumes v ON l.VolumeId = v.VolumeId
        JOIN sections sec ON v.SectionId = sec.SectionId
        JOIN themes t ON v.ThemeId = t.ThemeId
        JOIN countries c ON v.CountryId = c.CountryId
        WHERE l.StampId = @StampId
        LIMIT 1";

    using (MySqlConnection connection = new MySqlConnection(GetConnectionString()))
    {
        try
        {
            connection.Open();
            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@StampId", stampId);
                using (var reader = command.ExecuteReader())
                {
                    dataTable.Load(reader);
                }
            }
        }
        catch (Exception ex)
        {
            
        }
    }

    return dataTable;
}

public bool LocationExistsForStamp(int stampId)
{
    using (MySqlConnection connection = new MySqlConnection(GetConnectionString()))
    {
        string query = "SELECT COUNT(*) FROM locations WHERE StampId = @StampId";
        
        try
        {
            connection.Open();
            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@StampId", stampId);
                int count = Convert.ToInt32(command.ExecuteScalar());
                return count > 0;
            }
        }
        catch (Exception)
        {
            return false;
        }
    }
}

public bool UpdateStampLocation(int stampId, int volumeId, int pageNumber, string position)
{
    using (MySqlConnection connection = new MySqlConnection(GetConnectionString()))
    {
        string query = @"
            UPDATE locations 
            SET VolumeId = @VolumeId, PageNumber = @PageNumber, PositionOnPage = @Position 
            WHERE StampId = @StampId";

        try
        {
            connection.Open();
            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@StampId", stampId);
                command.Parameters.AddWithValue("@VolumeId", volumeId);
                command.Parameters.AddWithValue("@PageNumber", pageNumber);
                command.Parameters.AddWithValue("@Position", position);

                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при обновлении местоположения: {ex.Message}", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }
}

public bool UpdateLocation(int locationId, int volumeId, int pageNumber, string position)
{
    using (MySqlConnection connection = new MySqlConnection(GetConnectionString()))
    {
        string query = @"
            UPDATE locations 
            SET VolumeId = @VolumeId, PageNumber = @PageNumber, PositionOnPage = @Position 
            WHERE LocationId = @LocationId";

        try
        {
            connection.Open();
            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@LocationId", locationId);
                command.Parameters.AddWithValue("@VolumeId", volumeId);
                command.Parameters.AddWithValue("@PageNumber", pageNumber);
                command.Parameters.AddWithValue("@Position", position);

                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при обновлении положения: {ex.Message}", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }
}

public bool DeleteLocation(int locationId)
{
    using (MySqlConnection connection = new MySqlConnection(GetConnectionString()))
    {
        string query = "DELETE FROM locations WHERE LocationId = @LocationId";

        try
        {
            connection.Open();
            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@LocationId", locationId);

                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при удалении положения: {ex.Message}", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }
}
        public DataTable GetThemes()
        {
            DataTable dataTable = new DataTable();

            string query = "SELECT ThemeId, Name FROM Themes ORDER BY Name";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке тем: {ex.Message}");
                }
            }

            return dataTable;
        }

        public DataTable GetCountries()
        {
            DataTable dataTable = new DataTable();

            string query = "SELECT CountryId, Name FROM Countries ORDER BY Name";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке стран: {ex.Message}");
                }
            }

            return dataTable;
        }

        public DataTable GetAllStamps()
        {
            DataTable dataTable = new DataTable();

            string query = @"
                SELECT 
                    s.CatalogNumber,
                    s.SeriesTheme,
                    s.YearOfIssue,
                    c.Name as CountryName,
                    t.Name as ThemeName,
                    s.Price
                FROM Stamps s
                LEFT JOIN Countries c ON s.CountryId = c.CountryId
                LEFT JOIN Themes t ON s.StampThemeId = t.ThemeId
                ORDER BY s.CatalogNumber";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке марок: {ex.Message}");
                }
            }

            return dataTable;
        }

        public bool DeleteStampByCatalogNumber(string catalogNumber)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Сначала находим StampId по каталожному номеру
                    string findIdQuery = "SELECT StampId FROM Stamps WHERE CatalogNumber = @CatalogNumber";
                    int stampId = -1;

                    using (MySqlCommand findIdCmd = new MySqlCommand(findIdQuery, connection))
                    {
                        findIdCmd.Parameters.AddWithValue("@CatalogNumber", catalogNumber);
                        object result = findIdCmd.ExecuteScalar();
                        if (result != null)
                        {
                            stampId = Convert.ToInt32(result);
                        }
                        else
                        {
                            return false; // Марка не найдена
                        }
                    }

                    // Удаляем связанные записи из Locations
                    string deleteLocationsQuery = "DELETE FROM Locations WHERE StampId = @StampId";
                    using (MySqlCommand deleteLocationsCmd = new MySqlCommand(deleteLocationsQuery, connection))
                    {
                        deleteLocationsCmd.Parameters.AddWithValue("@StampId", stampId);
                        deleteLocationsCmd.ExecuteNonQuery();
                    }

                    // Удаляем марку
                    string deleteStampQuery = "DELETE FROM Stamps WHERE CatalogNumber = @CatalogNumber";
                    using (MySqlCommand deleteStampCmd = new MySqlCommand(deleteStampQuery, connection))
                    {
                        deleteStampCmd.Parameters.AddWithValue("@CatalogNumber", catalogNumber);
                        int result = deleteStampCmd.ExecuteNonQuery();

                        // Если это была последняя марка, сбрасываем AUTO_INCREMENT
                        if (result > 0)
                        {
                            string checkQuery = "SELECT COUNT(*) FROM Stamps";
                            using (MySqlCommand checkCommand = new MySqlCommand(checkQuery, connection))
                            {
                                int remainingStamps = Convert.ToInt32(checkCommand.ExecuteScalar());
                                if (remainingStamps == 0)
                                {
                                    string resetQuery = "ALTER TABLE Stamps AUTO_INCREMENT = 1";
                                    using (MySqlCommand resetCommand = new MySqlCommand(resetQuery, connection))
                                    {
                                        resetCommand.ExecuteNonQuery();
                                    }
                                }
                            }
                        }

                        return result > 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении марки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        public bool StampExists(string catalogNumber)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Stamps WHERE CatalogNumber = @CatalogNumber";

                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CatalogNumber", catalogNumber);
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        return count > 0;
                    }
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        public DataTable GetStampByCatalogNumber(string catalogNumber)
        {
            DataTable dataTable = new DataTable();

            string query = @"
                SELECT 
                    s.StampId,
                    s.*,
                    c.Name as CountryName,
                    t.Name as ThemeName
                FROM Stamps s
                LEFT JOIN Countries c ON s.CountryId = c.CountryId
                LEFT JOIN Themes t ON s.StampThemeId = t.ThemeId
                WHERE s.CatalogNumber = @CatalogNumber";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CatalogNumber", catalogNumber);
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при поиске марки: {ex.Message}");
                }
            }

            return dataTable;
        }

        public DataTable GetAllStampsWithId()
        {
            DataTable dataTable = new DataTable();

            string query = @"
                SELECT 
                    s.StampId,
                    s.CatalogNumber,
                    s.SeriesTheme,
                    s.YearOfIssue,
                    c.Name as CountryName,
                    t.Name as ThemeName,
                    s.Price
                FROM Stamps s
                LEFT JOIN Countries c ON s.CountryId = c.CountryId
                LEFT JOIN Themes t ON s.StampThemeId = t.ThemeId
                ORDER BY s.CatalogNumber";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке марок: {ex.Message}");
                }
            }

            return dataTable;
        }

        public bool AddLocation(int stampId, int volumeId, int pageNumber, string positionOnPage)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO Locations 
                    (StampId, VolumeId, PageNumber, PositionOnPage)
                    VALUES 
                    (@StampId, @VolumeId, @PageNumber, @PositionOnPage)";

                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@StampId", stampId);
                        command.Parameters.AddWithValue("@VolumeId", volumeId);
                        command.Parameters.AddWithValue("@PageNumber", pageNumber);
                        command.Parameters.AddWithValue("@PositionOnPage", positionOnPage);

                        int result = command.ExecuteNonQuery();
                        return result > 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении локации: {ex.Message}");
                    return false;
                }
            }
        }

        public int GetStampIdByCatalogNumber(string catalogNumber)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                string query = "SELECT StampId FROM Stamps WHERE CatalogNumber = @CatalogNumber";

                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CatalogNumber", catalogNumber);
                        object result = command.ExecuteScalar();
                        return result != null ? Convert.ToInt32(result) : -1;
                    }
                }
                catch (Exception)
                {
                    return -1;
                }
            }
        }

        public bool StampExistsById(int stampId)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Stamps WHERE StampId = @StampId";

                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@StampId", stampId);
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        return count > 0;
                    }
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        public bool DeleteStampById(int stampId)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Сначала удаляем связанные записи из таблицы Locations
                    string deleteLocationsQuery = "DELETE FROM Locations WHERE StampId = @StampId";
                    using (MySqlCommand deleteLocationsCmd = new MySqlCommand(deleteLocationsQuery, connection))
                    {
                        deleteLocationsCmd.Parameters.AddWithValue("@StampId", stampId);
                        deleteLocationsCmd.ExecuteNonQuery();
                    }

                    // Теперь удаляем марку
                    string deleteStampQuery = "DELETE FROM Stamps WHERE StampId = @StampId";
                    using (MySqlCommand deleteStampCmd = new MySqlCommand(deleteStampQuery, connection))
                    {
                        deleteStampCmd.Parameters.AddWithValue("@StampId", stampId);
                        int result = deleteStampCmd.ExecuteNonQuery();

                        // Если это была последняя марка, сбрасываем AUTO_INCREMENT
                        if (result > 0)
                        {
                            string checkQuery = "SELECT COUNT(*) FROM Stamps";
                            using (MySqlCommand checkCommand = new MySqlCommand(checkQuery, connection))
                            {
                                int remainingStamps = Convert.ToInt32(checkCommand.ExecuteScalar());
                                if (remainingStamps == 0)
                                {
                                    string resetQuery = "ALTER TABLE Stamps AUTO_INCREMENT = 1";
                                    using (MySqlCommand resetCommand = new MySqlCommand(resetQuery, connection))
                                    {
                                        resetCommand.ExecuteNonQuery();
                                    }
                                }
                            }
                        }

                        return result > 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении марки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        public DataTable GetRecentStampsWithFullInfo(int count = 5)
        {
            DataTable dataTable = new DataTable();

            string query = @"
                SELECT 
                    s.StampId,
                    s.CatalogNumber,
                    s.SeriesNumber,
                    s.SeriesTheme,
                    s.YearOfIssue,
                    s.Color,
                    s.Width,
                    s.Height,
                    s.Price,
                    c.Name as CountryName,
                    t.Name as ThemeName
                FROM Stamps s
                LEFT JOIN Countries c ON s.CountryId = c.CountryId
                LEFT JOIN Themes t ON s.StampThemeId = t.ThemeId
                ORDER BY s.StampId DESC
                LIMIT @Count";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Count", count);
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}");
                }
            }

            return dataTable;
        }
        public string GetConnectionString()
        {
            return connectionString;
        }
        public DataTable GetSections()
        {
            DataTable dataTable = new DataTable();

            string query = "SELECT SectionId, Number, Title FROM Sections ORDER BY Number";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке разделов: {ex.Message}");
                }
            }

            return dataTable;
        }

        public DataTable GetVolumesBySection(int sectionId)
        {
            DataTable dataTable = new DataTable();

            string query = @"
            SELECT v.VolumeId, v.Number, s.Title as SectionName 
            FROM Volumes v 
            INNER JOIN Sections s ON v.SectionId = s.SectionId 
            WHERE v.SectionId = @SectionId 
            ORDER BY v.Number";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SectionId", sectionId);
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке томов: {ex.Message}");
                }
            }

            return dataTable;
        }

        public DataTable GetAllVolumesWithInfo()
        {
            DataTable dataTable = new DataTable();

            string query = @"
            SELECT 
                v.VolumeId,
                CONCAT('Раздел ', s.Number, ' - ', s.Title, ' | Том ', v.Number) as VolumeInfo,
                s.SectionId,
                v.Number as VolumeNumber
            FROM Volumes v 
            INNER JOIN Sections s ON v.SectionId = s.SectionId 
            ORDER BY s.Number, v.Number";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке томов: {ex.Message}");
                }
            }

            return dataTable;
        }

        public bool VolumeExists(int volumeId)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Volumes WHERE VolumeId = @VolumeId";

                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@VolumeId", volumeId);
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        return count > 0;
                    }
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        public int GetFirstAvailableVolumeId()
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                string query = "SELECT VolumeId FROM Volumes ORDER BY VolumeId LIMIT 1";

                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        object result = command.ExecuteScalar();
                        return result != null ? Convert.ToInt32(result) : 1;
                    }
                }
                catch (Exception)
                {
                    return 1;
                }
            }
        }
        public bool CloseTheme(int themeId, string closedBy = "system", string reason = "")
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                   
                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                         
                            string archiveQuery = @"
                        INSERT INTO ThemeArchive (ThemeId, Name, ClosedBy, Reason) 
                        SELECT ThemeId, Name, @ClosedBy, @Reason FROM Themes 
                        WHERE ThemeId = @ThemeId";

                            MySqlCommand archiveCmd = new MySqlCommand(archiveQuery, connection, transaction);
                            archiveCmd.Parameters.AddWithValue("@ThemeId", themeId);
                            archiveCmd.Parameters.AddWithValue("@ClosedBy", closedBy);
                            archiveCmd.Parameters.AddWithValue("@Reason", reason);
                            archiveCmd.ExecuteNonQuery();

                           
                            string closeQuery = @"
                        UPDATE Themes 
                        SET IsActive = FALSE, ClosedAt = NOW() 
                        WHERE ThemeId = @ThemeId";

                            MySqlCommand closeCmd = new MySqlCommand(closeQuery, connection, transaction);
                            closeCmd.Parameters.AddWithValue("@ThemeId", themeId);
                            closeCmd.ExecuteNonQuery();
                            string moveStampsQuery = @"
                        UPDATE Stamps s
                        JOIN Locations l ON s.StampId = l.StampId AND l.IsCurrent = TRUE
                        SET l.IsCurrent = FALSE, l.DateRemoved = NOW()
                        WHERE s.StampThemeId = @ThemeId";

                            MySqlCommand moveCmd = new MySqlCommand(moveStampsQuery, connection, transaction);
                            moveCmd.Parameters.AddWithValue("@ThemeId", themeId);
                            moveCmd.ExecuteNonQuery();

                            transaction.Commit();
                            return true;
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            MessageBox.Show($"Ошибка при закрытии темы: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка подключения: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        public bool OpenTheme(string themeName, int themeId = 0, string createdBy = "system")
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    if (themeId == 0)
                    {
                        string query = "INSERT INTO Themes (Name) VALUES (@Name)";
                        MySqlCommand cmd = new MySqlCommand(query, connection);
                        cmd.Parameters.AddWithValue("@Name", themeName);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                    else
                    {
                        string query = @"
                    UPDATE Themes 
                    SET IsActive = TRUE, ClosedAt = NULL 
                    WHERE ThemeId = @ThemeId";
                        MySqlCommand cmd = new MySqlCommand(query, connection);
                        cmd.Parameters.AddWithValue("@ThemeId", themeId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
                catch (MySqlException ex)
                {
                    if (ex.Number == 1062)
                        MessageBox.Show("Тема с таким названием уже существует", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    else
                        MessageBox.Show($"Ошибка при создании темы: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        public DataTable GetActiveThemes()
        {
            return ExecuteQuery("SELECT ThemeId, Name FROM Themes WHERE IsActive = TRUE ORDER BY Name");
        }

        public DataTable GetInactiveThemes()
        {
            return ExecuteQuery("SELECT ThemeId, Name FROM Themes WHERE IsActive = FALSE ORDER BY Name");
        }

        public DataTable GetThemeArchive()
        {
            return ExecuteQuery("SELECT * FROM ThemeArchive ORDER BY ClosedAt DESC");
        }
        public bool CreateVolume(int sectionId, int themeId, int countryId, int volumeNumber, int maxPages = 100)
        {
            string query = @"
        INSERT INTO Volumes (Number, SectionId, ThemeId, CountryId, MaxPages) 
        VALUES (@Number, @SectionId, @ThemeId, @CountryId, @MaxPages)";

            return ExecuteNonQuery(query,
                new MySqlParameter("@Number", volumeNumber),
                new MySqlParameter("@SectionId", sectionId),
                new MySqlParameter("@ThemeId", themeId),
                new MySqlParameter("@CountryId", countryId),
                new MySqlParameter("@MaxPages", maxPages));
        }

        public DataTable GetVolumeStatistics(int volumeId)
        {
            string query = @"
        SELECT 
            v.VolumeId,
            v.Number as VolumeNumber,
            s.Title as SectionName,
            t.Name as ThemeName,
            c.Name as CountryName,
            COUNT(l.LocationId) as UsedPositions,
            v.MaxPages * 4 as TotalPositions, -- 4 позиции на страницу
            CONCAT(ROUND((COUNT(l.LocationId) / (v.MaxPages * 4)) * 100, 1), '%') as FillPercentage
        FROM Volumes v
        JOIN Sections s ON v.SectionId = s.SectionId
        JOIN Themes t ON v.ThemeId = t.ThemeId
        JOIN Countries c ON v.CountryId = c.CountryId
        LEFT JOIN Locations l ON v.VolumeId = l.VolumeId AND l.IsCurrent = TRUE
        WHERE v.VolumeId = @VolumeId
        GROUP BY v.VolumeId";

            return ExecuteQuery(query, new MySqlParameter("@VolumeId", volumeId));
        }
        private DataTable ExecuteQuery(string query, params MySqlParameter[] parameters)
        {
            DataTable dataTable = new DataTable();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        foreach (var param in parameters)
                            command.Parameters.Add(param);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка выполнения запроса: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return dataTable;
        }

        private bool ExecuteNonQuery(string query, params MySqlParameter[] parameters)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        foreach (var param in parameters)
                            command.Parameters.Add(param);

                        return command.ExecuteNonQuery() > 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка выполнения запроса: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }
        public DataTable ExecuteQuery(string query)
        {
            DataTable dataTable = new DataTable();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка выполнения запроса: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return dataTable;
        }

        public DataTable GetCollectionStatistics()
        {
            string query = @"
        SELECT 
            (SELECT COUNT(*) FROM stamps) as TotalStamps,
            (SELECT COUNT(DISTINCT ThemeId) FROM themes) as TotalThemes,
            (SELECT COUNT(DISTINCT CountryId) FROM countries) as TotalCountries,
            (SELECT COUNT(DISTINCT VolumeId) FROM volumes) as TotalVolumes,
            (SELECT COUNT(DISTINCT SectionId) FROM sections) as TotalSections,
            (SELECT COUNT(DISTINCT PageNumber) FROM locations WHERE IsCurrent = TRUE) as TotalPages,
            (SELECT MAX(YearOfIssue) FROM stamps WHERE YearOfIssue IS NOT NULL) as LatestYear,
            (SELECT MIN(YearOfIssue) FROM stamps WHERE YearOfIssue IS NOT NULL) as EarliestYear,
            (SELECT AVG(Price) FROM stamps WHERE Price IS NOT NULL) as AveragePrice";

            return ExecuteQuery(query);
        }

        public DataTable GetCountriesByTheme(string themeName = null)
        {
            string whereClause = "";
            if (!string.IsNullOrEmpty(themeName))
            {
                whereClause = $"WHERE t.Name LIKE '%{themeName}%'";
            }

            string query = $@"
        SELECT 
            t.Name as 'Тема',
            c.Name as 'Страна',
            COUNT(s.StampId) as 'КоличествоМарок',
            GROUP_CONCAT(DISTINCT s.SeriesTheme) as 'Серии'
        FROM stamps s
        JOIN themes t ON s.StampThemeId = t.ThemeId
        JOIN countries c ON s.CountryId = c.CountryId
        {whereClause}
        GROUP BY t.Name, c.Name
        ORDER BY t.Name, COUNT(s.StampId) DESC";

            return ExecuteQuery(query);
        }

        public DataTable GetThemesAndCountriesBySectionReport()
        {
            string query = @"
        SELECT 
            s.Number as 'Номер_раздела',
            s.Title as 'Название_раздела',
            t.Name as 'Тема',
            c.Name as 'Страна',
            COUNT(DISTINCT v.VolumeId) as 'Количество_томов',
            COUNT(DISTINCT st.StampId) as 'Количество_марок'
        FROM sections s
        LEFT JOIN volumes v ON s.SectionId = v.SectionId
        LEFT JOIN themes t ON v.ThemeId = t.ThemeId
        LEFT JOIN countries c ON v.CountryId = c.CountryId
        LEFT JOIN stamps st ON (st.StampThemeId = t.ThemeId OR st.CountryId = c.CountryId)
        GROUP BY s.Number, s.Title, t.Name, c.Name
        ORDER BY s.Number, t.Name, c.Name";

            return ExecuteQuery(query);
        }
        public DataTable GetStampsCountByCountryAndThemeReport()
        {
            string query = @"
        SELECT 
            t.Name as 'Тема',
            c.Name as 'Страна',
            COUNT(s.StampId) as 'Количество_марок',
            AVG(s.Price) as 'Средняя_цена',
            MIN(s.YearOfIssue) as 'Самый_ранний_год',
            MAX(s.YearOfIssue) as 'Самый_поздний_год'
        FROM stamps s
        JOIN themes t ON s.StampThemeId = t.ThemeId
        JOIN countries c ON s.CountryId = c.CountryId
        GROUP BY t.Name, c.Name
        ORDER BY t.Name, COUNT(s.StampId) DESC";

            return ExecuteQuery(query);
        }

        public DataTable GetPagesCountReport()
        {
            string query = @"
        SELECT 
            v.Number as 'Номер_тома',
            s.Title as 'Раздел',
            t.Name as 'Тема',
            c.Name as 'Страна',
            COUNT(DISTINCT l.PageNumber) as 'Количество_страниц',
            COUNT(l.LocationId) as 'Количество_марок_в_томе',
            MAX(l.PageNumber) as 'Максимальная_страница'
        FROM volumes v
        LEFT JOIN sections s ON v.SectionId = s.SectionId
        LEFT JOIN themes t ON v.ThemeId = t.ThemeId
        LEFT JOIN countries c ON v.CountryId = c.CountryId
        LEFT JOIN locations l ON v.VolumeId = l.VolumeId AND l.IsCurrent = TRUE
        GROUP BY v.Number, s.Title, t.Name, c.Name
        ORDER BY v.Number";

            return ExecuteQuery(query);
        }
        // Метод с транзакцией для добавления марки
        public bool AddStampWithTransaction(Stamp stamp, int? volumeId = null, int? pageNumber = null, string position = null)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Валидация данных марки
                        var validationResult = DataValidator.ValidateStamp(stamp);
                        if (!validationResult.IsValid)
                        {
                            MessageBox.Show(validationResult.GetErrorMessage(), "Ошибка валидации данных");
                            return false;
                        }

                        // Проверка уникальности каталожного номера
                        if (StampExists(stamp.CatalogNumber))
                        {
                            MessageBox.Show($"Марка с каталожным номером {stamp.CatalogNumber} уже существует!", "Ошибка");
                            return false;
                        }

                        // Добавление марки
                        string stampQuery = @"INSERT INTO Stamps 
                    (CatalogNumber, SeriesNumber, SeriesTheme, YearOfIssue, Color, Width, Height, Price, StampThemeId, CountryId)
                    VALUES (@CatalogNumber, @SeriesNumber, @SeriesTheme, @YearOfIssue, @Color, @Width, @Height, @Price, @StampThemeId, @CountryId)";

                        using (var cmd = new MySqlCommand(stampQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@CatalogNumber", stamp.CatalogNumber);
                            cmd.Parameters.AddWithValue("@SeriesNumber", (object)stamp.SeriesNumber ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@SeriesTheme", (object)stamp.SeriesTheme ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@YearOfIssue", (object)stamp.YearOfIssue ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@Color", (object)stamp.Color ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@Width", (object)stamp.Width ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@Height", (object)stamp.Height ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@Price", (object)stamp.Price ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@StampThemeId", (object)stamp.StampThemeId ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@CountryId", (object)stamp.CountryId ?? DBNull.Value);

                            cmd.ExecuteNonQuery();
                        }

                        // Получение ID новой марки
                        int stampId = GetLastInsertId(connection, transaction);

                        // Добавление местоположения если указано
                        if (volumeId.HasValue && pageNumber.HasValue && !string.IsNullOrEmpty(position))
                        {
                            var locationValidation = DataValidator.ValidateLocation(pageNumber.Value, position);
                            if (!locationValidation.IsValid)
                            {
                                throw new Exception(locationValidation.GetErrorMessage());
                            }

                            string locationQuery = @"INSERT INTO Locations 
                        (StampId, VolumeId, PageNumber, PositionOnPage)
                        VALUES (@StampId, @VolumeId, @PageNumber, @PositionOnPage)";

                            using (var cmd = new MySqlCommand(locationQuery, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@StampId", stampId);
                                cmd.Parameters.AddWithValue("@VolumeId", volumeId.Value);
                                cmd.Parameters.AddWithValue("@PageNumber", pageNumber.Value);
                                cmd.Parameters.AddWithValue("@PositionOnPage", position);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        MessageBox.Show($"✅ Марка {stamp.CatalogNumber} успешно добавлена!", "Успех");
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show($"❌ Ошибка при добавлении марки: {ex.Message}", "Ошибка транзакции");
                        return false;
                    }
                }
            }
        }

        // Транзакция для удаления марки
        public bool DeleteStampWithTransaction(int stampId)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Сначала удаляем связанные местоположения
                        string deleteLocationsQuery = "DELETE FROM Locations WHERE StampId = @StampId";
                        using (var cmd = new MySqlCommand(deleteLocationsQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@StampId", stampId);
                            cmd.ExecuteNonQuery();
                        }

                        // Затем удаляем марку
                        string deleteStampQuery = "DELETE FROM Stamps WHERE StampId = @StampId";
                        using (var cmd = new MySqlCommand(deleteStampQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@StampId", stampId);
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected == 0)
                            {
                                throw new Exception("Марка не найдена");
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show($"❌ Ошибка при удалении марки: {ex.Message}", "Ошибка транзакции");
                        return false;
                    }
                }
            }
        }

        // Вспомогательный метод для получения ID последней вставленной записи
        private int GetLastInsertId(MySqlConnection connection, MySqlTransaction transaction)
        {
            using (var cmd = new MySqlCommand("SELECT LAST_INSERT_ID()", connection, transaction))
            {
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }

    public class Stamp
    {
        public string CatalogNumber { get; set; }
        public string SeriesNumber { get; set; }
        public string SeriesTheme { get; set; }
        public int? YearOfIssue { get; set; }
        public string Color { get; set; }
        public string Width { get; set; }
        public decimal? Height { get; set; }
        public decimal? Price { get; set; }
        public int? StampThemeId { get; set; }
        public int? CountryId { get; set; }
    }
}