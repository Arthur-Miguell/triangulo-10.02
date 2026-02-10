using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace triangulo_aula_10._02
{
    public class triangulo
    {
        public int x { get; set; }
        public int y { get; set; }
        public int z { get; set; }

        public double Perimetro()
        {
            double p = (x+y+z)/2;
            return Math.Sqrt(p*(p-x)*(p-y)*(p-z));
        }
    }
}