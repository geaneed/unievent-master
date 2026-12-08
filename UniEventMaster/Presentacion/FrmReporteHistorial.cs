using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class FrmReporteHistorial : Form
    {
        private NAlumno nAlumno = new NAlumno();
        private NInscripcion nInscripcion = new NInscripcion();
        private NEvento nEvento = new NEvento();
        public FrmReporteHistorial()
        {
            InitializeComponent();
        }

        private void btnBuscarHistorial_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigoAlumnoHistorial.Text.Trim();

            if (codigo.Length != 10)
            {
                MessageBox.Show("El código de alumno debe contener exactamente 10 caracteres según la regla de negocio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var alumno = nAlumno.ListarTodo().Find(al => al.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase));
            if (alumno == null)
            {
                MessageBox.Show("El código ingresado no corresponde a ningún alumno registrado en UniEvent Máster.", "Sin Resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var inscripcionesDelAlumno = nInscripcion.ListarTodo().FindAll(ins => ins.IdAlumno == alumno.IdAlumno);
            var eventos = nEvento.ListarTodo();
            var historial = new List<object>();

            foreach (var ins in inscripcionesDelAlumno)
            {
                var ev = eventos.Find(x => x.IdEvento == ins.IdEvento);
                if (ev != null)
                {
                    historial.Add(new
                    {
                        Fecha = ev.Fecha.ToShortDateString(),
                        Hora = ev.Hora.ToString(),
                        Actividad = ev.Titulo,
                        Tipo = ev.Tipo,
                        Asistencia = ins.Asistencia ? "Asistió" : "Faltó"
                    });
                }
            }

            dgHistorial.DataSource = null;
            dgHistorial.DataSource = historial;
        }
    }
}