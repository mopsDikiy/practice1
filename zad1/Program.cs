using System;
namespace zad2
{
    class zad2
    {
        static void Main()
        {


            Console.WriteLine("Введите x");
            double x = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите y");
            double y = Convert.ToDouble(Console.ReadLine());

            double tg = Math.Tan(x);
            double ctg = 1 / tg;

            double result = Math.Pow(1 - tg, ctg) + Math.Cos(x - y);
            Console.WriteLine("\n Результат вычисления: ");
            Console.WriteLine($"x={x:f1}, y={y:f1}");
            Console.WriteLine($"f(x,y)={result:f2}");
        }
    }
}