using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace examen
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void calcular_Click(object sender, EventArgs e)
        {
            byte nota1 = byte.Parse(textnota1.Text);
            byte nota2 = byte.Parse(textnota1.Text);
            byte nota3 = byte.Parse(textnota1.Text);
            byte nota4 = byte.Parse(textnota1.Text);
            float promedio = ((nota1 + nota2 + nota3 + nota4) / 3);
            MessageBox.Show("El resultado es " + promedio);

        }
    }
}
