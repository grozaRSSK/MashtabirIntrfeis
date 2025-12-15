using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Variant_6
{
    static class LibMas
    {
        /// <summary>
        /// Преобразует двумерный массив в таблицу для отображения на экране
        /// </summary>
        /// <typeparam name="T">Тип данных в массиве</typeparam>
        /// <param name="matrix">Двумерный массив</param>
        /// <returns>Таблица данных</returns>
        public static DataTable ToDataTable<T>(this T[,] matrix)
        {
            var res = new DataTable();
            for (int i = 0; i < matrix.GetLength(1); i++)
            {
                res.Columns.Add("col" + (i + 1), typeof(T));
            }

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                var row = res.NewRow();

                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    row[j] = matrix[i, j];
                }

                res.Rows.Add(row);
            }

            return res;
        }


        /// <summary>
        /// Создаёт матрицу со случайными числами
        /// </summary>
        /// <param name="rows">Количество строк</param>
        /// <param name="cols">Количество столбцов</param>
        /// <returns>Матрица со случайными числами</returns>
        public static int[,] GenerateRandomMatrix(int rows, int cols)
        {
            int[,] matrix = new int[rows, cols];
            Random rnd = new Random();

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = rnd.Next(-50, 50);
                }
            }
            return matrix;
        }


        /// <summary>
        /// Сохраняет матрицу в файл
        /// </summary>
        /// <param name="matrix">Матрица для сохранения</param>
        /// <returns>Всегда возвращает 0</returns>
        public static int Save(int[,] matrix)
        {
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Все файлы (*.*) | *.* |  Текстовые файлы  | *.txt"; //фильтр форматов файлов
            save.DefaultExt = ".txt";//стандартный фильтр
            save.FilterIndex = 2;//изначальный фильтр
            save.Title = "Сохранение таблиц";
            if (save.ShowDialog() == true)
            {
                StreamWriter write = new StreamWriter(save.FileName); //открываем выбранный файл
                if (matrix != null)
                {
                    write.WriteLine(matrix.GetLength(0)); //записываем кол-во строк
                    write.WriteLine(matrix.GetLength(1)); //записываем кол-во столбцов
                    for (int i = 0; i < matrix.GetLength(0); i++)
                    {
                        for (int j = 0; j < matrix.GetLength(1); j++)
                        {
                            write.WriteLine(matrix[i, j]); //записываем матрицу в файл
                        }
                    }
                }
                else
                {
                    write.WriteLine(0);
                }
                write.Close();
            }
            return 0;
        }



        /// <summary>
        /// Читает матрицу из файла
        /// </summary>
        /// <param name="filePath">Путь к файлу</param>
        /// <param name="matrix">Сюда будет записана прочитанная матрица</param>
        /// <returns>True если успешно, False если ошибка</returns>
        public static bool OpenFile(string filePath, out int[,] matrix)
        {
            matrix = null;// Выходной  null
            try
            {
                using var read = new StreamReader(filePath);
                // Считаем  строк
                if (!int.TryParse(read.ReadLine(), out int rows) || rows <= 0)
                    return false;

                // Считаем столбцов
                if (!int.TryParse(read.ReadLine(), out int columns) || columns <= 0)
                    return false;

                matrix = new int[rows, columns];// Создание матр

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        if (!int.TryParse(read.ReadLine(), out int value))// Если не удалось преобразовать  false
                            return false;

                        matrix[i, j] = value;
                    }
                }
                return true;// Если  успешно  true
            }
            catch
            {
                return false;// При любой ошибке  false
            }
        }

    }
}


