using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using LibDeist;
using Microsoft.Win32;
using Variant_6;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MashtabirIntrfeis
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer _timer; // Описываем таймер
        public MainWindow()
        {
            InitializeComponent();
            Loaded += Window_Loaded; // Подключаем обработчик загрузки окна

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _timer = new DispatcherTimer();
            _timer.Tick += Timer_Tick;
            _timer.Interval = new TimeSpan(0, 0, 0, 1, 0);
            _timer.IsEnabled = true;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            DateTime d = DateTime.Now;// Создание объекта
            Date.Text = $" {DateTime.Now:dd.MM.yyyy}";
            Time.Text = $" {DateTime.Now:HH:mm:ss}";
        }

        private int[,] matrix;

        private void GenerateMatrix_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtRows.Text, out int rows) || rows <= 0)
            {
                MessageBox.Show("Введите корректное число строк (> 0).");
                return;
            }

            if (!int.TryParse(txtCols.Text, out int cols) || cols <= 0)
            {
                MessageBox.Show("Введите корректное число столбцов (> 0).");
                return;
            }

            matrix = LibMas.GenerateRandomMatrix(rows, cols);
            dataGridMatrix.ItemsSource = LibMas.ToDataTable(matrix).DefaultView;

            statusSize.Text = $"Размер: {rows}x{cols}";
            txtResult.Text = "";
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            if (matrix == null)
            {
                MessageBox.Show("Сначала создайте матрицу.");
                return;
            }

            ReadMatrixFromDataGrid();

            int result = Lib_6.FindLastColumn(matrix);

            if (result == 0)
            {
                txtResult.Text = "Столбцов с равным количеством положительных\nи отрицательных элементов не найдено (0)";
            }
            else
            {
                txtResult.Text = $"Номер последнего столбца с равным количеством\nположительных и отрицательных элементов: {result}";
            }
        }

        private void ReadMatrixFromDataGrid()
        {
            if (dataGridMatrix.ItemsSource is DataView dataView)
            {
                int rows = dataView.Count;
                int cols = dataView.Table.Columns.Count;

                matrix = new int[rows, cols];

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        var cellValue = dataView[i][j];
                        if (cellValue != null && int.TryParse(cellValue.ToString(), out int value))
                        {
                            matrix[i, j] = value;
                        }
                    }
                }
            }
        }

        private void ClearResult_Click(object sender, RoutedEventArgs e)
        {
            txtRows.Text = "";
            txtCols.Text = "";
            matrix = null;
            dataGridMatrix.ItemsSource = null;
            txtResult.Text = "";
            statusSize.Text = "Размер: 0x0";
            statusCell.Text = "Ячейка: [0,0]";
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridMatrix.ItemsSource == null)
            {
                MessageBox.Show("Нет данных для сохранения.");
                return;
            }

            ReadMatrixFromDataGrid();

            if (matrix != null)
            {
                LibMas.Save(matrix);
            }
        }

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Все файлы (*.*) | *.* | Текстовые файлы | *.txt";
            open.DefaultExt = ".txt";
            open.FilterIndex = 2;
            open.Title = "Открытие матрицы";

            if (open.ShowDialog() == true)
            {
                try
                {
                    if (LibMas.OpenFile(open.FileName, out int[,] loadedMatrix))
                    
                        matrix = loadedMatrix;
                        txtRows.Text = matrix.GetLength(0).ToString();
                        txtCols.Text = matrix.GetLength(1).ToString();
                        dataGridMatrix.ItemsSource = LibMas.ToDataTable(matrix).DefaultView;

                        statusSize.Text = $"Размер: {matrix.GetLength(0)}x{matrix.GetLength(1)}";
                        txtResult.Text = "";
                    

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке файла: {ex.Message}", "Ошибка");
                }
            }
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Практическая работа №13 - Вариант 6\nПрограмма для работы с матрицами");
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void dataGridMatrix_CurrentCellChanged(object sender, EventArgs e)
        {
            if (dataGridMatrix.CurrentCell != null && dataGridMatrix.CurrentCell.Item != null && dataGridMatrix.CurrentColumn != null)
            {
                try
                {
                    int row = dataGridMatrix.Items.IndexOf(dataGridMatrix.CurrentCell.Item) + 1;
                    int column = dataGridMatrix.CurrentColumn.DisplayIndex + 1;
                    statusCell.Text = $"Ячейка: [{row},{column}]";
                }
                catch
                {
                    statusCell.Text = "Ячейка: ошибка";
                }
            }
        }
        private void AAA_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("AAAA");
        }

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("OK");
        }
    }
}