using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using TechSupport.Client.Contexts;
using TechSupport.Client.Models;
using TechSupport.Client.Services;

namespace TechSupport.Client.Windows
{
    public partial class EmployeeWindow : Window
    {
        private readonly UsersContext usersContext =
            new UsersContext();

        private readonly RequestsContext requestsContext =
            new RequestsContext();

        private readonly AiContext aiContext =
            new AiContext();

        private readonly EquipmentContext equipmentContext =
            new EquipmentContext();

        private ConsultationModel? currentConsultation;

        private int? selectedConsultationId;

        // Полный список оборудования
        private List<EquipmentModel> allEquipment =
            new List<EquipmentModel>();

        // Флаг загрузки оборудования
        private bool isLoadingEquipment = false;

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
                var user =
                    await usersContext.GetCurrentUserAsync();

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

        // Загрузка аудиторий и оборудования
        private async Task LoadEquipmentAsync()
        {
            if (isLoadingEquipment)
            {
                return;
            }

            int? selectedRoomId =
                (RoomBox.SelectedItem as RoomModel)?.Id;

            uint? selectedEquipmentId =
                (EquipmentBox.SelectedItem as EquipmentModel)?.Id;

            isLoadingEquipment = true;

            try
            {
                RefreshEquipmentButton.IsEnabled = false;

                RoomBox.IsEnabled = false;
                EquipmentBox.IsEnabled = false;

                RoomBox.ItemsSource = null;
                EquipmentBox.ItemsSource = null;

                allEquipment.Clear();

                EquipmentStatusText.Text =
                    "Загрузка аудиторий и оборудования...";

                EquipmentStatusText.Foreground =
                    Brushes.Gray;

                Logger.Info(
                    "Начало загрузки аудиторий и оборудования");

                // Получение аудиторий и оборудования
                var roomsTask =
                    equipmentContext.GetRoomsAsync();

                var equipmentTask =
                    equipmentContext.GetEquipmentAsync();

                await Task.WhenAll(
                    roomsTask,
                    equipmentTask);

                var rooms = await roomsTask;

                allEquipment = await equipmentTask;

                // Сортировка аудиторий
                var sortedRooms = rooms
                    .OrderBy(x => x.Name)
                    .ToList();

                RoomBox.ItemsSource = sortedRooms;

                if (sortedRooms.Count > 0)
                {
                    RoomBox.IsEnabled = true;

                    // Восстановление выбранной аудитории
                    if (selectedRoomId.HasValue)
                    {
                        RoomBox.SelectedItem =
                            sortedRooms.FirstOrDefault(
                                x => x.Id == selectedRoomId.Value);
                    }

                    // Фильтрация оборудования
                    FilterEquipmentByRoom();

                    // Восстановление выбранного оборудования
                    if (selectedEquipmentId.HasValue)
                    {
                        var oldEquipment = EquipmentBox.Items
                            .OfType<EquipmentModel>()
                            .FirstOrDefault(
                                x => x.Id == selectedEquipmentId.Value);

                        if (oldEquipment != null)
                        {
                            EquipmentBox.SelectedItem =
                                oldEquipment;
                        }
                    }

                    Logger.Info(
                        $"Загружено аудиторий: {sortedRooms.Count}. " +
                        $"Оборудования: {allEquipment.Count}");
                }
                else
                {
                    EquipmentStatusText.Text =
                        "Список аудиторий пуст";

                    EquipmentStatusText.Foreground =
                        Brushes.DarkOrange;

                    Logger.Warning(
                        "Список аудиторий пуст");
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

                    case HttpStatusCode.Forbidden:

                        EquipmentStatusText.Text =
                            "Недостаточно прав доступа";

                        break;

                    default:

                        EquipmentStatusText.Text =
                            "Ошибка подключения к серверу";

                        break;
                }

                Logger.ApiError(
                    "Загрузка аудиторий и оборудования", ex);
            }
            catch (TaskCanceledException ex)
            {
                EquipmentStatusText.Text =
                    "Превышено время ожидания ответа сервера";

                EquipmentStatusText.Foreground =
                    Brushes.Red;

                Logger.ApiError(
                    "Загрузка аудиторий и оборудования", ex);
            }
            catch (Exception ex)
            {
                EquipmentStatusText.Text =
                    "Ошибка загрузки аудиторий и оборудования";

                EquipmentStatusText.Foreground =
                    Brushes.Red;

                Logger.ApiError(
                    "Загрузка аудиторий и оборудования", ex);
            }
            finally
            {
                isLoadingEquipment = false;

                RefreshEquipmentButton.IsEnabled = true;
            }
        }

        // Изменение выбранной аудитории
        private void RoomBox_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (isLoadingEquipment)
            {
                return;
            }

            FilterEquipmentByRoom();
        }

        // Фильтрация оборудования по аудитории
        private void FilterEquipmentByRoom()
        {
            EquipmentBox.SelectedIndex = -1;

            EquipmentBox.ItemsSource = null;

            EquipmentBox.IsEnabled = false;

            // Проверка выбора аудитории
            if (RoomBox.SelectedItem is not RoomModel room)
            {
                EquipmentStatusText.Text =
                    RoomBox.Items.Count == 0
                    ? "Список аудиторий пуст"
                    : "Выберите аудиторию";

                EquipmentStatusText.Foreground =
                    Brushes.Gray;

                return;
            }

            // Получение оборудования выбранной аудитории
            var filteredEquipment = allEquipment
                .Where(x => x.CurrentRoomId == room.Id)
                .OrderBy(x => x.Name)
                .ToList();

            EquipmentBox.ItemsSource = filteredEquipment;

            if (filteredEquipment.Count > 0)
            {
                EquipmentBox.IsEnabled = true;

                EquipmentStatusText.Text =
                    $"Аудитория {room.Name}. " +
                    $"Найдено оборудования: {filteredEquipment.Count}";

                EquipmentStatusText.Foreground =
                    Brushes.Green;

                Logger.Info(
                    $"Выбрана аудитория {room.Name}. " +
                    $"Количество оборудования: {filteredEquipment.Count}");
            }
            else
            {
                EquipmentBox.IsEnabled = false;

                EquipmentStatusText.Text =
                    $"В аудитории {room.Name} оборудование отсутствует";

                EquipmentStatusText.Foreground =
                    Brushes.DarkOrange;

                Logger.Warning(
                    $"В аудитории {room.Name} оборудование отсутствует");
            }
        }

        // Обновление аудиторий и оборудования
        private async void RefreshEquipmentButton_Click(
            object sender, RoutedEventArgs e)
        {
            Logger.Info(
                "Пользователь обновил список аудиторий и оборудования");

            await LoadEquipmentAsync();
        }

        // Получение списка заявок
        private async Task LoadRequestsAsync()
        {
            try
            {
                RequestsGrid.ItemsSource =
                    await requestsContext.GetRequestsAsync();
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Ошибка загрузки заявок");
            }
        }

        // Создание новой заявки
        private async void CreateRequest_Click(
            object sender, RoutedEventArgs e)
        {
            // Проверка окончания загрузки
            if (isLoadingEquipment)
            {
                MessageBox.Show(
                    "Дождитесь загрузки оборудования");

                return;
            }

            // Проверка выбора аудитории
            if (RoomBox.SelectedItem is not RoomModel room)
            {
                Logger.Warning(
                    "Попытка создания заявки без выбора аудитории");

                MessageBox.Show(
                    "Выберите аудиторию");

                return;
            }

            // Проверка выбора оборудования
            if (EquipmentBox.SelectedItem
                is not EquipmentModel equipment)
            {
                Logger.Warning(
                    "Попытка создания заявки без выбора оборудования");

                MessageBox.Show(
                    "Выберите оборудование");

                return;
            }

            // Проверка идентификатора оборудования
            if (equipment.Id == 0)
            {
                MessageBox.Show(
                    "Некорректный идентификатор оборудования");

                return;
            }

            // Проверка принадлежности оборудования аудитории
            if (equipment.CurrentRoomId != room.Id)
            {
                Logger.Warning(
                    "Оборудование не принадлежит выбранной аудитории");

                MessageBox.Show(
                    "Выберите оборудование из указанной аудитории");

                return;
            }

            // Проверка названия заявки
            if (string.IsNullOrWhiteSpace(TitleBox.Text))
            {
                MessageBox.Show(
                    "Введите название заявки");

                return;
            }

            if (TitleBox.Text.Trim().Length > 200)
            {
                MessageBox.Show(
                    "Название не должно превышать 200 символов");

                return;
            }

            // Проверка описания неисправности
            if (string.IsNullOrWhiteSpace(DescriptionBox.Text))
            {
                MessageBox.Show(
                    "Введите описание неисправности");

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

                        Description =
                            DescriptionBox.Text.Trim(),

                        AiConsultationId =
                            selectedConsultationId
                    };

                Logger.Info(
                    $"Создание заявки. " +
                    $"Аудитория: {room.Name}. " +
                    $"ID оборудования: {equipment.Id}");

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

                    MessageBox.Show(
                        "Заявка успешно создана");

                    // Очистка полей
                    RoomBox.SelectedIndex = -1;

                    EquipmentBox.SelectedIndex = -1;

                    TitleBox.Clear();

                    DescriptionBox.Clear();

                    selectedConsultationId = null;

                    // Обновление списка заявок
                    await LoadRequestsAsync();

                    MainTabs.SelectedItem = RequestsTab;
                }
                else
                {
                    MessageBox.Show(
                        "Не удалось создать заявку");
                }
            }
            catch (Exception ex)
            {
                Logger.ApiError(
                    "Создание заявки", ex);

                MessageBox.Show(
                    "Ошибка подключения к серверу");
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
                MessageBox.Show(
                    "Опишите неисправность");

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
                button.Content =
                    "Получение рекомендаций...";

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
                    "Ошибка получения рекомендаций: " +
                    ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка: " + ex.Message);
            }
            finally
            {
                button.IsEnabled = true;

                button.Content =
                    "Получить рекомендации";

                ProblemBox.IsReadOnly = false;
            }
        }

        // Сохранение результатов консультации
        private async void SaveConsultation_Click(
            object sender, RoutedEventArgs e)
        {
            if (currentConsultation == null)
            {
                MessageBox.Show(
                    "Сначала получите рекомендации");

                return;
            }

            if (ProblemBox.Text.Trim() !=
                currentConsultation.Problem)
            {
                MessageBox.Show(
                    "Описание изменилось. Получите новые рекомендации");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                AttemptedActionsBox.Text))
            {
                MessageBox.Show(
                    "Укажите выполненные действия");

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

                        IsSolved =
                            IsSolvedBox.IsChecked == true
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
                MessageBox.Show(
                    "Ошибка: " + ex.Message);
            }
            finally
            {
                button.IsEnabled = true;
            }
        }

        // Создание заявки на основе консультации GigaChat
        private void CreateFromAi_Click(
            object sender, RoutedEventArgs e)
        {
            if (currentConsultation == null)
            {
                MessageBox.Show(
                    "Сначала получите рекомендации");

                return;
            }

            if (ProblemBox.Text.Trim() !=
                currentConsultation.Problem)
            {
                MessageBox.Show(
                    "Описание изменилось. Получите новые рекомендации");

                return;
            }

            if (IsSolvedBox.IsChecked == true)
            {
                MessageBox.Show(
                    "Проблема уже устранена");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                AttemptedActionsBox.Text))
            {
                MessageBox.Show(
                    "Укажите выполненные действия");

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

            selectedConsultationId =
                currentConsultation.Id;

            Logger.Info(
                $"Начато оформление заявки на основе " +
                $"консультации №{currentConsultation.Id}");

            // Сброс выбранной аудитории и оборудования
            RoomBox.SelectedIndex = -1;

            EquipmentBox.SelectedIndex = -1;

            TitleBox.Text =
                "Неисправность оборудования";

            DescriptionBox.Text =
                currentConsultation.Problem;

            MainTabs.SelectedItem = CreateRequestTab;
        }

        // Загрузка истории консультаций
        private async Task LoadConsultationsAsync()
        {
            try
            {
                var consultations =
                    await aiContext.GetConsultationsAsync();

                ConsultationsGrid.ItemsSource =
                    consultations;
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

                ProblemBox.Text =
                    consultation.Problem;

                RecommendationsBox.Text =
                    consultation.Recommendations;

                AttemptedActionsBox.Text =
                    consultation.AttemptedActions ?? "";

                IsSolvedBox.IsChecked =
                    consultation.IsSolved;

                MainTabs.SelectedItem = AiTab;
            }
            else
            {
                MessageBox.Show(
                    "Выберите консультацию");
            }
        }

        // Очистка формы создания заявки
        private void ClearRequest_Click(
            object sender, RoutedEventArgs e)
        {
            RoomBox.SelectedIndex = -1;

            EquipmentBox.SelectedIndex = -1;

            TitleBox.Clear();

            DescriptionBox.Clear();

            selectedConsultationId = null;

            Logger.Info(
                "Поля создания заявки очищены");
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
            if (RequestsGrid.SelectedItem
                is RequestModel request)
            {
                RequestWindow window =
                    new RequestWindow(request, false);

                window.ShowDialog();
            }
            else
            {
                MessageBox.Show(
                    "Выберите заявку");
            }
        }

        // Выход из учётной записи
        private void Logout_Click(
            object sender, RoutedEventArgs e)
        {
            Logger.Info(
                "Выход сотрудника из системы");

            ApiContext.ClearToken();

            LoginWindow window = new LoginWindow();

            window.Show();

            Close();
        }
    }
}
