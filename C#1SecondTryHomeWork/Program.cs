namespace C_1SecondTryHomeWork
{
    using System;

    class CoinCollector
    {
        
        private int coins = 0;
        public event Action<int> OnCoinCollected;

        public void CollectCoin()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            coins++;
            Console.WriteLine($"Монетка собрана! (Всего: {coins})");

            OnCoinCollected?.Invoke(coins);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            CoinCollector collector = new CoinCollector();

            collector.OnCoinCollected += totalCoins =>
            {
                if (totalCoins == 5)
                {
                    Console.WriteLine("ДОСТИЖЕНИЕ РАЗБЛОКИРОВАНО: Первая пятерка!");
                }
            };

            for (int i = 0; i < 7; i++)
            {
                collector.CollectCoin();
            }
        }
    }

}