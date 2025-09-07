using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejemplo1
{
    internal class Program
    {
        static void Main(string[] args)

        {

            //
            //echo "Hola Git" > prueba.txt


            //variables int float bool char
            //double decimal,long short string datetime
            Console.WriteLine("hola    nuevo mundo");
            Console.WriteLine("ingrese un  numero:");
           //int a = (Console.ReadLine());//esto es q en la variable guarda un valor

           int a = int.Parse(Console.ReadLine());//lo casteo a entero
           int b= 10;// esto es un literal o una constante
           int  c = a + b;
            Console.WriteLine("el resultado es   "  + c);//le concateno el resuktado d la variable c
            Console.ReadKey();
        }
    }
}
