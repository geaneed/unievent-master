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
    public partial class FrmResponsables : Form
    {
        private NResponsable nResponsable = new NResponsable();
        public FrmResponsables()
        {
            InitializeComponent();
            CargarGrid();
        }
        private void CargarGrid()
        {
            dgResponsables.DataSource = null;
            dgResponsables.DataSource = nResponsable.ListarTodo();
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNombre.Text.Trim()) || string.IsNullOrEmpty(txtCargo.Text.Trim()))
            {
                MessageBox.Show("Por favor, complete el nombre y el cargo del responsable.",
                                "Campos Obligatorios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Responsable nuevo = new Responsable()
            {
                Nombre = txtNombre.Text.Trim(),
                Cargo = txtCargo.Text.Trim()
            };

            string msg = nResponsable.Registrar(nuevo);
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
            if (dgResponsables.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila completa en la tabla para eliminar.",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(dgResponsables.SelectedRows[0].Cells["IdResponsable"].Value.ToString());

            DialogResult result = MessageBox.Show("¿Está seguro de eliminar a este responsable?",
                                                  "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Responsable eliminado correctamente.", "UniEvent Máster", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGrid();
                LimpiarLabelsAuditoria();
            }
        }
        private void dgResponsables_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgResponsables.SelectedRows.Count > 0)
            {
                var fila = dgResponsables.SelectedRows[0];

                lblCreadoPor.Text = "Creado por: " + (fila.Cells["CreatedBy"].Value?.ToString() ?? "Sistema");
                lblFechaCreacion.Text = "F. Creación: " + (fila.Cells["CreatedAt"].Value?.ToString() ?? "--");
                lblModificadoPor.Text = "Modificado por: " + (fila.Cells["ModifiedBy"].Value?.ToString() ?? "Ninguno");
                lblFechaModificacion.Text = "F. Modificación: " + (fila.Cells["ModifiedAt"].Value?.ToString() ?? "--");
            }
        }
        private void LimpiarCampos()
        {
            txtIdResponsable.Clear();
            txtNombre.Clear();
            txtCargo.Clear();
            txtNombre.Focus(); 
        }

        private void LimpiarLabelsAuditoria()
        {
            lblCreadoPor.Text = "Creado por: --";
            lblFechaCreacion.Text = "F. Creación: --";
            lblModificadoPor.Text = "Modificado por: --";
            lblFechaModificacion.Text = "F. Modificación: --";
        }

        private void btnEventos_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmEventos frm = new FrmEventos();
            frm.Show();
        }

        private void btnPonentes_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmPonentes frm = new FrmPonentes();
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
            if (string.IsNullOrEmpty(txtIdResponsable.Text))
            {
                MessageBox.Show("Por favor, seleccione una fila en la tabla para cargar los datos antes de modificar.",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtNombre.Text.Trim()) || string.IsNullOrEmpty(txtCargo.Text.Trim()))
            {
                MessageBox.Show("Por favor, complete el nombre y el cargo que desea modificar.",
                                "Campos Obligatorios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Responsable modificado = new Responsable()
            {
                IdResponsable = int.Parse(txtIdResponsable.Text),
                Nombre = txtNombre.Text.Trim(),
                Cargo = txtCargo.Text.Trim()
            };

            string msg = nResponsable.Modificar(modificado);
            MessageBox.Show(msg, "UniEvent Máster", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (msg.Contains("éxito"))
            {
                LimpiarCampos();
                LimpiarLabelsAuditoria();
                CargarGrid();
            }
        }
    }
}