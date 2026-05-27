using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace examen_programacion
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Nota4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            byte nota1 = byte.Parse(nt1.Text);
            byte nota2 = byte.Parse(nt2.Text);
            byte nota3 = byte.Parse(nt3.Text);
            byte nota4 = byte.Parse(nt4.Text);
        }
    }
}
