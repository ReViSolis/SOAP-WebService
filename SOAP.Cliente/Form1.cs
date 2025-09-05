using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SOAP.Cliente
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            VelocidadServiceReference.WebService1SoapClient ws =
          new VelocidadServiceReference.WebService1SoapClient();
            MessageBox.Show(ws.Velocidad(decimal.Parse(textBox1.Text),
                decimal.Parse(textBox2.Text)).ToString());
        }
    }
}
