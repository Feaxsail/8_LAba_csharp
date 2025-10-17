using System;
public class ValueChecker
{
    public void CheckType(object input)
    {
        if (input is ValueType)
        {
            Console.WriteLine($"Значимый тип ({input.GetType().Name})");
        }
        else
        {
            Console.WriteLine($"Ссылочный тип ({input.GetType().Name})");
        }
    }
}
