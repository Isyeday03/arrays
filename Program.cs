using System;

namespace GestionEstudiantes
{
    // Definición de la clase Estudiante
    class Estudiante
    {
        public int ID { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Direccion { get; set; }
        
        public string[] Telefonos { get; set; }
        private const int TelefonosCount = 3;

        public Estudiante()
        {
            Telefonos = new string[TelefonosCount];
        }

        public void MostrarInformacion()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════╗");
            Console.WriteLine("║     INFORMACIÓN DEL ESTUDIANTE             ║");
            Console.WriteLine("╚════════════════════════════════════════════╝");
            Console.WriteLine($"ID:        {ID}");
            Console.WriteLine($"Nombres:   {Nombres}");
            Console.WriteLine($"Apellidos: {Apellidos}");
            Console.WriteLine($"Dirección: {Direccion}");
            Console.WriteLine("\nNúmeros de Teléfono:");
            
            for (int i = 0; i < Telefonos.Length; i++)
            {
                var tel = string.IsNullOrWhiteSpace(Telefonos[i]) ? "—" : Telefonos[i];
                Console.WriteLine($"  Teléfono {i + 1}: {tel}");
            }
            Console.WriteLine("════════════════════════════════════════════\n");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                
                Console.WriteLine("╔════════════════════════════════════════════╗");
                Console.WriteLine("║  SISTEMA DE REGISTRO DE ESTUDIANTES        ║");
                Console.WriteLine("╚════════════════════════════════════════════╝\n");

                Estudiante estudiante = new Estudiante();

                estudiante.ID = ReadInt("Ingrese el ID del estudiante: ");

                estudiante.Nombres = ReadNonEmptyString("Ingrese los nombres: ");
                estudiante.Apellidos = ReadNonEmptyString("Ingrese los apellidos: ");
                estudiante.Direccion = ReadNonEmptyString("Ingrese la dirección: ");

                Console.WriteLine("\nIngrese los números de teléfono:");
                for (int i = 0; i < estudiante.Telefonos.Length; i++)
                {
                    estudiante.Telefonos[i] = ReadPhone($"Teléfono {i + 1}: ");
                }

                estudiante.MostrarInformacion();

                Console.WriteLine("═══════════════════════════════════════════");
                Console.WriteLine("EJEMPLO DE MATRIZ (ARRAY BIDIMENSIONAL)");
                Console.WriteLine("═══════════════════════════════════════════\n");

                string[,] horarioClases = new string[2, 3]
                {
                    { "Matemáticas", "Física", "Química" },
                    { "08:00-10:00", "10:00-12:00", "13:00-15:00" }
                };

                Console.WriteLine("Horario de Clases:");
                Console.WriteLine($"Materia:  {horarioClases[0, 0]} | {horarioClases[0, 1]} | {horarioClases[0, 2]}");
                Console.WriteLine($"Horario:  {horarioClases[1, 0]} | {horarioClases[1, 1]} | {horarioClases[1, 2]}");

                Console.WriteLine("\nPresione Enter para salir...");
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocurrió un error inesperado: {ex.Message}");
                Console.WriteLine("Presione Enter para salir...");
                Console.ReadLine();
            }
        }

        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine() ?? string.Empty;
                if (int.TryParse(input.Trim(), out int value))
                {
                    return value;
                }
                Console.WriteLine("Entrada inválida. Por favor ingrese un número entero.");
            }
        }

        static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }
                Console.WriteLine("Entrada vacía. Por favor ingrese un valor.");
            }
        }

        static string ReadPhone(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine() ?? string.Empty;
                input = input.Trim();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input;
                }
                Console.WriteLine("Número inválido. Ingrese un teléfono no vacío.");
            }
        }
    }
}
