using System;
using System.Windows;
using TechSupport.Client.Models;
using TechSupport.Client.Contexts;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Net.Http;
using System.Net;
using System.Windows.Media;
using TechSupport.Client.Services;

namespace TechSupport.Client.Windows
{
    public partial class EmployeeWindow : Window
    {
        private readonly UsersContext usersContext = new UsersContext();
        private readonly RequestsContext requestsContext = new RequestsContext();
        private readonly AiContext aiContext = new AiContext();
        private readonly EquipmentContext equipmentContext = new EquipmentContext();

        private ConsultationModel? currentConsultation;
        private int? selectedConsultationId;

        public EmployeeWindow()
        {
            InitializeComponent();

            Loaded += EmployeeWindow_Loaded;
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
                    UserNameText.Text =
                        "Пользователь: " + user.FullName;
                }
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Ошибка получения данных сотрудника");
            }

            await LoadRequestsAsync();
            await LoadConsultationsAsync();
            await LoadEquipmentAsync();
        }

        // Загрузка оборудования из внешней системы
        private async Task LoadEquipmentAsync()
        {
            if (!RefreshEquipmentButton.IsEnabled)
            {
                return;
            }

            try
            {
                RefreshEquipmentButton.IsEnabled = false;
                EquipmentBox.IsEnabled = false;

                uint? selectedId =
                    (EquipmentBox.SelectedItem as EquipmentModel)?.Id;

                EquipmentBox.ItemsSource = null;

                EquipmentStatusText.Text =
                    "Загрузка оборудования...";

                EquipmentStatusText.Foreground =
                    Brushes.Gray;

                Logger.Info(
                    "Начата загрузка оборудования");

                var equipment =
                    await equipmentContext.GetEquipmentAsync();

                EquipmentBox.ItemsSource = equipment;

                if (equipment.Count > 0)
                {
                    EquipmentBox.IsEnabled = true;

                    if (selectedId.HasValue)
                    {
                        EquipmentBox.SelectedValue =
                            selectedId.Value;
                    }

                    EquipmentStatusText.Text =
                        $"Загружено единиц оборудования: {equipment.Count}";

                    EquipmentStatusText.Foreground =
                        Brushes.Green;

                    Logger.Info(
                        $"Оборудование загружено. Количество: " +
                        $"{equipment.Count}");
                }
                else
                {
                    EquipmentStatusText.Text =
                        "Список оборудования пуст";

                    EquipmentStatusText.Foreground =
                        Brushes.DarkOrange;

                    Logger.Info(
                        "Список оборудования пуст");
                }
            }
            catch (HttpRequestException ex)
            {
                EquipmentStatusText.Foreground =
                    Brushes.Red;

                switch (ex.StatusCode)
                {
                    case HttpStatusCode.ServiceUnavailable:
                        EquipmentStatusText.Text =
                            "Система учёта оборудования не настроена";
                        break;

                    case HttpStatusCode.BadGateway:
                        EquipmentStatusText.Text =
                            "Система учёта оборудования недоступна " +
                            "или вернула некорректные данные";
                        break;

                    case HttpStatusCode.GatewayTimeout:
                        EquipmentStatusText.Text =
                            "Превышено время ожидания ответа";
                        break;

                    case HttpStatusCode.Unauthorized:
                        EquipmentStatusText.Text =
                            "Ошибка авторизации";
                        break;

                    default:
                        EquipmentStatusText.Text =
                            "Ошибка подключения к серверу";
                        break;
                }

                Logger.Info(
                    $"Ошибка загрузки оборудования: {ex.Message}");
            }
            catch (TaskCanceledException ex)
            {
                EquipmentStatusText.Text =
                    "Превышено время ожидания ответа сервера";

                EquipmentStatusText.Foreground =
                    Brushes.Red;

                Logger.Info(
                    $"Тайм-аут загрузки оборудования: {ex.Message}");
            }
            catch (Exception ex)
            {
                EquipmentStatusText.Text =
                    "Ошибка загрузки оборудования";

                EquipmentStatusText.Foreground =
                    Brushes.Red;

                Logger.Info(
                    $"Ошибка получения оборудования: {ex.Message}");
            }
            finally
            {
                RefreshEquipmentButton.IsEnabled = true;
            }
        }

        // Обновление списка оборудования
        private async void RefreshEquipmentButton_Click(
            object sender, RoutedEventArgs e)
        {
            Logger.Info(
                "Пользователь обновил список оборудования");

            await LoadEquipmentAsync();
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
            if (EquipmentBox.SelectedItem
                is not EquipmentModel equipment)
            {
                MessageBox.Show("Выберите оборудование");
                return;
            }

            if (equipment.Id == 0)
            {
                MessageBox.Show(
                    "Некорректный идентификатор оборудования");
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

            Button button = (Button)sender;
            button.IsEnabled = false;

            try
            {
                CreateRequestModel model =
                    new CreateRequestModel
                    {
                        EquipmentId = equipment.Id,
                        Title = TitleBox.Text.Trim(),
                        Description = DescriptionBox.Text.Trim(),
                        AiConsultationId = selectedConsultationId
                    };

                Logger.Info(
                    $"Создание заявки на оборудование " +
                    $"с ID {equipment.Id}");

                bool result =
                    await requestsContext.CreateRequestAsync(model);

                if (result)
                {
                    Logger.Info(
                        $"Заявка на оборудование с ID " +
                        $"{equipment.Id} успешно создана");

                    if (model.AiConsultationId.HasValue)
                    {
                        Logger.Info(
                            $"Создана заявка на основе консультации " +
                            $"GigaChat №{model.AiConsultationId.Value}");
                    }

                    MessageBox.Show("Заявка успешно создана");

                    EquipmentBox.SelectedIndex = -1;
                    TitleBox.Clear();
                    DescriptionBox.Clear();

                    selectedConsultationId = null;

                    await LoadRequestsAsync();

                    MainTabs.SelectedItem = RequestsTab;
                }
                else
                {
                    MessageBox.Show("Не удалось создать заявку");
                }
            }
            catch (Exception ex)
            {
                Logger.Info(
                    $"Ошибка создания заявки: {ex.Message}");

                MessageBox.Show("Ошибка подключения к серверу");
            }
            finally
            {
                button.IsEnabled = true;
            }
        }

        // Получение рекомендаций GigaChat
        private async void GetRecommendations_Click(
            object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ProblemBox.Text))
            {
                MessageBox.Show("Опишите неисправность");
                return;
            }

            Button button = (Button)sender;

            button.IsEnabled = false;
            ProblemBox.IsReadOnly = true;

            currentConsultation = null;

            RecommendationsBox.Clear();
            AttemptedActionsBox.Clear();
            IsSolvedBox.IsChecked = false;

            try
            {
                button.Content = "Получение рекомендаций...";

                CreateConsultationModel model =
                    new CreateConsultationModel
                    {
                        Problem = ProblemBox.Text.Trim()
                    };

                currentConsultation =
                    await aiContext.CreateConsultationAsync(model);

                if (currentConsultation != null)
                {
                    RecommendationsBox.Text =
                        currentConsultation.Recommendations;

                    await LoadConsultationsAsync();
                }
                else
                {
                    MessageBox.Show(
                        "Не удалось получить рекомендации");
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    "Ошибка получения рекомендаций: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
            finally
            {
                button.IsEnabled = true;
                button.Content = "Получить рекомендации";
                ProblemBox.IsReadOnly = false;
            }
        }

        // Сохранение результата консультации
        private async void SaveConsultation_Click(
            object sender, RoutedEventArgs e)
        {
            if (currentConsultation == null)
            {
                MessageBox.Show("Сначала получите рекомендации");
                return;
            }

            if (ProblemBox.Text.Trim() != currentConsultation.Problem)
            {
                MessageBox.Show(
                    "Описание изменилось. Получите новые рекомендации");
                return;
            }

            if (string.IsNullOrWhiteSpace(AttemptedActionsBox.Text))
            {
                MessageBox.Show("Укажите выполненные действия");
                return;
            }

            Button button = (Button)sender;
            button.IsEnabled = false;

            try
            {
                UpdateConsultationModel model =
                    new UpdateConsultationModel
                    {
                        AttemptedActions =
                            AttemptedActionsBox.Text.Trim(),

                        IsSolved = IsSolvedBox.IsChecked == true
                    };

                bool result =
                    await aiContext.UpdateConsultationAsync(
                        currentConsultation.Id, model);

                if (result)
                {
                    currentConsultation.AttemptedActions =
                        model.AttemptedActions;

                    currentConsultation.IsSolved =
                        model.IsSolved;

                    MessageBox.Show(
                        "Результат консультации успешно сохранён");

                    await LoadConsultationsAsync();
                }
                else
                {
                    MessageBox.Show(
                        "Не удалось сохранить результат консультации");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
            finally
            {
                button.IsEnabled = true;
            }
        }

        // Создание заявки на основе консультации
        private void CreateFromAi_Click(
            object sender, RoutedEventArgs e)
        {
            if (currentConsultation == null)
            {
                MessageBox.Show("Сначала получите рекомендации");
                return;
            }

            if (ProblemBox.Text.Trim() != currentConsultation.Problem)
            {
                MessageBox.Show(
                    "Описание изменилось. Получите новые рекомендации");
                return;
            }

            if (IsSolvedBox.IsChecked == true)
            {
                MessageBox.Show("Проблема уже устранена");
                return;
            }

            if (string.IsNullOrWhiteSpace(AttemptedActionsBox.Text))
            {
                MessageBox.Show("Укажите выполненные действия");
                return;
            }

            if (currentConsultation.AttemptedActions !=
                AttemptedActionsBox.Text.Trim() ||
                currentConsultation.IsSolved)
            {
                MessageBox.Show(
                    "Сначала сохраните результат консультации");
                return;
            }

            selectedConsultationId = currentConsultation.Id;

            Logger.Info(
                $"Начато оформление заявки на основе " +
                $"консультации №{currentConsultation.Id}");

            TitleBox.Text = "Неисправность оборудования";

            DescriptionBox.Text = currentConsultation.Problem;

            MainTabs.SelectedItem = CreateRequestTab;
        }

        // Получение истории консультаций с сервера
        private async Task LoadConsultationsAsync()
        {
            try
            {
                var consultations =
                    await aiContext.GetConsultationsAsync();

                ConsultationsGrid.ItemsSource = consultations;
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Ошибка загрузки истории консультаций");
            }
        }

        // Обновление истории консультаций
        private async void RefreshConsultations_Click(
            object sender, RoutedEventArgs e)
        {
            await LoadConsultationsAsync();
        }

        // Открытие выбранной консультации
        private void OpenConsultation_Click(
            object sender, RoutedEventArgs e)
        {
            if (ConsultationsGrid.SelectedItem
                is ConsultationModel consultation)
            {
                currentConsultation = consultation;

                ProblemBox.Text = consultation.Problem;

                RecommendationsBox.Text =
                    consultation.Recommendations;

                AttemptedActionsBox.Text =
                    consultation.AttemptedActions ?? "";

                IsSolvedBox.IsChecked = consultation.IsSolved;

                MainTabs.SelectedItem = AiTab;
            }
            else
            {
                MessageBox.Show("Выберите консультацию");
            }
        }

        // Очистка полей заявки
        private void ClearRequest_Click(
            object sender, RoutedEventArgs e)
        {
            EquipmentBox.SelectedIndex = -1;
            TitleBox.Clear();
            DescriptionBox.Clear();

            selectedConsultationId = null;

            Logger.Info("Поля создания заявки очищены");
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