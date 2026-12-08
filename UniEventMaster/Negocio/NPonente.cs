using Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NPonente
    {
        private DPonente dPonente = new DPonente();

        public string Registrar(Ponente p)
        {
            return dPonente.Registrar(p, NAcceso.UsuarioLogueado);
        }
        public string Modificar(Ponente p)
        {
            if (string.IsNullOrEmpty(p.Nombre) || string.IsNullOrEmpty(p.Especialidad))
                return "El nombre y la especialidad del ponente no pueden estar vacíos.";

            return dPonente.Modificar(p, NAcceso.UsuarioLogueado);
        }
        public List<Ponente> ListarTodo()
        {
            return dPonente.ListarTodo();
        }
    }
}