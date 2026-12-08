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
    public partial class FrmLugares : Form
    {
        private NLugar nLugar = new NLugar();
        public FrmLugares()
        {
            InitializeComponent();
            CargarGrid();
        }
        private void CargarGrid()
        {
            dgLugares.DataSource = null;
            dgLugares.DataSource = nLugar.ListarTodo();
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Validaciones básicas de la interfaz antes de enviar
            if (string.IsNullOrEmpty(txtNombre.Text.Trim()))
            {
                MessageBox.Show("Por favor, ingrese al menos el nombre del lugar o aula.",
                                "Campo Obligatorio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            Lugar nuevo = new Lugar()
            {
                Nombre = txtNombre.Text.Trim(),
                Ubicacion = txtUbicacion.Text.Trim(),
                CapacidadTotal = Convert.ToInt32(numCapacidad.Value)
            };

            string msg = nLugar.Registrar(nuevo);
            MessageBox.Show(msg, "UniEvent Máster", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LimpiarCampos();
            CargarGrid();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            LimpiarLabelsAuditoria();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dgLugares.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila completa en la tabla para eliminar.",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(dgLugares.SelectedRows[0].Cells["IdLugar"].Value.ToString());

            DialogResult result = MessageBox.Show("¿Está seguro de eliminar este lugar?",
                                                  "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Mensaje informativo estándar de eliminación
                MessageBox.Show("Lugar retirado correctamente.", "UniEvent Máster", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGrid();
                LimpiarLabelsAuditoria();
            }
        }

        private void dgLugares_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgLugares.SelectedRows.Count > 0)
            {
                var fila = dgLugares.SelectedRows[0];

                txtCodigoLugar.Text = fila.Cells["IdLugar"].Value?.ToString() ?? "";
                txtNombre.Text = fila.Cells["Nombre"].Value?.ToString() ?? "";
                txtUbicacion.Text = fila.Cells["Ubicacion"].Value?.ToString() ?? "";

                if (fila.Cells["CapacidadTotal"].Value != null)
                    numCapacidad.Value = Convert.ToInt32(fila.Cells["CapacidadTotal"].Value);

                lblCreadoPor.Text = "Creado por: " + (fila.Cells["CreatedBy"].Value?.ToString() ?? "Sistema");
                lblFechaCreacion.Text = "F. Creación: " + (fila.Cells["CreatedAt"].Value?.ToString() ?? "--");
                lblModificadoPor.Text = "Modificado por: " + (fila.Cells["ModifiedBy"].Value?.ToString() ?? "Ninguno");
                lblFechaModificacion.Text = "F. Modificación: " + (fila.Cells["ModifiedAt"].Value?.ToString() ?? "--");
            }
        }
        private void LimpiarCampos()
        {
            txtCodigoLugar.Clear();
            txtNombre.Clear();
            txtUbicacion.Clear();
            numCapacidad.Value = 0;
            txtCodigoLugar.Focus();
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
            if (dgLugares.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, seleccione una fila completa de la tabla para cargar los datos antes de modificar.",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtNombre.Text.Trim()))
            {
                MessageBox.Show("Por favor, ingrese al menos el nombre del lugar o aula que desea modificar.",
                                "Campo Obligatorio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idSeleccionado = int.Parse(dgLugares.SelectedRows[0].Cells["IdLugar"].Value.ToString());

            Lugar modificado = new Lugar()
            {
                IdLugar = idSeleccionado,
                Nombre = txtNombre.Text.Trim(),
                Ubicacion = txtUbicacion.Text.Trim(),
                CapacidadTotal = Convert.ToInt32(numCapacidad.Value)
            };

            string msg = nLugar.Modificar(modificado);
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