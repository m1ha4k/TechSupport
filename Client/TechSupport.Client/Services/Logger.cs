using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text;


namespace TechSupport.Client.Services
{
    public static class Logger
    {
        private static readonly string LogDirectory =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "TechSupport", "Logs");
        private static readonly object LockObject = new object();
        private static void WriteLog(string level, string message)
        {
            try
            {
                lock (LockObject)
                {
                    Directory.CreateDirectory(LogDirectory);
                    DateTime now = DateTime.Now;
                    string filePath = Path.Combine(
                        LogDirectory,
                        $"log_{now:yyyy-MM-dd}.txt");

                    string logMessage =
                        $"[{now:yyyy-MM-dd HH:mm:ss}]" +
                        $"[{level}] {message.Replace('\r', ' ').Replace('\n', ' ')}";
                    File.AppendAllText(
                        filePath,
                        logMessage + Environment.NewLine,
                        Encoding.UTF8);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Ошибка записи лога: " + ex.Message);
            }
        }
        public static void Info(string message)
        {
            WriteLog("INFO" , message);
        }
        public static void Warning(string message)
        {
            WriteLog("WARNING", message);
        }
        public static void Error(string message)
        {
            WriteLog("ERROR", message);
        }
        // Логирование ошибок при работе с REST API
        public static void ApiError(string operation, Exception ex)
        {
            if (ex is HttpRequestException httpException)
            {
                if (httpException.StatusCode.HasValue)
                {
                    int code = (int)httpException.StatusCode.Value;

                    if (code >= 400 && code < 500)
                    {
                        Warning(
                            $"{operation}. Ошибка запроса HTTP {code}");
                    }
                    else
                    {
                        Error(
                            $"{operation}. Ошибка HTTP {code}");
                    }
                }
                else
                {
                    Error(
                        $"{operation}. Ошибка подключения к серверу");
                }
            }
            else if (ex is TaskCanceledException)
            {
                Error(
                    $"{operation}. Запрос отменён или превышено время ожидания");
            }
            else
            {
                Error(
                    $"{operation}. Ошибка: {ex.GetType().Name}");
            }
        }

    }
}
