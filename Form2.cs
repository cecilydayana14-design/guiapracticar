using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace guiapracticar
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int Nota1 = int.Parse(textNota1.Text);//aqui estamos guardando una variable utilizando nuestro textbox
            int Nota2 = int.Parse(textNota2.Text);//
            int Nota3 = int.Parse(textNota3.Text);//
            int Promedio = ((Nota1 + Nota2 + Nota3) / 3);// esta es la formula para nuestro promedio
            MessageBox.Show("el promedio es" + Promedio);// Muestra el resultado en la pantalla

        }
    }
}
