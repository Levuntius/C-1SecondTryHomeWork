namespace C_1SecondTryHomeWork
{
    internal class Program
    {
        delegate void BotMessage(string message);
        static void Main(string[] args)
        {

            static void SayHello(string name)
            {
                Console.WriteLine($"Привет, {name}");
            }

            static void SayGoodbye(string name)
            {
                Console.WriteLine($"Пока{name} до новых встреч");
            }

            static void Main(string[] args)
            {
                // 3. Создаём переменную делегата и кладём в неё первый метод
                BotMessage bot = SayHello;
                bot("Алексей");          // Выведет: Привет, Алексей

                // Заменяем метод на второй (используем =, а не +=, чтобы именно заменить)
                bot = SayGoodbye;
                bot("Алексей");          // Выведет: Пока, Алексей до новых встреч

                Console.ReadKey();
            }
        }
    }
}