using System;
using MySqlConnector;

namespace SeguimientoEducativo
{
    /// <summary>
    /// Cadena de conexión y ayuda para abrir la conexión con la base de
    /// datos SOS_star (servidor Laragon, MySQL 8, puerto 3306, usuario
    /// root sin contraseña por defecto).
    /// </summary>
    public static class Conexion
    {
        public const string Server = "127.0.0.1";
        public const int Port = 3306;
        public const string User = "root";
        public const string Password = "";
        public const string Database = "sos_star";

        public static string Cadena
        {
            get
            {
                return $"Server={Server};Port={Port};Database={Database};" +
                       $"User ID={User};Password={Password};SslMode=none;" +
                       $"Charset=utf8mb4;";
            }
        }

        public static MySqlConnection Abrir()
        {
            return new MySqlConnection(Cadena);
        }

        /// <summary>
        /// Devuelve un mensaje claro para el usuario. Si el problema es
        /// que MySQL no está iniciado, indica cómo levantarlo con Laragon.
        /// </summary>
        public static string MensajeError(Exception ex)
        {
            bool sinServidor =
                ex is MySqlException &&
                (ex.Message.IndexOf("Unable to connect",
                     StringComparison.OrdinalIgnoreCase) >= 0 ||
                 ex.Message.IndexOf("No se puede conectar",
                     StringComparison.OrdinalIgnoreCase) >= 0);

            if (sinServidor)
            {
                return "No se pudo conectar con MySQL.\n\n" +
                       "Abre Laragon y pulsa \"Start All\" para iniciar " +
                       "el servidor de base de datos.\n" +
                       "Luego vuelve a intentarlo.";
            }

            return ex.Message;
        }
    }
}
