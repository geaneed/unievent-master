using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DEvento
    {
        public string Registrar(Evento evento, string usuarioLogueado)
        {
            try
            {
                using (var context = new UniEventEntities())
                {
                    evento.CreatedBy = usuarioLogueado;
                    evento.CreatedAt = DateTime.Now;
                    evento.ModifiedBy = usuarioLogueado;
                    evento.ModifiedAt = DateTime.Now; 

                    context.Evento.Add(evento);
                    context.SaveChanges();
                }
                return "Evento registrado con éxito.";
            }
            catch (DbEntityValidationException ex)
            {
                string erroresDetallados = "Error de validación en los campos de Evento:\n";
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
        public string Modificar(Evento evento, string usuarioLogueado)
        {
            try
            {
                using (var context = new UniEventEntities())
                {
                    // 1. Buscamos el evento original por su Id
                    var eventoDb = context.Evento.Find(evento.IdEvento);

                    if (eventoDb != null)
                    {
                        // 2. Actualizamos las propiedades básicas y llaves foráneas
                        eventoDb.Titulo = evento.Titulo;
                        eventoDb.Tipo = evento.Tipo;
                        eventoDb.Fecha = evento.Fecha;
                        eventoDb.Hora = evento.Hora;
                        eventoDb.Capacidad = evento.Capacidad;
                        eventoDb.IdPonente = evento.IdPonente;
                        eventoDb.IdLugar = evento.IdLugar;
                        eventoDb.IdResponsable = evento.IdResponsable;

                        // 3. Actualizamos la auditoría
                        eventoDb.ModifiedBy = usuarioLogueado;
                        eventoDb.ModifiedAt = DateTime.Now;

                        context.SaveChanges();
                        return "Evento modificado con éxito.";
                    }
                    return "No se encontró el evento a modificar.";
                }
            }
            catch (DbEntityValidationException ex)
            {
                string erroresDetallados = "Error de validación al modificar Evento:\n";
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
        public List<Evento> ListarTodo()
        {
            using (var context = new UniEventEntities())
            {
                context.Configuration.LazyLoadingEnabled = false;
                return context.Evento.ToList();
            }
        }

        public string Asignar(Evento nuevo)
        {
            try
            {
                using (var context = new UniEventEntities())
                {
                    nuevo.CreatedBy = nuevo.CreatedBy ?? "Admin";
                    nuevo.CreatedAt = DateTime.Now;
                    nuevo.ModifiedBy = nuevo.ModifiedBy ?? "Admin";
                    nuevo.ModifiedAt = DateTime.Now; 

                    context.Evento.Add(nuevo);
                    context.SaveChanges();
                    return "Evento registrado exitosamente.";
                }
            }
            catch (DbEntityValidationException ex)
            {
                string erroresDetallados = "Error de validación en los campos de Evento (Asignar):\n";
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
                    return "Error en la capa de datos interno: " + ex.InnerException.Message;
                }
                return "Error en la capa de datos: " + ex.Message;
            }
        }
    }
}