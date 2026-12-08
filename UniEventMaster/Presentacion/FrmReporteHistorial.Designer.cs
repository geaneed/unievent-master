namespace Presentacion
{
    partial class FrmReporteHistorial
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtCodigoAlumnoHistorial = new System.Windows.Forms.TextBox();
            this.dgHistorial = new System.Windows.Forms.DataGridView();
            this.btnBuscarHistorial = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgHistorial)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(107, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(272, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Código Único del Estudiante (10 caracteres):";
            // 
            // txtCodigoAlumnoHistorial
            // 
            this.txtCodigoAlumnoHistorial.Location = new System.Drawing.Point(418, 49);
            this.txtCodigoAlumnoHistorial.MaxLength = 10;
            this.txtCodigoAlumnoHistorial.Name = "txtCodigoAlumnoHistorial";
            this.txtCodigoAlumnoHistorial.Size = new System.Drawing.Size(237, 22);
            this.txtCodigoAlumnoHistorial.TabIndex = 1;
            // 
            // dgHistorial
            // 
            this.dgHistorial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgHistorial.Location = new System.Drawing.Point(73, 139);
            this.dgHistorial.Name = "dgHistorial";
            this.dgHistorial.RowHeadersWidth = 51;
            this.dgHistorial.RowTemplate.Height = 24;
            this.dgHistorial.Size = new System.Drawing.Size(649, 392);
            this.dgHistorial.TabIndex = 2;
            // 
            // btnBuscarHistorial
            // 
            this.btnBuscarHistorial.Location = new System.Drawing.Point(298, 88);
            this.btnBuscarHistorial.Name = "btnBuscarHistorial";
            this.btnBuscarHistorial.Size = new System.Drawing.Size(175, 33);
            this.btnBuscarHistorial.TabIndex = 3;
            this.btnBuscarHistorial.Text = "Extraer Cronología";
            this.btnBuscarHistorial.UseVisualStyleBackColor = true;
            this.btnBuscarHistorial.Click += new System.EventHandler(this.btnBuscarHistorial_Click);
            // 
            // FrmReporteHistorial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(840, 564);
            this.Controls.Add(this.btnBuscarHistorial);
            this.Controls.Add(this.dgHistorial);
            this.Controls.Add(this.txtCodigoAlumnoHistorial);
            this.Controls.Add(this.label1);
            this.Name = "FrmReporteHistorial";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmReporteHistorial";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.dgHistorial)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCodigoAlumnoHistorial;
        private System.Windows.Forms.DataGridView dgHistorial;
        private System.Windows.Forms.Button btnBuscarHistorial;
    }
}