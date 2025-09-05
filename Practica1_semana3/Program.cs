using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica1_semana3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ENTRADA
            string nombres;
            int edad;
            float estatura;
            int anio;


            //PROCESO
            Console.WriteLine("Ingrese sus nombres: ");
            nombres = Console.ReadLine();
            Console.Beep(800,700);
            Console.WriteLine("Ingrese su edad: ");
            edad =int.Parse(Console.ReadLine());
            Console.Beep(1000, 900);
            Console.WriteLine("Ingrese su estatura: ");
            estatura = float.Parse(Console.ReadLine());
            Console.Beep(1300,1100);
            anio = 2025 -edad;


            //SALIDA
            Console.WriteLine("Bienvenido!!!!");
            Console.WriteLine(nombres +" tu edad es: " + edad + " años");
            Console.WriteLine("y tu año de nacimiento es " +anio);
        }
    }
}
