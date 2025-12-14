using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace stamps
{
    public class LocationManager
    {
        private DatabaseHelper dbHelper;

        public LocationManager()
        {
            dbHelper = new DatabaseHelper();
        }

        // Перемещение марки
        public bool MoveStamp(int stampId, int toVolumeId, int toPageNumber, string toPosition, string movedBy = null)
        {
            using (MySqlConnection connection = new MySqlConnection(dbHelper.GetConnectionString()))
            {
                try
                {
                    connection.Open();

                    // Начинаем транзакцию
                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // Получаем текущее расположение
                            var currentLocation = GetCurrentLocation(stampId);

                            // Помечаем текущее расположение как неактивное
                            if (currentLocation != null)
                            {
                                string updateQuery = @"
                                    UPDATE Locations 
                                    SET IsCurrent = FALSE, DateRemoved = NOW() 
                                    WHERE StampId = @StampId AND IsCurrent = TRUE";

                                using (var updateCmd = new MySqlCommand(updateQuery, connection, transaction))
                                {
                                    updateCmd.Parameters.AddWithValue("@StampId", stampId);
                                    updateCmd.ExecuteNonQuery();
                                }
                            }

                            // Добавляем запись в историю перемещений
                            string historyQuery = @"
                                INSERT INTO LocationHistory 
                                (StampId, FromVolumeId, FromPageNumber, FromPosition, 
                                 ToVolumeId, ToPageNumber, ToPosition, MovedBy) 
                                VALUES 
                                (@StampId, @FromVolumeId, @FromPageNumber, @FromPosition,
                                 @ToVolumeId, @ToPageNumber, @ToPosition, @MovedBy)";

                            using (var historyCmd = new MySqlCommand(historyQuery, connection, transaction))
                            {
                                historyCmd.Parameters.AddWithValue("@StampId", stampId);
                                historyCmd.Parameters.AddWithValue("@FromVolumeId", currentLocation?.VolumeId ?? (object)DBNull.Value);
                                historyCmd.Parameters.AddWithValue("@FromPageNumber", currentLocation?.PageNumber ?? (object)DBNull.Value);
                                historyCmd.Parameters.AddWithValue("@FromPosition", currentLocation?.PositionOnPage ?? (object)DBNull.Value);
                                historyCmd.Parameters.AddWithValue("@ToVolumeId", toVolumeId);
                                historyCmd.Parameters.AddWithValue("@ToPageNumber", toPageNumber);
                                historyCmd.Parameters.AddWithValue("@ToPosition", toPosition);
                                historyCmd.Parameters.AddWithValue("@MovedBy", movedBy ?? Environment.UserName);

                                historyCmd.ExecuteNonQuery();
                            }

                            // Добавляем новое расположение
                            string locationQuery = @"
                                INSERT INTO Locations 
                                (StampId, VolumeId, PageNumber, PositionOnPage) 
                                VALUES 
                                (@StampId, @VolumeId, @PageNumber, @PositionOnPage)";

                            using (var locationCmd = new MySqlCommand(locationQuery, connection, transaction))
                            {
                                locationCmd.Parameters.AddWithValue("@StampId", stampId);
                                locationCmd.Parameters.AddWithValue("@VolumeId", toVolumeId);
                                locationCmd.Parameters.AddWithValue("@PageNumber", toPageNumber);
                                locationCmd.Parameters.AddWithValue("@PositionOnPage", toPosition);

                                locationCmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            return true;
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            MessageBox.Show($"Ошибка при перемещении марки: {ex.Message}", "Ошибка транзакции",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при подключении к базе данных: {ex.Message}", "Ошибка подключения",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        // Получение текущего расположения марки
        public LocationInfo GetCurrentLocation(int stampId)
        {
            using (MySqlConnection connection = new MySqlConnection(dbHelper.GetConnectionString()))
            {
                string query = @"
                    SELECT l.LocationId, l.VolumeId, l.PageNumber, l.PositionOnPage, 
                           v.VolumeName, v.VolumeNumber
                    FROM Locations l
                    JOIN Volumes v ON l.VolumeId = v.VolumeId
                    WHERE l.StampId = @StampId AND l.IsCurrent = TRUE
                    LIMIT 1";

                try
                {
                    connection.Open();
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@StampId", stampId);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new LocationInfo
                                {
                                    LocationId = reader.GetInt32("LocationId"),
                                    VolumeId = reader.GetInt32("VolumeId"),
                                    PageNumber = reader.GetInt32("PageNumber"),
                                    PositionOnPage = reader.GetString("PositionOnPage"),
                                    VolumeName = reader.GetString("VolumeName"),
                                    VolumeNumber = reader.GetInt32("VolumeNumber")
                                };
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при получении расположения: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return null;
        }

        // Получение истории перемещений марки
        public DataTable GetLocationHistory(int stampId)
        {
            DataTable dataTable = new DataTable();

            string query = @"
                SELECT 
                    h.MovedAt as 'Дата перемещения',
                    CONCAT('Том ', fv.VolumeNumber, ' - ', fv.VolumeName) as 'Откуда',
                    CONCAT(h.FromPageNumber, ' - ', h.FromPosition) as 'Страница-Позиция (откуда)',
                    CONCAT('Том ', tv.VolumeNumber, ' - ', tv.VolumeName) as 'Куда',
                    CONCAT(h.ToPageNumber, ' - ', h.ToPosition) as 'Страница-Позиция (куда)',
                    h.MovedBy as 'Кем перемещено',
                    h.Notes as 'Примечания'
                FROM LocationHistory h
                LEFT JOIN Volumes fv ON h.FromVolumeId = fv.VolumeId
                JOIN Volumes tv ON h.ToVolumeId = tv.VolumeId
                WHERE h.StampId = @StampId
                ORDER BY h.MovedAt DESC";

            using (MySqlConnection connection = new MySqlConnection(dbHelper.GetConnectionString()))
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
                    MessageBox.Show($"Ошибка при загрузке истории: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return dataTable;
        }

        // Получение доступных томов
        public DataTable GetAvailableVolumes()
        {
            DataTable dataTable = new DataTable();

            string query = @"
                SELECT 
                    v.VolumeId,
                    v.VolumeNumber,
                    v.VolumeName,
                    t.Name as ThemeName,
                    c.Name as CountryName,
                    COUNT(l.LocationId) as StampCount
                FROM Volumes v
                LEFT JOIN Themes t ON v.ThemeId = t.ThemeId
                LEFT JOIN Countries c ON v.CountryId = c.CountryId
                LEFT JOIN Locations l ON v.VolumeId = l.VolumeId AND l.IsCurrent = TRUE
                WHERE v.IsActive = TRUE
                GROUP BY v.VolumeId, v.VolumeNumber, v.VolumeName, t.Name, c.Name
                ORDER BY v.VolumeNumber";

            using (MySqlConnection connection = new MySqlConnection(dbHelper.GetConnectionString()))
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
                    MessageBox.Show($"Ошибка при загрузке томов: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return dataTable;
        }

        // Проверка доступности позиции
        public bool IsPositionAvailable(int volumeId, int pageNumber, string position)
        {
            using (MySqlConnection connection = new MySqlConnection(dbHelper.GetConnectionString()))
            {
                string query = @"
                    SELECT COUNT(*) 
                    FROM Locations 
                    WHERE VolumeId = @VolumeId 
                    AND PageNumber = @PageNumber 
                    AND PositionOnPage = @Position 
                    AND IsCurrent = TRUE";

                try
                {
                    connection.Open();
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@VolumeId", volumeId);
                        command.Parameters.AddWithValue("@PageNumber", pageNumber);
                        command.Parameters.AddWithValue("@Position", position);

                        int count = Convert.ToInt32(command.ExecuteScalar());
                        return count == 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при проверке позиции: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        // Получение свободных позиций в томе
        public DataTable GetFreePositions(int volumeId)
        {
            DataTable dataTable = new DataTable();

            string query = @"
                SELECT 
                    p.PageNumber as 'Страница',
                    p.Position as 'Позиция'
                FROM (
                    SELECT 1 as PageNumber, 'A1' as Position UNION SELECT 1, 'A2' UNION SELECT 1, 'A3' UNION SELECT 1, 'A4'
                    UNION SELECT 2, 'B1' UNION SELECT 2, 'B2' UNION SELECT 2, 'B3' UNION SELECT 2, 'B4'
                    UNION SELECT 3, 'C1' UNION SELECT 3, 'C2' UNION SELECT 3, 'C3' UNION SELECT 3, 'C4'
                    UNION SELECT 4, 'D1' UNION SELECT 4, 'D2' UNION SELECT 4, 'D3' UNION SELECT 4, 'D4'
                ) p
                WHERE NOT EXISTS (
                    SELECT 1 FROM Locations l 
                    WHERE l.VolumeId = @VolumeId 
                    AND l.PageNumber = p.PageNumber 
                    AND l.PositionOnPage = p.Position 
                    AND l.IsCurrent = TRUE
                )
                ORDER BY p.PageNumber, p.Position";

            using (MySqlConnection connection = new MySqlConnection(dbHelper.GetConnectionString()))
            {
                try
                {
                    connection.Open();
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@VolumeId", volumeId);
                        using (var reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке свободных позиций: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return dataTable;
        }
    }

    public class LocationInfo
    {
        public int LocationId { get; set; }
        public int VolumeId { get; set; }
        public int PageNumber { get; set; }
        public string PositionOnPage { get; set; }
        public string VolumeName { get; set; }
        public int VolumeNumber { get; set; }

        public string FullLocation
        {
            get { return $"Том {VolumeNumber} - Страница {PageNumber} - {PositionOnPage}"; }
        }
    }
}