using System.Windows.Forms;

namespace stamps
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.obzor = new System.Windows.Forms.Button();
            this.Serch = new System.Windows.Forms.Button();
            this.teme = new System.Windows.Forms.Button();
            this.management = new System.Windows.Forms.Button();
            this.main = new System.Windows.Forms.Button();
            this.recentStampsGrid = new System.Windows.Forms.DataGridView();
            this.locationInfoLabel = new System.Windows.Forms.Label();
            this.statsLabel = new System.Windows.Forms.Label();
            this.refreshBtn = new System.Windows.Forms.Button();
            this.reportsBtn = new System.Windows.Forms.Button();
            this.infoLabel = new System.Windows.Forms.Label();
            this.countLabel = new System.Windows.Forms.Label();
            this.userInfoPanel = new System.Windows.Forms.Panel();
            this.userRoleLabel = new System.Windows.Forms.Label();
            this.userNameLabel = new System.Windows.Forms.Label();
            this.userIconLabel = new System.Windows.Forms.Label();
            this.adminFunctionsPanel = new System.Windows.Forms.Panel();
            this.adminBadge = new System.Windows.Forms.Label();
            this.manageUsersBtn = new System.Windows.Forms.Button();
            this.systemInfoLabel = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.roleStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.refreshTimer = new System.Windows.Forms.Timer(this.components);
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.recentStampsGrid)).BeginInit();
            this.userInfoPanel.SuspendLayout();
            this.adminFunctionsPanel.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.obzor);
            this.groupBox1.Controls.Add(this.Serch);
            this.groupBox1.Controls.Add(this.teme);
            this.groupBox1.Controls.Add(this.management);
            this.groupBox1.Controls.Add(this.main);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox1.ForeColor = System.Drawing.Color.DarkBlue;
            this.groupBox1.Location = new System.Drawing.Point(0, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1200, 51);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Навигация";
            // 
            // obzor
            // 
            this.obzor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.obzor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.obzor.ForeColor = System.Drawing.Color.Black;
            this.obzor.Location = new System.Drawing.Point(959, 19);
            this.obzor.Name = "obzor";
            this.obzor.Size = new System.Drawing.Size(230, 23);
            this.obzor.TabIndex = 4;
            this.obzor.Text = "Обзор";
            this.obzor.UseVisualStyleBackColor = true;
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
            // 
            // recentStampsGrid
            // 
            this.recentStampsGrid.AllowUserToAddRows = false;
            this.recentStampsGrid.AllowUserToDeleteRows = false;
            this.recentStampsGrid.AllowUserToResizeRows = false;
            this.recentStampsGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.recentStampsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.recentStampsGrid.BackgroundColor = System.Drawing.SystemColors.Control;
            this.recentStampsGrid.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.recentStampsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.recentStampsGrid.Location = new System.Drawing.Point(20, 120);
            this.recentStampsGrid.Name = "recentStampsGrid";
            this.recentStampsGrid.ReadOnly = true;
            this.recentStampsGrid.RowHeadersVisible = false;
            this.recentStampsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.recentStampsGrid.Size = new System.Drawing.Size(1160, 270);
            this.recentStampsGrid.TabIndex = 1;
            // 
            // locationInfoLabel
            // 
            this.locationInfoLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.locationInfoLabel.BackColor = System.Drawing.Color.LightYellow;
            this.locationInfoLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.locationInfoLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.locationInfoLabel.ForeColor = System.Drawing.Color.DarkBlue;
            this.locationInfoLabel.Location = new System.Drawing.Point(20, 400);
            this.locationInfoLabel.Name = "locationInfoLabel";
            this.locationInfoLabel.Padding = new System.Windows.Forms.Padding(10);
            this.locationInfoLabel.Size = new System.Drawing.Size(1160, 50);
            this.locationInfoLabel.TabIndex = 2;
            this.locationInfoLabel.Text = "🔍 кликните 2 раза на марку для просмотра положения";
            this.locationInfoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // statsLabel
            // 
            this.statsLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.statsLabel.BackColor = System.Drawing.Color.LightCyan;
            this.statsLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.statsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.statsLabel.ForeColor = System.Drawing.Color.DarkBlue;
            this.statsLabel.Location = new System.Drawing.Point(20, 460);
            this.statsLabel.Name = "statsLabel";
            this.statsLabel.Padding = new System.Windows.Forms.Padding(10);
            this.statsLabel.Size = new System.Drawing.Size(1160, 80);
            this.statsLabel.TabIndex = 3;
            this.statsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // refreshBtn
            // 
            this.refreshBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.refreshBtn.BackColor = System.Drawing.Color.LightGreen;
            this.refreshBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.refreshBtn.ForeColor = System.Drawing.Color.DarkGreen;
            this.refreshBtn.Location = new System.Drawing.Point(20, 560);
            this.refreshBtn.Name = "refreshBtn";
            this.refreshBtn.Size = new System.Drawing.Size(150, 40);
            this.refreshBtn.TabIndex = 4;
            this.refreshBtn.Text = "🔄 Обновить данные";
            this.refreshBtn.UseVisualStyleBackColor = false;
            // 
            // reportsBtn
            // 
            this.reportsBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.reportsBtn.BackColor = System.Drawing.Color.LightSteelBlue;
            this.reportsBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.reportsBtn.ForeColor = System.Drawing.Color.DarkBlue;
            this.reportsBtn.Location = new System.Drawing.Point(180, 560);
            this.reportsBtn.Name = "reportsBtn";
            this.reportsBtn.Size = new System.Drawing.Size(150, 40);
            this.reportsBtn.TabIndex = 5;
            this.reportsBtn.Text = "📊 Отчеты";
            this.reportsBtn.UseVisualStyleBackColor = false;
            // 
            // infoLabel
            // 
            this.infoLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.infoLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.infoLabel.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.infoLabel.Location = new System.Drawing.Point(20, 65);
            this.infoLabel.Name = "infoLabel";
            this.infoLabel.Size = new System.Drawing.Size(500, 25);
            this.infoLabel.TabIndex = 6;
            this.infoLabel.Text = "📋 Последние добавленные марки";
            // 
            // countLabel
            // 
            this.countLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.countLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.countLabel.ForeColor = System.Drawing.Color.Gray;
            this.countLabel.Location = new System.Drawing.Point(320, 67);
            this.countLabel.Name = "countLabel";
            this.countLabel.Size = new System.Drawing.Size(200, 20);
            this.countLabel.TabIndex = 7;
            this.countLabel.Text = "(последние 5 записей)";
            this.countLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // userInfoPanel
            // 
            this.userInfoPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.userInfoPanel.BackColor = System.Drawing.Color.Lavender;
            this.userInfoPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.userInfoPanel.Controls.Add(this.userRoleLabel);
            this.userInfoPanel.Controls.Add(this.userNameLabel);
            this.userInfoPanel.Controls.Add(this.userIconLabel);
            this.userInfoPanel.Location = new System.Drawing.Point(900, 60);
            this.userInfoPanel.Name = "userInfoPanel";
            this.userInfoPanel.Size = new System.Drawing.Size(280, 50);
            this.userInfoPanel.TabIndex = 8;
            // 
            // userRoleLabel
            // 
            this.userRoleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.userRoleLabel.Location = new System.Drawing.Point(50, 25);
            this.userRoleLabel.Name = "userRoleLabel";
            this.userRoleLabel.Size = new System.Drawing.Size(220, 20);
            this.userRoleLabel.TabIndex = 2;
            this.userRoleLabel.Text = "Роль: Загрузка...";
            this.userRoleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // userNameLabel
            // 
            this.userNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.userNameLabel.Location = new System.Drawing.Point(50, 5);
            this.userNameLabel.Name = "userNameLabel";
            this.userNameLabel.Size = new System.Drawing.Size(220, 20);
            this.userNameLabel.TabIndex = 1;
            this.userNameLabel.Text = "Пользователь: Загрузка...";
            this.userNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // userIconLabel
            // 
            this.userIconLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.userIconLabel.Location = new System.Drawing.Point(10, 10);
            this.userIconLabel.Name = "userIconLabel";
            this.userIconLabel.Size = new System.Drawing.Size(30, 30);
            this.userIconLabel.TabIndex = 0;
            this.userIconLabel.Text = "👤";
            this.userIconLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // adminFunctionsPanel
            // 
            this.adminFunctionsPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.adminFunctionsPanel.BackColor = System.Drawing.Color.MistyRose;
            this.adminFunctionsPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.adminFunctionsPanel.Controls.Add(this.adminBadge);
            this.adminFunctionsPanel.Controls.Add(this.manageUsersBtn);
            this.adminFunctionsPanel.Location = new System.Drawing.Point(900, 550);
            this.adminFunctionsPanel.Name = "adminFunctionsPanel";
            this.adminFunctionsPanel.Size = new System.Drawing.Size(280, 50);
            this.adminFunctionsPanel.TabIndex = 9;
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
            // 
            // systemInfoLabel
            // 
            this.systemInfoLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.systemInfoLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Italic);
            this.systemInfoLabel.ForeColor = System.Drawing.Color.Gray;
            this.systemInfoLabel.Location = new System.Drawing.Point(557, 71);
            this.systemInfoLabel.Name = "systemInfoLabel";
            this.systemInfoLabel.Size = new System.Drawing.Size(290, 20);
            this.systemInfoLabel.TabIndex = 10;
            this.systemInfoLabel.Text = "Система управления коллекцией марок";
            this.systemInfoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel,
            this.roleStatusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 678);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1200, 22);
            this.statusStrip.TabIndex = 11;
            this.statusStrip.Text = "statusStrip1";
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(1085, 17);
            this.statusLabel.Spring = true;
            this.statusLabel.Text = "Готов";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // roleStatusLabel
            // 
            this.roleStatusLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.roleStatusLabel.Name = "roleStatusLabel";
            this.roleStatusLabel.Size = new System.Drawing.Size(100, 17);
            this.roleStatusLabel.Text = "Роль: Загрузка...";
            // 
            // refreshTimer
            // 
            this.refreshTimer.Interval = 30000;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.systemInfoLabel);
            this.Controls.Add(this.adminFunctionsPanel);
            this.Controls.Add(this.userInfoPanel);
            this.Controls.Add(this.countLabel);
            this.Controls.Add(this.infoLabel);
            this.Controls.Add(this.reportsBtn);
            this.Controls.Add(this.refreshBtn);
            this.Controls.Add(this.statsLabel);
            this.Controls.Add(this.locationInfoLabel);
            this.Controls.Add(this.recentStampsGrid);
            this.Controls.Add(this.groupBox1);
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Name = "Form1";
            this.Text = "Коллекция марок - Главная";
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.recentStampsGrid)).EndInit();
            this.userInfoPanel.ResumeLayout(false);
            this.adminFunctionsPanel.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button obzor;
        private System.Windows.Forms.Button Serch;
        private System.Windows.Forms.Button teme;
        private System.Windows.Forms.Button management;
        private System.Windows.Forms.Button main;
        private System.Windows.Forms.DataGridView recentStampsGrid;
        private System.Windows.Forms.Label locationInfoLabel;
        private System.Windows.Forms.Label statsLabel;
        private System.Windows.Forms.Button refreshBtn;
        private System.Windows.Forms.Button reportsBtn;
        private System.Windows.Forms.Label infoLabel;
        private System.Windows.Forms.Label countLabel;

        // ✅ НОВЫЕ ЭЛЕМЕНТЫ
        private System.Windows.Forms.Panel userInfoPanel;
        private System.Windows.Forms.Label userRoleLabel;
        private System.Windows.Forms.Label userNameLabel;
        private System.Windows.Forms.Label userIconLabel;
        private System.Windows.Forms.Panel adminFunctionsPanel;
        private System.Windows.Forms.Label adminBadge;
        private System.Windows.Forms.Button manageUsersBtn;
        private System.Windows.Forms.Label systemInfoLabel;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.ToolStripStatusLabel roleStatusLabel;
        private System.Windows.Forms.Timer refreshTimer;
    }
}