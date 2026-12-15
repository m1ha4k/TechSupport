using System.Windows;
using TechSupport.Client.Models;
using TechSupport.Client.Contexts;

namespace TechSupport.Client.Windows
{
    public partial class EmployeeWindow : Window
    {
        private UsersContext usersContext = new UsersContext();
        public EmployeeWindow()
        {
            InitializeComponent();

            Loaded += EmployeeWindow_Loaded;

            LoadRequests();
            LoadConsultations();
        }

        // Получение информации о сотруднике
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
                MessageBox.Show("Ошибка получения данных пользователя");
            }
        }

        // Загрузка демонстрационных заявок
        private void LoadRequests()
        {
            RequestsGrid.ItemsSource = new[]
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
            Recommendations = "Проверьте подключение монитора.",
            AttemptedActions = "Проверены кабели. Проблема осталась."
        },

        new RequestModel
        {
            Id = 3,
            EquipmentId = 3,
            Employee = "Лобанов Михаил Анатольевич",
            Title = "Не работает клавиатура",
            Description = "Клавиатура не реагирует на нажатия.",
            Status = "В работе",
            CreatedAt = "14.12.2026"
        }
    };
        }
        // Создание заявки
        private void CreateRequest_Click(
            object sender, RoutedEventArgs e)
        {
            if (EquipmentBox.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите оборудование");
            }
            else if (string.IsNullOrWhiteSpace(TitleBox.Text))
            {
                MessageBox.Show("Введите название заявки");
            }
            else if (string.IsNullOrWhiteSpace(DescriptionBox.Text))
            {
                MessageBox.Show("Введите описание неисправности");
            }
            else
            {
                MessageBox.Show(
                    "Данные заявки заполнены корректно. " +
                    "Отправка будет подключена через REST API");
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
        private void RefreshRequests_Click(
            object sender, RoutedEventArgs e)
        {
            LoadRequests();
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
            LoginWindow window = new LoginWindow();

            window.Show();

            Close();
        }
    }
}