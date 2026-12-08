using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DLugar
    {
        public string Registrar(Lugar lugar, string usuarioLogueado)
        {
            try
            {
                using (var context = new UniEventEntities())
                {
                    lugar.CreatedBy = usuarioLogueado;
                    lugar.CreatedAt = DateTime.Now;
                    lugar.ModifiedBy = usuarioLogueado;
                    lugar.ModifiedAt = DateTime.Now; 

                    context.Lugar.Add(lugar);
                    context.SaveChanges();
                }
                return "Lugar registrado con éxito.";
            }
            catch (DbEntityValidationException ex)
            {
                string erroresDetallados = "Error de validación en los campos de Lugar:\n";
                foreach (var entityErrors in ex.EntityValidationErrors)
                {
                    foreach (var validationError in entityErrors.ValidationErrors)
                    {
                        erroresDetallados += $"- Campo: {validationError.PropertyName} -> Motivo: {validationError.ErrorMessage}\n";
                    }
                }
                return erroresDetallados;
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    if (ex.InnerException.InnerException != null) return "Error de SQL Server: " + ex.InnerException.InnerException.Message;
                    return "Error Interno: " + ex.InnerException.Message;
                }
                return ex.Message;
            }
        }
        public string Modificar(Lugar lugar, string usuarioLogueado)
        {
            try
            {
                using (var context = new UniEventEntities())
                {
                    // 1. Buscamos el lugar existente por su IdLugar
                    var lugarDb = context.Lugar.Find(lugar.IdLugar);

                    if (lugarDb != null)
                    {
                        // 2. Actualizamos los campos modificables
                        lugarDb.Nombre = lugar.Nombre;
                        lugarDb.Ubicacion = lugar.Ubicacion;
                        lugarDb.CapacidadTotal = lugar.CapacidadTotal;

                        // 3. Registramos los datos de auditoría
                        lugarDb.ModifiedBy = usuarioLogueado;
                        lugarDb.ModifiedAt = DateTime.Now;

                        context.SaveChanges();
                        return "Lugar modificado con éxito.";
                    }
                    else
                    {
                        return "No se encontró el lugar a modificar.";
                    }
                }
            }
            catch (DbEntityValidationException ex)
            {
                string erroresDetallados = "Error de validación al modificar Lugar:\n";
                foreach (var entityErrors in ex.EntityValidationErrors)
                {
                    foreach (var validationError in entityErrors.ValidationErrors)
                    {
                        erroresDetallados += $"- Campo: {validationError.PropertyName} -> Motivo: {validationError.ErrorMessage}\n";
                    }
                }
                return erroresDetallados;
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    if (ex.InnerException.InnerException != null) return "Error de SQL Server: " + ex.InnerException.InnerException.Message;
                    return "Error Interno: " + ex.InnerException.Message;
                }
                return ex.Message;
            }
        }
        public List<Lugar> ListarTodo()
        {
            using (var context = new UniEventEntities())
            {
                context.Configuration.LazyLoadingEnabled = false;
                return context.Lugar.ToList();
            }
        }
    }
}