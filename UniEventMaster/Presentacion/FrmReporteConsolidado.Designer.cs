namespace Presentacion
{
    partial class FrmReporteConsolidado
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.label1 = new System.Windows.Forms.Label();
            this.cboCategoria = new System.Windows.Forms.ComboBox();
            this.btnCalcularConsolidado = new System.Windows.Forms.Button();
            this.dgConsolidado = new System.Windows.Forms.DataGridView();
            this.chartConsolidado = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.dgConsolidado)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartConsolidado)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(353, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(212, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Seleccione Categoría Institucional:";
            // 
            // cboCategoria
            // 
            this.cboCategoria.FormattingEnabled = true;
            this.cboCategoria.Items.AddRange(new object[] {
            "Conferencia",
            "Taller",
            "Seminario"});
            this.cboCategoria.Location = new System.Drawing.Point(619, 35);
            this.cboCategoria.Name = "cboCategoria";
            this.cboCategoria.Size = new System.Drawing.Size(232, 24);
            this.cboCategoria.TabIndex = 1;
            // 
            // btnCalcularConsolidado
            // 
            this.btnCalcularConsolidado.Location = new System.Drawing.Point(497, 79);
            this.btnCalcularConsolidado.Name = "btnCalcularConsolidado";
            this.btnCalcularConsolidado.Size = new System.Drawing.Size(181, 41);
            this.btnCalcularConsolidado.TabIndex = 2;
            this.btnCalcularConsolidado.Text = "Consolidar Actividades";
            this.btnCalcularConsolidado.UseVisualStyleBackColor = true;
            this.btnCalcularConsolidado.Click += new System.EventHandler(this.btnCalcularConsolidado_Click);
            // 
            // dgConsolidado
            // 
            this.dgConsolidado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgConsolidado.Location = new System.Drawing.Point(37, 145);
            this.dgConsolidado.Name = "dgConsolidado";
            this.dgConsolidado.RowHeadersWidth = 51;
            this.dgConsolidado.RowTemplate.Height = 24;
            this.dgConsolidado.Size = new System.Drawing.Size(528, 433);
            this.dgConsolidado.TabIndex = 3;
            // 
            // chartConsolidado
            // 
            chartArea2.Name = "ChartArea1";
            this.chartConsolidado.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartConsolidado.Legends.Add(legend2);
            this.chartConsolidado.Location = new System.Drawing.Point(579, 145);
            this.chartConsolidado.Name = "chartConsolidado";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartConsolidado.Series.Add(series2);
            this.chartConsolidado.Size = new System.Drawing.Size(583, 442);
            this.chartConsolidado.TabIndex = 4;
            this.chartConsolidado.Text = "chart1";
            // 
            // FrmReporteConsolidado
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1214, 620);
            this.Controls.Add(this.chartConsolidado);
            this.Controls.Add(this.dgConsolidado);
            this.Controls.Add(this.btnCalcularConsolidado);
            this.Controls.Add(this.cboCategoria);
            this.Controls.Add(this.label1);
            this.Name = "FrmReporteConsolidado";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmReporteConsolidado";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.dgConsolidado)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartConsolidado)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboCategoria;
        private System.Windows.Forms.Button btnCalcularConsolidado;
        private System.Windows.Forms.DataGridView dgConsolidado;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartConsolidado;
    }
}