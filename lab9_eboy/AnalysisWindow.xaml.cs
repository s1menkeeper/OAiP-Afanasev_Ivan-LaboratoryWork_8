using System;
using System.Collections.Generic;
using System.Windows;

namespace lab9_eboy
{
    public partial class AnalysisWindow : Window
    {
        private SortContext _sortContext;

        public AnalysisWindow()
        {
            InitializeComponent();
            tbAnalysisText.Text = "Нажмите кнопку «Начать анализ» для получения результатов сравнения методов.";
            _sortContext = new SortContext();
        }

        private void btnStartAnalysis_Click(object sender, RoutedEventArgs e)
        {
            var results = new List<AnalysisResult>();

            int[] sizes = { 10, 100, 150 };

            foreach (int size in sizes)
            {
                var res = new AnalysisResult { Size = size };

                // Тестируем битонную сортировку (без визуализации)
                var bitonicStrategy = new BitonicSortStrategy();
                res.BitonicSort = RunTest(bitonicStrategy, size);

                // Тестируем LSD Radix Sort (без визуализации)
                var lsdStrategy = new LSDRadixSortStrategy();
                res.LSDSort = RunTest(lsdStrategy, size);

                results.Add(res);
            }

            dataGrid.ItemsSource = results;
        }

        private string RunTest(ISortStrategy strategy, int size)
        {
            int[] arr = new int[size];
            Random rand = new Random();
            for (int i = 0; i < size; i++)
                arr[i] = rand.Next(-999, 1000);

            var watch = System.Diagnostics.Stopwatch.StartNew();
            int[] result = strategy.Algorithm(arr, null); // null - без визуализации
            watch.Stop();

            return $"C: {strategy.GetComparisonCount()}  В: {watch.Elapsed.TotalMilliseconds:F3} мс";
        }

        private string RunTest(int size)
        {
            int[] arr = new int[size];
            Random rand = new Random();
            for (int i = 0; i < size; i++)
                arr[i] = rand.Next(-999, 1000);

            // Выполняем сортировку через контекст без визуализации
            SortResult result = _sortContext.ExecuteSort(arr);

            return $"C: {result.Comparisons}  В: {result.TimeMs:F3} мс";
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

    public class AnalysisResult
    {
        public int Size { get; set; }
        public string BitonicSort { get; set; }
        public string LSDSort { get; set; }
    }
}