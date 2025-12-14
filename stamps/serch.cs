using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace stamps
{
    public partial class serch : Form
    {
        private DatabaseHelper dbHelper;
        private ComboBox searchTypeComboBox;
        private Button searchButton;
        private DataGridView resultsGrid;
        private ComboBox sectionComboBox;
        private ComboBox seriesComboBox;
        private ComboBox themeComboBox;
        private ComboBox sizeComboBox;
        private ComboBox locationComboBox;
        private Label titleLabel;
        private Panel criteriaPanel;

        public serch()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            InitializeCustomComponents();
            InitializeRoleSystem();
        }

        private void InitializeCustomComponents()
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = SystemColors.Control;
            this.ClientSize = new Size(1200, 700);
            this.Text = "Специализированный поиск марок";

            // Заголовок формы
            titleLabel = new Label
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                Text = "🎯 Специализированный поиск по коллекции",
                Location = new Point(20, 65),
                Size = new Size(500, 25),
                Font = new Font("Microsoft Sans Serif", 12, FontStyle.Bold),
                ForeColor = Color.DarkSlateBlue
            };

            // Группа для выбора критерия поиска
            GroupBox criteriaGroupBox = new GroupBox
            {
                Text = "Критерий поиска",
                Location = new Point(20, 100),
                Size = new Size(1160, 80),
                Font = new Font("Microsoft Sans Serif", 9, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };

            // ComboBox для типа поиска
            Label typeLabel = new Label
            {
                Text = "Критерий:",
                Location = new Point(20, 25),
                Size = new Size(80, 25),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Microsoft Sans Serif", 9)
            };

            searchTypeComboBox = new ComboBox
            {
                Location = new Point(110, 25),
                Size = new Size(300, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Microsoft Sans Serif", 9)
            };
            searchTypeComboBox.Items.AddRange(new string[] {
                "🏛️ Марки каких стран в разделе",
                "📚 В каком томе марка серии",
                "📍 Места марок по теме",
                "📏 Темы серий по размеру",
                "🌍 Страна марки по местоположению"
            });
            searchTypeComboBox.SelectedIndex = 0;
            searchTypeComboBox.SelectedIndexChanged += SearchTypeComboBox_SelectedIndexChanged;

            // Кнопка поиска
            searchButton = new Button
            {
                Text = "🔍 Найти",
                Location = new Point(430, 25),
                Size = new Size(100, 25),
                BackColor = Color.LightBlue,
                Font = new Font("Microsoft Sans Serif", 9, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };
            searchButton.Click += SearchButton_Click;

            criteriaGroupBox.Controls.AddRange(new Control[] {
                typeLabel, searchTypeComboBox, searchButton
            });

            // Панель для критериев поиска
            criteriaPanel = new Panel
            {
                Location = new Point(20, 190),
                Size = new Size(1160, 100),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightYellow
            };

            // DataGridView для результатов
            resultsGrid = new DataGridView
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Location = new Point(20, 300),
                Size = new Size(1160, 350),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                BackgroundColor = SystemColors.Control,
                BorderStyle = BorderStyle.Fixed3D,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                Font = new Font("Microsoft Sans Serif", 9),
                ScrollBars = ScrollBars.Both,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            resultsGrid.CellDoubleClick += ResultsGrid_CellDoubleClick;

            // Добавляем элементы на форму
            this.Controls.Add(titleLabel);
            this.Controls.Add(criteriaGroupBox);
            this.Controls.Add(criteriaPanel);
            this.Controls.Add(resultsGrid);

            // Инициализируем панель критериев
            UpdateCriteriaPanel();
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
                ConfigureNavigationPermissions();
                UpdateStatusBar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации системы ролей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                userInfoPanel.BackColor = Color.Lavender;
                userIconLabel.Text = "👑";
                userRoleLabel.ForeColor = Color.DarkRed;
                userNameLabel.ForeColor = Color.DarkRed;
                userRoleLabel.Font = new Font(userRoleLabel.Font, FontStyle.Bold);
            }
            else
            {
                userInfoPanel.BackColor = Color.Lavender;
                userIconLabel.Text = "👤";
                userRoleLabel.ForeColor = Color.DarkBlue;
                userNameLabel.ForeColor = Color.DarkBlue;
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

        #endregion

        #region 🔄 ОБНОВЛЕНИЕ ИНТЕРФЕЙСА

        private void SearchTypeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateCriteriaPanel();
        }

        private void UpdateCriteriaPanel()
        {
            criteriaPanel.Controls.Clear();

            string selectedCriteria = searchTypeComboBox.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedCriteria)) return;

            Label criteriaLabel = new Label
            {
                Text = $"Параметры для: {selectedCriteria}",
                Location = new Point(10, 10),
                Size = new Size(300, 20),
                Font = new Font("Microsoft Sans Serif", 9, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };
            criteriaPanel.Controls.Add(criteriaLabel);

            int yPos = 40;

            switch (selectedCriteria)
            {
                case "🏛️ Марки каких стран в разделе":
                    CreateSectionCriteria(yPos);
                    break;
                case "📚 В каком томе марка серии":
                    CreateSeriesCriteria(yPos);
                    break;
                case "📍 Места марок по теме":
                    CreateThemeCriteria(yPos);
                    break;
                case "📏 Темы серий по размеру":
                    CreateSizeCriteria(yPos);
                    break;
                case "🌍 Страна марки по местоположению":
                    CreateLocationCriteria(yPos);
                    break;
            }
        }

        private void CreateSectionCriteria(int yPos)
        {
            Label sectionLabel = new Label
            {
                Text = "Выберите раздел:",
                Location = new Point(10, yPos),
                Size = new Size(120, 25),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Microsoft Sans Serif", 9)
            };

            sectionComboBox = new ComboBox
            {
                Location = new Point(140, yPos),
                Size = new Size(300, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Microsoft Sans Serif", 9)
            };

            criteriaPanel.Controls.Add(sectionLabel);
            criteriaPanel.Controls.Add(sectionComboBox);

            LoadSections();
        }

        private void CreateSeriesCriteria(int yPos)
        {
            Label seriesLabel = new Label
            {
                Text = "Тема серии:",
                Location = new Point(10, yPos),
                Size = new Size(120, 25),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Microsoft Sans Serif", 9)
            };

            seriesComboBox = new ComboBox
            {
                Location = new Point(140, yPos),
                Size = new Size(300, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Microsoft Sans Serif", 9)
            };

            criteriaPanel.Controls.Add(seriesLabel);
            criteriaPanel.Controls.Add(seriesComboBox);

            LoadSeriesThemes();
        }

        private void CreateThemeCriteria(int yPos)
        {
            Label themeLabel = new Label
            {
                Text = "Выберите тему:",
                Location = new Point(10, yPos),
                Size = new Size(120, 25),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Microsoft Sans Serif", 9)
            };

            themeComboBox = new ComboBox
            {
                Location = new Point(140, yPos),
                Size = new Size(300, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Microsoft Sans Serif", 9)
            };

            criteriaPanel.Controls.Add(themeLabel);
            criteriaPanel.Controls.Add(themeComboBox);

            LoadThemes();
        }

        private void CreateSizeCriteria(int yPos)
        {
            Label sizeLabel = new Label
            {
                Text = "Размер марки:",
                Location = new Point(10, yPos),
                Size = new Size(120, 25),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Microsoft Sans Serif", 9)
            };

            sizeComboBox = new ComboBox
            {
                Location = new Point(140, yPos),
                Size = new Size(300, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Microsoft Sans Serif", 9)
            };

            criteriaPanel.Controls.Add(sizeLabel);
            criteriaPanel.Controls.Add(sizeComboBox);

            LoadSizes();
        }

        private void CreateLocationCriteria(int yPos)
        {
            Label locationLabel = new Label
            {
                Text = "Местоположение:",
                Location = new Point(10, yPos),
                Size = new Size(120, 25),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Microsoft Sans Serif", 9)
            };

            locationComboBox = new ComboBox
            {
                Location = new Point(140, yPos),
                Size = new Size(300, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Microsoft Sans Serif", 9)
            };

            criteriaPanel.Controls.Add(locationLabel);
            criteriaPanel.Controls.Add(locationComboBox);

            LoadLocations();
        }

        #endregion

        #region ЗАГРУЗКА ДАННЫХ

        private void LoadSections()
        {
            try
            {
                DataTable sections = dbHelper.GetSections();
                sectionComboBox.Items.Clear();
                sectionComboBox.Items.Add("-- Выберите раздел --");
                if (sections != null && sections.Rows.Count > 0)
                {
                    foreach (DataRow row in sections.Rows)
                    {
                        sectionComboBox.Items.Add(new SectionItem
                        {
                            SectionId = Convert.ToInt32(row["SectionId"]),
                            Number = Convert.ToInt32(row["Number"]),
                            Title = row["Title"].ToString()
                        });
                    }
                }
                sectionComboBox.DisplayMember = "DisplayText";
                sectionComboBox.ValueMember = "SectionId";
                sectionComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке разделов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSeriesThemes()
        {
            try
            {
                DataTable stamps = dbHelper.GetAllStampsWithFullInfo();
                seriesComboBox.Items.Clear();
                seriesComboBox.Items.Add("-- Выберите тему серии --");
                if (stamps != null && stamps.Rows.Count > 0)
                {
                    var seriesThemes = stamps.AsEnumerable()
                        .Where(row => row["SeriesTheme"] != DBNull.Value && !string.IsNullOrEmpty(row["SeriesTheme"].ToString()))
                        .Select(row => row["SeriesTheme"].ToString())
                        .Distinct()
                        .OrderBy(theme => theme);

                    foreach (string theme in seriesThemes)
                    {
                        seriesComboBox.Items.Add(theme);
                    }
                }
                seriesComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке тем серий: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadThemes()
        {
            try
            {
                DataTable themes = dbHelper.GetThemes();
                themeComboBox.Items.Clear();
                themeComboBox.Items.Add("-- Выберите тему --");
                if (themes != null && themes.Rows.Count > 0)
                {
                    foreach (DataRow row in themes.Rows)
                    {
                        themeComboBox.Items.Add(new ThemeItem
                        {
                            ThemeId = Convert.ToInt32(row["ThemeId"]),
                            Name = row["Name"].ToString()
                        });
                    }
                }
                themeComboBox.DisplayMember = "Name";
                themeComboBox.ValueMember = "ThemeId";
                themeComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке тем: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSizes()
        {
            try
            {
                sizeComboBox.Items.Clear();
                sizeComboBox.Items.Add("-- Выберите размер --");
                sizeComboBox.Items.Add("Маленькие (до 20x25 мм)");
                sizeComboBox.Items.Add("Средние (20x25 - 30x40 мм)");
                sizeComboBox.Items.Add("Большие (свыше 30x40 мм)");
                sizeComboBox.Items.Add("Квадратные");
                sizeComboBox.Items.Add("Прямоугольные");
                sizeComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке размеров: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadLocations()
        {
            try
            {
                DataTable locations = dbHelper.GetAllLocationsWithDetails();
                locationComboBox.Items.Clear();
                locationComboBox.Items.Add("-- Выберите местоположение --");
                if (locations != null && locations.Rows.Count > 0)
                {
                    foreach (DataRow row in locations.Rows)
                    {
                        locationComboBox.Items.Add(new LocationItem
                        {
                            LocationId = Convert.ToInt32(row["LocationId"]),
                            DisplayText = $"{row["VolumeInfo"]} - стр. {row["PageNumber"]} - {row["PositionOnPage"]}"
                        });
                    }
                }
                locationComboBox.DisplayMember = "DisplayText";
                locationComboBox.ValueMember = "LocationId";
                locationComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке местоположений: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region 🔍 ПОИСК И РЕЗУЛЬТАТЫ

        private void SearchButton_Click(object sender, EventArgs e)
        {
            PerformSearch();
        }

        private void PerformSearch()
        {
            try
            {
                string selectedCriteria = searchTypeComboBox.SelectedItem?.ToString();
                DataTable results = null;

                switch (selectedCriteria)
                {
                    case "🏛️ Марки каких стран в разделе":
                        results = SearchCountriesBySection();
                        break;
                    case "📚 В каком томе марка серии":
                        results = SearchVolumesBySeries();
                        break;
                    case "📍 Места марок по теме":
                        results = SearchLocationsByTheme();
                        break;
                    case "📏 Темы серий по размеру":
                        results = SearchThemesBySize();
                        break;
                    case "🌍 Страна марки по местоположению":
                        results = SearchCountryByLocation();
                        break;
                }

                DisplayResults(results);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при поиске: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable SearchCountriesBySection()
        {
            if (sectionComboBox.SelectedIndex == 0)
            {
                MessageBox.Show("Выберите раздел!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            var selectedSection = (SectionItem)sectionComboBox.SelectedItem;
            int sectionId = selectedSection.SectionId;

            // Получаем все тома этого раздела и марки в них
            DataTable volumes = dbHelper.GetVolumesBySection(sectionId);
            if (volumes == null || volumes.Rows.Count == 0)
            {
                MessageBox.Show("В выбранном разделе нет томов.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            DataTable result = new DataTable();
            result.Columns.Add("Страна", typeof(string));
            result.Columns.Add("Количество марок", typeof(int));

            // Получаем все марки и их местоположения
            DataTable allStamps = dbHelper.GetAllStampsWithFullInfo();
            DataTable allLocations = dbHelper.GetAllLocationsWithDetails();

            if (allStamps == null || allLocations == null) return result;

            // Находим марки в томах выбранного раздела
            var volumeIds = volumes.AsEnumerable()
                .Select(row => Convert.ToInt32(row["VolumeId"]))
                .ToList();

            var stampsInSection = allLocations.AsEnumerable()
                .Where(location => volumeIds.Contains(Convert.ToInt32(location["VolumeId"])))
                .Join(allStamps.AsEnumerable(),
                    location => Convert.ToInt32(location["StampId"]),
                    stamp => Convert.ToInt32(stamp["StampId"]),
                    (location, stamp) => new { Stamp = stamp })
                .GroupBy(x => x.Stamp["CountryName"].ToString())
                .Select(g => new
                {
                    Country = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count);

            foreach (var countryGroup in stampsInSection)
            {
                result.Rows.Add(countryGroup.Country, countryGroup.Count);
            }

            return result;
        }

        private DataTable SearchVolumesBySeries()
        {
            if (seriesComboBox.SelectedIndex == 0)
            {
                MessageBox.Show("Выберите тему серии!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            string selectedSeries = seriesComboBox.SelectedItem.ToString();

            DataTable result = new DataTable();
            result.Columns.Add("Том", typeof(string));
            result.Columns.Add("Раздел", typeof(string));
            result.Columns.Add("Количество марок", typeof(int));

            // Получаем все марки указанной серии и их местоположения
            DataTable allStamps = dbHelper.GetAllStampsWithFullInfo();
            DataTable allLocations = dbHelper.GetAllLocationsWithDetails();
            DataTable allVolumes = dbHelper.GetAllVolumesWithInfo();

            if (allStamps == null || allLocations == null || allVolumes == null) return result;

            var stampsInSeries = allStamps.AsEnumerable()
                .Where(stamp => stamp["SeriesTheme"] != DBNull.Value &&
                               stamp["SeriesTheme"].ToString() == selectedSeries);

            var volumesWithSeries = stampsInSeries
                .Join(allLocations.AsEnumerable(),
                    stamp => Convert.ToInt32(stamp["StampId"]),
                    location => Convert.ToInt32(location["StampId"]),
                    (stamp, location) => new { Stamp = stamp, Location = location })
                .Join(allVolumes.AsEnumerable(),
                    combined => Convert.ToInt32(combined.Location["VolumeId"]),
                    volume => Convert.ToInt32(volume["VolumeId"]),
                    (combined, volume) => new
                    {
                        VolumeInfo = volume["VolumeInfo"].ToString(),
                        Stamp = combined.Stamp
                    })
                .GroupBy(x => x.VolumeInfo)
                .Select(g => new
                {
                    Volume = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count);

            foreach (var volumeGroup in volumesWithSeries)
            {
                result.Rows.Add(volumeGroup.Volume, "Раздел из тома", volumeGroup.Count);
            }

            return result;
        }

        private DataTable SearchLocationsByTheme()
        {
            if (themeComboBox.SelectedIndex == 0)
            {
                MessageBox.Show("Выберите тему!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            var selectedTheme = (ThemeItem)themeComboBox.SelectedItem;
            int themeId = selectedTheme.ThemeId;

            DataTable result = new DataTable();
            result.Columns.Add("Местоположение", typeof(string));
            result.Columns.Add("Каталожный номер", typeof(string));
            result.Columns.Add("Тема серии", typeof(string));

            // Получаем все марки указанной темы и их местоположения
            DataTable allStamps = dbHelper.GetAllStampsWithFullInfo();
            DataTable allLocations = dbHelper.GetAllLocationsWithDetails();

            if (allStamps == null || allLocations == null) return result;

            var stampsWithTheme = allStamps.AsEnumerable()
                .Where(stamp => stamp["ThemeName"] != DBNull.Value &&
                               stamp["ThemeName"].ToString() == selectedTheme.Name);

            var locations = stampsWithTheme
                .Join(allLocations.AsEnumerable(),
                    stamp => Convert.ToInt32(stamp["StampId"]),
                    location => Convert.ToInt32(location["StampId"]),
                    (stamp, location) => new
                    {
                        Location = $"{location["VolumeInfo"]} - стр. {location["PageNumber"]} - {location["PositionOnPage"]}",
                        CatalogNumber = stamp["CatalogNumber"].ToString(),
                        SeriesTheme = stamp["SeriesTheme"] != DBNull.Value ? stamp["SeriesTheme"].ToString() : "Без серии"
                    })
                .OrderBy(x => x.Location);

            foreach (var location in locations)
            {
                result.Rows.Add(location.Location, location.CatalogNumber, location.SeriesTheme);
            }

            return result;
        }

        private DataTable SearchThemesBySize()
        {
            if (sizeComboBox.SelectedIndex == 0)
            {
                MessageBox.Show("Выберите размер!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            string selectedSize = sizeComboBox.SelectedItem.ToString();

            DataTable result = new DataTable();
            result.Columns.Add("Тема серии", typeof(string));
            result.Columns.Add("Количество марок", typeof(int));
            result.Columns.Add("Средний размер", typeof(string));

            DataTable allStamps = dbHelper.GetAllStampsWithFullInfo();

            if (allStamps == null) return result;

            var stampsWithSize = allStamps.AsEnumerable()
                .Where(stamp => MatchesSizeFilter(stamp, selectedSize) &&
                               stamp["SeriesTheme"] != DBNull.Value &&
                               !string.IsNullOrEmpty(stamp["SeriesTheme"].ToString()));

            var themeGroups = stampsWithSize
                .GroupBy(stamp => stamp["SeriesTheme"].ToString())
                .Select(g => new
                {
                    Theme = g.Key,
                    Count = g.Count(),
                    AvgSize = CalculateAverageSize(g)
                })
                .OrderByDescending(x => x.Count);

            foreach (var themeGroup in themeGroups)
            {
                result.Rows.Add(themeGroup.Theme, themeGroup.Count, themeGroup.AvgSize);
            }

            return result;
        }

        private DataTable SearchCountryByLocation()
        {
            if (locationComboBox.SelectedIndex == 0)
            {
                MessageBox.Show("Выберите местоположение!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            var selectedLocation = (LocationItem)locationComboBox.SelectedItem;
            int locationId = selectedLocation.LocationId;

            DataTable result = new DataTable();
            result.Columns.Add("Страна", typeof(string));
            result.Columns.Add("Каталожный номер", typeof(string));
            result.Columns.Add("Тема серии", typeof(string));

            // Получаем информацию о марке по местоположению
            DataTable allLocations = dbHelper.GetAllLocationsWithDetails();
            DataTable allStamps = dbHelper.GetAllStampsWithFullInfo();

            if (allLocations == null || allStamps == null) return result;

            var locationInfo = allLocations.AsEnumerable()
                .FirstOrDefault(location => Convert.ToInt32(location["LocationId"]) == locationId);

            if (locationInfo != null)
            {
                int stampId = Convert.ToInt32(locationInfo["StampId"]);
                var stampInfo = allStamps.AsEnumerable()
                    .FirstOrDefault(stamp => Convert.ToInt32(stamp["StampId"]) == stampId);

                if (stampInfo != null)
                {
                    result.Rows.Add(
                        stampInfo["CountryName"].ToString(),
                        stampInfo["CatalogNumber"].ToString(),
                        stampInfo["SeriesTheme"] != DBNull.Value ? stampInfo["SeriesTheme"].ToString() : "Без серии"
                    );
                }
            }

            return result;
        }

        private bool MatchesSizeFilter(DataRow stamp, string sizeFilter)
        {
            if (stamp["Width"] == DBNull.Value || stamp["Height"] == DBNull.Value)
                return false;

            string widthStr = stamp["Width"].ToString();
            string heightStr = stamp["Height"].ToString();

            if (decimal.TryParse(widthStr, out decimal width) &&
                decimal.TryParse(heightStr, out decimal height))
            {
                switch (sizeFilter)
                {
                    case "Маленькие (до 20x25 мм)":
                        return width <= 20 && height <= 25;
                    case "Средние (20x25 - 30x40 мм)":
                        return (width >= 20 && width <= 30) && (height >= 25 && height <= 40);
                    case "Большие (свыше 30x40 мм)":
                        return width > 30 || height > 40;
                    case "Квадратные":
                        return Math.Abs(width - height) <= 2;
                    case "Прямоугольные":
                        return Math.Abs(width - height) > 2;
                }
            }
            return false;
        }

        private string CalculateAverageSize(IGrouping<string, DataRow> stampGroup)
        {
            var stamps = stampGroup.ToList();
            decimal totalWidth = 0;
            decimal totalHeight = 0;
            int count = 0;

            foreach (var stamp in stamps)
            {
                if (stamp["Width"] != DBNull.Value && stamp["Height"] != DBNull.Value)
                {
                    if (decimal.TryParse(stamp["Width"].ToString(), out decimal width) &&
                        decimal.TryParse(stamp["Height"].ToString(), out decimal height))
                    {
                        totalWidth += width;
                        totalHeight += height;
                        count++;
                    }
                }
            }

            if (count > 0)
            {
                return $"{totalWidth / count:F1}x{totalHeight / count:F1} мм";
            }

            return "Неизвестно";
        }

        private void DisplayResults(DataTable results)
        {
            if (results != null && results.Rows.Count > 0)
            {
                resultsGrid.DataSource = results;
                ConfigureResultsGrid();
                ShowSearchStatistics(results);
            }
            else
            {
                resultsGrid.DataSource = null;
                MessageBox.Show("Ничего не найдено по заданным критериям.", "Результаты поиска",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ConfigureResultsGrid()
        {
            if (resultsGrid.Columns.Count > 0)
            {
                resultsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void ShowSearchStatistics(DataTable results)
        {
            int totalRecords = results.Rows.Count;
            string criteria = searchTypeComboBox.SelectedItem.ToString();

            titleLabel.Text = $"🎯 {criteria} - Найдено: {totalRecords} записей";
        }

        private void ResultsGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && resultsGrid.Rows[e.RowIndex].DataBoundItem != null)
            {
                DataGridViewRow row = resultsGrid.Rows[e.RowIndex];
                ShowDetails(row);
            }
        }

        private void ShowDetails(DataGridViewRow row)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("📋 ДЕТАЛЬНАЯ ИНФОРМАЦИЯ");
            sb.AppendLine("════════════════════════");

            foreach (DataGridViewCell cell in row.Cells)
            {
                if (cell.Value != null)
                {
                    sb.AppendLine($"• {resultsGrid.Columns[cell.ColumnIndex].HeaderText}: {cell.Value}");
                }
            }

            MessageBox.Show(sb.ToString(), "Детальная информация",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region 🚀 НАВИГАЦИЯ С ПРОВЕРКОЙ ПРАВ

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

        private void obzor_Click(object sender, EventArgs e)
        {
            // Обзор доступен всем пользователям
            ShowForm(new obzor());
        }

        #endregion

        #region 🛠️ ВСПОМОГАТЕЛЬНЫЕ КЛАССЫ

        public class SectionItem
        {
            public int SectionId { get; set; }
            public int Number { get; set; }
            public string Title { get; set; }
            public string DisplayText => $"{Number}: {Title}";
        }

        public class ThemeItem
        {
            public int ThemeId { get; set; }
            public string Name { get; set; }
        }

        public class LocationItem
        {
            public int LocationId { get; set; }
            public string DisplayText { get; set; }
        }

        #endregion
    }
}