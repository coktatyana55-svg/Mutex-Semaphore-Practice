using System.Text;

Console.OutputEncoding = Encoding.UTF8;

// Завдання 4. Консольний додаток може запускатися лише в одній копії.
// При спробі запустити другу копію покажіть повідомлення і закрийте додаток.
using var instance = new Mutex(false, "MutexSemaphorePractice.Console");
bool acquired;
try
{
    acquired = instance.WaitOne(0);
}
catch (AbandonedMutexException)
{
    acquired = true;
}

if (!acquired)
{
    Console.WriteLine("Практичний додаток уже запущено.");
    return;
}

try
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("1 — Вивести числа у два потоки");
        Console.WriteLine("2 — Змінити масив і вивести максимум у потоках");
        Console.WriteLine("3 — Вивести масив і максимум поза потоками");
        Console.WriteLine("5 — Запустити десять потоків із семафором");
        Console.WriteLine("0 — Вихід");
        Console.Write("Оберіть завдання: ");

        switch (Console.ReadLine())
        {
            case "1":
                ThreadExercises.CountInOrder(Console.WriteLine);
                break;
            case "2":
                ThreadExercises.ModifyAndFind([5, 12, 3, 18, 7], Console.WriteLine);
                break;
            case "3":
                var (numbers, maximum) = ThreadExercises.ModifyAndFind([5, 12, 3, 18, 7]);
                Console.WriteLine(string.Join(" ", numbers));
                Console.WriteLine($"Максимум: {maximum}");
                break;
            case "5":
                ThreadExercises.GenerateRandomSets(Console.WriteLine);
                break;
            case "0":
            case null:
                return;
            default:
                Console.WriteLine("Оберіть один із пунктів меню.");
                break;
        }
    }
}
finally
{
    instance.ReleaseMutex();
}
