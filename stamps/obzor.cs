using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace stamps
{
    public partial class obzor : Form
    {
        private DatabaseHelper dbHelper;
        private DataTable stampsData;
        private BackupManager backupManager;
        private SecurityManager securityManager;

        public obzor()
        {
            InitializeComponent();

            // Инициализация менеджеров
            dbHelper = new DatabaseHelper();
            securityManager = Program.SecurityManager;
            backupManager = new BackupManager(dbHelper.GetConnectionString());

            InitializeForm();
        }

        private void InitializeForm()
        {
            ConfigureGrid();
            LoadAllStamps();
            StartAutoRefresh();
            InitializeRoleSystem();
        }

        #region 🎯 СИСТЕМА РОЛЕЙ И ПРАВ ДОСТУПА (КАК В FORM1)

        private void InitializeRoleSystem()
        {
            try
            {
                if (string.IsNullOrEmpty(Program.CurrentUsername) || string.IsNullOrEmpty(Program.CurrentUserRole))
                {

                    return;
                }

                ConfigureInterfaceByRole();
                ConfigureNavigationPermissions();
                UpdateStatusBar();

            }
            catch (Exception ex)
            {
                ShowSecurityError($"Ошибка инициализации системы ролей: {ex.Message}");
            }
        }



        

        private void ConfigureInterfaceByRole()
        {
            bool isAdmin = (Program.CurrentUserRole == "Admin");

            // Панель администратора
            adminFunctionsPanel.Visible = isAdmin;

            if (isAdmin)
            {
                // Настройки для администратора
                this.Text = $"Обзор коллекции - {Program.CurrentUsername} (АДМИНИСТРАТОР)";
                adminFunctionsPanel.BackColor = Color.MistyRose;
                manageUsersBtn.Enabled = true;
                clearDatabaseBtn.Visible = true;
                clearDatabaseBtn.Enabled = true;
            }
            else
            {
                this.Text = $"Обзор коллекции - {Program.CurrentUsername} (Обычный доступ)";
                clearDatabaseBtn.Visible = false; // ❌ Скрываем опасную функцию
            }
        }

        private void ConfigureNavigationPermissions()
        {
            bool isAdmin = (Program.CurrentUserRole == "Admin");

            if (isAdmin)
            {
                // Админу доступны все функции
                management.Enabled = true;
                teme.Enabled = true;
                management.BackColor = SystemColors.Control;
                teme.BackColor = SystemColors.Control;
                management.Text = "Управление";
                teme.Text = "Темы";
            }
            else
            {
                // Обычному пользователю недоступны управление и темы
                management.Enabled = false;
                teme.Enabled = false;
                management.BackColor = Color.LightGray;
                teme.BackColor = Color.LightGray;
                management.Text = "❌ Управление (только для админа)";
                teme.Text = "❌ Темы (только для админа)";
            }
        }

        private void UpdateStatusBar()
        {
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
                ConfigureBackupPermissions(isAdmin);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при настройке прав доступа: {ex.Message}");
            }
        }

        private void ConfigureBackupPermissions(bool isAdmin)
        {
            if (!isAdmin)
            {
                // Обычные пользователи могут только создавать бэкапы
                restoreBackupToolStripMenuItem.Enabled = false;
                restoreBackupToolStripMenuItem.Text = "❌ Восстановить из бэкапа (только для админа)";
            }
            else

            {   // Админам доступны все функции
                restoreBackupToolStripMenuItem.Enabled = true;
                restoreBackupToolStripMenuItem.Text = "Восстановить из бэкапа";
            }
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

        private void ShowSecurityError(string message)
        {
            Console.WriteLine($"Ошибка безопасности: {message}");
        }

        #endregion

        #region 📊 ДАННЫЕ И ИНТЕРФЕЙС

        private void ConfigureGrid()
        {
            stampsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            stampsGrid.ReadOnly = true;
            stampsGrid.BackgroundColor = SystemColors.Control;
            stampsGrid.BorderStyle = BorderStyle.Fixed3D;
            stampsGrid.AllowUserToAddRows = false;
            stampsGrid.AllowUserToDeleteRows = false;
            stampsGrid.AllowUserToResizeRows = false;
            stampsGrid.RowHeadersVisible = false;
            stampsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void LoadAllStamps()
        {
            try
            {
                stampsData = dbHelper.GetAllStampsWithFullInfo();

                if (stampsData != null && stampsData.Rows.Count > 0)
                {
                    stampsGrid.DataSource = stampsData;
                    ConfigureGridColumns();
                    UpdateStatusLabel(stampsData.Rows.Count);
                    ClearLocationInfo();
                }
                else
                {
                    stampsGrid.DataSource = CreateEmptyDataTable();
                    UpdateStatusLabel(0);
                    ClearLocationInfo();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке коллекции: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                stampsGrid.DataSource = CreateEmptyDataTable();
                UpdateStatusLabel(0);
                ClearLocationInfo();
            }
        }

        private DataTable CreateEmptyDataTable()
        {
            DataTable emptyTable = new DataTable();
            emptyTable.Columns.Add("StampId", typeof(int));
            emptyTable.Columns.Add("CatalogNumber", typeof(string));
            emptyTable.Columns.Add("SeriesNumber", typeof(string));
            emptyTable.Columns.Add("SeriesTheme", typeof(string));
            emptyTable.Columns.Add("YearOfIssue", typeof(int));
            emptyTable.Columns.Add("Color", typeof(string));
            emptyTable.Columns.Add("Width", typeof(string));
            emptyTable.Columns.Add("Height", typeof(decimal));
            emptyTable.Columns.Add("Price", typeof(decimal));
            emptyTable.Columns.Add("CountryName", typeof(string));
            emptyTable.Columns.Add("ThemeName", typeof(string));
            return emptyTable;
        }

        private void ConfigureGridColumns()
        {
            if (stampsGrid.Columns.Count > 0)
            {
                stampsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                var columnMappings = new Dictionary<string, string>
                {
                    {"StampId", "ID марки"},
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
                    if (stampsGrid.Columns.Contains(mapping.Key))
                    {
                        stampsGrid.Columns[mapping.Key].HeaderText = mapping.Value;
                    }
                }

                if (stampsGrid.Columns.Contains("Price"))
                {
                    stampsGrid.Columns["Price"].DefaultCellStyle.Format = "N2";
                    stampsGrid.Columns["Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                var numericColumns = new[] { "StampId", "YearOfIssue", "Width", "Height" };
                foreach (var colName in numericColumns)
                {
                    if (stampsGrid.Columns.Contains(colName))
                    {
                        stampsGrid.Columns[colName].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                }

                if (stampsGrid.Columns.Contains("StampId"))
                {
                    stampsGrid.Columns["StampId"].DisplayIndex = 0;
                }
                if (stampsGrid.Columns.Contains("CatalogNumber"))
                {
                    stampsGrid.Columns["CatalogNumber"].DisplayIndex = 1;
                }
            }
        }

        private void UpdateStatusLabel(int rowCount)
        {
            statusStrip.Items.Clear();

            ToolStripStatusLabel countLabel = new ToolStripStatusLabel();
            countLabel.Text = $"📊 Всего марок в коллекции: {rowCount}";
            countLabel.Font = new Font("Microsoft Sans Serif", 9, FontStyle.Bold);
            countLabel.ForeColor = Color.DarkBlue;
            statusStrip.Items.Add(countLabel);

            // Добавляем информацию о правах доступа
            ToolStripStatusLabel rightsLabel = new ToolStripStatusLabel();
            if (Program.CurrentUserRole == "Admin")
            {
                rightsLabel.Text = "⚙️ Администратор - Полный доступ";
                rightsLabel.ForeColor = Color.DarkRed;
                rightsLabel.Font = new Font(statusStrip.Font, FontStyle.Bold);
            }
            else
            {
                rightsLabel.Text = "👤 Пользователь - Просмотр только";
                rightsLabel.ForeColor = Color.DarkBlue;
            }
            statusStrip.Items.Add(rightsLabel);

            ToolStripStatusLabel updateLabel = new ToolStripStatusLabel();
            updateLabel.Text = $"🕐 Обновлено: {DateTime.Now:HH:mm:ss}";
            updateLabel.Font = new Font("Microsoft Sans Serif", 8);
            updateLabel.ForeColor = Color.Gray;
            updateLabel.Alignment = ToolStripItemAlignment.Right;
            statusStrip.Items.Add(updateLabel);
        }

        #endregion

        #region 📍 ИНФОРМАЦИЯ О МЕСТОПОЛОЖЕНИИ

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
                    locationInfoLabel.Text = "🔍 Выберите марку для просмотра положения";
                    locationInfoLabel.BackColor = Color.LightYellow;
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

            bool hasLocation = false;

            if (location["VolumeNumber"] != DBNull.Value)
            {
                sb.Append($"Том {location["VolumeNumber"]}");
                hasLocation = true;
            }

            if (location["PageNumber"] != DBNull.Value && (int)location["PageNumber"] > 0)
            {
                sb.Append($", Страница {location["PageNumber"]}");
                hasLocation = true;
            }

            if (location["PositionOnPage"] != DBNull.Value && !string.IsNullOrEmpty(location["PositionOnPage"].ToString()))
            {
                sb.Append($", Позиция {location["PositionOnPage"]}");
                hasLocation = true;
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

            if (!hasLocation)
            {
                sb.Append("Марка не размещена в коллекции");
            }

            return sb.ToString();
        }

        private void ClearLocationInfo()
        {
            locationInfoLabel.Text = "🔍 Выберите марку для просмотра положения в коллекции";
            locationInfoLabel.BackColor = Color.LightYellow;
        }

        #endregion

        #region 🔄 AUTOBACKUP МЕТОДЫ



        private void CreateBackupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateBackup();
        }

        private void RestoreBackupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Проверяем права доступа
            if (Program.CurrentUserRole != "Admin")
            {
                MessageBox.Show("❌ Доступ запрещен. Только администраторы могут восстанавливать базу данных из бэкапа.",
                    "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            RestoreFromBackup();
        }

        private void BackupHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowBackupHistory();
        }

        private void CreateBackup()
        {
            try
            {
                string backupPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "StampsCollection_Backups");

                var result = MessageBox.Show(
                    "📋 Вы собираетесь создать резервную копию всей коллекции марок.\n\n" +
                    "📂 Бэкап будет сохранен в папку:\n" +
                    $"   • Рабочий стол\\StampsCollection_Backups\n\n" +
                    "Бэкап содержит:\n" +
                    "• Все марки и их данные\n" +
                    "• Информацию о местоположениях\n" +
                    "• Темы и страны\n" +
                    "• Разделы и тома\n\n" +
                    "Продолжить?",
                    "Создание резервной копии",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button1);

                if (result == DialogResult.Yes)
                {
                    Cursor = Cursors.WaitCursor;
                    createBackupToolStripMenuItem.Enabled = false;

                    bool success = backupManager.CreateFullBackup();

                    Cursor = Cursors.Default;
                    createBackupToolStripMenuItem.Enabled = true;

                    if (success)
                    {
                        MessageBox.Show(
                            "✅ Резервная копия коллекции успешно создана!\n\n" +
                            $"📂 Файл сохранен в:\n{backupPath}",
                            "Успех",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        UpdateStatusWithBackupInfo();
                    }
                    else
                    {
                        MessageBox.Show("❌ Не удалось создать резервную копию", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                createBackupToolStripMenuItem.Enabled = true;
                MessageBox.Show($"❌ Ошибка при создании бэкапа: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RestoreFromBackup()
        {
            try
            {
                // ✅ Проверяем права доступа
                if (Program.CurrentUserRole != "Admin")
                {
                    MessageBox.Show("❌ Доступ запрещен. Только администраторы могут восстанавливать базу данных из бэкапа.",
                        "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string selectedFile = null;

                // ✅ Создаем диалог в отдельном блоке
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "SQL files (*.sql)|*.sql|All files (*.*)|*.*";
                    openFileDialog.Title = "Выберите файл резервной копии";

                    string backupDir = backupManager.GetBackupDirectory();
                    if (Directory.Exists(backupDir))
                    {
                        openFileDialog.InitialDirectory = backupDir;
                    }
                    else
                    {
                        openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    }

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        selectedFile = openFileDialog.FileName;
                    }
                    else
                    {
                        return; // Пользователь отменил выбор
                    }
                } // ✅ Диалог будет правильно disposed здесь

                // ✅ Проверяем, что файл выбран
                if (string.IsNullOrEmpty(selectedFile) || !File.Exists(selectedFile))
                {
                    MessageBox.Show("Файл не выбран или не существует", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // ✅ Подтверждение восстановления
                var result = MessageBox.Show(
                    "⚠️ ВНИМАНИЕ!\n\n" +
                    "Восстановление из бэкапа ПЕРЕЗАПИШЕТ все текущие данные.\n" +
                    "Все изменения, сделанные после создания этого бэкапа, будут утеряны.\n\n" +
                    $"📁 Файл: {Path.GetFileName(selectedFile)}\n\n" +
                    "Вы уверены, что хотите продолжить?",
                    "Подтверждение восстановления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (result == DialogResult.Yes)
                {
                    Cursor = Cursors.WaitCursor;
                    try
                    {
                        bool success = backupManager.RestoreBackup(selectedFile);

                        if (success)
                        {
                            MessageBox.Show("✅ База данных успешно восстановлена!\n\nПриложение будет перезапущено.",
                                "Восстановление завершено",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            Application.Restart();
                            Environment.Exit(0);
                        }
                        else
                        {
                            MessageBox.Show("❌ Ошибка при восстановлении базы данных", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    finally
                    {
                        Cursor = Cursors.Default;
                    }
                }
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show($"❌ Ошибка при восстановлении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowBackupHistory()
        {
            try
            {
                string history = backupManager.GetBackupHistory();

                using (Form historyForm = new Form())
                {
                    historyForm.Text = "📊 История резервных копий";
                    historyForm.Size = new Size(700, 500);
                    historyForm.StartPosition = FormStartPosition.CenterParent;
                    historyForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                    historyForm.MaximizeBox = false;

                    TextBox textBox = new TextBox();
                    textBox.Multiline = true;
                    textBox.ReadOnly = true;
                    textBox.ScrollBars = ScrollBars.Both;
                    textBox.Dock = DockStyle.Fill;
                    textBox.Font = new Font("Consolas", 9);
                    textBox.Text = history;

                    Button closeButton = new Button();
                    closeButton.Text = "Закрыть";
                    closeButton.Size = new Size(100, 30);
                    closeButton.Location = new Point(300, 420);
                    closeButton.Anchor = AnchorStyles.Bottom;
                    closeButton.Click += (s, e) => historyForm.Close();

                    historyForm.Controls.Add(textBox);
                    historyForm.Controls.Add(closeButton);

                    historyForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при получении истории бэкапов: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateStatusWithBackupInfo()
        {
            string lastBackupInfo = backupManager.GetLastBackupInfo();
            if (lastBackupInfo != "Бэкапы не найдены")
            {
                UpdateStatusLabel(stampsData?.Rows.Count ?? 0);
            }
        }

        #endregion

        #region 🗑️ УПРАВЛЕНИЕ БАЗОЙ ДАННЫХ

        private void ClearDatabase()
        {
            //  Проверяем права доступа
            if (Program.CurrentUserRole != "Admin")
            {
                MessageBox.Show("❌ Доступ запрещен. Только администраторы могут очищать базу данных.",
                    "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = MessageBox.Show(
                "ВНИМАНИЕ! Вы собираетесь полностью очистить всю базу данных.\n\n" +
                "Это действие удалит ВСЕ марки из коллекции и не может быть отменено!\n\n" +
                "Вы уверены, что хотите продолжить?",
                "Подтверждение очистки базы данных",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                bool success = dbHelper.ClearAllStamps();
                if (success)
                {
                    MessageBox.Show("База данных успешно очищена!", "Успех",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAllStamps();
                }
                else
                {
                    MessageBox.Show("Ошибка при очистке базы данных!", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region 🚀 НАВИГАЦИЯ

        private void ShowForm(Form form)
        {
            form.Show();
            this.Hide();
        }

        private void main_Click(object sender, EventArgs e)
        {
            ShowForm(new Form1());
        }

        private void management_Click(object sender, EventArgs e)
        {
            // Проверяем права доступа
            if (Program.CurrentUserRole != "Admin")
            {
                MessageBox.Show("❌ Доступ запрещен. Только администраторы могут открывать форму управления.",
                    "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ShowForm(new managment());
        }

        private void teme_Click(object sender, EventArgs e)
        {
            // Проверяем права доступа
            if (Program.CurrentUserRole != "Admin")
            {
                MessageBox.Show("❌ Доступ запрещен. Только администраторы могут открывать форму тем.",
                    "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ShowForm(new teme());
        }

        private void Serch_Click(object sender, EventArgs e)
        {
            // Поиск доступен всем пользователям
            ShowForm(new serch());
        }

        private void obzor_Click(object sender, EventArgs e)
        {
            // Уже на форме обзора
        }

        #endregion

        #region ⚙️ УТИЛИТЫ

        private void StartAutoRefresh()
        {
            refreshTimer = new Timer();
            refreshTimer.Interval = 30000; // 30 секунд
            refreshTimer.Tick += (s, e) => LoadAllStamps();
            refreshTimer.Start();
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #endregion

        #region 📝 ОБРАБОТЧИКИ СОБЫТИЙ

        private void obzor_Load(object sender, EventArgs e)
        {
            UpdateStatusWithBackupInfo();
            UpdateButtonLayout();
        }

        private void obzor_FormClosing(object sender, FormClosingEventArgs e)
        {
            refreshTimer?.Stop();
        }

        private void obzor_Resize(object sender, EventArgs e)
        {
            UpdateButtonLayout();
        }

        private void refreshBtn_Click(object sender, EventArgs e)
        {
            LoadAllStamps();
        }

        private void stampsGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (stampsGrid.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = stampsGrid.SelectedRows[0];
                ShowStampLocationInfo(selectedRow);
            }
        }

        private void stampsGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && stampsGrid.Rows[e.RowIndex].DataBoundItem != null)
            {
                DataGridViewRow row = stampsGrid.Rows[e.RowIndex];
                ShowDetailedStampInfo(row);
            }
        }

        private void clearDatabaseBtn_Click(object sender, EventArgs e)
        {
            ClearDatabase();
        }

        private void UpdateButtonLayout()
        {
            int groupBoxWidth = groupBox1.Width;
            int buttonWidth = Math.Min(230, (groupBoxWidth - 50) / 5);
            int spacing = (groupBoxWidth - (buttonWidth * 5)) / 6;

            if (spacing < 5) spacing = 5;

            main.Size = new Size(buttonWidth, 23);
            main.Location = new Point(spacing, 19);

            management.Size = new Size(buttonWidth, 23);
            management.Location = new Point(spacing * 2 + buttonWidth, 19);

            teme.Size = new Size(buttonWidth, 23);
            teme.Location = new Point(spacing * 3 + buttonWidth * 2, 19);

            Serch.Size = new Size(buttonWidth, 23);
            Serch.Location = new Point(spacing * 4 + buttonWidth * 3, 19);

            obzorBtn.Size = new Size(buttonWidth, 23);
            obzorBtn.Location = new Point(spacing * 5 + buttonWidth * 4, 19);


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

                        MessageBox.Show(details, $"📋 Детальная информация - {catalogNumber}",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при получении информации о марке: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string FormatDetailedStampInfo(DataRow stamp, DataTable locationInfo)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("🏷️ ДЕТАЛЬНАЯ ИНФОРМАЦИЯ О МАРКЕ");
            sb.AppendLine("════════════════════════════════");
            sb.AppendLine();

            // Основная информация
            sb.AppendLine("📊 ОСНОВНЫЕ ДАННЫЕ:");
            sb.AppendLine($"   • ID марки: {stamp["StampId"]}");
            sb.AppendLine($"   • Каталожный номер: {stamp["CatalogNumber"]}");

            if (stamp["SeriesTheme"] != DBNull.Value && !string.IsNullOrEmpty(stamp["SeriesTheme"].ToString()))
                sb.AppendLine($"   • Тема серии: {stamp["SeriesTheme"]}");

            if (stamp["SeriesNumber"] != DBNull.Value && !string.IsNullOrEmpty(stamp["SeriesNumber"].ToString()))
                sb.AppendLine($"   • Номер серии: {stamp["SeriesNumber"]}");

            if (stamp["YearOfIssue"] != DBNull.Value)
                sb.AppendLine($"   • Год выпуска: {stamp["YearOfIssue"]}");

            if (stamp["Color"] != DBNull.Value && !string.IsNullOrEmpty(stamp["Color"].ToString()))
                sb.AppendLine($"   • Цвет: {stamp["Color"]}");

            if (stamp["Width"] != DBNull.Value && stamp["Height"] != DBNull.Value)
                sb.AppendLine($"   • Размеры: {stamp["Width"]} x {stamp["Height"]} мм");

            if (stamp["Price"] != DBNull.Value)
                sb.AppendLine($"   • Оценочная стоимость: {Convert.ToDecimal(stamp["Price"]):N2} руб.");

            sb.AppendLine($"   • Страна: {stamp["CountryName"]}");
            sb.AppendLine($"   • Тематика: {stamp["ThemeName"]}");

            // Информация о положении
            sb.AppendLine();
            sb.AppendLine("📚 МЕСТОПОЛОЖЕНИЕ В КОЛЛЕКЦИИ:");

            if (locationInfo != null && locationInfo.Rows.Count > 0)
            {
                DataRow location = locationInfo.Rows[0];
                bool hasLocation = false;

                if (location["VolumeNumber"] != DBNull.Value)
                {
                    sb.AppendLine($"   • Том: {location["VolumeNumber"]}");
                    hasLocation = true;
                }

                if (location["PageNumber"] != DBNull.Value && (int)location["PageNumber"] > 0)
                {
                    sb.AppendLine($"   • Страница: {location["PageNumber"]}");
                    hasLocation = true;
                }

                if (location["PositionOnPage"] != DBNull.Value && !string.IsNullOrEmpty(location["PositionOnPage"].ToString()))
                {
                    sb.AppendLine($"   • Позиция: {location["PositionOnPage"]}");
                    hasLocation = true;
                }

                if (location["SectionTitle"] != DBNull.Value)
                    sb.AppendLine($"   • Раздел: {location["SectionTitle"]}");

                if (!hasLocation)
                {
                    sb.AppendLine("   • ❌ Марка не размещена в коллекции");
                }
                else
                {
                    sb.AppendLine("   • ✅ Марка размещена в коллекции");
                }
            }
            else
            {
                sb.AppendLine("   • ❌ Информация о местоположении отсутствует");
            }

            return sb.ToString();
        }

        #endregion

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}