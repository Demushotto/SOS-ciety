namespace SeguimientoEducativo.Datos
{
    /// <summary>Resultado sencillo para operaciones de escritura.</summary>
    public sealed class ResultadoOperacion
    {
        public bool Ok { get; private set; }
        public string Mensaje { get; private set; }
        public int Id { get; private set; }

        private ResultadoOperacion(bool ok, string mensaje, int id)
        {
            Ok = ok;
            Mensaje = mensaje ?? "";
            Id = id;
        }

        public static ResultadoOperacion Bien(string mensaje, int id = 0) =>
            new ResultadoOperacion(true, mensaje, id);

        public static ResultadoOperacion Error(string mensaje) =>
            new ResultadoOperacion(false, mensaje, 0);
    }
}
