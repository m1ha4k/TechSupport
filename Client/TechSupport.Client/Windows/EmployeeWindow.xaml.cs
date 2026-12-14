using System.Windows;

namespace TechSupport.Client.Windows
{
    public partial class EmployeeWindow : Window
    {
        public EmployeeWindow()
        {
            InitializeComponent();

            LoadRequests();
            LoadConsultations();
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