using System;
using System.Threading;
using System.Windows.Forms;

namespace EjercicioFinal_DeadPoolVSWolverine
{
    public partial class FrmFightGame : Form
    {
        //Variables a usar a lo largo del Programa
        int VidaDeadpool = 1000;
        int VidaWolverine = 1000;
        int Turno = 0;
        //Ataques y acciones de personajes (Aleatorio)
        Random Random = new Random();
        //Control de "Mareo" (debilitar al otro personaje)
        //Ojo: si está "mareado" no puede atacar (true), de lo contrario sí podrá (false)
        bool DeadpoolMareado = false;
        bool WolverineMareado = false;

        private void DeterminarGanador()
        {
            //En caso de que Deadpool perdiera
            if (VidaDeadpool <= 0)
            {
                ListBox_DatosBattle.Items.Add("¡¡Wolverine ha ganado la pelea!!");
                Btn_FightDeadpool.Enabled = false;
                Btn_FightWolverine.Enabled = false;
            }
            //Caso contrario (que Wolverine perdiera)
            if (VidaWolverine <= 0)
            {
                ListBox_DatosBattle.Items.Add("¡¡Deadpool ha ganado la pelea!!");
                Btn_FightDeadpool.Enabled = false;
                Btn_FightWolverine.Enabled = false;
            }
        }

        public FrmFightGame()
        {
            InitializeComponent();
            //Variable para manejar turnos
            Lbl_TurnoPelea.Text = $"Turno: {Turno}";
        }

        private void Lbl_VidaDeadpool_Click(object sender, EventArgs e)
        {
            Lbl_VidaDeadpool.Text = $"Vida Deadpool: {VidaDeadpool}";
            Lbl_VidaWolverine.Text = $"Vida Wolverine: {VidaWolverine}";
        }

        private void Btn_FightDeadpool_Click(object sender, EventArgs e)
        {
            Turno++; 
            if (DeadpoolMareado)
            {
                ListBox_DatosBattle.Items.Add($"----- Turno {Turno} -----");
                ListBox_DatosBattle.Items.Add($"Deadpool quedó mareado y perdió el turno.");
                ListBox_DatosBattle.Items.Add("");
                DeadpoolMareado = false;
                //Pausa de 1 segundo
                timerTurnos.Start();
                Turno++;
                //Actualizar Turnos
                Lbl_TurnoPelea.Text = $"Turno: {Turno}";
                return; //Para que no siga ejecutando un ataque.
            }

            //Mostrar a quién le toca pelear 1ero (turno)
            ListBox_DatosBattle.Items.Add($"----- Turno {Turno}-----");
            //Daño de Deadpool al azar (haciendo un daño entre 10-100)
            int DañoPelea = Random.Next(10, 101);
            //Mostrar ataque en el ListBox
            ListBox_DatosBattle.Items.Add($"¡Deadpool ha atacado e hizo {DañoPelea} de daño!");

            //Probabilidad de esquivar ataques de Wolverine (un 20%)
            int EsquivarAtaque = Random.Next(1, 101);
            if (EsquivarAtaque <= 20)
            {
                ListBox_DatosBattle.Items.Add("Wolverine logró esquivar el ataque.");
            }
            else
            {
                //Quitarle vida
                VidaWolverine -= DañoPelea;

                //Regeneración del 2% cuando lo "marean" (debilitan)
                int RegeneraciónPersonaje = DañoPelea * 2 / 100;
                VidaWolverine += RegeneraciónPersonaje;
                ListBox_DatosBattle.Items.Add($"¡Wolverine regeneró {RegeneraciónPersonaje} de vida!");

                //Si recibió el daño máximo (que es 100)
                if (DañoPelea == 100)
                {
                    WolverineMareado = true;
                    int RegeneraciónMareo = DañoPelea * 5 / 100;
                    VidaWolverine += RegeneraciónMareo;
                    ListBox_DatosBattle.Items.Add("¡Wolverine quedó mareado por el ataque!");
                    ListBox_DatosBattle.Items.Add($"Wolverine regeneró {RegeneraciónMareo} de vida.");
                }

                if (VidaWolverine > 1000)
                {
                    VidaWolverine = 1000;
                }
                //Evitar números negativos
                if (VidaWolverine < 0)
                {
                    VidaWolverine = 0;
                }
            }

                //Actualizar el Lbl de Vida de Wolverine (restándole el daño del ataque)
                Lbl_VidaWolverine.Text = $"Vida Wolverine: {VidaWolverine}";
                //Mostrar en el ListBox
                ListBox_DatosBattle.Items.Add($"Vida de Wolverine: {VidaWolverine}");
                ListBox_DatosBattle.Items.Add("");

                //Verificar quién ganó
                DeterminarGanador();
                //Pausa de 1 segundo
                Thread.Sleep(1000);
                //Actualizar Turnos
                Lbl_TurnoPelea.Text = $"Turno: {Turno}";
        }

        private void Btn_FightWolverine_Click(object sender, EventArgs e)
        {
            Turno++;
            if (WolverineMareado)
            {
                ListBox_DatosBattle.Items.Add($"----- Turno {Turno} -----");
                ListBox_DatosBattle.Items.Add($"Wolverine quedó mareado y perdió el turno.");
                ListBox_DatosBattle.Items.Add("");
                WolverineMareado = false;
                //Pausa de 1 segundo
                timerTurnos.Start();
                Turno++;
                //Actualizar Turnos
                Lbl_TurnoPelea.Text = $"Turno: {Turno}";
                return;
            }

            //Mostrar a quién le toca pelear después (2do turno)
            ListBox_DatosBattle.Items.Add($"----- Turno {Turno}-----");
            //Daño de Wolverine al azar (haciendo un daño entre 10-120)
            int DañoPelea = Random.Next(10, 121);
            //Mostrar ataque en el ListBox
            ListBox_DatosBattle.Items.Add($"¡Wolverine ha atacado e hizo {DañoPelea} de daño!");

            //Probabilidad de esquivar ataques de Deadpool (un 25%)
            int EsquivarAtaque = Random.Next(1, 101);
            if (EsquivarAtaque <= 25)
            {
                ListBox_DatosBattle.Items.Add("Deadpool logró esquivar el ataque.");
            }
            else
            {
                //Quitarle vida
                VidaDeadpool -= DañoPelea;

                //Regeneración del 2% cuando lo "marean" (debilitan)
                int RegeneraciónPersonaje = DañoPelea * 2 / 100;
                VidaDeadpool += RegeneraciónPersonaje;
                ListBox_DatosBattle.Items.Add($"¡Deadpool regeneró {RegeneraciónPersonaje} de vida!");

                //Si recibió el daño máximo (que es 120)
                if (DañoPelea == 120)
                {
                    DeadpoolMareado = true;
                    int RegeneraciónMareo = DañoPelea * 5 / 100;
                    VidaDeadpool += RegeneraciónMareo;
                    ListBox_DatosBattle.Items.Add("¡Deadpool quedó mareado por el ataque!");
                    ListBox_DatosBattle.Items.Add($"Deadpool regeneró {RegeneraciónMareo} de vida.");
                }

                if (VidaDeadpool > 1000)
                {
                    VidaDeadpool = 1000;
                }
                //Evitar números negativos
                if (VidaDeadpool < 0)
                {
                    VidaDeadpool = 0;
                }
            }

            //Actualizar el Lbl de Vida de Deadpool (restándole el daño del ataque)
            Lbl_VidaDeadpool.Text = $"Vida Deadpool: {VidaDeadpool}";
            //Mostrar en el ListBox
            ListBox_DatosBattle.Items.Add($"Vida de Deadpool: {VidaDeadpool}");
            ListBox_DatosBattle.Items.Add("");

            //Verificar quién ganó (nuevamente)
            DeterminarGanador();
            //Pausa de 1 segundo
            Thread.Sleep(1000);
            //Actualizar Turnos
            Lbl_TurnoPelea.Text = $"Turno: {Turno}";
        }

        private void timerTurnos_Tick(object sender, EventArgs e)
        {
            timerTurnos.Stop();
        }
    }
}
