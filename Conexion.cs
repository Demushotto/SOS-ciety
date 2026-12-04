using System;
using System.IO;
using System.Text.Json;
using MySqlConnector;

namespace SeguimientoEducativo
{
                 
                                                                           
                                                                          
                  
    public static class Conexion
    {
        sealed class AjustesBaseDatos
        {
            public string Server { get; set; } = "127.0.0.1";
            public uint Port { get; set; } = 3306;
            public string User { get; set; } = "root";
            public string Password { get; set; } = "";
            public string Database { get; set; } = "sos_star";
            public string SslMode { get; set; } = "None";
            public string SslCa { get; set; } = "";
        }

        static AjustesBaseDatos LeerAjustes()
        {
            string ruta = Path.Combine(AppContext.BaseDirectory, "dbsettings.json");
            if (!File.Exists(ruta)) return new AjustesBaseDatos();
            try
            {
                return JsonSerializer.Deserialize<AjustesBaseDatos>(
                    File.ReadAllText(ruta), new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new AjustesBaseDatos();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "No se pudo leer dbsettings.json. Revisa sus valores y formato.", ex);
            }
        }

        public static string Cadena
        {
            get
            {
                var ajustes = LeerAjustes();
                if (!Enum.TryParse(ajustes.SslMode, true, out MySqlSslMode sslMode))
                    throw new InvalidOperationException(
                        "El valor sslMode de dbsettings.json no es válido.");

                string sslCa = string.IsNullOrWhiteSpace(ajustes.SslCa)
                    ? null
                    : (Path.IsPathRooted(ajustes.SslCa)
                        ? ajustes.SslCa
                        : Path.Combine(AppContext.BaseDirectory, ajustes.SslCa));

                return new MySqlConnectionStringBuilder
                {
                    Server = ajustes.Server,
                    Port = ajustes.Port,
                    Database = ajustes.Database,
                    UserID = ajustes.User,
                    Password = ajustes.Password,
                    SslMode = sslMode,
                    SslCa = sslCa,
                    CharacterSet = "utf8mb4"
                }.ConnectionString;
            }
        }

        public static MySqlConnection Abrir()
        {
            return new MySqlConnection(Cadena);
        }

                     
                                                                        
                                             
                      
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
                       "Comprueba que el servidor indicado en dbsettings.json esté activo, " +
                       "que el host y puerto sean correctos y que la cuenta tenga acceso.\n" +
                       "Luego vuelve a intentarlo.";
            }

            return ex.Message;
        }
    }
}
