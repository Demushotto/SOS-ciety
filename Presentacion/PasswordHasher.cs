using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace SeguimientoEducativo.Presentacion
{
    /// <summary>Almacena contraseñas con PBKDF2 y migra el formato antiguo al iniciar sesión.</summary>
    internal static class PasswordHasher
    {
        private const string Prefix = "pbkdf2-sha256";
        private const int Iterations = 210000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        public static string Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
            return Prefix + "$" + Iterations.ToString(CultureInfo.InvariantCulture) + "$" +
                Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
        }

        /// <summary>Verifica hashes actuales y admite contraseñas antiguas solo para migrarlas.</summary>
        public static bool Verify(string password, string storedValue, out string upgradedValue)
        {
            upgradedValue = null;
            if (password == null || storedValue == null) return false;

            string[] parts = storedValue.Split('$');
            if (parts.Length == 4 && parts[0] == Prefix &&
                int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture,
                    out int iterations) && iterations >= 100000 && iterations <= 1000000)
            {
                try
                {
                    byte[] salt = Convert.FromBase64String(parts[2]);
                    byte[] expected = Convert.FromBase64String(parts[3]);
                    byte[] actual = Rfc2898DeriveBytes.Pbkdf2(
                        password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
                    return CryptographicOperations.FixedTimeEquals(actual, expected);
                }
                catch (FormatException) { return false; }
                catch (ArgumentException) { return false; }
            }

            byte[] candidate = Encoding.UTF8.GetBytes(password);
            byte[] legacy = Encoding.UTF8.GetBytes(storedValue);
            if (!CryptographicOperations.FixedTimeEquals(candidate, legacy)) return false;
            upgradedValue = Hash(password);
            return true;
        }
    }
}
