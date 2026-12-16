using System.Windows;
using TechSupport.Client.Services;

namespace TechSupport.Client
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            Logger.Info("Запуск приложения TechSupport");

            base.OnStartup(e);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            Logger.Info("Завершение работы приложения TechSupport");

            base.OnExit(e);
        }
    }

}
