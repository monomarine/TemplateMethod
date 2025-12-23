namespace ConsoleApp2;

public class Coctail : Beverage
{
    protected override void Brew()
    {
        Console.WriteLine("Замешивание коктеля (порошок)");
    }

    protected override void AddCondiments()
    {
        Console.WriteLine("Добавление банана");
    }
}