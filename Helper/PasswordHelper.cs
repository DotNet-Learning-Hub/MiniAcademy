using System.Security.Cryptography;

namespace MiniAcademy.Helper;

public static class PasswordHelper
{
    const int Cost = 600_000;

    static byte[] Derive(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(password, salt, Cost, HashAlgorithmName.SHA256, 32);

    public static string Hash(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Derive(password, salt);
        return $"v1.{Cost}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public static bool Verify(string password, string stored)
    {
        string[] fields = stored.Split('.');
        if (fields.Length != 4 || fields[0] != "v1" || fields[1] != Cost.ToString())
            return false;
        try
        {
            byte[] salt = Convert.FromBase64String(fields[2]);
            byte[] expected = Convert.FromBase64String(fields[3]);
            return salt.Length == 16 && expected.Length == 32 &&
                   CryptographicOperations.FixedTimeEquals(Derive(password, salt), expected);
        }
        catch (FormatException) { return false; }
    }
}