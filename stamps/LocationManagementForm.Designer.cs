namespace stamps
{
    partial class LocationManagementForm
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
            this.titleLabel = new System.Windows.Forms.Label();
            this.managementGroupBox = new System.Windows.Forms.GroupBox();
            this.stampLabel = new System.Windows.Forms.Label();
            this.stampComboBox = new System.Windows.Forms.ComboBox();
            this.volumeLabel = new System.Windows.Forms.Label();
            this.volumeComboBox = new System.Windows.Forms.ComboBox();
            this.pageLabel = new System.Windows.Forms.Label();
            this.pageTextBox = new System.Windows.Forms.TextBox();
            this.positionLabel = new System.Windows.Forms.Label();
            this.positionTextBox = new System.Windows.Forms.TextBox();
            this.currentLocationLabel = new System.Windows.Forms.Label();
            this.buttonPanel = new System.Windows.Forms.Panel();
            this.moveButton = new System.Windows.Forms.Button();
            this.updateButton = new System.Windows.Forms.Button();
            this.deleteButton = new System.Windows.Forms.Button();
            this.clearButton = new System.Windows.Forms.Button();
            this.locationsGrid = new System.Windows.Forms.DataGridView();
            this.closeButton = new System.Windows.Forms.Button();
            this.managementGroupBox.SuspendLayout();
            this.buttonPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.locationsGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.titleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.titleLabel.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.titleLabel.Location = new System.Drawing.Point(20, 20);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(1160, 25);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "📍 Управление местоположением марок";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // managementGroupBox
            // 
            this.managementGroupBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.managementGroupBox.Controls.Add(this.stampLabel);
            this.managementGroupBox.Controls.Add(this.stampComboBox);
            this.managementGroupBox.Controls.Add(this.volumeLabel);
            this.managementGroupBox.Controls.Add(this.volumeComboBox);
            this.managementGroupBox.Controls.Add(this.pageLabel);
            this.managementGroupBox.Controls.Add(this.pageTextBox);
            this.managementGroupBox.Controls.Add(this.positionLabel);
            this.managementGroupBox.Controls.Add(this.positionTextBox);
            this.managementGroupBox.Controls.Add(this.currentLocationLabel);
            this.managementGroupBox.Controls.Add(this.buttonPanel);
            this.managementGroupBox.Controls.Add(this.clearButton);
            this.managementGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.managementGroupBox.ForeColor = System.Drawing.Color.DarkBlue;
            this.managementGroupBox.Location = new System.Drawing.Point(20, 60);
            this.managementGroupBox.Name = "managementGroupBox";
            this.managementGroupBox.Size = new System.Drawing.Size(400, 550);
            this.managementGroupBox.TabIndex = 1;
            this.managementGroupBox.TabStop = false;
            this.managementGroupBox.Text = "Изменение положения марки";
            // 
            // stampLabel
            // 
            this.stampLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.stampLabel.Location = new System.Drawing.Point(20, 30);
            this.stampLabel.Name = "stampLabel";
            this.stampLabel.Size = new System.Drawing.Size(120, 25);
            this.stampLabel.TabIndex = 0;
            this.stampLabel.Text = "Марка*:";
            this.stampLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // stampComboBox
            // 
            this.stampComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.stampComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.stampComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.stampComboBox.FormattingEnabled = true;
            this.stampComboBox.Location = new System.Drawing.Point(150, 30);
            this.stampComboBox.Name = "stampComboBox";
            this.stampComboBox.Size = new System.Drawing.Size(230, 23);
            this.stampComboBox.TabIndex = 1;
            this.stampComboBox.SelectedIndexChanged += new System.EventHandler(this.stampComboBox_SelectedIndexChanged);
            // 
            // volumeLabel
            // 
            this.volumeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.volumeLabel.Location = new System.Drawing.Point(20, 65);
            this.volumeLabel.Name = "volumeLabel";
            this.volumeLabel.Size = new System.Drawing.Size(120, 25);
            this.volumeLabel.TabIndex = 2;
            this.volumeLabel.Text = "Том*:";
            this.volumeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // volumeComboBox
            // 
            this.volumeComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.volumeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.volumeComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.volumeComboBox.FormattingEnabled = true;
            this.volumeComboBox.Location = new System.Drawing.Point(150, 65);
            this.volumeComboBox.Name = "volumeComboBox";
            this.volumeComboBox.Size = new System.Drawing.Size(230, 23);
            this.volumeComboBox.TabIndex = 3;
            // 
            // pageLabel
            // 
            this.pageLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.pageLabel.Location = new System.Drawing.Point(20, 100);
            this.pageLabel.Name = "pageLabel";
            this.pageLabel.Size = new System.Drawing.Size(120, 25);
            this.pageLabel.TabIndex = 4;
            this.pageLabel.Text = "Страница*:";
            this.pageLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pageTextBox
            // 
            this.pageTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pageTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.pageTextBox.Location = new System.Drawing.Point(150, 100);
            this.pageTextBox.Name = "pageTextBox";
            this.pageTextBox.Size = new System.Drawing.Size(230, 21);
            this.pageTextBox.TabIndex = 5;
            // 
            // positionLabel
            // 
            this.positionLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.positionLabel.Location = new System.Drawing.Point(20, 135);
            this.positionLabel.Name = "positionLabel";
            this.positionLabel.Size = new System.Drawing.Size(120, 25);
            this.positionLabel.TabIndex = 6;
            this.positionLabel.Text = "Позиция*:";
            this.positionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // positionTextBox
            // 
            this.positionTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.positionTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.positionTextBox.Location = new System.Drawing.Point(150, 135);
            this.positionTextBox.Name = "positionTextBox";
            this.positionTextBox.Size = new System.Drawing.Size(230, 21);
            this.positionTextBox.TabIndex = 7;
            // 
            // currentLocationLabel
            // 
            this.currentLocationLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.currentLocationLabel.BackColor = System.Drawing.Color.LightYellow;
            this.currentLocationLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.currentLocationLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.currentLocationLabel.ForeColor = System.Drawing.Color.DarkBlue;
            this.currentLocationLabel.Location = new System.Drawing.Point(20, 180);
            this.currentLocationLabel.Name = "currentLocationLabel";
            this.currentLocationLabel.Padding = new System.Windows.Forms.Padding(5);
            this.currentLocationLabel.Size = new System.Drawing.Size(360, 40);
            this.currentLocationLabel.TabIndex = 8;
            this.currentLocationLabel.Text = "Текущее местоположение: не выбрано";
            this.currentLocationLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // buttonPanel
            // 
            this.buttonPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonPanel.Controls.Add(this.moveButton);
            this.buttonPanel.Controls.Add(this.updateButton);
            this.buttonPanel.Controls.Add(this.deleteButton);
            this.buttonPanel.Location = new System.Drawing.Point(20, 230);
            this.buttonPanel.Name = "buttonPanel";
            this.buttonPanel.Size = new System.Drawing.Size(360, 40);
            this.buttonPanel.TabIndex = 9;
            // 
            // moveButton
            // 
            this.moveButton.BackColor = System.Drawing.Color.LightGreen;
            this.moveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.moveButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.moveButton.ForeColor = System.Drawing.Color.DarkGreen;
            this.moveButton.Location = new System.Drawing.Point(0, 0);
            this.moveButton.Name = "moveButton";
            this.moveButton.Size = new System.Drawing.Size(180, 35);
            this.moveButton.TabIndex = 0;
            this.moveButton.Text = "➕ Добавить/Переместить";
            this.moveButton.UseVisualStyleBackColor = false;
            this.moveButton.Click += new System.EventHandler(this.moveButton_Click);
            // 
            // updateButton
            // 
            this.updateButton.BackColor = System.Drawing.Color.LightBlue;
            this.updateButton.Enabled = false;
            this.updateButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.updateButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.updateButton.ForeColor = System.Drawing.Color.DarkBlue;
            this.updateButton.Location = new System.Drawing.Point(185, 0);
            this.updateButton.Name = "updateButton";
            this.updateButton.Size = new System.Drawing.Size(85, 35);
            this.updateButton.TabIndex = 1;
            this.updateButton.Text = "✏️ Обновить";
            this.updateButton.UseVisualStyleBackColor = false;
            this.updateButton.Click += new System.EventHandler(this.updateButton_Click);
            // 
            // deleteButton
            // 
            this.deleteButton.BackColor = System.Drawing.Color.LightCoral;
            this.deleteButton.Enabled = false;
            this.deleteButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.deleteButton.ForeColor = System.Drawing.Color.DarkRed;
            this.deleteButton.Location = new System.Drawing.Point(275, 0);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(85, 35);
            this.deleteButton.TabIndex = 2;
            this.deleteButton.Text = "🗑️ Удалить";
            this.deleteButton.UseVisualStyleBackColor = false;
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            // 
            // clearButton
            // 
            this.clearButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.clearButton.BackColor = System.Drawing.Color.LightGray;
            this.clearButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clearButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.clearButton.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.clearButton.Location = new System.Drawing.Point(20, 280);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(360, 30);
            this.clearButton.TabIndex = 10;
            this.clearButton.Text = "🧹 Очистить";
            this.clearButton.UseVisualStyleBackColor = false;
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
            // 
            // locationsGrid
            // 
            this.locationsGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.locationsGrid.BackgroundColor = System.Drawing.SystemColors.Control;
            this.locationsGrid.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.locationsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.locationsGrid.Location = new System.Drawing.Point(440, 60);
            this.locationsGrid.Name = "locationsGrid";
            this.locationsGrid.ReadOnly = true;
            this.locationsGrid.RowHeadersVisible = false;
            this.locationsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.locationsGrid.Size = new System.Drawing.Size(740, 550);
            this.locationsGrid.TabIndex = 2;
            this.locationsGrid.SelectionChanged += new System.EventHandler(this.locationsGrid_SelectionChanged);
            this.locationsGrid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.locationsGrid_CellDoubleClick);
            // 
            // closeButton
            // 
            this.closeButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.closeButton.BackColor = System.Drawing.Color.LightSteelBlue;
            this.closeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.closeButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.closeButton.ForeColor = System.Drawing.Color.DarkBlue;
            this.closeButton.Location = new System.Drawing.Point(20, 620);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(100, 35);
            this.closeButton.TabIndex = 3;
            this.closeButton.Text = "Закрыть";
            this.closeButton.UseVisualStyleBackColor = false;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            // 
            // LocationManagementForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.locationsGrid);
            this.Controls.Add(this.managementGroupBox);
            this.Controls.Add(this.titleLabel);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "LocationManagementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Управление местоположением марок";
            this.Load += new System.EventHandler(this.LocationManagementForm_Load);
            this.Resize += new System.EventHandler(this.LocationManagementForm_Resize);
            this.managementGroupBox.ResumeLayout(false);
            this.managementGroupBox.PerformLayout();
            this.buttonPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.locationsGrid)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.GroupBox managementGroupBox;
        private System.Windows.Forms.Label stampLabel;
        private System.Windows.Forms.ComboBox stampComboBox;
        private System.Windows.Forms.Label volumeLabel;
        private System.Windows.Forms.ComboBox volumeComboBox;
        private System.Windows.Forms.Label pageLabel;
        private System.Windows.Forms.TextBox pageTextBox;
        private System.Windows.Forms.Label positionLabel;
        private System.Windows.Forms.TextBox positionTextBox;
        private System.Windows.Forms.Label currentLocationLabel;
        private System.Windows.Forms.Panel buttonPanel;
        private System.Windows.Forms.Button moveButton;
        private System.Windows.Forms.Button updateButton;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Button clearButton;
        private System.Windows.Forms.DataGridView locationsGrid;
        private System.Windows.Forms.Button closeButton;
    }
}