public class Validator
{

    public int ReadInt(string prompt)
    {
        Console.WriteLine(prompt);
        string? input = Console.ReadLine();
        int value = 0;

        while (!int.TryParse(input, out value))
        {
            Console.WriteLine("Ошибка! Введите корректное целое число.");
            Console.WriteLine(prompt);
            input = Console.ReadLine();
        }

        return value;
    }

    public int ReadIntInterval(string prompt, int min, int max)
    {
        Console.WriteLine(prompt);
        string? input = Console.ReadLine();
        int value = 0;

        while (!int.TryParse(input, out value) || value < min || value > max)
        {
            Console.WriteLine($"Ошибка! Введите целое число от {min} до {max}.");
            Console.WriteLine(prompt);
            input = Console.ReadLine();
        }

        return value;
    }

    public int ReadIntNatural(string prompt)
    {
        Console.WriteLine(prompt);
        string? input = Console.ReadLine();
        int value = 0;

        while (!int.TryParse(input, out value) || value < 0)
        {
            Console.WriteLine("Ошибка! Введите целое число не меньше 0.");
            Console.WriteLine(prompt);
            input = Console.ReadLine();
        }

        return value;
    }

    public string ReadNonEmptyString(string prompt)
    {
        Console.WriteLine(prompt);
        string? input = Console.ReadLine()?.Trim();

        while (string.IsNullOrEmpty(input))
        {
            Console.WriteLine("Ошибка! Строка не должна быть пустой.");
            Console.WriteLine(prompt);
            input = Console.ReadLine()?.Trim();
        }

        return input;
    }

    public int? ReadOptionalInt(string prompt)
    {
        Console.WriteLine(prompt);
        string? input = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(input))
        {
            return null;
        }

        int value = 0;
        while (!int.TryParse(input, out value))
        {
            Console.WriteLine("Ошибка!");
            Console.WriteLine(prompt);
            input = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input))
            {
                return null;
            }
        }

        return value;
    }
}