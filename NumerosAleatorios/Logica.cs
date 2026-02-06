using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumerosAleatorios
{
    internal class Logica
    {
        public static int LCG_A_Next(ref int x)
        {
            const int a = 5;
            const int c = 3;
            const int m =16;

            //Con 12 se acerca mas a 5 es 4.5

            x = (a * x + c) % m;
            return x;
        }
        public static long MINSTD_Next(ref long x)
        {
            const long a = 16807;
            const long m = 2147483647;

            x = (a * x) % m;
            return x;
        }
    }
}
