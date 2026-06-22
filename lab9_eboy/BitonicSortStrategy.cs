using lab9_eboy;
using System;

public class BitonicSortStrategy : ISortStrategy
{
    private int comparisonCount = 0;
    private Action<int[], int, int> _stepCallback;

    public string GetName() => "Битонная сортировка (по убыванию)";

    public int GetComparisonCount()
    {
        return comparisonCount;
    }

    public int[] Algorithm(int[] array, Action<int[], int, int> stepCallback)
    {
        _stepCallback = stepCallback;
        comparisonCount = 0;

        int[] arr = (int[])array.Clone();
        int n = arr.Length;

        int paddedSize = 1;
        while (paddedSize < n) paddedSize <<= 1;

        int[] padded = new int[paddedSize];
        Array.Copy(arr, padded, n);
        for (int i = n; i < paddedSize; i++) padded[i] = int.MinValue;

        // Показываем начальное состояние
        _stepCallback?.Invoke(padded, -1, -1);

        BitonicSort(padded, 0, paddedSize, true);

        Array.Copy(padded, arr, n);

        // Показываем финальный результат
        _stepCallback?.Invoke(arr, -1, -1);

        return arr;
    }

    private void BitonicSort(int[] a, int low, int cnt, bool descending)
    {
        if (cnt <= 1) return;

        int k = cnt / 2;
        BitonicSort(a, low, k, !descending);
        BitonicSort(a, low + k, k, descending);
        BitonicMerge(a, low, cnt, descending);
    }

    private void BitonicMerge(int[] a, int low, int cnt, bool descending)
    {
        if (cnt <= 1) return;

        int k = cnt / 2;

        for (int i = low; i < low + k; i++)
        {
            comparisonCount++;
            bool needSwap = descending ? (a[i] < a[i + k]) : (a[i] > a[i + k]);

            if (needSwap)
            {
                int temp = a[i];
                a[i] = a[i + k];
                a[i + k] = temp;
                // Показываем каждый обмен
                _stepCallback?.Invoke(a, i, i + k);
            }
        }

        BitonicMerge(a, low, k, descending);
        BitonicMerge(a, low + k, k, descending);
    }
}