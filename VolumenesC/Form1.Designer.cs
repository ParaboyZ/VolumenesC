namespace VolumenesC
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblCuadrilatero = new System.Windows.Forms.Label();
            this.lblCilindro = new System.Windows.Forms.Label();
            this.lblEsfera = new System.Windows.Forms.Label();
            this.lblCono = new System.Windows.Forms.Label();
            this.textCuadri = new System.Windows.Forms.TextBox();
            this.textCilin = new System.Windows.Forms.TextBox();
            this.textEsfe = new System.Windows.Forms.TextBox();
            this.textCon = new System.Windows.Forms.TextBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.lblResultEsfe = new System.Windows.Forms.Label();
            this.lblResultCuadri = new System.Windows.Forms.Label();
            this.lblResultCilin = new System.Windows.Forms.Label();
            this.lblResultCono = new System.Windows.Forms.Label();
            this.lblResultadoTxt = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblCuadrilatero
            // 
            this.lblCuadrilatero.AutoSize = true;
            this.lblCuadrilatero.BackColor = System.Drawing.Color.Transparent;
            this.lblCuadrilatero.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCuadrilatero.ForeColor = System.Drawing.Color.White;
            this.lblCuadrilatero.Location = new System.Drawing.Point(61, 48);
            this.lblCuadrilatero.Name = "lblCuadrilatero";
            this.lblCuadrilatero.Size = new System.Drawing.Size(130, 25);
            this.lblCuadrilatero.TabIndex = 0;
            this.lblCuadrilatero.Text = "Cuadrilatero";
            // 
            // lblCilindro
            // 
            this.lblCilindro.AutoSize = true;
            this.lblCilindro.BackColor = System.Drawing.Color.Transparent;
            this.lblCilindro.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCilindro.ForeColor = System.Drawing.Color.White;
            this.lblCilindro.Location = new System.Drawing.Point(64, 95);
            this.lblCilindro.Name = "lblCilindro";
            this.lblCilindro.Size = new System.Drawing.Size(86, 25);
            this.lblCilindro.TabIndex = 1;
            this.lblCilindro.Text = "Cilindro";
            // 
            // lblEsfera
            // 
            this.lblEsfera.AutoSize = true;
            this.lblEsfera.BackColor = System.Drawing.Color.Transparent;
            this.lblEsfera.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEsfera.ForeColor = System.Drawing.Color.White;
            this.lblEsfera.Location = new System.Drawing.Point(64, 145);
            this.lblEsfera.Name = "lblEsfera";
            this.lblEsfera.Size = new System.Drawing.Size(74, 25);
            this.lblEsfera.TabIndex = 2;
            this.lblEsfera.Text = "Esfera";
            // 
            // lblCono
            // 
            this.lblCono.AutoSize = true;
            this.lblCono.BackColor = System.Drawing.Color.Transparent;
            this.lblCono.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCono.ForeColor = System.Drawing.Color.White;
            this.lblCono.Location = new System.Drawing.Point(64, 192);
            this.lblCono.Name = "lblCono";
            this.lblCono.Size = new System.Drawing.Size(64, 25);
            this.lblCono.TabIndex = 3;
            this.lblCono.Text = "Cono";
            // 
            // textCuadri
            // 
            this.textCuadri.Location = new System.Drawing.Point(198, 48);
            this.textCuadri.Name = "textCuadri";
            this.textCuadri.Size = new System.Drawing.Size(100, 26);
            this.textCuadri.TabIndex = 4;
            // 
            // textCilin
            // 
            this.textCilin.Location = new System.Drawing.Point(198, 96);
            this.textCilin.Name = "textCilin";
            this.textCilin.Size = new System.Drawing.Size(100, 26);
            this.textCilin.TabIndex = 5;
            // 
            // textEsfe
            // 
            this.textEsfe.Location = new System.Drawing.Point(198, 144);
            this.textEsfe.Name = "textEsfe";
            this.textEsfe.Size = new System.Drawing.Size(100, 26);
            this.textEsfe.TabIndex = 6;
            // 
            // textCon
            // 
            this.textCon.Location = new System.Drawing.Point(198, 193);
            this.textCon.Name = "textCon";
            this.textCon.Size = new System.Drawing.Size(100, 26);
            this.textCon.TabIndex = 7;
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(151, 324);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(103, 61);
            this.btnCalcular.TabIndex = 8;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(347, 328);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(113, 53);
            this.btnLimpiar.TabIndex = 9;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // lblResultEsfe
            // 
            this.lblResultEsfe.AutoSize = true;
            this.lblResultEsfe.BackColor = System.Drawing.Color.Transparent;
            this.lblResultEsfe.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultEsfe.ForeColor = System.Drawing.Color.White;
            this.lblResultEsfe.Location = new System.Drawing.Point(345, 145);
            this.lblResultEsfe.Name = "lblResultEsfe";
            this.lblResultEsfe.Size = new System.Drawing.Size(115, 25);
            this.lblResultEsfe.TabIndex = 10;
            this.lblResultEsfe.Text = "ResultEsfe";
            // 
            // lblResultCuadri
            // 
            this.lblResultCuadri.AutoSize = true;
            this.lblResultCuadri.BackColor = System.Drawing.Color.Transparent;
            this.lblResultCuadri.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultCuadri.ForeColor = System.Drawing.Color.White;
            this.lblResultCuadri.Location = new System.Drawing.Point(349, 47);
            this.lblResultCuadri.Name = "lblResultCuadri";
            this.lblResultCuadri.Size = new System.Drawing.Size(136, 25);
            this.lblResultCuadri.TabIndex = 11;
            this.lblResultCuadri.Text = "ResultCuadri";
            // 
            // lblResultCilin
            // 
            this.lblResultCilin.AutoSize = true;
            this.lblResultCilin.BackColor = System.Drawing.Color.Transparent;
            this.lblResultCilin.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultCilin.ForeColor = System.Drawing.Color.White;
            this.lblResultCilin.Location = new System.Drawing.Point(349, 94);
            this.lblResultCilin.Name = "lblResultCilin";
            this.lblResultCilin.Size = new System.Drawing.Size(115, 25);
            this.lblResultCilin.TabIndex = 12;
            this.lblResultCilin.Text = "ResultCilin";
            // 
            // lblResultCono
            // 
            this.lblResultCono.AutoSize = true;
            this.lblResultCono.BackColor = System.Drawing.Color.Transparent;
            this.lblResultCono.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultCono.ForeColor = System.Drawing.Color.White;
            this.lblResultCono.Location = new System.Drawing.Point(349, 194);
            this.lblResultCono.Name = "lblResultCono";
            this.lblResultCono.Size = new System.Drawing.Size(124, 25);
            this.lblResultCono.TabIndex = 13;
            this.lblResultCono.Text = "ResultCono";
            // 
            // lblResultadoTxt
            // 
            this.lblResultadoTxt.AutoSize = true;
            this.lblResultadoTxt.BackColor = System.Drawing.Color.Transparent;
            this.lblResultadoTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultadoTxt.ForeColor = System.Drawing.Color.White;
            this.lblResultadoTxt.Location = new System.Drawing.Point(354, 9);
            this.lblResultadoTxt.Name = "lblResultadoTxt";
            this.lblResultadoTxt.Size = new System.Drawing.Size(119, 25);
            this.lblResultadoTxt.TabIndex = 14;
            this.lblResultadoTxt.Text = "Resultados";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(193, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 25);
            this.label1.TabIndex = 16;
            this.label1.Text = "Datos";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblResultadoTxt);
            this.Controls.Add(this.lblResultCono);
            this.Controls.Add(this.lblResultCilin);
            this.Controls.Add(this.lblResultCuadri);
            this.Controls.Add(this.lblResultEsfe);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.textCon);
            this.Controls.Add(this.textEsfe);
            this.Controls.Add(this.textCilin);
            this.Controls.Add(this.textCuadri);
            this.Controls.Add(this.lblCono);
            this.Controls.Add(this.lblEsfera);
            this.Controls.Add(this.lblCilindro);
            this.Controls.Add(this.lblCuadrilatero);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCuadrilatero;
        private System.Windows.Forms.Label lblCilindro;
        private System.Windows.Forms.Label lblEsfera;
        private System.Windows.Forms.Label lblCono;
        private System.Windows.Forms.TextBox textCuadri;
        private System.Windows.Forms.TextBox textCilin;
        private System.Windows.Forms.TextBox textEsfe;
        private System.Windows.Forms.TextBox textCon;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Label lblResultEsfe;
        private System.Windows.Forms.Label lblResultCuadri;
        private System.Windows.Forms.Label lblResultCilin;
        private System.Windows.Forms.Label lblResultCono;
        private System.Windows.Forms.Label lblResultadoTxt;
        private System.Windows.Forms.Label label1;
    }
}

