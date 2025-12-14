using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace stamps
{
    public partial class LocationManagementForm : Form
    {
        private DatabaseHelper dbHelper;

        public LocationManagementForm()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            InitializeForm();
        }

        private void InitializeForm()
        {
            ConfigureControls();
            LoadData();
        }

        #region Form Events

        private void LocationManagementForm_Load(object sender, EventArgs e)
        {
           
        }

        private void LocationManagementForm_Resize(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized) return;

            // Обновляем размеры элементов при изменении размера формы
            titleLabel.Size = new Size(this.ClientSize.Width - 40, 25);

            if (locationsGrid != null)
            {
                locationsGrid.Size = new Size(this.ClientSize.Width - 470, this.ClientSize.Height - 150);
            }

            // Обновляем позицию кнопки закрытия
            closeButton.Location = new Point(20, this.ClientSize.Height - 40);
        }

        #endregion

        #region UI Configuration

        private void ConfigureControls()
        {
            // Настраиваем внешний вид элементов
            moveButton.FlatAppearance.BorderColor = Color.Green;
            updateButton.FlatAppearance.BorderColor = Color.Blue;
            deleteButton.FlatAppearance.BorderColor = Color.Red;
            clearButton.FlatAppearance.BorderColor = Color.Gray;
            closeButton.FlatAppearance.BorderColor = Color.SteelBlue;
        }

        #endregion

        #region Data Loading Methods

        private void LoadData()
        {
            try
            {
                // Загружаем марки
                DataTable stamps = dbHelper.GetAllStampsWithId();
                if (stamps != null && stamps.Rows.Count > 0)
                {
                    stampComboBox.DataSource = stamps;
                    stampComboBox.DisplayMember = "CatalogNumber";
                    stampComboBox.ValueMember = "StampId";
                }

                // Загружаем тома
                DataTable volumes = dbHelper.GetAllVolumesWithInfo();
                if (volumes != null && volumes.Rows.Count > 0)
                {
                    volumeComboBox.DataSource = volumes;
                    volumeComboBox.DisplayMember = "VolumeInfo";
                    volumeComboBox.ValueMember = "VolumeId";
                }

                // Загружаем текущие местоположения
                LoadLocations();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadLocations()
        {
            try
            {
                DataTable locations = dbHelper.GetAllLocationsWithDetails();
                locationsGrid.DataSource = locations;
                ConfigureLocationsGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке местоположений: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureLocationsGrid()
        {
            if (locationsGrid.Columns.Count > 0)
            {
                locationsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // Настраиваем заголовки
                if (locationsGrid.Columns.Contains("LocationId"))
                    locationsGrid.Columns["LocationId"].HeaderText = "ID положения";
                if (locationsGrid.Columns.Contains("StampId"))
                    locationsGrid.Columns["StampId"].HeaderText = "ID марки";
                if (locationsGrid.Columns.Contains("CatalogNumber"))
                    locationsGrid.Columns["CatalogNumber"].HeaderText = "Каталожный номер";
                if (locationsGrid.Columns.Contains("VolumeInfo"))
                    locationsGrid.Columns["VolumeInfo"].HeaderText = "Том";
                if (locationsGrid.Columns.Contains("PageNumber"))
                    locationsGrid.Columns["PageNumber"].HeaderText = "Страница";
                if (locationsGrid.Columns.Contains("PositionOnPage"))
                    locationsGrid.Columns["PositionOnPage"].HeaderText = "Позиция";

                // Скрываем технические ID
                if (locationsGrid.Columns.Contains("LocationId"))
                    locationsGrid.Columns["LocationId"].Visible = false;
                if (locationsGrid.Columns.Contains("StampId"))
                    locationsGrid.Columns["StampId"].Visible = false;
                if (locationsGrid.Columns.Contains("VolumeId"))
                    locationsGrid.Columns["VolumeId"].Visible = false;
            }
        }

        #endregion

        #region Event Handlers

        private void stampComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (stampComboBox.SelectedValue != null)
            {
                try
                {
                    int stampId = GetSelectedStampId();
                    UpdateCurrentLocation(stampId);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при получении ID марки: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void moveButton_Click(object sender, EventArgs e)
        {
            MoveOrUpdateLocation(false);
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            MoveOrUpdateLocation(true);
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            DeleteLocation();
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            ClearInputFields();
            SetEditMode(false);
            locationsGrid.ClearSelection();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void locationsGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (locationsGrid.SelectedRows.Count > 0)
            {
                DataGridViewRow row = locationsGrid.SelectedRows[0];
                FillFormFromRow(row);
                SetEditMode(true);
            }
        }

        private void locationsGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = locationsGrid.Rows[e.RowIndex];
                FillFormFromRow(row);
                SetEditMode(true);
            }
        }

        #endregion

        #region Location Management Methods

        private void UpdateCurrentLocation(int stampId)
        {
            try
            {
                DataTable currentLocation = dbHelper.GetCurrentLocationByStampId(stampId);
                if (currentLocation != null && currentLocation.Rows.Count > 0)
                {
                    DataRow location = currentLocation.Rows[0];
                    string locationInfo = $"Том: {location["VolumeInfo"]}, Страница: {location["PageNumber"]}, Позиция: {location["PositionOnPage"]}";
                    currentLocationLabel.Text = $"Текущее местоположение: {locationInfo}";
                    currentLocationLabel.BackColor = Color.LightGreen;
                }
                else
                {
                    currentLocationLabel.Text = "Текущее местоположение: не размещена";
                    currentLocationLabel.BackColor = Color.LightCoral;
                }
            }
            catch (Exception ex)
            {
                currentLocationLabel.Text = "Текущее местоположение: ошибка загрузки";
                currentLocationLabel.BackColor = Color.LightCoral;
            }
        }

        private void MoveOrUpdateLocation(bool isUpdate)
        {
            try
            {
                if (!ValidateInput())
                    return;

                if (isUpdate && locationsGrid.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Выберите положение для обновления!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int stampId = GetSelectedStampId();
                int volumeId = GetSelectedVolumeId();
                int pageNumber = int.Parse(pageTextBox.Text);
                string position = positionTextBox.Text.Trim();

                bool success;

                if (isUpdate)
                {
                    DataGridViewRow selectedRow = locationsGrid.SelectedRows[0];
                    int locationId = Convert.ToInt32(selectedRow.Cells["LocationId"].Value);
                    success = dbHelper.UpdateLocation(locationId, volumeId, pageNumber, position);
                }
                else
                {
                    // Проверяем, существует ли уже местоположение для этой марки
                    bool locationExists = dbHelper.LocationExistsForStamp(stampId);

                    if (locationExists)
                    {
                        // Обновляем существующее местоположение
                        success = dbHelper.UpdateStampLocation(stampId, volumeId, pageNumber, position);
                    }
                    else
                    {
                        // Добавляем новое местоположение
                        success = dbHelper.AddLocation(stampId, volumeId, pageNumber, position);
                    }
                }

                if (success)
                {
                    string message = isUpdate ? "✅ Положение марки успешно обновлено!" : "✅ Местоположение марки успешно сохранено!";
                    MessageBox.Show(message, "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearInputFields();
                    LoadLocations();
                    UpdateCurrentLocation(stampId);
                    SetEditMode(false);
                }
                else
                {
                    MessageBox.Show("❌ Ошибка при сохранении местоположения!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении местоположения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteLocation()
        {
            try
            {
                if (locationsGrid.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Выберите положение для удаления!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataGridViewRow selectedRow = locationsGrid.SelectedRows[0];
                int locationId = Convert.ToInt32(selectedRow.Cells["LocationId"].Value);
                string catalogNumber = selectedRow.Cells["CatalogNumber"].Value.ToString();
                string volumeInfo = selectedRow.Cells["VolumeInfo"].Value.ToString();
                int pageNumber = Convert.ToInt32(selectedRow.Cells["PageNumber"].Value);
                string position = selectedRow.Cells["PositionOnPage"].Value.ToString();

                DialogResult result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить положение марки {catalogNumber}?\n\n" +
                    $"Том: {volumeInfo}\n" +
                    $"Страница: {pageNumber}\n" +
                    $"Позиция: {position}",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    bool success = dbHelper.DeleteLocation(locationId);

                    if (success)
                    {
                        MessageBox.Show("✅ Положение успешно удалено!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputFields();
                        LoadLocations();

                        if (stampComboBox.SelectedValue != null)
                        {
                            int stampId = GetSelectedStampId();
                            UpdateCurrentLocation(stampId);
                        }

                        SetEditMode(false);
                    }
                    else
                    {
                        MessageBox.Show("❌ Ошибка при удалении положения!", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении положения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Helper Methods

        private int GetSelectedStampId()
        {
            if (stampComboBox.SelectedValue is DataRowView rowView)
            {
                return Convert.ToInt32(rowView["StampId"]);
            }
            else
            {
                return Convert.ToInt32(stampComboBox.SelectedValue);
            }
        }

        private int GetSelectedVolumeId()
        {
            if (volumeComboBox.SelectedValue is DataRowView rowView)
            {
                return Convert.ToInt32(rowView["VolumeId"]);
            }
            else
            {
                return Convert.ToInt32(volumeComboBox.SelectedValue);
            }
        }

        private void FillFormFromRow(DataGridViewRow row)
        {
            try
            {
                // Заполняем поля выбранным положением с правильным преобразованием
                if (row.Cells["StampId"].Value != null)
                {
                    int stampId = Convert.ToInt32(row.Cells["StampId"].Value);

                    // Находим соответствующий элемент в ComboBox
                    foreach (DataRowView item in stampComboBox.Items)
                    {
                        if (Convert.ToInt32(item["StampId"]) == stampId)
                        {
                            stampComboBox.SelectedItem = item;
                            break;
                        }
                    }
                }

                if (row.Cells["VolumeId"].Value != null)
                {
                    int volumeId = Convert.ToInt32(row.Cells["VolumeId"].Value);

                    // Находим соответствующий элемент в ComboBox
                    foreach (DataRowView item in volumeComboBox.Items)
                    {
                        if (Convert.ToInt32(item["VolumeId"]) == volumeId)
                        {
                            volumeComboBox.SelectedItem = item;
                            break;
                        }
                    }
                }

                if (row.Cells["PageNumber"].Value != null)
                {
                    pageTextBox.Text = row.Cells["PageNumber"].Value.ToString();
                }

                if (row.Cells["PositionOnPage"].Value != null)
                {
                    positionTextBox.Text = row.Cells["PositionOnPage"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при заполнении формы: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetEditMode(bool isEdit)
        {
            moveButton.Enabled = !isEdit;
            moveButton.BackColor = isEdit ? Color.LightGray : Color.LightGreen;

            updateButton.Enabled = isEdit;
            deleteButton.Enabled = isEdit;
        }

        private bool ValidateInput()
        {
            if (stampComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите марку!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                stampComboBox.Focus();
                return false;
            }

            if (volumeComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите том!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                volumeComboBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(pageTextBox.Text))
            {
                MessageBox.Show("Введите номер страницы!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                pageTextBox.Focus();
                return false;
            }

            if (!int.TryParse(pageTextBox.Text, out int page) || page <= 0)
            {
                MessageBox.Show("Номер страницы должен быть положительным числом!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                pageTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(positionTextBox.Text))
            {
                MessageBox.Show("Введите положение на странице!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                positionTextBox.Focus();
                return false;
            }

            return true;
        }

        private void ClearInputFields()
        {
            pageTextBox.Clear();
            positionTextBox.Clear();

            if (volumeComboBox.Items.Count > 0)
                volumeComboBox.SelectedIndex = 0;
        }

        #endregion
    }
}