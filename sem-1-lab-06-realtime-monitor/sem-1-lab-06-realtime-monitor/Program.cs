using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;


namespace Sem1Lab06
{
    public class Program
    {
        private const int HistorySize = 20;
        private static int _scale = 1; // 1, 10, 60, 300 секунд на колонку

        // Храним историю (максимум 6000 элементов для масшытаба 5 минут)
        private static List<int> _cpuHistory = new List<int>();
        private static List<int> _ramHistory = new List<int>();
        private static List<int> _tempHistory = new List<int>();

        public static List<int> CpuHistory => _cpuHistory;
        public static List<int> RamHistory => _ramHistory;
        public static List<int> TempHistory => _tempHistory;

        private static bool _exit = false;
        private static readonly object _lock = new object();

        private static void Main()
        {
            var monitor = new ServerMonitor();
            monitor.DataReceived += OnDataReceived;
            monitor.Start();

            Console.WriteLine("Мониторинг запущен.");
            Console.WriteLine("1 - 1 сек/колонку");
            Console.WriteLine("2 - 10 сек/колонку");
            Console.WriteLine("3 - 1 мин/колонку");
            Console.WriteLine("4 - 5 мин/колонку");
            Console.WriteLine("Esc - Выход");

            while (!_exit)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Escape)
                    {
                        _exit = true;
                    }
                    else if (key.Key == ConsoleKey.D1) { _scale = 1; DrawScreen(); }
                    else if (key.Key == ConsoleKey.D2) { _scale = 10; DrawScreen(); }
                    else if (key.Key == ConsoleKey.D3) { _scale = 60; DrawScreen(); }
                    else if (key.Key == ConsoleKey.D4) { _scale = 300; DrawScreen(); }
                }
                Thread.Sleep(50);
            }

            monitor.Stop();
            Console.WriteLine("Мониторинг остановлен.");
        }

        // Метод для загрузки данных из файла (для тестов)
        public static void LoadMeasurements(string path)
        {
            if (!File.Exists(path)) return;
            _cpuHistory.Clear();
            _ramHistory.Clear();
            _tempHistory.Clear();

            string[] lines = File.ReadAllLines(path);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split('|');
                if (parts.Length == 3)
                {
                    _cpuHistory.Add(int.Parse(parts[0]));
                    _ramHistory.Add(int.Parse(parts[1]));
                    _tempHistory.Add(int.Parse(parts[2]));
                }
            }
        }

        private static void OnDataReceived(double cpu, double ram, double temperature)
        {
            lock (_lock)
            {
                _cpuHistory.Add((int)Math.Round(cpu));
                _ramHistory.Add((int)Math.Round(ram));
                _tempHistory.Add((int)Math.Round(temperature));

                // Ограничиваем историю 6000 элементами
                if (_cpuHistory.Count > 6000) _cpuHistory.RemoveAt(0);
                if (_ramHistory.Count > 6000) _ramHistory.RemoveAt(0);
                if (_tempHistory.Count > 6000) _tempHistory.RemoveAt(0);

                DrawScreen();
            }
        }

        private static void DrawScreen()
        {
            Console.Clear();
            Console.WriteLine($"=== Мониторинг сервера (Масштаб: {_scale} сек/колонку) ===");
            Console.WriteLine("1 - 1 сек, 2 - 10 сек, 3 - 1 мин, 4 - 5 мин, Esc - выход");
            Console.WriteLine();

            var cpuValues = GetAggregatedValues(_cpuHistory, _scale);
            var ramValues = GetAggregatedValues(_ramHistory, _scale);
            var tempValues = GetAggregatedValues(_tempHistory, _scale);

            PrintMetric("CPU", cpuValues, "%");
            Console.WriteLine();
            PrintMetric("RAM", ramValues, "%");
            Console.WriteLine();
            PrintMetric("Температура", tempValues, "°C");
        }

        public static List<int> GetAggregatedValues(List<int> history, int scale)
        {
            List<int> result = new List<int>();
            for (int i = 0; i < HistorySize; i++)
            {
                int endIndex = history.Count - 1 - (HistorySize - 1 - i) * scale;
                if (endIndex < 0)
                {
                    result.Add(-1); // нет данных
                    continue;
                }
                int startIndex = Math.Max(0, endIndex - scale + 1);
                int sum = 0;
                int count = 0;
                for (int j = startIndex; j <= endIndex; j++)
                {
                    sum += history[j];
                    count++;
                }
                result.Add(count > 0 ? sum / count : -1);
            }
            return result;
        }

        public static string BuildHorizontalBar(int value, int width)
        {
            if (value < 0) return new string('.', width);
            int filled = (int)Math.Round(value / 100.0 * width);
            if (filled < 0) filled = 0;
            if (filled > width) filled = width;

            return new string('#', filled) + new string('.', width - filled);
        }

        private static void PrintMetric(string name, List<int> values, string unit)
        {
            int current = values[values.Count - 1];
            if (current < 0) current = 0;

            string bar = BuildHorizontalBar(current, HistorySize);
            Console.WriteLine($"{name}: [{bar}] {current}{unit}");

            string hist = "";
            for (int i = 0; i < values.Count; i++)
            {
                int val = values[i];
                if (val < 0)
                {
                    hist += "· ";
                }
                else
                {
                    int tens = val / 10;
                    if (tens > 9) tens = 9;
                    hist += tens + " ";
                }
            }
            Console.WriteLine($"  История: {hist}");
        }
    }
}
