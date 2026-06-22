using System;
using System.Diagnostics;

namespace lab9_eboy
{
    public class SortContext
    {
        private ISortStrategy _strategy;
        private Action<int[], int, int> _stepCallback;

        // Конструктор
        public SortContext()
        {
            _strategy = null;
            _stepCallback = null;
        }

        public SortContext(ISortStrategy strategy)
        {
            _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
            _stepCallback = null;
        }

        public SortContext(ISortStrategy strategy, Action<int[], int, int> stepCallback)
        {
            _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
            _stepCallback = stepCallback;
        }

        // Установка стратегии
        public void SetStrategy(ISortStrategy strategy)
        {
            _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        }

        // Установка callback для визуализации
        public void SetCallback(Action<int[], int, int> stepCallback)
        {
            _stepCallback = stepCallback;
        }

        // Получение текущей стратегии
        public ISortStrategy GetStrategy()
        {
            return _strategy;
        }

        // Получение имени текущей стратегии
        public string GetCurrentStrategyName()
        {
            return _strategy?.GetName() ?? "Стратегия не выбрана";
        }

        // Получение количества сравнений
        public int GetComparisonCount()
        {
            return _strategy?.GetComparisonCount() ?? 0;
        }

        // Выполнение сортировки с замером времени
        public SortResult ExecuteSort(int[] array)
        {
            if (_strategy == null)
                throw new InvalidOperationException("Стратегия не установлена!");

            if (array == null)
                throw new ArgumentNullException(nameof(array));

            int[] arr = (int[])array.Clone();

            Stopwatch sw = Stopwatch.StartNew();
            int[] sortedArray = _strategy.Algorithm(arr, _stepCallback);
            sw.Stop();

            return new SortResult
            {
                SortedArray = sortedArray,
                Comparisons = _strategy.GetComparisonCount(),
                TimeMs = sw.Elapsed.TotalMilliseconds,
                StrategyName = _strategy.GetName()
            };
        }

        // Асинхронное выполнение сортировки
        public async System.Threading.Tasks.Task<SortResult> ExecuteSortAsync(int[] array)
        {
            return await System.Threading.Tasks.Task.Run(() => ExecuteSort(array));
        }

        // Сравнение двух стратегий на одном массиве
        public ComparisonResult CompareStrategies(int[] array, ISortStrategy strategy1, ISortStrategy strategy2)
        {
            var result1 = ExecuteSortWithStrategy(array, strategy1);
            var result2 = ExecuteSortWithStrategy(array, strategy2);

            return new ComparisonResult
            {
                Strategy1Result = result1,
                Strategy2Result = result2,
                IsFaster = result1.TimeMs < result2.TimeMs,
                FasterStrategy = result1.TimeMs < result2.TimeMs ? strategy1.GetName() : strategy2.GetName()
            };
        }

        // Выполнение сортировки с конкретной стратегией без изменения текущей
        private SortResult ExecuteSortWithStrategy(int[] array, ISortStrategy strategy)
        {
            ISortStrategy previousStrategy = _strategy;
            _strategy = strategy;
            SortResult result = ExecuteSort(array);
            _strategy = previousStrategy;
            return result;
        }
    }

    // Класс для хранения результатов сортировки
    public class SortResult
    {
        public int[] SortedArray { get; set; }
        public int Comparisons { get; set; }
        public double TimeMs { get; set; }
        public string StrategyName { get; set; }

        public override string ToString()
        {
            return $"{StrategyName}: {Comparisons} сравнений, {TimeMs:F2} мс";
        }
    }

    // Класс для хранения результатов сравнения
    public class ComparisonResult
    {
        public SortResult Strategy1Result { get; set; }
        public SortResult Strategy2Result { get; set; }
        public bool IsFaster { get; set; }
        public string FasterStrategy { get; set; }

        public override string ToString()
        {
            return $"Быстрее: {FasterStrategy}\n" +
                   $"{Strategy1Result}\n" +
                   $"{Strategy2Result}";
        }
    }
}