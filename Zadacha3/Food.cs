using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha3
{
    internal class Food
    {
        public virtual void Eat()
        {
            Console.WriteLine("Кушатц");
        }
    }

    class Pizza : Food
    {
        public override void Eat()
        {
            Console.WriteLine("Едим пиццу");
        }
    }

    class Burger : Food
    {
        public override void Eat()
        {
            Console.WriteLine("Мы что идём есть бургеры !? ");
        }
    }
}