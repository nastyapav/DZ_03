using System;
using DZ03.Enums;
using DZ03.Structs;
namespace DZ03;
class Program
{
    static void Main()
    {
        Console.WriteLine("Задание 1:\nВведите 10 чисел:");
        int[] numbers = new int[10];
        for (int i = 0; i < 10; i++)
        {
            while (true)
            {
                Console.Write($"Число {i + 1}: ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out int number))
                {
                    numbers[i] = number;
                    break;
                }
                else
                {
                    Console.WriteLine("Ошибка: введите целое число.");
                }
            }
        }
        CheckResult result = CheckIfOrdered(numbers);
        if (result.Status == OrderStatus.Ordered)
        {
            Console.WriteLine("Последовательность упорядочена по возрастанию.");
        }
        else
        {
            Console.WriteLine($"Последовательность НЕ упорядочена. Первое нарушение на позиции: {result.ViolationIndex}");
        }
        Console.WriteLine("\nЗадание 2:");
        Console.Write("Введите номер карты (от 6 до 14): ");
        string input2 = Console.ReadLine();
        try
        {
            if (!int.TryParse(input2, out int cardNumber))
                throw new ArgumentException("Номер карты должен быть целым числом.");
            if (cardNumber < 6 || cardNumber > 14)
                throw new ArgumentOutOfRangeException(nameof(cardNumber), "Номер карты должен быть от 6 до 14.");
            CardResult cardResult = GetCardRank(cardNumber);
            if (cardResult.IsValid)
            {
                Console.WriteLine($"Достоинство карты: {cardResult.RankName}");
            }
            else
            {
                Console.WriteLine("Неизвестное достоинство.");
            }
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        catch (Exception ex)
        {
            Console.WriteLine($"Неизвестная ошибка: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Работа программы завершена.");
        }
        Console.WriteLine("\nЗадание 3:");
        Console.Write("Введите вашу профессию или роль: ");
        string input3 = Console.ReadLine();
        try
        {
            Result drinkResult = GetDrink(input3);
            if (drinkResult.Found)
            {
                Console.WriteLine($"Вы получаете: {drinkResult.Drink}");
            }
            else
            {
                Console.WriteLine("Вы получаете: Beer");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Работа программы завершена.");
        }
        Console.WriteLine("\nЗадание 4:");
        Console.Write("Введите номер дня недели (1-7): ");
        if (int.TryParse(Console.ReadLine(), out int dayNum) && dayNum >= 1 && dayNum <= 7)
        {
            string dayName = dayNum switch
            {
                1 => "понедельник",
                2 => "вторник",
                3 => "среда",
                4 => "четверг",
                5 => "пятница",
                6 => "суббота",
                7 => "воскресенье",
                _ => "ошибка"
            };
            Console.WriteLine($"Это: {dayName}");
        }
        else
        {
            Console.WriteLine("Неверный ввод.");
        }
        Console.WriteLine("\nЗадание 5:");
        string[] toys = { "Hello Kitty", "Barbie doll", "Teddy Bear", "Hello Kitty", "Car", "Barbie doll", "Doll", "Hello Kitty" };
        int bagCount = 0; 
        foreach (string item in toys)
        {
            if (item == "Hello Kitty" || item == "Barbie doll")
            {
                bagCount++;
            }
        }
        Console.WriteLine($"В \"сумке\" оказалось {bagCount} кукол.");
    }
    static CheckResult CheckIfOrdered(int[] arr)
    {
        int violationIndex = 0;
        bool isOrdered = true;
        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] <= arr[i - 1])
            {
                violationIndex = i + 1;
                isOrdered = false;
                break;
            }
        }
        if (!isOrdered)
        {
            return new CheckResult(OrderStatus.NotOrdered, violationIndex);
        }
        return new CheckResult(OrderStatus.Ordered);
    }
    static CardResult GetCardRank(int number)
    {
        string rankName = number switch
        {
            6 => "Шестерка",
            7 => "Семерка",
            8 => "Восьмерка",
            9 => "Девятка",
            10 => "Десятка",
            11 => "Валет",
            12 => "Дама",
            13 => "Король",
            14 => "Туз",
            _ => null
        };
        if (rankName == null)
            return new CardResult("", false);
        return new CardResult(rankName, true);
    }
    static Result GetDrink(string role)
    {
        string drink = role.ToLower() switch
        {
            "jabroni" => "Patron Tequila",
            "school Counselor" => "Anything with Alcohol",
            "programmer" => "Hipster Craft Beer",
            "bike Gang Member" => "Moonshine",
            "politician" => "Your tax dollars",
            "rapper" => "Cristal",
            _ => null
        };
        if (drink == null)
            return new Result("", false);
        return new Result(drink, true);

    }
}