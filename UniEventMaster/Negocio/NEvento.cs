using Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NEvento
    {
        private DEvento dEvento = new DEvento();

        public List<Evento> ListarTodo()
        {
            return dEvento.ListarTodo();
        }
        public string Modificar(Evento nuevo)
        {
            if (string.IsNullOrEmpty(nuevo.Titulo)) return "El título del evento no puede estar vacío.";

            return dEvento.Modificar(nuevo, NAcceso.UsuarioLogueado);
        }
        public string Registrar(Evento nuevo)
        {
            // 1. Instanciamos la clase de datos de lugares para verificar la capacidad
            DLugar dLugar = new DLugar();
            var lugar = dLugar.ListarTodo().FirstOrDefault(l => l.IdLugar == nuevo.IdLugar);

            if (lugar == null) return "Error: El lugar seleccionado no existe.";

            // 2. Validación de coherencia logística
            if (nuevo.Capacidad > lugar.CapacidadTotal)
            {
                return "Error: La capacidad del evento (" + nuevo.Capacidad +
                       ") supera la capacidad del lugar (" + lugar.CapacidadTotal + ").";
            }

            // 3. Llamamos al método único de registro
            return dEvento.Registrar(nuevo, NAcceso.UsuarioLogueado);
        }
    }
}