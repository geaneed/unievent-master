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
using System.Windows.Forms.DataVisualization.Charting;

namespace Presentacion
{
    public partial class FrmReporteAforo : Form
    {
        private NEvento nEvento = new NEvento();
        private NInscripcion nInscripcion = new NInscripcion();
        public FrmReporteAforo()
        {
            InitializeComponent();
            CargarEventos();
        }
        private void CargarEventos()
        {
            cboEventoAforo.DataSource = nEvento.ListarTodo();
            cboEventoAforo.DisplayMember = "Titulo";
            cboEventoAforo.ValueMember = "IdEvento";
            cboEventoAforo.SelectedIndex = -1;
        }

        private void btnCalcularAforo_Click(object sender, EventArgs e)
        {
            if (cboEventoAforo.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor, elija un evento.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idEvento = Convert.ToInt32(cboEventoAforo.SelectedValue);
            var ev = nEvento.ListarTodo().Find(x => x.IdEvento == idEvento);

            // Filtramos la lista para obtener los datos reales
            var listaInscritos = nInscripcion.ListarTodo().FindAll(x => x.IdEvento == idEvento);
            int totalInscritos = listaInscritos.Count;
            int asistentesReales = listaInscritos.Count(x => x.Asistencia == true);
            int inasistentes = totalInscritos - asistentesReales;

            if (ev != null)
            {
                chartAforo.Series.Clear();
                chartAforo.Titles.Clear();
                chartAforo.Titles.Add($"Análisis de Asistencia: {ev.Titulo}");

                Series serie = chartAforo.Series.Add("Aforo");
                serie.ChartType = SeriesChartType.Pie;

                // Ahora el gráfico es mucho más útil para la gestión académica
                serie.Points.AddXY($"Asistentes ({asistentesReales})", asistentesReales);
                serie.Points.AddXY($"Inasistentes ({inasistentes})", inasistentes);

                // Opcional: Mostrar mensaje basado en la tasa de asistencia
                if (inasistentes > (totalInscritos * 0.5)) // Si faltó más del 50%
                {
                    MessageBox.Show("ALERTA: Se registra una alta tasa de inasistencia en este evento.",
                                    "Gestión de Calidad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}