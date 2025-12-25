using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Cocteile : Beverage
    {
        protected override void Brew()
        {
            Console.WriteLine("Наливаем ром");
            Console.WriteLine("Мешаем со льдом");
        }

        protected override void AddCondiments()
        {
            Console.WriteLine("Добавляем мяту");
            Console.WriteLine("Добавляем лайм");
        }
    }
}
