namespace C_1SecondTryHomeWork
{
    using System;

    class Program
    {
        static void Main()
        {
            Action<string> printWithFire = text => Console.WriteLine($"{text}");

            Func<int, int> square = x => x * x;

            printWithFire("C# — это мощь");

            int number = 6;
            int result = square(number);
            Console.WriteLine($"Квадрат числа {number} равен {result}");
        }
    }

}