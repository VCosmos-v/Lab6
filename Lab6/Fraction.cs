using System.Globalization;

public interface IFractionValue
{
    /// <summary> Возвращает вещественное значение дроби. </summary>
    /// <returns>Значение дроби с плавающей точкой двойной точности.</returns>
    double GetDoubleValue();

    /// <summary> Задаёт новый числитель дроби. </summary>
    /// <param name="numerator">Новое значение числителя.</param>
    void SetNumerator(int numerator);

    /// <summary> Задаёт новый знаменатель дроби. </summary>
    /// <param name="denominator">Новое значение знаменателя (не может быть равно нулю).</param>
    void SetDenominator(int denominator);
}

/// <summary> Представляет обыкновенную дробь с гарантированно неотрицательным знаменателем. </summary>
public class Fraction : ICloneable, IFractionValue
{
    private int _numerator;
    private int _denominator;

    /// <summary> Инициализирует новый экземпляр класса <see cref="Fraction"/>. </summary>
    /// <param name="numerator">Числитель дроби.</param>
    /// <param name="denominator">Знаменатель дроби (не может быть равен нулю).</param>
    public Fraction(int numerator, int denominator)
    {
        SetNumeratorAndDenominator(numerator, denominator);
    }

    /// <summary> Получает числитель дроби. </summary>
    public int Numerator => _numerator;

    /// <summary> Получает знаменатель дроби (всегда больше нуля). </summary>
    public int Denominator => _denominator;

    /// <summary> Возвращает строковое представление дроби в формате «числитель/знаменатель». </summary>
    /// <returns>Строка вида <c>числитель/знаменатель</c>.</returns>
    public override string ToString() => $"{_numerator}/{_denominator}";

    /// <summary> Возвращает вещественное значение дроби. </summary>
    /// <returns>Частное числителя и знаменателя в типе <see cref="double"/>.</returns>
    public virtual double GetDoubleValue() => (double)_numerator / _denominator;

    /// <summary> Устанавливает новый числитель дроби с пересчётом сокращения. </summary>
    /// <param name="numerator">Новое значение числителя.</param>
    public virtual void SetNumerator(int numerator)
    {
        SetNumeratorAndDenominator(numerator, _denominator);
    }

    /// <summary> Устанавливает новый знаменатель дроби с нормализацией знака и пересчётом сокращения. </summary>
    /// <param name="denominator">Новое значение знаменателя (не может быть равно нулю).</param>
    public virtual void SetDenominator(int denominator)
    {
        SetNumeratorAndDenominator(_numerator, denominator);
    }

    /// <summary> Создаёт глубокую копию текущей дроби. </summary>
    /// <returns>Новый экземпляр <see cref="Fraction"/> с теми же значениями полей.</returns>
    public object Clone() => new Fraction(_numerator, _denominator);

    /// <summary> Сравнивает текущую дробь с другим объектом по равенству числителя и знаменателя. </summary>
    /// <param name="obj">Объект для сравнения.</param>
    public override bool Equals(object? obj)
    {
        if (obj is not Fraction other)
        {
            return false;
        }

        return _numerator == other._numerator && _denominator == other._denominator;
    }

    /// <summary> Возвращает хэш-код дроби на основе числителя и знаменателя. </summary>
    /// <returns>Целочисленный хэш-код.</returns>
    public override int GetHashCode() => HashCode.Combine(_numerator, _denominator);

    /// <summary> Складывает две дроби, возвращая новую дробь. </summary>
    public static Fraction operator +(Fraction left, Fraction right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        long numerator = (long)left._numerator * right._denominator + (long)right._numerator * left._denominator;
        long denominator = (long)left._denominator * right._denominator;
        return FromLongs(numerator, denominator);
    }

    /// <summary> Складывает дробь и целое число, возвращая новую дробь. </summary>
    public static Fraction operator +(Fraction left, int right) => left + new Fraction(right, 1);

    /// <summary> Складывает целое число и дробь, возвращая новую дробь. </summary>
    public static Fraction operator +(int left, Fraction right) => new Fraction(left, 1) + right;

    /// <summary> Вычитает вторую дробь из первой, возвращая новую дробь. </summary>
    public static Fraction operator -(Fraction left, Fraction right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        long numerator = (long)left._numerator * right._denominator - (long)right._numerator * left._denominator;
        long denominator = (long)left._denominator * right._denominator;
        return FromLongs(numerator, denominator);
    }

    /// <summary> Вычитает целое число из дроби, возвращая новую дробь. </summary>
    public static Fraction operator -(Fraction left, int right) => left - new Fraction(right, 1);

    /// <summary> Вычитает дробь из целого числа, возвращая новую дробь. </summary>
    public static Fraction operator -(int left, Fraction right) => new Fraction(left, 1) - right;

    /// <summary> Умножает две дроби, возвращая новую дробь. </summary>
    public static Fraction operator *(Fraction left, Fraction right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        long numerator = (long)left._numerator * right._numerator;
        long denominator = (long)left._denominator * right._denominator;
        return FromLongs(numerator, denominator);
    }

    /// <summary> Умножает дробь на целое число, возвращая новую дробь. </summary>
    public static Fraction operator *(Fraction left, int right) => left * new Fraction(right, 1);

    /// <summary> Умножает целое число на дробь, возвращая новую дробь. </summary>
    public static Fraction operator *(int left, Fraction right) => new Fraction(left, 1) * right;

    /// <summary> Делит первую дробь на вторую, возвращая новую дробь. </summary>
    public static Fraction operator /(Fraction left, Fraction right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (right._numerator == 0)
        {
            throw new DivideByZeroException("Невозможно выполнить деление на дробь, равную нулю.");
        }

        long numerator = (long)left._numerator * right._denominator;
        long denominator = (long)left._denominator * right._numerator;
        return FromLongs(numerator, denominator);
    }

    /// <summary> Делит дробь на целое число, возвращая новую дробь. </summary>
    public static Fraction operator /(Fraction left, int right)
    {
        if (right == 0)
        {
            throw new DivideByZeroException("Невозможно выполнить деление на ноль.");
        }

        return left / new Fraction(right, 1);
    }

    /// <summary> Делит целое число на дробь, возвращая новую дробь. </summary>
    public static Fraction operator /(int left, Fraction right) => new Fraction(left, 1) / right;

    /// <summary> Проверяет равенство двух дробей. </summary>
    public static bool operator ==(Fraction? left, Fraction? right) => Equals(left, right);

    /// <summary> Проверяет неравенство двух дробей. </summary>
    public static bool operator !=(Fraction? left, Fraction? right) => !Equals(left, right);

    private void SetNumeratorAndDenominator(int numerator, int denominator)
    {
        if (denominator == 0)
        {
            throw new DivideByZeroException("Знаменатель дроби не может быть равен нулю.");
        }

        long num = numerator;
        long den = denominator;

        if (den < 0)
        {
            num = -num;
            den = -den;
        }

        long gcd = ComputeGcd(Math.Abs(num), den);
        _numerator = checked((int)(num / gcd));
        _denominator = checked((int)(den / gcd));
    }

    private static Fraction FromLongs(long numerator, long denominator)
    {
        if (denominator == 0)
        {
            throw new DivideByZeroException("Знаменатель дроби не может быть равен нулю.");
        }

        if (denominator < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }

        long gcd = ComputeGcd(Math.Abs(numerator), denominator);
        return new Fraction(
            checked((int)(numerator / gcd)),
            checked((int)(denominator / gcd)));
    }

    private static long ComputeGcd(long a, long b)
    {
        long temp = 0;
        while (b != 0)
        {
            temp = b;
            b = a % b;
            a = temp;
        }

        return a == 0 ? 1 : a;
    }
}

/// <summary> Дробь кэширующая вычисленное вещественное значение до изменения числителя или знаменателя. </summary>
public class CachedFraction : Fraction
{
    private double? _cachedDoubleValue;

    /// <summary> Инициализирует новый экземпляр кэширующей дроби. </summary>
    /// <param name="numerator">Числитель дроби.</param>
    /// <param name="denominator">Знаменатель дроби (не может быть равен нулю).</param>
    public CachedFraction(int numerator, int denominator)
        : base(numerator, denominator)
    {
    }

    /// <summary> Возвращает кэшированное вещественное значение дроби, вычисляя его при первом обращении или после изменения дроби. </summary>
    /// <returns>Вещественное значение дроби.</returns>
    public override double GetDoubleValue()
    {
        if (!_cachedDoubleValue.HasValue)
        {
            _cachedDoubleValue = base.GetDoubleValue();
        }

        return _cachedDoubleValue.Value;
    }

    /// <summary> Устанавливает новый числитель и сбрасывает кэш вещественного значения. </summary>
    /// <param name="numerator">Новое значение числителя.</param>
    public override void SetNumerator(int numerator)
    {
        base.SetNumerator(numerator);
        _cachedDoubleValue = null;
    }

    /// <summary> Устанавливает новый знаменатель и сбрасывает кэш вещественного значения. </summary>
    /// <param name="denominator">Новое значение знаменателя.</param>
    public override void SetDenominator(int denominator)
    {
        base.SetDenominator(denominator);
        _cachedDoubleValue = null;
    }
}