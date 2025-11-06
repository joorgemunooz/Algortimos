using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    internal class Primo
    {

        public Primo() { }

        public bool esPrimo(int n) //Pasamos el parametro que sera el numero que diremo si es primo o no
        {
            //Examen 1 ponemos en poositivo y truncamos
            n = Math.Abs(n);//Nos aseguramos que el numero es positivo 

            double x = Math.Truncate(Math.Sqrt(n));//Esto es para truncarlo a  un numero entero, hay que poner la coma no punto 
            while (x > 1) //Mientras x sea mas pequeño que 1 se ejecuta el codigo

            {
                if (n % x == 0) /*Si el modulo del numero introducido entre x que empieza siendo n y va restandose 
                                 * hasta que es 0, si este modulo es 0 es porque no es primo ya que si hay algun numero
                                 * que le pueda dividir y de resto de o no es primo
                    */
                    return false;//Entonces aqui devolvemos false porque no es primo
                x--; //Decrementamos su valor por cada vez que el "bucle itere"
            }
            return true;//Devolvemos true que significa que si es primo
        }
    }
}
