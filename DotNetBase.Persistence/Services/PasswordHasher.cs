using DotNetBase.Persistence.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace DotNetBase.Persistence.Services
{
    // ASP.NET Core Identity hasher: PBKDF2-HMAC-SHA512, 100k iterations, salted, versioned format.
    public class PasswordHasher : IPasswordHasher
    {
        private static readonly PasswordHasher<object> Hasher = new();
        private static readonly object User = new();

        public string Hash(string password) => Hasher.HashPassword(User, password);

        public PasswordCheck Verify(string passwordHash, string password) =>
            Hasher.VerifyHashedPassword(User, passwordHash, password) switch
            {
                PasswordVerificationResult.Success => PasswordCheck.Success,
                PasswordVerificationResult.SuccessRehashNeeded => PasswordCheck.SuccessRehashNeeded,
                _ => PasswordCheck.Failed
            };
    }
}
