using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace stamps
{
    public partial class managment : Form
    {
        private DatabaseHelper dbHelper;

        public managment()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = SystemColors.Control;
            LoadComboBoxData();
            UpdateManagementLayout();
            UpdateButtonLayout();
        }

        #region Event Handlers

        private void managment_Load(object sender, EventArgs e)
        {
            UpdateManagementLayout();
            UpdateButtonLayout();
        }

        private void managment_Resize(object sender, EventArgs e)
        {
            UpdateButtonLayout();
            UpdateManagementLayout();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            AddStamp();
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            DeleteStamp();
        }

        private void locationManagementButton_Click(object sender, EventArgs e)
        {
            ShowLocationManagementForm();
        }

        private void main_Click(object sender, EventArgs e)
        {
            ShowForm(new Form1());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ShowForm(new teme());
        }

        private void Serch_Click(object sender, EventArgs e)
        {
            ShowForm(new serch());
        }

        private void obzor_Click(object sender, EventArgs e)
        {
            ShowForm(new obzor());
        }

        #endregion

        #region Navigation Methods

        private void ShowForm(Form form)
        {
            form.Show();
            this.Hide();
        }

        private void ShowLocationManagementForm()
        {
            LocationManagementForm locationForm = new LocationManagementForm();
            locationForm.FormClosed += (s, args) => this.Show();
            locationForm.Show();
            this.Hide();
        }

        #endregion

        #region Data Methods

        private void LoadComboBoxData()
        {
            try
            {
                // Загружаем темы
                DataTable themes = dbHelper.GetThemes();
                if (themes != null && themes.Rows.Count > 0)
                {
                    themeComboBox.DataSource = themes;
                    themeComboBox.DisplayMember = "Name";
                    themeComboBox.ValueMember = "ThemeId";
                    themeComboBox.SelectedIndex = 0;
                }

                // Загружаем страны
                DataTable countries = dbHelper.GetCountries();
                if (countries != null && countries.Rows.Count > 0)
                {
                    countryComboBox.DataSource = countries;
                    countryComboBox.DisplayMember = "Name";
                    countryComboBox.ValueMember = "CountryId";
                    countryComboBox.SelectedIndex = 0;
                }

                // Загружаем тома из базы данных
                DataTable volumes = dbHelper.GetAllVolumesWithInfo();
                if (volumes != null && volumes.Rows.Count > 0)
                {
                    volumeComboBox.DataSource = volumes;
                    volumeComboBox.DisplayMember = "VolumeInfo";
                    volumeComboBox.ValueMember = "VolumeId";
                    volumeComboBox.SelectedIndex = 0;
                }
                else
                {
                    MessageBox.Show("В базе данных нет томов. Необходимо сначала создать разделы и тома.", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке справочников: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddStamp()
        {
            try
            {
                // Проверка обязательных полей
                if (string.IsNullOrWhiteSpace(catalogNumberTextBox.Text))
                {
                    MessageBox.Show("Каталожный номер является обязательным полем!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    catalogNumberTextBox.Focus();
                    return;
                }

                // Проверяем что выбран том
                if (volumeComboBox.SelectedValue == null)
                {
                    MessageBox.Show("Выберите том для размещения марки!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Создаем новую марку
                Stamp newStamp = new Stamp
                {
                    CatalogNumber = catalogNumberTextBox.Text.Trim(),
                    SeriesNumber = seriesNumberTextBox.Text.Trim(),
                    SeriesTheme = seriesThemeTextBox.Text.Trim(),
                    YearOfIssue = string.IsNullOrWhiteSpace(yearTextBox.Text) ? (int?)null : int.Parse(yearTextBox.Text),
                    Color = colorTextBox.Text.Trim(),
                    Width = widthTextBox.Text.Trim(),
                    Height = string.IsNullOrWhiteSpace(heightTextBox.Text) ? (decimal?)null : decimal.Parse(heightTextBox.Text),
                    Price = string.IsNullOrWhiteSpace(priceTextBox.Text) ? (decimal?)null : decimal.Parse(priceTextBox.Text),
                    StampThemeId = (int)themeComboBox.SelectedValue,
                    CountryId = (int)countryComboBox.SelectedValue
                };

                // Добавляем марку в базу данных
                bool success = dbHelper.AddStamp(newStamp);

                if (success)
                {
                    // Если марка успешно добавлена, добавляем информацию о местоположении
                    int stampId = dbHelper.GetStampIdByCatalogNumber(newStamp.CatalogNumber);

                    if (stampId != -1)
                    {
                        bool locationAdded = false;

                        // Проверяем, указаны ли данные о местоположении
                        bool hasPageNumber = !string.IsNullOrWhiteSpace(pageNumberTextBox.Text);
                        bool hasPosition = !string.IsNullOrWhiteSpace(positionTextBox.Text);

                        if (hasPageNumber || hasPosition)
                        {
                            int volumeId = (int)volumeComboBox.SelectedValue;
                            int pageNumber = hasPageNumber ? int.Parse(pageNumberTextBox.Text) : 0;
                            string position = hasPosition ? positionTextBox.Text.Trim() : "";

                            // Проверяем существование тома
                            if (dbHelper.VolumeExists(volumeId))
                            {
                                bool locationSuccess = dbHelper.AddLocation(stampId, volumeId, pageNumber, position);

                                if (locationSuccess)
                                {
                                    locationAdded = true;
                                    string volumeInfo = volumeComboBox.Text;
                                    MessageBox.Show($"✅ Марка успешно добавлена с информацией о местоположении!\n\n" +
                                                  $"📘 {volumeInfo}\n" +
                                                  $"📄 Страница: {(hasPageNumber ? pageNumber.ToString() : "не указана")}\n" +
                                                  $"📍 Позиция: {(hasPosition ? position : "не указана")}\n\n" +
                                                  $"🆔 ID марки: {stampId}", "Успех",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else
                                {
                                    MessageBox.Show($"✅ Марка успешно добавлена, но возникла ошибка при сохранении местоположения.\n\n🆔 ID марки: {stampId}",
                                        "Успех с предупреждением",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                            }
                            else
                            {
                                MessageBox.Show($"✅ Марка успешно добавлена, но указанный том не существует в базе данных.\n\n🆔 ID марки: {stampId}",
                                    "Успех с предупреждением",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }

                        if (!locationAdded)
                        {
                            MessageBox.Show($"✅ Марка успешно добавлена!\n\n🆔 ID марки: {stampId}", "Успех",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                        MessageBox.Show("✅ Марка успешно добавлена! ID марки был сгенерирован автоматически.", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    ClearInputFields();
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Проверьте правильность ввода числовых значений (год, высота, цена, номер страницы)!",
                    "Ошибка формата", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении марки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteStamp()
        {
            try
            {
                string stampIdText = deleteStampIdTextBox.Text.Trim();

                if (string.IsNullOrWhiteSpace(stampIdText))
                {
                    MessageBox.Show("Введите ID марки для удаления!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    deleteStampIdTextBox.Focus();
                    return;
                }

                if (!int.TryParse(stampIdText, out int stampId))
                {
                    MessageBox.Show("ID марки должен быть числом!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    deleteStampIdTextBox.Focus();
                    return;
                }

                // Проверяем существование марки
                if (!dbHelper.StampExistsById(stampId))
                {
                    MessageBox.Show("Марка с указанным ID не найдена!\n\nID марки генерируется автоматически при добавлении.\nДля просмотра ID используйте функцию поиска или обзора.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить марку с ID {stampId}?\n\nЭто действие также удалит всю информацию о местоположении этой марки.",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    bool success = dbHelper.DeleteStampById(stampId);

                    if (success)
                    {
                        MessageBox.Show("✅ Марка успешно удалена!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        deleteStampIdTextBox.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении марки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputFields()
        {
            catalogNumberTextBox.Clear();
            seriesNumberTextBox.Clear();
            seriesThemeTextBox.Clear();
            yearTextBox.Clear();
            colorTextBox.Clear();
            widthTextBox.Clear();
            heightTextBox.Clear();
            priceTextBox.Clear();
            pageNumberTextBox.Clear();
            positionTextBox.Clear();

            // Устанавливаем комбобоксы на первый элемент
            if (themeComboBox.Items.Count > 0)
                themeComboBox.SelectedIndex = 0;
            if (countryComboBox.Items.Count > 0)
                countryComboBox.SelectedIndex = 0;
            if (volumeComboBox.Items.Count > 0)
                volumeComboBox.SelectedIndex = 0;
        }

        #endregion

        #region Layout Methods

        private void UpdateButtonLayout()
        {
            if (groupBox1 == null) return;

            int groupBoxWidth = groupBox1.Width;
            int buttonWidth = Math.Min(230, (groupBoxWidth - 50) / 5);
            int spacing = (groupBoxWidth - (buttonWidth * 5)) / 6;

            if (spacing < 5) spacing = 5;

            // Обновляем размеры и позиции кнопок навигации
            Control[] navigationButtons = { main, management, button1, Serch, obzor };
            for (int i = 0; i < navigationButtons.Length; i++)
            {
                if (navigationButtons[i] != null)
                {
                    navigationButtons[i].Size = new Size(buttonWidth, 23);
                    navigationButtons[i].Location = new Point(spacing * (i + 1) + buttonWidth * i, 11);
                }
            }
        }

        private void UpdateManagementLayout()
        {
            if (addGroupBox == null || deleteGroupBox == null) return;

            int formWidth = this.ClientSize.Width;
            int formHeight = this.ClientSize.Height;

            // Расчет ширины групп с минимальными ограничениями
            int groupWidth = Math.Max(400, (formWidth - 60) / 2);
            int groupHeight = Math.Max(450, formHeight - 150);

            // Обновляем размеры и позиции
            addGroupBox.Size = new Size(groupWidth, groupHeight);
            deleteGroupBox.Size = new Size(groupWidth, groupHeight);
            deleteGroupBox.Location = new Point(formWidth - groupWidth - 20, 100);

            // Обновляем размеры внутренних элементов
            UpdateGroupBoxElements(addGroupBox, groupWidth);
            UpdateGroupBoxElements(deleteGroupBox, groupWidth);
        }

        private void UpdateGroupBoxElements(GroupBox groupBox, int groupWidth)
        {
            int textBoxWidth = Math.Max(150, groupWidth - 190);
            int buttonWidth = Math.Max(300, groupWidth - 40);

            foreach (Control control in groupBox.Controls)
            {
                if (control is TextBox || control is ComboBox)
                {
                    // Для полей ввода и комбобоксов сохраняем позицию X, обновляем ширину
                    int originalX = control.Location.X;
                    control.Width = textBoxWidth;
                    control.Location = new Point(originalX, control.Location.Y);
                }
                else if (control is Button button)
                {
                    // Для кнопок обновляем ширину
                    if (button == addButton || button == deleteButton || button == locationManagementButton)
                    {
                        int originalX = control.Location.X;
                        control.Width = buttonWidth;
                        control.Location = new Point(originalX, control.Location.Y);
                    }
                }
                else if (control is Label label)
                {
                    if (label == infoLabel)
                    {
                        // Информационную метку растягиваем
                        label.Width = buttonWidth;
                        label.Location = new Point(20, label.Location.Y);
                    }
                    else if (label.Text.Contains("📍 Местоположение"))
                    {
                        // Заголовок местоположения
                        label.Width = groupWidth - 40;
                    }
                    else if (label.Text.Contains("Например:"))
                    {
                        // Подсказку позиционируем относительно поля ввода
                        label.Location = new Point(180, label.Location.Y);
                    }
                }
            }
        }

        #endregion
    }
}