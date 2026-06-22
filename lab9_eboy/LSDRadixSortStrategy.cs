using lab9_eboy;
using System;
using System.Collections.Generic;

public class LSDRadixSortStrategy : ISortStrategy
{
    private int comparisonCount = 0;
    private Action<int[], int, int> _stepCallback;

    public string GetName() => "Поразрядная сортировка LSD (по убыванию)";

    public int GetComparisonCount()
    {
        return comparisonCount;
    }

    public int[] Algorithm(int[] array, Action<int[], int, int> stepCallback)
    {
        _stepCallback = stepCallback;
        comparisonCount = 0;

        int[] arr = (int[])array.Clone();

        if (arr.Length == 0) return arr;

        // Показываем начальное состояние
        _stepCallback?.Invoke(arr, -1, -1);

        // Находим максимальное по модулю число для определения количества разрядов
        int maxAbs = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            int absVal = Math.Abs(arr[i]);
            if (absVal > maxAbs) maxAbs = absVal;
        }

        int maxDigits = maxAbs == 0 ? 1 : maxAbs.ToString().Length;

        // Сортируем по разрядам (для корректной работы с отрицательными числами)
        for (int digitPos = 0; digitPos < maxDigits; digitPos++)
        {
            CountingSortByDigit(arr, digitPos);
            _stepCallback?.Invoke(arr, -1, -1);
        }

        // Преобразуем в сортировку по убыванию
        Array.Reverse(arr);
        _stepCallback?.Invoke(arr, -1, -1);

        return arr;
    }

    private void CountingSortByDigit(int[] arr, int digitPos)
    {
        int[] output = new int[arr.Length];
        int[] count = new int[19]; // для цифр -9..0..9

        // Инициализация
        for (int i = 0; i < 19; i++) count[i] = 0;

        // Подсчет количества каждой цифры
        for (int i = 0; i < arr.Length; i++)
        {
            int digit = GetDigit(arr[i], digitPos);
            int index = digit + 9; // смещение для отрицательных цифр (-9 -> 0, 0 -> 9, 9 -> 18)
            count[index]++;
            comparisonCount++;
        }

        // Преобразование в позиции
        for (int i = 1; i < 19; i++)
            count[i] += count[i - 1];

        // Построение выходного массива (стабильная сортировка)
        for (int i = arr.Length - 1; i >= 0; i--)
        {
            int digit = GetDigit(arr[i], digitPos);
            int index = digit + 9;
            output[count[index] - 1] = arr[i];
            count[index]--;
            // Показываем перестановку
            _stepCallback?.Invoke(output, i, count[index]);
        }

        // Копируем обратно
        Array.Copy(output, arr, arr.Length);
    }

    private int GetDigit(int number, int pos)
    {
        int absNum = Math.Abs(number);
        int digit = (absNum / (int)Math.Pow(10, pos)) % 10;
        return number < 0 ? -digit : digit;
    }
}