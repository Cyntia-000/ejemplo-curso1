using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace funciones
{
    internal class Program
    {
        static void Main(string[] args)
        {

            /// FUNCIONES
            /// texto
            Console.WriteLine(saludar("cyn"));
            Console.ReadKey();

            //tambien dentro del main hago la funcion sumar 
            //sumar(2, 4);
            int b = 10;
            sumar(2,b);// esto hace una copia por valo hay 2 b en dos espacios distintos


            /* si lo quiero pasar por referencia
             * int b=10;
             *int r = sumar(2, ref b ); // q este b equivale a z de la funcion
             */


        }

        static int sumar(int a, int b);//funcion sumar fura del main retorna a + b
        {

        return a + b ;  }

/*
        static int sumar(int a, ref int z);//funcion sumar por referencia
        {

        return a + z;  }*/


static string saludar(string nombre);



    }
} 

/*
// FUNCIONES
///  si quiero guardar
Console.WriteLine(saludar("cyn"));//este resultado t tambien o puedo guardar en una variable

string aloa= saludar("cyn")
Console.WriteLine(aloa);//borro la funcion y le paso a la variable y la variable la paso por paramentro para q la utilize
Console.ReadKey();*/