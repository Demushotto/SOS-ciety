using System;

namespace SeguimientoEducativo.Datos
{
    /// <summary>Datos básicos de un estudiante para los módulos.</summary>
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

    /// <summary>Curso con los conteos que necesita la pantalla Cursos.</summary>
    public sealed class CursoResumen
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public DateTime? Fecha { get; set; }
        public string Descripcion { get; set; }
        public int Actividades { get; set; }
        public int Evaluaciones { get; set; }
    }

    /// <summary>Actividad de un curso.</summary>
    public sealed class ActividadItem
    {
        public int Id { get; set; }
        public int IdCurso { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }
    }

    /// <summary>Observación con el nombre del educador que la registró.</summary>
    public sealed class ObservacionItem
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Comentario { get; set; }
        public int IdUsuario { get; set; }
        public string Educador { get; set; }
    }
}
