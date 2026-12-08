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

namespace Presentacion
{
    public partial class FrmPonentes : Form
    {
        private NPonente nPonente = new NPonente();
        public FrmPonentes()
        {
            InitializeComponent();
            CargarGrid();
        }
        private void CargarGrid()
        {
            dgPonentes.DataSource = null;
            dgPonentes.DataSource = nPonente.ListarTodo();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Validaciones básicas de campos vacíos antes de enviar
            if (string.IsNullOrEmpty(txtNombre.Text.Trim()) || string.IsNullOrEmpty(txtEspecialidad.Text.Trim()))
            {
                MessageBox.Show("Por favor, complete al menos el nombre y la especialidad del ponente.",
                                "Campos Obligatorios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Ponente nuevo = new Ponente()
            {
                Nombre = txtNombre.Text.Trim(),
                Especialidad = txtEspecialidad.Text.Trim(),
                Correo = txtCorreo.Text.Trim(),
                Institucion = txtInstitucion.Text.Trim()
            };

            string msg = nPonente.Registrar(nuevo);
            MessageBox.Show(msg, "UniEvent Máster", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LimpiarCampos();
            CargarGrid();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            LimpiarLabelsAuditoria();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgPonentes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila completa en la tabla para eliminar.",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(dgPonentes.SelectedRows[0].Cells["IdPonente"].Value.ToString());

            DialogResult result = MessageBox.Show("¿Está seguro de eliminar a este ponente?",
                                                  "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Ponente eliminado correctamente.", "UniEvent Máster", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGrid();
                LimpiarLabelsAuditoria();
            }
        }

        private void dgPonentes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgPonentes.SelectedRows.Count > 0)
            {
                var fila = dgPonentes.SelectedRows[0];

                txtCodigoPonente.Text = fila.Cells["IdPonente"].Value?.ToString() ?? "";
                txtNombre.Text = fila.Cells["Nombre"].Value?.ToString() ?? "";
                txtEspecialidad.Text = fila.Cells["Especialidad"].Value?.ToString() ?? "";
                txtCorreo.Text = fila.Cells["Correo"].Value?.ToString() ?? "";
                txtInstitucion.Text = fila.Cells["Institucion"].Value?.ToString() ?? "";

                lblCreadoPor.Text = "Creado por: " + (fila.Cells["CreatedBy"].Value?.ToString() ?? "Sistema");
                lblFechaCreacion.Text = "F. Creación: " + (fila.Cells["CreatedAt"].Value?.ToString() ?? "--");
                lblModificadoPor.Text = "Modificado por: " + (fila.Cells["ModifiedBy"].Value?.ToString() ?? "Ninguno");
                lblFechaModificacion.Text = "F. Modificación: " + (fila.Cells["ModifiedAt"].Value?.ToString() ?? "--");
            }
        }
        private void LimpiarCampos()
        {
            txtCodigoPonente.Clear();
            txtNombre.Clear();
            txtEspecialidad.Clear();
            txtCorreo.Clear();
            txtInstitucion.Clear();
            txtCodigoPonente.Focus();
        }

        private void LimpiarLabelsAuditoria()
        {
            lblCreadoPor.Text = "Creado por: --";
            lblFechaCreacion.Text = "F. Creación: --";
            lblModificadoPor.Text = "Modificado por: --";
            lblFechaModificacion.Text = "F. Modificación: --";
        }

        private void btnEventosdos_Click(object sender, EventArgs e)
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

        private void btnReportes_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmReportes frm = new FrmReportes();
            frm.Show();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmMenuPrincipal frm = new FrmMenuPrincipal();
            frm.Show();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgPonentes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, seleccione una fila completa de la tabla para cargar los datos antes de modificar.",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtNombre.Text.Trim()) || string.IsNullOrEmpty(txtEspecialidad.Text.Trim()))
            {
                MessageBox.Show("Por favor, complete el nombre y la especialidad que desea modificar.",
                                "Campos Obligatorios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idSeleccionado = int.Parse(dgPonentes.SelectedRows[0].Cells["IdPonente"].Value.ToString());

            Ponente modificado = new Ponente()
            {
                IdPonente = idSeleccionado,
                Nombre = txtNombre.Text.Trim(),
                Especialidad = txtEspecialidad.Text.Trim(),
                Correo = txtCorreo.Text.Trim(),
                Institucion = txtInstitucion.Text.Trim()
            };

            string msg = nPonente.Modificar(modificado);
            MessageBox.Show(msg, "UniEvent Máster", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (msg.Contains("con éxito"))
            {
                LimpiarCampos();
                LimpiarLabelsAuditoria();
                CargarGrid();
            }
        }
    }
}