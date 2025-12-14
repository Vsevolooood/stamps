using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace stamps
{
    public partial class teme : Form
    {
        private string connectionString = "server=localhost;database=stamp_collection;uid=root;pwd=1234;";

        // Классы для хранения данных в ListBox
        public class ThemeItem
        {
            public int ThemeId { get; set; }
            public string Name { get; set; }
            public override string ToString() => $"{ThemeId}: {Name}";
        }

        public class CountryItem
        {
            public int CountryId { get; set; }
            public string Name { get; set; }
            public override string ToString() => $"{CountryId}: {Name}";
        }

        public class VolumeItem
        {
            public int VolumeId { get; set; }
            public int Number { get; set; }
            public string SectionTitle { get; set; }
            public string ThemeName { get; set; }
            public string CountryName { get; set; }
            public override string ToString() => $"Том {Number}: {ThemeName} - {CountryName} ({SectionTitle})";
        }

        public class SectionItem
        {
            public int SectionId { get; set; }
            public int Number { get; set; }
            public string Title { get; set; }
            public override string ToString() => $"{Number}: {Title}";
        }

        public teme()
        {
            InitializeComponent();
            ConfigureNavigationButtons();
        }

        #region Form Events

        private void teme_Load(object sender, EventArgs e)
        {
            LoadThemesAndCountries();
            LoadSections();
            LoadVolumes();
            LoadComboBoxData();
        }

        private void teme_Resize(object sender, EventArgs e)
        {
            UpdateButtonLayout();
        }

        #endregion

        #region Navigation Methods

        private void main_Click(object sender, EventArgs e)
        {
            ShowForm(new Form1());
        }

        private void management_Click(object sender, EventArgs e)
        {
            ShowForm(new managment());
        }

        private void Serch_Click(object sender, EventArgs e)
        {
            ShowForm(new serch());
        }

        private void obzor_Click(object sender, EventArgs e)
        {
            ShowForm(new obzor());
        }

        private void ShowForm(Form form)
        {
            form.Show();
            this.Hide();
        }

        #endregion

        #region UI Configuration

        private void ConfigureNavigationButtons()
        {


            // Настраиваем кнопки удаления
            btnDeleteTheme.BackColor = Color.LightCoral;
            btnDeleteTheme.ForeColor = Color.DarkRed;
            btnDeleteTheme.FlatStyle = FlatStyle.Flat;
            btnDeleteTheme.FlatAppearance.BorderColor = Color.Red;

            btnDeleteCountry.BackColor = Color.LightCoral;
            btnDeleteCountry.ForeColor = Color.DarkRed;
            btnDeleteCountry.FlatStyle = FlatStyle.Flat;
            btnDeleteCountry.FlatAppearance.BorderColor = Color.Red;

            btnDeleteAll.BackColor = Color.IndianRed;
            btnDeleteAll.ForeColor = Color.White;
            btnDeleteAll.FlatStyle = FlatStyle.Flat;
            btnDeleteAll.FlatAppearance.BorderColor = Color.DarkRed;

            // Настраиваем кнопки для томов
            btnAddVolume.BackColor = Color.LightGreen;
            btnAddVolume.ForeColor = Color.DarkGreen;
            btnAddVolume.FlatStyle = FlatStyle.Flat;
            btnAddVolume.FlatAppearance.BorderColor = Color.Green;

            btnDeleteVolume.BackColor = Color.LightCoral;
            btnDeleteVolume.ForeColor = Color.DarkRed;
            btnDeleteVolume.FlatStyle = FlatStyle.Flat;
            btnDeleteVolume.FlatAppearance.BorderColor = Color.Red;

            // Настраиваем кнопки для разделов
            btnAddSection.BackColor = Color.LightGreen;
            btnAddSection.ForeColor = Color.DarkGreen;
            btnAddSection.FlatStyle = FlatStyle.Flat;
            btnAddSection.FlatAppearance.BorderColor = Color.Green;

            btnDeleteSection.BackColor = Color.LightCoral;
            btnDeleteSection.ForeColor = Color.DarkRed;
            btnDeleteSection.FlatStyle = FlatStyle.Flat;
            btnDeleteSection.FlatAppearance.BorderColor = Color.Red;
        }

        private void UpdateButtonLayout()
        {
            // Адаптивное расположение кнопок в зависимости от ширины формы
            int groupBoxWidth = groupBox1.Width;
            int buttonWidth = Math.Min(230, (groupBoxWidth - 50) / 5);
            int spacing = (groupBoxWidth - (buttonWidth * 5)) / 6;

            if (spacing < 5) spacing = 5;

            // Обновляем размеры и позиции кнопок
            Control[] navigationButtons = { main, management, button1, Serch, obzor };
            for (int i = 0; i < navigationButtons.Length; i++)
            {
                if (navigationButtons[i] != null)
                {
                    navigationButtons[i].Size = new Size(buttonWidth, 23);
                    navigationButtons[i].Location = new Point(spacing * (i + 1) + buttonWidth * i, 19);
                }
            }
        }

        #endregion

        #region Data Loading Methods

        private void LoadThemesAndCountries()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    // Загрузка тем
                    string themesQuery = "SELECT ThemeId, Name FROM Themes ORDER BY ThemeId";
                    MySqlCommand themesCmd = new MySqlCommand(themesQuery, connection);
                    MySqlDataReader themesReader = themesCmd.ExecuteReader();

                    lstThemes.Items.Clear();
                    while (themesReader.Read())
                    {
                        lstThemes.Items.Add(new ThemeItem
                        {
                            ThemeId = themesReader.GetInt32("ThemeId"),
                            Name = themesReader.GetString("Name")
                        });
                    }
                    themesReader.Close();

                    // Загрузка стран
                    string countriesQuery = "SELECT CountryId, Name FROM Countries ORDER BY CountryId";
                    MySqlCommand countriesCmd = new MySqlCommand(countriesQuery, connection);
                    MySqlDataReader countriesReader = countriesCmd.ExecuteReader();

                    lstCountries.Items.Clear();
                    while (countriesReader.Read())
                    {
                        lstCountries.Items.Add(new CountryItem
                        {
                            CountryId = countriesReader.GetInt32("CountryId"),
                            Name = countriesReader.GetString("Name")
                        });
                    }
                    countriesReader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}\n\nПроверьте подключение к базе данных.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSections()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT SectionId, Number, Title FROM sections ORDER BY Number";
                    MySqlCommand cmd = new MySqlCommand(query, connection);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    lstSections.Items.Clear();
                    while (reader.Read())
                    {
                        lstSections.Items.Add(new SectionItem
                        {
                            SectionId = reader.GetInt32("SectionId"),
                            Number = reader.GetInt32("Number"),
                            Title = reader.GetString("Title")
                        });
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки разделов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadVolumes()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                        SELECT 
                            v.VolumeId,
                            v.Number,
                            s.Title as SectionTitle,
                            t.Name as ThemeName,
                            c.Name as CountryName
                        FROM volumes v
                        LEFT JOIN sections s ON v.SectionId = s.SectionId
                        LEFT JOIN themes t ON v.ThemeId = t.ThemeId
                        LEFT JOIN countries c ON v.CountryId = c.CountryId
                        ORDER BY v.Number";

                    MySqlCommand cmd = new MySqlCommand(query, connection);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    lstVolumes.Items.Clear();
                    while (reader.Read())
                    {
                        lstVolumes.Items.Add(new VolumeItem
                        {
                            VolumeId = reader.GetInt32("VolumeId"),
                            Number = reader.GetInt32("Number"),
                            SectionTitle = reader["SectionTitle"]?.ToString() ?? "Без раздела",
                            ThemeName = reader["ThemeName"]?.ToString() ?? "Без темы",
                            CountryName = reader["CountryName"]?.ToString() ?? "Без страны"
                        });
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки томов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComboBoxData()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    // Загрузка разделов для комбобокса
                    string sectionsQuery = "SELECT SectionId, Number, Title FROM sections ORDER BY Number";
                    MySqlCommand sectionsCmd = new MySqlCommand(sectionsQuery, connection);
                    MySqlDataReader sectionsReader = sectionsCmd.ExecuteReader();

                    cmbVolumeSection.Items.Clear();
                    cmbVolumeSection.Items.Add("-- Выберите раздел --");
                    while (sectionsReader.Read())
                    {
                        cmbVolumeSection.Items.Add(new
                        {
                            SectionId = sectionsReader.GetInt32("SectionId"),
                            Number = sectionsReader.GetInt32("Number"),
                            Title = sectionsReader.GetString("Title")
                        });
                    }
                    sectionsReader.Close();
                    cmbVolumeSection.DisplayMember = "Title";
                    cmbVolumeSection.ValueMember = "SectionId";
                    cmbVolumeSection.SelectedIndex = 0;

                    // Загрузка тем для комбобокса
                    string themesQuery = "SELECT ThemeId, Name FROM Themes ORDER BY Name";
                    MySqlCommand themesCmd = new MySqlCommand(themesQuery, connection);
                    MySqlDataReader themesReader = themesCmd.ExecuteReader();

                    cmbVolumeTheme.Items.Clear();
                    cmbVolumeTheme.Items.Add("-- Выберите тему --");
                    while (themesReader.Read())
                    {
                        cmbVolumeTheme.Items.Add(new
                        {
                            ThemeId = themesReader.GetInt32("ThemeId"),
                            Name = themesReader.GetString("Name")
                        });
                    }
                    themesReader.Close();
                    cmbVolumeTheme.DisplayMember = "Name";
                    cmbVolumeTheme.ValueMember = "ThemeId";
                    cmbVolumeTheme.SelectedIndex = 0;

                    // Загрузка стран для комбобокса
                    string countriesQuery = "SELECT CountryId, Name FROM Countries ORDER BY Name";
                    MySqlCommand countriesCmd = new MySqlCommand(countriesQuery, connection);
                    MySqlDataReader countriesReader = countriesCmd.ExecuteReader();

                    cmbVolumeCountry.Items.Clear();
                    cmbVolumeCountry.Items.Add("-- Выберите страну --");
                    while (countriesReader.Read())
                    {
                        cmbVolumeCountry.Items.Add(new
                        {
                            CountryId = countriesReader.GetInt32("CountryId"),
                            Name = countriesReader.GetString("Name")
                        });
                    }
                    countriesReader.Close();
                    cmbVolumeCountry.DisplayMember = "Name";
                    cmbVolumeCountry.ValueMember = "CountryId";
                    cmbVolumeCountry.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Theme Methods

        private void btnAddTheme_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtThemeId.Text))
            {
                MessageBox.Show("Введите ID темы", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtThemeId.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNewTheme.Text))
            {
                MessageBox.Show("Введите название темы", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewTheme.Focus();
                return;
            }

            if (!int.TryParse(txtThemeId.Text, out int themeId))
            {
                MessageBox.Show("ID темы должен быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtThemeId.Focus();
                return;
            }

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "INSERT INTO Themes (ThemeId, Name) VALUES (@ThemeId, @Name)";
                    MySqlCommand cmd = new MySqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@ThemeId", themeId);
                    cmd.Parameters.AddWithValue("@Name", txtNewTheme.Text.Trim());
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Тема успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtThemeId.Clear();
                    txtNewTheme.Clear();
                    LoadThemesAndCountries();
                    LoadComboBoxData();
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062) 
                {
                    MessageBox.Show("Тема с таким ID уже существует в базе данных", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show($"Ошибка добавления темы: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteTheme_Click(object sender, EventArgs e)
        {
            if (lstThemes.SelectedItem == null)
            {
                MessageBox.Show("Выберите тему для удаления", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ThemeItem selectedTheme = (ThemeItem)lstThemes.SelectedItem;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить тему?\n\n" +
                $"ID: {selectedTheme.ThemeId}\n" +
                $"Название: {selectedTheme.Name}\n\n" +
                $"ВНИМАНИЕ: Это действие может затронуть связанные марки!",
                "Подтверждение удаления темы",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection connection = new MySqlConnection(connectionString))
                    {
                        connection.Open();

                        // Сначала проверяем, есть ли марки с этой темой
                        string checkQuery = "SELECT COUNT(*) FROM Stamps WHERE StampThemeId = @ThemeId";
                        MySqlCommand checkCmd = new MySqlCommand(checkQuery, connection);
                        checkCmd.Parameters.AddWithValue("@ThemeId", selectedTheme.ThemeId);
                        int stampCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (stampCount > 0)
                        {
                            var confirmDelete = MessageBox.Show(
                                $"Найдено {stampCount} марок с этой темой.\n" +
                                $"При удалении темы у этих марок будет установлено значение NULL для темы.\n\n" +
                                $"Продолжить удаление?",
                                "Обнаружены связанные марки",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning);

                            if (confirmDelete != DialogResult.Yes)
                                return;
                        }

                        // Проверяем, используется ли тема в томах
                        string checkVolumesQuery = "SELECT COUNT(*) FROM volumes WHERE ThemeId = @ThemeId";
                        MySqlCommand checkVolumesCmd = new MySqlCommand(checkVolumesQuery, connection);
                        checkVolumesCmd.Parameters.AddWithValue("@ThemeId", selectedTheme.ThemeId);
                        int volumesCount = Convert.ToInt32(checkVolumesCmd.ExecuteScalar());

                        if (volumesCount > 0)
                        {
                            var confirmDelete = MessageBox.Show(
                                $"Найдено {volumesCount} томов с этой темой.\n" +
                                $"При удалении темы у этих томов будет установлено значение NULL для темы.\n\n" +
                                $"Продолжить удаление?",
                                "Обнаружены связанные тома",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning);

                            if (confirmDelete != DialogResult.Yes)
                                return;
                        }

                        // Удаляем тему
                        string deleteQuery = "DELETE FROM Themes WHERE ThemeId = @ThemeId";
                        MySqlCommand deleteCmd = new MySqlCommand(deleteQuery, connection);
                        deleteCmd.Parameters.AddWithValue("@ThemeId", selectedTheme.ThemeId);
                        int rowsAffected = deleteCmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Тема успешно удалена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadThemesAndCountries();
                            LoadComboBoxData();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении темы: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region Country Methods

        private void btnAddCountry_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCountryId.Text))
            {
                MessageBox.Show("Введите ID страны", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCountryId.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNewCountry.Text))
            {
                MessageBox.Show("Введите название страны", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewCountry.Focus();
                return;
            }

            if (!int.TryParse(txtCountryId.Text, out int countryId))
            {
                MessageBox.Show("ID страны должен быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCountryId.Focus();
                return;
            }

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "INSERT INTO Countries (CountryId, Name) VALUES (@CountryId, @Name)";
                    MySqlCommand cmd = new MySqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@CountryId", countryId);
                    cmd.Parameters.AddWithValue("@Name", txtNewCountry.Text.Trim());
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Страна успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtCountryId.Clear();
                    txtNewCountry.Clear();
                    LoadThemesAndCountries();
                    LoadComboBoxData();
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062) // Duplicate entry
                {
                    MessageBox.Show("Страна с таким ID уже существует в базе данных", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show($"Ошибка добавления страны: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteCountry_Click(object sender, EventArgs e)
        {
            if (lstCountries.SelectedItem == null)
            {
                MessageBox.Show("Выберите страну для удаления", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CountryItem selectedCountry = (CountryItem)lstCountries.SelectedItem;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить страну?\n\n" +
                $"ID: {selectedCountry.CountryId}\n" +
                $"Название: {selectedCountry.Name}\n\n" +
                $"ВНИМАНИЕ: Это действие может затронуть связанные марки!",
                "Подтверждение удаления страны",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection connection = new MySqlConnection(connectionString))
                    {
                        connection.Open();

                        // Сначала проверяем, есть ли марки с этой страной
                        string checkQuery = "SELECT COUNT(*) FROM Stamps WHERE CountryId = @CountryId";
                        MySqlCommand checkCmd = new MySqlCommand(checkQuery, connection);
                        checkCmd.Parameters.AddWithValue("@CountryId", selectedCountry.CountryId);
                        int stampCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (stampCount > 0)
                        {
                            var confirmDelete = MessageBox.Show(
                                $"Найдено {stampCount} марок с этой страной.\n" +
                                $"При удалении страны у этих марок будет установлено значение NULL для страны.\n\n" +
                                $"Продолжить удаление?",
                                "Обнаружены связанные марки",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning);

                            if (confirmDelete != DialogResult.Yes)
                                return;
                        }

                        // Проверяем, используется ли страна в томах
                        string checkVolumesQuery = "SELECT COUNT(*) FROM volumes WHERE CountryId = @CountryId";
                        MySqlCommand checkVolumesCmd = new MySqlCommand(checkVolumesQuery, connection);
                        checkVolumesCmd.Parameters.AddWithValue("@CountryId", selectedCountry.CountryId);
                        int volumesCount = Convert.ToInt32(checkVolumesCmd.ExecuteScalar());

                        if (volumesCount > 0)
                        {
                            var confirmDelete = MessageBox.Show(
                                $"Найдено {volumesCount} томов с этой страной.\n" +
                                $"При удалении страны у этих томов будет установлено значение NULL для страны.\n\n" +
                                $"Продолжить удаление?",
                                "Обнаружены связанные тома",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning);

                            if (confirmDelete != DialogResult.Yes)
                                return;
                        }

                        // Удаляем страну
                        string deleteQuery = "DELETE FROM Countries WHERE CountryId = @CountryId";
                        MySqlCommand deleteCmd = new MySqlCommand(deleteQuery, connection);
                        deleteCmd.Parameters.AddWithValue("@CountryId", selectedCountry.CountryId);
                        int rowsAffected = deleteCmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Страна успешно удалена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadThemesAndCountries();
                            LoadComboBoxData();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении страны: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region Delete All Method

        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "ВНИМАНИЕ! Вы собираетесь удалить ВСЕ темы и страны из базы данных.\n\n" +
                "Это действие:\n" +
                "• Удалит все темы\n" +
                "• Удалит все страны\n" +
                "• У марок установит NULL для темы и страны\n" +
                "• У томов установит NULL для темы и страны\n\n" +
                "Действие необратимо! Вы уверены, что хотите продолжить?",
                "Подтверждение полного удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection connection = new MySqlConnection(connectionString))
                    {
                        connection.Open();

                        // Проверяем, есть ли марки
                        string checkStampsQuery = "SELECT COUNT(*) FROM Stamps";
                        MySqlCommand checkStampsCmd = new MySqlCommand(checkStampsQuery, connection);
                        int stampCount = Convert.ToInt32(checkStampsCmd.ExecuteScalar());

                        // Проверяем, есть ли тома
                        string checkVolumesQuery = "SELECT COUNT(*) FROM volumes";
                        MySqlCommand checkVolumesCmd = new MySqlCommand(checkVolumesQuery, connection);
                        int volumesCount = Convert.ToInt32(checkVolumesCmd.ExecuteScalar());

                        if (stampCount > 0 || volumesCount > 0)
                        {
                            var confirmDelete = MessageBox.Show(
                                $"В базе данных найдено:\n" +
                                $"- {stampCount} марок\n" +
                                $"- {volumesCount} томов\n\n" +
                                $"При удалении тем и стран у всех марок и томов будут установлены значения NULL.\n\n" +
                                $"Продолжить удаление?",
                                "Обнаружены связанные данные",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning);

                            if (confirmDelete != DialogResult.Yes)
                                return;
                        }

                        // Удаляем все темы и страны
                        string deleteThemesQuery = "DELETE FROM Themes";
                        string deleteCountriesQuery = "DELETE FROM Countries";

                        MySqlCommand deleteThemesCmd = new MySqlCommand(deleteThemesQuery, connection);
                        MySqlCommand deleteCountriesCmd = new MySqlCommand(deleteCountriesQuery, connection);

                        int themesDeleted = deleteThemesCmd.ExecuteNonQuery();
                        int countriesDeleted = deleteCountriesCmd.ExecuteNonQuery();

                        MessageBox.Show(
                            $"Удаление завершено!\n\n" +
                            $"Удалено тем: {themesDeleted}\n" +
                            $"Удалено стран: {countriesDeleted}",
                            "Успех",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        LoadThemesAndCountries();
                        LoadComboBoxData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region Section Methods

        private void btnAddSection_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSectionNumber.Text))
            {
                MessageBox.Show("Введите номер раздела", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSectionNumber.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSectionTitle.Text))
            {
                MessageBox.Show("Введите название раздела", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSectionTitle.Focus();
                return;
            }

            if (!int.TryParse(txtSectionNumber.Text, out int sectionNumber))
            {
                MessageBox.Show("Номер раздела должен быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSectionNumber.Focus();
                return;
            }

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    // Проверяем, существует ли раздел с таким номером
                    string checkQuery = "SELECT COUNT(*) FROM sections WHERE Number = @Number";
                    MySqlCommand checkCmd = new MySqlCommand(checkQuery, connection);
                    checkCmd.Parameters.AddWithValue("@Number", sectionNumber);
                    int existingCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (existingCount > 0)
                    {
                        MessageBox.Show("Раздел с таким номером уже существует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Добавляем раздел
                    string insertQuery = "INSERT INTO sections (Number, Title) VALUES (@Number, @Title)";
                    MySqlCommand insertCmd = new MySqlCommand(insertQuery, connection);
                    insertCmd.Parameters.AddWithValue("@Number", sectionNumber);
                    insertCmd.Parameters.AddWithValue("@Title", txtSectionTitle.Text.Trim());

                    int rowsAffected = insertCmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Раздел успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearSectionFields();
                        LoadSections();
                        LoadComboBoxData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении раздела: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteSection_Click(object sender, EventArgs e)
        {
            if (lstSections.SelectedItem == null)
            {
                MessageBox.Show("Выберите раздел для удаления", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SectionItem selectedSection = (SectionItem)lstSections.SelectedItem;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить раздел?\n\n" +
                $"Номер: {selectedSection.Number}\n" +
                $"Название: {selectedSection.Title}\n\n" +
                $"ВНИМАНИЕ: Это действие может затронуть связанные тома!",
                "Подтверждение удаления раздела",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection connection = new MySqlConnection(connectionString))
                    {
                        connection.Open();

                        // Сначала проверяем, есть ли тома в этом разделе
                        string checkQuery = "SELECT COUNT(*) FROM volumes WHERE SectionId = @SectionId";
                        MySqlCommand checkCmd = new MySqlCommand(checkQuery, connection);
                        checkCmd.Parameters.AddWithValue("@SectionId", selectedSection.SectionId);
                        int volumesCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (volumesCount > 0)
                        {
                            var confirmDelete = MessageBox.Show(
                                $"Найдено {volumesCount} томов в этом разделе.\n" +
                                $"При удалении раздела у этих томов будет установлено значение NULL для раздела.\n\n" +
                                $"Продолжить удаление?",
                                "Обнаружены связанные тома",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning);

                            if (confirmDelete != DialogResult.Yes)
                                return;
                        }

                        // Удаляем раздел
                        string deleteQuery = "DELETE FROM sections WHERE SectionId = @SectionId";
                        MySqlCommand deleteCmd = new MySqlCommand(deleteQuery, connection);
                        deleteCmd.Parameters.AddWithValue("@SectionId", selectedSection.SectionId);
                        int rowsAffected = deleteCmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Раздел успешно удален!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadSections();
                            LoadComboBoxData();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении раздела: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearSectionFields()
        {
            txtSectionNumber.Clear();
            txtSectionTitle.Clear();
        }

        #endregion

        #region Volume Methods

        private void btnAddVolume_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtVolumeNumber.Text))
            {
                MessageBox.Show("Введите номер тома", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVolumeNumber.Focus();
                return;
            }

            if (!int.TryParse(txtVolumeNumber.Text, out int volumeNumber))
            {
                MessageBox.Show("Номер тома должен быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtVolumeNumber.Focus();
                return;
            }

            if (cmbVolumeSection.SelectedIndex == 0)
            {
                MessageBox.Show("Выберите раздел", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbVolumeSection.Focus();
                return;
            }

            if (cmbVolumeTheme.SelectedIndex == 0)
            {
                MessageBox.Show("Выберите тему", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbVolumeTheme.Focus();
                return;
            }

            if (cmbVolumeCountry.SelectedIndex == 0)
            {
                MessageBox.Show("Выберите страну", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbVolumeCountry.Focus();
                return;
            }

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    // Проверяем, существует ли том с таким номером
                    string checkQuery = "SELECT COUNT(*) FROM volumes WHERE Number = @Number";
                    MySqlCommand checkCmd = new MySqlCommand(checkQuery, connection);
                    checkCmd.Parameters.AddWithValue("@Number", volumeNumber);
                    int existingCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (existingCount > 0)
                    {
                        MessageBox.Show("Том с таким номером уже существует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Получаем ID выбранных элементов
                    dynamic selectedSection = cmbVolumeSection.SelectedItem;
                    dynamic selectedTheme = cmbVolumeTheme.SelectedItem;
                    dynamic selectedCountry = cmbVolumeCountry.SelectedItem;

                    int sectionId = selectedSection.SectionId;
                    int themeId = selectedTheme.ThemeId;
                    int countryId = selectedCountry.CountryId;

                    // Добавляем том
                    string insertQuery = @"
                        INSERT INTO volumes (Number, SectionId, ThemeId, CountryId) 
                        VALUES (@Number, @SectionId, @ThemeId, @CountryId)";

                    MySqlCommand insertCmd = new MySqlCommand(insertQuery, connection);
                    insertCmd.Parameters.AddWithValue("@Number", volumeNumber);
                    insertCmd.Parameters.AddWithValue("@SectionId", sectionId);
                    insertCmd.Parameters.AddWithValue("@ThemeId", themeId);
                    insertCmd.Parameters.AddWithValue("@CountryId", countryId);

                    int rowsAffected = insertCmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Том успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearVolumeFields();
                        LoadVolumes();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении тома: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteVolume_Click(object sender, EventArgs e)
        {
            if (lstVolumes.SelectedItem == null)
            {
                MessageBox.Show("Выберите том для удаления", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            VolumeItem selectedVolume = (VolumeItem)lstVolumes.SelectedItem;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить том?\n\n" +
                $"Номер: {selectedVolume.Number}\n" +
                $"Тема: {selectedVolume.ThemeName}\n" +
                $"Страна: {selectedVolume.CountryName}\n\n" +
                $"ВНИМАНИЕ: Это действие может затронуть связанные марки!",
                "Подтверждение удаления тома",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection connection = new MySqlConnection(connectionString))
                    {
                        connection.Open();

                        // Сначала проверяем, есть ли марки в этом томе
                        string checkQuery = "SELECT COUNT(*) FROM locations WHERE VolumeId = @VolumeId";
                        MySqlCommand checkCmd = new MySqlCommand(checkQuery, connection);
                        checkCmd.Parameters.AddWithValue("@VolumeId", selectedVolume.VolumeId);
                        int locationCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (locationCount > 0)
                        {
                            var confirmDelete = MessageBox.Show(
                                $"Найдено {locationCount} марок в этом томе.\n" +
                                $"При удалении тома эти марки потеряют информацию о местоположении.\n\n" +
                                $"Продолжить удаление?",
                                "Обнаружены марки в томе",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning);

                            if (confirmDelete != DialogResult.Yes)
                                return;
                        }

                        // Удаляем том
                        string deleteQuery = "DELETE FROM volumes WHERE VolumeId = @VolumeId";
                        MySqlCommand deleteCmd = new MySqlCommand(deleteQuery, connection);
                        deleteCmd.Parameters.AddWithValue("@VolumeId", selectedVolume.VolumeId);
                        int rowsAffected = deleteCmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Том успешно удален!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadVolumes();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении тома: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearVolumeFields()
        {
            txtVolumeNumber.Clear();
            cmbVolumeSection.SelectedIndex = 0;
            cmbVolumeTheme.SelectedIndex = 0;
            cmbVolumeCountry.SelectedIndex = 0;
        }

        #endregion

        #region Show Stamps Methods

        private void btnShowStampsByTheme_Click(object sender, EventArgs e)
        {
            if (lstThemes.SelectedItem == null)
            {
                MessageBox.Show("Выберите тему из списка", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ThemeItem selectedTheme = (ThemeItem)lstThemes.SelectedItem;
            ShowStampsWindow stampsForm = new ShowStampsWindow("theme", selectedTheme.ThemeId, selectedTheme.Name);
            stampsForm.Show();
        }

        private void btnShowStampsByCountry_Click(object sender, EventArgs e)
        {
            if (lstCountries.SelectedItem == null)
            {
                MessageBox.Show("Выберите страну из списка", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CountryItem selectedCountry = (CountryItem)lstCountries.SelectedItem;
            ShowStampsWindow stampsForm = new ShowStampsWindow("country", selectedCountry.CountryId, selectedCountry.Name);
            stampsForm.Show();
        }

        #endregion

        #region Empty Methods (for compatibility)

        private void button6_Click(object sender, EventArgs e) { }
        private void button7_Click(object sender, EventArgs e) { }
        private void art_Click(object sender, EventArgs e) { }
        private void button5_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }

        #endregion
    }
}