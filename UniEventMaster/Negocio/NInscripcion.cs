using Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NInscripcion
    {
        private DInscripcion dInscripcion = new DInscripcion();
        private DEvento dEvento = new DEvento();

        public string Registrar(Inscripcion ins)
        {
            // 1. Obtener la capacidad máxima del evento
            var listaEventos = dEvento.ListarTodo();
            var evento = listaEventos.FirstOrDefault(e => e.IdEvento == ins.IdEvento);

            if (evento == null) return "Error: El evento no existe.";

            // 2. Contar cuántos inscritos hay actualmente
            int inscritosActuales = dInscripcion.ListarTodo().Count(i => i.IdEvento == ins.IdEvento);

            // 3. Validación de aforo
            if (inscritosActuales >= evento.Capacidad)
            {
                return "Error: El evento ha alcanzado su capacidad máxima (" + evento.Capacidad + "). No se pueden registrar más alumnos.";
            }
            return dInscripcion.Registrar(ins, NAcceso.UsuarioLogueado);
        }
        public string Modificar(Inscripcion ins)
        {
            if (ins.IdEvento <= 0 || ins.IdAlumno <= 0) return "Los códigos de evento y alumno deben ser válidos.";

            return dInscripcion.Modificar(ins, NAcceso.UsuarioLogueado);
        }
        public List<Inscripcion> ListarTodo() { return dInscripcion.ListarTodo(); }
    }
}