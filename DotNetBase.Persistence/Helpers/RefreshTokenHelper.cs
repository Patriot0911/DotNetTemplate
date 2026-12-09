using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace DotNetBase.Persistence.Helpers
{
    public static class RefreshTokenHelper
    {
        private const int TokenBytes = 64;

        // Opaque, URL-safe random token returned to the client.
        public static string Generate() =>
            Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(TokenBytes));

        // SHA-256 hex. Only this value is stored in the database.
        public static string Hash(string token) =>
            Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}
