using System;
using System.Threading;
using System.Collections.Generic;
using System.Linq;

public class CoinPuzzle
{
    private const int TOTAL_COINS = 10;
    private const int HEADS_COUNT = 5;
    private const int TAILS_COUNT = 5;

    public static void Main()
    {
        Console.WriteLine("Загадка с монетами");
        Thread.Sleep(500);
        Console.WriteLine($"На столе {TOTAL_COINS} монет: {HEADS_COUNT} орлом вверх, {TAILS_COUNT} решкой вверх");
        Thread.Sleep(800);
        Console.WriteLine("Вы ослеплены и не можете видеть монеты.");
        Thread.Sleep(700);
        Console.WriteLine();

        // Создаем случайное расположение монет
        bool[] coins = GenerateRandomCoins();
        Console.WriteLine($"Исходное состояние монет: {GetCoinStateDescription(coins)}");

        // Решаем загадку
        SolveCoinPuzzle(coins);
        Thread.Sleep(1000);
    }

    // Генерирует случайное расположение монет
    private static bool[] GenerateRandomCoins()
    {
        Random random = new Random();
        bool[] coins = new bool[TOTAL_COINS];

        // Сначала все монеты решкой вверх (false = решка, true = орел)
        for (int i = 0; i < TOTAL_COINS; i++)
        {
            coins[i] = false;
        }

        // Случайно выбираем 5 монет, которые будут орлом вверх
        List<int> indices = Enumerable.Range(0, TOTAL_COINS).OrderBy(x => random.Next()).Take(HEADS_COUNT).ToList();
        foreach (int index in indices)
        {
            coins[index] = true;
        }

        return coins;
    }

    // Решение загадки
    private static void SolveCoinPuzzle(bool[] coins)
    {
        Console.WriteLine("Шаг 1: Берем любые 5 монет и формируем из них первую кучку");
        Thread.Sleep(500);

        // Берем первые 5 монет как первую кучку
        bool[] firstPile = new bool[5];
        bool[] secondPile = new bool[5];

        Array.Copy(coins, 0, firstPile, 0, 5);
        Array.Copy(coins, 5, secondPile, 0, 5);

        Console.WriteLine($"Первая кучка (монеты 1-5): {GetCoinStateDescription(firstPile)}");
        Console.WriteLine($"Вторая кучка (монеты 6-10): {GetCoinStateDescription(secondPile)}");
        Thread.Sleep(1000);

        int headsInFirstPile = CountHeads(firstPile);
        Console.WriteLine($"В первой кучке {headsInFirstPile} монет орлом вверх");
        Thread.Sleep(5000);

        Console.WriteLine("Шаг 2: Переворачиваем ВСЕ монеты в первой кучке");

        // Переворачиваем все монеты в первой кучке
        for (int i = 0; i < firstPile.Length; i++)
        {
            firstPile[i] = !firstPile[i];
        }

        Console.WriteLine($"Первая кучка после переворота: {GetCoinStateDescription(firstPile)}");
        Console.WriteLine($"Вторая кучка остается без изменений: {GetCoinStateDescription(secondPile)}");
        Thread.Sleep(5000);

        // Проверяем результат
        int headsInFirstPileAfterFlip = CountHeads(firstPile);
        int headsInSecondPile = CountHeads(secondPile);

        Console.WriteLine();
        Console.WriteLine($"РЕЗУЛЬТАТ:");
        Console.WriteLine($"В первой кучке теперь {headsInFirstPileAfterFlip} монет орлом вверх");
        Console.WriteLine($"Во второй кучке {headsInSecondPile} монет орлом вверх");
        Thread.Sleep(5000);

        if (headsInFirstPileAfterFlip == headsInSecondPile)
        {
            Console.WriteLine("УСПЕХ: В обеих кучках одинаковое количество монет орлом вверх!");
        }
        else
        {
            Console.WriteLine("ОШИБКА: Количество монет орлом вверх не совпадает");
        }

        // Объяснение логики
        Console.WriteLine();
        Console.WriteLine("ОБЪЯСНЕНИЕ ЛОГИКИ:");
        Console.WriteLine($"Изначально в первой кучке было {headsInFirstPile} орлов.");
        Console.WriteLine($"Значит, во второй кучке было {HEADS_COUNT - headsInFirstPile} орлов.");
        Console.WriteLine($"После переворота всех монет в первой кучке:");
        Console.WriteLine($"- Орлы ({headsInFirstPile}) стали решками");
        Console.WriteLine($"- Решки ({5 - headsInFirstPile}) стали орлами");
        Console.WriteLine($"Теперь в первой кучке {5 - headsInFirstPile} орлов - столько же, сколько изначально было во второй!");
    }

    // Подсчитывает количество монет орлом вверх
    private static int CountHeads(bool[] coins)
    {
        return coins.Count(coin => coin);
    }

    // Возвращает текстовое описание состояния монет
    private static string GetCoinStateDescription(bool[] coins)
    {
        string result = "";
        foreach (bool coin in coins)
        {
            result += coin ? "О" : "Р";
        }
        return result;
    }
}