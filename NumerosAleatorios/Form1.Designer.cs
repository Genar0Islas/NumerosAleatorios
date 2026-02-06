namespace NumerosAleatorios
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.dtdatos = new System.Windows.Forms.DataGridView();
            this.LCG_A = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MINSTD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btngenerar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dtdatos)).BeginInit();
            this.SuspendLayout();
            // 
            // dtdatos
            // 
            this.dtdatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtdatos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.LCG_A,
            this.MINSTD});
            this.dtdatos.Location = new System.Drawing.Point(12, 12);
            this.dtdatos.Name = "dtdatos";
            this.dtdatos.RowHeadersWidth = 51;
            this.dtdatos.RowTemplate.Height = 24;
            this.dtdatos.Size = new System.Drawing.Size(337, 52);
            this.dtdatos.TabIndex = 0;
            // 
            // LCG_A
            // 
            this.LCG_A.HeaderText = "LCG_A";
            this.LCG_A.MinimumWidth = 6;
            this.LCG_A.Name = "LCG_A";
            this.LCG_A.ReadOnly = true;
            this.LCG_A.Width = 125;
            // 
            // MINSTD
            // 
            this.MINSTD.HeaderText = "MINSTD";
            this.MINSTD.MinimumWidth = 6;
            this.MINSTD.Name = "MINSTD";
            this.MINSTD.ReadOnly = true;
            this.MINSTD.Width = 125;
            // 
            // btngenerar
            // 
            this.btngenerar.Location = new System.Drawing.Point(274, 73);
            this.btngenerar.Name = "btngenerar";
            this.btngenerar.Size = new System.Drawing.Size(75, 23);
            this.btngenerar.TabIndex = 1;
            this.btngenerar.Text = "&Generar";
            this.btngenerar.UseVisualStyleBackColor = true;
            this.btngenerar.Click += new System.EventHandler(this.btngenerar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 76);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 16);
            this.label1.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(361, 100);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btngenerar);
            this.Controls.Add(this.dtdatos);
            this.Name = "Form1";
            this.Text = "Numeros Aleatorios";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtdatos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dtdatos;
        private System.Windows.Forms.DataGridViewTextBoxColumn LCG_A;
        private System.Windows.Forms.DataGridViewTextBoxColumn MINSTD;
        private System.Windows.Forms.Button btngenerar;
        private System.Windows.Forms.Label label1;
    }
}

