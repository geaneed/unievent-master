using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NAcceso
    {
        public static string UsuarioLogueado { get; private set; } = "Invitado";

        public static string RolActual { get; private set; } = "";

        public bool ValidarCredenciales(string usuario, string contrasena)
        {
            // 1. Validación para el Rol de ADMINISTRADOR
            if (usuario == "admin" && contrasena == "Admin2026*")
            {
                UsuarioLogueado = "admin";
                RolActual = "ADMINISTRADOR";
                return true;
            }

            // 2. Validación para el Rol de ASISTENTE
            if (usuario == "asistente" && contrasena == "Asistente2026*")
            {
                UsuarioLogueado = "asistente";
                RolActual = "ASISTENTE";
                return true;
            }

            // Si no coincide ninguno, rebota el acceso
            return false;
        }
    }
}