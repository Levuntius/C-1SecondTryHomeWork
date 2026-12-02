namespace C_1SecondTryHomeWork
{
    using System;
    using System.Text;

    delegate void SmartHomeRoutine();

    class Task2
    {
        static void TurnOnLights() => Console.WriteLine("Свет включён");
        static void MakeCoffee() => Console.WriteLine("Кофе сварен");
        static void PlayMusic() => Console.WriteLine("Играет бодрая музыка");

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            SmartHomeRoutine goodMorning = TurnOnLights;
            goodMorning += MakeCoffee;
            goodMorning += PlayMusic;

            Console.WriteLine("--- Будний день ---");
            goodMorning();

            goodMorning -= MakeCoffee;

            Console.WriteLine("--- Выходной день ---");
            goodMorning();
        }
    }
}