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
    public partial class forms_jugas_bot: Form
    {
        Random random = new Random();
        int tiempoRestante = 10; // Por ejemplo, 10 segundos por partida

        public forms_jugas_bot()
        {
            InitializeComponent();
        }


        private void Jugar(string eleccionUsuario)
        {

            tiempoRestante = 10;
            lblTiempo.Text = $"Tiempo: {tiempoRestante}s";
            timerPartida.Start(); // Inicia el timer

            string[] opciones = { "Piedra", "Papel", "Tijera" };
            string opcion_bot = opciones[random.Next(0, opciones.Length)];


            Comparar(eleccionUsuario, opcion_bot);
        }


        private void Comparar(string usuario, string bot)
        {
            string resultado;

            if (usuario == bot)
            {
                resultado = "Empate 😱 ";
            }
            else if ((usuario == "Piedra" && bot == "Tijera") || (usuario == "Papel" && bot == "Piedra") || (usuario == "Tijera" && bot == "Papel"))
            {
                resultado = "¡Ganaste 🥳!";
            }
            else
            {
                resultado = "Perdiste 🤕 ";
            }

            MessageBox.Show($"Usaste : {usuario}\n El bot uso: {bot}\n\nResultado: {resultado}","Resultado del Juego",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }

        private void btn_tijera_Click(object sender, EventArgs e)
        {
            Jugar("Tijera");
        }

        private void btn_piedra_Click(object sender, EventArgs e)
        {
            Jugar("Piedra");
        }

        private void btn_papel_Click(object sender, EventArgs e)
        {
            Jugar("Papel");
        }

        private void btn_atras_Click(object sender, EventArgs e)
        {
            Form_Bienvenida fmr_vienvenida = new Form_Bienvenida();
            fmr_vienvenida.Show();
            this.Hide();
        }

        private void btn_empezar_juego_Click(object sender, EventArgs e)
        {
          
        }

    
    }
}
