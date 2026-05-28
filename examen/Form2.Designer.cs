namespace examen
{
    partial class Form2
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
            this.calcular = new System.Windows.Forms.Button();
            this.textnota1 = new System.Windows.Forms.TextBox();
            this.textnota2 = new System.Windows.Forms.TextBox();
            this.textnota3 = new System.Windows.Forms.TextBox();
            this.texnota4 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // calcular
            // 
            this.calcular.Location = new System.Drawing.Point(71, 90);
            this.calcular.Name = "calcular";
            this.calcular.Size = new System.Drawing.Size(75, 23);
            this.calcular.TabIndex = 0;
            this.calcular.Text = "button1";
            this.calcular.UseVisualStyleBackColor = true;
            this.calcular.Click += new System.EventHandler(this.calcular_Click);
            // 
            // textnota1
            // 
            this.textnota1.Location = new System.Drawing.Point(228, 3);
            this.textnota1.Name = "textnota1";
            this.textnota1.Size = new System.Drawing.Size(100, 20);
            this.textnota1.TabIndex = 1;
            // 
            // textnota2
            // 
            this.textnota2.Location = new System.Drawing.Point(284, 141);
            this.textnota2.Name = "textnota2";
            this.textnota2.Size = new System.Drawing.Size(100, 20);
            this.textnota2.TabIndex = 2;
            this.textnota2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // textnota3
            // 
            this.textnota3.Location = new System.Drawing.Point(293, 192);
            this.textnota3.Name = "textnota3";
            this.textnota3.Size = new System.Drawing.Size(100, 20);
            this.textnota3.TabIndex = 3;
            // 
            // texnota4
            // 
            this.texnota4.Location = new System.Drawing.Point(314, 240);
            this.texnota4.Name = "texnota4";
            this.texnota4.Size = new System.Drawing.Size(100, 20);
            this.texnota4.TabIndex = 4;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.texnota4);
            this.Controls.Add(this.textnota3);
            this.Controls.Add(this.textnota2);
            this.Controls.Add(this.textnota1);
            this.Controls.Add(this.calcular);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button calcular;
        private System.Windows.Forms.TextBox textnota1;
        private System.Windows.Forms.TextBox textnota2;
        private System.Windows.Forms.TextBox textnota3;
        private System.Windows.Forms.TextBox texnota4;
    }
}