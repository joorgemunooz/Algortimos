using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos.Ejercicios
{
    internal class Piramide
    {
        public Piramide() { }

        public void MostrarPiramide()
        {//EXAMEN 5
            Console.WriteLine("Escribe un numero de filas para la piramide");
            int filas = int.Parse(Console.ReadLine());
            for (int i = 1; i <= filas; i++) //Recorremos las filas
            {
                for (int j = 1; j <= filas - i; j++) //Espacios en blanco
                {
                    Console.Write(" "); //Imprimimos los espacios
                }
                for (int k = 1; k <= (2 * i - 1); k++) //Los asteriscos
                {
                    Console.Write("*"); //Imprimimos los asteriscos
                }
                Console.WriteLine(); //Salto de linea al terminar la fila 
            }
        }

    }
}
