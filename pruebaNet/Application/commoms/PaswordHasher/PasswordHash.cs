namespace Application.Commons.PasswordHasher
{
    public class PasswordHash
    {
        public static string HashPassword(string plainTextPassword)
        {
            return BCrypt.Net.BCrypt.HashPassword(plainTextPassword);
        }

        public static bool VerifyPassword(string plainTextPasswordAttempt, string storedHashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(plainTextPasswordAttempt, storedHashedPassword);
        }
    }
}
