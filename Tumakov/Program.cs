using System;
using Tumakov.Enums;
using Tumakov.Structs;
namespace Tumakov;
class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Задания 4.1-4.2:\nВведите год: ");
            string yearInput = Console.ReadLine();
            if (!int.TryParse(yearInput, out int year))
                throw new ArgumentException("Год должен быть целым числом.");
            Console.Write("Введите номер дня в году (от 1 до 365 или 366 для високосного года): ");
            string dayInput = Console.ReadLine();
            if (!int.TryParse(dayInput, out int dayOfYear))
                throw new ArgumentException("Номер дня должен быть целым числом.");
            bool isLeapYear = IsLeapYear(year);
            int maxDays = isLeapYear ? 366 : 365;
            if (dayOfYear < 1 || dayOfYear > maxDays)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(dayOfYear),
                    $"Число должно быть от 1 до {maxDays} для года {year}."
                );
            }
            DataResult result = ConvertDayOfYearToDate(dayOfYear, isLeapYear);
            Console.WriteLine($"Результат: {result.Day} {result.Month}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
    static bool IsLeapYear(int year)
    {
        if (year % 400 == 0) return true;
        if (year % 100 == 0) return false;
        if (year % 4 == 0) return true;
        return false;
    }
    static DataResult ConvertDayOfYearToDate(int dayOfYear, bool isLeapYear)
    {
        int[] daysInMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
        if (isLeapYear)
            daysInMonth[1] = 29;
        int cumulativeDays = 0;
        Month currentMonth = Month.January;
        for (int i = 0; i < daysInMonth.Length; i++)
        {
            if (dayOfYear <= cumulativeDays + daysInMonth[i])
            {
                currentMonth = (Month)(i + 1);
                int dayOfMonth = dayOfYear - cumulativeDays;
                return new DataResult(currentMonth, dayOfMonth);
            }
            cumulativeDays += daysInMonth[i];
        }
        throw new InvalidOperationException("Не удалось определить дату.");
    }
}
