    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    internal class LeerDato
    {
        public LeerDato() { }

        public static int leerEntero()
        {
            int n = 0;
            try
            {

                n = Int32.Parse(Console.ReadLine());
            }
            catch (InvalidCastException e)
            {
                n = -1;
                Console.WriteLine("El dato introducido no es entero.");
            }
            catch (FormatException e)
            {
                n = -1;
                Console.WriteLine("El dato introducido no es entero.");
            }
            return n;
        }
    }
}
