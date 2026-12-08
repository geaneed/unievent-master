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
    public partial class FrmReportes : Form
    {
        public FrmReportes()
        {
            InitializeComponent();
        }
        private void AbrirFormularioEnPanel(Form formularioHijo)
        {
            if (this.pnlContenedor.Controls.Count > 0)
                this.pnlContenedor.Controls.RemoveAt(0);

            formularioHijo.TopLevel = false;
            formularioHijo.FormBorderStyle = FormBorderStyle.None; 
            formularioHijo.Dock = DockStyle.Fill;                 

            this.pnlContenedor.Controls.Add(formularioHijo);
            this.pnlContenedor.Tag = formularioHijo;
            formularioHijo.Show();
        }
        private void cmbReportes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbReportes.SelectedIndex != -1)
            {
                switch (cmbReportes.SelectedIndex)
                {
                    case 0: // 1. Gráfico de Aforo por Evento
                        AbrirFormularioEnPanel(new FrmReporteAforo());
                        break;

                    case 1: // 2. Reporte de Alumnos Inscritos
                        AbrirFormularioEnPanel(new FrmReporteAsistentes());
                        break;

                    case 2: // 3. Reporte de Ingresos por Evento
                        AbrirFormularioEnPanel(new FrmReporteConsolidado());
                        break;

                    case 3: // 4. Resumen de Ponentes Académicos
                        AbrirFormularioEnPanel(new FrmReporteHistorial());
                        break;
                }
            }
        }

        private void btnPonentes_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmPonentes frm = new FrmPonentes();
            frm.Show();
        }

        private void btnEventos_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmEventos frm = new FrmEventos();
            frm.Show();
        }

        private void btnAlumnos_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmAlumno frm = new FrmAlumno();
            frm.Show();
        }

        private void btnInscripciones_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmInscripciones frm = new FrmInscripciones();
            frm.Show();
        }

        private void btnLugares_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmLugares frm = new FrmLugares();
            frm.Show();
        }

        private void btnResponsables_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmResponsables frm = new FrmResponsables();
            frm.Show();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmMenuPrincipal frm = new FrmMenuPrincipal();
            frm.Show();
        }
    }
}