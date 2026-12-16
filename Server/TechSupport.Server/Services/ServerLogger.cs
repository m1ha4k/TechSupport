using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace TechSupport.Server.Services
{
    public static class ServerLogger
    {
        // Путь к папке серверных журналов
        private static readonly string LogDirectory =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "TechSupport", "ServerLogs");

        // Синхронизация записи в файл
        private static readonly object LockObject = new object();

        // Запись события в журнал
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
                        $"server_{now:yyyy-MM-dd}.txt");

                    string logMessage =
                        $"[{now:dd.MM.yyyy HH:mm:ss}] " +
                        $"[{level}] " +
                        message.Replace('\r', ' ').Replace('\n', ' ');

                    // Запись в файл
                    File.AppendAllText(
                        filePath,
                        logMessage + Environment.NewLine,
                        Encoding.UTF8);

                    // Вывод в консоль сервера
                    Console.WriteLine(logMessage);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "Ошибка записи серверного лога: " +
                    ex.Message);
            }
        }

        // Информационное сообщение
        public static void Info(string message)
        {
            WriteLog("INFO", message);
        }

        // Предупреждение
        public static void Warning(string message)
        {
            WriteLog("WARNING", message);
        }

        // Ошибка
        public static void Error(string message)
        {
            WriteLog("ERROR", message);
        }
    }
}
