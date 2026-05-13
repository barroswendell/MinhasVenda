using System.Security.Cryptography;
using System.Text;

namespace MinhasVenda.Domain.Security;

public static class SenhaHasher
{
    public static string CriarSalt()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
    }

    public static string GerarHash(string senha, string salt)
    {
        var bytes = Encoding.UTF8.GetBytes($"{salt}:{senha}");
        return Convert.ToBase64String(SHA256.HashData(bytes));
    }

    public static bool Verificar(string senha, string salt, string hash)
    {
        var hashInformado = GerarHash(senha, salt);
        return CryptographicOperations.FixedTimeEquals(
            Convert.FromBase64String(hashInformado),
            Convert.FromBase64String(hash));
    }
}
