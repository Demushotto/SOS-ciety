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
    }
}
