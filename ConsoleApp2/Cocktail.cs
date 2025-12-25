using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Cocktail : Beverage
    {
        protected override void Brew()
        {
            Console.WriteLine("Смешивание ингредиентов коктейля со льдом");
        }

        protected override void AddCondiments()
        {
            Console.WriteLine("Добавляем фрукты, сироп и украшение");
        }
    }
}
