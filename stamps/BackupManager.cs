using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace stamps
{
    public class BackupManager
    {
        private string connectionString;
        private string backupBasePath;

        public BackupManager(string connectionString)
        {
            this.connectionString = connectionString;

            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            this.backupBasePath = Path.Combine(desktopPath, "StampsCollection_Backups");

            if (!Directory.Exists(backupBasePath))
            {
                Directory.CreateDirectory(backupBasePath);
            }
        }

        // Создание бэкапа с явным указанием столбцов
        public bool CreateFullBackup()
        {
            try
            {
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string backupFileName = $"StampsBackup_{timestamp}.sql";
                string backupPath = Path.Combine(backupBasePath, backupFileName);

                using (StreamWriter writer = new StreamWriter(backupPath, false, Encoding.UTF8))
                {
                    writer.WriteLine("-- Резервная копия коллекции марок (без пользователей)");
                    writer.WriteLine($"-- Создано: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                    writer.WriteLine("SET FOREIGN_KEY_CHECKS = 0;");
                    writer.WriteLine();

                    using (MySqlConnection connection = new MySqlConnection(connectionString))
                    {
                        connection.Open();

                        string[] tablesToBackup = {
                            "Countries", "Themes", "Sections", "Volumes", "Stamps", "Locations"
                        };

                        foreach (string tableName in tablesToBackup)
                        {
                            if (TableExists(connection, tableName))
                            {
                                BackupTableWithColumns(connection, writer, tableName);
                            }
                        }
                    }

                    writer.WriteLine("SET FOREIGN_KEY_CHECKS = 1;");
                }

                LogBackupOperation("FULL", backupPath, true, "Успешное создание бэкапа марок");
                return true;
            }
            catch (Exception ex)
            {
                LogBackupOperation("FULL", "", false, $"Ошибка: {ex.Message}");
                MessageBox.Show($"❌ Ошибка создания бэкапа: {ex.Message}", "Ошибка");
                return false;
            }
        }

        // Бэкап таблицы с явным указанием имен столбцов
        private void BackupTableWithColumns(MySqlConnection connection, StreamWriter writer, string tableName)
        {
            try
            {
                writer.WriteLine($"-- Таблица: {tableName}");
                writer.WriteLine($"LOCK TABLES {tableName} WRITE;");

                // Получаем список столбцов и их типов
                var columns = GetTableColumnsWithTypes(connection, tableName);
                string columnsList = string.Join(", ", columns.Select(c => c.Name));

                string selectQuery = $"SELECT {columnsList} FROM {tableName}";

                using (MySqlCommand cmd = new MySqlCommand(selectQuery, connection))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            StringBuilder insertQuery = new StringBuilder();
                            insertQuery.Append($"INSERT INTO {tableName} ({columnsList}) VALUES (");

                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                if (i > 0) insertQuery.Append(", ");

                                if (reader.IsDBNull(i))
                                {
                                    insertQuery.Append("NULL");
                                }
                                else
                                {
                                    object value = reader.GetValue(i);
                                    string stringValue = FormatValueForSql(value, columns[i].DataType);

                                    insertQuery.Append(stringValue);
                                }
                            }

                            insertQuery.Append(");");
                            writer.WriteLine(insertQuery.ToString());
                        }
                    }
                }

                writer.WriteLine($"UNLOCK TABLES;");
                writer.WriteLine();
            }
            catch (Exception ex)
            {
                writer.WriteLine($"-- Ошибка при бэкапе таблицы {tableName}: {ex.Message}");
            }
        }

        // Получение списка столбцов таблицы
        private string[] GetTableColumns(MySqlConnection connection, string tableName)
        {
            var columns = new System.Collections.Generic.List<string>();

            string query = $"SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = '{tableName}' ORDER BY ORDINAL_POSITION";

            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        columns.Add(reader.GetString(0));
                    }
                }
            }

            return columns.ToArray();
        }

        // Восстановление с обработкой ошибок структуры
        public bool RestoreBackup(string backupFilePath)
        {
            try
            {
                if (!File.Exists(backupFilePath))
                {
                    MessageBox.Show("❌ Файл бэкапа не найден", "Ошибка");
                    return false;
                }

                string[] backupLines = File.ReadAllLines(backupFilePath, Encoding.UTF8);
                var filteredScript = FilterBackupScript(backupLines);

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    // Получаем текущую структуру таблицы Stamps
                    var currentColumns = GetTableColumns(connection, "Stamps");

                    using (MySqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            ExecuteNonQuery(connection, transaction, "SET FOREIGN_KEY_CHECKS = 0");
                            ClearStampTables(connection, transaction);

                            // Восстанавливаем данные с учетом структуры таблиц
                            RestoreWithStructureCheck(connection, transaction, filteredScript, currentColumns);

                            ExecuteNonQuery(connection, transaction, "SET FOREIGN_KEY_CHECKS = 1");
                            transaction.Commit();

                            MessageBox.Show("✅ Коллекция марок успешно восстановлена!", "Успех",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);

                            LogBackupOperation("RESTORE", backupFilePath, true, "Успешное восстановление");
                            return true;
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            LogBackupOperation("RESTORE", backupFilePath, false, $"Ошибка: {ex.Message}");
                            MessageBox.Show($"❌ Ошибка восстановления: {ex.Message}", "Ошибка");
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogBackupOperation("RESTORE", backupFilePath, false, $"Ошибка: {ex.Message}");
                MessageBox.Show($"❌ Ошибка восстановления: {ex.Message}", "Ошибка");
                return false;
            }
        }

        // Восстановление с проверкой структуры
        private void RestoreWithStructureCheck(MySqlConnection connection, MySqlTransaction transaction, string[] scriptLines, string[] currentColumns)
        {
            StringBuilder currentCommand = new StringBuilder();

            foreach (string line in scriptLines)
            {
                string trimmedLine = line.Trim();

                if (string.IsNullOrEmpty(trimmedLine) ||
                    trimmedLine.StartsWith("--") ||
                    trimmedLine.StartsWith("/*"))
                {
                    continue;
                }

                currentCommand.Append(line);

                if (trimmedLine.EndsWith(";"))
                {
                    string command = currentCommand.ToString().Trim();

                    if (!string.IsNullOrEmpty(command))
                    {
                        // Обрабатываем INSERT команды для Stamps
                        if (command.StartsWith("INSERT INTO Stamps", StringComparison.OrdinalIgnoreCase))
                        {
                            string fixedCommand = FixStampInsertCommand(command, currentColumns);
                            if (!string.IsNullOrEmpty(fixedCommand))
                            {
                                ExecuteNonQuery(connection, transaction, fixedCommand);
                            }
                        }
                        else if (!command.StartsWith("INSERT INTO users", StringComparison.OrdinalIgnoreCase))
                        {
                            // Выполняем остальные команды (кроме users)
                            try
                            {
                                ExecuteNonQuery(connection, transaction, command);
                            }
                            catch (Exception ex)
                            {
                                if (!command.ToUpper().Contains("LOCK TABLES") &&
                                    !command.ToUpper().Contains("UNLOCK TABLES"))
                                {
                                    throw new Exception($"Ошибка выполнения: {command}\n{ex.Message}");
                                }
                            }
                        }
                    }

                    currentCommand.Clear();
                }
                else
                {
                    currentCommand.Append(" ");
                }
            }
        }

        private string FixStampInsertCommand(string originalCommand, string[] currentColumns)
        {
            try
            {
                // Если команда уже содержит явное указание столбцов, оставляем как есть
                if (originalCommand.Contains("INSERT INTO Stamps ("))
                {
                    return originalCommand;
                }

                // Для команд вида "INSERT INTO Stamps VALUES (...)" 
                int valuesStart = originalCommand.IndexOf("VALUES (") + 8;
                int valuesEnd = originalCommand.LastIndexOf(")");

                if (valuesStart < 8 || valuesEnd <= valuesStart)
                {
                    return originalCommand; // Не можем исправить - оставляем как есть
                }

                string valuesPart = originalCommand.Substring(valuesStart, valuesEnd - valuesStart);

                
                var values = new System.Collections.Generic.List<string>();
                bool inQuotes = false;
                StringBuilder currentValue = new StringBuilder();

                foreach (char c in valuesPart)
                {
                    if (c == '\'' && !inQuotes)
                    {
                        inQuotes = true;
                        currentValue.Append(c);
                    }
                    else if (c == '\'' && inQuotes)
                    {
                        inQuotes = false;
                        currentValue.Append(c);
                    }
                    else if (c == ',' && !inQuotes)
                    {
                        values.Add(currentValue.ToString().Trim());
                        currentValue.Clear();
                    }
                    else
                    {
                        currentValue.Append(c);
                    }
                }

                // Добавляем последнее значение
                if (currentValue.Length > 0)
                {
                    values.Add(currentValue.ToString().Trim());
                }

                // Если количество значений совпадает с количеством столбцов - все ок
                if (values.Count == currentColumns.Length)
                {
                    return originalCommand;
                }

                // Создаем команду с явным указанием столбцов
                StringBuilder fixedCommand = new StringBuilder();
                fixedCommand.Append("INSERT INTO Stamps (");
                fixedCommand.Append(string.Join(", ", currentColumns));
                fixedCommand.Append(") VALUES (");

                // Используем значения из оригинальной команды, дополняем NULL при необходимости
                for (int i = 0; i < currentColumns.Length; i++)
                {
                    if (i > 0) fixedCommand.Append(", ");

                    if (i < values.Count)
                    {
                        fixedCommand.Append(values[i]);
                    }
                    else
                    {
                        fixedCommand.Append("NULL");
                    }
                }

                fixedCommand.Append(");");

                return fixedCommand.ToString();
            }
            catch (Exception ex)
            {
                LogBackupOperation("FIX", "", false, $"Ошибка исправления команды: {ex.Message}");
                return originalCommand; // Возвращаем оригинал в случае ошибки
            }
        }

        // Фильтрация SQL-скрипта - удаляем команды для users
        private string[] FilterBackupScript(string[] originalLines)
        {
            var filteredLines = new System.Collections.Generic.List<string>();
            bool skipUsersSection = false;

            foreach (string line in originalLines)
            {
                string trimmedLine = line.Trim();

                if (trimmedLine.StartsWith("-- Таблица: users", StringComparison.OrdinalIgnoreCase) ||
                    trimmedLine.StartsWith("LOCK TABLES users", StringComparison.OrdinalIgnoreCase))
                {
                    skipUsersSection = true;
                    continue;
                }

                if (skipUsersSection)
                {
                    if (trimmedLine.StartsWith("UNLOCK TABLES;"))
                    {
                        skipUsersSection = false;
                    }
                    continue;
                }

                if (trimmedLine.StartsWith("INSERT INTO users", StringComparison.OrdinalIgnoreCase) ||
                    trimmedLine.StartsWith("INSERT INTO `users`", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                filteredLines.Add(line);
            }

            return filteredLines.ToArray();
        }

        //  таблиц марок
        private void ClearStampTables(MySqlConnection connection, MySqlTransaction transaction)
        {
            string[] stampTables = {
                "Locations", "Stamps", "Volumes", "Sections", "Themes", "Countries"
            };

            foreach (string tableName in stampTables)
            {
                if (TableExists(connection, tableName))
                {
                    try
                    {
                        ExecuteNonQuery(connection, transaction, $"DELETE FROM {tableName}");
                        ExecuteNonQuery(connection, transaction, $"ALTER TABLE {tableName} AUTO_INCREMENT = 1");
                    }
                    catch (Exception ex)
                    {
                        LogBackupOperation("CLEAN", tableName, false, $"Ошибка очистки: {ex.Message}");
                    }
                }
            }
        }

        // Выполнение SQL-запроса
        private void ExecuteNonQuery(MySqlConnection connection, MySqlTransaction transaction, string query)
        {
            using (MySqlCommand cmd = new MySqlCommand(query, connection, transaction))
            {
                cmd.CommandTimeout = 300;
                cmd.ExecuteNonQuery();
            }
        }

        // Проверка существования таблицы
        private bool TableExists(MySqlConnection connection, string tableName)
        {
            try
            {
                string query = $"SELECT 1 FROM information_schema.tables WHERE table_schema = DATABASE() AND table_name = '{tableName}' LIMIT 1";
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    return cmd.ExecuteScalar() != null;
                }
            }
            catch
            {
                return false;
            }
        }

        // Автоматический бэкап
        public bool CreateAutoBackup()
        {
            try
            {
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string backupFileName = $"AutoBackup_{timestamp}.sql";
                string backupPath = Path.Combine(backupBasePath, backupFileName);

                using (StreamWriter writer = new StreamWriter(backupPath, false, Encoding.UTF8))
                {
                    writer.WriteLine("-- Автоматический бэкап коллекции марок");
                    writer.WriteLine($"-- Создано: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                    writer.WriteLine("SET FOREIGN_KEY_CHECKS = 0;");
                    writer.WriteLine();

                    using (MySqlConnection connection = new MySqlConnection(connectionString))
                    {
                        connection.Open();

                        string[] tablesToBackup = { "Stamps", "Locations" };

                        foreach (string tableName in tablesToBackup)
                        {
                            if (TableExists(connection, tableName))
                            {
                                BackupTableWithColumns(connection, writer, tableName);
                            }
                        }
                    }

                    writer.WriteLine("SET FOREIGN_KEY_CHECKS = 1;");
                }

                LogBackupOperation("AUTO", backupPath, true, "Автоматический бэкап создан");
                return true;
            }
            catch (Exception ex)
            {
                LogBackupOperation("AUTO", "", false, $"Ошибка: {ex.Message}");
                return false;
            }
        }

        // Остальные методы без изменений...
        public string ValidateBackupFile(string filePath)
        {
            try
            {
                if (!File.Exists(filePath)) return "❌ Файл не существует";
                string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
                if (lines.Length == 0) return "❌ Файл пустой";

                bool hasStampData = lines.Any(line => line.Contains("INSERT INTO Stamps"));
                bool hasLocationData = lines.Any(line => line.Contains("INSERT INTO Locations"));

                return hasStampData || hasLocationData
                    ? "✅ Файл содержит данные марок"
                    : "❌ Файл не содержит данных марок";
            }
            catch (Exception ex)
            {
                return $"❌ Ошибка проверки: {ex.Message}";
            }
        }

        public string GetBackupDirectory() => backupBasePath;

        public string[] GetBackupFiles()
        {
            try
            {
                return Directory.Exists(backupBasePath)
                    ? Directory.GetFiles(backupBasePath, "*.sql")
                              .OrderByDescending(f => new FileInfo(f).CreationTime)
                              .ToArray()
                    : new string[0];
            }
            catch
            {
                return new string[0];
            }
        }

        public string GetBackupHistory()
        {
            try
            {
                var backupFiles = GetBackupFiles();
                if (backupFiles.Length == 0) return "Бэкапы не найдены";

                var history = new StringBuilder();
                history.AppendLine("📊 ИСТОРИЯ БЭКАПОВ МАРОК");
                history.AppendLine("".PadRight(50, '='));

                foreach (var file in backupFiles)
                {
                    var fileInfo = new FileInfo(file);
                    history.AppendLine($"📁 {fileInfo.Name}");
                    history.AppendLine($"   📅 {fileInfo.CreationTime:dd.MM.yyyy HH:mm}");
                    history.AppendLine($"   📏 {GetFileSize(fileInfo.Length)}");
                    history.AppendLine($"   🔍 {ValidateBackupFile(file)}");
                    history.AppendLine();
                }

                return history.ToString();
            }
            catch (Exception ex)
            {
                return $"Ошибка: {ex.Message}";
            }
        }

        public string GetLastBackupInfo()
        {
            var backupFiles = GetBackupFiles();
            return backupFiles.Length == 0
                ? "Бэкапы не найдены"
                : $"📁 {Path.GetFileName(backupFiles[0])}\n📅 {new FileInfo(backupFiles[0]).CreationTime:dd.MM.yyyy HH:mm}";
        }

        private string GetFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            int order = 0;
            double len = bytes;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }

        private void LogBackupOperation(string operationType, string filePath, bool success, string message)
        {
            try
            {
                File.AppendAllText(
                    Path.Combine(backupBasePath, "backup_log.txt"),
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {operationType} | {(success ? "SUCCESS" : "FAILED")} | {message} | {filePath}{Environment.NewLine}"
                );
            }
            catch { }
        }
        private List<ColumnInfo> GetTableColumnsWithTypes(MySqlConnection connection, string tableName)
        {
            var columns = new List<ColumnInfo>();

            string query = @"
        SELECT COLUMN_NAME, DATA_TYPE, NUMERIC_PRECISION, NUMERIC_SCALE 
        FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @TableName 
        ORDER BY ORDINAL_POSITION";

            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@TableName", tableName);
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        columns.Add(new ColumnInfo
                        {
                            Name = reader.GetString(0),
                            DataType = reader.GetString(1),
                            NumericPrecision = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2),
                            NumericScale = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3)
                        });
                    }
                }
            }

            return columns;
        }
        private string FormatValueForSql(object value, string dataType)
        {
            if (value == null || value == DBNull.Value)
                return "NULL";

            string stringValue = value.ToString();

            // Для числовых типов используем инвариантную культуру (точка как разделитель)
            if (IsNumericType(dataType))
            {
                // Преобразуем запятую в точку для десятичных чисел
                if (decimal.TryParse(stringValue, NumberStyles.Any, CultureInfo.CurrentCulture, out decimal decimalValue))
                {
                    return decimalValue.ToString(CultureInfo.InvariantCulture);
                }
                else if (double.TryParse(stringValue, NumberStyles.Any, CultureInfo.CurrentCulture, out double doubleValue))
                {
                    return doubleValue.ToString(CultureInfo.InvariantCulture);
                }
            }

            // Для строк, дат и других типов экранируем кавычки
            stringValue = stringValue.Replace("'", "''");

            // Оборачиваем в кавычки строки, даты и GUID
            if (value is string || value is DateTime || value is Guid || IsStringType(dataType))
            {
                return $"'{stringValue}'";
            }
            else if (value is bool)
            {
                return (bool)value ? "1" : "0";
            }

            return stringValue;
        }

        private bool IsNumericType(string dataType)
        {
            string[] numericTypes = { "int", "decimal", "float", "double", "numeric", "real" };
            return numericTypes.Any(t => dataType.ToLower().Contains(t));
        }

        private bool IsStringType(string dataType)
        {
            string[] stringTypes = { "char", "varchar", "text", "longtext", "mediumtext" };
            return stringTypes.Any(t => dataType.ToLower().Contains(t));
        }

        // Вспомогательный класс для информации о столбцах
        private class ColumnInfo
        {
            public string Name { get; set; }
            public string DataType { get; set; }
            public int? NumericPrecision { get; set; }
            public int? NumericScale { get; set; }
        }
        public bool ValidateBackupContent(string filePath)
        {
            try
            {
                string content = File.ReadAllText(filePath);

                // Проверяем корректность INSERT команд для Stamps
                var stampInserts = System.Text.RegularExpressions.Regex.Matches(
                    content,
                    @"INSERT INTO Stamps.*?VALUES\s*\((.*?)\);",
                    System.Text.RegularExpressions.RegexOptions.Singleline
                );

                foreach (System.Text.RegularExpressions.Match match in stampInserts)
                {
                    string values = match.Groups[1].Value;
                    string[] valueParts = values.Split(',');

                    // Проверяем количество значений (должно быть 11 для Stamps)
                    if (valueParts.Length != 11)
                    {
                        MessageBox.Show($"❌ Неправильное количество значений в INSERT: {valueParts.Length} (должно быть 11)\nЗначения: {values}",
                                      "Ошибка валидации бэкапа");
                        return false;
                    }

                    // Проверяем числовые значения на корректность
                    for (int i = 0; i < valueParts.Length; i++)
                    {
                        string val = valueParts[i].Trim();
                        // Проверяем числовые поля (YearOfIssue, Width, Height, Price)
                        if (i == 4 || i == 6 || i == 7 || i == 8) // индексы числовых полей
                        {
                            if (val != "NULL" && !string.IsNullOrWhiteSpace(val))
                            {
                                if (!decimal.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out _))
                                {
                                    MessageBox.Show($"❌ Некорректное числовое значение: {val}", "Ошибка валидации");
                                    return false;
                                }
                            }
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка проверки бэкапа: {ex.Message}", "Ошибка");
                return false;
            }
        }
    }
}