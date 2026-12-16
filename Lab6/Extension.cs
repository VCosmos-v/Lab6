public static class Extensions
{
    /// <summary> Проверяет, является ли строка палиндромом </summary>
    /// <param name="source">Проверяемая строка.</param>
    /// <returns><see langword="true"/>, если строка читается одинаково слева направо и справа налево; иначе <see langword="false"/>.</returns>
    public static bool IsPalindrome(this string source)
    {

        if (source.Length <= 1)
        {
            return true;
        }

        int leftIndex = 0;
        int rightIndex = source.Length - 1;

        while (leftIndex < rightIndex)
        {
            if (source[leftIndex] != source[rightIndex])
            {
                return false;
            }

            leftIndex++;
            rightIndex--;
        }

        return true;
    }

    /// <summary> Вычисляет сумму всех чётных чисел в списке. </summary>
    /// <param name="numbers">Список целых чисел.</param>
    /// <returns>Сумма чётных элементов списка.</returns>
    public static int SumEven(this List<int> numbers)
    {
        int sum = 0;
        foreach (int number in numbers)
        {
            if (number % 2 == 0)
            {
                sum += number;
            }
        }

        return sum;
    }
}