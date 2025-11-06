using System;

namespace Algoritmos
{
    internal class Polindromas
    {
        public Polindromas() { }

        public  bool CompruebaPolindromas() //Metodo que devuelve un boolean 
        { 
            Console.WriteLine("Dime la primera cadena:"); //Para introducir las cadenas por consola
            string cadena1 = Console.ReadLine();
            Console.WriteLine("Dime la segunda cadena:");
            string cadena2 = Console.ReadLine();

            return Invertir(cadena1) == cadena2; /*Aqui llamamos al otro metodo para que invierta la cadena
                                                  * Si una es igual que la otra invertida pues devuelve true, si no false
                                                  *Esto es una expresion de boolean
                                                  
                                                  */

        }

        // Es un metodo recursivo para invertir la cadena
        public  string Invertir(string cadena)//Que tenga de parametro un string en el que este la cadena
        {
            if (cadena.Length <= 1) //Esto es para decir que si es 1 o 0 pues la cadena ya esta invertida
                return cadena; //Y aqui devolvemos la cadena

            return cadena[cadena.Length - 1].ToString() + Invertir(cadena.Substring(0, cadena.Length - 1));/*Esto devuelve la cadena , el length -1 es para coger el ultimo 
                                                                                                            * caracter de la cadena, Ej en Jorge devuelve e, luego el toString es 
                                                                                                            * para pasar un array a string.
                                                                                                            * Invertir es llamar al metodo recursivamente  y dentro creamos como una subcadena
                                                                                                            * sin el ultimo caracter y asi hasta que compruebe todos
                                                                                                            *
                                                                                                            */
        }

    }
}
