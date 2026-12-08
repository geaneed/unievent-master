using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DReportes
    {
        // Estructura auxiliar para transportar los datos combinados del RF06
        public class ReporteAsistenteEstructura
        {
            public string EventoAcademico { get; set; }
            public string CodigoAlumno { get; set; }
            public string NombreAlumno { get; set; }
            public DateTime FechaInscripcion { get; set; }
            public bool AsistioBool { get; set; }
            public string Asistio => AsistioBool ? "Sí" : "No";
        }

        // NUEVO - RF06: Consulta con Joins eficiente para el reporte de asistentes
        public List<ReporteAsistenteEstructura> ObtenerAsistentesPorEvento(string filtro)
        {
            try
            {
                using (var context = new UniEventEntities())
                {
                    context.Configuration.LazyLoadingEnabled = false;

                    var consulta = from ins in context.Inscripcion
                                   join ev in context.Evento on ins.IdEvento equals ev.IdEvento
                                   join al in context.Alumno on ins.IdAlumno equals al.IdAlumno
                                   where ev.Titulo.ToLower().Contains(filtro.ToLower())
                                   select new ReporteAsistenteEstructura
                                   {
                                       EventoAcademico = ev.Titulo,
                                       CodigoAlumno = al.Codigo,
                                       NombreAlumno = al.Nombre,
                                       FechaInscripcion = ins.FechaInscripcion,
                                       AsistioBool = ins.Asistencia
                                   };

                    return consulta.ToList();
                }
            }
            catch (Exception)
            {
                return new List<ReporteAsistenteEstructura>();
            }
        }

        // RF07: Consulta directa a la base de datos
        public Dictionary<string, int> ContarEventosPorTipo()
        {
            using (var context = new UniEventEntities())
            {
                return context.Evento
                    .GroupBy(e => e.Tipo)
                    .ToDictionary(g => g.Key, g => g.Count());
            }
        }

        // RF08: Consulta del historial usando Entity Framework
        public List<Evento> ListarHistorialEstudiante(string codigoAlumno)
        {
            using (var context = new UniEventEntities())
            {
                var alumno = context.Alumno.FirstOrDefault(a => a.Codigo == codigoAlumno);
                if (alumno == null) return new List<Evento>();

                var eventosIds = context.Inscripcion
                    .Where(i => i.IdAlumno == alumno.IdAlumno)
                    .Select(i => i.IdEvento)
                    .ToList();

                context.Configuration.LazyLoadingEnabled = false;
                return context.Evento.Where(e => eventosIds.Contains(e.IdEvento)).ToList();
            }
        }
    }
}