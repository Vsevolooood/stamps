namespace stamps
{
    partial class obzor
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
            this.components = new System.ComponentModel.Container();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.obzorBtn = new System.Windows.Forms.Button();
            this.Serch = new System.Windows.Forms.Button();
            this.teme = new System.Windows.Forms.Button();
            this.management = new System.Windows.Forms.Button();
            this.main = new System.Windows.Forms.Button();
            this.stampsGrid = new System.Windows.Forms.DataGridView();
            this.locationInfoLabel = new System.Windows.Forms.Label();
            this.infoLabel = new System.Windows.Forms.Label();
            this.clearDatabaseBtn = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.roleStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.backupToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.createBackupToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.restoreBackupToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.backupHistoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.adminFunctionsPanel = new System.Windows.Forms.Panel();
            this.adminBadge = new System.Windows.Forms.Label();
            this.manageUsersBtn = new System.Windows.Forms.Button();
            this.refreshTimer = new System.Windows.Forms.Timer(this.components);
            this.refreshBtn = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.stampsGrid)).BeginInit();
            this.statusStrip.SuspendLayout();
            this.menuStrip.SuspendLayout();
            this.adminFunctionsPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.obzorBtn);
            this.groupBox1.Controls.Add(this.Serch);
            this.groupBox1.Controls.Add(this.teme);
            this.groupBox1.Controls.Add(this.management);
            this.groupBox1.Controls.Add(this.main);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox1.ForeColor = System.Drawing.Color.DarkBlue;
            this.groupBox1.Location = new System.Drawing.Point(0, 27);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1200, 51);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Навигация";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // obzorBtn
            // 
            this.obzorBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.obzorBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.obzorBtn.ForeColor = System.Drawing.Color.Black;
            this.obzorBtn.Location = new System.Drawing.Point(959, 19);
            this.obzorBtn.Name = "obzorBtn";
            this.obzorBtn.Size = new System.Drawing.Size(230, 23);
            this.obzorBtn.TabIndex = 4;
            this.obzorBtn.Text = "Обзор";
            this.obzorBtn.UseVisualStyleBackColor = true;
            this.obzorBtn.Click += new System.EventHandler(this.obzor_Click);
            // 
            // Serch
            // 
            this.Serch.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.Serch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Serch.ForeColor = System.Drawing.Color.Black;
            this.Serch.Location = new System.Drawing.Point(719, 19);
            this.Serch.Name = "Serch";
            this.Serch.Size = new System.Drawing.Size(230, 23);
            this.Serch.TabIndex = 3;
            this.Serch.Text = "Поиск";
            this.Serch.UseVisualStyleBackColor = true;
            this.Serch.Click += new System.EventHandler(this.Serch_Click);
            // 
            // teme
            // 
            this.teme.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.teme.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.teme.ForeColor = System.Drawing.Color.Black;
            this.teme.Location = new System.Drawing.Point(479, 19);
            this.teme.Name = "teme";
            this.teme.Size = new System.Drawing.Size(230, 23);
            this.teme.TabIndex = 2;
            this.teme.Text = "Темы";
            this.teme.UseVisualStyleBackColor = true;
            this.teme.Click += new System.EventHandler(this.teme_Click);
            // 
            // management
            // 
            this.management.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.management.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.management.ForeColor = System.Drawing.Color.Black;
            this.management.Location = new System.Drawing.Point(239, 19);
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
            this.main.Location = new System.Drawing.Point(5, 19);
            this.main.Name = "main";
            this.main.Size = new System.Drawing.Size(230, 23);
            this.main.TabIndex = 0;
            this.main.Text = "Главная";
            this.main.UseVisualStyleBackColor = true;
            this.main.Click += new System.EventHandler(this.main_Click);
            // 
            // stampsGrid
            // 
            this.stampsGrid.AllowUserToAddRows = false;
            this.stampsGrid.AllowUserToDeleteRows = false;
            this.stampsGrid.AllowUserToResizeRows = false;
            this.stampsGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.stampsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.stampsGrid.BackgroundColor = System.Drawing.SystemColors.Control;
            this.stampsGrid.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.stampsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.stampsGrid.Location = new System.Drawing.Point(20, 130);
            this.stampsGrid.Name = "stampsGrid";
            this.stampsGrid.ReadOnly = true;
            this.stampsGrid.RowHeadersVisible = false;
            this.stampsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.stampsGrid.Size = new System.Drawing.Size(1160, 360);
            this.stampsGrid.TabIndex = 1;
            this.stampsGrid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.stampsGrid_CellDoubleClick);
            this.stampsGrid.SelectionChanged += new System.EventHandler(this.stampsGrid_SelectionChanged);
            // 
            // locationInfoLabel
            // 
            this.locationInfoLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.locationInfoLabel.BackColor = System.Drawing.Color.LightYellow;
            this.locationInfoLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.locationInfoLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.locationInfoLabel.ForeColor = System.Drawing.Color.DarkBlue;
            this.locationInfoLabel.Location = new System.Drawing.Point(20, 500);
            this.locationInfoLabel.Name = "locationInfoLabel";
            this.locationInfoLabel.Padding = new System.Windows.Forms.Padding(10);
            this.locationInfoLabel.Size = new System.Drawing.Size(1160, 50);
            this.locationInfoLabel.TabIndex = 2;
            this.locationInfoLabel.Text = "🔍 Выберите марку для просмотра положения в коллекции";
            this.locationInfoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // infoLabel
            // 
            this.infoLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.infoLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.infoLabel.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.infoLabel.Location = new System.Drawing.Point(22, 102);
            this.infoLabel.Name = "infoLabel";
            this.infoLabel.Size = new System.Drawing.Size(500, 25);
            this.infoLabel.TabIndex = 3;
            this.infoLabel.Text = "📋 Вся коллекция марок";
            this.infoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // clearDatabaseBtn
            // 
            this.clearDatabaseBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.clearDatabaseBtn.BackColor = System.Drawing.Color.LightCoral;
            this.clearDatabaseBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clearDatabaseBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.clearDatabaseBtn.ForeColor = System.Drawing.Color.DarkRed;
            this.clearDatabaseBtn.Location = new System.Drawing.Point(20, 560);
            this.clearDatabaseBtn.Name = "clearDatabaseBtn";
            this.clearDatabaseBtn.Size = new System.Drawing.Size(200, 40);
            this.clearDatabaseBtn.TabIndex = 4;
            this.clearDatabaseBtn.Text = "🗑️ Очистить всю базу данных";
            this.clearDatabaseBtn.UseVisualStyleBackColor = false;
            this.clearDatabaseBtn.Click += new System.EventHandler(this.clearDatabaseBtn_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.roleStatusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 678);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1200, 22);
            this.statusStrip.TabIndex = 5;
            // 
            // roleStatusLabel
            // 
            this.roleStatusLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.roleStatusLabel.Name = "roleStatusLabel";
            this.roleStatusLabel.Size = new System.Drawing.Size(100, 17);
            this.roleStatusLabel.Text = "Роль: Загрузка...";
            // 
            // menuStrip
            // 
            this.menuStrip.BackColor = System.Drawing.Color.LightGreen;
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.backupToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1200, 24);
            this.menuStrip.TabIndex = 6;
            this.menuStrip.Text = "menuStrip";
            // 
            // backupToolStripMenuItem
            // 
            this.backupToolStripMenuItem.BackColor = System.Drawing.Color.LightGreen;
            this.backupToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.createBackupToolStripMenuItem,
            this.restoreBackupToolStripMenuItem,
            this.backupHistoryToolStripMenuItem});
            this.backupToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.backupToolStripMenuItem.ForeColor = System.Drawing.Color.DarkGreen;
            this.backupToolStripMenuItem.Name = "backupToolStripMenuItem";
            this.backupToolStripMenuItem.Size = new System.Drawing.Size(178, 20);
            this.backupToolStripMenuItem.Text = "💾 Резервное копирование";
            // 
            // createBackupToolStripMenuItem
            // 
            this.createBackupToolStripMenuItem.Name = "createBackupToolStripMenuItem";
            this.createBackupToolStripMenuItem.Size = new System.Drawing.Size(224, 22);
            this.createBackupToolStripMenuItem.Text = "Создать бэкап коллекции";
            this.createBackupToolStripMenuItem.Click += new System.EventHandler(this.CreateBackupToolStripMenuItem_Click);
            // 
            // restoreBackupToolStripMenuItem
            // 
            this.restoreBackupToolStripMenuItem.Name = "restoreBackupToolStripMenuItem";
            this.restoreBackupToolStripMenuItem.Size = new System.Drawing.Size(224, 22);
            this.restoreBackupToolStripMenuItem.Text = "Восстановить из бэкапа";
            this.restoreBackupToolStripMenuItem.Click += new System.EventHandler(this.RestoreBackupToolStripMenuItem_Click);
            // 
            // backupHistoryToolStripMenuItem
            // 
            this.backupHistoryToolStripMenuItem.Name = "backupHistoryToolStripMenuItem";
            this.backupHistoryToolStripMenuItem.Size = new System.Drawing.Size(224, 22);
            this.backupHistoryToolStripMenuItem.Text = "История бэкапов";
            this.backupHistoryToolStripMenuItem.Click += new System.EventHandler(this.BackupHistoryToolStripMenuItem_Click);
            // 
            // adminFunctionsPanel
            // 
            this.adminFunctionsPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.adminFunctionsPanel.BackColor = System.Drawing.Color.MistyRose;
            this.adminFunctionsPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.adminFunctionsPanel.Controls.Add(this.adminBadge);
            this.adminFunctionsPanel.Controls.Add(this.manageUsersBtn);
            this.adminFunctionsPanel.Location = new System.Drawing.Point(900, 560);
            this.adminFunctionsPanel.Name = "adminFunctionsPanel";
            this.adminFunctionsPanel.Size = new System.Drawing.Size(280, 50);
            this.adminFunctionsPanel.TabIndex = 8;
            this.adminFunctionsPanel.Visible = false;
            // 
            // adminBadge
            // 
            this.adminBadge.BackColor = System.Drawing.Color.Red;
            this.adminBadge.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.adminBadge.ForeColor = System.Drawing.Color.White;
            this.adminBadge.Location = new System.Drawing.Point(10, 10);
            this.adminBadge.Name = "adminBadge";
            this.adminBadge.Size = new System.Drawing.Size(80, 30);
            this.adminBadge.TabIndex = 1;
            this.adminBadge.Text = "АДМИН";
            this.adminBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // manageUsersBtn
            // 
            this.manageUsersBtn.BackColor = System.Drawing.Color.LightCoral;
            this.manageUsersBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.manageUsersBtn.ForeColor = System.Drawing.Color.DarkRed;
            this.manageUsersBtn.Location = new System.Drawing.Point(100, 10);
            this.manageUsersBtn.Name = "manageUsersBtn";
            this.manageUsersBtn.Size = new System.Drawing.Size(170, 30);
            this.manageUsersBtn.TabIndex = 0;
            this.manageUsersBtn.Text = "⚙️ Управление пользователями";
            this.manageUsersBtn.UseVisualStyleBackColor = false;
            this.manageUsersBtn.Click += new System.EventHandler(this.ManageUsersBtn_Click);
            // 
            // refreshTimer
            // 
            this.refreshTimer.Interval = 30000;
            // 
            // refreshBtn
            // 
            this.refreshBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.refreshBtn.BackColor = System.Drawing.Color.LightGreen;
            this.refreshBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.refreshBtn.ForeColor = System.Drawing.Color.DarkGreen;
            this.refreshBtn.Location = new System.Drawing.Point(230, 560);
            this.refreshBtn.Name = "refreshBtn";
            this.refreshBtn.Size = new System.Drawing.Size(150, 40);
            this.refreshBtn.TabIndex = 10;
            this.refreshBtn.Text = "🔄 Обновить данные";
            this.refreshBtn.UseVisualStyleBackColor = false;
            this.refreshBtn.Click += new System.EventHandler(this.refreshBtn_Click);
            // 
            // obzor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.refreshBtn);
            this.Controls.Add(this.adminFunctionsPanel);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.clearDatabaseBtn);
            this.Controls.Add(this.infoLabel);
            this.Controls.Add(this.locationInfoLabel);
            this.Controls.Add(this.stampsGrid);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Name = "obzor";
            this.Text = "Обзор коллекции марок";
            this.Load += new System.EventHandler(this.obzor_Load);
            this.Resize += new System.EventHandler(this.obzor_Resize);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.stampsGrid)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.adminFunctionsPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button obzorBtn;
        private System.Windows.Forms.Button Serch;
        private System.Windows.Forms.Button teme;
        private System.Windows.Forms.Button management;
        private System.Windows.Forms.Button main;
        private System.Windows.Forms.DataGridView stampsGrid;
        private System.Windows.Forms.Label locationInfoLabel;
        private System.Windows.Forms.Label infoLabel;
        private System.Windows.Forms.Button clearDatabaseBtn;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem backupToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem createBackupToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem restoreBackupToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem backupHistoryToolStripMenuItem;
        private System.Windows.Forms.Panel adminFunctionsPanel;
        private System.Windows.Forms.Label adminBadge;
        private System.Windows.Forms.Button manageUsersBtn;
        private System.Windows.Forms.ToolStripStatusLabel roleStatusLabel;
        private System.Windows.Forms.Timer refreshTimer;
        private System.Windows.Forms.Button refreshBtn;
    }
}