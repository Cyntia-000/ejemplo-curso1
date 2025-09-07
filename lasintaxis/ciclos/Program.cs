using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ciclos
{
    internal class Program
    {
        static void Main(string[] args)
        {

            /// ciclos for while do while
            /// // ++ --  += -= *= /=
            int a = 10;
            for (int x = 0; x < 10; x++)
            {

                while(a != 0)
                {

                    Console.WriteLine("hola" + x);
                    a--;
                }
                a = 10;
            }
            //desp deñ for para q muetre y frene console readkey
            Console.ReadKey();
            
            
            // esto da todo hola o
            //hola0
            //la variable arranca en 10 pregunta si es distinto de cero si lo es muestra con la x en cero a soiempre se quedo en cero osea no entra al whil ey entonces hago q a vuelva a ser igual a 10
        }
    }
}
/* la forma de escribir do while
 do
{
} while (true); */