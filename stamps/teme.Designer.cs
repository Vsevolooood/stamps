namespace stamps
{
    partial class teme
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.obzor = new System.Windows.Forms.Button();
            this.Serch = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.management = new System.Windows.Forms.Button();
            this.main = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnDeleteAll = new System.Windows.Forms.Button();
            this.btnDeleteCountry = new System.Windows.Forms.Button();
            this.btnDeleteTheme = new System.Windows.Forms.Button();
            this.btnShowStampsByCountry = new System.Windows.Forms.Button();
            this.btnShowStampsByTheme = new System.Windows.Forms.Button();
            this.lstCountries = new System.Windows.Forms.ListBox();
            this.lstThemes = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtCountryId = new System.Windows.Forms.TextBox();
            this.txtThemeId = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnAddCountry = new System.Windows.Forms.Button();
            this.btnAddTheme = new System.Windows.Forms.Button();
            this.txtNewCountry = new System.Windows.Forms.TextBox();
            this.txtNewTheme = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.lstSections = new System.Windows.Forms.ListBox();
            this.btnDeleteSection = new System.Windows.Forms.Button();
            this.btnAddSection = new System.Windows.Forms.Button();
            this.txtSectionNumber = new System.Windows.Forms.TextBox();
            this.txtSectionTitle = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.lstVolumes = new System.Windows.Forms.ListBox();
            this.btnDeleteVolume = new System.Windows.Forms.Button();
            this.btnAddVolume = new System.Windows.Forms.Button();
            this.cmbVolumeSection = new System.Windows.Forms.ComboBox();
            this.cmbVolumeTheme = new System.Windows.Forms.ComboBox();
            this.cmbVolumeCountry = new System.Windows.Forms.ComboBox();
            this.txtVolumeNumber = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.obzor);
            this.groupBox1.Controls.Add(this.Serch);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.management);
            this.groupBox1.Controls.Add(this.main);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox1.ForeColor = System.Drawing.Color.Black;
            this.groupBox1.Location = new System.Drawing.Point(0, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1145, 51);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Навигация";
            // 
            // obzor
            // 
            this.obzor.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.obzor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.obzor.ForeColor = System.Drawing.Color.Black;
            this.obzor.Location = new System.Drawing.Point(909, 19);
            this.obzor.Name = "obzor";
            this.obzor.Size = new System.Drawing.Size(230, 23);
            this.obzor.TabIndex = 4;
            this.obzor.Text = "Обзор";
            this.obzor.UseVisualStyleBackColor = true;
            this.obzor.Click += new System.EventHandler(this.obzor_Click);
            // 
            // Serch
            // 
            this.Serch.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.Serch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Serch.ForeColor = System.Drawing.Color.Black;
            this.Serch.Location = new System.Drawing.Point(673, 19);
            this.Serch.Name = "Serch";
            this.Serch.Size = new System.Drawing.Size(230, 23);
            this.Serch.TabIndex = 3;
            this.Serch.Text = "Поиск";
            this.Serch.UseVisualStyleBackColor = true;
            this.Serch.Click += new System.EventHandler(this.Serch_Click);
            // 
            // button1
            // 
            this.button1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.button1.BackColor = System.Drawing.SystemColors.Control;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(437, 19);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(230, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "Темы";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // management
            // 
            this.management.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.management.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.management.ForeColor = System.Drawing.Color.Black;
            this.management.Location = new System.Drawing.Point(201, 19);
            this.management.Name = "management";
            this.management.Size = new System.Drawing.Size(230, 23);
            this.management.TabIndex = 1;
            this.management.Text = "Управление";
            this.management.UseVisualStyleBackColor = true;
            this.management.Click += new System.EventHandler(this.management_Click);
            // 
            // main
            // 
            this.main.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.main.ForeColor = System.Drawing.Color.Black;
            this.main.Location = new System.Drawing.Point(6, 19);
            this.main.Name = "main";
            this.main.Size = new System.Drawing.Size(189, 23);
            this.main.TabIndex = 0;
            this.main.Text = "Главная";
            this.main.UseVisualStyleBackColor = true;
            this.main.Click += new System.EventHandler(this.main_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.btnDeleteAll);
            this.groupBox2.Controls.Add(this.btnDeleteCountry);
            this.groupBox2.Controls.Add(this.btnDeleteTheme);
            this.groupBox2.Controls.Add(this.btnShowStampsByCountry);
            this.groupBox2.Controls.Add(this.btnShowStampsByTheme);
            this.groupBox2.Controls.Add(this.lstCountries);
            this.groupBox2.Controls.Add(this.lstThemes);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox2.ForeColor = System.Drawing.Color.DarkBlue;
            this.groupBox2.Location = new System.Drawing.Point(12, 200);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1121, 200);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Список тем и стран";
            // 
            // btnDeleteAll
            // 
            this.btnDeleteAll.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteAll.BackColor = System.Drawing.Color.LightCoral;
            this.btnDeleteAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnDeleteAll.ForeColor = System.Drawing.Color.DarkRed;
            this.btnDeleteAll.Location = new System.Drawing.Point(386, 160);
            this.btnDeleteAll.Name = "btnDeleteAll";
            this.btnDeleteAll.Size = new System.Drawing.Size(329, 30);
            this.btnDeleteAll.TabIndex = 8;
            this.btnDeleteAll.Text = "УДАЛИТЬ ВСЕ ТЕМЫ И СТРАНЫ";
            this.btnDeleteAll.UseVisualStyleBackColor = false;
            this.btnDeleteAll.Click += new System.EventHandler(this.btnDeleteAll_Click);
            // 
            // btnDeleteCountry
            // 
            this.btnDeleteCountry.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteCountry.BackColor = System.Drawing.Color.LightCoral;
            this.btnDeleteCountry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteCountry.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnDeleteCountry.ForeColor = System.Drawing.Color.DarkRed;
            this.btnDeleteCountry.Location = new System.Drawing.Point(721, 160);
            this.btnDeleteCountry.Name = "btnDeleteCountry";
            this.btnDeleteCountry.Size = new System.Drawing.Size(384, 30);
            this.btnDeleteCountry.TabIndex = 7;
            this.btnDeleteCountry.Text = "Удалить выбранную страну";
            this.btnDeleteCountry.UseVisualStyleBackColor = false;
            this.btnDeleteCountry.Click += new System.EventHandler(this.btnDeleteCountry_Click);
            // 
            // btnDeleteTheme
            // 
            this.btnDeleteTheme.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDeleteTheme.BackColor = System.Drawing.Color.LightCoral;
            this.btnDeleteTheme.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteTheme.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnDeleteTheme.ForeColor = System.Drawing.Color.DarkRed;
            this.btnDeleteTheme.Location = new System.Drawing.Point(16, 160);
            this.btnDeleteTheme.Name = "btnDeleteTheme";
            this.btnDeleteTheme.Size = new System.Drawing.Size(364, 30);
            this.btnDeleteTheme.TabIndex = 6;
            this.btnDeleteTheme.Text = "Удалить выбранную тему";
            this.btnDeleteTheme.UseVisualStyleBackColor = false;
            this.btnDeleteTheme.Click += new System.EventHandler(this.btnDeleteTheme_Click);
            // 
            // btnShowStampsByCountry
            // 
            this.btnShowStampsByCountry.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnShowStampsByCountry.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnShowStampsByCountry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowStampsByCountry.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnShowStampsByCountry.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnShowStampsByCountry.Location = new System.Drawing.Point(721, 120);
            this.btnShowStampsByCountry.Name = "btnShowStampsByCountry";
            this.btnShowStampsByCountry.Size = new System.Drawing.Size(384, 30);
            this.btnShowStampsByCountry.TabIndex = 5;
            this.btnShowStampsByCountry.Text = "Показать марки выбранной страны";
            this.btnShowStampsByCountry.UseVisualStyleBackColor = false;
            this.btnShowStampsByCountry.Click += new System.EventHandler(this.btnShowStampsByCountry_Click);
            // 
            // btnShowStampsByTheme
            // 
            this.btnShowStampsByTheme.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnShowStampsByTheme.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowStampsByTheme.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnShowStampsByTheme.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnShowStampsByTheme.Location = new System.Drawing.Point(16, 120);
            this.btnShowStampsByTheme.Name = "btnShowStampsByTheme";
            this.btnShowStampsByTheme.Size = new System.Drawing.Size(364, 30);
            this.btnShowStampsByTheme.TabIndex = 4;
            this.btnShowStampsByTheme.Text = "Показать марки выбранной темы";
            this.btnShowStampsByTheme.UseVisualStyleBackColor = false;
            this.btnShowStampsByTheme.Click += new System.EventHandler(this.btnShowStampsByTheme_Click);
            // 
            // lstCountries
            // 
            this.lstCountries.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstCountries.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lstCountries.FormattingEnabled = true;
            this.lstCountries.ItemHeight = 15;
            this.lstCountries.Location = new System.Drawing.Point(721, 40);
            this.lstCountries.Name = "lstCountries";
            this.lstCountries.Size = new System.Drawing.Size(384, 64);
            this.lstCountries.TabIndex = 3;
            // 
            // lstThemes
            // 
            this.lstThemes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lstThemes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lstThemes.FormattingEnabled = true;
            this.lstThemes.ItemHeight = 15;
            this.lstThemes.Location = new System.Drawing.Point(16, 40);
            this.lstThemes.Name = "lstThemes";
            this.lstThemes.Size = new System.Drawing.Size(364, 64);
            this.lstThemes.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(718, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 15);
            this.label2.TabIndex = 1;
            this.label2.Text = "Страны";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(13, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Темы";
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.Controls.Add(this.txtCountryId);
            this.groupBox3.Controls.Add(this.txtThemeId);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.btnAddCountry);
            this.groupBox3.Controls.Add(this.btnAddTheme);
            this.groupBox3.Controls.Add(this.txtNewCountry);
            this.groupBox3.Controls.Add(this.txtNewTheme);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox3.ForeColor = System.Drawing.Color.DarkBlue;
            this.groupBox3.Location = new System.Drawing.Point(12, 68);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(1121, 120);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Добавление новых тем и стран";
            // 
            // txtCountryId
            // 
            this.txtCountryId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtCountryId.Location = new System.Drawing.Point(120, 60);
            this.txtCountryId.Name = "txtCountryId";
            this.txtCountryId.Size = new System.Drawing.Size(80, 21);
            this.txtCountryId.TabIndex = 9;
            // 
            // txtThemeId
            // 
            this.txtThemeId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtThemeId.Location = new System.Drawing.Point(120, 30);
            this.txtThemeId.Name = "txtThemeId";
            this.txtThemeId.Size = new System.Drawing.Size(80, 21);
            this.txtThemeId.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(50, 63);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 15);
            this.label5.TabIndex = 7;
            this.label5.Text = "ID страны:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.Location = new System.Drawing.Point(59, 33);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 15);
            this.label6.TabIndex = 6;
            this.label6.Text = "ID темы:";
            // 
            // btnAddCountry
            // 
            this.btnAddCountry.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddCountry.BackColor = System.Drawing.Color.LightGreen;
            this.btnAddCountry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddCountry.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAddCountry.ForeColor = System.Drawing.Color.DarkGreen;
            this.btnAddCountry.Location = new System.Drawing.Point(985, 55);
            this.btnAddCountry.Name = "btnAddCountry";
            this.btnAddCountry.Size = new System.Drawing.Size(120, 30);
            this.btnAddCountry.TabIndex = 5;
            this.btnAddCountry.Text = "Добавить страну";
            this.btnAddCountry.UseVisualStyleBackColor = false;
            this.btnAddCountry.Click += new System.EventHandler(this.btnAddCountry_Click);
            // 
            // btnAddTheme
            // 
            this.btnAddTheme.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddTheme.BackColor = System.Drawing.Color.LightGreen;
            this.btnAddTheme.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddTheme.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAddTheme.ForeColor = System.Drawing.Color.DarkGreen;
            this.btnAddTheme.Location = new System.Drawing.Point(985, 25);
            this.btnAddTheme.Name = "btnAddTheme";
            this.btnAddTheme.Size = new System.Drawing.Size(120, 30);
            this.btnAddTheme.TabIndex = 4;
            this.btnAddTheme.Text = "Добавить тему";
            this.btnAddTheme.UseVisualStyleBackColor = false;
            this.btnAddTheme.Click += new System.EventHandler(this.btnAddTheme_Click);
            // 
            // txtNewCountry
            // 
            this.txtNewCountry.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNewCountry.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtNewCountry.Location = new System.Drawing.Point(220, 60);
            this.txtNewCountry.Name = "txtNewCountry";
            this.txtNewCountry.Size = new System.Drawing.Size(749, 21);
            this.txtNewCountry.TabIndex = 3;
            // 
            // txtNewTheme
            // 
            this.txtNewTheme.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNewTheme.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtNewTheme.Location = new System.Drawing.Point(220, 30);
            this.txtNewTheme.Name = "txtNewTheme";
            this.txtNewTheme.Size = new System.Drawing.Size(749, 21);
            this.txtNewTheme.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(206, 63);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(17, 15);
            this.label4.TabIndex = 1;
            this.label4.Text = "►";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(206, 33);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(17, 15);
            this.label3.TabIndex = 0;
            this.label3.Text = "►";
            // 
            // groupBox5
            // 
            this.groupBox5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox5.Controls.Add(this.lstSections);
            this.groupBox5.Controls.Add(this.btnDeleteSection);
            this.groupBox5.Controls.Add(this.btnAddSection);
            this.groupBox5.Controls.Add(this.txtSectionNumber);
            this.groupBox5.Controls.Add(this.txtSectionTitle);
            this.groupBox5.Controls.Add(this.label13);
            this.groupBox5.Controls.Add(this.label12);
            this.groupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox5.ForeColor = System.Drawing.Color.DarkBlue;
            this.groupBox5.Location = new System.Drawing.Point(12, 410);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(1121, 150);
            this.groupBox5.TabIndex = 5;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Управление разделами";
            // 
            // lstSections
            // 
            this.lstSections.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lstSections.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lstSections.FormattingEnabled = true;
            this.lstSections.ItemHeight = 15;
            this.lstSections.Location = new System.Drawing.Point(16, 40);
            this.lstSections.Name = "lstSections";
            this.lstSections.Size = new System.Drawing.Size(500, 64);
            this.lstSections.TabIndex = 6;
            // 
            // btnDeleteSection
            // 
            this.btnDeleteSection.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDeleteSection.BackColor = System.Drawing.Color.LightCoral;
            this.btnDeleteSection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteSection.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnDeleteSection.ForeColor = System.Drawing.Color.DarkRed;
            this.btnDeleteSection.Location = new System.Drawing.Point(16, 115);
            this.btnDeleteSection.Name = "btnDeleteSection";
            this.btnDeleteSection.Size = new System.Drawing.Size(400, 30);
            this.btnDeleteSection.TabIndex = 5;
            this.btnDeleteSection.Text = "Удалить выбранный раздел";
            this.btnDeleteSection.UseVisualStyleBackColor = false;
            this.btnDeleteSection.Click += new System.EventHandler(this.btnDeleteSection_Click);
            // 
            // btnAddSection
            // 
            this.btnAddSection.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddSection.BackColor = System.Drawing.Color.LightGreen;
            this.btnAddSection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddSection.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAddSection.ForeColor = System.Drawing.Color.DarkGreen;
            this.btnAddSection.Location = new System.Drawing.Point(985, 55);
            this.btnAddSection.Name = "btnAddSection";
            this.btnAddSection.Size = new System.Drawing.Size(120, 30);
            this.btnAddSection.TabIndex = 4;
            this.btnAddSection.Text = "Добавить раздел";
            this.btnAddSection.UseVisualStyleBackColor = false;
            this.btnAddSection.Click += new System.EventHandler(this.btnAddSection_Click);
            // 
            // txtSectionNumber
            // 
            this.txtSectionNumber.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSectionNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtSectionNumber.Location = new System.Drawing.Point(536, 40);
            this.txtSectionNumber.Name = "txtSectionNumber";
            this.txtSectionNumber.Size = new System.Drawing.Size(433, 21);
            this.txtSectionNumber.TabIndex = 3;
            // 
            // txtSectionTitle
            // 
            this.txtSectionTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSectionTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtSectionTitle.Location = new System.Drawing.Point(536, 89);
            this.txtSectionTitle.Name = "txtSectionTitle";
            this.txtSectionTitle.Size = new System.Drawing.Size(433, 21);
            this.txtSectionTitle.TabIndex = 2;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label13.Location = new System.Drawing.Point(533, 70);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(135, 15);
            this.label13.TabIndex = 1;
            this.label13.Text = "Название раздела:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label12.Location = new System.Drawing.Point(533, 20);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(114, 15);
            this.label12.TabIndex = 0;
            this.label12.Text = "Номер раздела:";
            // 
            // groupBox4
            // 
            this.groupBox4.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox4.Controls.Add(this.lstVolumes);
            this.groupBox4.Controls.Add(this.btnDeleteVolume);
            this.groupBox4.Controls.Add(this.btnAddVolume);
            this.groupBox4.Controls.Add(this.cmbVolumeSection);
            this.groupBox4.Controls.Add(this.cmbVolumeTheme);
            this.groupBox4.Controls.Add(this.cmbVolumeCountry);
            this.groupBox4.Controls.Add(this.txtVolumeNumber);
            this.groupBox4.Controls.Add(this.label11);
            this.groupBox4.Controls.Add(this.label10);
            this.groupBox4.Controls.Add(this.label9);
            this.groupBox4.Controls.Add(this.label8);
            this.groupBox4.Controls.Add(this.label7);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox4.ForeColor = System.Drawing.Color.DarkBlue;
            this.groupBox4.Location = new System.Drawing.Point(12, 570);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(1121, 230);
            this.groupBox4.TabIndex = 4;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Управление томами";
            // 
            // lstVolumes
            // 
            this.lstVolumes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lstVolumes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lstVolumes.FormattingEnabled = true;
            this.lstVolumes.ItemHeight = 15;
            this.lstVolumes.Location = new System.Drawing.Point(16, 40);
            this.lstVolumes.Name = "lstVolumes";
            this.lstVolumes.Size = new System.Drawing.Size(364, 139);
            this.lstVolumes.TabIndex = 11;
            // 
            // btnDeleteVolume
            // 
            this.btnDeleteVolume.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDeleteVolume.BackColor = System.Drawing.Color.LightCoral;
            this.btnDeleteVolume.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteVolume.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnDeleteVolume.ForeColor = System.Drawing.Color.DarkRed;
            this.btnDeleteVolume.Location = new System.Drawing.Point(16, 193);
            this.btnDeleteVolume.Name = "btnDeleteVolume";
            this.btnDeleteVolume.Size = new System.Drawing.Size(364, 30);
            this.btnDeleteVolume.TabIndex = 10;
            this.btnDeleteVolume.Text = "Удалить выбранный том";
            this.btnDeleteVolume.UseVisualStyleBackColor = false;
            this.btnDeleteVolume.Click += new System.EventHandler(this.btnDeleteVolume_Click);
            // 
            // btnAddVolume
            // 
            this.btnAddVolume.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddVolume.BackColor = System.Drawing.Color.LightGreen;
            this.btnAddVolume.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddVolume.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAddVolume.ForeColor = System.Drawing.Color.DarkGreen;
            this.btnAddVolume.Location = new System.Drawing.Point(741, 193);
            this.btnAddVolume.Name = "btnAddVolume";
            this.btnAddVolume.Size = new System.Drawing.Size(364, 30);
            this.btnAddVolume.TabIndex = 9;
            this.btnAddVolume.Text = "Добавить том";
            this.btnAddVolume.UseVisualStyleBackColor = false;
            this.btnAddVolume.Click += new System.EventHandler(this.btnAddVolume_Click);
            // 
            // cmbVolumeSection
            // 
            this.cmbVolumeSection.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbVolumeSection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVolumeSection.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbVolumeSection.FormattingEnabled = true;
            this.cmbVolumeSection.Location = new System.Drawing.Point(476, 166);
            this.cmbVolumeSection.Name = "cmbVolumeSection";
            this.cmbVolumeSection.Size = new System.Drawing.Size(629, 23);
            this.cmbVolumeSection.TabIndex = 8;
            // 
            // cmbVolumeTheme
            // 
            this.cmbVolumeTheme.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbVolumeTheme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVolumeTheme.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbVolumeTheme.FormattingEnabled = true;
            this.cmbVolumeTheme.Location = new System.Drawing.Point(476, 124);
            this.cmbVolumeTheme.Name = "cmbVolumeTheme";
            this.cmbVolumeTheme.Size = new System.Drawing.Size(629, 23);
            this.cmbVolumeTheme.TabIndex = 7;
            // 
            // cmbVolumeCountry
            // 
            this.cmbVolumeCountry.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbVolumeCountry.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVolumeCountry.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbVolumeCountry.FormattingEnabled = true;
            this.cmbVolumeCountry.Location = new System.Drawing.Point(476, 82);
            this.cmbVolumeCountry.Name = "cmbVolumeCountry";
            this.cmbVolumeCountry.Size = new System.Drawing.Size(629, 23);
            this.cmbVolumeCountry.TabIndex = 6;
            // 
            // txtVolumeNumber
            // 
            this.txtVolumeNumber.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtVolumeNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtVolumeNumber.Location = new System.Drawing.Point(476, 40);
            this.txtVolumeNumber.Name = "txtVolumeNumber";
            this.txtVolumeNumber.Size = new System.Drawing.Size(629, 21);
            this.txtVolumeNumber.TabIndex = 5;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label11.Location = new System.Drawing.Point(13, 20);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(105, 15);
            this.label11.TabIndex = 4;
            this.label11.Text = "Существующие";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label10.Location = new System.Drawing.Point(473, 148);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(59, 15);
            this.label10.TabIndex = 3;
            this.label10.Text = "Раздел:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label9.Location = new System.Drawing.Point(473, 106);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(45, 15);
            this.label9.TabIndex = 2;
            this.label9.Text = "Тема:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label8.Location = new System.Drawing.Point(472, 63);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(60, 15);
            this.label8.TabIndex = 1;
            this.label8.Text = "Страна:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label7.Location = new System.Drawing.Point(473, 20);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(103, 15);
            this.label7.TabIndex = 0;
            this.label7.Text = "Номер тома *:";
            // 
            // teme
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1145, 810);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.MinimumSize = new System.Drawing.Size(1000, 750);
            this.Name = "teme";
            this.Text = "Управление темами, странами, разделами и томами";
            this.Load += new System.EventHandler(this.teme_Load);
            this.Resize += new System.EventHandler(this.teme_Resize);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button obzor;
        private System.Windows.Forms.Button Serch;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button management;
        private System.Windows.Forms.Button main;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ListBox lstCountries;
        private System.Windows.Forms.ListBox lstThemes;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnAddCountry;
        private System.Windows.Forms.Button btnAddTheme;
        private System.Windows.Forms.TextBox txtNewCountry;
        private System.Windows.Forms.TextBox txtNewTheme;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnShowStampsByCountry;
        private System.Windows.Forms.Button btnShowStampsByTheme;
        private System.Windows.Forms.TextBox txtCountryId;
        private System.Windows.Forms.TextBox txtThemeId;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnDeleteTheme;
        private System.Windows.Forms.Button btnDeleteCountry;
        private System.Windows.Forms.Button btnDeleteAll;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.ListBox lstSections;
        private System.Windows.Forms.Button btnDeleteSection;
        private System.Windows.Forms.Button btnAddSection;
        private System.Windows.Forms.TextBox txtSectionNumber;
        private System.Windows.Forms.TextBox txtSectionTitle;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.ListBox lstVolumes;
        private System.Windows.Forms.Button btnDeleteVolume;
        private System.Windows.Forms.Button btnAddVolume;
        private System.Windows.Forms.ComboBox cmbVolumeSection;
        private System.Windows.Forms.ComboBox cmbVolumeTheme;
        private System.Windows.Forms.ComboBox cmbVolumeCountry;
        private System.Windows.Forms.TextBox txtVolumeNumber;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
    }
}