using System;

class SearchMethodsDemo
{
    static void Main()
    {
        const int SIZE = 20;
        int[] data = new int[SIZE];
        Random random = new Random();

        // Generate random data
        for (int i = 0; i < SIZE; i++)
        {
            data[i] = random.Next(1, 101);
        }

        Console.WriteLine("Random data list:");
        PrintArray(data);

        Console.Write("\nEnter a number to search: ");
        int target = int.Parse(Console.ReadLine());

        // Linear Search
        int linearComparisons = 0;
        int linearResult = LinearSearch(data, target, ref linearComparisons);

        Console.WriteLine("\nLINEAR SEARCH RESULT");
        if (linearResult != -1)
            Console.WriteLine($"Number found at index {linearResult}");
        else
            Console.WriteLine("Number not found");

        Console.WriteLine($"Comparisons made: {linearComparisons}");

        // Sort array before Binary Search
        BubbleSort(data);

        Console.WriteLine("\nSorted data list (required for Binary Search):");
        PrintArray(data);

        // Binary Search
        int binaryComparisons = 0;
        int binaryResult = BinarySearch(data, target, ref binaryComparisons);

        Console.WriteLine("\nBINARY SEARCH RESULT");
        if (binaryResult != -1)
            Console.WriteLine($"Number found at index {binaryResult}");
        else
            Console.WriteLine("Number not found");

        Console.WriteLine($"Comparisons made: {binaryComparisons}");

        Console.ReadKey();
    }

    // Linear Search Method
    static int LinearSearch(int[] array, int target, ref int comparisons)
    {
        for (int i = 0; i < array.Length; i++)
        {
            comparisons++;
            if (array[i] == target)
                return i;
        }
        return -1;
    }

    // Binary Search Method
    static int BinarySearch(int[] array, int target, ref int comparisons)
    {
        int left = 0;
        int right = array.Length - 1;

        while (left <= right)
        {
            int middle = (left + right) / 2;
            comparisons++;

            if (array[middle] == target)
                return middle;
            else if (array[middle] < target)
                left = middle + 1;
            else
                right = middle - 1;
        }

        return -1;
    }

    // Bubble Sort Method
    static void BubbleSort(int[] array)
    {
        for (int i = 0; i < array.Length - 1; i++)
        {
            for (int j = 0; j < array.Length - i - 1; j++)
            {
                if (array[j] > array[j + 1])
                {
                    int temp = array[j];
                    array[j] = array[j + 1];
                    array[j + 1] = temp;
                }
            }
        }
    }

    // Print Array Method
    static void PrintArray(int[] array)
    {
        foreach (int value in array)
        {
            Console.Write(value + " ");
        }
        Console.WriteLine();
    }
}
