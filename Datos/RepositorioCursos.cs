using System;
using System.Collections.Generic;
using MySqlConnector;

namespace SeguimientoEducativo.Datos
{
    /// <summary>Consultas de cursos, inscripciones y actividades.</summary>
    public static class RepositorioCursos
    {
        public static int ObtenerIdEstudiante(string codigo)
        {
            using var cn = Conexion.Abrir();
            cn.Open();
            using var cmd = new MySqlCommand(
                "SELECT id_estudiante FROM estudiante WHERE codigo_estudiante = @codigo LIMIT 1", cn);
            cmd.Parameters.AddWithValue("@codigo", (codigo ?? "").Trim());
            object valor = cmd.ExecuteScalar();
            return valor == null || valor == DBNull.Value ? 0 : Convert.ToInt32(valor);
        }

        public static List<CursoResumen> ListarDelEstudiante(int idEstudiante)
        {
            if (idEstudiante <= 0) throw new ArgumentException("Estudiante inválido.");
            var cursos = new List<CursoResumen>();
            const string sql = @"SELECT c.id_curso, c.nombre, c.fecha, c.descripcion,
                    (SELECT COUNT(*) FROM actividad a WHERE a.id_curso = c.id_curso) AS actividades,
                    (SELECT COUNT(*) FROM evaluacion e WHERE e.id_curso = c.id_curso
                        AND e.id_estudiante = @idEstudiante) AS evaluaciones
                FROM inscripciones i
                INNER JOIN curso c ON c.id_curso = i.id_curso
                WHERE i.id_estudiante = @idEstudiante
                ORDER BY c.fecha DESC, c.nombre";
            using var cn = Conexion.Abrir();
            cn.Open();
            using var cmd = new MySqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@idEstudiante", idEstudiante);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) cursos.Add(LeerCurso(dr));
            return cursos;
        }

        public static List<CursoResumen> ListarDisponibles(int idEstudiante)
        {
            if (idEstudiante <= 0) throw new ArgumentException("Estudiante inválido.");
            var cursos = new List<CursoResumen>();
            const string sql = @"SELECT c.id_curso, c.nombre, c.fecha, c.descripcion,
                    (SELECT COUNT(*) FROM actividad a WHERE a.id_curso = c.id_curso) AS actividades,
                    0 AS evaluaciones
                FROM curso c
                WHERE NOT EXISTS (SELECT 1 FROM inscripciones i
                    WHERE i.id_curso = c.id_curso AND i.id_estudiante = @idEstudiante)
                ORDER BY c.nombre";
            using var cn = Conexion.Abrir();
            cn.Open();
            using var cmd = new MySqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@idEstudiante", idEstudiante);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) cursos.Add(LeerCurso(dr));
            return cursos;
        }

        public static List<ActividadItem> ListarActividades(int idCurso)
        {
            if (idCurso <= 0) throw new ArgumentException("Curso inválido.");
            var actividades = new List<ActividadItem>();
            const string sql = @"SELECT id_actividad, id_curso, nombre, descripcion, fecha
                FROM actividad WHERE id_curso = @idCurso
                ORDER BY fecha DESC, id_actividad DESC";
            using var cn = Conexion.Abrir();
            cn.Open();
            using var cmd = new MySqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@idCurso", idCurso);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                actividades.Add(new ActividadItem
                {
                    Id = Convert.ToInt32(dr["id_actividad"]),
                    IdCurso = Convert.ToInt32(dr["id_curso"]),
                    Nombre = Convert.ToString(dr["nombre"]),
                    Descripcion = dr.IsDBNull(dr.GetOrdinal("descripcion")) ? "" : Convert.ToString(dr["descripcion"]),
                    Fecha = Convert.ToDateTime(dr["fecha"])
                });
            }
            return actividades;
        }

        public static ResultadoOperacion Inscribir(int idEstudiante, int idCurso)
        {
            if (idEstudiante <= 0) return ResultadoOperacion.Error("Estudiante inválido.");
            if (idCurso <= 0) return ResultadoOperacion.Error("Selecciona un curso válido.");
            try
            {
                using var cn = Conexion.Abrir();
                cn.Open();
                using var cmd = new MySqlCommand(@"INSERT INTO inscripciones
                    (fecha_inscripcion, id_estudiante, id_curso)
                    VALUES (@fecha, @estudiante, @curso)", cn);
                cmd.Parameters.AddWithValue("@fecha", DateTime.Today);
                cmd.Parameters.AddWithValue("@estudiante", idEstudiante);
                cmd.Parameters.AddWithValue("@curso", idCurso);
                cmd.ExecuteNonQuery();
                return ResultadoOperacion.Bien("Inscripción guardada.", (int)cmd.LastInsertedId);
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                return ResultadoOperacion.Error("El estudiante ya está inscrito en este curso.");
            }
            catch (MySqlException ex) when (ex.Number == 1452)
            {
                return ResultadoOperacion.Error("El estudiante o el curso ya no existe.");
            }
            catch (Exception)
            {
                return ResultadoOperacion.Error("No se pudo inscribir al estudiante. Revisa la conexión e inténtalo nuevamente.");
            }
        }

        public static ResultadoOperacion RegistrarActividad(int idCurso, string nombre,
            string descripcion, DateTime fecha)
        {
            string titulo = (nombre ?? "").Trim();
            if (idCurso <= 0) return ResultadoOperacion.Error("Curso inválido.");
            if (titulo.Length == 0) return ResultadoOperacion.Error("Escribe el nombre de la actividad.");
            if (titulo.Length > 150) return ResultadoOperacion.Error("El nombre no puede superar los 150 caracteres.");
            try
            {
                using var cn = Conexion.Abrir();
                cn.Open();
                using var cmd = new MySqlCommand(@"INSERT INTO actividad
                    (nombre, descripcion, fecha, id_curso)
                    VALUES (@nombre, @descripcion, @fecha, @curso)", cn);
                cmd.Parameters.AddWithValue("@nombre", titulo);
                cmd.Parameters.AddWithValue("@descripcion", string.IsNullOrWhiteSpace(descripcion)
                    ? (object)DBNull.Value : descripcion.Trim());
                cmd.Parameters.AddWithValue("@fecha", fecha.Date);
                cmd.Parameters.AddWithValue("@curso", idCurso);
                cmd.ExecuteNonQuery();
                int idActividad = (int)cmd.LastInsertedId;
                string curso;
                using (var cmdCurso = new MySqlCommand(
                    "SELECT nombre FROM curso WHERE id_curso = @curso", cn))
                {
                    cmdCurso.Parameters.AddWithValue("@curso", idCurso);
                    curso = Convert.ToString(cmdCurso.ExecuteScalar());
                }
                bool avisosListos = ServicioNotificaciones.NotificarNuevaActividad(
                    titulo, curso);
                return ResultadoOperacion.Bien(avisosListos
                    ? "Actividad guardada y notificada a los usuarios."
                    : "Actividad guardada. Para distribuir avisos, instala " +
                      "Documentacion\\13_MIGRACION_NOTIFICACIONES.sql.", idActividad);
            }
            catch (MySqlException ex) when (ex.Number == 1452)
            {
                return ResultadoOperacion.Error("El curso ya no existe.");
            }
            catch (Exception)
            {
                return ResultadoOperacion.Error("No se pudo guardar la actividad. Revisa la conexión e inténtalo nuevamente.");
            }
        }

        static CursoResumen LeerCurso(MySqlDataReader dr)
        {
            return new CursoResumen
            {
                Id = Convert.ToInt32(dr["id_curso"]),
                Nombre = Convert.ToString(dr["nombre"]),
                Fecha = dr.IsDBNull(dr.GetOrdinal("fecha")) ? (DateTime?)null : Convert.ToDateTime(dr["fecha"]),
                Descripcion = dr.IsDBNull(dr.GetOrdinal("descripcion")) ? "" : Convert.ToString(dr["descripcion"]),
                Actividades = Convert.ToInt32(dr["actividades"]),
                Evaluaciones = Convert.ToInt32(dr["evaluaciones"])
            };
        }
    }
}
