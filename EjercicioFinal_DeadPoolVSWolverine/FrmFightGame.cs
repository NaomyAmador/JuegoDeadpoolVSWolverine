using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EjercicioFinal_DeadPoolVSWolverine
{
    public partial class FrmFightGame : Form
    {
        //Variables a usar a lo largo del Programa
        int VidaDeadpool = 1000;
        int VidaWolverine = 1000;
        //Variable para manejar turnos
        int Turno = 1;
        //Ataques y acciones de personajes (Aleatorio)
        Random Random = new Random();
        //Control de "Mareo" (debilitar al otro personaje)
        //Ojo: si está "mareado" no puede atacar (true), de lo contrario sí podrá (false)
        bool DeadpoolMareado = false;
        bool WolverineMareado = false;

        public FrmFightGame()
        {
            InitializeComponent();
        }

        private void Lbl_VidaDeadpool_Click(object sender, EventArgs e)
        {
            Lbl_VidaDeadpool.Text = $"Vida Deadpool: {VidaDeadpool}";
            Lbl_VidaWolverine.Text = $"Vida Wolverine: {VidaWolverine}";
        }

        private void Btn_FightDeadpool_Click(object sender, EventArgs e)
        {
            //Mostrar a quién le toca pelear 1ero (turno)
            ListBox_DatosBattle.Items.Add($"----- Turno {Turno}-----");
            //Daño de Deadpool al azar.
            int DañoPelea = Random.Next(10, 101);
            //Mostrar ataque en el ListBox
            ListBox_DatosBattle.Items.Add($"¡Deadpool ha atacado e hizo {DañoPelea} de daño!");
            VidaWolverine -= DañoPelea;
            //Evitar números negativos
            if (VidaWolverine < 0)
            {
                VidaWolverine = 0;
            }
            //Actualizar el Lbl de Vida de Wolverine (restandole el daño del ataque)
            Lbl_VidaWolverine.Text = $"Vida Wolverine: {VidaWolverine}";
            //Mostrar en el ListBox
            ListBox_DatosBattle.Items.Add($"Vida de Wolverine: {VidaWolverine}");
            ListBox_DatosBattle.Items.Add("");
            
            //Subir turnos (para cambiar de jugador más adelante)
            Turno++;
        }
    }
}
