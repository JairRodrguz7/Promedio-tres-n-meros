using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promedio_tres_números
{
    class Program
    {
        static void Main(string[] args)
        {
            int n1, n2, n3 ;
            double promedio;

            Console.WriteLine("Ingrese tres números");
            n1 = int.Parse(Console.ReadLine());
            n2 = int.Parse(Console.ReadLine());
            n3 = int.Parse(Console.ReadLine());

             promedio = (n1 + n2 + n3) / 3;
            Console.WriteLine("El resultado de la división es : " +promedio);
        }
    }
}
