    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    internal class Triangulo
    {
        public Triangulo() { } //Creamos un constructor y luego desde la clase ejecuta lo llamamos


        /*Creamos la funcion y que nos devuelva un String
         * con el resultado de cada triangulo*/
        public String Triangulos()
            //Examen 2 Solo he cambiado los nombres de hipotenusa cateto1 y cateto 2        
        {
            //Aqui pido que me digan el valor de los 3 lados
            Console.WriteLine("Introduzca el valor de la hipotenusa");
            float hipotenusa = float.Parse(Console.ReadLine());

            Console.WriteLine("Introduzca el valor del cateto1");
            float cateto1 = float.Parse(Console.ReadLine());

            Console.WriteLine("Introduzca el valor del cateto2");
            float cateto2 = float.Parse(Console.ReadLine());


            /*Esto es un control de errores ya que la A es igual a la hipotenusa 
             * la cual siempre es el lado mas largo si hay algun valor mas grande 
             * que a pues les cambiamos los valores*/

            if (cateto1 > cateto2)
            {
                float ret = hipotenusa; hipotenusa = cateto1; cateto1 = ret;
            }
            if (cateto2 > hipotenusa)
            {
                float ret = hipotenusa; hipotenusa = cateto2; cateto2 = ret;
            }

            /*Aqui hago unas condiciones como me piden y depende de ellas 
             * saldra un texto por pantalla u otro*/

            if (hipotenusa >= cateto1 + cateto2) //Si la hip es mayor o igual a la suma de los otros 2 lados no es un triangulo
            {
                return " No es un triangulo";
            }
            else if( hipotenusa * hipotenusa == cateto1 * cateto1 + cateto2 * cateto2)
            {
                return "Es un triangulo rectangulo";
            }
            else if (hipotenusa * hipotenusa > cateto1 * cateto1 + cateto2 * cateto2)
            {
                return "Es un triangulo obtusangulo";
            }
            else //  que es lo mismo que A*A < B*B + C*C
            {
                return "Es un triangulo acutangulo";
            }


        }

    }
}

