
using System;
class Program
{
    static void Main()
    {
        //Console.Write("Введите n: ");
        //int n = int.Parse(Console.ReadLine());


        double h = 0;


        for (int i = 1; i <= 12; i++)
        {
            Console.Write($"Naselenie : ");
            double a = double.Parse(Console.ReadLine());
            Console.Write($"Plotnost`: ");
            double y = double.Parse(Console.ReadLine());

            h += a / y;
            
        }



        

        Console.WriteLine($"{h:F0}");
    }
}