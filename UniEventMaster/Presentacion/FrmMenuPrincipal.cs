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
    public partial class FrmMenuPrincipal : Form
    {
        public FrmMenuPrincipal()
        {
            InitializeComponent();
        }

        private void FrmMenuPrincipal_Load(object sender, EventArgs e)
        {
            this.Text = $"UniEvent Máster - Menú Principal [Usuario: {NAcceso.UsuarioLogueado}]";

            // CONTROL DE ACCESOS POR ROL
            // Si el usuario es ASISTENTE, restringimos los accesos no autorizados
            if (NAcceso.RolActual == "ASISTENTE")
            {
                // Deshabilitamos los botones bloqueados (se pondrán grises automáticamente)
                btnEventos.Enabled = false;       // No gestiona eventos
                btnPonentes.Enabled = false;      // No gestiona ponentes
                btnLugares.Enabled = false;       // No altera infraestructura
                btnResponsables.Enabled = false;  // No altera coordinadores
                btnReportes.Enabled = false;      // No ve estadísticas estratégicas

                // El asistente se queda ÚNICAMENTE con accesos habilitados para:
                btnAlumnos.Enabled = true;        // Registro de Alumnos
                btnInscripciones.Enabled = true;  // Inscripciones y Consultas de Aforo
            }
            else if (NAcceso.RolActual == "ADMINISTRADOR")
            {
                // El administrador tiene CONTROL TOTAL: Todo habilitado por defecto
                btnEventos.Enabled = true;
                btnPonentes.Enabled = true;
                btnAlumnos.Enabled = true;
                btnInscripciones.Enabled = true;
                btnLugares.Enabled = true;
                btnResponsables.Enabled = true;
                btnReportes.Enabled = true;
            }
        }

        private void btnEventos_Click(object sender, EventArgs e)
        {
            FrmEventos frm = new FrmEventos();
            frm.ShowDialog();
        }

        private void btnPonentes_Click(object sender, EventArgs e)
        {
            FrmPonentes frm = new FrmPonentes();
            frm.ShowDialog();
        }

        private void btnAlumnos_Click(object sender, EventArgs e)
        {
            FrmAlumno frm = new FrmAlumno();
            frm.ShowDialog();
        }

        private void btnInscripciones_Click(object sender, EventArgs e)
        {
            FrmInscripciones frm = new FrmInscripciones();
            frm.ShowDialog();
        }

        private void btnLugares_Click(object sender, EventArgs e)
        {
            FrmLugares frm = new FrmLugares();
            frm.ShowDialog();
        }

        private void btnResponsables_Click(object sender, EventArgs e)
        {
            FrmResponsables frm = new FrmResponsables();
            frm.ShowDialog();
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            FrmReportes frm = new FrmReportes();
            frm.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}