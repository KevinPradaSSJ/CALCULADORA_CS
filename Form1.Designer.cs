namespace CALCULADORA2_CS
{
    partial class BASE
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
            this.pnlTitulo = new System.Windows.Forms.Panel();
            this.TÍTULO = new System.Windows.Forms.Label();
            this.pnlCalculadora = new System.Windows.Forms.Panel();
            this.txtResultado = new System.Windows.Forms.TextBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.cmbOperacion = new System.Windows.Forms.ComboBox();
            this.txtNumero2 = new System.Windows.Forms.TextBox();
            this.txtNumero1 = new System.Windows.Forms.TextBox();
            this.lblResultado = new System.Windows.Forms.Label();
            this.lblOperacion = new System.Windows.Forms.Label();
            this.lblNumero2 = new System.Windows.Forms.Label();
            this.lblNumero1 = new System.Windows.Forms.Label();
            this.pnlTitulo.SuspendLayout();
            this.pnlCalculadora.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTitulo
            // 
            this.pnlTitulo.BackColor = System.Drawing.Color.ForestGreen;
            this.pnlTitulo.Controls.Add(this.TÍTULO);
            this.pnlTitulo.Location = new System.Drawing.Point(446, 23);
            this.pnlTitulo.Name = "pnlTitulo";
            this.pnlTitulo.Size = new System.Drawing.Size(247, 58);
            this.pnlTitulo.TabIndex = 0;
            // 
            // TÍTULO
            // 
            this.TÍTULO.AutoSize = true;
            this.TÍTULO.Font = new System.Drawing.Font("Consolas", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TÍTULO.ForeColor = System.Drawing.Color.White;
            this.TÍTULO.Location = new System.Drawing.Point(32, 12);
            this.TÍTULO.Name = "TÍTULO";
            this.TÍTULO.Size = new System.Drawing.Size(180, 33);
            this.TÍTULO.TabIndex = 0;
            this.TÍTULO.Text = "CALCULADORA";
            this.TÍTULO.Click += new System.EventHandler(this.TÍTULO_Click);
            // 
            // pnlCalculadora
            // 
            this.pnlCalculadora.BackColor = System.Drawing.Color.ForestGreen;
            this.pnlCalculadora.Controls.Add(this.txtResultado);
            this.pnlCalculadora.Controls.Add(this.btnCalcular);
            this.pnlCalculadora.Controls.Add(this.cmbOperacion);
            this.pnlCalculadora.Controls.Add(this.txtNumero2);
            this.pnlCalculadora.Controls.Add(this.txtNumero1);
            this.pnlCalculadora.Controls.Add(this.lblResultado);
            this.pnlCalculadora.Controls.Add(this.lblOperacion);
            this.pnlCalculadora.Controls.Add(this.lblNumero2);
            this.pnlCalculadora.Controls.Add(this.lblNumero1);
            this.pnlCalculadora.Location = new System.Drawing.Point(125, 148);
            this.pnlCalculadora.Name = "pnlCalculadora";
            this.pnlCalculadora.Size = new System.Drawing.Size(885, 345);
            this.pnlCalculadora.TabIndex = 1;
            // 
            // txtResultado
            // 
            this.txtResultado.Location = new System.Drawing.Point(682, 297);
            this.txtResultado.Name = "txtResultado";
            this.txtResultado.Size = new System.Drawing.Size(183, 22);
            this.txtResultado.TabIndex = 8;
            this.txtResultado.TextChanged += new System.EventHandler(this.txtResultado_TextChanged);
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(369, 225);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(164, 26);
            this.btnCalcular.TabIndex = 7;
            this.btnCalcular.Text = "CALCULAR";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // cmbOperacion
            // 
            this.cmbOperacion.FormattingEnabled = true;
            this.cmbOperacion.Location = new System.Drawing.Point(500, 165);
            this.cmbOperacion.Name = "cmbOperacion";
            this.cmbOperacion.Size = new System.Drawing.Size(272, 24);
            this.cmbOperacion.TabIndex = 6;
            this.cmbOperacion.SelectedIndexChanged += new System.EventHandler(this.cmbOperacion_SelectedIndexChanged);
            // 
            // txtNumero2
            // 
            this.txtNumero2.Location = new System.Drawing.Point(500, 112);
            this.txtNumero2.Name = "txtNumero2";
            this.txtNumero2.Size = new System.Drawing.Size(272, 22);
            this.txtNumero2.TabIndex = 5;
            this.txtNumero2.TextChanged += new System.EventHandler(this.txtNumero2_TextChanged);
            // 
            // txtNumero1
            // 
            this.txtNumero1.Location = new System.Drawing.Point(500, 52);
            this.txtNumero1.Name = "txtNumero1";
            this.txtNumero1.Size = new System.Drawing.Size(272, 22);
            this.txtNumero1.TabIndex = 4;
            this.txtNumero1.TextChanged += new System.EventHandler(this.txtNumero1_TextChanged);
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Font = new System.Drawing.Font("Consolas", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultado.ForeColor = System.Drawing.Color.White;
            this.lblResultado.Location = new System.Drawing.Point(511, 288);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(165, 33);
            this.lblResultado.TabIndex = 3;
            this.lblResultado.Text = "RESULTADO:";
            // 
            // lblOperacion
            // 
            this.lblOperacion.AutoSize = true;
            this.lblOperacion.Font = new System.Drawing.Font("Consolas", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOperacion.ForeColor = System.Drawing.Color.White;
            this.lblOperacion.Location = new System.Drawing.Point(59, 162);
            this.lblOperacion.Name = "lblOperacion";
            this.lblOperacion.Size = new System.Drawing.Size(435, 33);
            this.lblOperacion.TabIndex = 2;
            this.lblOperacion.Text = "ESCOJA UN TIPO DE OPERACIÓN:";
            // 
            // lblNumero2
            // 
            this.lblNumero2.AutoSize = true;
            this.lblNumero2.Font = new System.Drawing.Font("Consolas", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumero2.ForeColor = System.Drawing.Color.White;
            this.lblNumero2.Location = new System.Drawing.Point(58, 103);
            this.lblNumero2.Name = "lblNumero2";
            this.lblNumero2.Size = new System.Drawing.Size(405, 33);
            this.lblNumero2.TabIndex = 1;
            this.lblNumero2.Text = "INGRESE EL SEGUNDO NÚMERO:";
            // 
            // lblNumero1
            // 
            this.lblNumero1.AutoSize = true;
            this.lblNumero1.Font = new System.Drawing.Font("Consolas", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumero1.ForeColor = System.Drawing.Color.White;
            this.lblNumero1.Location = new System.Drawing.Point(58, 43);
            this.lblNumero1.Name = "lblNumero1";
            this.lblNumero1.Size = new System.Drawing.Size(390, 33);
            this.lblNumero1.TabIndex = 0;
            this.lblNumero1.Text = "INGRESE EL PRIMER NÚMERO:";
            // 
            // BASE
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1142, 534);
            this.Controls.Add(this.pnlCalculadora);
            this.Controls.Add(this.pnlTitulo);
            this.Name = "BASE";
            this.Text = "CALCULADORA";
            this.pnlTitulo.ResumeLayout(false);
            this.pnlTitulo.PerformLayout();
            this.pnlCalculadora.ResumeLayout(false);
            this.pnlCalculadora.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTitulo;
        private System.Windows.Forms.Label TÍTULO;
        private System.Windows.Forms.Panel pnlCalculadora;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.Label lblOperacion;
        private System.Windows.Forms.Label lblNumero2;
        private System.Windows.Forms.Label lblNumero1;
        private System.Windows.Forms.TextBox txtResultado;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.ComboBox cmbOperacion;
        private System.Windows.Forms.TextBox txtNumero2;
        private System.Windows.Forms.TextBox txtNumero1;
    }
}

