namespace Presentacion
{
    partial class FrmReporteAforo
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea7 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend7 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series7 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.label1 = new System.Windows.Forms.Label();
            this.cboEventoAforo = new System.Windows.Forms.ComboBox();
            this.btnCalcularAforo = new System.Windows.Forms.Button();
            this.chartAforo = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.chartAforo)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(190, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(209, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Seleccione el Evento Académico:";
            // 
            // cboEventoAforo
            // 
            this.cboEventoAforo.FormattingEnabled = true;
            this.cboEventoAforo.Location = new System.Drawing.Point(442, 32);
            this.cboEventoAforo.Name = "cboEventoAforo";
            this.cboEventoAforo.Size = new System.Drawing.Size(211, 24);
            this.cboEventoAforo.TabIndex = 1;
            // 
            // btnCalcularAforo
            // 
            this.btnCalcularAforo.Location = new System.Drawing.Point(315, 85);
            this.btnCalcularAforo.Name = "btnCalcularAforo";
            this.btnCalcularAforo.Size = new System.Drawing.Size(216, 44);
            this.btnCalcularAforo.TabIndex = 2;
            this.btnCalcularAforo.Text = "Generar Gráfico Analítico";
            this.btnCalcularAforo.UseVisualStyleBackColor = true;
            this.btnCalcularAforo.Click += new System.EventHandler(this.btnCalcularAforo_Click);
            // 
            // chartAforo
            // 
            this.chartAforo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea7.Name = "ChartArea1";
            this.chartAforo.ChartAreas.Add(chartArea7);
            legend7.Name = "Legend1";
            this.chartAforo.Legends.Add(legend7);
            this.chartAforo.Location = new System.Drawing.Point(119, 151);
            this.chartAforo.Name = "chartAforo";
            series7.ChartArea = "ChartArea1";
            series7.Legend = "Legend1";
            series7.Name = "Series1";
            this.chartAforo.Series.Add(series7);
            this.chartAforo.Size = new System.Drawing.Size(587, 374);
            this.chartAforo.TabIndex = 3;
            this.chartAforo.Text = "chart1";
            // 
            // FrmReporteAforo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(915, 546);
            this.Controls.Add(this.chartAforo);
            this.Controls.Add(this.btnCalcularAforo);
            this.Controls.Add(this.cboEventoAforo);
            this.Controls.Add(this.label1);
            this.Name = "FrmReporteAforo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmReporteAforo";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.chartAforo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboEventoAforo;
        private System.Windows.Forms.Button btnCalcularAforo;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartAforo;
    }
}