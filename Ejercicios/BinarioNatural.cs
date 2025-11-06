using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    internal class BinarioNatural
    {
        public BinarioNatural() { }
        public void  BinarioaDecimal()
        { //Examen 4 He creado la funcion para pasar de binario a decimal y viceversa y tambien por si es negativo he creado una variable booleana
            Console.WriteLine("Introduce un numero");
            String numero =Console.ReadLine();//Leo un String de un numero en binario



            bool esNegativo = numero.StartsWith("-"); //Si empieza por - es negativo 
            if (esNegativo)//SI lo hace pues le quitamos el signo y lo devolvemos positivo para que lo procese bien si no da un numero muy largo al ser -
            {
                numero = numero.Substring(1); // Quitar el signo "-"
            }
            if (EsBinario(numero))//Si el numero es binario 
            {
                int resultadoDecimal = Convert.ToInt32(numero, 2);//Lo pasamos  a decimal
                Console.WriteLine("El numero decimal es " + resultadoDecimal); //Lo imprimimos
            }
            else
            {
                int numeroDecimal = int.Parse(numero);
                string resultadoBinario = Convert.ToString(numeroDecimal, 2); //Lo pasamos a binario
                Console.WriteLine("En binario es " + resultadoBinario);
            }

        }
        private bool EsBinario(string numero)//Funcion para comprobar si es binario
        {
            foreach (char c in numero) //Recorremos cada caracter del string
            {
                if (c != '0' && c != '1') //Si no tiene ni 0 ni 1
                {
                    return false; // Si encuentra algo que no sea 0 o 1, no es binario
                }
            }
            return true; // Solo tiene 0 y 1
        }

    }
}
