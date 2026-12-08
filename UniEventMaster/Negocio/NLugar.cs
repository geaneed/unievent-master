using Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NLugar
    {
        private DLugar dLugar = new DLugar();

        public string Registrar(Lugar l)
        {
            return dLugar.Registrar(l, NAcceso.UsuarioLogueado);
        }
        public string Modificar(Lugar l)
        {
            if (string.IsNullOrEmpty(l.Nombre)) return "El nombre del lugar o aula no puede estar vacío.";

            return dLugar.Modificar(l, NAcceso.UsuarioLogueado);
        }
        public List<Lugar> ListarTodo()
        {
            return dLugar.ListarTodo();
        }
    }
}