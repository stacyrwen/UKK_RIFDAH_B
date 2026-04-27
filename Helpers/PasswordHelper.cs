using System.Security.Cryptography;
using System.Text;

namespace UKK_RIFDAH_B.Helpers;

public static class PasswordHelper
{
    public static string Hash(string raw)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes);
    }
}
