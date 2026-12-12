namespace TechSupport.Server.Security
{
    public static class PasswordHelper
    {
        // Хеширование пароля
        public static string HashPassword(string Password)
        {
            return BCrypt.Net.BCrypt.HashPassword(Password);
        }

        // Проверка пароля
        public static bool VerifyPassword(string Password, string Hash)
        {
            return BCrypt.Net.BCrypt.Verify(Password, Hash);
        }
    }
}
