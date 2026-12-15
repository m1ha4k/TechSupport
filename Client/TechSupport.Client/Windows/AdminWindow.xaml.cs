using System;
using System.Threading.Tasks;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using TechSupport.Client.Models;
using TechSupport.Client.Contexts;

namespace TechSupport.Client.Windows
{
    public partial class AdminWindow : Window
    {
        private readonly UsersContext usersContext = new UsersContext();
        public AdminWindow()
        {
            InitializeComponent();

            Loaded += AdminWindow_Loaded;

            LoadRequests();
        }

        // Получение информации об администраторе
        private async void AdminWindow_Loaded(
            object sender, RoutedEventArgs e)
        {
            try
            {
                var user = await usersContext.GetCurrentUserAsync();

                if (user != null)
                {
                    UserNameText.Text = "Пользователь: " + user.FullName;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Ошибка получения данных пользователя");
            }

            await LoadUsersAsync();
        }

        // Загрузка демонстрационных заявок
        private void LoadRequests()
        {
            var requests = new[]
            {
                new RequestModel
                {
                    Id = 1,
                    EquipmentId = 1,
                    Employee = "Лобанов Михаил Анатольевич",
                    Title = "Компьютер не включается",
                    Description = "Компьютер не реагирует на кнопку питания.",
                    Status = "Выполнена",
                    CreatedAt = "14.12.2026",
                    Result = "Работоспособность восстановлена."
                },

                new RequestModel
                {
                    Id = 2,
                    EquipmentId = 2,
                    Employee = "Лобанов Михаил Анатольевич",
                    Title = "Нет изображения на мониторе",
                    Description = "Компьютер включается, но изображения нет.",
                    Status = "Новая",
                    CreatedAt = "14.12.2026",
                    Recommendations = "Проверьте питание и подключение монитора.",
                    AttemptedActions = "Проверены кабели. Проблема осталась."
                },

                new RequestModel
                {
                    Id = 3,
                    EquipmentId = 3,
                    Employee = "Иванов Иван Иванович",
                    Title = "Не работает клавиатура",
                    Description = "Клавиатура не реагирует на нажатия.",
                    Status = "В работе",
                    CreatedAt = "14.12.2026"
                }
            };

            string status =
                (StatusFilterBox.SelectedItem as ComboBoxItem)?
                .Content.ToString() ?? "Все";

            if (status == "Все")
            {
                RequestsGrid.ItemsSource = requests;
            }
            else
            {
                RequestsGrid.ItemsSource = requests
                    .Where(x => x.Status == status)
                    .ToList();
            }
        }

        // Получение пользователей с сервера
        private async Task LoadUsersAsync()
        {
            try
            {
                UsersGrid.ItemsSource = await usersContext.GetUsersAsync();
            }
            catch (Exception)
            {
                MessageBox.Show("Ошибка загрузки пользователей");
            }
        }

        private void RefreshRequests_Click(
            object sender, RoutedEventArgs e)
        {
            LoadRequests();
        }

        private async void RefreshUsers_Click(
            object sender, RoutedEventArgs e)
        {
            await LoadUsersAsync();
        }

        private void OpenRequest_Click(
            object sender, RoutedEventArgs e)
        {
            if (RequestsGrid.SelectedItem is RequestModel request)
            {
                RequestWindow window =
                    new RequestWindow(request, true);

                window.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите заявку");
            }
        }

        private void Logout_Click(
            object sender, RoutedEventArgs e)
        {
            ApiContext.ClearToken();
            LoginWindow window = new LoginWindow();

            window.Show();

            Close();
        }
    }
}
