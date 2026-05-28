namespace examen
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
            this.hermelinda = new System.Windows.Forms.Button();
            this.textusuario = new System.Windows.Forms.TextBox();
            this.textcontraseña = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // hermelinda
            // 
            this.hermelinda.Location = new System.Drawing.Point(117, 88);
            this.hermelinda.Name = "hermelinda";
            this.hermelinda.Size = new System.Drawing.Size(75, 23);
            this.hermelinda.TabIndex = 0;
            this.hermelinda.Text = "ingrsar";
            this.hermelinda.UseVisualStyleBackColor = true;
            this.hermelinda.Click += new System.EventHandler(this.hermelinda_Click);
            // 
            // textusuario
            // 
            this.textusuario.Location = new System.Drawing.Point(298, 91);
            this.textusuario.Name = "textusuario";
            this.textusuario.Size = new System.Drawing.Size(100, 20);
            this.textusuario.TabIndex = 1;
            // 
            // textcontraseña
            // 
            this.textcontraseña.Location = new System.Drawing.Point(317, 183);
            this.textcontraseña.Name = "textcontraseña";
            this.textcontraseña.Size = new System.Drawing.Size(100, 20);
            this.textcontraseña.TabIndex = 2;
            this.textcontraseña.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textcontraseña);
            this.Controls.Add(this.textusuario);
            this.Controls.Add(this.hermelinda);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button hermelinda;
        private System.Windows.Forms.TextBox textusuario;
        private System.Windows.Forms.TextBox textcontraseña;
    }
}

