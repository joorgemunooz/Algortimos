using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    internal class Fibonacci
    {
        public Fibonacci() { }

        internal void fibo(int n, int a, int b)/*
                                                * n son los numeros que vamos a imprimir
                                                * a es el numero actualque vamos a imprimir
                                                * b es el siguiente numero de la secuencia
                                                */
        {
            //Examen 1 ponemos positivo
            n = Math.Abs(n); //Nos aseguramos que n es positivo

            if (n > 0) //Si n es mas grande que 0 significa que quedan numeros por imprimir
            {
                if (a == 0 && b == 1) //Esto es al principio por lo tanto es la primera llamada
                {
                    Console.Write("[ "); 
                }
                Console.Write(a); //Imprimimos el numero actual

                if (n > 1) //Si no es  el ultimo nunmero
                {
                    Console.Write(", "); //ponemos , y espacio para separar

                }
                else
                {
                    Console.WriteLine("]");//Si es el ultimo pues cerramos el corchete
                }
                    fibo(--n, b, a + b); /*Es la llamada recursiva 
                                          * --n pues va restando 1 a n
                                          * b se convierte en a
                                          * a+b se convierte en el b
                                          */
            }
        }
    }
}
