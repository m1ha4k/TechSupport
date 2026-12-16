using System;
using System.Windows;
using TechSupport.Client.Contexts;
using TechSupport.Client.Models;
using TechSupport.Client.Services;

namespace TechSupport.Client.Windows
{
    public partial class LoginWindow : Window
    {
        private AuthContext authContext = new AuthContext();

        public LoginWindow()
        {
            InitializeComponent();
        }

        // Авторизация пользователя
        private async void Login_Click(
            object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginBox.Text) ||
                string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                Logger.Warning("Попытка авторизации с незаполненными полями");
                MessageBox.Show("Введите логин и пароль");
                return;
            }

            try
            {
                LoginModel model = new LoginModel
                {
                    Login = LoginBox.Text.Trim(),
                    Password = PasswordBox.Password
                };

                var user = await authContext.LoginAsync(model);

                Logger.Info("Токен авторизации установлен");

                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль");
                    return;
                }

                // Сохранение JWT-токена
                ApiContext.SetToken(user.Token);

                // Проверка роли пользователя
                if (user.Role == "Администратор")
                {
                    AdminWindow window = new AdminWindow();
                    window.Show();
                }
                else
                {
                    EmployeeWindow window = new EmployeeWindow();
                    window.Show();
                }

                Close();
            }
            catch (Exception)
            {
                MessageBox.Show("Ошибка подключения к серверу");
            }
        }

        // Переход к регистрации
        private void Register_Click(
            object sender, RoutedEventArgs e)
        {
            RegisterWindow window = new RegisterWindow();

            window.ShowDialog();
        }
    }
}