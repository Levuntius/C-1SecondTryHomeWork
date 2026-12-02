namespace C_1SecondTryHomeWork
{
    using System;
    using System.Text;

    delegate int MathOperation(int a, int b);

    class Task1
    {
        static int Add(int a, int b) => a + b;
        static int Subtract(int a, int b) => a - b;
        static int Multiply(int a, int b) => a * b;

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            MathOperation op = Add;
            Console.WriteLine($"Сумма: {op(10, 5)}");

            op = Subtract;
            Console.WriteLine($"Разность: {op(10, 5)}");

            op = Multiply;
            Console.WriteLine($"Произведение: {op(10, 5)}");
        }
    }
}