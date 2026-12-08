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
    public partial class FrmAlumno : Form
    {
        private NAlumno nAlumno = new NAlumno();
        public FrmAlumno()
        {
            InitializeComponent();
            CargarGrid();
        }
        private void CargarGrid()
        {
            dgAlumnos.DataSource = null;
            dgAlumnos.DataSource = nAlumno.ListarTodo();
        }

        private void dgvAlumnos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgAlumnos.SelectedRows.Count > 0)
            {
                var fila = dgAlumnos.SelectedRows[0];
                lblCreadoPor.Text = "Creado por: " + fila.Cells["CreatedBy"].Value?.ToString();
                lblFechaCreacion.Text = "F. Creación: " + fila.Cells["CreatedAt"].Value?.ToString();
                lblModificadoPor.Text = "Modificado por: " + (fila.Cells["ModifiedBy"].Value?.ToString() ?? "Ninguno");
                lblFechaModificacion.Text = "F. Modificación: " + (fila.Cells["ModifiedAt"].Value?.ToString() ?? "--");
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            Alumno nuevo = new Alumno()
            {
                Codigo = txtCodigo.Text.Trim(),
                Nombre = txtNombre.Text.Trim(),
                Carrera = txtCarrera.Text.Trim()
            };

            string msg = nAlumno.Registrar(nuevo);

            MessageBox.Show(msg, "UniEvent Máster", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LimpiarCampos();
            CargarGrid();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgAlumnos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, seleccione una fila completa haciendo clic en el extremo izquierdo de la tabla.",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(dgAlumnos.SelectedRows[0].Cells["IdAlumno"].Value.ToString());

            DialogResult result = MessageBox.Show("¿Está seguro de que desea eliminar este alumno?",
                                                  "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string msg = nAlumno.Eliminar(id);
                MessageBox.Show(msg, "UniEvent Máster", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGrid();
                LimpiarLabelsAuditoria();
            }
        }
        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtCarrera.Clear();
            txtCodigo.Focus();
        }

        private void LimpiarLabelsAuditoria()
        {
            lblCreadoPor.Text = "Creado por: --";
            lblFechaCreacion.Text = "F. Creación: --";
            lblModificadoPor.Text = "Modificado por: --";
            lblFechaModificacion.Text = "F. Modificación: --";
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            LimpiarLabelsAuditoria();
        }

        private void btnEventos_Click(object sender, EventArgs e)
        {
            if (NAcceso.RolActual == "ASISTENTE")
            {
                MessageBox.Show("Acceso denegado.", "Seguridad");
                return;
            }
            this.Hide(); 
            FrmEventos frm = new FrmEventos();
            frm.Show();
        }

        private void btnPonentes_Click(object sender, EventArgs e)
        {
            if (NAcceso.RolActual == "ASISTENTE")
            {
                MessageBox.Show("Acceso denegado.", "Seguridad");
                return;
            }
            this.Hide();
            FrmPonentes frm = new FrmPonentes();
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
            if (NAcceso.RolActual == "ASISTENTE")
            {
                MessageBox.Show("Acceso denegado.", "Seguridad");
                return;
            }
            this.Hide();
            FrmLugares frm = new FrmLugares();
            frm.Show();
        }

        private void btnResponsables_Click(object sender, EventArgs e)
        {
            if (NAcceso.RolActual == "ASISTENTE")
            {
                MessageBox.Show("Acceso denegado.", "Seguridad");
                return;
            }
            this.Hide();
            FrmResponsables frm = new FrmResponsables();
            frm.Show();
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            if (NAcceso.RolActual == "ASISTENTE")
            {
                MessageBox.Show("Acceso denegado.", "Seguridad");
                return;
            }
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
            if (dgAlumnos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, seleccione una fila completa de la tabla para cargar los datos antes de modificar.",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idSeleccionado = int.Parse(dgAlumnos.SelectedRows[0].Cells["IdAlumno"].Value.ToString());

            Alumno modificado = new Alumno()
            {
                IdAlumno = idSeleccionado,
                Codigo = txtCodigo.Text.Trim(),
                Nombre = txtNombre.Text.Trim(),
                Carrera = txtCarrera.Text.Trim()
            };

            string msg = nAlumno.Modificar(modificado);
            MessageBox.Show(msg, "UniEvent Máster", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (msg.Contains("con éxito"))
            {
                LimpiarCampos();
                LimpiarLabelsAuditoria();
                CargarGrid();
            }
        }

        private void FrmAlumno_Load(object sender, EventArgs e)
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