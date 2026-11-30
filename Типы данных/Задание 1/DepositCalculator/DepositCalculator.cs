using System;
using System.Globalization;
using System.Text;

/// <summary>
/// Содержит методы для расчета вкладов.
/// </summary>
public static class DepositCalculator
{
    /// <summary>
    /// Формирует строку с расчетом сложных процентов по годам.
    /// </summary>
    /// <param name="initialDeposit">Начальный вклад (положительное число).</param>
    /// <param name="years">Количество лет (положительное целое число).</param>
    /// <param name="interestRate">Годовая процентная ставка (положительное число).</param>
    /// <returns>Строка с суммой накоплений за каждый год.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Возникает, если любой из параметров не является положительным числом.
    /// </exception>
    public static string CalculateCompoundInterest(
        decimal initialDeposit,
        int years,
        decimal interestRate)
    {
        if (initialDeposit <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(initialDeposit));
        }

        if (years <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(years));
        }

        if (interestRate <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(interestRate));
        }

        var result = new StringBuilder();
        var amount = initialDeposit;

        for (var year = 1; year <= years; year++)
        {
            amount += amount * interestRate / 100;

            var roundedAmount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
            var formattedAmount = roundedAmount.ToString("F2", CultureInfo.InvariantCulture);

            result.AppendLine($"Год {year}: {formattedAmount} руб.");
        }

        return result.ToString().TrimEnd();
    }
}
