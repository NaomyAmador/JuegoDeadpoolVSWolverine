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
            ((System.ComponentModel.ISupportInitialize)(this.PicBox_Deadpool)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PicBox_Wolverine)).BeginInit();
            this.SuspendLayout();
            // 
            // PicBox_Deadpool
            // 
            this.PicBox_Deadpool.Location = new System.Drawing.Point(12, 148);
            this.PicBox_Deadpool.Name = "PicBox_Deadpool";
            this.PicBox_Deadpool.Size = new System.Drawing.Size(153, 136);
            this.PicBox_Deadpool.TabIndex = 0;
            this.PicBox_Deadpool.TabStop = false;
            // 
            // PicBox_Wolverine
            // 
            this.PicBox_Wolverine.Location = new System.Drawing.Point(277, 148);
            this.PicBox_Wolverine.Name = "PicBox_Wolverine";
            this.PicBox_Wolverine.Size = new System.Drawing.Size(153, 136);
            this.PicBox_Wolverine.TabIndex = 1;
            this.PicBox_Wolverine.TabStop = false;
            // 
            // TítuloDecorativo1
            // 
            this.TítuloDecorativo1.AutoSize = true;
            this.TítuloDecorativo1.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TítuloDecorativo1.Location = new System.Drawing.Point(274, 9);
            this.TítuloDecorativo1.Name = "TítuloDecorativo1";
            this.TítuloDecorativo1.Size = new System.Drawing.Size(118, 17);
            this.TítuloDecorativo1.TabIndex = 2;
            this.TítuloDecorativo1.Text = "Título Decorativo";
            // 
            // SubtítuloDecorativo1
            // 
            this.SubtítuloDecorativo1.AutoSize = true;
            this.SubtítuloDecorativo1.Font = new System.Drawing.Font("Century Gothic", 6F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SubtítuloDecorativo1.ForeColor = System.Drawing.Color.Gray;
            this.SubtítuloDecorativo1.Location = new System.Drawing.Point(265, 25);
            this.SubtítuloDecorativo1.Name = "SubtítuloDecorativo1";
            this.SubtítuloDecorativo1.Size = new System.Drawing.Size(138, 15);
            this.SubtítuloDecorativo1.TabIndex = 3;
            this.SubtítuloDecorativo1.Text = "Subtítulo decorativo No. 1";
            // 
            // TítuloDecorativo2
            // 
            this.TítuloDecorativo2.AutoSize = true;
            this.TítuloDecorativo2.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TítuloDecorativo2.Location = new System.Drawing.Point(257, 48);
            this.TítuloDecorativo2.Name = "TítuloDecorativo2";
            this.TítuloDecorativo2.Size = new System.Drawing.Size(156, 17);
            this.TítuloDecorativo2.TabIndex = 4;
            this.TítuloDecorativo2.Text = "Título Decorativo No. 2";
            // 
            // SubtítuloDecorativo2
            // 
            this.SubtítuloDecorativo2.AutoSize = true;
            this.SubtítuloDecorativo2.Font = new System.Drawing.Font("Century Gothic", 6F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SubtítuloDecorativo2.ForeColor = System.Drawing.Color.Gray;
            this.SubtítuloDecorativo2.Location = new System.Drawing.Point(266, 64);
            this.SubtítuloDecorativo2.Name = "SubtítuloDecorativo2";
            this.SubtítuloDecorativo2.Size = new System.Drawing.Size(138, 15);
            this.SubtítuloDecorativo2.TabIndex = 5;
            this.SubtítuloDecorativo2.Text = "Subtítulo decorativo No. 2";
            // 
            // TítuloDecorativo_Indicaciones
            // 
            this.TítuloDecorativo_Indicaciones.AutoSize = true;
            this.TítuloDecorativo_Indicaciones.Font = new System.Drawing.Font("Century Gothic", 7.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TítuloDecorativo_Indicaciones.Location = new System.Drawing.Point(9, 94);
            this.TítuloDecorativo_Indicaciones.Name = "TítuloDecorativo_Indicaciones";
            this.TítuloDecorativo_Indicaciones.Size = new System.Drawing.Size(190, 17);
            this.TítuloDecorativo_Indicaciones.TabIndex = 6;
            this.TítuloDecorativo_Indicaciones.Text = "Indicaciones rápidas del juego";
            // 
            // NombreAsignatura1
            // 
            this.NombreAsignatura1.AutoSize = true;
            this.NombreAsignatura1.Font = new System.Drawing.Font("Century Gothic", 6F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NombreAsignatura1.Location = new System.Drawing.Point(9, 9);
            this.NombreAsignatura1.Name = "NombreAsignatura1";
            this.NombreAsignatura1.Size = new System.Drawing.Size(86, 14);
            this.NombreAsignatura1.TabIndex = 7;
            this.NombreAsignatura1.Text = "Nombre Materia";
            // 
            // NombreAsignatura2
            // 
            this.NombreAsignatura2.AutoSize = true;
            this.NombreAsignatura2.Font = new System.Drawing.Font("Century Gothic", 6F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NombreAsignatura2.Location = new System.Drawing.Point(9, 24);
            this.NombreAsignatura2.Name = "NombreAsignatura2";
            this.NombreAsignatura2.Size = new System.Drawing.Size(114, 14);
            this.NombreAsignatura2.TabIndex = 8;
            this.NombreAsignatura2.Text = "Nombre Materia No. 2";
            // 
            // Lbl_VidaDeadpool
            // 
            this.Lbl_VidaDeadpool.AutoSize = true;
            this.Lbl_VidaDeadpool.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_VidaDeadpool.Location = new System.Drawing.Point(16, 126);
            this.Lbl_VidaDeadpool.Name = "Lbl_VidaDeadpool";
            this.Lbl_VidaDeadpool.Size = new System.Drawing.Size(144, 17);
            this.Lbl_VidaDeadpool.TabIndex = 9;
            this.Lbl_VidaDeadpool.Text = "Vida Deadpool: 1000";
            this.Lbl_VidaDeadpool.Click += new System.EventHandler(this.Lbl_VidaDeadpool_Click);
            // 
            // Lbl_VidaWolverine
            // 
            this.Lbl_VidaWolverine.AutoSize = true;
            this.Lbl_VidaWolverine.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_VidaWolverine.Location = new System.Drawing.Point(281, 126);
            this.Lbl_VidaWolverine.Name = "Lbl_VidaWolverine";
            this.Lbl_VidaWolverine.Size = new System.Drawing.Size(144, 17);
            this.Lbl_VidaWolverine.TabIndex = 10;
            this.Lbl_VidaWolverine.Text = "Vida Deadpool: 1000";
            // 
            // TítuloDecorativo3
            // 
            this.TítuloDecorativo3.AutoSize = true;
            this.TítuloDecorativo3.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TítuloDecorativo3.Location = new System.Drawing.Point(204, 201);
            this.TítuloDecorativo3.Name = "TítuloDecorativo3";
            this.TítuloDecorativo3.Size = new System.Drawing.Size(38, 27);
            this.TítuloDecorativo3.TabIndex = 11;
            this.TítuloDecorativo3.Text = "Vs";
            // 
            // Título_RolDeadpool
            // 
            this.Título_RolDeadpool.AutoSize = true;
            this.Título_RolDeadpool.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Título_RolDeadpool.Location = new System.Drawing.Point(49, 291);
            this.Título_RolDeadpool.Name = "Título_RolDeadpool";
            this.Título_RolDeadpool.Size = new System.Drawing.Size(83, 20);
            this.Título_RolDeadpool.TabIndex = 12;
            this.Título_RolDeadpool.Text = "Deadpool";
            // 
            // Título_RolWolverine
            // 
            this.Título_RolWolverine.AutoSize = true;
            this.Título_RolWolverine.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Título_RolWolverine.Location = new System.Drawing.Point(314, 291);
            this.Título_RolWolverine.Name = "Título_RolWolverine";
            this.Título_RolWolverine.Size = new System.Drawing.Size(84, 20);
            this.Título_RolWolverine.TabIndex = 13;
            this.Título_RolWolverine.Text = "Wolverine";
            // 
            // Btn_FightDeadpool
            // 
            this.Btn_FightDeadpool.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_FightDeadpool.Location = new System.Drawing.Point(40, 337);
            this.Btn_FightDeadpool.Name = "Btn_FightDeadpool";
            this.Btn_FightDeadpool.Size = new System.Drawing.Size(102, 34);
            this.Btn_FightDeadpool.TabIndex = 14;
            this.Btn_FightDeadpool.Text = "¡Fight!";
            this.Btn_FightDeadpool.UseVisualStyleBackColor = true;
            this.Btn_FightDeadpool.Click += new System.EventHandler(this.Btn_FightDeadpool_Click);
            // 
            // Btn_FightWolverine
            // 
            this.Btn_FightWolverine.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_FightWolverine.Location = new System.Drawing.Point(306, 337);
            this.Btn_FightWolverine.Name = "Btn_FightWolverine";
            this.Btn_FightWolverine.Size = new System.Drawing.Size(102, 34);
            this.Btn_FightWolverine.TabIndex = 15;
            this.Btn_FightWolverine.Text = "¡Fight!";
            this.Btn_FightWolverine.UseVisualStyleBackColor = true;
            this.Btn_FightWolverine.Click += new System.EventHandler(this.Btn_FightWolverine_Click);
            // 
            // ListBox_DatosBattle
            // 
            this.ListBox_DatosBattle.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ListBox_DatosBattle.FormattingEnabled = true;
            this.ListBox_DatosBattle.ItemHeight = 17;
            this.ListBox_DatosBattle.Location = new System.Drawing.Point(469, 126);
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
            this.Lbl_TurnoPelea.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_TurnoPelea.Location = new System.Drawing.Point(466, 101);
            this.Lbl_TurnoPelea.Name = "Lbl_TurnoPelea";
            this.Lbl_TurnoPelea.Size = new System.Drawing.Size(129, 17);
            this.Lbl_TurnoPelea.TabIndex = 18;
            this.Lbl_TurnoPelea.Text = "Esperando pelea...";
            // 
            // FrmFightGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(809, 532);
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
    }
}