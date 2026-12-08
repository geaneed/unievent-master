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
    public partial class FrmEventos : Form
    {
        private NEvento nEvento = new NEvento();
        private NPonente nPonente = new NPonente();
        private NLugar nLugar = new NLugar();
        private NResponsable nResponsable = new NResponsable();
        public FrmEventos()
        {
            InitializeComponent();
            CargarGrid();
            CargarCombos();
        }
        private void CargarGrid()
        {
            dgEventos.DataSource = null;
            dgEventos.DataSource = nEvento.ListarTodo();
        }
        private void CargarCombos()
        {
            try
            {
                // 1. Cargar Ponentes
                cbPonente.DataSource = nPonente.ListarTodo();
                cbPonente.DisplayMember = "Nombre"; // Propiedad a mostrar
                cbPonente.ValueMember = "IdPonente";   // Llave primaria
                cbPonente.SelectedIndex = -1;       // Iniciar vacío

                // 2. Cargar Lugares
                cbLugar.DataSource = nLugar.ListarTodo();
                cbLugar.DisplayMember = "Nombre";
                cbLugar.ValueMember = "IdLugar";
                cbLugar.SelectedIndex = -1;

                // 3. Cargar Responsables
                cbResponsable.DataSource = nResponsable.ListarTodo();
                cbResponsable.DisplayMember = "Nombre";
                cbResponsable.ValueMember = "IdResponsable";
                cbResponsable.SelectedIndex = -1;

                // 4. Cargar Tipo de Evento (Lista fija local de ejemplo)
                cbTipoEvento.Items.Clear();
                cbTipoEvento.Items.Add("Conferencia");
                cbTipoEvento.Items.Add("Taller");
                cbTipoEvento.Items.Add("Seminario");
                cbTipoEvento.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los listados: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Validaciones básicas de interfaz
            if (string.IsNullOrEmpty(txtTituloEvento.Text.Trim()) ||
                cbPonente.SelectedIndex == -1 ||
                cbLugar.SelectedIndex == -1 ||
                cbResponsable.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor, complete el título y seleccione un Ponente, Lugar y Responsable.",
                                "Campos Obligatorios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Combinamos la fecha del dtpFecha con la hora del dtpHora
            DateTime fechaYHora = dtpFecha.Value.Date + dtpHora.Value.TimeOfDay;

            // Mapeo adaptado a las entidades lógicas de Entity Framework
            Evento nuevo = new Evento()
            {
                Titulo = txtTituloEvento.Text.Trim(),
                Tipo = cbTipoEvento.SelectedItem?.ToString() ?? "Otros",
                Fecha = dtpFecha.Value.Date,
                Hora = dtpHora.Value.TimeOfDay,
                Capacidad = Convert.ToInt32(numCapacidad.Value),

                // Extraemos las llaves foráneas de los objetos seleccionados
                IdPonente = Convert.ToInt32(cbPonente.SelectedValue),
                IdLugar = Convert.ToInt32(cbLugar.SelectedValue),
                IdResponsable = Convert.ToInt32(cbResponsable.SelectedValue)
            };

            string msg = nEvento.Registrar(nuevo);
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
            if (dgEventos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila completa en la tabla para eliminar.",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(dgEventos.SelectedRows[0].Cells["IdEvento"].Value.ToString());

            DialogResult result = MessageBox.Show("¿Está seguro de eliminar este evento?",
                                                  "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Evento cancelado correctamente.", "UniEvent Máster", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGrid();
                LimpiarLabelsAuditoria();
            }
        }

        private void dgEventos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgEventos.SelectedRows.Count > 0)
            {
                var fila = dgEventos.SelectedRows[0];

                // 1. Cargamos el código oculto/visual si existiera y el título
                txtCodigoEvento.Text = fila.Cells["IdEvento"].Value?.ToString() ?? "";
                txtTituloEvento.Text = fila.Cells["Titulo"].Value?.ToString() ?? "";

                // 2. Sincronizar el ComboBox de tipo de evento por texto
                cbTipoEvento.SelectedItem = fila.Cells["Tipo"].Value?.ToString();

                // 3. Sincronizar los ComboBoxes usando sus llaves foráneas correspondientes
                if (fila.Cells["IdPonente"].Value != null) cbPonente.SelectedValue = Convert.ToInt32(fila.Cells["IdPonente"].Value);
                if (fila.Cells["IdLugar"].Value != null) cbLugar.SelectedValue = Convert.ToInt32(fila.Cells["IdLugar"].Value);
                if (fila.Cells["IdResponsable"].Value != null) cbResponsable.SelectedValue = Convert.ToInt32(fila.Cells["IdResponsable"].Value);

                // 4. Asignar fecha, hora y capacidad numérica
                if (fila.Cells["Fecha"].Value != null) dtpFecha.Value = Convert.ToDateTime(fila.Cells["Fecha"].Value);
                if (fila.Cells["Hora"].Value != null) dtpHora.Value = DateTime.Today + (TimeSpan)fila.Cells["Hora"].Value;
                if (fila.Cells["Capacidad"].Value != null) numCapacidad.Value = Convert.ToInt32(fila.Cells["Capacidad"].Value);

                // 5. Pintar etiquetas de auditoría
                lblCreadoPor.Text = "Creado por: " + (fila.Cells["CreatedBy"].Value?.ToString() ?? "Sistema");
                lblFechaCreacion.Text = "F. Creación: " + (fila.Cells["CreatedAt"].Value?.ToString() ?? "--");
                lblModificadoPor.Text = "Modificado por: " + (fila.Cells["ModifiedBy"].Value?.ToString() ?? "Ninguno");
                lblFechaModificacion.Text = "F. Modificación: " + (fila.Cells["ModifiedAt"].Value?.ToString() ?? "--");
            }
        }
        private void LimpiarCampos()
        {
            txtCodigoEvento.Clear(); 
            txtTituloEvento.Clear();
            cbPonente.SelectedIndex = -1;
            cbTipoEvento.SelectedIndex = -1;
            cbLugar.SelectedIndex = -1;
            cbResponsable.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Now;
            dtpHora.Value = DateTime.Now;
            numCapacidad.Value = 0;
            txtTituloEvento.Focus();
        }

        private void LimpiarLabelsAuditoria()
        {
            lblCreadoPor.Text = "Creado por: --";
            lblFechaCreacion.Text = "F. Creación: --";
            lblModificadoPor.Text = "Modificado por: --";
            lblFechaModificacion.Text = "F. Modificación: --";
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
            if (dgEventos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, seleccione una fila completa de la tabla para cargar el evento antes de modificar.",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtTituloEvento.Text.Trim()) ||
                cbPonente.SelectedIndex == -1 ||
                cbLugar.SelectedIndex == -1 ||
                cbResponsable.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor, complete el título y asegúrese de seleccionar un Ponente, Lugar y Responsable.",
                                "Campos Obligatorios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idSeleccionado = int.Parse(dgEventos.SelectedRows[0].Cells["IdEvento"].Value.ToString());

            Evento modificado = new Evento()
            {
                IdEvento = idSeleccionado,
                Titulo = txtTituloEvento.Text.Trim(),
                Tipo = cbTipoEvento.SelectedItem?.ToString() ?? "Otros",
                Fecha = dtpFecha.Value.Date,
                Hora = dtpHora.Value.TimeOfDay,
                Capacidad = Convert.ToInt32(numCapacidad.Value),
                IdPonente = Convert.ToInt32(cbPonente.SelectedValue),
                IdLugar = Convert.ToInt32(cbLugar.SelectedValue),
                IdResponsable = Convert.ToInt32(cbResponsable.SelectedValue)
            };

            string msg = nEvento.Modificar(modificado);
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