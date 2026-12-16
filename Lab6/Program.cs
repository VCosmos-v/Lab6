using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

internal class Program
{
    public static void Main(string[] args)
    {
        Program menu = new Program();
        menu.RunMenu();
    }

    /// <summary> Выводит главное меню выбора задания. </summary>
    private void PrintMainMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1. Калькулятор");
        Console.WriteLine("2. Расширяющие методы");
        Console.WriteLine("3. Анонимные типы");
        Console.WriteLine("4. Кот и мяуканье");
        Console.WriteLine("5. Дроби");
        Console.WriteLine("0. Выход");
    }

    /// <summary> Запускает главный цикл навигации по заданиям. </summary>
    private void RunMenu()
    {
        Validator validator = new Validator();
        int choice = -1;

        while (choice != 0)
        {
            PrintMainMenu();
            choice = validator.ReadIntInterval("Выберите номер задания (0-5):", 0, 5);

            switch (choice)
            {
                case 1:
                    {
                        RunTask1Menu(validator);
                        break;
                    }
                case 2:
                    {
                        RunTask2Menu(validator);
                        break;
                    }
                case 3:
                    {
                        RunTask3Menu(validator);
                        break;
                    }
                case 4:
                    {
                        RunTask4Menu(validator);
                        break;
                    }
                case 5:
                    {
                        RunTask5Menu(validator);
                        break;
                    }
                case 0:
                    {
                        break;
                    }
            }
        }
    }

    /// <summary> Отображает меню первого задания и запускает выбранную часть. </summary>

    private void RunTask1Menu(Validator validator)
    {
        int subChoice = -1;

        while (subChoice != 0)
        {
            Console.WriteLine();
            Console.WriteLine("1. Базовый делегат MathOperation (сложение, вычитание, умножение)");
            Console.WriteLine("2. Метод Calculate(a, b, op) с передачей делегата");
            Console.WriteLine("0. Назад в главное меню");

            subChoice = validator.ReadIntInterval("Выберите действие (0-3):", 0, 3);

            switch (subChoice)
            {
                case 1:
                    {
                        RunTask1Part1(validator);
                        break;
                    }
                case 2:
                    {
                        RunTask1Part2(validator);
                        break;
                    }
                case 3:
                    {
                        RunTask1Part1(validator);
                        RunTask1Part2(validator);
                        break;
                    }
                case 0:
                    {
                        break;
                    }
            }
        }
    }

    /// <summary> Создаёт делегаты для сложения, вычитания и умножения и вызывает их. </summary>

    private void RunTask1Part1(Validator validator)
    {
        int a = validator.ReadInt("Введите первое целое число:");
        int b = validator.ReadInt("Введите второе целое число:");

        MathOperation addOp = CalculatorTask.Add;
        MathOperation subtractOp = CalculatorTask.Subtract;
        MathOperation multiplyOp = CalculatorTask.Multiply;

        Console.WriteLine($"Сложение ({a} + {b}): {addOp(a, b)}");
        Console.WriteLine($"Вычитание ({a} - {b}): {subtractOp(a, b)}");
        Console.WriteLine($"Умножение ({a} * {b}): {multiplyOp(a, b)}");
    }

    /// <summary> Вызывает метод Calculate с выбранной операцией-делегатом. </summary>

    private void RunTask1Part2(Validator validator)
    {
        int a = validator.ReadInt("Введите первое целое число:");
        int b = validator.ReadInt("Введите второе целое число:");

        Console.WriteLine("Выберите операцию для передачи в Calculate:");
        Console.WriteLine("1. Сложение (+)");
        Console.WriteLine("2. Вычитание (-)");
        Console.WriteLine("3. Умножение (*)");
        int opChoice = validator.ReadIntInterval("Ваш выбор (1-3):", 1, 3);

        MathOperation selectedOp = opChoice switch
        {
            1 => CalculatorTask.Add,
            2 => CalculatorTask.Subtract,
            _ => CalculatorTask.Multiply
        };

        int result = CalculatorTask.Calculate(a, b, selectedOp);
        Console.WriteLine($"Результат вызова Calculate: {result}");
    }

    /// <summary> Отображает меню второго задания и запускает выбранную часть. </summary>

    private void RunTask2Menu(Validator validator)
    {
        int subChoice = -1;

        while (subChoice != 0)
        {
            Console.WriteLine();
            Console.WriteLine("1. Проверка строки на палиндром");
            Console.WriteLine("2. Сумма чётных чисел списка");
            Console.WriteLine("0. Назад в главное меню");

            subChoice = validator.ReadIntInterval("Выберите действие (0-2):", 0, 2);

            switch (subChoice)
            {
                case 1:
                    {
                        RunTask2Part1(validator);
                        break;
                    }
                case 2:
                    {
                        RunTask2Part2(validator);
                        break;
                    }
                case 0:
                    {
                        break;
                    }
            }
        }
    }

    /// <summary> Проверяет введённую строку на палиндром. </summary>

    private void RunTask2Part1(Validator validator)
    {
        string text = validator.ReadNonEmptyString("Введите строку для проверки на палиндром:");
        bool isPalindrome = text.IsPalindrome();
        Console.WriteLine(isPalindrome
            ? $"Строка \"{text}\" является палиндромом."
            : $"Строка \"{text}\" не является палиндромом.");
    }

    /// <summary> Вычисляет сумму чётных чисел в списке. </summary>

    private void RunTask2Part2(Validator validator)
    {
        int count = validator.ReadIntNatural("Сколько чисел добавить в список?");
        List<int> numbers = new List<int>(count);

        for (int i = 0; i < count; i++)
        {
            int item = validator.ReadInt($"Введите число {i + 1} из {count}:");
            numbers.Add(item);
        }

        Console.WriteLine($"Сумма чётных чисел в списке: {numbers.SumEven()}");
    }

    /// <summary> Отображает меню третьего задания и запускает выбранную часть. </summary>

    private void RunTask3Menu(Validator validator)
    {
        int subChoice = -1;

        while (subChoice != 0)
        {
            Console.WriteLine();
            Console.WriteLine("1. Анонимный объект с полями Title и Author из Book");
            Console.WriteLine("2. Массив из 5 анонимных объектов координат { X, Y }");
            Console.WriteLine("0. Назад в главное меню");

            subChoice = validator.ReadIntInterval("Выберите действие (0-2):", 0, 2);

            switch (subChoice)
            {
                case 1:
                    {
                        RunTask3Part1(validator);
                        break;
                    }
                case 2:
                    {
                        RunTask3Part2(validator);
                        break;
                    }
                case 0:
                    {
                        break;
                    }
            }
        }
    }

    /// <summary> Создаёт книгу и формирует анонимный объект с Title и Author. </summary>

    private void RunTask3Part1(Validator validator)
    {
        string title = validator.ReadNonEmptyString("Введите название книги:");
        string author = validator.ReadNonEmptyString("Введите автора книги:");
        int year = validator.ReadInt("Введите год издания:");

        Book book = new Book(title, author, year);
        var summary = new { book.Title, book.Author };

        Console.WriteLine($"Создан анонимный объект = Title: \"{summary.Title}\", Author: \"{summary.Author}\"");
    }

    /// <summary> Генерирует массив из 5 анонимных координат и выводит их. </summary>

    private void RunTask3Part2(Validator validator)
    {
        int maxValue = validator.ReadIntNatural("Введите верхнюю границу случайных координат (0..N):");
        Random random = new Random();

        var points = new[]
        {
            new { X = random.Next(0, maxValue + 1), Y = random.Next(0, maxValue + 1) },
            new { X = random.Next(0, maxValue + 1), Y = random.Next(0, maxValue + 1) },
            new { X = random.Next(0, maxValue + 1), Y = random.Next(0, maxValue + 1) },
            new { X = random.Next(0, maxValue + 1), Y = random.Next(0, maxValue + 1) },
            new { X = random.Next(0, maxValue + 1), Y = random.Next(0, maxValue + 1) }
        };

        Console.WriteLine("Сгенерированные координаты:");
        foreach (var point in points)
        {
            Console.WriteLine($"{{ X = {point.X}, Y = {point.Y} }}");
        }
    }

    /// <summary> Отображает меню четвёртого задания и запускает выбранную часть. </summary>

    private void RunTask4Menu(Validator validator)
    {
        int subChoice = -1;

        while (subChoice != 0)
        {
            Console.WriteLine();
            Console.WriteLine("1. Кот Барсик (строковое представление, 1 мяу и N мяу)");
            Console.WriteLine("2. Интерфейс мяуканья и вызов для разных объектов");
            Console.WriteLine("3. Подсчёт количества мяуканий кота");
            Console.WriteLine("0. Назад в главное меню");

            subChoice = validator.ReadIntInterval("Выберите действие (0-3):", 0, 3);

            switch (subChoice)
            {
                case 1:
                    {
                        RunTask4Part1(validator);
                        break;
                    }
                case 2:
                    {
                        RunTask4Part2();
                        break;
                    }
                case 3:
                    {
                        RunTask4Part3(validator);
                        break;
                    }
                case 0:
                    {
                        break;
                    }
            }
        }
    }

    /// <summary> Демонстрирует кота, мяуканье без параметров и N раз. </summary>

    private void RunTask4Part1(Validator validator)
    {
        Cat barsik = new Cat("Барсик");
        Console.WriteLine(barsik.ToString());
        barsik.Meow();

        int repeatCount = validator.ReadIntInterval("Сколько раз помяукает Барсик подряд (1-10)?", 1, 10);
        barsik.Meow(repeatCount);
    }

    /// <summary> Передаёт нескольких котов и произвольный объект в метод мяуканья. </summary>
    private void RunTask4Part2()
    {
        Cat barsik = new Cat("Барсик");
        Cat murzik = new Cat("Мурзик");
        Toy duck = new Toy("Уточка");

        IMeowable[] creatures = { barsik, murzik, duck };
        Funs.MeowsCare(creatures);
    }

    /// <summary> Подсчитывает, сколько раз мяукал кот за время работы метода. </summary>

    private void RunTask4Part3(Validator validator)
    {
        Cat cat = new Cat("Снежок");
        MeowCounter counter = new MeowCounter(cat);

        int count = validator.ReadIntInterval("Сколько раз нужно помяукать (1-10)?", 1, 10);
        List<IMeowable> list = new List<IMeowable>(count);
        for (int i = 0; i < count; i++)
        {
            list.Add(counter);
        }

        Funs.MeowsCare(list);
        Console.WriteLine($"Кот мяукал {counter.MeowCount} раз");
    }

    /// <summary> Отображает меню пятого задания и запускает выбранную часть. </summary>

    private void RunTask5Menu(Validator validator)
    {
        int subChoice = -1;

        while (subChoice != 0)
        {
            Console.WriteLine();
            Console.WriteLine("1. Дроби, операции (+, -, *, /) и выражение (f1 + f2) / f3 - 5");
            Console.WriteLine("2. Сравнение дробей по состоянию");
            Console.WriteLine("3. Клонирование дроби");
            Console.WriteLine("4. Интерфейс и кэширование вещественного значения");
            Console.WriteLine("0. Назад в главное меню");

            subChoice = validator.ReadIntInterval("Выберите действие (0-4):", 0, 4);

            switch (subChoice)
            {
                case 1:
                    {
                        RunTask5Part1(validator);
                        break;
                    }
                case 2:
                    {
                        RunTask5Part2(validator);
                        break;
                    }
                case 3:
                    {
                        RunTask5Part3(validator);
                        break;
                    }
                case 4:
                    {
                        RunTask5Part4(validator);
                        break;
                    }
                case 0:
                    {
                        break;
                    }
            }
        }
    }

    /// <summary> Демонстрирует создание дробей, арифметические операции и вычисление выражения. </summary>
    private void RunTask5Part1(Validator validator)
    {
        Fraction f1 = ReadFraction(validator, "первой");
        Fraction f2 = ReadFraction(validator, "второй");
        Fraction f3 = ReadFraction(validator, "третьей");

        Console.WriteLine($"Дроби: f1={f1}, f2={f2}, f3={f3}");
        Console.WriteLine($"{f1} + {f2} = {f1 + f2}");
        Console.WriteLine($"{f3} - {f1} = {f3 - f1}");
        Console.WriteLine($"{f1} * {f2} = {f1 * f2}");
        Console.WriteLine($"{f2} / {f3} = {f2 / f3}");
        Console.WriteLine($"{f1} + 2 = {f1 + 2}");
        Console.WriteLine($"{f2} - 1 = {f2 - 1}");
        Console.WriteLine($"{f3} * 2 = {f3 * 2}");
        Console.WriteLine($"{f2} / 2 = {f2 / 2}");

        Fraction expressionResult = (f1 + f2) / f3 - 5;
        Console.WriteLine($"({f1} + {f2}) / {f3} - 5 = {expressionResult}");
    }

    /// <summary> Сравнивает две введённые дроби по состоянию. </summary>

    private void RunTask5Part2(Validator validator)
    {
        Fraction first = ReadFraction(validator, "первой");
        Fraction second = ReadFraction(validator, "второй");

        Console.WriteLine($"Дроби {first} и {second} равны по состоянию: {first.Equals(second)}");
    }

    /// <summary> Создаёт клон введённой дроби и проверяет независимость объектов. </summary>

    private void RunTask5Part3(Validator validator)
    {
        Fraction original = ReadFraction(validator, "исходной");
        Fraction copy = (Fraction)original.Clone();

        Console.WriteLine($"Исходная дробь: {original}");
        Console.WriteLine($"Клонированная дробь: {copy}");
        Console.WriteLine($"Равны по значению: {original.Equals(copy)}");
        Console.WriteLine($"Один и тот же объект в памяти: {ReferenceEquals(original, copy)}");
    }

    /// <summary> Проверяет работу интерфейса и кэширование вещественного значения. </summary>

    private void RunTask5Part4(Validator validator)
    {
        Fraction initial = ReadFraction(validator, "кэшируемой");
        IFractionValue cached = new CachedFraction(initial.Numerator, initial.Denominator);

        Console.WriteLine($"Вещественное значение (первый расчёт): {cached.GetDoubleValue().ToString("G", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Вещественное значение (из кэша): {cached.GetDoubleValue().ToString("G", CultureInfo.InvariantCulture)}");

        int newNumerator = validator.ReadInt("Введите новый числитель для сброса кэша:");
        cached.SetNumerator(newNumerator);
        Console.WriteLine($"Дробь после изменения числителя: {cached}");
        Console.WriteLine($"Новое вещественное значение: {cached.GetDoubleValue().ToString("G", CultureInfo.InvariantCulture)}");
    }

    /// <summary> Считывает корректную дробь с ненулевым знаменателем через валидатор. </summary>

    /// <param name="label">Подпись дроби для приглашения ввода.</param>
    /// <returns>Созданный экземпляр <see cref="Fraction"/>.</returns>
    private Fraction ReadFraction(Validator validator, string label)
    {
        int numerator = validator.ReadInt($"Введите числитель {label} дроби:");
        int denominator = validator.ReadInt($"Введите ненулевой знаменатель {label} дроби:");

        while (denominator == 0)
        {
            Console.WriteLine("Ошибка! Знаменатель не может быть равен нулю.");
            denominator = validator.ReadInt($"Введите ненулевой знаменатель {label} дроби:");
        }

        return new Fraction(numerator, denominator);
    }
}