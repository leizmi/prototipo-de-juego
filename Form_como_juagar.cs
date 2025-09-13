using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prototipo_de_juego
{
    public partial class Form_como_juagar: Form
    {
        public Form_como_juagar()
        {
            InitializeComponent();
        }

        private void Form_como_juagar_Load(object sender, EventArgs e)
        {

        }

        private void btn_atras_Click(object sender, EventArgs e)
        {
            Form_Bienvenida fmr_vienvenida = new Form_Bienvenida();
            fmr_vienvenida.Show();
            this.Hide();
        }
    }
}
