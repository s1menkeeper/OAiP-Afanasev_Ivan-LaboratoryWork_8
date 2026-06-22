using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace lab9_eboy
{
    public partial class MainWindow : Window
    {
        private int[] currentArray = null;
        private SortContext _sortContext;

        public MainWindow()
        {
            InitializeComponent();
            tbResult.Text = "Исходный массив:";
            sliderCount.ValueChanged += SliderCount_ValueChanged;
            tbCount.Text = ((int)sliderCount.Value).ToString();

            // Инициализация контекста
            _sortContext = new SortContext();

            // Установка стратегии по умолчанию
            _sortContext.SetStrategy(new BitonicSortStrategy());

            // Установка callback для визуализации
            _sortContext.SetCallback(UpdateDisplay);
        }

        private void SliderCount_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (tbCount != null)
                tbCount.Text = ((int)sliderCount.Value).ToString();
        }

        private void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(tbCount.Text, out int count) || count < 1)
            {
                MessageBox.Show("Введите корректное количество элементов!", "Ошибка");
                return;
            }

            Random rand = new Random();
            currentArray = new int[count];
            for (int i = 0; i < count; i++)
                currentArray[i] = rand.Next(-999, 1000);

            tbResult.Text = "Исходный массив:\n" + string.Join(" ", currentArray);
        }

        private void btnLoadFromFile_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog { Filter = "Текстовые файлы (*.txt)|*.txt" };
            if (dlg.ShowDialog() == true)
            {
                try
                {
                    string text = File.ReadAllText(dlg.FileName);
                    currentArray = text.Split(new[] { ' ', ',', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                                       .Select(int.Parse)
                                       .ToArray();

                    tbResult.Text = "Исходный массив:\n" + string.Join(" ", currentArray);
                }
                catch
                {
                    MessageBox.Show("Ошибка чтения файла");
                }
            }
        }

        private async void btnStartSort_Click(object sender, RoutedEventArgs e)
        {
            if (currentArray == null || currentArray.Length == 0)
            {
                MessageBox.Show("Сначала сгенерируйте или загрузите массив!", "Ошибка");
                return;
            }

            btnStartSort.IsEnabled = false;
            btnGenerate.IsEnabled = false;
            btnLoadFromFile.IsEnabled = false;

            int[] originalArray = (int[])currentArray.Clone();

            // --- ИСПРАВЛЕНО: через if вместо тернарника ---
            ISortStrategy strategy;
            if (rbBitonic.IsChecked == true)
                strategy = new BitonicSortStrategy();
            else
                strategy = new LSDRadixSortStrategy();

            // --- ИСХОДНЫЙ МАССИВ ---
            tbResult.Text = "";
            AddStepToDisplay("ИСХОДНЫЙ МАССИВ:");
            AddStepToDisplay(string.Join("  ", originalArray));
            AddStepToDisplay("");

            tbComparisons.Text = "Сравнений: 0";
            tbSwaps.Text = "Перестановок: 0";
            tbTime.Text = "Сортировка...";

            // --- СОРТИРОВКА ---
            int[] result = null;

            await Task.Run(() =>
            {
                result = strategy.Algorithm(currentArray, (arr, i, j) =>
                {
                    Dispatcher.Invoke(() =>
                    {
                        string line = "";
                        for (int k = 0; k < arr.Length; k++)
                        {
                            if (k == i || k == j)
                                line += $"[{arr[k]}] ";
                            else
                                line += $"{arr[k]} ";
                        }
                        AddStepToDisplay(line);
                        tbComparisons.Text = $"Сравнений: {strategy.GetComparisonCount()}";
                    });
                    System.Threading.Thread.Sleep(200);
                });
            });

            // --- ОТСОРТИРОВАННЫЙ МАССИВ ---
            currentArray = result;
            AddStepToDisplay("");
            AddStepToDisplay("ОТСОРТИРОВАННЫЙ МАССИВ:");
            AddStepToDisplay(string.Join("  ", currentArray));
            tbComparisons.Text = $"Сравнений: {strategy.GetComparisonCount()}";
            tbTime.Text = "Сортировка завершена!";

            btnStartSort.IsEnabled = true;
            btnGenerate.IsEnabled = true;
            btnLoadFromFile.IsEnabled = true;
        }

        private void AddStepToDisplay(string text)
        {
            tbResult.Text += text + "\n";
        }
        private void UpdateDisplay(int[] array, int index1, int index2)
        {
            // Этот метод вызывается из callback во время сортировки
            Dispatcher.Invoke(() =>
            {
                string display = "Процесс сортировки:\n";
                for (int i = 0; i < array.Length; i++)
                {
                    if (i == index1 || i == index2)
                        display += $"[{array[i]}] ";
                    else
                        display += $"{array[i]} ";
                }
                tbResult.Text = display;

                // Принудительное обновление UI
                Dispatcher.Invoke(DispatcherPriority.Render, new Action(() => { }));
                System.Threading.Thread.Sleep(10); // Небольшая задержка для визуализации
            });
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            currentArray = null;
            tbResult.Text = "Исходный массив:";
            tbComparisons.Text = "Количество сравнений: 0";
            tbSwaps.Text = "Количество перестановок: 0";
            tbTime.Text = "Время сортировки: 0 мс";
            
        }

        private void btnSaveToFile_Click(object sender, RoutedEventArgs e)
        {
            if (currentArray == null) return;

            var dlg = new Microsoft.Win32.SaveFileDialog { Filter = "Текстовые файлы (*.txt)|*.txt" };
            if (dlg.ShowDialog() == true)
            {
                string content = $"Стратегия: {_sortContext.GetCurrentStrategyName()}\n" +
                                $"Количество сравнений: {_sortContext.GetComparisonCount()}\n" +
                                $"{tbResult.Text}";
                File.WriteAllText(dlg.FileName, content);
                MessageBox.Show("Сохранено!");
            }
        }

        private void btnAnalysis_Click(object sender, RoutedEventArgs e)
        {
            AnalysisWindow analysis = new AnalysisWindow();
            analysis.ShowDialog();
        }

        // Дополнительная кнопка для сравнения стратегий
        private void btnCompare_Click(object sender, RoutedEventArgs e)
        {
            if (currentArray == null || currentArray.Length == 0)
            {
                MessageBox.Show("Сначала сгенерируйте или загрузите массив!", "Ошибка");
                return;
            }

            var bitonic = new BitonicSortStrategy();
            var lsd = new LSDRadixSortStrategy();

            var comparison = _sortContext.CompareStrategies(currentArray, bitonic, lsd);

            MessageBox.Show(comparison.ToString(), "Результат сравнения");
        }
    }
}