using System;
using System.Linq;

public static class RadixSort
{
    private static Random _rand = new Random();

    public static int[] DefaultArray() => new int[] { 170, 45, 75, 90, 802, 24, 2, 66 };

    public static int[] GenerateRandomArray()
    {
        int size = _rand.Next(5, 10);
        int[] arr = new int[size];
        for (int i = 0; i < size; i++)
            arr[i] = _rand.Next(0, 999);
        return arr;
    }

    public static void Sort(int[] arr)
    {
        int max = arr.Max();
        for (int exp = 1; max / exp > 0; exp *= 10)
            CountingSortByDigit(arr, exp);
    }

    private static void CountingSortByDigit(int[] arr, int exp)
    {
        int[] output = new int[arr.Length];
        int[] count = new int[10];

        foreach (int num in arr)
            count[(num / exp) % 10]++;

        for (int i = 1; i < 10; i++)
            count[i] += count[i - 1];

        for (int i = arr.Length - 1; i >= 0; i--)
        {
            int digit = (arr[i] / exp) % 10;
            output[count[digit] - 1] = arr[i];
            count[digit]--;
        }

        output.CopyTo(arr, 0);
    }
}
