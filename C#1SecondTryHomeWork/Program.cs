namespace C_1SecondTryHomeWork
{
    using System;

    // 1. Класс игрока
    class Player
    {
        public int Health {get; set;} = 100;
        public event Action OnPlayerDied;

        // 2. Метод получения урона
        public void TakeDamage(int damage)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Health -= damage;
            Console.WriteLine($"Игрок получил урон! Осталось ХП: {Health}");

            // 3. Если здоровье закончилось, вызываем событие
            if (Health <= 0)
            {
                OnPlayerDied?.Invoke();
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Player hero = new Player();

            // 4. Подписываемся на событие смерти двумя действиями
            hero.OnPlayerDied += () => Console.WriteLine("ИГРА ОКОНЧЕНА! Вы погибли.");
            hero.OnPlayerDied += () => Console.WriteLine("Включается грустная музыка...");

            // 5. Наносим урон три раза по 40
            hero.TakeDamage(40); // Останется 60
            hero.TakeDamage(40); // Останется 20
            hero.TakeDamage(40); // Останется -20 -> сработает событие!
        }
    }

}