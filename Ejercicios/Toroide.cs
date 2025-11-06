using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    internal class Toroide
    {
        public Toroide() { }
        public int[,] CrearMatriz(int filas, int columnas) //Metodo simple para crear una matriz aleatoria
        {
            int[,] matriz = new int[filas, columnas]; //Con los parametros que hemos recibido asignamos lo que vale las filas y las columnas
            Random random = new Random(); //Constructor para llamar a random
            for (int i = 0; i < filas; i++) //Hacemos un bucle en el que iteramos las filas y las columnas y meter los numeros random
            {
                for (int j = 0; j < columnas; j++)
                {
                    matriz[i, j] = random.Next(1, 100);
                }
            }
            return matriz;//Devolvemos la matriz 


        }
        public void ImprimirMatriz(int[,] matriz) //Metodo que imprime la matriz
        {
            int filas = matriz.GetLength(0);//Esto es para coger el valor de i y de j que son las filas y columnas
            int columnas = matriz.GetLength(1);

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Console.Write($"{matriz[i, j],4}");//El dolar he visto que es para no tener que concatenar y el 4 es para que todos los elementos cuadren en la matriz

                }
                Console.WriteLine();
            }
        }

        

        public  (int nuevaFila, int nuevaColumna) Mover(int[,] matriz, int fila, int columna, string direccion)
            /* Esto es un metodo que sirve para mover, pedimos que nos devuelva la fila y la columna nuevas
             Les pedimos de entrada los parametros de la matriz su fila columna y la direccion que queremos que vaya*/
                                                                                                                      
        {
            int totalFilas = matriz.GetLength(0); //Como antes, esto sirve para coger el valor de i y de j
            int totalColumnas = matriz.GetLength(1);

            switch (direccion.ToLower()) //Pasamos el String que nos han pasado a minusculas para que no haya errores
            {
                case "arriba": //Si nos piden arriba
                    fila = (fila - 1 + totalFilas) % totalFilas;/*Si restamos una fila vamos para arriba
                                                                 luego le sumamos las filas para evitar que sea negativo
                                                                  y con el modulo nos aseguramos que esta en ese rango 
                                                                 */
                    break;
                case "abajo":
                    fila = (fila + 1) % totalFilas;
                    break;
                case "izquierda": //Si queremos ir para derecha o izquierda en vez de hacerlo con filas es con las columnas
                    columna = (columna - 1 + totalColumnas) % totalColumnas;
                    break;
                case "derecha":
                    columna = (columna + 1) % totalColumnas;
                    break;
                default://Si no es niguna de esas pues tiramos la excepcion
                    throw new ArgumentException("Direccion invalida. Usa 'Arriba', 'Abajo', 'Izquierda' o 'Derecha' ");
            }

            return (fila, columna);
        }
        public int[,] MoverMatriz(int[,] matriz, string direccion) //Le decimos q nos va a devolver una matriz y le ponemos esos parametros
        {
            int filas = matriz.GetLength(0);  //Como antes, esto sirve para coger el valor de i y de j
            int columnas = matriz.GetLength(1);
            int[,] nuevaMatriz = new int[filas, columnas]; //Creamos una nueva matriz que es la que vamos a devolver

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                
                    (int nuevaFila, int nuevaColumna) = Mover(matriz, i, j, direccion); /*Con el bucle la hemos recorrido
                                                                                         * y asignamos los valores de los parametros a la nueva matriz*/
                                                                                         
                    nuevaMatriz[nuevaFila, nuevaColumna] = matriz[i, j];
                }
            }

            return nuevaMatriz;//Devolvemos esta matriz y luego desde el main la imprimimos
        }


    }
}