namespace C_1SecondTryHomeWork
{
    using System;

    
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        // расчет скидки
        static double CalculateDiscount(double price, double discountPercent)
        {
            return price - (price * discountPercent / 100);
        }
        Func<double, double, double> discountCalculator = CalculateDiscount;

        // итоговую цену игры за 2000 грн
        double finalPrice = discountCalculator(2000, 35);

        Console.WriteLine($"Цена игры со скидкой: {finalPrice} грн.");
    }

}