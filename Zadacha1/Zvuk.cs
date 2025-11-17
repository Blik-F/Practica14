using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha1
{
        public class Instrumment
        {
            public virtual void Zvuk ()
            {
                Console.WriteLine("Играет музыка...");
            }
        }
        public class Gitara : Instrumment
        {
            public override void Zvuk()
            {
                Console.WriteLine("Брень-брень");
            }
        }
        public class Drum : Instrumment
        {
            public override void Zvuk()
            {
                Console.WriteLine("Бум-бум");
            }
        }

    }
}
