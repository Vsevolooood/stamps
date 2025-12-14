using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace stamps
{
    public partial class Form1 : Form
    {
        private DatabaseHelper dbHelper;
        private SecurityManager securityManager;

        public Form1()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            securityManager = Program.SecurityManager;
            ConnectEventHandlers();

            InitializeForm();
            CreateAutoBackupOnStart();
        }
        private void ConnectEventHandlers()
        {
            main.Click += main_Click;
            management.Click += management_Click;
            teme.Click += teme_Click;
            Serch.Click += Serch_Click;
            obzor.Click += obzor_Click;
            refreshBtn.Click += refreshBtn_Click;
            reportsBtn.Click += reportsBtn_Click;
            recentStampsGrid.SelectionChanged += recentStampsGrid_SelectionChanged;
            recentStampsGrid.CellDoubleClick += recentStampsGrid_CellDoubleClick;
            manageUsersBtn.Click += ManageUsersBtn_Click;
            this.Load += Form1_Load;
            this.FormClosing += Form1_FormClosing;
            this.Resize += Form1_Resize;
            groupBox1.Enter += groupBox1_Enter;
        }

        private void InitializeForm()
        {
            LoadDashboardData();
            StartAutoRefresh();
            InitializeRoleSystem();
            ConfigurePermissions();
        }

        #region 🎯 СИСТЕМА РОЛЕЙ И ПРАВ ДОСТУПА

        private void InitializeRoleSystem()
        {
            try
            {

                if (string.IsNullOrEmpty(Program.CurrentUsername) || string.IsNullOrEmpty(Program.CurrentUserRole))
                {
                    SetDefaultUserInfo();
                    return;
                }
                UpdateUserInfoDisplay();
                ConfigureInterfaceByRole();
                ConfigureNavigationPermissions();
                UpdateStatusBar();

            }
            catch (Exception ex)
            {
                ShowSecurityError($"Ошибка инициализации системы ролей: {ex.Message}");
            }
        }
        private void SetDefaultUserInfo()
        {
            userNameLabel.Text = "Пользователь: Неизвестен";
            userRoleLabel.Text = "Роль: Не определена";
            userInfoPanel.BackColor = Color.LightGray;
            roleStatusLabel.Text = "Роль: Ошибка загрузки";
            roleStatusLabel.ForeColor = Color.Red;
        }

        
        private void UpdateUserInfoDisplay()
        {
            userNameLabel.Text = $"Пользователь: {Program.CurrentUsername}";
            userRoleLabel.Text = $"Роль: {Program.CurrentUserRole}";

            // Визуальное оформление в зависимости от роли
            if (Program.CurrentUserRole == "Admin")
            {
                // Стиль для администратора
                userInfoPanel.BackColor = Color.Lavender;
                userIconLabel.Text = "👑"; // Корона для админа
                userRoleLabel.ForeColor = Color.DarkRed;
                userNameLabel.ForeColor = Color.DarkRed;
                userRoleLabel.Font = new Font(userRoleLabel.Font, FontStyle.Bold);
            }
            else
            {
                // Стиль для обычного пользователя
                userInfoPanel.BackColor = Color.Lavender;
                userIconLabel.Text = "👤"; // Обычный пользователь
                userRoleLabel.ForeColor = Color.DarkBlue;
                userNameLabel.ForeColor = Color.DarkBlue;
            }
        }

      
        private void ConfigureInterfaceByRole()
        {
            bool isAdmin = (Program.CurrentUserRole == "Admin");

            
            adminFunctionsPanel.Visible = isAdmin;

            if (isAdmin)
            {
                // Настройки для администратора
                this.Text = $"Коллекция марок - {Program.CurrentUsername} (АДМИНИСТРАТОР)";
                adminFunctionsPanel.BackColor = Color.MistyRose;
                manageUsersBtn.Enabled = true;
            }
            else
            {
               
                this.Text = $"Коллекция марок - {Program.CurrentUsername} (Обычный доступ)";
            }
        }

        
        private void ConfigureNavigationPermissions()
        {
            bool isAdmin = (Program.CurrentUserRole == "Admin");

            if (isAdmin)
            {
                
                management.Enabled = true;
                teme.Enabled = true;
                Serch.Enabled = true;
                obzor.Enabled = true;
                reportsBtn.Enabled = true;

                // Визуальное оформление для админа
                management.BackColor = SystemColors.Control;
                teme.BackColor = SystemColors.Control;
                management.Text = "Управление";
                teme.Text = "Темы";
            }
            else
            {
               
                management.Enabled = false; 
                teme.Enabled = false;      
                Serch.Enabled = true;      
                obzor.Enabled = true;       
                reportsBtn.Enabled = false; 

                // Визуальное оформление для обычного пользователя
                management.BackColor = Color.LightGray;
                teme.BackColor = Color.LightGray;
                reportsBtn.BackColor = Color.LightGray;

                management.Text = "❌ Управление (только для админа)";
                teme.Text = "❌ Темы (только для админа)";
                reportsBtn.Text = "❌ Отчеты (только для админа)";

                // Информационное сообщение
                systemInfoLabel.Text = "Обычный пользователь - доступ ограничен";
                systemInfoLabel.ForeColor = Color.Gray;
            }
        }
        private void UpdateStatusBar()
        {
            statusLabel.Text = $"Вошел в систему: {Program.CurrentUsername}";

            if (Program.CurrentUserRole == "Admin")
            {
                roleStatusLabel.Text = "АДМИНИСТРАТОР - Полный доступ";
                roleStatusLabel.ForeColor = Color.DarkRed;
                roleStatusLabel.Font = new Font(roleStatusLabel.Font, FontStyle.Bold);
            }
            else
            {
                roleStatusLabel.Text = "ПОЛЬЗОВАТЕЛЬ - Ограниченный доступ";
                roleStatusLabel.ForeColor = Color.DarkBlue;
            }
        }
        private void ConfigurePermissions()
        {
            try
            {
                bool isAdmin = (Program.CurrentUserRole == "Admin");
                ConfigureSystemFunctions(isAdmin);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при настройке прав доступа: {ex.Message}");
            }
        }

        private void ConfigureSystemFunctions(bool isAdmin)
        {

        }


        private void ManageUsersBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (Program.CurrentUserRole == "Admin")
                {
                    UserManagementForm userManagementForm = new UserManagementForm(securityManager);
                    userManagementForm.FormClosed += (s, args) =>
                    {
                        this.Show();
                        RefreshUserInfo(); // Обновляем информацию после закрытия формы управления
                    };
                    userManagementForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("❌ Доступ запрещен. Только администраторы могут управлять пользователями.",
                        "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии формы управления пользователями: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void RefreshUserInfo()
        {
            InitializeRoleSystem();
        }

        #endregion

        #region 🔄 ОБНОВЛЕНИЕ ИНТЕРФЕЙСА

        private void UpdateButtonLayout()
        {
            int groupBoxWidth = groupBox1.Width;
            int buttonWidth = Math.Min(230, (groupBoxWidth - 50) / 5);
            int spacing = (groupBoxWidth - (buttonWidth * 5)) / 6;

            if (spacing < 5) spacing = 5;

            main.Size = new Size(buttonWidth, 23);
            main.Location = new Point(spacing, 11);

            management.Size = new Size(buttonWidth, 23);
            management.Location = new Point(spacing * 2 + buttonWidth, 11);

            teme.Size = new Size(buttonWidth, 23);
            teme.Location = new Point(spacing * 3 + buttonWidth * 2, 11);

            Serch.Size = new Size(buttonWidth, 23);
            Serch.Location = new Point(spacing * 4 + buttonWidth * 3, 11);

            obzor.Size = new Size(buttonWidth, 23);
            obzor.Location = new Point(spacing * 5 + buttonWidth * 4, 11);

            // Обновляем позиции элементов системы ролей
            UpdateRoleSystemLayout();
        }
        private void UpdateRoleSystemLayout()
        {
            // Панель информации о пользователе (правый верхний угол)
            userInfoPanel.Location = new Point(this.ClientSize.Width - userInfoPanel.Width - 20, 60);

            // Панель админских функций (правый нижний угол)
            adminFunctionsPanel.Location = new Point(this.ClientSize.Width - adminFunctionsPanel.Width - 20,
                                                   this.ClientSize.Height - adminFunctionsPanel.Height - statusStrip.Height - 20);

            // Системная информация (правый верх рядом с панелью пользователя)
            systemInfoLabel.Location = new Point(userInfoPanel.Left - systemInfoLabel.Width - 10, 67);
        }

        #endregion

        #region 🛡️ БЕЗОПАСНОСТЬ И ОШИБКИ

        private void ShowSecurityError(string message)
        {
            Console.WriteLine($"Ошибка безопасности: {message}");
        }
        private bool CheckPermission(string permission)
        {
            try
            {
                if (securityManager != null && !string.IsNullOrEmpty(Program.CurrentUsername))
                {
                    return securityManager.HasPermission(Program.CurrentUsername, permission);
                }
                return false;
            }
            catch (Exception ex)
            {
                ShowSecurityError($"Ошибка проверки прав: {ex.Message}");
                return false;
            }
        }

        #endregion

        #region 📊 ДАННЫЕ И СТАТИСТИКА

        private void LoadDashboardData()
        {
            LoadRecentStamps();
            LoadStatistics();
            ClearLocationInfo();
        }

        private void LoadRecentStamps()
        {
            try
            {
                DataTable recentStamps = dbHelper.GetRecentStampsWithFullInfo(5);
                recentStampsGrid.DataSource = recentStamps;

                if (recentStamps != null && recentStamps.Columns.Count > 0)
                {
                    ConfigureDataGridViewColumns();
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при загрузке последних марок: {ex.Message}");
            }
        }

        private void ConfigureDataGridViewColumns()
        {
            recentStampsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            var columnMappings = new System.Collections.Generic.Dictionary<string, string>
            {
                {"StampId", "ID"},
                {"CatalogNumber", "Каталожный номер"},
                {"SeriesNumber", "Номер серии"},
                {"SeriesTheme", "Тема серии"},
                {"YearOfIssue", "Год выпуска"},
                {"Color", "Цвет"},
                {"Width", "Ширина"},
                {"Height", "Высота"},
                {"Price", "Цена"},
                {"CountryName", "Страна"},
                {"ThemeName", "Тема"}
            };

            foreach (var mapping in columnMappings)
            {
                if (recentStampsGrid.Columns.Contains(mapping.Key))
                {
                    recentStampsGrid.Columns[mapping.Key].HeaderText = mapping.Value;
                }
            }

            // Настраиваем форматирование
            if (recentStampsGrid.Columns.Contains("Price"))
            {
                recentStampsGrid.Columns["Price"].DefaultCellStyle.Format = "N2";
                recentStampsGrid.Columns["Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            // Настраиваем выравнивание для числовых полей
            var numericColumns = new[] { "StampId", "YearOfIssue", "Width", "Height" };
            foreach (var colName in numericColumns)
            {
                if (recentStampsGrid.Columns.Contains(colName))
                {
                    recentStampsGrid.Columns[colName].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
        }

        private void LoadStatistics()
        {
            try
            {
                DataTable stats = dbHelper.GetStatistics();
                if (stats.Rows.Count > 0)
                {
                    DataRow row = stats.Rows[0];
                    string statsText = FormatStatisticsText(row);
                    statsLabel.Text = statsText;
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при загрузке статистики: {ex.Message}");
            }
        }

        private string FormatStatisticsText(DataRow row)
        {
            return $"📊 СТАТИСТИКА КОЛЛЕКЦИИ:\n" +
                   $"• Всего марок: {row["TotalStamps"]}\n" +
                   $"• Тем: {row["TotalThemes"]} | " +
                   $"Стран: {row["TotalCountries"]} | " +
                   $"Томов: {row["TotalVolumes"]}\n" +
                   $"• Последний год выпуска: {row["LatestYear"]}";
        }

        private void ShowStampLocationInfo(DataGridViewRow row)
        {
            try
            {
                if (row.Cells["StampId"].Value != null && int.TryParse(row.Cells["StampId"].Value.ToString(), out int stampId))
                {
                    DataTable locationInfo = dbHelper.GetStampLocationInfo(stampId);

                    if (locationInfo != null && locationInfo.Rows.Count > 0)
                    {
                        DataRow location = locationInfo.Rows[0];
                        string locationText = FormatLocationInfo(location);
                        locationInfoLabel.Text = locationText;
                        locationInfoLabel.BackColor = Color.LightGreen;
                    }
                    else
                    {
                        locationInfoLabel.Text = "📍 Марка не имеет информации о положении в коллекции";
                        locationInfoLabel.BackColor = Color.LightYellow;
                    }
                }
                else
                {
                    ClearLocationInfo();
                }
            }
            catch (Exception ex)
            {
                locationInfoLabel.Text = "❌ Ошибка при загрузке информации о положении";
                locationInfoLabel.BackColor = Color.LightCoral;
            }
        }

        private string FormatLocationInfo(DataRow location)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("📍 МЕСТОПОЛОЖЕНИЕ МАРКИ: ");

            if (location["VolumeNumber"] != DBNull.Value)
            {
                sb.Append($"Том {location["VolumeNumber"]}");
            }

            if (location["PageNumber"] != DBNull.Value && (int)location["PageNumber"] > 0)
            {
                sb.Append($", Страница {location["PageNumber"]}");
            }

            if (location["PositionOnPage"] != DBNull.Value && !string.IsNullOrEmpty(location["PositionOnPage"].ToString()))
            {
                sb.Append($", Позиция {location["PositionOnPage"]}");
            }

            if (location["SectionTitle"] != DBNull.Value)
            {
                sb.Append($" | Раздел: {location["SectionTitle"]}");
            }

            if (location["ThemeName"] != DBNull.Value)
            {
                sb.Append($" | Тема: {location["ThemeName"]}");
            }

            if (location["CountryName"] != DBNull.Value)
            {
                sb.Append($" | Страна: {location["CountryName"]}");
            }

            return sb.ToString();
        }

        private void ShowDetailedStampInfo(DataGridViewRow row)
        {
            try
            {
                if (row.Cells["CatalogNumber"].Value != null)
                {
                    string catalogNumber = row.Cells["CatalogNumber"].Value.ToString();

                    DataTable stampDetails = dbHelper.GetStampByCatalogNumber(catalogNumber);
                    DataTable locationInfo = null;

                    if (row.Cells["StampId"].Value != null && int.TryParse(row.Cells["StampId"].Value.ToString(), out int stampId))
                    {
                        locationInfo = dbHelper.GetStampLocationInfo(stampId);
                    }

                    if (stampDetails != null && stampDetails.Rows.Count > 0)
                    {
                        DataRow stamp = stampDetails.Rows[0];
                        string details = FormatDetailedStampInfo(stamp, locationInfo);

                        MessageBox.Show(details, $"📋 Информация о марке - {catalogNumber}",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при получении информации о марке: {ex.Message}");
            }
        }

        private string FormatDetailedStampInfo(DataRow stamp, DataTable locationInfo)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("🏷️ ПОДРОБНАЯ ИНФОРМАЦИЯ О МАРКЕ");
            sb.AppendLine();

            // Основная информация
            sb.AppendLine($"• ID марки: {stamp["StampId"]}");
            sb.AppendLine($"• Каталожный номер: {stamp["CatalogNumber"]}");

            if (stamp["SeriesTheme"] != DBNull.Value && !string.IsNullOrEmpty(stamp["SeriesTheme"].ToString()))
                sb.AppendLine($"• Тема серии: {stamp["SeriesTheme"]}");

            if (stamp["SeriesNumber"] != DBNull.Value && !string.IsNullOrEmpty(stamp["SeriesNumber"].ToString()))
                sb.AppendLine($"• Номер серии: {stamp["SeriesNumber"]}");

            if (stamp["YearOfIssue"] != DBNull.Value)
                sb.AppendLine($"• Год выпуска: {stamp["YearOfIssue"]}");

            if (stamp["Color"] != DBNull.Value && !string.IsNullOrEmpty(stamp["Color"].ToString()))
                sb.AppendLine($"• Цвет: {stamp["Color"]}");

            if (stamp["Width"] != DBNull.Value && stamp["Height"] != DBNull.Value)
                sb.AppendLine($"• Размеры: {stamp["Width"]} x {stamp["Height"]} мм");

            if (stamp["Price"] != DBNull.Value)
                sb.AppendLine($"• Цена: {Convert.ToDecimal(stamp["Price"]):N2} руб.");

            sb.AppendLine($"• Страна: {stamp["CountryName"]}");
            sb.AppendLine($"• Тема: {stamp["ThemeName"]}");

            // Информация о положении
            sb.AppendLine();
            sb.AppendLine("📍 МЕСТОПОЛОЖЕНИЕ В КОЛЛЕКЦИИ:");

            if (locationInfo != null && locationInfo.Rows.Count > 0)
            {
                DataRow location = locationInfo.Rows[0];

                if (location["VolumeNumber"] != DBNull.Value)
                    sb.AppendLine($"  • Том: {location["VolumeNumber"]}");

                if (location["PageNumber"] != DBNull.Value && (int)location["PageNumber"] > 0)
                    sb.AppendLine($"  • Страница: {location["PageNumber"]}");

                if (location["PositionOnPage"] != DBNull.Value && !string.IsNullOrEmpty(location["PositionOnPage"].ToString()))
                    sb.AppendLine($"  • Позиция: {location["PositionOnPage"]}");

                if (location["SectionTitle"] != DBNull.Value)
                    sb.AppendLine($"  • Раздел: {location["SectionTitle"]}");
            }
            else
            {
                sb.AppendLine("  • Марка не имеет информации о местоположении");
            }

            return sb.ToString();
        }

        private void ClearLocationInfo()
        {
            locationInfoLabel.Text = "🔍 кликните 2 раза на марку для просмотра положения";
            locationInfoLabel.BackColor = Color.LightYellow;
        }

        #endregion

        #region 🚀 НАВИГАЦИЯ

        private void ShowManagementForm()
        {
            // ✅ Проверяем права доступа
            if (Program.CurrentUserRole != "Admin")
            {
                MessageBox.Show("❌ Доступ запрещен. Только администраторы могут открывать форму управления.",
                    "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            managment managementForm = new managment();
            managementForm.Show();
            this.Hide();
        }

        private void ShowThemeForm()
        {
            // ✅ Проверяем права доступа
            if (Program.CurrentUserRole != "Admin")
            {
                MessageBox.Show("❌ Доступ запрещен. Только администраторы могут открывать форму тем.",
                    "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            teme themeForm = new teme();
            themeForm.Show();
            this.Hide();
        }

        private void ShowSearchForm()
        {
            // Поиск доступен всем пользователям
            serch searchForm = new serch();
            searchForm.Show();
            this.Hide();
        }

        private void ShowOverviewForm()
        {
            // Обзор доступен всем пользователям
            obzor overviewForm = new obzor();
            overviewForm.Show();
            this.Hide();
        }

        private void ShowReportsForm()
        {
            // Проверяем права доступа
            if (Program.CurrentUserRole != "Admin")
            {
                MessageBox.Show("❌ Доступ запрещен. Только администраторы могут открывать отчеты.",
                    "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ReportsForm reportsForm = new ReportsForm();
            reportsForm.FormClosed += (s, args) => this.Show();
            reportsForm.Show();
            this.Hide();
        }

        #endregion

        #region ⚙️ УТИЛИТЫ

        private void StartAutoRefresh()
        {
            refreshTimer = new Timer();
            refreshTimer.Interval = 30000; // 30 секунд
            refreshTimer.Tick += (s, e) => LoadDashboardData();
            refreshTimer.Start();
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #endregion

        #region 🔄 AUTOBACKUP

        private void CreateAutoBackupOnStart()
        {
            try
            {
                if (Program.BackupManager != null)
                {
                    Program.BackupManager.CreateAutoBackup();
                    Console.WriteLine("✅ Автоматический бэкап создан при запуске главной формы");
                }
                else
                {
                    Console.WriteLine("⚠️ BackupManager не доступен");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Ошибка при создании автоматического бэкапа: {ex.Message}");
            }
        }

        #endregion

        #region 📝 ОБРАБОТЧИКИ СОБЫТИЙ

        private void Form1_Load(object sender, EventArgs e)
        {
            // Дополнительная инициализация при загрузке формы
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            refreshTimer?.Stop();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            UpdateButtonLayout();
        }

        private void refreshBtn_Click(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void reportsBtn_Click(object sender, EventArgs e)
        {
            ShowReportsForm();
        }

        private void recentStampsGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (recentStampsGrid.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = recentStampsGrid.SelectedRows[0];
                ShowStampLocationInfo(selectedRow);
            }
        }

        private void recentStampsGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && recentStampsGrid.Rows[e.RowIndex].DataBoundItem != null)
            {
                DataGridViewRow row = recentStampsGrid.Rows[e.RowIndex];
                ShowDetailedStampInfo(row);
            }
        }

        private void main_Click(object sender, EventArgs e)
        {
            // Уже на главной странице
        }

        private void management_Click(object sender, EventArgs e)
        {
            ShowManagementForm();
        }

        private void teme_Click(object sender, EventArgs e)
        {
            ShowThemeForm();
        }

        private void Serch_Click(object sender, EventArgs e)
        {
            ShowSearchForm();
        }

        private void obzor_Click(object sender, EventArgs e)
        {
            ShowOverviewForm();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        #endregion
    }
}