using Algoritmos.Ejercicios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    internal class Ejecuta
    {
        private Menu miMenu;
        private Primo primo;
        private Fibonacci fibo;
        private Triangulo triangulo;
        private MatrizUnidimensional matriz;
        private EliminarEspacios eliminar;
        private BinarioNatural binario;
        private Polindromas polandro;
        private MaquinaExpendedora maquina;
        private NumeroPerfecto numeroPerf;
        private Toroide toroide;
        private Piramide piramide; //EXAMEN 5 Añado este clase
        public Ejecuta()
        { 
            miMenu = new Menu();
            primo = new Primo();
            fibo = new Fibonacci();
            triangulo = new Triangulo();
            matriz= new MatrizUnidimensional();
            eliminar = new EliminarEspacios();
            binario = new BinarioNatural();
            polandro= new Polindromas();
            maquina = new MaquinaExpendedora();
            numeroPerf= new NumeroPerfecto();
            toroide = new Toroide();
            piramide = new Piramide(); //EXAMEN 5 Inicializo el objeto


        }

        public void run ()
        {
            
            int n;
            do
            {
                miMenu.mostrarMenu();
                miMenu.pedirOpcion();
                switch (miMenu.getOpcion())
                {
                    case 0:
                        Console.WriteLine("Muchas gracias por venir. Hasta pronto");
                        break;
                    case 1:
                        //EXAMEN 1  he pasado el double y luego lo trunco a entero y positivo
                        Console.WriteLine("Introduce un numero:");
                        double numeroDecimal1  = double.Parse(Console.ReadLine());  // Asumiendo que existe este método
                        n = (int)Math.Truncate(Math.Abs(numeroDecimal1)); // Truncar y convertir a positivo

                        Console.WriteLine($"Número procesado: {n}"); //Vemos que numero
                        if (primo.esPrimo(n))
                            Console.WriteLine("El número dado es primo.");
                        else
                            Console.WriteLine("El número dado NO es primo.");
                        break;
                    case 2:
                        //EXAMEN 1 Lo mismo que en el anterior lo trunco a entero y positivo
                        Console.WriteLine("Introduce un numero:");
                         double numeroDecimal2 = double.Parse(Console.ReadLine());// Pasamos el double
                        n = (int)Math.Truncate(Math.Abs(numeroDecimal2));//Lo truncamos a entero   y positivo

                        Console.WriteLine($"Número procesado: {n}");
                        fibo.fibo(n, 0, 1);
                        break;
                    case 3:
                        //Examen 2
                        //Aqui hago muestro lo que nos devuelve el String que esta atado a una condicion
                        Console.WriteLine(triangulo.Triangulos());
                        break;
                        case 4:
                        matriz.ExtraerMatriz();//Desde aqui llamamos al metodo de la clase.
                        
                        break;
                        case 5:
                        //Examen 3 
                        eliminar.EliminarEspacio();//Aqui hacemos lo mismo que en el anterior, llamamos al metodo de la clase


                        break;
                        case 6:
                        //Examen 4
                        binario.BinarioaDecimal();//Creamos un objeto y llamamos a la funcion


                        break;
                        case 7:
                        bool resultado = polandro.CompruebaPolindromas(); //Esto es para que guarde en resultado lo que nos haya devuelto ComprueaPolindromas

                        if (resultado)//Si resultado es true pues devuelve esto
                        {
                            Console.WriteLine("Las cadenas son palindromas.");
                        }
                        else//Si es false pues es esto
                        {
                            Console.WriteLine("Las cadenas no son palindromas.");
                        }
                      
                        break;
                        case 8:
                        Console.Write("Dime el precio del producto: "); //Para introducir por consola tanto el precio como la cantidad introducida
                        double precio = double.Parse(Console.ReadLine());

                        Console.Write("Dime la cantidad que has introducido : ");
                        double cantidad = double.Parse(Console.ReadLine());

                        maquina.CambioMaquina(precio, cantidad); //Asi llamamos al metodo con los 2 parametros que nos piden
                        break;
                        case 9:
                        Console.Write("Introduce el numero de filas: ");
                        int filas = int.Parse(Console.ReadLine());

                        Console.Write("Introduce el numero de columnas: ");
                        int columnas = int.Parse(Console.ReadLine());

                        int[,] matrizz = toroide.CrearMatriz(filas, columnas);//Creamos y luego imprimimos la matriz
                        toroide.ImprimirMatriz(matrizz);

                        Console.WriteLine("Hacia que direccion quieres moverlo");
                        String direccion = Console.ReadLine();

                        int[,] matrizMovida = toroide.MoverMatriz(matrizz, direccion);//Movemos la matriz
                        toroide.ImprimirMatriz(matrizMovida);//Imprimimos la matriz ya movida

                        break;

                        
                        case 10:
                        //Examen 1 he pasado el double y luego lo trunco a entero y positivo

                        Console.Write("Introduce un numero: ");
                         double numeroDecimal = double.Parse(Console.ReadLine()); //Leemos numero decimal
                        int numero = (int)Math.Truncate(Math.Abs(numeroDecimal));//Lo truncamos a entero y positivo
                        Console.WriteLine($"Número procesado: {numero}");

                        if (numeroPerf.EsPerfecto(numero)) //Llamamos al metodo para ver si es perfecto
                        {
                            Console.WriteLine("Es perfecto");
                        }
                        else
                        {
                            Console.WriteLine("No es perfecto");
                        }
                        break;
                        case 11:
                        //  Examen 5 
                        piramide.MostrarPiramide(); //Mostramos la piramide
                        break;


                }
                Console.WriteLine("\nPulse INTRO para continuar.");
                Console.ReadLine();
            } while (miMenu.getOpcion()!=0);
            
        }
    }
}
