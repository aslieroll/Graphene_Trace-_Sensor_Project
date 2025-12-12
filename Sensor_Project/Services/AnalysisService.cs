using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json; // Built-in JSON library
using Newtonsoft.Json;

namespace Sensor_Project.Services
{
    public static class AnalysisService
    {
        // 32x32 = 1024 cell assumption
        private const int MatrixSize = 32;

        public static (double ppi, double contactArea, string json) AnalyzeFrame(List<int> values)
        {
            // 1. Convert the data to a matrix
            int[,] matrix = new int[MatrixSize, MatrixSize];
            int activePixels = 0;
            int totalPixels = MatrixSize * MatrixSize;

            for (int i = 0; i < totalPixels; i++)
            {
                int val = (i < values.Count) ? values[i] : 0;
                int row = i / MatrixSize;
                int col = i % MatrixSize;
                matrix[row, col] = val;

                if (val > 0) activePixels++;
            }

            // 2. Calculate Contact Area
            double contactArea = (double)activePixels / totalPixels * 100;

            // 3. Peak Pressure Index (PPI) - Using the 10-pixel rule
            // We will find adjacent areas using the ‘Flood Fill’ algorithm.
            double ppi = CalculatePPIWithFilter(matrix);

            // 4. JSON Format (for the database)
            string json = JsonConvert.SerializeObject(values);

            return (ppi, contactArea, json);
        }

        private static int CalculatePPIWithFilter(int[,] matrix)
        {
            bool[,] visited = new bool[MatrixSize, MatrixSize];
            int maxPressure = 0;

            for (int r = 0; r < MatrixSize; r++)
            {
                for (int c = 0; c < MatrixSize; c++)
                {
                    if (matrix[r, c] > 0 && !visited[r, c])
                    {
                        // We have found a new region; let us measure its size and maximum value.
                        var region = ExploreRegion(matrix, visited, r, c);

                        // RULE: If it is smaller than 10 pixels, include it in the PPI calculation.
                        if (region.PixelCount >= 10)
                        {
                            if (region.MaxVal > maxPressure)
                                maxPressure = region.MaxVal;
                        }
                    }
                }
            }
            return maxPressure;
        }

        // Recursive Region Search
        private static (int PixelCount, int MaxVal) ExploreRegion(int[,] matrix, bool[,] visited, int r, int c)
        {
            if (r < 0 || c < 0 || r >= MatrixSize || c >= MatrixSize || visited[r, c] || matrix[r, c] == 0)
                return (0, 0);

            visited[r, c] = true;
            int count = 1;
            int max = matrix[r, c];

            // Look in 4 directions (Right, Left, Down, Up)
            var d1 = ExploreRegion(matrix, visited, r + 1, c);
            var d2 = ExploreRegion(matrix, visited, r - 1, c);
            var d3 = ExploreRegion(matrix, visited, r, c + 1);
            var d4 = ExploreRegion(matrix, visited, r, c - 1);

            count += d1.PixelCount + d2.PixelCount + d3.PixelCount + d4.PixelCount;
            max = Math.Max(max, Math.Max(d1.MaxVal, Math.Max(d2.MaxVal, Math.Max(d3.MaxVal, d4.MaxVal))));

            return (count, max);
        }
    }
}