namespace C_1SecondTryHomeWork
{
    using System;
    using System.Text;

    class Task4
    {
        static void ShowAlert(string text)
        {
            Console.WriteLine(text);
        }

        static void ShowScreamerAlert(string text)
        {
            Console.WriteLine(text.ToUpper() + "!!!");
        }

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Action<string> alert = ShowAlert;
            alert("Спасибо за 100 рублей!");

            alert = ShowScreamerAlert;
            alert("Спасибо за 100 рублей!");

            // Или оба сразу:
            Console.WriteLine("--- Оба алерта сразу ---");
            alert = ShowAlert;
            alert += ShowScreamerAlert;
            alert("Спасибо за 100 рублей!");
        }
    }
}