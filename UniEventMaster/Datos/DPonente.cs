using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DPonente
    {
        public string Registrar(Ponente ponente, string usuarioLogueado)
        {
            try
            {
                using (var context = new UniEventEntities())
                {
                    ponente.CreatedBy = usuarioLogueado;
                    ponente.CreatedAt = DateTime.Now;

                    ponente.ModifiedBy = usuarioLogueado;
                    ponente.ModifiedAt = DateTime.Now; 

                    context.Ponente.Add(ponente);
                    context.SaveChanges();
                }
                return "Ponente registrado con éxito.";
            }
            catch (DbEntityValidationException ex)
            {
                string erroresDetallados = "Error de validación en los campos de Ponente:\n";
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
                    if (ex.InnerException.InnerException != null)
                    {
                        return "Error de SQL Server: " + ex.InnerException.InnerException.Message;
                    }
                    return "Error Interno: " + ex.InnerException.Message;
                }
                return ex.Message;
            }
        }
        public string Modificar(Ponente ponente, string usuarioLogueado)
        {
            try
            {
                using (var context = new UniEventEntities())
                {
                    // 1. Buscamos al ponente existente por su IdPonente
                    var ponenteDb = context.Ponente.Find(ponente.IdPonente);

                    if (ponenteDb != null)
                    {
                        // 2. Actualizamos los campos editables
                        ponenteDb.Nombre = ponente.Nombre;
                        ponenteDb.Especialidad = ponente.Especialidad;
                        ponenteDb.Correo = ponente.Correo;
                        ponenteDb.Institucion = ponente.Institucion;

                        // 3. Registramos los datos de auditoría de modificación
                        ponenteDb.ModifiedBy = usuarioLogueado;
                        ponenteDb.ModifiedAt = DateTime.Now;

                        context.SaveChanges();
                        return "Ponente modificado con éxito.";
                    }
                    else
                    {
                        return "No se encontró el ponente a modificar.";
                    }
                }
            }
            catch (DbEntityValidationException ex)
            {
                string erroresDetallados = "Error de validación al modificar Ponente:\n";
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
        public List<Ponente> ListarTodo()
        {
            using (var context = new UniEventEntities())
            {
                context.Configuration.LazyLoadingEnabled = false;
                return context.Ponente.ToList();
            }
        }
    }
}