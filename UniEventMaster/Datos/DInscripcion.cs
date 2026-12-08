using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DInscripcion
    {
        public string Registrar(Inscripcion inscripcion, string usuarioLogueado)
        {
            try
            {
                using (var context = new UniEventEntities())
                {
                    inscripcion.CreatedBy = usuarioLogueado;
                    inscripcion.CreatedAt = DateTime.Now;
                    inscripcion.ModifiedBy = usuarioLogueado;
                    inscripcion.ModifiedAt = DateTime.Now; 

                    context.Inscripcion.Add(inscripcion);
                    context.SaveChanges();
                }
                return "Inscripción registrada con éxito.";
            }
            catch (DbEntityValidationException ex)
            {
                string erroresDetallados = "Error de validación en los campos de Inscripción:\n";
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
        public string Modificar(Inscripcion inscripcion, string usuarioLogueado)
        {
            try
            {
                using (var context = new UniEventEntities())
                {
                    var inscripcionDb = context.Inscripcion.Find(inscripcion.IdInscripcion);

                    if (inscripcionDb != null)
                    {
                        inscripcionDb.IdEvento = inscripcion.IdEvento;
                        inscripcionDb.IdAlumno = inscripcion.IdAlumno;
                        inscripcionDb.Asistencia = inscripcion.Asistencia;

                        inscripcionDb.ModifiedBy = usuarioLogueado;
                        inscripcionDb.ModifiedAt = DateTime.Now;

                        context.SaveChanges();
                        return "Inscripción modificada con éxito.";
                    }
                    else
                    {
                        return "No se encontró la inscripción a modificar.";
                    }
                }
            }
            catch (DbEntityValidationException ex)
            {
                string erroresDetallados = "Error de validación al modificar Inscripción:\n";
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
        public List<Inscripcion> ListarTodo()
        {
            using (var context = new UniEventEntities())
            {
                context.Configuration.LazyLoadingEnabled = false;
                return context.Inscripcion.ToList();
            }
        }
    }
}