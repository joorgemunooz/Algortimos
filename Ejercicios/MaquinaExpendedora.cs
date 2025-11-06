using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    internal class MaquinaExpendedora
    {
        public MaquinaExpendedora() { }
        public void CambioMaquina(double precio, double cantidad)
        {
            if (cantidad < precio) //Si el precio es mayor que la cantidad que introduce salta un error
            {
                Console.WriteLine("Error: No hay suficiente dinero");
                return;

            }
            double cambio = Math.Round(cantidad - precio, 2);//Calcualar el cambio total y redondeamos  2 decimales
            Console.WriteLine($"Cambio total: {cambio} euros\n");

            double[] dinero = //Esto es un array para almacenar dinero desde billetes de 20 hasta monedas de 1 cent
            {
                20,
                10,
                5,
                2,
                1,
                0.5,
                0.2,
                0.1,
                0.05,
                0.02,
                0.01
            };


            for(int i = 0; i < dinero.Length; i++) //Recorremos el dinero 
            {
                double valor = dinero[i]; //valor del dinero actual 

                int cantidadDinero = (int)(cambio / valor);//Esto es para saber cuantos billetes de 10 por ejemplo hay qeu devolver
                cambio=Math.Round(cambio %valor , 2); //El resto de lo que sobre habra que devolverlo tambien asique aqui se guarda
                if (cantidadDinero > 0)
                {
                    if (valor >= 5)
                    {
                        Console.WriteLine($"{cantidadDinero} billete/s de {valor:0.00} ");
                    }
                    else
                    {
                        Console.WriteLine($"{cantidadDinero} monedas/s de {valor:0.0} ");


                    }
                }
            }
        }
    }
}
