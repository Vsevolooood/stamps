using System;
using System.Windows.Forms;

namespace stamps
{
    internal static class Program
    {
        public static SecurityManager SecurityManager { get; private set; }
        public static BackupManager BackupManager { get; private set; }
        public static string CurrentUsername { get; set; }
        public static string CurrentUserRole { get; set; }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                // Инициализируем менеджеры
                string connectionString = "server=localhost;database=stamp_collection;uid=root;pwd=1234;";
                SecurityManager = new SecurityManager(connectionString);
                BackupManager = new BackupManager(connectionString); 

                // Показываем форму аутентификации
                using (LoginForm loginForm = new LoginForm())
                {
                    if (loginForm.ShowDialog() == DialogResult.OK && loginForm.IsAuthenticated)
                    {
                        // Сохраняем данные пользователя в статических свойствах
                        CurrentUsername = loginForm.CurrentUsername;
                        CurrentUserRole = loginForm.CurrentUserRole;

                        // Запускаем главную форму
                        Application.Run(new Form1());
                    }
                    else
                    {
                        // Выход, если аутентификация не удалась
                        Application.Exit();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при запуске приложения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}