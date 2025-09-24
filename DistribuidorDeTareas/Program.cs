using System;
using System.Collections.Generic;

namespace DistribuidorDeTareas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");

            var numerosDisponibles = new List<int> { 1, 2, 3, 4, 5 };

            var personas = new List<string> { "Esteban", "Guido", "Gustavo", "Cimar", "Nelson" };

            Console.WriteLine($"Asignacion de números a personas \n ----------------------");
            for (int i = 0; i < personas.Count; i++)
            {
                var random = new Random();

                int indiceAleatorio = random.Next(0, numerosDisponibles.Count);

                int numeroAsignado = numerosDisponibles[indiceAleatorio];

                switch (numeroAsignado)
                {
                    case 1:
                        Console.WriteLine("Mostrar el ULM");
                        break;
                    case 2:
                        Console.WriteLine("Mostrar la Clase Lector");
                        break;
                    case 3:
                        Console.WriteLine("Mostrar la Clase Libro");
                        break;
                    case 4:
                        Console.WriteLine("Mostrar la Clase Biblioteca");
                        break;
                    case 5:
                        Console.WriteLine("Mostrar el Test y Ejecutar el código");
                        break;
                    default:
                        Console.WriteLine("Número no válido");
                        break;
                }

                Console.WriteLine($"Le toca a {personas[i]}");

                numerosDisponibles.RemoveAt(indiceAleatorio);
            }
        }
    }
}
