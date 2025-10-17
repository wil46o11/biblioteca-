using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace biblioteca1
{
    public class calculadora
    {
        public void sumar(int n1, int n2)
        {
            Console.WriteLine("la suma es:"+ (n1+n2) );
        }
        public void restar(int n1, int n2)
        {
            Console.WriteLine("la resta es:" + (n1 - n2));
        }
        public void multiplicar(int n1, int n2, ref int R)
        {
           R = (n1 * n2);
        }
        public void dividir(int n1, int n2, out int R)
        {
            R = (n1 / n2);
        }
    }
}
