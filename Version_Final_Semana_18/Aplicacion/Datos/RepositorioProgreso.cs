using System;
using System.Collections.Generic;
using MySqlConnector;

namespace SeguimientoEducativo.Datos
{
<<<<<<< HEAD:Aplicacion/Datos/RepositorioProgreso.cs
    
=======
                                                                     
                                                                          
                                                                 
                                                    
                                                
                                       
                                                                     
>>>>>>> 88e360e (version final semana 18):Datos/RepositorioProgreso.cs
    public static class CalculosProgreso
    {
        public const int FaltasParaAlerta = 2;

<<<<<<< HEAD:Aplicacion/Datos/RepositorioProgreso.cs
        /// <summary>(parte / total) x 100, con 2 decimales. 0 si total = 0.</summary>
=======
                     
                                                                             
                                                                     
                                                                   
                      
>>>>>>> 88e360e (version final semana 18):Datos/RepositorioProgreso.cs
        public static decimal Porcentaje(decimal parte, decimal total)
        {
            return total > 0 ? Math.Round(parte * 100m / total, 2) : 0m;
        }

        public static bool HayAlerta(int faltas)
        {
            return faltas >= FaltasParaAlerta;
        }
    }

                                                                      
    public sealed class AsistenciaItem
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public int IdCurso { get; set; }
        public string Curso { get; set; }
        public string Actividad { get; set; }
        public bool Presente { get; set; }
    }

                                                                  
    public sealed class EvaluacionItem
    {
        public int Id { get; set; }
        public int IdCurso { get; set; }
        public string Curso { get; set; }
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; }
        public decimal Puntaje { get; set; }
        public decimal Maximo { get; set; }
        public string Observacion { get; set; }
        public int IdUsuario { get; set; }

        public decimal Porcentaje =>
            CalculosProgreso.Porcentaje(Puntaje, Maximo);
    }

                                                                                  
    public sealed class ResumenCursoProgreso
    {
        public int IdCurso { get; set; }
        public string Curso { get; set; }

        public int Asistio { get; set; }             
        public int Faltas { get; set; }              
        public int TotalCurso { get; set; }                           
        public int AsistioCurso { get; set; }                         

        public decimal SumaPuntaje { get; set; }
        public decimal SumaMaximo { get; set; }
        public int CantidadEvaluaciones { get; set; }

        public int Total => Asistio + Faltas;                  
        public decimal PorcentajeAsistencia =>
            CalculosProgreso.Porcentaje(Asistio, Total);        
        public decimal PorcentajeFaltas =>
            CalculosProgreso.Porcentaje(Faltas, Total);         
        public decimal? PorcentajeCurso => TotalCurso > 0
            ? (decimal?)CalculosProgreso.Porcentaje(AsistioCurso, TotalCurso)
            : null;                                              
        public decimal? PromedioEvaluaciones => SumaMaximo > 0
            ? (decimal?)CalculosProgreso.Porcentaje(SumaPuntaje, SumaMaximo)
            : null;
        public bool Alerta => CalculosProgreso.HayAlerta(Faltas);
    }

                 
                                                                     
                                                                     
                                                                         
                                        
                  
    public static class RepositorioProgreso
    {
                                                                       

        public static List<AsistenciaItem> ListarAsistencia(int idEstudiante)
        {
            var lista = new List<AsistenciaItem>();
            const string sql = @"SELECT a.id_asistencia, a.fecha, a.estado,
                    c.id_curso, c.nombre AS curso, ac.nombre AS actividad
                FROM asistencia a
                INNER JOIN curso c ON c.id_curso = a.id_curso
                LEFT JOIN actividad ac ON ac.id_actividad = a.id_actividad
                WHERE a.id_estudiante = @id
                ORDER BY a.fecha DESC, a.id_asistencia DESC";
            using var cn = Conexion.Abrir();
            cn.Open();
            using var cmd = new MySqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@id", idEstudiante);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new AsistenciaItem
                {
                    Id = Convert.ToInt32(dr["id_asistencia"]),
                    Fecha = Convert.ToDateTime(dr["fecha"]),
                    IdCurso = Convert.ToInt32(dr["id_curso"]),
                    Curso = Texto(dr, "curso"),
                    Actividad = Texto(dr, "actividad"),
                    Presente = Texto(dr, "estado") == "asistio"
                });
            }
            return lista;
        }

        public static List<EvaluacionItem> ListarEvaluaciones(int idEstudiante)
        {
            var lista = new List<EvaluacionItem>();
            const string sql = @"SELECT e.id_evaluacion, e.id_curso,
                    c.nombre AS curso, e.fecha, e.tipo_evaluacion,
                    e.puntaje, e.puntaje_maximo, e.observacion, e.id_usuario
                FROM evaluacion e
                INNER JOIN curso c ON c.id_curso = e.id_curso
                WHERE e.id_estudiante = @id
                ORDER BY e.fecha DESC, e.id_evaluacion DESC";
            using var cn = Conexion.Abrir();
            cn.Open();
            using var cmd = new MySqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@id", idEstudiante);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new EvaluacionItem
                {
                    Id = Convert.ToInt32(dr["id_evaluacion"]),
                    IdCurso = Convert.ToInt32(dr["id_curso"]),
                    Curso = Texto(dr, "curso"),
                    Fecha = Convert.ToDateTime(dr["fecha"]),
                    Tipo = Texto(dr, "tipo_evaluacion"),
                    Puntaje = Convert.ToDecimal(dr["puntaje"]),
                    Maximo = Convert.ToDecimal(dr["puntaje_maximo"]),
                    Observacion = Texto(dr, "observacion"),
                    IdUsuario = Convert.ToInt32(dr["id_usuario"])
                });
            }
            return lista;
        }

                     
                                                                       
                                                             
                      
        public static List<ResumenCursoProgreso> ListarResumenCursos(
            int idEstudiante)
        {
            var porCurso = new Dictionary<int, ResumenCursoProgreso>();

            const string sqlAsistencia = @"SELECT c.id_curso, c.nombre,
                    SUM(CASE WHEN a.estado = 'asistio' THEN 1 ELSE 0 END) AS ca,
                    SUM(CASE WHEN a.estado = 'no asistio' THEN 1 ELSE 0 END) AS cf,
                    (SELECT COUNT(*) FROM asistencia x
                        WHERE x.id_curso = c.id_curso) AS ta_curso,
                    (SELECT COUNT(*) FROM asistencia x
                        WHERE x.id_curso = c.id_curso
                        AND x.estado = 'asistio') AS ca_curso
                FROM asistencia a
                INNER JOIN curso c ON c.id_curso = a.id_curso
                WHERE a.id_estudiante = @id
                GROUP BY c.id_curso, c.nombre";

            const string sqlEvaluaciones = @"SELECT c.id_curso, c.nombre,
                    SUM(e.puntaje) AS suma_puntaje,
                    SUM(e.puntaje_maximo) AS suma_maximo,
                    COUNT(*) AS cantidad
                FROM evaluacion e
                INNER JOIN curso c ON c.id_curso = e.id_curso
                WHERE e.id_estudiante = @id
                GROUP BY c.id_curso, c.nombre";

            using var cn = Conexion.Abrir();
            cn.Open();

            using (var cmd = new MySqlCommand(sqlAsistencia, cn))
            {
                cmd.Parameters.AddWithValue("@id", idEstudiante);
                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    int idCurso = Convert.ToInt32(dr["id_curso"]);
                    porCurso[idCurso] = new ResumenCursoProgreso
                    {
                        IdCurso = idCurso,
                        Curso = Texto(dr, "nombre"),
                        Asistio = Convert.ToInt32(dr["ca"]),
                        Faltas = Convert.ToInt32(dr["cf"]),
                        TotalCurso = Convert.ToInt32(dr["ta_curso"]),
                        AsistioCurso = Convert.ToInt32(dr["ca_curso"])
                    };
                }
            }

            using (var cmd = new MySqlCommand(sqlEvaluaciones, cn))
            {
                cmd.Parameters.AddWithValue("@id", idEstudiante);
                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    int idCurso = Convert.ToInt32(dr["id_curso"]);
                    if (!porCurso.TryGetValue(idCurso, out var r))
                    {
                        r = new ResumenCursoProgreso
                        {
                            IdCurso = idCurso,
                            Curso = Texto(dr, "nombre")
                        };
                        porCurso[idCurso] = r;
                    }
                    r.SumaPuntaje = Convert.ToDecimal(dr["suma_puntaje"]);
                    r.SumaMaximo = Convert.ToDecimal(dr["suma_maximo"]);
                    r.CantidadEvaluaciones = Convert.ToInt32(dr["cantidad"]);
                }
            }

            var resultado = new List<ResumenCursoProgreso>(porCurso.Values);
            resultado.Sort((a, b) =>
                string.Compare(a.Curso, b.Curso, StringComparison.CurrentCulture));
            return resultado;
        }

                                                                         

        public static ResultadoOperacion CambiarEstadoAsistencia(
            int idAsistencia, bool presente)
        {
            try
            {
                using var cn = Conexion.Abrir();
                cn.Open();
                using var cmd = new MySqlCommand(
                    "UPDATE asistencia SET estado = @estado " +
                    "WHERE id_asistencia = @id", cn);
                cmd.Parameters.AddWithValue("@estado",
                    presente ? "asistio" : "no asistio");
                cmd.Parameters.AddWithValue("@id", idAsistencia);
                int filas = cmd.ExecuteNonQuery();
                return filas > 0
                    ? ResultadoOperacion.Bien("Asistencia actualizada.")
                    : ResultadoOperacion.Error(
                        "No se encontró ese registro de asistencia.");
            }
            catch (Exception ex)
            {
                return ResultadoOperacion.Error(ex.Message);
            }
        }

        public static ResultadoOperacion EliminarAsistencia(int idAsistencia)
        {
            try
            {
                using var cn = Conexion.Abrir();
                cn.Open();
                using var cmd = new MySqlCommand(
                    "DELETE FROM asistencia WHERE id_asistencia = @id", cn);
                cmd.Parameters.AddWithValue("@id", idAsistencia);
                int filas = cmd.ExecuteNonQuery();
                return filas > 0
                    ? ResultadoOperacion.Bien("Registro eliminado.")
                    : ResultadoOperacion.Error(
                        "No se encontró ese registro de asistencia.");
            }
            catch (Exception ex)
            {
                return ResultadoOperacion.Error(ex.Message);
            }
        }

                                                                           

                                                                                       
        public static ResultadoOperacion GuardarEvaluacion(
            int idEstudiante, EvaluacionItem e)
        {
            if (e == null || idEstudiante <= 0)
                return ResultadoOperacion.Error("Datos de evaluación inválidos.");
            if (e.IdCurso <= 0)
                return ResultadoOperacion.Error("Elige un curso.");
            if (string.IsNullOrWhiteSpace(e.Tipo))
                return ResultadoOperacion.Error(
                    "Escribe el tipo de evaluación (por ejemplo: Examen).");
            if (e.Maximo <= 0)
                return ResultadoOperacion.Error(
                    "El puntaje máximo debe ser mayor que 0.");
            if (e.Puntaje < 0 || e.Puntaje > e.Maximo)
                return ResultadoOperacion.Error(
                    "El puntaje debe estar entre 0 y el puntaje máximo.");

            object observacion = string.IsNullOrWhiteSpace(e.Observacion)
                ? (object)DBNull.Value
                : e.Observacion.Trim();

            try
            {
                using var cn = Conexion.Abrir();
                cn.Open();
                MySqlCommand cmd;
                if (e.Id > 0)
                {
                    cmd = new MySqlCommand(
                        "UPDATE evaluacion SET id_curso = @curso, " +
                        "fecha = @fecha, tipo_evaluacion = @tipo, " +
                        "puntaje = @puntaje, puntaje_maximo = @maximo, " +
                        "observacion = @obs " +
                        "WHERE id_evaluacion = @id " +
                        "AND id_estudiante = @estudiante", cn);
                    cmd.Parameters.AddWithValue("@id", e.Id);
                }
                else
                {
                    if (e.IdUsuario <= 0)
                        return ResultadoOperacion.Error(
                            "No hay un educador en sesión para registrar la evaluación.");
                    cmd = new MySqlCommand(
                        "INSERT INTO evaluacion (id_estudiante, id_curso, " +
                        "id_usuario, fecha, tipo_evaluacion, puntaje, " +
                        "puntaje_maximo, observacion) VALUES (@estudiante, " +
                        "@curso, @usuario, @fecha, @tipo, @puntaje, " +
                        "@maximo, @obs)", cn);
                    cmd.Parameters.AddWithValue("@usuario", e.IdUsuario);
                }
                using (cmd)
                {
                    cmd.Parameters.AddWithValue("@estudiante", idEstudiante);
                    cmd.Parameters.AddWithValue("@curso", e.IdCurso);
                    cmd.Parameters.AddWithValue("@fecha", e.Fecha.Date);
                    cmd.Parameters.AddWithValue("@tipo", e.Tipo.Trim());
                    cmd.Parameters.AddWithValue("@puntaje", e.Puntaje);
                    cmd.Parameters.AddWithValue("@maximo", e.Maximo);
                    cmd.Parameters.AddWithValue("@obs", observacion);
                    cmd.ExecuteNonQuery();
                }
                return ResultadoOperacion.Bien(e.Id > 0
                    ? "Evaluación actualizada."
                    : "Evaluación registrada.");
            }
            catch (Exception ex)
            {
                return ResultadoOperacion.Error(ex.Message);
            }
        }

        public static ResultadoOperacion EliminarEvaluacion(int idEvaluacion)
        {
            try
            {
                using var cn = Conexion.Abrir();
                cn.Open();
                using var cmd = new MySqlCommand(
                    "DELETE FROM evaluacion WHERE id_evaluacion = @id", cn);
                cmd.Parameters.AddWithValue("@id", idEvaluacion);
                int filas = cmd.ExecuteNonQuery();
                return filas > 0
                    ? ResultadoOperacion.Bien("Evaluación eliminada.")
                    : ResultadoOperacion.Error("No se encontró esa evaluación.");
            }
            catch (Exception ex)
            {
                return ResultadoOperacion.Error(ex.Message);
            }
        }

                                                                         

        static string Texto(MySqlDataReader dr, string columna)
        {
            int i = dr.GetOrdinal(columna);
            return dr.IsDBNull(i) ? "" : Convert.ToString(dr.GetValue(i));
        }
    }
}
