using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class CommonFunction 
{
    public static string getNewId()
    {
        Guid myuuid = Guid.NewGuid();
        return myuuid.ToString();
    }

    public static int FindClosestNumber(int[] numbers, int target)
    {
        int min = 0;
        int max = numbers.Length - 1;
        int closest = 0;

        while (min <= max)
        {
            int mid = (min + max) / 2;

            if (numbers[mid] == target)
            {
                return numbers[mid];
            }
            else if (numbers[mid] > target)
            {
                max = mid - 1;
            }
            else
            {
                min = mid + 1;
            }

            if (Math.Abs(numbers[mid] - target) < Math.Abs(numbers[closest] - target))
            {
                closest = mid;
            }
        }

        return numbers[closest];
    }

    public static int FindIndexClosestNumber(int[] numbers, int target)
    {
        int min = 0;
        int max = numbers.Length - 1;
        int closest = 0;

        while (min <= max)
        {
            int mid = (min + max) / 2;

            if (numbers[mid] == target)
            {
                return numbers[mid];
            }
            else if (numbers[mid] > target)
            {
                max = mid - 1;
            }
            else
            {
                min = mid + 1;
            }

            if (Math.Abs(numbers[mid] - target) < Math.Abs(numbers[closest] - target))
            {
                closest = mid;
            }
        }

        return closest;
    }
}
public static class ListExtensions
{
    // Shuffle the list using Fisher-Yates algorithm
    public static void Shuffle<T>(this List<T> list)
    {
        // Get a random number generator
        System.Random random = new System.Random();
        // Loop from the last element to the second one
        for (int i = list.Count - 1; i > 0; i--)
        {
            // Pick a random index from 0 to i
            int j = random.Next(i + 1);
            // Swap the elements at i and j
            T temp = list[i];
            list[i] = list[j];
            list[j] = temp;
        }
    }
}