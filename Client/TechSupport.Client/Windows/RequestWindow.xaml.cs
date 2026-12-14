using System.Windows;
using System.Windows.Controls;
using TechSupport.Client.Models;

namespace TechSupport.Client.Windows
{
    public partial class RequestWindow : Window
    {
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
            RequestNumberText.Text = $"Заявка №{request.Id}";

            EquipmentBox.Text = request.EquipmentId.ToString();
            EmployeeBox.Text = request.Employee;
            TitleBox.Text = request.Title;
            DescriptionBox.Text = request.Description;

            RecommendationsBox.Text =
                string.IsNullOrWhiteSpace(request.Recommendations)
                ? "Консультация отсутствует"
                : request.Recommendations;

            AttemptedActionsBox.Text =
                string.IsNullOrWhiteSpace(request.AttemptedActions)
                ? "Данные отсутствуют"
                : request.AttemptedActions;

            ResultBox.Text = request.Result;

            foreach (ComboBoxItem item in StatusBox.Items)
            {
                if (item.Content.ToString() == request.Status)
                {
                    StatusBox.SelectedItem = item;
                }
            }

            // Разграничение элементов интерфейса
            StatusBox.IsEnabled = isAdmin;
            ResultBox.IsReadOnly = !isAdmin;

            SaveButton.Visibility = isAdmin
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        // Проверка заполнения результата ремонта
        private void Save_Click(
            object sender, RoutedEventArgs e)
        {
            string status =
                (StatusBox.SelectedItem as ComboBoxItem)?
                .Content.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(status))
            {
                MessageBox.Show("Выберите статус заявки");
            }
            else if ((status == "Выполнена" ||
                      status == "Отклонена") &&
                      string.IsNullOrWhiteSpace(ResultBox.Text))
            {
                MessageBox.Show("Укажите результат ремонта");
            }
            else
            {
                MessageBox.Show(
                    "Данные заполнены корректно. " +
                    "Сохранение будет подключено через REST API");
            }
        }

        private void Close_Click(
            object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}