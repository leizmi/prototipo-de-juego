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
    public partial class Form_jugar_amigo: Form
    {
        public Form_jugar_amigo()
        {
            InitializeComponent();
        }

        private void btn_atras_Click(object sender, EventArgs e)
        {
            Form_Bienvenida fmr_vienvenida = new Form_Bienvenida();
            fmr_vienvenida.Show();
            this.Hide();
        }
    }
}
