using Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NAlumno
    {
        private DAlumno dAlumno = new DAlumno();
        public string Registrar(Alumno alumno)
        {
            // Validación RF03: El código debe poseer exactamente 10 caracteres
            if (alumno.Codigo.Length != 10) return "Error: El código universitario debe tener exactamente 10 caracteres.";
            if (string.IsNullOrEmpty(alumno.Nombre)) return "El nombre no puede estar vacío.";

            return dAlumno.Registrar(alumno, NAcceso.UsuarioLogueado);
        }
        public string Modificar(Alumno alumno)
        {
            if (alumno.Codigo.Length != 10) return "Error: El código universitario debe tener exactamente 10 caracteres.";
            if (string.IsNullOrEmpty(alumno.Nombre)) return "El nombre no puede estar vacío.";

            return dAlumno.Modificar(alumno, NAcceso.UsuarioLogueado);
        }
        public string Eliminar(int idAlumno) { return dAlumno.Eliminar(idAlumno); }
        public List<Alumno> ListarTodo() { return dAlumno.ListarTodo(); }
    }
}