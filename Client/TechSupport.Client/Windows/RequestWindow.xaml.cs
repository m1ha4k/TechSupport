using System;
using System.Windows;
using System.Windows.Controls;
using TechSupport.Client.Models;
using TechSupport.Client.Contexts;

namespace TechSupport.Client.Windows
{
    public partial class RequestWindow : Window
    {
        private readonly RequestsContext requestsContext =
            new RequestsContext();

        private readonly int requestId;

        public RequestWindow()
        {
            InitializeComponent();

            StatusBox.IsEnabled = false;
            ResultBox.IsReadOnly = true;
            SaveButton.Visibility = Visibility.Collapsed;
        }

        public RequestWindow(RequestModel request, bool isAdmin)
            : this()
        {
            requestId = request.Id;

            RequestNumberText.Text = $"Заявка №{request.Id}";

            EquipmentBox.Text = request.EquipmentId.ToString();
            EmployeeBox.Text = request.Employee;
            TitleBox.Text = request.Title;
            DescriptionBox.Text = request.Description;

            // Рекомендации искусственного интеллекта
            RecommendationsBox.Text =
                string.IsNullOrWhiteSpace(request.Recommendations)
                ? "Консультация отсутствует"
                : request.Recommendations;

            // Выполненные действия сотрудника
            AttemptedActionsBox.Text =
                string.IsNullOrWhiteSpace(request.AttemptedActions)
                ? "Данные отсутствуют"
                : request.AttemptedActions;

            ResultBox.Text = request.Result ?? "";

            // Установка текущего статуса
            foreach (ComboBoxItem item in StatusBox.Items)
            {
                if (item.Tag?.ToString() == request.StatusId.ToString())
                {
                    StatusBox.SelectedItem = item;
                    break;
                }
            }

            // Разграничение прав доступа
            StatusBox.IsEnabled = isAdmin;
            ResultBox.IsReadOnly = !isAdmin;

            SaveButton.Visibility = isAdmin
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        // Сохранение изменений заявки
        private async void Save_Click(
            object sender, RoutedEventArgs e)
        {
            if (StatusBox.SelectedItem is not ComboBoxItem status)
            {
                MessageBox.Show("Выберите статус заявки");
                return;
            }

            if (!int.TryParse(status.Tag?.ToString(),
                out int statusId))
            {
                MessageBox.Show("Ошибка выбора статуса");
                return;
            }

            if ((statusId == 3 || statusId == 4) &&
                string.IsNullOrWhiteSpace(ResultBox.Text))
            {
                MessageBox.Show("Укажите результат ремонта");
                return;
            }

            SaveButton.IsEnabled = false;

            try
            {
                UpdateRequestModel model = new UpdateRequestModel
                {
                    StatusId = statusId,
                    Result = ResultBox.Text.Trim()
                };

                bool result =
                    await requestsContext.UpdateRequestAsync(
                        requestId, model);

                if (result)
                {
                    MessageBox.Show("Заявка успешно обновлена");

                    DialogResult = true;
                }
                else
                {
                    MessageBox.Show(
                        "Не удалось обновить заявку");
                }
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Ошибка подключения к серверу");
            }
            finally
            {
                SaveButton.IsEnabled = true;
            }
        }

        // Закрытие окна
        private void Close_Click(
            object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}