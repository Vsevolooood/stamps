using System;
using System.Drawing;
using System.Windows.Forms;

namespace stamps
{
    partial class RegistrationForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private Label titleLabel;
        private Label infoLabel;
        private Label userLabel;
        private TextBox usernameTextBox;
        private Label passLabel;
        private TextBox passwordTextBox;
        private Label confirmLabel;
        private TextBox confirmTextBox;
        private Button registerBtn;
        private Button cancelBtn;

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
            this.titleLabel = new System.Windows.Forms.Label();
            this.infoLabel = new System.Windows.Forms.Label();
            this.userLabel = new System.Windows.Forms.Label();
            this.usernameTextBox = new System.Windows.Forms.TextBox();
            this.passLabel = new System.Windows.Forms.Label();
            this.passwordTextBox = new System.Windows.Forms.TextBox();
            this.confirmLabel = new System.Windows.Forms.Label();
            this.confirmTextBox = new System.Windows.Forms.TextBox();
            this.roleLabel = new System.Windows.Forms.Label(); // ✅ НОВОЕ
            this.roleComboBox = new System.Windows.Forms.ComboBox(); // ✅ НОВОЕ
            this.registerBtn = new System.Windows.Forms.Button();
            this.cancelBtn = new System.Windows.Forms.Button();
            this.roleInfoLabel = new System.Windows.Forms.Label(); // ✅ НОВОЕ
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.DarkBlue;
            this.titleLabel.Location = new System.Drawing.Point(20, 20);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(350, 25);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "📝 РЕГИСТРАЦИЯ";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // infoLabel
            // 
            this.infoLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.infoLabel.ForeColor = System.Drawing.Color.Gray;
            this.infoLabel.Location = new System.Drawing.Point(20, 50);
            this.infoLabel.Name = "infoLabel";
            this.infoLabel.Size = new System.Drawing.Size(350, 20);
            this.infoLabel.TabIndex = 1;
            this.infoLabel.Text = "Заполните данные для создания учетной записи";
            this.infoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // userLabel
            // 
            this.userLabel.Location = new System.Drawing.Point(20, 80);
            this.userLabel.Name = "userLabel";
            this.userLabel.Size = new System.Drawing.Size(150, 20);
            this.userLabel.TabIndex = 2;
            this.userLabel.Text = "👤 Имя пользователя:";
            // 
            // usernameTextBox
            // 
            this.usernameTextBox.BackColor = System.Drawing.Color.White;
            this.usernameTextBox.Location = new System.Drawing.Point(180, 80);
            this.usernameTextBox.Name = "usernameTextBox";
            this.usernameTextBox.Size = new System.Drawing.Size(180, 20);
            this.usernameTextBox.TabIndex = 1;
            // 
            // passLabel
            // 
            this.passLabel.Location = new System.Drawing.Point(20, 110);
            this.passLabel.Name = "passLabel";
            this.passLabel.Size = new System.Drawing.Size(150, 20);
            this.passLabel.TabIndex = 4;
            this.passLabel.Text = "🔒 Пароль:";
            // 
            // passwordTextBox
            // 
            this.passwordTextBox.BackColor = System.Drawing.Color.White;
            this.passwordTextBox.Location = new System.Drawing.Point(180, 110);
            this.passwordTextBox.Name = "passwordTextBox";
            this.passwordTextBox.PasswordChar = '*';
            this.passwordTextBox.Size = new System.Drawing.Size(180, 20);
            this.passwordTextBox.TabIndex = 2;
            // 
            // confirmLabel
            // 
            this.confirmLabel.Location = new System.Drawing.Point(20, 140);
            this.confirmLabel.Name = "confirmLabel";
            this.confirmLabel.Size = new System.Drawing.Size(150, 20);
            this.confirmLabel.TabIndex = 6;
            this.confirmLabel.Text = "🔒 Подтверждение пароля:";
            // 
            // confirmTextBox
            // 
            this.confirmTextBox.BackColor = System.Drawing.Color.White;
            this.confirmTextBox.Location = new System.Drawing.Point(180, 140);
            this.confirmTextBox.Name = "confirmTextBox";
            this.confirmTextBox.PasswordChar = '*';
            this.confirmTextBox.Size = new System.Drawing.Size(180, 20);
            this.confirmTextBox.TabIndex = 3;
            // 
            // roleLabel
            // 
            this.roleLabel.Location = new System.Drawing.Point(20, 170);
            this.roleLabel.Name = "roleLabel";
            this.roleLabel.Size = new System.Drawing.Size(150, 20);
            this.roleLabel.TabIndex = 8;
            this.roleLabel.Text = "🎯 Роль:";
            // 
            // roleComboBox
            // 
            this.roleComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.roleComboBox.FormattingEnabled = true;
            this.roleComboBox.Items.AddRange(new object[] {
    "User",
    "Admin"});
            this.roleComboBox.Location = new System.Drawing.Point(180, 170);
            this.roleComboBox.Name = "roleComboBox";
            this.roleComboBox.Size = new System.Drawing.Size(180, 21);
            this.roleComboBox.TabIndex = 4;
            this.roleComboBox.SelectedIndexChanged += new System.EventHandler(this.RoleComboBox_SelectedIndexChanged);
            // 
            // registerBtn
            // 
            this.registerBtn.BackColor = System.Drawing.Color.LightGreen;
            this.registerBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.registerBtn.ForeColor = System.Drawing.Color.DarkGreen;
            this.registerBtn.Location = new System.Drawing.Point(80, 220);
            this.registerBtn.Name = "registerBtn";
            this.registerBtn.Size = new System.Drawing.Size(140, 35);
            this.registerBtn.TabIndex = 5;
            this.registerBtn.Text = "✅ Зарегистрироваться";
            this.registerBtn.UseVisualStyleBackColor = false;
            this.registerBtn.Click += new System.EventHandler(this.RegisterBtn_Click);
            // 
            // cancelBtn
            // 
            this.cancelBtn.BackColor = System.Drawing.Color.LightCoral;
            this.cancelBtn.Location = new System.Drawing.Point(240, 220);
            this.cancelBtn.Name = "cancelBtn";
            this.cancelBtn.Size = new System.Drawing.Size(80, 35);
            this.cancelBtn.TabIndex = 6;
            this.cancelBtn.Text = "❌ Отмена";
            this.cancelBtn.UseVisualStyleBackColor = false;
            this.cancelBtn.Click += new System.EventHandler(this.CancelBtn_Click);
            // 
            // roleInfoLabel
            // 
            this.roleInfoLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.roleInfoLabel.ForeColor = System.Drawing.Color.Gray;
            this.roleInfoLabel.Location = new System.Drawing.Point(20, 195);
            this.roleInfoLabel.Name = "roleInfoLabel";
            this.roleInfoLabel.Size = new System.Drawing.Size(340, 20);
            this.roleInfoLabel.TabIndex = 11;
            this.roleInfoLabel.Text = "💡 По умолчанию: User (обычный пользователь)";
            // 
            // RegistrationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 280); // ✅ Увеличили высоту
            this.Controls.Add(this.roleInfoLabel);
            this.Controls.Add(this.roleComboBox);
            this.Controls.Add(this.roleLabel);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.infoLabel);
            this.Controls.Add(this.userLabel);
            this.Controls.Add(this.usernameTextBox);
            this.Controls.Add(this.passLabel);
            this.Controls.Add(this.passwordTextBox);
            this.Controls.Add(this.confirmLabel);
            this.Controls.Add(this.confirmTextBox);
            this.Controls.Add(this.registerBtn);
            this.Controls.Add(this.cancelBtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "RegistrationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "📝 Регистрация нового пользователя";
            this.Load += new System.EventHandler(this.RegistrationForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion
    }
}