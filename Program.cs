class Program
{
    // Кількість випадкових результатів на старті.
    // Для перевірки граничного випадку («Немає даних») встановіть 0.
    const int InitialCount = 10;

    const int MinScore = 0;
    const int MaxScore = 100;

    const string CategoryExcellent = "відмінно";
    const string CategoryGood = "добре";
    const string CategorySatisfactory = "задовільно";
    const string CategoryUnsatisfactory = "незадовільно";

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        // === 1. Дані програми: заповнюються випадковими балами на старті ===
        int[] scores = new int[InitialCount];
        for (int i = 0; i < scores.Length; i++)
        {
            scores[i] = Random.Shared.Next(MinScore, MaxScore + 1); // [0; 100]
        }

        // === 2. Головний цикл меню ===
        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\n=== Статистика результатів тестування ===");
            Console.WriteLine("1. Вихід");
            Console.WriteLine("2. Додати результат");
            Console.WriteLine("3. Показати всі результати");
            Console.WriteLine("4. Показати середній бал");
            Console.WriteLine("5. Показати найвищий і найнижчий бал");
            Console.WriteLine("6. Показати розподіл за категоріями");

            int choice = ReadInt("Ваш вибір: ", 1, 6);

            isRunning = choice switch
            {
                1 => false,
                2 => HandleAdd(ref scores),
                3 => HandleShowAll(scores),
                4 => HandleShowAverage(scores),
                5 => HandleShowMinMax(scores),
                6 => HandleShowDistribution(scores),
                _ => true // недосяжно: ReadInt уже обмежив ввід діапазоном 1-6
            };
        }

        Console.WriteLine("Роботу завершено.");
    }

    // === 3. Обробники пунктів меню (завжди повертають true — цикл триває) ===

    static bool HandleAdd(ref int[] scores)
    {
        AddScore(ref scores);
        return true;
    }

    static bool HandleShowAll(int[] scores)
    {
        if (IsEmpty(scores))
        {
            return true;
        }

        Console.WriteLine("\n--- Усі результати ---");
        for (int i = 0; i < scores.Length; i++)
        {
            Console.WriteLine($"{i + 1,3}. {scores[i],3} ({GetCategory(scores[i])})");
        }

        Console.WriteLine($"Усього результатів: {scores.Length}");
        return true;
    }

    static bool HandleShowAverage(int[] scores)
    {
        if (IsEmpty(scores))
        {
            return true;
        }

        double average = CalculateAverage(scores);
        Console.WriteLine("\n--- Середній бал ---");
        Console.WriteLine($"Середній бал: {average:F2} ({GetCategory(average)})");
        return true;
    }

    static bool HandleShowMinMax(int[] scores)
    {
        if (IsEmpty(scores))
        {
            return true;
        }

        int maxIndex = FindMaxIndex(scores);
        int minIndex = FindMinIndex(scores);

        Console.WriteLine("\n--- Найвищий і найнижчий бал ---");
        Console.WriteLine($"Найвищий бал: {scores[maxIndex]} (індекс у масиві: {maxIndex})");
        Console.WriteLine($"Найнижчий бал: {scores[minIndex]} (індекс у масиві: {minIndex})");
        return true;
    }

    static bool HandleShowDistribution(int[] scores)
    {
        if (IsEmpty(scores))
        {
            return true;
        }

        int excellent = 0;
        int good = 0;
        int satisfactory = 0;
        int unsatisfactory = 0;

        foreach (int score in scores)
        {
            switch (GetCategory(score))
            {
                case CategoryExcellent:
                    excellent++;
                    break;
                case CategoryGood:
                    good++;
                    break;
                case CategorySatisfactory:
                    satisfactory++;
                    break;
                default:
                    unsatisfactory++;
                    break;
            }
        }

        Console.WriteLine("\n--- Розподіл за категоріями ---");
        Console.WriteLine($"{CategoryExcellent,-13} (90+):   {excellent}");
        Console.WriteLine($"{CategoryGood,-13} (75-89): {good}");
        Console.WriteLine($"{CategorySatisfactory,-13} (60-74): {satisfactory}");
        Console.WriteLine($"{CategoryUnsatisfactory,-13} (<60):   {unsatisfactory}");
        Console.WriteLine($"Разом: {scores.Length}");
        return true;
    }

    // === 4. «Робочі» методи ===

    // Перевіряє граничний випадок: порожній масив.
    static bool IsEmpty(int[] scores)
    {
        if (scores.Length == 0)
        {
            Console.WriteLine("Немає даних.");
            return true;
        }

        return false;
    }

    static void AddScore(ref int[] scores)
    {
        int newScore = ReadInt($"Новий бал ({MinScore}-{MaxScore}): ", MinScore, MaxScore);

        Array.Resize(ref scores, scores.Length + 1);
        scores[^1] = newScore;

        Console.WriteLine($"Результат {newScore} додано. Усього результатів: {scores.Length}.");
    }

    static double CalculateAverage(int[] values)
    {
        if (values.Length == 0)
        {
            return 0;
        }

        int sum = 0;
        foreach (int v in values)
        {
            sum += v;
        }

        return (double)sum / values.Length;
    }

    // Повертає індекс першого найвищого елемента (або -1 для порожнього масиву).
    static int FindMaxIndex(int[] values)
    {
        if (values.Length == 0)
        {
            return -1;
        }

        int maxIndex = 0;
        for (int i = 1; i < values.Length; i++)
        {
            if (values[i] > values[maxIndex]) // строге порівняння → залишається перший знайдений
            {
                maxIndex = i;
            }
        }

        return maxIndex;
    }

    // Повертає індекс першого найнижчого елемента (або -1 для порожнього масиву).
    static int FindMinIndex(int[] values)
    {
        if (values.Length == 0)
        {
            return -1;
        }

        int minIndex = 0;
        for (int i = 1; i < values.Length; i++)
        {
            if (values[i] < values[minIndex])
            {
                minIndex = i;
            }
        }

        return minIndex;
    }

    // Приймає double, щоб можна було класифікувати і цілий бал, і середнє значення.
    static string GetCategory(double score) => score switch
    {
        >= 90 => CategoryExcellent,
        >= 75 => CategoryGood,
        >= 60 => CategorySatisfactory,
        _ => CategoryUnsatisfactory,
    };

    static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Некоректне значення. Введіть ціле число від {min} до {max}.");
        }
    }
}