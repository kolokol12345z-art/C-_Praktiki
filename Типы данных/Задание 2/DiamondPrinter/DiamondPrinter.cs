using System;

/// <summary>
/// Содержит методы для вывода фигур на экран.
/// </summary>
public static class DiamondPrinter
{
    /// <summary>
    /// Выводит на экран ромб из символов X с пустым центром.
    /// </summary>
    /// <param name="size">Длина диагонали ромба (положительное нечетное число).</param>
    public static void PrintDiamond(int size)
    {
        if (size <= 0 || size % 2 == 0)
        {
            Console.WriteLine("N должно быть положительным нечётным числом.");
            return;
        }

        var center = size / 2;

        for (var row = 0; row < size; row++)
        {
            var offset = Math.Abs(center - row);

            for (var column = 0; column < size; column++)
            {
                if (column == offset || column == size - 1 - offset)
                {
                    Console.Write("X");
                }
                else
                {
                    Console.Write(" ");
                }
            }

            Console.WriteLine();
        }
    }
}
