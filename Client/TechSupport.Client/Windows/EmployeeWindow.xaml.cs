using System.Windows;

namespace TechSupport.Client.Windows
{
    public partial class EmployeeWindow : Window
    {
        public EmployeeWindow()
        {
            InitializeComponent();

            LoadRequests();
        }

        // Загрузка демонстрационных заявок
        private void LoadRequests()
        {
            RequestsGrid.ItemsSource = new[]
            {
                new
                {
                    Id = 1,
                    EquipmentId = 1,
                    Title = "Компьютер не включается",
                    Status = "Выполнена",
                    CreatedAt = "14.12.2026"
                },

                new
                {
                    Id = 2,
                    EquipmentId = 2,
                    Title = "Нет изображения на мониторе",
                    Status = "Новая",
                    CreatedAt = "14.12.2026"
                },

                new
                {
                    Id = 3,
                    EquipmentId = 3,
                    Title = "Не работает клавиатура",
                    Status = "В работе",
                    CreatedAt = "14.12.2026"
                }
            };
        }

        // Обновление списка заявок
        private void RefreshRequests_Click(
            object sender, RoutedEventArgs e)
        {
            LoadRequests();
        }

        // Открытие выбранной заявки
        private void OpenRequest_Click(
            object sender, RoutedEventArgs e)
        {
            if (RequestsGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите заявку");
            }
            else
            {
                RequestWindow window = new RequestWindow();

                window.ShowDialog();
            }
        }

        // Выход из учётной записи
        private void Logout_Click(
            object sender, RoutedEventArgs e)
        {
            LoginWindow window = new LoginWindow();

            window.Show();

            Close();
        }
    }
}