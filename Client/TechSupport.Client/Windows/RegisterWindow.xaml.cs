using System;
using System.Windows;
using TechSupport.Client.Contexts;
using TechSupport.Client.Models;
using TechSupport.Client.Services;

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
                Logger.Warning("Регистрация: не заполнены обязательные поля");
                MessageBox.Show("Заполните все поля");
                return;
            }

            if (PasswordBox.Password.Length < 8)
            {
                Logger.Warning("Регистрация: недостаточная длина папроля");
                MessageBox.Show(
                    "Пароль должен содержать минимум 8 символов");
                return;
            }

            if (PasswordBox.Password != ConfirmPasswordBox.Password)
            {
                Logger.Warning("Регистрация: Ведённые пароли не совпадают");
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
                MessageBox.Show("Не удалось выполнить регистрацию." +
                    "Проверьте подключение и работу сервера.");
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