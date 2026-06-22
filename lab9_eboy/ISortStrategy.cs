using System;

namespace lab9_eboy
{
    public interface ISortStrategy
    {
        string GetName();
        int GetComparisonCount();
        int[] Algorithm(int[] array, Action<int[], int, int> stepCallback);
    }
}