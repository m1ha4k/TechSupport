using System.Windows;

namespace TechSupport.Client.Windows
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(
            object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginBox.Text) ||
                string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                MessageBox.Show("Введите логин и пароль");
            }
            else if (LoginBox.Text == "admin")
            {
                AdminWindow window = new AdminWindow();

                window.Show();

                Close();
            }
            else
            {
                EmployeeWindow window = new EmployeeWindow();

                window.Show();

                Close();
            }
        }

        private void Register_Click(
            object sender, RoutedEventArgs e)
        {
            RegisterWindow window = new RegisterWindow();

            window.ShowDialog();
        }
    }
}