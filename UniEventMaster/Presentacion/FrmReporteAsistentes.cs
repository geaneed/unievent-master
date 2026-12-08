using Datos;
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
    public partial class FrmReporteAsistentes : Form
    {
        private NReportes nReportes = new NReportes();
        public FrmReporteAsistentes()
        {
            InitializeComponent();
        }

        private void btnFiltrarAsistentes_Click(object sender, EventArgs e)
        {
            string filtro = txtBusquedaEvento.Text.Trim();

            var datosReporte = nReportes.ObtenerAsistentesPorEvento(filtro);

            int totalAsistio = 0;
            int totalNoAsistio = 0;

            var listaTabla = datosReporte.Select(x => {
                if (x.AsistioBool) totalAsistio++; else totalNoAsistio++;

                return new
                {
                    EventoAcademico = x.EventoAcademico,
                    CodigoAlumno = x.CodigoAlumno ?? "--",
                    NombreAlumno = x.NombreAlumno ?? "No registrado",
                    FechaInscripcion = x.FechaInscripcion.ToShortDateString(),
                    Asistio = x.Asistio
                };
            }).ToList();

            dgAsistentes.DataSource = null;
            dgAsistentes.DataSource = listaTabla;

            if (dgAsistentes.Columns["EventoAcademico"] != null) dgAsistentes.Columns["EventoAcademico"].HeaderText = "Evento Académico";
            if (dgAsistentes.Columns["CodigoAlumno"] != null) dgAsistentes.Columns["CodigoAlumno"].HeaderText = "Código Alumno";
            if (dgAsistentes.Columns["NombreAlumno"] != null) dgAsistentes.Columns["NombreAlumno"].HeaderText = "Nombre Alumno";
            if (dgAsistentes.Columns["FechaInscripcion"] != null) dgAsistentes.Columns["FechaInscripcion"].HeaderText = "Fecha Inscripción";
            if (dgAsistentes.Columns["Asistio"] != null) dgAsistentes.Columns["Asistio"].HeaderText = "Asistió";

            dgAsistentes.ReadOnly = true;

            GenerarGraficoBarras(totalAsistio, totalNoAsistio);
        }
        private void GenerarGraficoBarras(int siAsistio, int noAsistio)
        {
            chartAsistencia.Series.Clear();
            chartAsistencia.Titles.Clear();

            Title titulo = chartAsistencia.Titles.Add("Métricas de Asistencia por Evento");
            titulo.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            Series serie = new Series
            {
                Name = "Alumnos",
                ChartType = SeriesChartType.Column
            };

            DataPoint barraSi = new DataPoint();
            barraSi.SetValueXY("Asistieron", siAsistio);
            barraSi.Color = Color.FromArgb(46, 204, 113); // Verde
            barraSi.Label = siAsistio.ToString();

            DataPoint barraNo = new DataPoint();
            barraNo.SetValueXY("Inasistentes", noAsistio);
            barraNo.Color = Color.FromArgb(231, 76, 60);  // Rojo
            barraNo.Label = noAsistio.ToString();

            serie.Points.Add(barraSi);
            serie.Points.Add(barraNo);
            chartAsistencia.Series.Add(serie);

            chartAsistencia.ChartAreas[0].AxisY.Title = "Cantidad de Alumnos";
            chartAsistencia.ChartAreas[0].AxisX.Interval = 1;
            chartAsistencia.ChartAreas[0].RecalculateAxesScale();
            chartAsistencia.ChartAreas[0].AxisY.Interval = 1;
        }
    }
}