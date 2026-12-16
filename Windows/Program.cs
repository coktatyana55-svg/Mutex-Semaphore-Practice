internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var form = new ExerciseForm("Практика — м'ютекси та семафори");

        // Завдання 6. Реалізуйте перше завдання у віконному додатку.
        form.AddExercise("6. Послідовність чисел", ThreadExercises.CountInOrder);

        // Завдання 7. Реалізуйте друге завдання у віконному додатку.
        form.AddExercise("7. Масив і максимум", output =>
        {
            int[] numbers = [5, 12, 3, 18, 7];
            output($"Початковий масив: {string.Join(" ", numbers)}");
            ThreadExercises.ModifyAndFind(numbers, output);
        });

        Application.Run(form);
    }
}
