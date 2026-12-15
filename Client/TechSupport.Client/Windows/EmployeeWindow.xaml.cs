using System;
using System.Windows;
using TechSupport.Client.Models;
using TechSupport.Client.Contexts;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace TechSupport.Client.Windows
{
    public partial class EmployeeWindow : Window
    {
        private readonly UsersContext usersContext = new UsersContext();
        private readonly RequestsContext requestsContext = new RequestsContext();

        public EmployeeWindow()
        {
            InitializeComponent();

            Loaded += EmployeeWindow_Loaded;

            LoadConsultations();
        }

        // Загрузка данных сотрудника
        private async void EmployeeWindow_Loaded(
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
                MessageBox.Show("Ошибка получения данных сотрудника");
            }

            await LoadRequestsAsync();
        }

        // Загрузка заявок сотрудника
        private async Task LoadRequestsAsync()
        {
            try
            {
                RequestsGrid.ItemsSource =
                    await requestsContext.GetRequestsAsync();
            }
            catch (Exception)
            {
                MessageBox.Show("Ошибка загрузки заявок");
            }
        }

        // Создание заявки
        private async void CreateRequest_Click(
            object sender, RoutedEventArgs e)
        {
            if (EquipmentBox.SelectedItem is not ComboBoxItem equipment)
            {
                MessageBox.Show("Выберите оборудование");
                return;
            }

            if (string.IsNullOrWhiteSpace(TitleBox.Text))
            {
                MessageBox.Show("Введите название заявки");
                return;
            }

            if (TitleBox.Text.Trim().Length > 200)
            {
                MessageBox.Show(
                    "Название не должно превышать 200 символов");
                return;
            }

            if (string.IsNullOrWhiteSpace(DescriptionBox.Text))
            {
                MessageBox.Show("Введите описание неисправности");
                return;
            }

            if (!uint.TryParse(equipment.Tag?.ToString(),
                out uint equipmentId))
            {
                MessageBox.Show("Ошибка выбора оборудования");
                return;
            }

            Button button = (Button)sender;
            button.IsEnabled = false;

            try
            {
                CreateRequestModel model = new CreateRequestModel
                {
                    EquipmentId = equipmentId,
                    Title = TitleBox.Text.Trim(),
                    Description = DescriptionBox.Text.Trim(),
                    AiConsultationId = null
                };

                bool result =
                    await requestsContext.CreateRequestAsync(model);

                if (result)
                {
                    MessageBox.Show("Заявка успешно создана");

                    EquipmentBox.SelectedIndex = -1;
                    TitleBox.Clear();
                    DescriptionBox.Clear();

                    await LoadRequestsAsync();

                    MainTabs.SelectedItem = RequestsTab;
                }
                else
                {
                    MessageBox.Show("Не удалось создать заявку");
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Ошибка подключения к серверу");
            }
            finally
            {
                button.IsEnabled = true;
            }
        }

        // Получение демонстрационных рекомендаций
        private void GetRecommendations_Click(
            object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ProblemBox.Text))
            {
                MessageBox.Show("Опишите неисправность");
            }
            else
            {
                RecommendationsBox.Text =
                    "Пример рекомендаций:\n\n" +
                    "1. Проверьте подключение кабелей.\n" +
                    "2. Проверьте питание оборудования.\n" +
                    "3. Перезагрузите компьютер.\n" +
                    "4. Если проблема осталась, создайте заявку.";
            }
        }

        // Проверка результата консультации
        private void SaveConsultation_Click(
            object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(RecommendationsBox.Text))
            {
                MessageBox.Show("Сначала получите рекомендации");
            }
            else if (string.IsNullOrWhiteSpace(AttemptedActionsBox.Text))
            {
                MessageBox.Show("Укажите выполненные действия");
            }
            else
            {
                MessageBox.Show(
                    "Результат заполнен корректно. " +
                    "Сохранение будет подключено через REST API");
            }
        }

        // Переход к созданию заявки
        private void CreateFromAi_Click(
            object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(RecommendationsBox.Text))
            {
                MessageBox.Show("Сначала получите рекомендации");
            }
            else if (IsSolvedBox.IsChecked == true)
            {
                MessageBox.Show("Проблема уже устранена");
            }
            else if (string.IsNullOrWhiteSpace(AttemptedActionsBox.Text))
            {
                MessageBox.Show("Укажите выполненные действия");
            }
            else
            {
                TitleBox.Text = "Неисправность оборудования";
                DescriptionBox.Text = ProblemBox.Text;

                MainTabs.SelectedItem = CreateRequestTab;
            }
        }

        // Загрузка демонстрационных консультаций
        private void LoadConsultations()
        {
            ConsultationsGrid.ItemsSource = new[]
            {
                new
                {
                    Id = 1,
                    Problem = "Нет изображения на мониторе",
                    Result = "Не устранена",
                    CreatedAt = "14.12.2026"
                },

                new
                {
                    Id = 2,
                    Problem = "Не работает клавиатура",
                    Result = "Устранена",
                    CreatedAt = "14.12.2026"
                }
            };
        }

        // Обновление истории консультаций
        private void RefreshConsultations_Click(
            object sender, RoutedEventArgs e)
        {
            LoadConsultations();
        }

        // Открытие консультации
        private void OpenConsultation_Click(
            object sender, RoutedEventArgs e)
        {
            if (ConsultationsGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите консультацию");
            }
            else
            {
                MessageBox.Show(
                    "Просмотр консультации будет подключён через REST API");
            }
        }

        // Очистка полей заявки
        private void ClearRequest_Click(
            object sender, RoutedEventArgs e)
        {
            EquipmentBox.SelectedIndex = -1;
            TitleBox.Clear();
            DescriptionBox.Clear();
        }

        // Обновление списка заявок
        private async void RefreshRequests_Click(
            object sender, RoutedEventArgs e)
        {
            await LoadRequestsAsync();
        }

        // Открытие выбранной заявки
        private void OpenRequest_Click(
            object sender, RoutedEventArgs e)
        {
            if (RequestsGrid.SelectedItem is RequestModel request)
            {
                RequestWindow window =
                    new RequestWindow(request, false);

                window.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите заявку");
            }
        }

        // Выход из учётной записи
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