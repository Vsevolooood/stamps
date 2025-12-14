
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace stamps
{
    public partial class UserManagementForm : Form
    {
        private SecurityManager securityManager;
        private DataTable usersData;

        public UserManagementForm(SecurityManager securityManager)
        {
            this.securityManager = securityManager;
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = "Управление пользователями";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            LoadUsers();
            CreateControls();
        }

        private void CreateControls()
        {
            // Заголовок
            Label titleLabel = new Label
            {
                Text = "👥 Управление пользователями",
                Font = new Font("Microsoft Sans Serif", 14, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(20, 20),
                Size = new Size(400, 30)
            };

            // Таблица пользователей
            DataGridView usersGrid = new DataGridView
            {
                Location = new Point(20, 70),
                Size = new Size(740, 400),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            usersGrid.DataSource = usersData;
            usersGrid.SelectionChanged += UsersGrid_SelectionChanged;

            // Кнопки управления
            Button changeRoleBtn = new Button
            {
                Text = "🔄 Изменить роль",
                Location = new Point(20, 490),
                Size = new Size(120, 35),
                BackColor = Color.LightBlue
            };
            changeRoleBtn.Click += ChangeRoleBtn_Click;

            Button toggleActiveBtn = new Button
            {
                Text = "✅ Активировать/Деактивировать",
                Location = new Point(150, 490),
                Size = new Size(200, 35),
                BackColor = Color.LightGreen
            };
            toggleActiveBtn.Click += ToggleActiveBtn_Click;

            Button resetPasswordBtn = new Button
            {
                Text = "🔑 Сбросить пароль",
                Location = new Point(360, 490),
                Size = new Size(140, 35),
                BackColor = Color.LightYellow
            };
            resetPasswordBtn.Click += ResetPasswordBtn_Click;

            // Новая кнопка удаления пользователя
            Button deleteUserBtn = new Button
            {
                Text = "🗑️ Удалить пользователя",
                Location = new Point(510, 490),
                Size = new Size(150, 35),
                BackColor = Color.LightCoral
            };
            deleteUserBtn.Click += DeleteUserBtn_Click;

            Button closeBtn = new Button
            {
                Text = "Закрыть",
                Location = new Point(670, 490),
                Size = new Size(90, 35),
                BackColor = Color.LightGray
            };
            closeBtn.Click += (s, e) => this.Close();

            // Добавляем элементы на форму
            this.Controls.AddRange(new Control[] {
                titleLabel, usersGrid, changeRoleBtn,
                toggleActiveBtn, resetPasswordBtn, deleteUserBtn, closeBtn
            });
        }

        private void LoadUsers()
        {
            usersData = securityManager.GetAllUsers();
        }

        private void UsersGrid_SelectionChanged(object sender, EventArgs e)
        {
            // Обновляем интерфейс при выборе пользователя
        }

        private void ChangeRoleBtn_Click(object sender, EventArgs e)
        {
            var grid = (DataGridView)this.Controls[1];
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пользователя", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = grid.SelectedRows[0];
            string username = row.Cells["Username"].Value.ToString();
            string currentRole = row.Cells["Role"].Value.ToString();

            using (var roleForm = new ChangeRoleForm(username, currentRole))
            {
                if (roleForm.ShowDialog() == DialogResult.OK)
                {
                    bool success = securityManager.ChangeUserRole(username, roleForm.NewRole);
                    if (success)
                    {
                        MessageBox.Show("Роль пользователя изменена", "Успех");
                        LoadUsers();
                    }
                }
            }
        }

        private void ToggleActiveBtn_Click(object sender, EventArgs e)
        {
            var grid = (DataGridView)this.Controls[1];
            if (grid.SelectedRows.Count == 0) return;

            DataGridViewRow row = grid.SelectedRows[0];
            string username = row.Cells["Username"].Value.ToString();
            bool isActive = Convert.ToBoolean(row.Cells["IsActive"].Value);

            string action = isActive ? "деактивировать" : "активировать";
            var result = MessageBox.Show($"Вы уверены, что хотите {action} пользователя {username}?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                bool success = securityManager.SetUserActiveStatus(username, !isActive);
                if (success)
                {
                    MessageBox.Show($"Пользователь {username} {action}ован", "Успех");
                    LoadUsers();
                }
            }
        }

        private void ResetPasswordBtn_Click(object sender, EventArgs e)
        {
            var grid = (DataGridView)this.Controls[1];
            if (grid.SelectedRows.Count == 0) return;

            DataGridViewRow row = grid.SelectedRows[0];
            string username = row.Cells["Username"].Value.ToString();

            string newPassword = GenerateRandomPassword();
            bool success = securityManager.ChangePassword(username, newPassword);

            if (success)
            {
                MessageBox.Show($"Пароль для {username} сброшен. Новый пароль: {newPassword}",
                    "Пароль сброшен", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DeleteUserBtn_Click(object sender, EventArgs e)
        {
            var grid = (DataGridView)this.Controls[1];
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пользователя для удаления", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = grid.SelectedRows[0];
            string username = row.Cells["Username"].Value.ToString();
            string currentUser = securityManager.GetCurrentUsername();

            // Запрещаем удаление самого себя
            if (username == currentUser)
            {
                MessageBox.Show("Вы не можете удалить свою собственную учетную запись!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Запрашиваем подтверждение
            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить пользователя {username}?\n\n" +
                "Это действие невозможно отменить!",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                bool success = securityManager.DeleteUser(username);
                if (success)
                {
                    MessageBox.Show($"Пользователь {username} успешно удален", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers();
                }
                else
                {
                    MessageBox.Show($"Не удалось удалить пользователя {username}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private string GenerateRandomPassword()
        {
            return Guid.NewGuid().ToString().Substring(0, 8);
        }
    }

    public class ChangeRoleForm : Form
    {
        public string NewRole { get; private set; }

        public ChangeRoleForm(string username, string currentRole)
        {
            this.Text = "Изменение роли пользователя";
            this.Size = new Size(300, 200);
            this.StartPosition = FormStartPosition.CenterParent;

            InitializeControls(username, currentRole);
        }

        private void InitializeControls(string username, string currentRole)
        {
            Label infoLabel = new Label
            {
                Text = $"Пользователь: {username}\nТекущая роль: {currentRole}",
                Location = new Point(20, 20),
                Size = new Size(250, 40)
            };

            Label roleLabel = new Label
            {
                Text = "Новая роль:",
                Location = new Point(20, 70),
                Size = new Size(80, 20)
            };

            ComboBox roleCombo = new ComboBox
            {
                Location = new Point(100, 70),
                Size = new Size(150, 20),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            roleCombo.Items.AddRange(new string[] { "Admin", "User" });
            roleCombo.SelectedItem = currentRole;

            Button okBtn = new Button
            {
                Text = "OK",
                Location = new Point(60, 120),
                Size = new Size(80, 30),
                DialogResult = DialogResult.OK
            };
            okBtn.Click += (s, e) =>
            {
                NewRole = roleCombo.SelectedItem.ToString();
                this.Close();
            };

            Button cancelBtn = new Button
            {
                Text = "Отмена",
                Location = new Point(160, 120),
                Size = new Size(80, 30),
                DialogResult = DialogResult.Cancel
            };

            this.Controls.AddRange(new Control[] {
                infoLabel, roleLabel, roleCombo, okBtn, cancelBtn
            });
        }
    }
}