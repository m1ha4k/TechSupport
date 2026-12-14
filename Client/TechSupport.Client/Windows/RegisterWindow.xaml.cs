using System.Windows;

namespace TechSupport.Client.Windows
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        // Проверка регистрационных данных
        private void Register_Click(
            object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FullNameBox.Text) ||
                string.IsNullOrWhiteSpace(LoginBox.Text) ||
                string.IsNullOrWhiteSpace(PasswordBox.Password) ||
                string.IsNullOrWhiteSpace(ConfirmPasswordBox.Password))
            {
                MessageBox.Show("Заполните все поля");
            }
            else if (PasswordBox.Password.Length < 8)
            {
                MessageBox.Show(
                    "Пароль должен содержать минимум 8 символов");
            }
            else if (PasswordBox.Password !=
                     ConfirmPasswordBox.Password)
            {
                MessageBox.Show("Пароли не совпадают");
            }
            else
            {
                MessageBox.Show(
                    "Регистрация будет подключена через REST API");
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
