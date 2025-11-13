using System;

class Program
{
    static void Main(string[] args)
    {
        // ---------- Task 1: Sum from 1 to N using for loop ----------
        Console.Write("Enter a number (N): ");
        int N = Convert.ToInt32(Console.ReadLine());
        int sum = 0;

        for (int i = 1; i <= N; i++)
        {
            sum += i;
        }

        Console.WriteLine("Sum from 1 to " + N + " is: " + sum);
        Console.WriteLine("------------------------------------");

        // ---------- Task 2: Print 1 to 20 using while loop ----------
        int num = 1;
        Console.WriteLine("Numbers from 1 to 20 (skip multiples of 4, stop at 15):");

        while (num <= 20)
        {
            if (num % 4 == 0)
            {
                num++;
                continue; // Skip multiples of 4
            }

            if (num == 15)
            {
                Console.WriteLine("Reached 15 — stopping loop.");
                break; // Stop when number is 15
            }

            Console.WriteLine(num);
            num++;
        }

        Console.WriteLine("------------------------------------");

        // ---------- Task 3: Sum of all elements in an array using foreach ----------
        int[] numbers = { 2, 4, 6, 8, 10 };
        int total = 0;

        foreach (int value in numbers)
        {
            total += value;
        }

        Console.WriteLine("Sum of array elements: " + total);
    }
}
