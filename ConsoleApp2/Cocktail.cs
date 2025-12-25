using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class Cocktail : Beverage
    {
        protected override void Brew()
        {
            Console.WriteLine("Смешивание ингредиентов коктейля в шейкере");
        }

        protected override void AddCondiments()
        {
            Console.WriteLine("Добавляем украшение на бокал и соломинку");
        }

        private new void PourInCup()
        {
            Console.WriteLine("Коктейль налит в бокал");
        }
    }
}