using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace stamps
{
    public partial class ShowStampsWindow : Form
    {
        private string connectionString = "server=localhost;database=stamp_collection;uid=root;pwd=1234;";
        private string filterType;
        private int filterId;
        private string filterName;

        private DataGridView dataGridView1;
        private Label lblTitle;
        private Button btnClose;

        public ShowStampsWindow(string type, int id, string name)
        {
            filterType = type;
            filterId = id;
            filterName = name;
            InitializeComponent();
            LoadStamps();
        }

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            // dataGridView1
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 50);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(860, 400);
            this.dataGridView1.TabIndex = 0;

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.Location = new System.Drawing.Point(12, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(57, 20);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Марки";

            // btnClose
            this.btnClose.Location = new System.Drawing.Point(750, 460);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(122, 30);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // ShowStampsWindow
            this.ClientSize = new System.Drawing.Size(884, 501);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dataGridView1);
            this.Name = "ShowStampsWindow";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Просмотр марок";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadStamps()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "";
                    if (filterType == "theme")
                    {
                        query = @"SELECT 
                                s.StampId as 'ID',
                                s.CatalogNumber as 'Каталожный номер',
                                c.Name as 'Страна',
                                s.SeriesNumber as 'Номер серии',
                                s.SeriesTheme as 'Тема серии',
                                s.YearOfIssue as 'Год выпуска',
                                s.Color as 'Цвет',
                                CONCAT(s.Width, 'x', s.Height) as 'Размер',
                                s.Price as 'Цена',
                                l.PageNumber as 'Страница',
                                l.PositionOnPage as 'Позиция'
                          FROM Stamps s
                          JOIN Countries c ON s.CountryId = c.CountryId
                          LEFT JOIN Locations l ON s.StampId = l.StampId
                          WHERE s.StampThemeId = @FilterId
                          ORDER BY s.YearOfIssue DESC";
                    }
                    else if (filterType == "country")
                    {
                        query = @"SELECT 
                                s.StampId as 'ID',
                                s.CatalogNumber as 'Каталожный номер',
                                t.Name as 'Тема',
                                s.SeriesNumber as 'Номер серии',
                                s.SeriesTheme as 'Тема серии',
                                s.YearOfIssue as 'Год выпуска',
                                s.Color as 'Цвет',
                                CONCAT(s.Width, 'x', s.Height) as 'Размер',
                                s.Price as 'Цена',
                                l.PageNumber as 'Страница',
                                l.PositionOnPage as 'Позиция'
                          FROM Stamps s
                          JOIN Themes t ON s.StampThemeId = t.ThemeId
                          LEFT JOIN Locations l ON s.StampId = l.StampId
                          WHERE s.CountryId = @FilterId
                          ORDER BY s.YearOfIssue DESC";
                    }

                    MySqlCommand cmd = new MySqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@FilterId", filterId);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;
                    lblTitle.Text = $"Марки {(filterType == "theme" ? "темы" : "страны")}: {filterName} (найдено: {dataTable.Rows.Count})";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки марок: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}