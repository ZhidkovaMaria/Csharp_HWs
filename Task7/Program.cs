using System;
using System.Collections.Generic;

class Program
{
    static List<int> Filter(List<int> numbers, Predicate<int> condition)
    {
        List<int> result = new List<int>();

        foreach (int number in numbers)
        {
            if (condition(number))
            {
                result.Add(number);
            }
        }

        return result;
    }

    static void Main(string[] args)
    {
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        List<int> evenNumbers = Filter(numbers, number => number % 2 == 0);
        List<int> greaterThanFive = Filter(numbers, number => number > 5);

        Console.WriteLine(string.Join(", ", evenNumbers));
        Console.WriteLine(string.Join(", ", greaterThanFive));
    }
}
