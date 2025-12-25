using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class Сocktail : Beverage
    {
        protected override void Brew()
        {
            Console.WriteLine("добавляются сиропы");
        }

        protected override void AddCondiments()
        {
            Console.WriteLine("добавлены украшения и трубочка");
        }
    }
}
