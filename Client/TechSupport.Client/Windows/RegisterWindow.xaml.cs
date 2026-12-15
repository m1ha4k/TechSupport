using System;
using System.Windows;
using TechSupport.Client.Contexts;
using TechSupport.Client.Models;

namespace TechSupport.Client.Windows
{
    public partial class RegisterWindow : Window
    {
        private AuthContext authContext = new AuthContext();

        public RegisterWindow()
        {
            InitializeComponent();
        }

        // Регистрация пользователя
        private async void Register_Click(
            object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FullNameBox.Text) ||
                string.IsNullOrWhiteSpace(LoginBox.Text) ||
                string.IsNullOrWhiteSpace(PasswordBox.Password) ||
                string.IsNullOrWhiteSpace(ConfirmPasswordBox.Password))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            if (PasswordBox.Password.Length < 8)
            {
                MessageBox.Show(
                    "Пароль должен содержать минимум 8 символов");
                return;
            }

            if (PasswordBox.Password != ConfirmPasswordBox.Password)
            {
                MessageBox.Show("Пароли не совпадают");
                return;
            }

            try
            {
                RegisterModel model = new RegisterModel
                {
                    FullName = FullNameBox.Text.Trim(),
                    Login = LoginBox.Text.Trim(),
                    Password = PasswordBox.Password
                };

                bool result = await authContext.RegisterAsync(model);

                if (result)
                {
                    MessageBox.Show("Регистрация прошла успешно");

                    Close();
                }
                else
                {
                    MessageBox.Show(
                        "Не удалось зарегистрировать пользователя");
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Ошибка подключения к серверу");
            }
        }

        // Возвращение к авторизации
        private void Back_Click(
            object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}