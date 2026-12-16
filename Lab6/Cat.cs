public interface IMeowable
{
    /// <summary> ћ€укает </summary>
    void Meow();
}

/// <summary> ѕредставл€ет кота, умеющего м€укать один или несколько раз. </summary>
public class Cat : IMeowable
{
    public string Name { get; }

    /// <summary> »нициализирует новый экземпл€р класса <see cref="Cat"/> с указанным именем. </summary>
    /// <param name="name">»м€ кота.</param>
    public Cat(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("»м€ кота не может быть пустым.", nameof(name));
        }

        Name = name.Trim();
    }

    /// <summary> ¬озвращает строковое представление кота в формате Ђкот: »м€ї. </summary>
    /// <returns>—троковое описание кота.</returns>
    public override string ToString() => $"кот: {Name}";

    /// <summary> ¬ыводит однократное м€уканье кота в консоль. </summary>
    public void Meow()
    {
        Console.WriteLine($"{Name}: м€у!");
    }

    /// <summary> ¬ыводит м€уканье кота указанное количество раз в формате Ђ»м€: м€у-м€у-...-м€у!ї. </summary>
    /// <param name="count"> оличество повторений Ђм€уї (должно быть больше нул€).</param>
    public void Meow(int count)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(count, 0);

        Console.Write($"{Name}: ");
        for (int i = 0; i < count; i++)
        {
            if (i > 0)
            {
                Console.Write('-');
            }

            Console.Write("м€у");
        }

        Console.WriteLine('!');
    }
}

/// <summary> ѕроизвольный класс, реализующий <see cref="IMeowable"/>. </summary>
public class Toy : IMeowable
{
    private readonly string _label;

    /// <summary> »нициализирует новый экземпл€р класса <see cref="Toy"/>. </summary>
    /// <param name="label">Ќазвание объекта.</param>
    public Toy(string label)
    {
        _label = string.IsNullOrWhiteSpace(label) ? "»грушка" : label.Trim();
    }

    public void Meow()
    {
        Console.WriteLine($"{_label}: м€у");
    }
}

/// <summary> ƒекоратор дл€ <see cref="IMeowable"/>, подсчитывающий количество вызовов <see cref="Meow"/> без изменени€ исходного объекта. </summary>
public class MeowCounter : IMeowable
{
    private readonly IMeowable _inner;

    public int MeowCount { get; private set; }

    /// <summary> »нициализирует новый счЄтчик м€уканий дл€ переданного объекта. </summary>
    /// <param name="inner">ќборачиваемый объект, реализующий <see cref="IMeowable"/>.</param>
    public MeowCounter(IMeowable inner)
    {
        ArgumentNullException.ThrowIfNull(inner);
        _inner = inner;
    }

    /// <summary> ¬ызывает <see cref="IMeowable.Meow"/> у внутреннего объекта и увеличивает счЄтчик. </summary>
    public void Meow()
    {
        _inner.Meow();
        MeowCount++;
    }
}

public static class Funs
{
    /// <summary> ¬ызывает метод м€укань€ у каждого объекта из переданной коллекции. </summary>
    /// <param name="meowables">Ќабор объектов, реализующих <see cref="IMeowable"/>.</param>
    public static void MeowsCare(IEnumerable<IMeowable> meowables)
    {
        ArgumentNullException.ThrowIfNull(meowables);

        foreach (IMeowable item in meowables)
        {
            item.Meow();
        }
    }
}