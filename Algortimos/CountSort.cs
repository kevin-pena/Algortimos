using System;

public static class CountSort
{
    private const int RangeSize = 10;
    private static Random _rand = new Random();

    public static int[] DefaultArray() => new int[] { 1, 4, 1, 2, 7, 5, 2 };

    public static int[] GenerateRandomArray()
    {
        int[] arr = new int[10];
        for (int i = 0; i < arr.Length; i++)
            arr[i] = _rand.Next(0, RangeSize);
        return arr;
    }

    public static int[] Sort(int[] arr)
    {
        int[] output = new int[arr.Length];
        int[] count = new int[RangeSize];

        foreach (int num in arr)
            count[num]++;

        for (int i = 1; i < RangeSize; i++)
            count[i] += count[i - 1];

        for (int i = arr.Length - 1; i >= 0; i--)
        {
            output[count[arr[i]] - 1] = arr[i];
            count[arr[i]]--;
        }

        return output;
    }
}
