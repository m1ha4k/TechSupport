using System.Windows;

namespace TechSupport.Client.Windows
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        // Проверка заполнения полей
        private void Login_Click(
            object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginBox.Text) ||
                string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                MessageBox.Show("Введите логин и пароль");
            }
            else
            {
                MessageBox.Show(
                    "Авторизация будет подключена через REST API");
            }
        }

        // Открытие окна регистрации
        private void Register_Click(
            object sender, RoutedEventArgs e)
        {
            RegisterWindow window = new RegisterWindow();

            window.ShowDialog();
        }
    }
}
