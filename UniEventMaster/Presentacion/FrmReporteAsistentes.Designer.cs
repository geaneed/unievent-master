namespace Presentacion
{
    partial class FrmReporteAsistentes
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.label1 = new System.Windows.Forms.Label();
            this.txtBusquedaEvento = new System.Windows.Forms.TextBox();
            this.btnFiltrarAsistentes = new System.Windows.Forms.Button();
            this.dgAsistentes = new System.Windows.Forms.DataGridView();
            this.chartAsistencia = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.dgAsistentes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartAsistencia)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(255, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(275, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Escriba el nombre o coincidencia del evento:";
            // 
            // txtBusquedaEvento
            // 
            this.txtBusquedaEvento.Location = new System.Drawing.Point(561, 37);
            this.txtBusquedaEvento.Name = "txtBusquedaEvento";
            this.txtBusquedaEvento.Size = new System.Drawing.Size(274, 22);
            this.txtBusquedaEvento.TabIndex = 1;
            // 
            // btnFiltrarAsistentes
            // 
            this.btnFiltrarAsistentes.Location = new System.Drawing.Point(442, 93);
            this.btnFiltrarAsistentes.Name = "btnFiltrarAsistentes";
            this.btnFiltrarAsistentes.Size = new System.Drawing.Size(178, 37);
            this.btnFiltrarAsistentes.TabIndex = 2;
            this.btnFiltrarAsistentes.Text = "Buscar Asistentes";
            this.btnFiltrarAsistentes.UseVisualStyleBackColor = true;
            this.btnFiltrarAsistentes.Click += new System.EventHandler(this.btnFiltrarAsistentes_Click);
            // 
            // dgAsistentes
            // 
            this.dgAsistentes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgAsistentes.Location = new System.Drawing.Point(24, 155);
            this.dgAsistentes.Name = "dgAsistentes";
            this.dgAsistentes.RowHeadersWidth = 51;
            this.dgAsistentes.RowTemplate.Height = 24;
            this.dgAsistentes.Size = new System.Drawing.Size(482, 406);
            this.dgAsistentes.TabIndex = 3;
            // 
            // chartAsistencia
            // 
            chartArea1.Name = "ChartArea1";
            this.chartAsistencia.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartAsistencia.Legends.Add(legend1);
            this.chartAsistencia.Location = new System.Drawing.Point(521, 155);
            this.chartAsistencia.Name = "chartAsistencia";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartAsistencia.Series.Add(series1);
            this.chartAsistencia.Size = new System.Drawing.Size(634, 406);
            this.chartAsistencia.TabIndex = 4;
            this.chartAsistencia.Text = "chart1";
            // 
            // FrmReporteAsistentes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1167, 649);
            this.Controls.Add(this.chartAsistencia);
            this.Controls.Add(this.dgAsistentes);
            this.Controls.Add(this.btnFiltrarAsistentes);
            this.Controls.Add(this.txtBusquedaEvento);
            this.Controls.Add(this.label1);
            this.Name = "FrmReporteAsistentes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmReporteAsistentes";
            ((System.ComponentModel.ISupportInitialize)(this.dgAsistentes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartAsistencia)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtBusquedaEvento;
        private System.Windows.Forms.Button btnFiltrarAsistentes;
        private System.Windows.Forms.DataGridView dgAsistentes;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartAsistencia;
    }
}