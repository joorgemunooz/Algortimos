using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    internal class EliminarEspacios

    {
        public EliminarEspacios() { } 
        
        public void EliminarEspacio()
        {//EXAMEN 3 he creado un contador para los espacios y he usado la longuitud de la cadena resultado para saber cuantos caracteres quedan
            Console.WriteLine("Escribe una frase ");
                String cadena = Console.ReadLine();
                String resultado =""; //Creamos la cadena que vamos a devolver
                int espaciosEliminados=0; //Contador de espacios eliminados

            for (int i = 0; i < cadena.Length; i++) //Recorremos entera la cadena
            {
                char a =cadena[i]; //Pasamos a char para comprobar caracter por caracter
                if (a!= ' ') //Si el char no es igual al espacio la añadimos a la cadena si no no se añade
                {
                    resultado += a;

                }
                else //Si  no se suma pues hacemos esto
                {
                    espaciosEliminados++; //Si es un espacio aumentamos el contador
                }

            }
           Console.WriteLine( cadena = resultado);//Imprimos la cadena
           Console.WriteLine("Espacios eliminados: "+ espaciosEliminados);//Imprimimos los espacios eliminados
            Console.WriteLine("En la cadena quedan "+ resultado.Length + " caracteres.");//Imprimimos la longitud de la cadena resultante





        }
    }
}
