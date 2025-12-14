namespace stamps
{
    partial class serch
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
            this.teme = new System.Windows.Forms.Button();
            this.management = new System.Windows.Forms.Button();
            this.main = new System.Windows.Forms.Button();
            this.userInfoPanel = new System.Windows.Forms.Panel();
            this.userRoleLabel = new System.Windows.Forms.Label();
            this.userNameLabel = new System.Windows.Forms.Label();
            this.userIconLabel = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.roleStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();

            this.groupBox1.SuspendLayout();
            this.userInfoPanel.SuspendLayout();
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

            // 
            // teme
            // 
            this.teme.Location = new System.Drawing.Point(480, 11);
            this.teme.Name = "teme";
            this.teme.Size = new System.Drawing.Size(230, 23);
            this.teme.TabIndex = 2;
            this.teme.Text = "Темы";
            this.teme.UseVisualStyleBackColor = true;
            this.teme.Click += new System.EventHandler(this.teme_Click);

            // 
            // management
            // 
            this.management.Location = new System.Drawing.Point(240, 11);
            this.management.Name = "management";
            this.management.Size = new System.Drawing.Size(230, 23);
            this.management.TabIndex = 1;
            this.management.Text = "Управление";
            this.management.UseVisualStyleBackColor = true;
            this.management.Click += new System.EventHandler(this.management_Click);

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
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.roleStatusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 678);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1200, 22);
            this.statusStrip.TabIndex = 11;

            // 
            // roleStatusLabel
            // 
            this.roleStatusLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.roleStatusLabel.Name = "roleStatusLabel";
            this.roleStatusLabel.Size = new System.Drawing.Size(100, 17);
            this.roleStatusLabel.Text = "Роль: Загрузка...";

            // 
            // serch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.userInfoPanel);
            this.Controls.Add(this.groupBox1);
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Name = "serch";
            this.Text = "Поиск марок";
            this.groupBox1.ResumeLayout(false);
            this.userInfoPanel.ResumeLayout(false);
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

        // ✅ НОВЫЕ ЭЛЕМЕНТЫ ДЛЯ СИСТЕМЫ РОЛЕЙ
        private System.Windows.Forms.Panel userInfoPanel;
        private System.Windows.Forms.Label userRoleLabel;
        private System.Windows.Forms.Label userNameLabel;
        private System.Windows.Forms.Label userIconLabel;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel roleStatusLabel;
    }
}