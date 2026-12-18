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
        private RequestsContext requestsContext = new RequestsContext();

        private StatusesContext statusesContext = new StatusesContext();
        public AdminWindow()
        {
            InitializeComponent();

            Loaded += AdminWindow_Loaded;
        }

        // Загрузка данных администратора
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

                await LoadStatusesAsync();
                await LoadRequestsAsync();
                await LoadUsersAsync();
            }
            catch (Exception)
            {
                MessageBox.Show("Ошибка загрузки данных администратора");
            }
        }
        // Получение статусов заявок
        private async Task LoadStatusesAsync()
        {
            try
            {
                var statuses = await statusesContext.GetStatusesAsync();

                statuses.Insert(0, new StatusModel
                {
                    Id = 0,
                    Name = "Все"
                });

                StatusFilterBox.ItemsSource = statuses;

                StatusFilterBox.SelectedIndex = 0;
            }
            catch (Exception)
            {
                MessageBox.Show("Ошибка загрузки статусов");
            }
        }
        // Получение и фильтрация заявок
        private async Task LoadRequestsAsync()
        {
            try
            {
                var requests = await requestsContext.GetRequestsAsync();

                if (StatusFilterBox.SelectedItem is StatusModel status
                    && status.Id != 0)
                {
                    requests = requests
                        .Where(x => x.StatusId == status.Id)
                        .ToList();
                }

                RequestsGrid.ItemsSource = requests;
            }
            catch (Exception)
            {
                MessageBox.Show("Ошибка загрузки заявок");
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

        // Обновление списка заявок
        private async void RefreshRequests_Click(
            object sender, RoutedEventArgs e)
        {
            await LoadRequestsAsync();
        }

        private async void RefreshUsers_Click(
            object sender, RoutedEventArgs e)
        {
            await LoadUsersAsync();
        }

        // Открытие и редактирование заявки
        private async void OpenRequest_Click(
            object sender, RoutedEventArgs e)
        {
            if (RequestsGrid.SelectedItem is RequestModel request)
            {
                RequestWindow window =
                    new RequestWindow(request, true);

                if (window.ShowDialog() == true)
                {
                    await LoadRequestsAsync();
                }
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
