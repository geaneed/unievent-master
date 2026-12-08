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
    public partial class FrmReporteConsolidado : Form
    {
        private NReportes nReportes = new NReportes();
        public FrmReporteConsolidado()
        {
            InitializeComponent();
            cboCategoria.SelectedIndex = -1;
        }

        private void btnCalcularConsolidado_Click(object sender, EventArgs e)
        {
            if (cboCategoria.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione una categoría para consolidar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string catSeleccionada = cboCategoria.SelectedItem.ToString().Trim();

            Dictionary<string, int> distribucionGlobal = nReportes.ContarEventosPorTipo();

            var consolidado = distribucionGlobal.Select(x => new
            {
                Clasificacion = x.Key,
                CantidadTotalRegistrada = x.Value,
                UltimaConsulta = DateTime.Now.ToShortTimeString()
            }).ToList();

            dgConsolidado.DataSource = null;
            dgConsolidado.DataSource = consolidado;
            dgConsolidado.ReadOnly = true;

            if (dgConsolidado.Columns["Clasificacion"] != null) dgConsolidado.Columns["Clasificacion"].HeaderText = "Clasificación";
            if (dgConsolidado.Columns["CantidadTotalRegistrada"] != null) dgConsolidado.Columns["CantidadTotalRegistrada"].HeaderText = "Total Registrados";
            if (dgConsolidado.Columns["UltimaConsulta"] != null) dgConsolidado.Columns["UltimaConsulta"].HeaderText = "Hora Consulta";

            dgConsolidado.ClearSelection();

            bool categoriaEncontrada = false;
            foreach (DataGridViewRow row in dgConsolidado.Rows)
            {
                if (row.Cells["Clasificacion"].Value != null &&
                    row.Cells["Clasificacion"].Value.ToString().Equals(catSeleccionada, StringComparison.OrdinalIgnoreCase))
                {
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                    row.DefaultCellStyle.SelectionBackColor = Color.LightYellow; // Evita que el azul de selección lo tape
                    row.DefaultCellStyle.SelectionForeColor = Color.Black;
                    row.DefaultCellStyle.Font = new Font(dgConsolidado.Font, FontStyle.Bold);
                    categoriaEncontrada = true;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                    row.DefaultCellStyle.Font = new Font(dgConsolidado.Font, FontStyle.Regular);
                }
            }

            if (!categoriaEncontrada)
            {
                MessageBox.Show($"Actualmente no existen eventos registrados bajo la categoría '{catSeleccionada}' en la base de datos.",
                                "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            GenerarGraficoDona(distribucionGlobal, catSeleccionada);
        }
        private void GenerarGraficoDona(Dictionary<string, int> datos, string seleccionada)
        {
            chartConsolidado.Series.Clear();
            chartConsolidado.Titles.Clear();

            Title titulo = chartConsolidado.Titles.Add("Balance de la Agenda Académica Anual");
            titulo.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            Series serie = new Series
            {
                Name = "Categorias",
                ChartType = SeriesChartType.Doughnut
            };

            foreach (var item in datos)
            {
                DataPoint punto = new DataPoint();
                punto.SetValueXY(item.Key, item.Value);
                punto.Label = $"{item.Key}: #VALY"; 

                if (item.Key.Equals(seleccionada, StringComparison.OrdinalIgnoreCase))
                {
                    punto["Exploded"] = "true";
                    punto.BorderWidth = 2;
                    punto.BorderColor = Color.Black;
                }

                serie.Points.Add(punto);
            }

            chartConsolidado.Series.Add(serie);
        }
    }
}