using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DResponsable
    {
        public string Registrar(Responsable responsable, string usuarioLogueado)
        {
            try
            {
                using (var context = new UniEventEntities())
                {
                    responsable.CreatedBy = usuarioLogueado;
                    responsable.CreatedAt = DateTime.Now;
                    responsable.ModifiedBy = usuarioLogueado;
                    responsable.ModifiedAt = DateTime.Now; 

                    context.Responsable.Add(responsable);
                    context.SaveChanges();
                }
                return "Responsable registrado con éxito.";
            }
            catch (DbEntityValidationException ex)
            {
                string erroresDetallados = "Error de validación en los campos de Responsable:\n";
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
        public string Modificar(Responsable responsable, string usuarioLogueado)
        {
            try
            {
                using (var context = new UniEventEntities())
                {
                    var responsableDb = context.Responsable.Find(responsable.IdResponsable);

                    if (responsableDb != null)
                    {
                        responsableDb.Nombre = responsable.Nombre;
                        responsableDb.Cargo = responsable.Cargo;

                        responsableDb.ModifiedBy = usuarioLogueado;  
                        responsableDb.ModifiedAt = DateTime.Now;     

                        context.SaveChanges();
                        return "Responsable modificado con éxito.";
                    }
                    else
                    {
                        return "No se encontró el responsable a modificar.";
                    }
                }
            }
            catch (DbEntityValidationException ex)
            {
                string erroresDetallados = "Error de validación al modificar Responsable:\n";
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
        public List<Responsable> ListarTodo()
        {
            using (var context = new UniEventEntities())
            {
                context.Configuration.LazyLoadingEnabled = false;
                return context.Responsable.ToList();
            }
        }
    }
}