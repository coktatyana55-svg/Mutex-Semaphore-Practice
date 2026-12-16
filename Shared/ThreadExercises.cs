internal static class ThreadExercises
{
    // Практичне завдання 1. Перший потік виводить числа від 0 до 20,
    // другий після нього виводить числа від 10 до 0. Використайте м'ютекс.
    public static void CountInOrder(Action<string> output)
    {
        RunInOrder(
            () => output(string.Join(" ", Enumerable.Range(0, 21))),
            () => output(string.Join(" ", Enumerable.Range(0, 11).Reverse())));
    }

    // Практичні завдання 2 і 3. Один потік збільшує кожен елемент масиву на
    // випадкове число, інший знаходить максимум після зміни всього масиву.
    // У завданні 3 масив і максимум виводяться поза потоковою функцією.
    public static (int[] Numbers, int Maximum) ModifyAndFind(int[] numbers, Action<string>? output = null)
    {
        var maximum = 0;
        RunInOrder(
            () =>
            {
                for (var index = 0; index < numbers.Length; index++)
                    numbers[index] += Random.Shared.Next(1, 21);
                output?.Invoke(string.Join(" ", numbers));
            },
            () =>
            {
                maximum = numbers.Max();
                output?.Invoke($"Максимум: {maximum}");
            });

        return (numbers, maximum);
    }

    // Практичне завдання 5. Десять потоків виводять свій ідентифікатор
    // і набір випадкових чисел. Семафор дозволяє одночасну роботу трьох потоків.
    public static void GenerateRandomSets(Action<string> output)
    {
        using var slots = new Semaphore(3, 3);
        var threads = Enumerable.Range(0, 10).Select(_ => new Thread(() =>
        {
            slots.WaitOne();
            try
            {
                var numbers = Enumerable.Range(0, 8).Select(_ => Random.Shared.Next(1, 101));
                output($"Потік {Environment.CurrentManagedThreadId}: {string.Join(" ", numbers)}");
                Thread.Sleep(100);
            }
            finally
            {
                slots.Release();
            }
        })).ToArray();

        foreach (var thread in threads)
            thread.Start();
        foreach (var thread in threads)
            thread.Join();
    }

    private static void RunInOrder(Action first, Action second)
    {
        using var mutex = new Mutex();
        using var firstFinished = new ManualResetEventSlim();
        Exception? failure = null;

        var firstThread = new Thread(() =>
        {
            mutex.WaitOne();
            try
            {
                first();
            }
            catch (Exception exception)
            {
                failure = exception;
            }
            finally
            {
                mutex.ReleaseMutex();
                firstFinished.Set();
            }
        });

        var secondThread = new Thread(() =>
        {
            firstFinished.Wait();
            mutex.WaitOne();
            try
            {
                if (failure is null)
                    second();
            }
            catch (Exception exception)
            {
                failure = exception;
            }
            finally
            {
                mutex.ReleaseMutex();
            }
        });

        firstThread.Start();
        secondThread.Start();
        firstThread.Join();
        secondThread.Join();
        if (failure is not null)
            throw new InvalidOperationException("Не вдалося завершити вправу.", failure);
    }
}
