using System;
using System.Drawing;
using System.Windows.Forms;

namespace stamps
{
    public partial class LoginForm : Form
    {
        private SecurityManager securityManager;
        private int loginAttempts = 0;
        private const int MAX_LOGIN_ATTEMPTS = 3;

        public string CurrentUsername { get; private set; }
        public string CurrentUserRole { get; private set; }
        public bool IsAuthenticated { get; private set; }

        public LoginForm()
        {
            InitializeComponent(); // Автоматически сгенерированный метод
            InitializeLogic();
        }

        private void InitializeLogic()
        {
            // Инициализация securityManager
            securityManager = Program.SecurityManager;

            // Настройка обработчиков событий
            SetupEventHandlers();

            // Установка фокуса
            usernameTextBox.Focus();

            // Обновление статуса
            UpdateStatusLabel();
        }

        private void SetupEventHandlers()
        {
            // Обработчики событий
            loginButton.Click += (s, e) => AuthenticateUser();
            registerButton.Click += (s, e) => ShowRegistrationForm();
            cancelButton.Click += (s, e) => Application.Exit();
            passwordTextBox.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter)
                    AuthenticateUser();
            };
        }

        private void UpdateStatusLabel()
        {
            statusLabel.Text = $"Попытки входа: {loginAttempts}/{MAX_LOGIN_ATTEMPTS}";
            statusLabel.ForeColor = loginAttempts > 0 ? Color.Red : Color.Gray;
        }

        private void AuthenticateUser()
        {
            string username = usernameTextBox.Text.Trim();
            string password = passwordTextBox.Text;

            if (!ValidateInput(username, password))
                return;

            try
            {
                bool isAuthenticated = securityManager.AuthenticateUser(username, password);

                if (isAuthenticated)
                {
                    HandleSuccessfulLogin(username);
                }
                else
                {
                    HandleFailedLogin();
                }
            }
            catch (Exception ex)
            {
                HandleAuthenticationError(ex);
            }
        }

        private bool ValidateInput(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите имя пользователя и пароль", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void HandleSuccessfulLogin(string username)
        {
            CurrentUsername = username;
            CurrentUserRole = securityManager.GetUserRole(username);
            IsAuthenticated = true;

            securityManager.LogAction(username, "SYSTEM_LOGIN", "Успешный вход в систему");

            MessageBox.Show($"Добро пожаловать, {username}!\nРоль: {CurrentUserRole}",
                "Успешная аутентификация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void HandleFailedLogin()
        {
            loginAttempts++;
            UpdateStatusLabel();

            if (loginAttempts >= MAX_LOGIN_ATTEMPTS)
            {
                HandleMaxAttemptsReached();
            }
            else
            {
                HandleRemainingAttempts();
            }
        }

        private void HandleMaxAttemptsReached()
        {
            MessageBox.Show("Превышено максимальное количество попыток входа. Приложение будет закрыто.",
                "Блокировка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Application.Exit();
        }

        private void HandleRemainingAttempts()
        {
            MessageBox.Show($"Неверное имя пользователя или пароль. Осталось попыток: {MAX_LOGIN_ATTEMPTS - loginAttempts}",
                "Ошибка аутентификации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            passwordTextBox.Clear();
            passwordTextBox.Focus();
        }

        private void HandleAuthenticationError(Exception ex)
        {
            MessageBox.Show($"Ошибка аутентификации: {ex.Message}", "Ошибка системы",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ShowRegistrationForm()
        {
            using (RegistrationForm regForm = new RegistrationForm(securityManager))
            {
                if (regForm.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("Регистрация успешна! Теперь вы можете войти в систему.",
                        "Успешная регистрация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}