using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha2
{
    internal class Mesage
    {
        public virtual void Send()
        {
            Console.WriteLine("Сообщение отправлено");
        }
    }

    class Email : Mesage
    {
        public override void Send()
        {
            Console.WriteLine("Email отправлен");
        }
    }

    class SMS : Mesage
    {
        public override void Send()
        {
            Console.WriteLine("SMS отправлено");
        }
    }
}