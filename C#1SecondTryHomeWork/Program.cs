namespace C_1SecondTryHomeWork
{
    using System;

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        
        

            DownloadGame("Cyberpunk 2077", () => Console.WriteLine("Создаем ярлык на рабочем столе и запускаем игру!");
            
        }
        static void DownloadGame(string gameName, Action onComplete)
        {
            Console.WriteLine($"Загрузка {gameName} началась...");
            Console.WriteLine("Загрузка завершена!");


            onComplete?.Invoke();
        }
    }

}