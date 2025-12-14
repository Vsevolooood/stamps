using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace stamps
{
    public class SecurityManager
    {
        private string connectionString;

        public SecurityManager(string connectionString)
        {
            this.connectionString = connectionString;
        }

        // Аутентификация пользователя
        public bool AuthenticateUser(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                        SELECT UserId, PasswordHash, Role, IsActive 
                        FROM users 
                        WHERE Username = @Username AND IsActive = TRUE";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username.Trim());

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string storedHash = reader["PasswordHash"].ToString();
                                string role = reader["Role"].ToString();
                                int userId = reader.GetInt32("UserId");

                                // Проверка пароля
                                if (VerifyPassword(password, storedHash))
                                {
                                    // Логируем успешный вход
                                    LogAction(userId, "USER_LOGIN", $"Успешный вход пользователя {username}");
                                    return true;
                                }
                            }
                        }
                    }
                }

                // Логируем неудачную попытку входа
                LogAction(0, "LOGIN_FAILED", $"Неудачная попытка входа для пользователя {username}");
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка аутентификации: {ex.Message}", "Ошибка безопасности",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Проверка прав доступа
        public bool HasPermission(string username, string permission)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(permission))
            {
                return false;
            }

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                        SELECT COUNT(*) 
                        FROM userpermissions up
                        JOIN users u ON up.UserId = u.UserId
                        WHERE u.Username = @Username 
                          AND u.IsActive = TRUE 
                          AND up.PermissionType = @Permission";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username.Trim());
                        command.Parameters.AddWithValue("@Permission", permission.Trim());

                        int count = Convert.ToInt32(command.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка проверки прав: {ex.Message}", "Ошибка безопасности",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Проверка роли пользователя
        public string GetUserRole(string username)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT Role FROM users WHERE Username = @Username AND IsActive = TRUE";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username.Trim());
                        object result = command.ExecuteScalar();
                        return result?.ToString() ?? "Unknown";
                    }
                }
            }
            catch (Exception)
            {
                return "Unknown";
            }
        }

        // Получение ID пользователя
        public int GetUserId(string username)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT UserId FROM users WHERE Username = @Username AND IsActive = TRUE";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username.Trim());
                        object result = command.ExecuteScalar();
                        return result != null ? Convert.ToInt32(result) : -1;
                    }
                }
            }
            catch (Exception)
            {
                return -1;
            }
        }

        // Журналирование действий
        public void LogAction(string username, string action, string details)
        {
            int userId = GetUserId(username);
            LogAction(userId, action, details);
        }

        public void LogAction(int userId, string action, string details)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO security_log (UserId, ActionType, ActionDetails, IPAddress)
                        VALUES (@UserId, @ActionType, @ActionDetails, @IPAddress)";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId > 0 ? (object)userId : DBNull.Value);
                        command.Parameters.AddWithValue("@ActionType", action);
                        command.Parameters.AddWithValue("@ActionDetails", details);
                        command.Parameters.AddWithValue("@IPAddress", GetLocalIPAddress());

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Не прерываем выполнение при ошибке логирования
                Console.WriteLine($"Ошибка логирования: {ex.Message}");
            }
        }

        // Управление пользователями - создание нового пользователя
        public bool CreateUser(string username, string password, string role)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Имя пользователя и пароль не могут быть пустыми", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    // Проверяем, существует ли пользователь
                    string checkQuery = "SELECT COUNT(*) FROM users WHERE Username = @Username";
                    using (MySqlCommand checkCommand = new MySqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@Username", username.Trim());
                        int existingCount = Convert.ToInt32(checkCommand.ExecuteScalar());

                        if (existingCount > 0)
                        {
                            MessageBox.Show("Пользователь с таким именем уже существует", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                    }

                    // Создаем нового пользователя
                    string insertQuery = @"
                        INSERT INTO users (Username, PasswordHash, Role)
                        VALUES (@Username, @PasswordHash, @Role)";

                    using (MySqlCommand insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@Username", username.Trim());
                        insertCommand.Parameters.AddWithValue("@PasswordHash", HashPassword(password));
                        insertCommand.Parameters.AddWithValue("@Role", role.Trim());

                        int rowsAffected = insertCommand.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            // Логируем создание пользователя
                            int adminId = GetUserId("admin"); // Предполагаем, что админ создает пользователя
                            LogAction(adminId, "USER_CREATED", $"Создан пользователь {username} с ролью {role}");

                            MessageBox.Show("Пользователь успешно создан", "Успех",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return true;
                        }
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания пользователя: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Изменение пароля пользователя
        public bool ChangePassword(string username, string newPassword)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                        UPDATE users 
                        SET PasswordHash = @PasswordHash 
                        WHERE Username = @Username AND IsActive = TRUE";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username.Trim());
                        command.Parameters.AddWithValue("@PasswordHash", HashPassword(newPassword));

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            int userId = GetUserId(username);
                            LogAction(userId, "PASSWORD_CHANGED", "Пароль изменен");
                            return true;
                        }
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка изменения пароля: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Блокировка/разблокировка пользователя
        public bool SetUserActiveStatus(string username, bool isActive)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "UPDATE users SET IsActive = @IsActive WHERE Username = @Username";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username.Trim());
                        command.Parameters.AddWithValue("@IsActive", isActive);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            int adminId = GetUserId("admin");
                            string action = isActive ? "USER_ACTIVATED" : "USER_DEACTIVATED";
                            LogAction(adminId, action, $"Пользователь {username} " + (isActive ? "активирован" : "деактивирован"));
                            return true;
                        }
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка изменения статуса пользователя: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Получение списка всех пользователей
        public DataTable GetAllUsers()
        {
            DataTable dataTable = new DataTable();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                SELECT 
                    UserId,
                    Username,
                    Role,
                    IsActive,
                    CreatedAt
                FROM users 
                ORDER BY Username";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dataTable;
        }

        // Получение логов безопасности
        public DataTable GetSecurityLogs(int limit = 100)
        {
            DataTable dataTable = new DataTable();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                        SELECT 
                            sl.LogId,
                            u.Username,
                            sl.ActionType,
                            sl.ActionDetails,
                            sl.Timestamp,
                            sl.IPAddress
                        FROM security_log sl
                        LEFT JOIN users u ON sl.UserId = u.UserId
                        ORDER BY sl.Timestamp DESC
                        LIMIT @Limit";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Limit", limit);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки логов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dataTable;
        }

        // Хеширование пароля (упрощенная версия - в реальном проекте используйте bcrypt)
        private string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        // Проверка пароля
        private bool VerifyPassword(string inputPassword, string storedHash)
        {
            string hashOfInput = HashPassword(inputPassword);
            return storedHash.Equals(hashOfInput, StringComparison.OrdinalIgnoreCase);
        }

        // Получение IP-адреса (упрощенное)
        private string GetLocalIPAddress()
        {
            try
            {
                var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    {
                        return ip.ToString();
                    }
                }
                return "127.0.0.1";
            }
            catch
            {
                return "unknown";
            }
        }
        // Изменение роли пользователя
        public bool ChangeUserRole(string username, string newRole)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"UPDATE users SET Role = @Role WHERE Username = @Username";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username.Trim());
                        command.Parameters.AddWithValue("@Role", newRole.Trim());

                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка изменения роли: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        // Добавьте эти методы в класс SecurityManager:

        public bool DeleteUser(string username)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Проверяем, не пытается ли пользователь удалить самого себя
                    string currentUser = GetCurrentUsername();
                    if (username == currentUser)
                    {
                        MessageBox.Show("Вы не можете удалить свою собственную учетную запись!", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }

                    string query = "DELETE FROM users WHERE Username = @Username";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                        {
                            // Логируем действие удаления пользователя
                            LogAction("SYSTEM", "USER_DELETED", $"Пользователь {username} удален из системы");
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("Пользователь не найден", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении пользователя: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        public string GetCurrentUsername()
        {
            // Если у вас есть поле для хранения текущего пользователя, используйте его
            // Например, если у вас есть такое поле в SecurityManager:
            // return currentUsername;

            // Или если информация о текущем пользователе хранится в LoginForm:
            if (System.Windows.Forms.Application.OpenForms["LoginForm"] is LoginForm loginForm)
            {
                return loginForm.CurrentUsername;
            }

            // Альтернативный вариант - использовать статическое поле в Program
            return Program.CurrentUsername ?? "SYSTEM";
        }

    }
}