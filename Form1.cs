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
    public partial class Form_Bienvenida: Form
    {
        public Form_Bienvenida()
        {
            InitializeComponent();
        }

        private void btn_salir_Click(object sender, EventArgs e) // boton salir 
        { 
            if (MessageBox.Show("¿Estas seguro que quiere salir ?", "TRIBATTLER ", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button3) == DialogResult.Yes) // Pregunta al usuario si está seguro de salir
            {
                Application.Exit(); // Es una condicion que permite preguntarle al usuario si esta seguro de salir en caso de negativa se queda dentro del aplicativo
            }
        }

        private void btn_como_jugar_Click(object sender, EventArgs e)
        {
            Form_como_juagar fmr_como_jugar = new Form_como_juagar();
            fmr_como_jugar.Show();
            this.Hide();
        } 

        private void btn_amigos_Click(object sender, EventArgs e)
        {
            Form_jugar_amigo fmr_jugar_amigos = new Form_jugar_amigo();
            fmr_jugar_amigos.Show();
            this.Hide();
        }

        private void btn_bot_Click(object sender, EventArgs e)
        {
            forms_jugas_bot fmr_jugar_bot = new forms_jugas_bot();
            fmr_jugar_bot.Show();
            this.Hide();
        }
    }
}
