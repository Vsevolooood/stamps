using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace stamps
{
    public partial class RegistrationForm : Form
    {
        private SecurityManager securityManager;


        private Label roleLabel;
        private ComboBox roleComboBox;
        private Label roleInfoLabel;

        public RegistrationForm(SecurityManager securityManager)
        {
            this.securityManager = securityManager;
            InitializeComponent();


            InitializeForm();
        }

        private void InitializeForm()
        {

            roleComboBox.SelectedIndex = 0;


            usernameTextBox.Focus();

            CheckRolePermissions();
        }

        private void CheckRolePermissions()
        {

            bool canCreateAdmin = CanCreateAdminUser();

            if (!canCreateAdmin)
            {

                roleComboBox.Enabled = false;
                roleComboBox.SelectedIndex = 0; // Принудительно ставим User

                roleInfoLabel.Text = "💡 Доступна только роль User (обычный пользователь)";
                roleInfoLabel.ForeColor = Color.OrangeRed;
            }
            else
            {
                roleComboBox.Enabled = true;
                roleInfoLabel.Text = "💡 User - обычный пользователь, Admin - полный доступ";
                roleInfoLabel.ForeColor = Color.Gray;
            }
        }

        // Обработчик изменения выбора роли
        private void RoleComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (roleComboBox.SelectedItem?.ToString() == "Admin")
            {
                roleInfoLabel.Text = "⚠️ ВНИМАНИЕ: Вы создаете администратора!";
                roleInfoLabel.ForeColor = Color.Red;
                roleInfoLabel.Font = new Font(roleInfoLabel.Font, FontStyle.Bold);
            }
            else
            {
                roleInfoLabel.Text = "💡 User - обычный пользователь, Admin - полный доступ";
                roleInfoLabel.ForeColor = Color.Gray;
                roleInfoLabel.Font = new Font(roleInfoLabel.Font, FontStyle.Regular);
            }
        }

        // Обработчик загрузки формы
        private void RegistrationForm_Load(object sender, EventArgs e)
        {
            // Дополнительная инициализация при необходимости
        }

        private void RegisterBtn_Click(object sender, EventArgs e)
        {
            RegisterUser(
                usernameTextBox.Text.Trim(),
                passwordTextBox.Text,
                confirmTextBox.Text,
                roleComboBox.SelectedItem?.ToString() ?? "User"
            );
        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void RegisterUser(string username, string password, string confirmPassword, string role)
        {
            // Валидация данных
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Введите имя пользователя", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                usernameTextBox.Focus();
                return;
            }

            if (username.Length < 3)
            {
                MessageBox.Show("Имя пользователя должно содержать минимум 3 символа", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                usernameTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите пароль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                passwordTextBox.Focus();
                return;
            }

            if (password.Length < 4)
            {
                MessageBox.Show("Пароль должен содержать минимум 4 символа", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                passwordTextBox.Focus();
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                confirmTextBox.Focus();
                return;
            }

            // Дополнительная проверка прав для создания администратора
            if (role == "Admin" && !CanCreateAdminUser())
            {
                MessageBox.Show("❌ Недостаточно прав для создания администратора.\n" +
                              "Только существующие администраторы могут создавать новых администраторов.",
                    "Ошибка прав доступа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                roleComboBox.SelectedIndex = 0;
                return;
            }

            try
            {
                // Создаем пользователя с выбранной ролью
                bool success = securityManager.CreateUser(username, password, role);

                if (success)
                {
                    // Логируем успешную регистрацию
                    securityManager.LogAction(username, "USER_SELF_REGISTERED",
                        $"Самостоятельная регистрация с ролью: {role}");

                    MessageBox.Show($"✅ Регистрация успешна!\n\n" +
                                  $"👤 Имя пользователя: {username}\n" +
                                  $"🎯 Роль: {role}\n\n" +
                                  $"{(role == "Admin" ? "⚠️ Вы создали администратора" : "✅ Создан обычный пользователь")}",
                        "Успешная регистрация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка регистрации: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Проверяем, можно ли создавать администраторов
        private bool CanCreateAdminUser()
        {
            // Если есть текущий пользователь в Program - проверяем его права
            if (!string.IsNullOrEmpty(Program.CurrentUsername))
            {
                return Program.CurrentUserRole == "Admin";
            }

            // Если нет текущего пользователя (первая регистрация в системе)
            // Проверяем, есть ли уже администраторы в системе
            return !HasExistingAdmins();
        }

        // Проверяем, есть ли уже администраторы в системе
        private bool HasExistingAdmins()
        {
            try
            {
                DataTable users = securityManager.GetAllUsers();
                if (users != null && users.Rows.Count > 0)
                {
                    foreach (DataRow row in users.Rows)
                    {
                        if (row["Role"].ToString() == "Admin" &&
                            Convert.ToBoolean(row["IsActive"]))
                        {
                            return true; // Админ уже существует
                        }
                    }
                }
                return false; // Админов нет - можно создать первого
            }
            catch
            {
                return false; // При ошибке считаем что админов нет
            }
        }
    }
}