using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DAlumno
    {
        public string Registrar(Alumno alumno, string usuarioLogueado)
        {
            try
            {
                using (var context = new UniEventEntities())
                {
                    alumno.CreatedBy = usuarioLogueado;
                    alumno.CreatedAt = DateTime.Now;

                    alumno.ModifiedBy = usuarioLogueado;
                    alumno.ModifiedAt = DateTime.Now; 

                    context.Alumno.Add(alumno);
                    context.SaveChanges();
                }
                return "Alumno registrado con éxito.";
            }
            catch (DbEntityValidationException ex)
            {
                string erroresDetallados = "Error de validación en los campos:\n";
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
                    return "Error de EF Interno: " + ex.InnerException.Message;
                }
                return ex.Message;
            }
        }
        public string Modificar(Alumno alumno, string usuarioLogueado)
        {
            try
            {
                using (var context = new UniEventEntities())
                {
                    var alumnoDb = context.Alumno.Find(alumno.IdAlumno);

                    if (alumnoDb != null)
                    {
                        alumnoDb.Codigo = alumno.Codigo;
                        alumnoDb.Nombre = alumno.Nombre;
                        alumnoDb.Carrera = alumno.Carrera;

                        alumnoDb.ModifiedBy = usuarioLogueado;
                        alumnoDb.ModifiedAt = DateTime.Now;

                        context.SaveChanges();
                        return "Alumno modificado con éxito.";
                    }
                    else
                    {
                        return "No se encontró el alumno a modificar.";
                    }
                }
            }
            catch (DbEntityValidationException ex)
            {
                string erroresDetallados = "Error de validación al modificar Alumno:\n";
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
                    return "Error de EF Interno: " + ex.InnerException.Message;
                }
                return ex.Message;
            }
        }
        public string Eliminar(int idAlumno)
        {
            try
            {
                using (var context = new UniEventEntities())
                {
                    var AlTemp = context.Alumno.Find(idAlumno);
                    if (AlTemp != null)
                    {
                        context.Alumno.Remove(AlTemp);
                        context.SaveChanges();
                    }
                }
                return "Alumno eliminado correctamente.";
            }
            catch (Exception ex) { return ex.Message; }
        }

        public List<Alumno> ListarTodo()
        {
            using (var context = new UniEventEntities())
            {
                context.Configuration.LazyLoadingEnabled = false;
                return context.Alumno.ToList();
            }
        }
    }
}