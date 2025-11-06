using System;

namespace Algoritmos
{
    /*
    * Esta clase se utiliza para mostrar al usuario un menú,
    * en ella encontramos los atributos y métodos necesarios para
    * que el usuario utilice la aplicación de forma sencilla.
    */
    internal class Menu
    {
        private int opcion; // Atributo que almacena la opción seleccionada por el usuario
        private int opcMin;
        private int opcMax;

        public Menu()
        {
            opcion = 0;
            opcMin = 0;
            opcMax = 11; //EXAMEN 6 Modifico el maximo para que sea 11 y pueda seleccionar la opcion de piramide
        }

        /*
         * Constructor parametrizado de la clase
         * @param opcMin: argumento que indica la opción mínima que el usuario puede seleccionar.
         * @param opcMax: argumento que indica la opción máxima que el usuario puede seleccionar.
         */
        public Menu(int opcMin, int opcMax)
        {
            opcion = 0;
            this.opcMin = opcMin;
            this.opcMax = opcMax;
        }

        public void mostrarMenu()
        {
            Console.Clear();
            Console.WriteLine("--- MENÚ PRINCIPAL DE MI PROGRAMA ---\n\n");
            Console.WriteLine("1.- Calcula si un número dado es primo o no.");
            Console.WriteLine("2.- Muestra n términos de la serie Fibonacci.");
            Console.WriteLine("3.- Define el tipo de triángulo según sus lados.");
            Console.WriteLine("4.- Crea un array unidimensional a partir de un bidimensional.");
            Console.WriteLine("5.- Elimina espacios en blanco de una cadena");
            Console.WriteLine("6.- Pasa de binario a natural");
            Console.WriteLine("7.- Comprueba si dos cadenas son polindromas");
            Console.WriteLine("8.- Cacula el cambio de la maquina expendedora");
            Console.WriteLine("9.- Mueve el toroide");
            Console.WriteLine("10.- Calcula si un numero es perfecto");
            Console.WriteLine("11.- Ejercicio de la pirámide de estrellas."); //EXAMEN 6 Añado la opcion para que se pueda ejectuar el ejercicio de piramides





            Console.WriteLine("0.- Salir del programa");
        }

        public void pedirOpcion()
        {
            do
            {
                Console.Write("Dime qué opción deseas ejecutar: ");
                this.opcion = LeerDato.leerEntero();
            } while (opcion<opcMin || opcion>opcMax); //He puesto || para que si da un numero fuera del rango le vuelva a pedir la opcion
        }

        public int getOpcion()
        {
            return this.opcion;
        }

    }
}
