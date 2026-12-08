using Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NResponsable
    {
        private DResponsable dResponsable = new DResponsable();

        public string Registrar(Responsable r)
        {
            return dResponsable.Registrar(r, NAcceso.UsuarioLogueado);
        }
        public string Modificar(Responsable r)
        {
            return dResponsable.Modificar(r, NAcceso.UsuarioLogueado);
        }
        public List<Responsable> ListarTodo()
        {
            return dResponsable.ListarTodo();
        }
    }
}