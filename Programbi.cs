using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using biblioteca1;

namespace wil43
{
    internal class Program
    {
        static void Main(string[] args)
        {
            calculadora c = new calculadora();
            Console.WriteLine("ingrese N1°:");
            int numero1 = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese N2°:");
            int numero2 = int.Parse(Console.ReadLine());
            int resultado = 0;

            c.sumar(numero1,numero2);
            c.restar(numero1,numero2);
            c.multiplicar(numero1,numero2, ref resultado);
            c.dividir(numero1,numero2, out resultado);   

        }
    }
}
