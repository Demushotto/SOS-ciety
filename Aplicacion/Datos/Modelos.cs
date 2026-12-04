using System;

namespace SeguimientoEducativo.Datos
{
                                                                           
    public sealed class EstudianteResumen
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }

        public string NombreCompleto =>
            (Nombre + " " + Apellido).Trim();
    }

                                                                                 
    public sealed class CursoResumen
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public DateTime? Fecha { get; set; }
        public string Descripcion { get; set; }
        public int Actividades { get; set; }
        public int Evaluaciones { get; set; }
    }

                                                 
    public sealed class ActividadItem
    {
        public int Id { get; set; }
        public int IdCurso { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }
    }

                                                                                  
    public sealed class ObservacionItem
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Comentario { get; set; }
        public int IdUsuario { get; set; }
        public string Educador { get; set; }
    }
}
