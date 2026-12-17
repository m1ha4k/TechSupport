using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Threading.Tasks;
using System.Net.Http;
using TechSupport.Client.Models;
using TechSupport.Client.Contexts;
using TechSupport.Client.Services;

namespace TechSupport.Client.Windows
{
    public partial class RequestWindow : Window
    {
        private readonly RequestsContext requestsContext =
            new RequestsContext();

        private readonly EquipmentContext equipmentContext =
            new EquipmentContext();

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

            EmployeeBox.Text = request.Employee;
            TitleBox.Text = request.Title;
            DescriptionBox.Text = request.Description;

            Logger.Info($"Открыта заявка №{request.Id}");

            // Загрузка информации об оборудовании
            if (request.Equipment != null)
            {
                DisplayEquipment(request.Equipment);
            }
            else
            {
                EquipmentBox.Text =
                    $"Оборудование №{request.EquipmentId}";

                Loaded += async (sender, e) =>
                {
                    await LoadEquipmentAsync(request.EquipmentId);
                };
            }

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
                if (item.Tag?.ToString() ==
                    request.StatusId.ToString())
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

        // Получение информации об оборудовании
        private async Task LoadEquipmentAsync(uint equipmentId)
        {
            try
            {
                EquipmentInfoText.Text =
                    "Загрузка информации об оборудовании...";

                EquipmentInfoText.Foreground = Brushes.Gray;

                Logger.Info(
                    $"Получение информации об оборудовании " +
                    $"с ID {equipmentId}");

                var equipment =
                    await equipmentContext
                        .GetEquipmentByIdAsync(equipmentId);

                if (equipment != null &&
                    equipment.Id == equipmentId)
                {
                    DisplayEquipment(equipment);
                }
                else
                {
                    ShowUnavailableEquipment(
                        equipmentId,
                        "Оборудование не найдено в реестре");

                    Logger.Info(
                        $"Оборудование с ID {equipmentId} не найдено");
                }
            }
            catch (HttpRequestException ex)
            {
                ShowUnavailableEquipment(
                    equipmentId,
                    "Система учёта оборудования недоступна");

                Logger.Error(
                    $"Ошибка получения оборудования: {ex.Message}");
            }
            catch (TaskCanceledException ex)
            {
                ShowUnavailableEquipment(
                    equipmentId,
                    "Превышено время ожидания ответа сервера");

                Logger.Error(
                    $"Тайм-аут получения оборудования: {ex.Message}");
            }
            catch (Exception ex)
            {
                ShowUnavailableEquipment(
                    equipmentId,
                    "Не удалось загрузить информацию об оборудовании");

                Logger.Error(
                    $"Ошибка загрузки оборудования: {ex.Message}");
            }
        }

        // Отображение информации об оборудовании
        private void DisplayEquipment(EquipmentModel equipment)
        {
            EquipmentBox.Text =
                equipment.Name ?? "Не указано";

            InventoryNumberBox.Text =
                equipment.InventoryNumber ?? "Не указан";

            EquipmentTypeBox.Text =
                equipment.EquipmentTypeName ?? "Не указан";

            CharacteristicsBox.Text =
                equipment.Characteristics ?? "Не указаны";

            RoomNumberBox.Text =
                equipment.CurrentRoomNumber ?? "Не указан";

            ResponsiblePersonBox.Text =
                equipment.CurrentMolFullName ?? "Не указано";

            EquipmentStatusBox.Text =
                equipment.Status ?? "Не указано";

            EquipmentInfoText.Text =
                "Информация получена из системы учёта оборудования";

            EquipmentInfoText.Foreground = Brushes.Green;

            Logger.Info(
                $"Информация об оборудовании с ID " +
                $"{equipment.Id} отображена");
        }

        // Отображение данных при недоступности внешней системы
        private void ShowUnavailableEquipment(
            uint equipmentId, string message)
        {
            EquipmentBox.Text =
                $"Оборудование №{equipmentId}";

            InventoryNumberBox.Text = "Нет данных";
            EquipmentTypeBox.Text = "Нет данных";
            CharacteristicsBox.Text = "Нет данных";
            RoomNumberBox.Text = "Нет данных";
            ResponsiblePersonBox.Text = "Нет данных";
            EquipmentStatusBox.Text = "Нет данных";

            EquipmentInfoText.Text = message;
            EquipmentInfoText.Foreground = Brushes.Red;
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
                UpdateRequestModel model =
                    new UpdateRequestModel
                    {
                        StatusId = statusId,
                        Result = ResultBox.Text.Trim()
                    };

                bool result =
                    await requestsContext.UpdateRequestAsync(
                        requestId, model);

                if (result)
                {
                    Logger.Info(
                        $"Заявка №{requestId} успешно обновлена");

                    MessageBox.Show("Заявка успешно обновлена");

                    DialogResult = true;
                }
                else
                {
                    MessageBox.Show(
                        "Не удалось обновить заявку");
                }
            }
            catch (Exception ex)
            {
                Logger.Error(
                    $"Ошибка обновления заявки №{requestId}: " +
                    $"{ex.Message}");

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