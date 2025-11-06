using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    internal class NumeroPerfecto
    {
        public NumeroPerfecto() { }
        public  bool EsPerfecto(int n)
        //Examen 1 convertimos a positivo y comprobamos si es perfecto

        {
            n = Math.Abs(n);//Convertimos a positivo.
            if (n <=1) //Si es igual o menor que 1 no puede ser
                return false;

            int sumaDiv = 0; //Como un contador con la suma de los divisores
            for (int i = 1; i<n; i++) //Bucle para que recorra desde 1 hasta n los numeros
            {
                if (n% i == 0) sumaDiv+=i; //Esto  es que si el modulo de el numero principal entre i es 0 que se sume el valor de i que es el divisor

            }
            return sumaDiv == n; //Aqui es una expresion boolean que si sumaDiv ==n se cumple devuelve true y si no pues false

            
        }
    }
}
