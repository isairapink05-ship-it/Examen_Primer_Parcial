using Examen_Primer_Parcial;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen_Primer_Parcial
{
    public class PacienteUCI
    {
        private int FrecuenciaCardiaca;
        private int PresionSistolica;
        public string EstadoDelPaciente { get; private set; }
        private int CiclosNormales;

        public PacienteUCI() 
        {
            EstadoDelPaciente = "En observacion";
            CiclosNormales = 0;
        }

        public PacienteUCI(int frecuenciaCardiaca, int presionSistolica)
        {
            FrecuenciaCardiaca = frecuenciaCardiaca;
            PresionSistolica = presionSistolica;
            EstadoDelPaciente = "En observacion";
            CiclosNormales = 0;

        }

        public void ActualizarSV(int frecuenciaCardiaca, int presionSistolica)
        {
            FrecuenciaCardiaca = frecuenciaCardiaca;
            PresionSistolica = presionSistolica;

            EvaluarEstadoDelPaciente();
        }

        private void EvaluarEstadoDelPaciente()
        {
            if (FrecuenciaCardiaca > 120 && PresionSistolica < 90)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ALERTA DE SHOCK CARDIOGENICO");
                Console.ResetColor();

                EstadoDelPaciente = "Shock Cardiogenico";
                CiclosNormales = 0;

            }

            else if (FrecuenciaCardiaca < 50 && PresionSistolica > 140)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("ALERTA DE BRADICARDIA HIPERTENSIVA");
                Console.ResetColor();

                EstadoDelPaciente = "Bradicardia Hipertensiva";
                CiclosNormales = 0;
            }

            else
            {
                CiclosNormales++;

                Console.WriteLine($"Ciclos normales consecutivos: {CiclosNormales}");

                if (CiclosNormales >= 4)
                {
                    EstadoDelPaciente = "Estable";
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("Paciente Estable");
                    Console.ResetColor();


                }

            }
        }

        public void MostrarEstadoDelPaciente()
        {
            Console.WriteLine($"Estado del paciente: {EstadoDelPaciente}");
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            PacienteUCI paciente = new PacienteUCI(0, 0);
            string continuar = "si";

            while (continuar.ToUpper() == "SI")
            {
                Console.WriteLine("Ingrese la frecuencia cardiaca del paciente:");
                int frecuenciaCardiaca = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Ingrese la presión sistólica del paciente:");
                int presionSistolica = Convert.ToInt32(Console.ReadLine());

                paciente.ActualizarSV(frecuenciaCardiaca, presionSistolica);
                paciente.MostrarEstadoDelPaciente();

                Console.Write("\nQuiere Nuevos Signos Vitales?: ");
                continuar = Console.ReadLine();

            }
        }

    }

}

