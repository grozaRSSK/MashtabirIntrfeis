using System;

namespace LibDeist
{
    public class Lib_6
    {
        /// <summary>
        /// Найти номер последнего столбца с равным количеством положительных и отрицательных элементов
        /// (нулевые элементы не учитываются)
        /// </summary>
        /// <param name="matrix">Целочисленная матрица</param>
        /// <returns>Номер столбца или 0, если таких столбцов нет</returns>
        public static int FindLastColumn(int[,] matrix)
        {
            int lastColumn = 0; // возвращение если не найдёт

            // Пройдём от 1 до n+1
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                int positCount = 0;
                int negatCount = 0;

                // Счёт + и - 
                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    int value = matrix[i, j];
                    if (value > 0)
                    {
                        positCount++;
                    }
                    else if (value < 0)
                    {
                        negatCount++;
                    }
                }

                // Если + и - равны
                if (positCount == negatCount && positCount > 0)
                {
                    lastColumn = j + 1; // Нумерация с 1
                }
            }

            return lastColumn;
        }

    }
}