using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Instrumment[] band = { new Gitara(), new Drum(), new Instrumment() };
            foreach (var i in band) i.Zvuk();
        }
    }
}