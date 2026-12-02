using System;
using System.Collections.Generic;
using MySqlConnector;

namespace SeguimientoEducativo.Datos
{
    public sealed class NotificacionItem
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; }
        public string Titulo { get; set; }
        public string Mensaje { get; set; }
        public bool Leida { get; set; }
        public bool EsAlertaActiva { get; set; }
    }

    /// <summary>Eventos compartidos y alertas actuales para docentes/admins.</summary>
    public static class ServicioNotificaciones
    {
        public static bool NotificarNuevaMateria(string materia)
        {
            return Publicar("Materia", "Nueva materia creada",
                "Se creó la materia «" + (materia ?? "") + "».");
        }

        public static bool NotificarNuevaActividad(string actividad, string materia)
        {
            return Publicar("Actividad", "Nueva actividad asignada",
                "Se añadió «" + (actividad ?? "") + "» a la materia «" +
                (materia ?? "") + "».");
        }

        static bool Publicar(string tipo, string titulo, string mensaje)
        {
            try
            {
                string evento = Guid.NewGuid().ToString("D");
                using var cn = Conexion.Abrir();
                cn.Open();
                using var cmd = new MySqlCommand(@"
                    INSERT INTO notificacion
                        (uuid_evento, id_usuario_destino, tipo, titulo, mensaje, fecha, leida)
                    SELECT @evento, id_usuario, @tipo, @titulo, @mensaje, NOW(), 0
                    FROM usuario
                    WHERE LOWER(rol) IN ('docente', 'admin')", cn);
                cmd.Parameters.AddWithValue("@evento", evento);
                cmd.Parameters.AddWithValue("@tipo", tipo);
                cmd.Parameters.AddWithValue("@titulo", titulo);
                cmd.Parameters.AddWithValue("@mensaje", mensaje);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch
            {
                // Guardar la materia/actividad no debe fallar si aún falta
                // instalar la tabla de notificaciones.
                return false;
            }
        }

        public static List<NotificacionItem> Listar(int idUsuario)
        {
            var resultado = new List<NotificacionItem>();
            using var cn = Conexion.Abrir();
            cn.Open();

            using (var cmd = new MySqlCommand(@"
                SELECT id_notificacion, fecha, tipo, titulo, mensaje, leida
                FROM notificacion
                WHERE id_usuario_destino = @usuario
                ORDER BY fecha DESC, id_notificacion DESC
                LIMIT 100", cn))
            {
                cmd.Parameters.AddWithValue("@usuario", idUsuario);
                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    resultado.Add(new NotificacionItem
                    {
                        Id = Convert.ToInt32(dr["id_notificacion"]),
                        Fecha = Convert.ToDateTime(dr["fecha"]),
                        Tipo = Convert.ToString(dr["tipo"]),
                        Titulo = Convert.ToString(dr["titulo"]),
                        Mensaje = Convert.ToString(dr["mensaje"]),
                        Leida = Convert.ToBoolean(dr["leida"])
                    });
                }
            }

            CargarAlertasDeAsistencia(cn, resultado);
            CargarAlertasDeNotas(cn, resultado);
            resultado.Sort((a, b) => b.Fecha.CompareTo(a.Fecha));
            return resultado;
        }

        static void CargarAlertasDeAsistencia(MySqlConnection cn,
            List<NotificacionItem> resultado)
        {
            using var cmd = new MySqlCommand(@"
                SELECT e.codigo_estudiante, CONCAT(e.nombre, ' ', e.apellido) AS estudiante,
                       c.nombre AS materia, COUNT(*) AS faltas, MAX(a.fecha) AS fecha
                FROM asistencia a
                INNER JOIN estudiante e ON e.id_estudiante = a.id_estudiante
                INNER JOIN curso c ON c.id_curso = a.id_curso
                WHERE a.estado = 'no asistio'
                GROUP BY e.id_estudiante, e.codigo_estudiante, e.nombre, e.apellido,
                         c.id_curso, c.nombre
                HAVING COUNT(*) >= 2
                ORDER BY faltas DESC
                LIMIT 40", cn);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                resultado.Add(new NotificacionItem
                {
                    Fecha = Convert.ToDateTime(dr["fecha"]),
                    Tipo = "Asistencia",
                    Titulo = "Revisar inasistencias",
                    Mensaje = Convert.ToString(dr["estudiante"]) + " (" +
                        Convert.ToString(dr["codigo_estudiante"]) + ") acumula " +
                        Convert.ToString(dr["faltas"]) + " faltas en " +
                        Convert.ToString(dr["materia"]) + ".",
                    EsAlertaActiva = true
                });
            }
        }

        static void CargarAlertasDeNotas(MySqlConnection cn,
            List<NotificacionItem> resultado)
        {
            using var cmd = new MySqlCommand(@"
                SELECT e.codigo_estudiante, CONCAT(e.nombre, ' ', e.apellido) AS estudiante,
                       c.nombre AS materia,
                       ROUND(SUM(v.puntaje) * 100 / NULLIF(SUM(v.puntaje_maximo), 0), 1) AS promedio,
                       MAX(v.fecha) AS fecha
                FROM evaluacion v
                INNER JOIN estudiante e ON e.id_estudiante = v.id_estudiante
                INNER JOIN curso c ON c.id_curso = v.id_curso
                WHERE v.puntaje_maximo > 0
                GROUP BY e.id_estudiante, e.codigo_estudiante, e.nombre, e.apellido,
                         c.id_curso, c.nombre
                HAVING SUM(v.puntaje) * 100 / NULLIF(SUM(v.puntaje_maximo), 0) < 60
                ORDER BY promedio ASC
                LIMIT 40", cn);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                resultado.Add(new NotificacionItem
                {
                    Fecha = Convert.ToDateTime(dr["fecha"]),
                    Tipo = "Rendimiento",
                    Titulo = "Revisar calificaciones",
                    Mensaje = Convert.ToString(dr["estudiante"]) + " (" +
                        Convert.ToString(dr["codigo_estudiante"]) + ") tiene un promedio de " +
                        Convert.ToString(dr["promedio"]) + "% en " +
                        Convert.ToString(dr["materia"]) + ".",
                    EsAlertaActiva = true
                });
            }
        }

        public static void MarcarLeida(int idNotificacion, int idUsuario)
        {
            using var cn = Conexion.Abrir();
            cn.Open();
            using var cmd = new MySqlCommand(@"
                UPDATE notificacion SET leida = 1
                WHERE id_notificacion = @id AND id_usuario_destino = @usuario", cn);
            cmd.Parameters.AddWithValue("@id", idNotificacion);
            cmd.Parameters.AddWithValue("@usuario", idUsuario);
            cmd.ExecuteNonQuery();
        }
    }
}
