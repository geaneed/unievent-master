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
    public partial class FrmInscripciones : Form
    {
        private NInscripcion nInscripcion = new NInscripcion();
        public FrmInscripciones()
        {
            InitializeComponent();
            CargarGrid();
        }
        private void CargarGrid()
        {
            dgInscripciones.DataSource = null;
            dgInscripciones.DataSource = nInscripcion.ListarTodo();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtIdEvento.Text.Trim()) || string.IsNullOrEmpty(txtIdAlumno.Text.Trim()))
            {
                MessageBox.Show("Por favor, ingrese el código del evento y del alumno.",
                                "Campos Obligatorios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Inscripcion nueva = new Inscripcion()
            {
                IdEvento = Convert.ToInt32(txtIdEvento.Text.Trim()),
                IdAlumno = Convert.ToInt32(txtIdAlumno.Text.Trim()),
                FechaInscripcion = DateTime.Now,
                Asistencia = chkAsistio.Checked
            };

            string msg = nInscripcion.Registrar(nueva);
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
            if (dgInscripciones.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila completa en la tabla para eliminar.",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(dgInscripciones.SelectedRows[0].Cells["IdInscripcion"].Value.ToString());

            DialogResult result = MessageBox.Show("¿Está seguro de eliminar esta inscripción?",
                                                  "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Inscripción anulada correctamente.", "UniEvent Máster", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGrid();
                LimpiarLabelsAuditoria();
            }
        }

        private void dgInscripciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgInscripciones.SelectedRows.Count > 0)
            {
                var fila = dgInscripciones.SelectedRows[0];

                txtCodigoInscripcion.Text = fila.Cells["IdInscripcion"].Value?.ToString() ?? "";
                txtIdEvento.Text = fila.Cells["IdEvento"].Value?.ToString() ?? "";
                txtIdAlumno.Text = fila.Cells["IdAlumno"].Value?.ToString() ?? "";

                if (fila.Cells["Asistencia"].Value != null)
                    chkAsistio.Checked = Convert.ToBoolean(fila.Cells["Asistencia"].Value);

                lblCreadoPor.Text = "Creado por: " + (fila.Cells["CreatedBy"].Value?.ToString() ?? "Sistema");
                lblFechaCreacion.Text = "F. Creación: " + (fila.Cells["CreatedAt"].Value?.ToString() ?? "--");
                lblModificadoPor.Text = "Modificado por: " + (fila.Cells["ModifiedBy"].Value?.ToString() ?? "Ninguno");
                lblFechaModificacion.Text = "F. Modificación: " + (fila.Cells["ModifiedAt"].Value?.ToString() ?? "--");
            }
        }
        private void LimpiarCampos()
        {
            txtCodigoInscripcion.Clear();
            txtIdEvento.Clear();
            txtIdAlumno.Clear();
            chkAsistio.Checked = false;            // Desmarca el checkbox
            txtIdEvento.Focus();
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
            if (dgInscripciones.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, seleccione una fila completa de la tabla para cargar la inscripción antes de modificar.",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtIdEvento.Text.Trim()) || string.IsNullOrEmpty(txtIdAlumno.Text.Trim()))
            {
                MessageBox.Show("Por favor, complete el código del evento y del alumno que desea modificar.",
                                "Campos Obligatorios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idSeleccionado = int.Parse(dgInscripciones.SelectedRows[0].Cells["IdInscripcion"].Value.ToString());

            Inscripcion modificado = new Inscripcion()
            {
                IdInscripcion = idSeleccionado,
                IdEvento = Convert.ToInt32(txtIdEvento.Text.Trim()),
                IdAlumno = Convert.ToInt32(txtIdAlumno.Text.Trim()),
                Asistencia = chkAsistio.Checked
            };

            string msg = nInscripcion.Modificar(modificado);
            MessageBox.Show(msg, "UniEvent Máster", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (msg.Contains("con éxito"))
            {
                LimpiarCampos();
                LimpiarLabelsAuditoria();
                CargarGrid();
            }
        }

        private void FrmInscripciones_Load(object sender, EventArgs e)
        {
            // Verificamos el rol actual para aplicar la restricción visual y funcional
            if (NAcceso.RolActual == "ASISTENTE")
            {
                // Lista de botones a bloquear
                Button[] botonesBloqueados = { btnEventos, btnPonentes, btnLugares, btnResponsables, btnReportes };

                foreach (Button btn in botonesBloqueados)
                {
                    btn.Enabled = false;                            // Deshabilita la función del clic
                    btn.BackColor = Color.LightGray;                // Fuerza el color gris[cite: 1]
                    btn.FlatAppearance.BorderColor = Color.DarkGray; // Borde oscuro para mejor contraste[cite: 1]
                }
            }
        }
    }
}