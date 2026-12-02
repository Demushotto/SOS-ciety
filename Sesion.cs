namespace SeguimientoEducativo
{
    /// <summary>
    /// Datos de la sesión actual del educador. Se llena al iniciar
    /// sesión y se usa en los módulos que necesitan registrar quién
    /// hizo una observación o una evaluación.
    /// </summary>
    public static class Sesion
    {
        public static int IdDocente { get; set; }
        public static string UuidUsuario { get; set; }
        public static string NombreDocente { get; set; }
        public static bool EsAdmin { get; set; }

        public static bool HayDocente => IdDocente > 0;
    }
}
