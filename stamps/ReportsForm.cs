using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace stamps
{
    public partial class ReportsForm : Form
    {
        private DatabaseHelper dbHelper;

        public ReportsForm()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            InitializeForm();
        }

        private void InitializeForm()
        {
            ConfigureControls();
        }

        #region Form Events

        private void ReportsForm_Load(object sender, EventArgs e)
        {
      
        }

        #endregion

        #region UI Configuration

        private void ConfigureControls()
        {
            // Настраиваем внешний вид элементов
            generateButton.FlatAppearance.BorderColor = Color.Blue;
            exportButton.FlatAppearance.BorderColor = Color.Green;
            closeButton.FlatAppearance.BorderColor = Color.SteelBlue;

            // Настраиваем DataGridView
            reportGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            reportGrid.ReadOnly = true;
            reportGrid.BackgroundColor = SystemColors.Control;
            reportGrid.BorderStyle = BorderStyle.Fixed3D;
            reportGrid.AllowUserToAddRows = false;
            reportGrid.AllowUserToDeleteRows = false;
            reportGrid.AllowUserToResizeRows = false;
            reportGrid.RowHeadersVisible = false;
        }

        #endregion

        #region Event Handlers

        private void reportTypeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateFilterVisibility();
        }

        private void filterTextBox_Enter(object sender, EventArgs e)
        {
            placeholderLabel.Visible = false;
        }

        private void filterTextBox_Leave(object sender, EventArgs e)
        {
            UpdatePlaceholderVisibility();
        }

        private void filterTextBox_TextChanged(object sender, EventArgs e)
        {
            UpdatePlaceholderVisibility();
        }

        private void generateButton_Click(object sender, EventArgs e)
        {
            GenerateReport();
        }

        private void exportButton_Click(object sender, EventArgs e)
        {
            ExportToCsv();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region Filter Management

        private void UpdateFilterVisibility()
        {
            bool showFilter = reportTypeComboBox.SelectedIndex == 2; // "Справка о странах по темам"
            filterLabel.Visible = showFilter;
            filterTextBox.Visible = showFilter;

            if (showFilter)
            {
                filterTextBox.Text = "";
                UpdatePlaceholderVisibility();
            }
            else
            {
                placeholderLabel.Visible = false;
            }
        }

        private void UpdatePlaceholderVisibility()
        {
            placeholderLabel.Visible = filterTextBox.Visible && string.IsNullOrEmpty(filterTextBox.Text);
        }

        #endregion

        #region Report Generation

        private void GenerateReport()
        {
            try
            {
                DataTable reportData = GetReportData();

                if (reportData != null && reportData.Rows.Count > 0)
                {
                    reportGrid.DataSource = reportData;
                    exportButton.Enabled = true;
                    UpdateTitleWithStats(reportData.Rows.Count);
                }
                else
                {
                    reportGrid.DataSource = null;
                    exportButton.Enabled = false;
                    ShowNoDataMessage();
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Ошибка при генерации отчета: {ex.Message}");
            }
        }

        private DataTable GetReportData()
        {
            string reportType = reportTypeComboBox.SelectedItem?.ToString();

            switch (reportType)
            {
                case "Количество и названия тем и стран по разделам":
                    return dbHelper.GetThemesAndCountriesBySectionReport();
                case "Количество марок каждой страны для каждой темы":
                    return dbHelper.GetStampsCountByCountryAndThemeReport();
                case "Справка о странах по темам":
                    return dbHelper.GetCountriesByTheme(filterTextBox.Text.Trim());
                default:
                    return null;
            }
        }

        private void UpdateTitleWithStats(int rowCount)
        {
            titleLabel.Text = $"📊 Отчеты по коллекции марок - Найдено записей: {rowCount}";
        }

        private void ShowNoDataMessage()
        {
            MessageBox.Show("Нет данных для отображения", "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #endregion

        #region Export Methods

        private void ExportToCsv()
        {
            try
            {
                if (reportGrid.DataSource == null)
                {
                    MessageBox.Show("Нет данных для экспорта!", "Внимание",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "CSV files (*.csv)|*.csv";
                    saveFileDialog.Title = "Экспорт отчета в CSV";
                    saveFileDialog.FileName = GenerateFileName();

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        ExportDataToCsv((DataTable)reportGrid.DataSource, saveFileDialog.FileName);
                        ShowExportSuccessMessage();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Ошибка при экспорте: {ex.Message}");
            }
        }

        private string GenerateFileName()
        {
            string reportType = reportTypeComboBox.SelectedItem?.ToString();
            string baseName = reportType?.Replace(" ", "_") ?? "Отчет";
            return $"{baseName}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
        }

        private void ExportDataToCsv(DataTable dataTable, string filePath)
        {
            StringBuilder csvContent = new StringBuilder();

            // Заголовки
            string[] columnNames = new string[dataTable.Columns.Count];
            for (int i = 0; i < dataTable.Columns.Count; i++)
            {
                columnNames[i] = dataTable.Columns[i].ColumnName;
            }
            csvContent.AppendLine(string.Join(";", columnNames));

            // Данные
            foreach (DataRow row in dataTable.Rows)
            {
                string[] fields = new string[row.ItemArray.Length];
                for (int i = 0; i < row.ItemArray.Length; i++)
                {
                    fields[i] = EscapeCsvField(row[i].ToString());
                }
                csvContent.AppendLine(string.Join(";", fields));
            }

            System.IO.File.WriteAllText(filePath, csvContent.ToString(), Encoding.UTF8);
        }

        private string EscapeCsvField(string field)
        {
            if (field.Contains(";") || field.Contains("\"") || field.Contains("\n") || field.Contains("\r"))
            {
                return $"\"{field.Replace("\"", "\"\"")}\"";
            }
            return field;
        }

        private void ShowExportSuccessMessage()
        {
            MessageBox.Show("Отчет успешно экспортирован!", "Успех",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion
    }
}