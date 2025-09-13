namespace prototipo_de_juego
{
    partial class Form_Bienvenida
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_amigos = new System.Windows.Forms.Button();
            this.btn_bot = new System.Windows.Forms.Button();
            this.btn_salir = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_como_jugar = new System.Windows.Forms.Button();
            this.lbl_bienvenido = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::prototipo_de_juego.Properties.Resources.Captura_de_pantalla_2025_09_07_112042;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(145, 93);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(362, 89);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // btn_amigos
            // 
            this.btn_amigos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btn_amigos.Font = new System.Drawing.Font("Britannic Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_amigos.ForeColor = System.Drawing.Color.Transparent;
            this.btn_amigos.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_amigos.Location = new System.Drawing.Point(93, 245);
            this.btn_amigos.Name = "btn_amigos";
            this.btn_amigos.Size = new System.Drawing.Size(189, 47);
            this.btn_amigos.TabIndex = 1;
            this.btn_amigos.Text = "Jugar con amigos ";
            this.btn_amigos.UseVisualStyleBackColor = false;
            this.btn_amigos.Click += new System.EventHandler(this.btn_amigos_Click);
            // 
            // btn_bot
            // 
            this.btn_bot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btn_bot.Font = new System.Drawing.Font("Britannic Bold", 10.2F);
            this.btn_bot.ForeColor = System.Drawing.Color.White;
            this.btn_bot.Location = new System.Drawing.Point(351, 245);
            this.btn_bot.Name = "btn_bot";
            this.btn_bot.Size = new System.Drawing.Size(189, 47);
            this.btn_bot.TabIndex = 2;
            this.btn_bot.Text = "Jugar con bot";
            this.btn_bot.UseVisualStyleBackColor = false;
            this.btn_bot.Click += new System.EventHandler(this.btn_bot_Click);
            // 
            // btn_salir
            // 
            this.btn_salir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btn_salir.Font = new System.Drawing.Font("Britannic Bold", 10.2F);
            this.btn_salir.ForeColor = System.Drawing.Color.White;
            this.btn_salir.Location = new System.Drawing.Point(351, 321);
            this.btn_salir.Name = "btn_salir";
            this.btn_salir.Size = new System.Drawing.Size(189, 47);
            this.btn_salir.TabIndex = 3;
            this.btn_salir.Text = "Salir";
            this.btn_salir.UseVisualStyleBackColor = false;
            this.btn_salir.Click += new System.EventHandler(this.btn_salir_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.btn_como_jugar);
            this.groupBox1.Controls.Add(this.lbl_bienvenido);
            this.groupBox1.Controls.Add(this.pictureBox2);
            this.groupBox1.Controls.Add(this.btn_amigos);
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Controls.Add(this.btn_bot);
            this.groupBox1.Controls.Add(this.btn_salir);
            this.groupBox1.Location = new System.Drawing.Point(57, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(650, 411);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            // 
            // btn_como_jugar
            // 
            this.btn_como_jugar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btn_como_jugar.Font = new System.Drawing.Font("Britannic Bold", 10.2F);
            this.btn_como_jugar.ForeColor = System.Drawing.Color.White;
            this.btn_como_jugar.Location = new System.Drawing.Point(93, 321);
            this.btn_como_jugar.Name = "btn_como_jugar";
            this.btn_como_jugar.Size = new System.Drawing.Size(189, 47);
            this.btn_como_jugar.TabIndex = 6;
            this.btn_como_jugar.Text = "Como jugar";
            this.btn_como_jugar.UseVisualStyleBackColor = false;
            this.btn_como_jugar.Click += new System.EventHandler(this.btn_como_jugar_Click);
            // 
            // lbl_bienvenido
            // 
            this.lbl_bienvenido.AutoSize = true;
            this.lbl_bienvenido.Font = new System.Drawing.Font("Britannic Bold", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_bienvenido.ForeColor = System.Drawing.Color.White;
            this.lbl_bienvenido.Location = new System.Drawing.Point(204, 185);
            this.lbl_bienvenido.Name = "lbl_bienvenido";
            this.lbl_bienvenido.Size = new System.Drawing.Size(257, 31);
            this.lbl_bienvenido.TabIndex = 5;
            this.lbl_bienvenido.Text = "Bienvenido al juego";
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackgroundImage = global::prototipo_de_juego.Properties.Resources.Captura_de_pantalla_2025_09_07_112711_removebg_preview;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Location = new System.Drawing.Point(219, 37);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(219, 65);
            this.pictureBox2.TabIndex = 4;
            this.pictureBox2.TabStop = false;
            // 
            // Form_Bienvenida
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::prototipo_de_juego.Properties.Resources.Captura_de_pantalla_2025_09_07_112055;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.ControlBox = false;
            this.Controls.Add(this.groupBox1);
            this.Name = "Form_Bienvenida";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btn_bot;
        private System.Windows.Forms.Button btn_salir;
        private System.Windows.Forms.Button btn_amigos;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lbl_bienvenido;
        private System.Windows.Forms.Button btn_como_jugar;
    }
}

