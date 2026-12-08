using Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Datos.DReportes;

namespace Negocio
{
    public class NReportes
    {
        private DReportes dReportes = new DReportes();

        // NUEVO - RF06: Invoca al método de asistentes combinados
        public List<ReporteAsistenteEstructura> ObtenerAsistentesPorEvento(string filtro)
        {
            return dReportes.ObtenerAsistentesPorEvento(filtro.Trim());
        }

        // RF07: Invoca al método seguro en Datos
        public Dictionary<string, int> ContarEventosPorTipo()
        {
            return dReportes.ContarEventosPorTipo();
        }

        // RF08: Invoca al buscador histórico en Datos
        public List<Evento> ListarHistorialEstudiante(string codigoAlumno)
        {
            if (string.IsNullOrEmpty(codigoAlumno)) return new List<Evento>();

            return dReportes.ListarHistorialEstudiante(codigoAlumno);
        }
    }
}