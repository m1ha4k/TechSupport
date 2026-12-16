using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Diagnostics;
using TechSupport.Server.Services;

namespace TechSupport.Server.Middleware
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public LoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        // Обработка HTTP-запросов
        public async Task InvokeAsync(HttpContext context)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            string method = context.Request.Method;

            string requestId = context.TraceIdentifier;

            try
            {
                // Передача запроса следующему обработчику
                await _next(context);

                stopwatch.Stop();

                int statusCode = context.Response.StatusCode;

                string route = GetRoute(context);

                string message =
                    $"{method} {route} | " +
                    $"HTTP {statusCode} | " +
                    $"{stopwatch.ElapsedMilliseconds} мс | " +
                    $"ID: {requestId}";

                // Определение уровня логирования
                if (statusCode >= 500)
                {
                    ServerLogger.Error(message);
                }
                else if (statusCode >= 400)
                {
                    ServerLogger.Warning(message);
                }
                else
                {
                    ServerLogger.Info(message);
                }
            }
            catch (OperationCanceledException)
                when (context.RequestAborted.IsCancellationRequested)
            {
                stopwatch.Stop();

                ServerLogger.Warning(
                    $"{method} {GetRoute(context)} | " +
                    $"Запрос отменён клиентом | " +
                    $"{stopwatch.ElapsedMilliseconds} мс | " +
                    $"ID: {requestId}");

                throw;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                ServerLogger.Error(
                    $"{method} {GetRoute(context)} | " +
                    $"Необработанное исключение: " +
                    $"{ex.GetType().Name} | " +
                    $"{stopwatch.ElapsedMilliseconds} мс | " +
                    $"ID: {requestId}");

                throw;
            }
        }

        // Получение шаблона маршрута
        private static string GetRoute(HttpContext context)
        {
            var endpoint = context.GetEndpoint() as RouteEndpoint;

            string? route = endpoint?.RoutePattern.RawText;

            if (string.IsNullOrWhiteSpace(route))
            {
                return "[Маршрут не определён]";
            }

            return "/" + route.TrimStart('/');
        }
    }
}
