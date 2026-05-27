namespace EjercicioFinal_DeadPoolVSWolverine
{
    partial class FrmFightGame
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmFightGame));
            this.PicBox_Deadpool = new System.Windows.Forms.PictureBox();
            this.PicBox_Wolverine = new System.Windows.Forms.PictureBox();
            this.TítuloDecorativo1 = new System.Windows.Forms.Label();
            this.SubtítuloDecorativo1 = new System.Windows.Forms.Label();
            this.TítuloDecorativo2 = new System.Windows.Forms.Label();
            this.SubtítuloDecorativo2 = new System.Windows.Forms.Label();
            this.TítuloDecorativo_Indicaciones = new System.Windows.Forms.Label();
            this.NombreAsignatura1 = new System.Windows.Forms.Label();
            this.NombreAsignatura2 = new System.Windows.Forms.Label();
            this.Lbl_VidaDeadpool = new System.Windows.Forms.Label();
            this.Lbl_VidaWolverine = new System.Windows.Forms.Label();
            this.TítuloDecorativo3 = new System.Windows.Forms.Label();
            this.Título_RolDeadpool = new System.Windows.Forms.Label();
            this.Título_RolWolverine = new System.Windows.Forms.Label();
            this.Btn_FightDeadpool = new System.Windows.Forms.Button();
            this.Btn_FightWolverine = new System.Windows.Forms.Button();
            this.ListBox_DatosBattle = new System.Windows.Forms.ListBox();
            this.Lbl_Turnos = new System.Windows.Forms.Label();
            this.timerTurnos = new System.Windows.Forms.Timer(this.components);
            this.Lbl_TurnoPelea = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.PicBox_Deadpool)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PicBox_Wolverine)).BeginInit();
            this.SuspendLayout();
            // 
            // PicBox_Deadpool
            // 
            this.PicBox_Deadpool.Image = ((System.Drawing.Image)(resources.GetObject("PicBox_Deadpool.Image")));
            this.PicBox_Deadpool.Location = new System.Drawing.Point(48, 159);
            this.PicBox_Deadpool.Name = "PicBox_Deadpool";
            this.PicBox_Deadpool.Size = new System.Drawing.Size(153, 136);
            this.PicBox_Deadpool.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PicBox_Deadpool.TabIndex = 0;
            this.PicBox_Deadpool.TabStop = false;
            // 
            // PicBox_Wolverine
            // 
            this.PicBox_Wolverine.Image = ((System.Drawing.Image)(resources.GetObject("PicBox_Wolverine.Image")));
            this.PicBox_Wolverine.Location = new System.Drawing.Point(313, 159);
            this.PicBox_Wolverine.Name = "PicBox_Wolverine";
            this.PicBox_Wolverine.Size = new System.Drawing.Size(153, 136);
            this.PicBox_Wolverine.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PicBox_Wolverine.TabIndex = 1;
            this.PicBox_Wolverine.TabStop = false;
            // 
            // TítuloDecorativo1
            // 
            this.TítuloDecorativo1.AutoSize = true;
            this.TítuloDecorativo1.Font = new System.Drawing.Font("Cooper Black", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TítuloDecorativo1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.TítuloDecorativo1.Location = new System.Drawing.Point(125, 6);
            this.TítuloDecorativo1.Name = "TítuloDecorativo1";
            this.TítuloDecorativo1.Size = new System.Drawing.Size(594, 26);
            this.TítuloDecorativo1.TabIndex = 2;
            this.TítuloDecorativo1.Text = "✪•····················•✰ Deadpool vs Wolverine ✰•····················•";
            // 
            // SubtítuloDecorativo1
            // 
            this.SubtítuloDecorativo1.AutoSize = true;
            this.SubtítuloDecorativo1.Font = new System.Drawing.Font("Century Gothic", 6F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SubtítuloDecorativo1.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.SubtítuloDecorativo1.Location = new System.Drawing.Point(314, 32);
            this.SubtítuloDecorativo1.Name = "SubtítuloDecorativo1";
            this.SubtítuloDecorativo1.Size = new System.Drawing.Size(233, 14);
            this.SubtítuloDecorativo1.TabIndex = 3;
            this.SubtítuloDecorativo1.Text = "¡Una pelea donde solo el más fuerte sobrevive!";
            // 
            // TítuloDecorativo2
            // 
            this.TítuloDecorativo2.AutoSize = true;
            this.TítuloDecorativo2.Font = new System.Drawing.Font("Cooper Black", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TítuloDecorativo2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.TítuloDecorativo2.Location = new System.Drawing.Point(151, 54);
            this.TítuloDecorativo2.Name = "TítuloDecorativo2";
            this.TítuloDecorativo2.Size = new System.Drawing.Size(563, 20);
            this.TítuloDecorativo2.TabIndex = 4;
            this.TítuloDecorativo2.Text = "•┈••★ ¿Quién ganará en este enfrentamiento? ¡Descúbrelo! ★••┈•";
            // 
            // SubtítuloDecorativo2
            // 
            this.SubtítuloDecorativo2.AutoSize = true;
            this.SubtítuloDecorativo2.Font = new System.Drawing.Font("Century Gothic", 6F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SubtítuloDecorativo2.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.SubtítuloDecorativo2.Location = new System.Drawing.Point(346, 76);
            this.SubtítuloDecorativo2.Name = "SubtítuloDecorativo2";
            this.SubtítuloDecorativo2.Size = new System.Drawing.Size(179, 14);
            this.SubtítuloDecorativo2.TabIndex = 5;
            this.SubtítuloDecorativo2.Text = "¿Quién tendrá la suerte de su lado?";
            // 
            // TítuloDecorativo_Indicaciones
            // 
            this.TítuloDecorativo_Indicaciones.AutoSize = true;
            this.TítuloDecorativo_Indicaciones.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TítuloDecorativo_Indicaciones.ForeColor = System.Drawing.Color.DodgerBlue;
            this.TítuloDecorativo_Indicaciones.Location = new System.Drawing.Point(14, 107);
            this.TítuloDecorativo_Indicaciones.Name = "TítuloDecorativo_Indicaciones";
            this.TítuloDecorativo_Indicaciones.Size = new System.Drawing.Size(486, 16);
            this.TítuloDecorativo_Indicaciones.TabIndex = 6;
            this.TítuloDecorativo_Indicaciones.Text = "⚔️Presiona los botones de cada contrincante y descubre quién ganará ⚔️";
            // 
            // NombreAsignatura1
            // 
            this.NombreAsignatura1.AutoSize = true;
            this.NombreAsignatura1.Font = new System.Drawing.Font("Century Gothic", 4.8F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NombreAsignatura1.ForeColor = System.Drawing.Color.Navy;
            this.NombreAsignatura1.Location = new System.Drawing.Point(7, 8);
            this.NombreAsignatura1.Name = "NombreAsignatura1";
            this.NombreAsignatura1.Size = new System.Drawing.Size(110, 12);
            this.NombreAsignatura1.TabIndex = 7;
            this.NombreAsignatura1.Text = "Desarrollo de Aplicaciones";
            // 
            // NombreAsignatura2
            // 
            this.NombreAsignatura2.AutoSize = true;
            this.NombreAsignatura2.Font = new System.Drawing.Font("Century Gothic", 4.8F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NombreAsignatura2.ForeColor = System.Drawing.Color.Navy;
            this.NombreAsignatura2.Location = new System.Drawing.Point(7, 23);
            this.NombreAsignatura2.Name = "NombreAsignatura2";
            this.NombreAsignatura2.Size = new System.Drawing.Size(63, 12);
            this.NombreAsignatura2.TabIndex = 8;
            this.NombreAsignatura2.Text = "Ejercicio No. 16";
            // 
            // Lbl_VidaDeadpool
            // 
            this.Lbl_VidaDeadpool.AutoSize = true;
            this.Lbl_VidaDeadpool.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_VidaDeadpool.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.Lbl_VidaDeadpool.Location = new System.Drawing.Point(54, 137);
            this.Lbl_VidaDeadpool.Name = "Lbl_VidaDeadpool";
            this.Lbl_VidaDeadpool.Size = new System.Drawing.Size(142, 16);
            this.Lbl_VidaDeadpool.TabIndex = 9;
            this.Lbl_VidaDeadpool.Text = "Vida Deadpool: 1000";
            this.Lbl_VidaDeadpool.Click += new System.EventHandler(this.Lbl_VidaDeadpool_Click);
            // 
            // Lbl_VidaWolverine
            // 
            this.Lbl_VidaWolverine.AutoSize = true;
            this.Lbl_VidaWolverine.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_VidaWolverine.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.Lbl_VidaWolverine.Location = new System.Drawing.Point(319, 137);
            this.Lbl_VidaWolverine.Name = "Lbl_VidaWolverine";
            this.Lbl_VidaWolverine.Size = new System.Drawing.Size(142, 16);
            this.Lbl_VidaWolverine.TabIndex = 10;
            this.Lbl_VidaWolverine.Text = "Vida Deadpool: 1000";
            // 
            // TítuloDecorativo3
            // 
            this.TítuloDecorativo3.AutoSize = true;
            this.TítuloDecorativo3.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TítuloDecorativo3.ForeColor = System.Drawing.Color.Blue;
            this.TítuloDecorativo3.Location = new System.Drawing.Point(234, 205);
            this.TítuloDecorativo3.Name = "TítuloDecorativo3";
            this.TítuloDecorativo3.Size = new System.Drawing.Size(51, 37);
            this.TítuloDecorativo3.TabIndex = 11;
            this.TítuloDecorativo3.Text = "Vs";
            // 
            // Título_RolDeadpool
            // 
            this.Título_RolDeadpool.AutoSize = true;
            this.Título_RolDeadpool.Font = new System.Drawing.Font("Cooper Black", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Título_RolDeadpool.ForeColor = System.Drawing.Color.DodgerBlue;
            this.Título_RolDeadpool.Location = new System.Drawing.Point(61, 302);
            this.Título_RolDeadpool.Name = "Título_RolDeadpool";
            this.Título_RolDeadpool.Size = new System.Drawing.Size(129, 21);
            this.Título_RolDeadpool.TabIndex = 12;
            this.Título_RolDeadpool.Text = "✪ Deadpool ✪";
            // 
            // Título_RolWolverine
            // 
            this.Título_RolWolverine.AutoSize = true;
            this.Título_RolWolverine.Font = new System.Drawing.Font("Cooper Black", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Título_RolWolverine.ForeColor = System.Drawing.Color.DodgerBlue;
            this.Título_RolWolverine.Location = new System.Drawing.Point(321, 302);
            this.Título_RolWolverine.Name = "Título_RolWolverine";
            this.Título_RolWolverine.Size = new System.Drawing.Size(138, 21);
            this.Título_RolWolverine.TabIndex = 13;
            this.Título_RolWolverine.Text = "✪ Wolverine ✪";
            // 
            // Btn_FightDeadpool
            // 
            this.Btn_FightDeadpool.BackColor = System.Drawing.Color.CornflowerBlue;
            this.Btn_FightDeadpool.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_FightDeadpool.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Btn_FightDeadpool.Location = new System.Drawing.Point(76, 334);
            this.Btn_FightDeadpool.Name = "Btn_FightDeadpool";
            this.Btn_FightDeadpool.Size = new System.Drawing.Size(102, 45);
            this.Btn_FightDeadpool.TabIndex = 14;
            this.Btn_FightDeadpool.Text = "¡Fight!";
            this.Btn_FightDeadpool.UseVisualStyleBackColor = false;
            this.Btn_FightDeadpool.Click += new System.EventHandler(this.Btn_FightDeadpool_Click);
            // 
            // Btn_FightWolverine
            // 
            this.Btn_FightWolverine.BackColor = System.Drawing.Color.CornflowerBlue;
            this.Btn_FightWolverine.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_FightWolverine.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Btn_FightWolverine.Location = new System.Drawing.Point(342, 334);
            this.Btn_FightWolverine.Name = "Btn_FightWolverine";
            this.Btn_FightWolverine.Size = new System.Drawing.Size(102, 45);
            this.Btn_FightWolverine.TabIndex = 15;
            this.Btn_FightWolverine.Text = "¡Fight!";
            this.Btn_FightWolverine.UseVisualStyleBackColor = false;
            this.Btn_FightWolverine.Click += new System.EventHandler(this.Btn_FightWolverine_Click);
            // 
            // ListBox_DatosBattle
            // 
            this.ListBox_DatosBattle.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ListBox_DatosBattle.FormattingEnabled = true;
            this.ListBox_DatosBattle.ItemHeight = 17;
            this.ListBox_DatosBattle.Location = new System.Drawing.Point(510, 125);
            this.ListBox_DatosBattle.Name = "ListBox_DatosBattle";
            this.ListBox_DatosBattle.Size = new System.Drawing.Size(328, 395);
            this.ListBox_DatosBattle.TabIndex = 16;
            // 
            // Lbl_Turnos
            // 
            this.Lbl_Turnos.AutoSize = true;
            this.Lbl_Turnos.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Turnos.Location = new System.Drawing.Point(466, 101);
            this.Lbl_Turnos.Name = "Lbl_Turnos";
            this.Lbl_Turnos.Size = new System.Drawing.Size(0, 17);
            this.Lbl_Turnos.TabIndex = 17;
            // 
            // timerTurnos
            // 
            this.timerTurnos.Interval = 1000;
            this.timerTurnos.Tick += new System.EventHandler(this.timerTurnos_Tick);
            // 
            // Lbl_TurnoPelea
            // 
            this.Lbl_TurnoPelea.AutoSize = true;
            this.Lbl_TurnoPelea.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_TurnoPelea.ForeColor = System.Drawing.Color.SteelBlue;
            this.Lbl_TurnoPelea.Location = new System.Drawing.Point(508, 105);
            this.Lbl_TurnoPelea.Name = "Lbl_TurnoPelea";
            this.Lbl_TurnoPelea.Size = new System.Drawing.Size(130, 16);
            this.Lbl_TurnoPelea.TabIndex = 18;
            this.Lbl_TurnoPelea.Text = "Esperando pelea...";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.label1.Location = new System.Drawing.Point(698, 95);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(140, 23);
            this.label1.TabIndex = 19;
            this.label1.Text = "╾━╤デ╦︻(•⤙•)";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Navy;
            this.label2.Location = new System.Drawing.Point(6, 42);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 23);
            this.label2.TabIndex = 20;
            this.label2.Text = "(๑•̀ᗝ•́)૭";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Location = new System.Drawing.Point(137, 443);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(242, 69);
            this.label3.TabIndex = 21;
            this.label3.Text = "  ( •_•)                  (•_• )\r\n     ( ง )ง                                ୧( ୧" +
    " )\r\n   /︶\\                      /︶\\";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Cooper Black", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label4.Location = new System.Drawing.Point(22, 400);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(478, 26);
            this.label4.TabIndex = 22;
            this.label4.Text = "•············•✰ ¿?Por quién apuestas ✰•············•";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Cooper Black", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.label5.Location = new System.Drawing.Point(31, 443);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(108, 17);
            this.label5.TabIndex = 23;
            this.label5.Text = "✪ Deadpool ✪";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Cooper Black", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.label6.Location = new System.Drawing.Point(384, 444);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(114, 17);
            this.label6.TabIndex = 24;
            this.label6.Text = "✪ Wolverine ✪";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label7.Location = new System.Drawing.Point(49, 471);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 23);
            this.label7.TabIndex = 25;
            this.label7.Text = "(๑•̀ᗝ•́)૭";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label8.Location = new System.Drawing.Point(405, 471);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(81, 23);
            this.label8.TabIndex = 26;
            this.label8.Text = "٩(ˋᗣˊ*)و";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Blue;
            this.label9.Location = new System.Drawing.Point(221, 458);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(90, 27);
            this.label9.TabIndex = 27;
            this.label9.Text = "💥⚔︎💥";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Century Gothic", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Blue;
            this.label10.Location = new System.Drawing.Point(235, 171);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(47, 34);
            this.label10.TabIndex = 28;
            this.label10.Text = "☠︎";
            // 
            // FrmFightGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(850, 532);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Lbl_TurnoPelea);
            this.Controls.Add(this.Lbl_Turnos);
            this.Controls.Add(this.ListBox_DatosBattle);
            this.Controls.Add(this.Btn_FightWolverine);
            this.Controls.Add(this.Btn_FightDeadpool);
            this.Controls.Add(this.Título_RolWolverine);
            this.Controls.Add(this.Título_RolDeadpool);
            this.Controls.Add(this.TítuloDecorativo3);
            this.Controls.Add(this.Lbl_VidaWolverine);
            this.Controls.Add(this.Lbl_VidaDeadpool);
            this.Controls.Add(this.NombreAsignatura2);
            this.Controls.Add(this.NombreAsignatura1);
            this.Controls.Add(this.TítuloDecorativo_Indicaciones);
            this.Controls.Add(this.SubtítuloDecorativo2);
            this.Controls.Add(this.TítuloDecorativo2);
            this.Controls.Add(this.SubtítuloDecorativo1);
            this.Controls.Add(this.TítuloDecorativo1);
            this.Controls.Add(this.PicBox_Wolverine);
            this.Controls.Add(this.PicBox_Deadpool);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FrmFightGame";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Deadpool vs. Wolverine";
            ((System.ComponentModel.ISupportInitialize)(this.PicBox_Deadpool)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PicBox_Wolverine)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox PicBox_Deadpool;
        private System.Windows.Forms.PictureBox PicBox_Wolverine;
        private System.Windows.Forms.Label TítuloDecorativo1;
        private System.Windows.Forms.Label SubtítuloDecorativo1;
        private System.Windows.Forms.Label TítuloDecorativo2;
        private System.Windows.Forms.Label SubtítuloDecorativo2;
        private System.Windows.Forms.Label TítuloDecorativo_Indicaciones;
        private System.Windows.Forms.Label NombreAsignatura1;
        private System.Windows.Forms.Label NombreAsignatura2;
        private System.Windows.Forms.Label Lbl_VidaDeadpool;
        private System.Windows.Forms.Label Lbl_VidaWolverine;
        private System.Windows.Forms.Label TítuloDecorativo3;
        private System.Windows.Forms.Label Título_RolDeadpool;
        private System.Windows.Forms.Label Título_RolWolverine;
        private System.Windows.Forms.Button Btn_FightDeadpool;
        private System.Windows.Forms.Button Btn_FightWolverine;
        private System.Windows.Forms.ListBox ListBox_DatosBattle;
        private System.Windows.Forms.Label Lbl_Turnos;
        private System.Windows.Forms.Timer timerTurnos;
        private System.Windows.Forms.Label Lbl_TurnoPelea;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
    }
}