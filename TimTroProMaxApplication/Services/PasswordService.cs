using BCrypt.Net;

namespace TimTroProMaxApplication.Services
{
    public class PasswordService : IPasswordService
    {
        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, 12);
        }

        public bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }

        public string GenerateRandomToken()
        {
            return Guid.NewGuid().ToString("N");
        }
    }
}
