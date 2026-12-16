/// <summary> Представляет арифметическую операцию над двумя целыми числами. </summary>
/// <param name="left">Первый операнд.</param>
/// <param name="right">Второй операнд.</param>
/// <returns>Результат вычисления.</returns>
public delegate int MathOperation(int left, int right);

/// <summary> Содержит арифметические операции и метод их выполнения через делегат. </summary>
public static class CalculatorTask
{
    /// <summary> Возвращает сумму двух целых чисел. </summary>
    /// <param name="left">Первое слагаемое.</param>
    /// <param name="right">Второе слагаемое.</param>
    /// <returns>Сумма <paramref name="left"/> и <paramref name="right"/>.</returns>
    public static int Add(int left, int right) => left + right;

    /// <summary> Возвращает разность двух целых чисел. </summary>
    /// <param name="left">Уменьшаемое.</param>
    /// <param name="right">Вычитаемое.</param>
    /// <returns>Разность <paramref name="left"/> и <paramref name="right"/>.</returns>
    public static int Subtract(int left, int right) => left - right;

    /// <summary> Возвращает произведение двух целых чисел. </summary>
    /// <param name="left">Первый множитель.</param>
    /// <param name="right">Второй множитель.</param>
    /// <returns>Произведение <paramref name="left"/> и <paramref name="right"/>.</returns>
    public static int Multiply(int left, int right) => left * right;

    /// <summary> Выполняет переданную математическую операцию над двумя целыми числами. </summary>
    /// <param name="a">Первое число.</param>
    /// <param name="b">Второе число.</param>
    /// <param name="operation">Делегат операции.</param>
    /// <returns>Результат выполнения делегата.</returns>
    public static int Calculate(int a, int b, MathOperation operation)
    {
        return operation(a, b);
    }
}