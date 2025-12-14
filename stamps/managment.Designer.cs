namespace stamps
{
    partial class managment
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
            this.titleLabel = new System.Windows.Forms.Label();
            this.addGroupBox = new System.Windows.Forms.GroupBox();
            this.catalogNumberLabel = new System.Windows.Forms.Label();
            this.catalogNumberTextBox = new System.Windows.Forms.TextBox();
            this.seriesNumberLabel = new System.Windows.Forms.Label();
            this.seriesNumberTextBox = new System.Windows.Forms.TextBox();
            this.seriesThemeLabel = new System.Windows.Forms.Label();
            this.seriesThemeTextBox = new System.Windows.Forms.TextBox();
            this.yearLabel = new System.Windows.Forms.Label();
            this.yearTextBox = new System.Windows.Forms.TextBox();
            this.colorLabel = new System.Windows.Forms.Label();
            this.colorTextBox = new System.Windows.Forms.TextBox();
            this.widthLabel = new System.Windows.Forms.Label();
            this.widthTextBox = new System.Windows.Forms.TextBox();
            this.heightLabel = new System.Windows.Forms.Label();
            this.heightTextBox = new System.Windows.Forms.TextBox();
            this.priceLabel = new System.Windows.Forms.Label();
            this.priceTextBox = new System.Windows.Forms.TextBox();
            this.themeLabel = new System.Windows.Forms.Label();
            this.themeComboBox = new System.Windows.Forms.ComboBox();
            this.countryLabel = new System.Windows.Forms.Label();
            this.countryComboBox = new System.Windows.Forms.ComboBox();
            this.locationHeaderLabel = new System.Windows.Forms.Label();
            this.volumeLabel = new System.Windows.Forms.Label();
            this.volumeComboBox = new System.Windows.Forms.ComboBox();
            this.pageNumberLabel = new System.Windows.Forms.Label();
            this.pageNumberTextBox = new System.Windows.Forms.TextBox();
            this.positionLabel = new System.Windows.Forms.Label();
            this.positionTextBox = new System.Windows.Forms.TextBox();
            this.positionHintLabel = new System.Windows.Forms.Label();
            this.addButton = new System.Windows.Forms.Button();
            this.deleteGroupBox = new System.Windows.Forms.GroupBox();
            this.infoLabel = new System.Windows.Forms.Label();
            this.deleteStampIdLabel = new System.Windows.Forms.Label();
            this.deleteStampIdTextBox = new System.Windows.Forms.TextBox();
            this.deleteButton = new System.Windows.Forms.Button();
            this.locationManagementButton = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.addGroupBox.SuspendLayout();
            this.deleteGroupBox.SuspendLayout();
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
            this.groupBox1.Location = new System.Drawing.Point(0, 13);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1200, 40);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Навигация";
            // 
            // obzor
            // 
            this.obzor.Location = new System.Drawing.Point(960, 11);
            this.obzor.Name = "obzor";
            this.obzor.Size = new System.Drawing.Size(230, 23);
            this.obzor.TabIndex = 4;
            this.obzor.Text = "Обзор";
            this.obzor.UseVisualStyleBackColor = true;
            this.obzor.Click += new System.EventHandler(this.obzor_Click);
            // 
            // Serch
            // 
            this.Serch.Location = new System.Drawing.Point(720, 11);
            this.Serch.Name = "Serch";
            this.Serch.Size = new System.Drawing.Size(230, 23);
            this.Serch.TabIndex = 3;
            this.Serch.Text = "Поиск";
            this.Serch.UseVisualStyleBackColor = true;
            this.Serch.Click += new System.EventHandler(this.Serch_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(480, 11);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(230, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "Темы";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // management
            // 
            this.management.Location = new System.Drawing.Point(240, 11);
            this.management.Name = "management";
            this.management.Size = new System.Drawing.Size(230, 23);
            this.management.TabIndex = 1;
            this.management.Text = "Управление";
            this.management.UseVisualStyleBackColor = true;
            // 
            // main
            // 
            this.main.Location = new System.Drawing.Point(6, 11);
            this.main.Name = "main";
            this.main.Size = new System.Drawing.Size(230, 23);
            this.main.TabIndex = 0;
            this.main.Text = "Главная";
            this.main.UseVisualStyleBackColor = true;
            this.main.Click += new System.EventHandler(this.main_Click);
            // 
            // titleLabel
            // 
            this.titleLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.titleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.titleLabel.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.titleLabel.Location = new System.Drawing.Point(20, 65);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(1160, 25);
            this.titleLabel.TabIndex = 1;
            this.titleLabel.Text = "🎯 Управление коллекцией марок";
            // 
            // addGroupBox
            // 
            this.addGroupBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.addGroupBox.Controls.Add(this.catalogNumberLabel);
            this.addGroupBox.Controls.Add(this.catalogNumberTextBox);
            this.addGroupBox.Controls.Add(this.seriesNumberLabel);
            this.addGroupBox.Controls.Add(this.seriesNumberTextBox);
            this.addGroupBox.Controls.Add(this.seriesThemeLabel);
            this.addGroupBox.Controls.Add(this.seriesThemeTextBox);
            this.addGroupBox.Controls.Add(this.yearLabel);
            this.addGroupBox.Controls.Add(this.yearTextBox);
            this.addGroupBox.Controls.Add(this.colorLabel);
            this.addGroupBox.Controls.Add(this.colorTextBox);
            this.addGroupBox.Controls.Add(this.widthLabel);
            this.addGroupBox.Controls.Add(this.widthTextBox);
            this.addGroupBox.Controls.Add(this.heightLabel);
            this.addGroupBox.Controls.Add(this.heightTextBox);
            this.addGroupBox.Controls.Add(this.priceLabel);
            this.addGroupBox.Controls.Add(this.priceTextBox);
            this.addGroupBox.Controls.Add(this.themeLabel);
            this.addGroupBox.Controls.Add(this.themeComboBox);
            this.addGroupBox.Controls.Add(this.countryLabel);
            this.addGroupBox.Controls.Add(this.countryComboBox);
            this.addGroupBox.Controls.Add(this.locationHeaderLabel);
            this.addGroupBox.Controls.Add(this.volumeLabel);
            this.addGroupBox.Controls.Add(this.volumeComboBox);
            this.addGroupBox.Controls.Add(this.pageNumberLabel);
            this.addGroupBox.Controls.Add(this.pageNumberTextBox);
            this.addGroupBox.Controls.Add(this.positionLabel);
            this.addGroupBox.Controls.Add(this.positionTextBox);
            this.addGroupBox.Controls.Add(this.positionHintLabel);
            this.addGroupBox.Controls.Add(this.addButton);
            this.addGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.addGroupBox.ForeColor = System.Drawing.Color.DarkBlue;
            this.addGroupBox.Location = new System.Drawing.Point(20, 100);
            this.addGroupBox.Name = "addGroupBox";
            this.addGroupBox.Size = new System.Drawing.Size(500, 608);
            this.addGroupBox.TabIndex = 2;
            this.addGroupBox.TabStop = false;
            this.addGroupBox.Text = "➕ Добавить новую марку";
            // 
            // catalogNumberLabel
            // 
            this.catalogNumberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.catalogNumberLabel.Location = new System.Drawing.Point(20, 30);
            this.catalogNumberLabel.Name = "catalogNumberLabel";
            this.catalogNumberLabel.Size = new System.Drawing.Size(150, 25);
            this.catalogNumberLabel.TabIndex = 0;
            this.catalogNumberLabel.Text = "Каталожный номер*:";
            this.catalogNumberLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // catalogNumberTextBox
            // 
            this.catalogNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.catalogNumberTextBox.Location = new System.Drawing.Point(180, 30);
            this.catalogNumberTextBox.Name = "catalogNumberTextBox";
            this.catalogNumberTextBox.Size = new System.Drawing.Size(200, 21);
            this.catalogNumberTextBox.TabIndex = 1;
            // 
            // seriesNumberLabel
            // 
            this.seriesNumberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.seriesNumberLabel.Location = new System.Drawing.Point(20, 65);
            this.seriesNumberLabel.Name = "seriesNumberLabel";
            this.seriesNumberLabel.Size = new System.Drawing.Size(150, 25);
            this.seriesNumberLabel.TabIndex = 2;
            this.seriesNumberLabel.Text = "Номер серии:";
            this.seriesNumberLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // seriesNumberTextBox
            // 
            this.seriesNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.seriesNumberTextBox.Location = new System.Drawing.Point(180, 65);
            this.seriesNumberTextBox.Name = "seriesNumberTextBox";
            this.seriesNumberTextBox.Size = new System.Drawing.Size(200, 21);
            this.seriesNumberTextBox.TabIndex = 3;
            // 
            // seriesThemeLabel
            // 
            this.seriesThemeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.seriesThemeLabel.Location = new System.Drawing.Point(20, 100);
            this.seriesThemeLabel.Name = "seriesThemeLabel";
            this.seriesThemeLabel.Size = new System.Drawing.Size(150, 25);
            this.seriesThemeLabel.TabIndex = 4;
            this.seriesThemeLabel.Text = "Тема серии:";
            this.seriesThemeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // seriesThemeTextBox
            // 
            this.seriesThemeTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.seriesThemeTextBox.Location = new System.Drawing.Point(180, 100);
            this.seriesThemeTextBox.Name = "seriesThemeTextBox";
            this.seriesThemeTextBox.Size = new System.Drawing.Size(200, 21);
            this.seriesThemeTextBox.TabIndex = 5;
            // 
            // yearLabel
            // 
            this.yearLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.yearLabel.Location = new System.Drawing.Point(20, 135);
            this.yearLabel.Name = "yearLabel";
            this.yearLabel.Size = new System.Drawing.Size(150, 25);
            this.yearLabel.TabIndex = 6;
            this.yearLabel.Text = "Год выпуска:";
            this.yearLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // yearTextBox
            // 
            this.yearTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.yearTextBox.Location = new System.Drawing.Point(180, 135);
            this.yearTextBox.Name = "yearTextBox";
            this.yearTextBox.Size = new System.Drawing.Size(200, 21);
            this.yearTextBox.TabIndex = 7;
            // 
            // colorLabel
            // 
            this.colorLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.colorLabel.Location = new System.Drawing.Point(20, 170);
            this.colorLabel.Name = "colorLabel";
            this.colorLabel.Size = new System.Drawing.Size(150, 25);
            this.colorLabel.TabIndex = 8;
            this.colorLabel.Text = "Цвет:";
            this.colorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // colorTextBox
            // 
            this.colorTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.colorTextBox.Location = new System.Drawing.Point(180, 170);
            this.colorTextBox.Name = "colorTextBox";
            this.colorTextBox.Size = new System.Drawing.Size(200, 21);
            this.colorTextBox.TabIndex = 9;
            // 
            // widthLabel
            // 
            this.widthLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.widthLabel.Location = new System.Drawing.Point(20, 205);
            this.widthLabel.Name = "widthLabel";
            this.widthLabel.Size = new System.Drawing.Size(150, 25);
            this.widthLabel.TabIndex = 10;
            this.widthLabel.Text = "Ширина:";
            this.widthLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // widthTextBox
            // 
            this.widthTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.widthTextBox.Location = new System.Drawing.Point(180, 205);
            this.widthTextBox.Name = "widthTextBox";
            this.widthTextBox.Size = new System.Drawing.Size(200, 21);
            this.widthTextBox.TabIndex = 11;
            // 
            // heightLabel
            // 
            this.heightLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.heightLabel.Location = new System.Drawing.Point(20, 240);
            this.heightLabel.Name = "heightLabel";
            this.heightLabel.Size = new System.Drawing.Size(150, 25);
            this.heightLabel.TabIndex = 12;
            this.heightLabel.Text = "Высота:";
            this.heightLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // heightTextBox
            // 
            this.heightTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.heightTextBox.Location = new System.Drawing.Point(180, 240);
            this.heightTextBox.Name = "heightTextBox";
            this.heightTextBox.Size = new System.Drawing.Size(200, 21);
            this.heightTextBox.TabIndex = 13;
            // 
            // priceLabel
            // 
            this.priceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.priceLabel.Location = new System.Drawing.Point(20, 275);
            this.priceLabel.Name = "priceLabel";
            this.priceLabel.Size = new System.Drawing.Size(150, 25);
            this.priceLabel.TabIndex = 14;
            this.priceLabel.Text = "Цена:";
            this.priceLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // priceTextBox
            // 
            this.priceTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.priceTextBox.Location = new System.Drawing.Point(180, 275);
            this.priceTextBox.Name = "priceTextBox";
            this.priceTextBox.Size = new System.Drawing.Size(200, 21);
            this.priceTextBox.TabIndex = 15;
            // 
            // themeLabel
            // 
            this.themeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.themeLabel.Location = new System.Drawing.Point(20, 310);
            this.themeLabel.Name = "themeLabel";
            this.themeLabel.Size = new System.Drawing.Size(150, 25);
            this.themeLabel.TabIndex = 16;
            this.themeLabel.Text = "Тема:";
            this.themeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // themeComboBox
            // 
            this.themeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.themeComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.themeComboBox.FormattingEnabled = true;
            this.themeComboBox.Location = new System.Drawing.Point(180, 310);
            this.themeComboBox.Name = "themeComboBox";
            this.themeComboBox.Size = new System.Drawing.Size(200, 23);
            this.themeComboBox.TabIndex = 17;
            // 
            // countryLabel
            // 
            this.countryLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.countryLabel.Location = new System.Drawing.Point(20, 345);
            this.countryLabel.Name = "countryLabel";
            this.countryLabel.Size = new System.Drawing.Size(150, 25);
            this.countryLabel.TabIndex = 18;
            this.countryLabel.Text = "Страна:";
            this.countryLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // countryComboBox
            // 
            this.countryComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.countryComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.countryComboBox.FormattingEnabled = true;
            this.countryComboBox.Location = new System.Drawing.Point(180, 345);
            this.countryComboBox.Name = "countryComboBox";
            this.countryComboBox.Size = new System.Drawing.Size(200, 23);
            this.countryComboBox.TabIndex = 19;
            // 
            // locationHeaderLabel
            // 
            this.locationHeaderLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.locationHeaderLabel.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.locationHeaderLabel.Location = new System.Drawing.Point(20, 380);
            this.locationHeaderLabel.Name = "locationHeaderLabel";
            this.locationHeaderLabel.Size = new System.Drawing.Size(450, 20);
            this.locationHeaderLabel.TabIndex = 20;
            this.locationHeaderLabel.Text = "📍 Местоположение марки (опционально):";
            // 
            // volumeLabel
            // 
            this.volumeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.volumeLabel.Location = new System.Drawing.Point(20, 410);
            this.volumeLabel.Name = "volumeLabel";
            this.volumeLabel.Size = new System.Drawing.Size(150, 25);
            this.volumeLabel.TabIndex = 21;
            this.volumeLabel.Text = "Том:";
            this.volumeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // volumeComboBox
            // 
            this.volumeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.volumeComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.volumeComboBox.FormattingEnabled = true;
            this.volumeComboBox.Location = new System.Drawing.Point(180, 410);
            this.volumeComboBox.Name = "volumeComboBox";
            this.volumeComboBox.Size = new System.Drawing.Size(200, 23);
            this.volumeComboBox.TabIndex = 22;
            // 
            // pageNumberLabel
            // 
            this.pageNumberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.pageNumberLabel.Location = new System.Drawing.Point(20, 445);
            this.pageNumberLabel.Name = "pageNumberLabel";
            this.pageNumberLabel.Size = new System.Drawing.Size(150, 25);
            this.pageNumberLabel.TabIndex = 23;
            this.pageNumberLabel.Text = "Номер страницы:";
            this.pageNumberLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pageNumberTextBox
            // 
            this.pageNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.pageNumberTextBox.Location = new System.Drawing.Point(180, 445);
            this.pageNumberTextBox.Name = "pageNumberTextBox";
            this.pageNumberTextBox.Size = new System.Drawing.Size(200, 21);
            this.pageNumberTextBox.TabIndex = 24;
            // 
            // positionLabel
            // 
            this.positionLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.positionLabel.Location = new System.Drawing.Point(20, 480);
            this.positionLabel.Name = "positionLabel";
            this.positionLabel.Size = new System.Drawing.Size(150, 25);
            this.positionLabel.TabIndex = 25;
            this.positionLabel.Text = "Позиция на странице:";
            this.positionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // positionTextBox
            // 
            this.positionTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.positionTextBox.Location = new System.Drawing.Point(180, 480);
            this.positionTextBox.Name = "positionTextBox";
            this.positionTextBox.Size = new System.Drawing.Size(200, 21);
            this.positionTextBox.TabIndex = 26;
            // 
            // positionHintLabel
            // 
            this.positionHintLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.positionHintLabel.ForeColor = System.Drawing.Color.Gray;
            this.positionHintLabel.Location = new System.Drawing.Point(180, 505);
            this.positionHintLabel.Name = "positionHintLabel";
            this.positionHintLabel.Size = new System.Drawing.Size(250, 15);
            this.positionHintLabel.TabIndex = 27;
            this.positionHintLabel.Text = "Например: A1, B5, Строка 3 и т.д.";
            // 
            // addButton
            // 
            this.addButton.BackColor = System.Drawing.Color.LightGreen;
            this.addButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.addButton.ForeColor = System.Drawing.Color.DarkGreen;
            this.addButton.Location = new System.Drawing.Point(20, 530);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(450, 35);
            this.addButton.TabIndex = 28;
            this.addButton.Text = "💾 Добавить марку";
            this.addButton.UseVisualStyleBackColor = false;
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            // 
            // deleteGroupBox
            // 
            this.deleteGroupBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.deleteGroupBox.Controls.Add(this.infoLabel);
            this.deleteGroupBox.Controls.Add(this.deleteStampIdLabel);
            this.deleteGroupBox.Controls.Add(this.deleteStampIdTextBox);
            this.deleteGroupBox.Controls.Add(this.deleteButton);
            this.deleteGroupBox.Controls.Add(this.locationManagementButton);
            this.deleteGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.deleteGroupBox.ForeColor = System.Drawing.Color.DarkBlue;
            this.deleteGroupBox.Location = new System.Drawing.Point(540, 100);
            this.deleteGroupBox.Name = "deleteGroupBox";
            this.deleteGroupBox.Size = new System.Drawing.Size(401, 595);
            this.deleteGroupBox.TabIndex = 3;
            this.deleteGroupBox.TabStop = false;
            this.deleteGroupBox.Text = "🗑️ Управление марками";
            // 
            // infoLabel
            // 
            this.infoLabel.BackColor = System.Drawing.Color.LightCyan;
            this.infoLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.infoLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.infoLabel.ForeColor = System.Drawing.Color.DarkBlue;
            this.infoLabel.Location = new System.Drawing.Point(20, 25);
            this.infoLabel.Name = "infoLabel";
            this.infoLabel.Padding = new System.Windows.Forms.Padding(5);
            this.infoLabel.Size = new System.Drawing.Size(360, 60);
            this.infoLabel.TabIndex = 0;
            this.infoLabel.Text = "ℹ️ ID марки генерируется автоматически при добавлении.\nДля удаления введите ID ма" +
    "рки из базы данных.\nID можно посмотреть в разделе \'Обзор\'.";
            this.infoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // deleteStampIdLabel
            // 
            this.deleteStampIdLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.deleteStampIdLabel.Location = new System.Drawing.Point(20, 100);
            this.deleteStampIdLabel.Name = "deleteStampIdLabel";
            this.deleteStampIdLabel.Size = new System.Drawing.Size(160, 25);
            this.deleteStampIdLabel.TabIndex = 1;
            this.deleteStampIdLabel.Text = "ID марки для удаления*:";
            this.deleteStampIdLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // deleteStampIdTextBox
            // 
            this.deleteStampIdTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.deleteStampIdTextBox.Location = new System.Drawing.Point(190, 100);
            this.deleteStampIdTextBox.Name = "deleteStampIdTextBox";
            this.deleteStampIdTextBox.Size = new System.Drawing.Size(190, 21);
            this.deleteStampIdTextBox.TabIndex = 2;
            // 
            // deleteButton
            // 
            this.deleteButton.BackColor = System.Drawing.Color.LightCoral;
            this.deleteButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.deleteButton.ForeColor = System.Drawing.Color.DarkRed;
            this.deleteButton.Location = new System.Drawing.Point(20, 140);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(360, 35);
            this.deleteButton.TabIndex = 3;
            this.deleteButton.Text = "❌ Удалить марку";
            this.deleteButton.UseVisualStyleBackColor = false;
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            // 
            // locationManagementButton
            // 
            this.locationManagementButton.BackColor = System.Drawing.Color.LightBlue;
            this.locationManagementButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.locationManagementButton.ForeColor = System.Drawing.Color.DarkBlue;
            this.locationManagementButton.Location = new System.Drawing.Point(20, 190);
            this.locationManagementButton.Name = "locationManagementButton";
            this.locationManagementButton.Size = new System.Drawing.Size(360, 40);
            this.locationManagementButton.TabIndex = 4;
            this.locationManagementButton.Text = "📍 Управление положением марок";
            this.locationManagementButton.UseVisualStyleBackColor = false;
            this.locationManagementButton.Click += new System.EventHandler(this.locationManagementButton_Click);
            // 
            // managment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.deleteGroupBox);
            this.Controls.Add(this.addGroupBox);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.groupBox1);
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Name = "managment";
            this.Text = "Управление коллекцией марок";
            this.Load += new System.EventHandler(this.managment_Load);
            this.Resize += new System.EventHandler(this.managment_Resize);
            this.groupBox1.ResumeLayout(false);
            this.addGroupBox.ResumeLayout(false);
            this.addGroupBox.PerformLayout();
            this.deleteGroupBox.ResumeLayout(false);
            this.deleteGroupBox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button obzor;
        private System.Windows.Forms.Button Serch;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button management;
        private System.Windows.Forms.Button main;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.GroupBox addGroupBox;
        private System.Windows.Forms.Label catalogNumberLabel;
        private System.Windows.Forms.TextBox catalogNumberTextBox;
        private System.Windows.Forms.Label seriesNumberLabel;
        private System.Windows.Forms.TextBox seriesNumberTextBox;
        private System.Windows.Forms.Label seriesThemeLabel;
        private System.Windows.Forms.TextBox seriesThemeTextBox;
        private System.Windows.Forms.Label yearLabel;
        private System.Windows.Forms.TextBox yearTextBox;
        private System.Windows.Forms.Label colorLabel;
        private System.Windows.Forms.TextBox colorTextBox;
        private System.Windows.Forms.Label widthLabel;
        private System.Windows.Forms.TextBox widthTextBox;
        private System.Windows.Forms.Label heightLabel;
        private System.Windows.Forms.TextBox heightTextBox;
        private System.Windows.Forms.Label priceLabel;
        private System.Windows.Forms.TextBox priceTextBox;
        private System.Windows.Forms.Label themeLabel;
        private System.Windows.Forms.ComboBox themeComboBox;
        private System.Windows.Forms.Label countryLabel;
        private System.Windows.Forms.ComboBox countryComboBox;
        private System.Windows.Forms.Label locationHeaderLabel;
        private System.Windows.Forms.Label volumeLabel;
        private System.Windows.Forms.ComboBox volumeComboBox;
        private System.Windows.Forms.Label pageNumberLabel;
        private System.Windows.Forms.TextBox pageNumberTextBox;
        private System.Windows.Forms.Label positionLabel;
        private System.Windows.Forms.TextBox positionTextBox;
        private System.Windows.Forms.Label positionHintLabel;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.GroupBox deleteGroupBox;
        private System.Windows.Forms.Label infoLabel;
        private System.Windows.Forms.Label deleteStampIdLabel;
        private System.Windows.Forms.TextBox deleteStampIdTextBox;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Button locationManagementButton;
    }
}