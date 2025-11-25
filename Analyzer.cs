using System;
using System.Linq;

public static class Analyzer
{
    public static double MaxAbs(double[] arr)
    {
        if (arr is null)
            throw new ArgumentNullException(nameof(arr));

        if (arr.Length == 0)
            throw new ArgumentException("Массив не должен быть пуст.");

        return arr.Max(x => Math.Abs(x));
    }
}
