namespace C_1SecondTryHomeWork
{
    using System;

    class Program
    {
        static void Main()
        {
            // расчет скидки
            static double CalculateDiscount(double price, double discountPercent)
            {
                return price - (price * discountPercent / 100);
            }
            Func<double, double, double> discountCalculator = CalculateDiscount;

            // 3. Итоговая цена игры за 2000 грн. со скидкой 35%
            double finalPrice = discountCalculator(2000, 35);

            Console.WriteLine($"Цена игры со скидкой: {finalPrice} грн."); // Выведет: 1300
        }
    }

}