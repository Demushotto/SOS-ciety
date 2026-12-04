using System.Linq;

namespace SeguimientoEducativo.Presentacion
{
                                                                                     
    internal static class PasswordPolicy
    {
        public const string Description =
            "Usa 7 caracteres o más, una mayúscula, un número y un símbolo.";

        public static bool IsValid(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 7) return false;
            return password.Any(char.IsUpper) &&
                   password.Any(char.IsDigit) &&
                   password.Any(character => !char.IsLetterOrDigit(character));
        }
    }
}
