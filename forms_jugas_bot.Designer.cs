namespace prototipo_de_juego
{
    partial class forms_jugas_bot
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
            this.components = new System.ComponentModel.Container();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_piedra = new System.Windows.Forms.Button();
            this.btn_papel = new System.Windows.Forms.Button();
            this.btn_tijera = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblTiempo = new System.Windows.Forms.Label();
            this.btn_empezar_juego = new System.Windows.Forms.Button();
            this.btn_atras = new System.Windows.Forms.Button();
            this.timerPartida = new System.Windows.Forms.Timer(this.components);
            this.lbl_bienvenido = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::prototipo_de_juego.Properties.Resources.Captura_de_pantalla_2025_09_07_112042;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(153, 44);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // btn_piedra
            // 
            this.btn_piedra.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btn_piedra.BackgroundImage = global::prototipo_de_juego.Properties.Resources.Captura_de_pantalla_2025_09_08_150258_removebg_preview;
            this.btn_piedra.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_piedra.Font = new System.Drawing.Font("Britannic Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_piedra.ForeColor = System.Drawing.Color.White;
            this.btn_piedra.Location = new System.Drawing.Point(217, 207);
            this.btn_piedra.Name = "btn_piedra";
            this.btn_piedra.Size = new System.Drawing.Size(84, 81);
            this.btn_piedra.TabIndex = 7;
            this.btn_piedra.Text = "       ";
            this.btn_piedra.UseVisualStyleBackColor = false;
            this.btn_piedra.Click += new System.EventHandler(this.btn_piedra_Click);
            // 
            // btn_papel
            // 
            this.btn_papel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btn_papel.BackgroundImage = global::prototipo_de_juego.Properties.Resources.Captura_de_pantalla_2025_09_08_150307_removebg_preview;
            this.btn_papel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_papel.Font = new System.Drawing.Font("Britannic Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_papel.ForeColor = System.Drawing.Color.Black;
            this.btn_papel.Location = new System.Drawing.Point(324, 207);
            this.btn_papel.Name = "btn_papel";
            this.btn_papel.Size = new System.Drawing.Size(86, 81);
            this.btn_papel.TabIndex = 8;
            this.btn_papel.UseVisualStyleBackColor = false;
            this.btn_papel.Click += new System.EventHandler(this.btn_papel_Click);
            // 
            // btn_tijera
            // 
            this.btn_tijera.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btn_tijera.BackgroundImage = global::prototipo_de_juego.Properties.Resources.Captura_de_pantalla_2025_09_08_150317_removebg_preview;
            this.btn_tijera.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_tijera.Font = new System.Drawing.Font("Britannic Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_tijera.ForeColor = System.Drawing.Color.Black;
            this.btn_tijera.Location = new System.Drawing.Point(431, 207);
            this.btn_tijera.Name = "btn_tijera";
            this.btn_tijera.Size = new System.Drawing.Size(86, 81);
            this.btn_tijera.TabIndex = 9;
            this.btn_tijera.Text = "                ";
            this.btn_tijera.UseVisualStyleBackColor = false;
            this.btn_tijera.Click += new System.EventHandler(this.btn_tijera_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.lbl_bienvenido);
            this.groupBox1.Controls.Add(this.lblTiempo);
            this.groupBox1.Controls.Add(this.btn_empezar_juego);
            this.groupBox1.Controls.Add(this.btn_tijera);
            this.groupBox1.Controls.Add(this.btn_piedra);
            this.groupBox1.Controls.Add(this.btn_papel);
            this.groupBox1.Location = new System.Drawing.Point(33, 62);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(755, 357);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "sa";
           
            // 
            // lblTiempo
            // 
            this.lblTiempo.AutoSize = true;
            this.lblTiempo.Location = new System.Drawing.Point(29, 21);
            this.lblTiempo.Name = "lblTiempo";
            this.lblTiempo.Size = new System.Drawing.Size(76, 16);
            this.lblTiempo.TabIndex = 15;
            this.lblTiempo.Text = "                       ";
            // 
            // btn_empezar_juego
            // 
            this.btn_empezar_juego.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btn_empezar_juego.Font = new System.Drawing.Font("Britannic Bold", 10.2F);
            this.btn_empezar_juego.ForeColor = System.Drawing.Color.White;
            this.btn_empezar_juego.Location = new System.Drawing.Point(591, 21);
            this.btn_empezar_juego.Name = "btn_empezar_juego";
            this.btn_empezar_juego.Size = new System.Drawing.Size(147, 47);
            this.btn_empezar_juego.TabIndex = 14;
            this.btn_empezar_juego.Text = "Empezar juego";
            this.btn_empezar_juego.UseVisualStyleBackColor = false;
            this.btn_empezar_juego.Click += new System.EventHandler(this.btn_empezar_juego_Click);
            // 
            // btn_atras
            // 
            this.btn_atras.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btn_atras.Font = new System.Drawing.Font("Britannic Bold", 10.2F);
            this.btn_atras.ForeColor = System.Drawing.Color.White;
            this.btn_atras.Location = new System.Drawing.Point(691, 12);
            this.btn_atras.Name = "btn_atras";
            this.btn_atras.Size = new System.Drawing.Size(97, 47);
            this.btn_atras.TabIndex = 13;
            this.btn_atras.Text = "Atras";
            this.btn_atras.UseVisualStyleBackColor = false;
            this.btn_atras.Click += new System.EventHandler(this.btn_atras_Click);
            // 
            // lbl_bienvenido
            // 
            this.lbl_bienvenido.AutoSize = true;
            this.lbl_bienvenido.Font = new System.Drawing.Font("Britannic Bold", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_bienvenido.ForeColor = System.Drawing.Color.White;
            this.lbl_bienvenido.Location = new System.Drawing.Point(243, 26);
            this.lbl_bienvenido.Name = "lbl_bienvenido";
            this.lbl_bienvenido.Size = new System.Drawing.Size(42, 31);
            this.lbl_bienvenido.TabIndex = 16;
            this.lbl_bienvenido.Text = "Es";
            // 
            // forms_jugas_bot
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::prototipo_de_juego.Properties.Resources.Captura_de_pantalla_2025_09_07_112055;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.ControlBox = false;
            this.Controls.Add(this.btn_atras);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "forms_jugas_bot";
            this.Text = "forms_jugas_bot";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btn_piedra;
        private System.Windows.Forms.Button btn_papel;
        private System.Windows.Forms.Button btn_tijera;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_atras;
        private System.Windows.Forms.Button btn_empezar_juego;
        private System.Windows.Forms.Label lblTiempo;
        private System.Windows.Forms.Timer timerPartida;
        private System.Windows.Forms.Label lbl_bienvenido;
    }
}