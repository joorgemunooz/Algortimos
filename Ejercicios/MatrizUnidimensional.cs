using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    internal class MatrizUnidimensional
        
    {   
        public MatrizUnidimensional() { }   
        
        public void ExtraerMatriz() /*Creo el constructor porque quiero que me devuelva una matriz
                                       unidimensional y llamarla e imprimirla desde Ejecutar
                                        */
        {
            Console.WriteLine("Dime el tamaño de la matriz cuadrada");/*Como es una matriz cuadrada, esto significa que 
                                                                       * tiene el mismo numero de filas que de columnas
                                                                       * pues con solo pedir un valor ya nos sirve para los dos*/
            int n = int.Parse(Console.ReadLine());//Para leer el valor

            int[,] matrizCuadrada = new int[n, n]; //Aqui pongo la , para que se separen los numeros por comas y luego n filas y n columnas

            Random random = new Random(); //Aqui lo que voy a hacer es crear la Matriz con numeros random para no tener que rellenar a mano
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    matrizCuadrada[i, j] = random.Next(1, 99);//Con esto iteras los huecos de la matriz y los rellena con numeros aleatorios del 1 al 100

                }

            }
            //Ahora vamos a mostrar la matriz 
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        Console.Write($"{matrizCuadrada[i, j],4}");//El dolar he visto que es para no tener que concatenar y el 4 es para que todos los elementos cuadren en la matriz

                    }
                    Console.WriteLine();
            }
            //Ahora vamos a pedir que diga en que fila  y luego columna quiere que sea la posicion inicial de la submatriz
            Console.WriteLine("Fila inicial: ");
            int Filainicial = int.Parse(Console.ReadLine());

            Console.WriteLine("Columna inicial: ");
            int ColumnaInicial = int.Parse(Console.ReadLine());

            //Y por ultimo el tamaño que quiere que tenga esa submatriz
            Console.WriteLine("Tamaño submatriz ");
            int tamaño = int.Parse(Console.ReadLine());

            //Tenemos que hacer un control de errores por si mete un rango que no hay
            if (Filainicial < 0 || ColumnaInicial < 0)
            {
                Console.WriteLine("No pueden ser negativos");
               
            }
            if (Filainicial + tamaño > n || ColumnaInicial + tamaño > n)   /*El tamaño nunca va a poder ser mas grande que la matriz,
                                                                          * por ejemplo si empezamos la submatriz en la fila 2 y queremos un tamaño de 4x4 pero la
                                                                          * matriz incial es de 5x5 pues no podriamos porque nos faltaria hueco ya que empezamos desde la segunda fila 
                                                                          * nos haria falta que fuese de 6x6*/
            {


                Console.WriteLine("No te puedes salir de los limites");
               
            }


            int[] SubMatriz = new int[tamaño * tamaño];//Esto es para inicializar la submatriz comn el tamaño que han introducido antes
            int indice = 0; //Creamos un indice luego inicializaremos la matriz con este indice que sera para que nos indique en que posicion del array estamos
            for (int i = Filainicial; i < Filainicial + tamaño; i++)
            {
                for (int j = ColumnaInicial; j < ColumnaInicial + tamaño; j++)
                {
                    SubMatriz[indice] = matrizCuadrada[i, j]; //Para que se introduzcan los valores en la posicion del indice
                    indice++;//Aqui aumentamos el indice porque si no siempre estariamos rellenando el mismo hueco
                    

                }
                

            }
            Console.WriteLine("[" + string.Join(", ", SubMatriz) + "]");//Desde aqui imprimimos la SubMatriz 



        }

        
    }
}


        
    

