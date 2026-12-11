using System;
using System.Collections.Generic;
using System.IO;

namespace Sem1Lab11
{
    public class ItemStack
    {
        public string ItemName { get; }
        public int Count { get; }

        public ItemStack(string itemName, int count)
        {
            if (string.IsNullOrWhiteSpace(itemName))
                throw new ArgumentException("Название предмета не может быть пустым.");
            if (count <= 0)
                throw new ArgumentException("Количество предметов должно быть больше нуля.");

            ItemName = itemName;
            Count = count;
        }

        // Оператор объединения (сложение)
        public static ItemStack operator +(ItemStack a, ItemStack b)
        {
            if (a == null || b == null) throw new ArgumentNullException();
            if (a.ItemName != b.ItemName)
                throw new InvalidOperationException("Нельзя объединить разные предметы.");

            return new ItemStack(a.ItemName, a.Count + b.Count);
        }

        // Оператор уменьшения (вычитание)
        public static ItemStack operator -(ItemStack a, int amount)
        {
            if (a == null) throw new ArgumentNullException();
            if (amount <= 0) throw new ArgumentException("Количество должно быть больше нуля.");
            if (amount >= a.Count)
                throw new InvalidOperationException("Нельзя забрать столько предметов (стопка станет пустой или отрицательной).");

            return new ItemStack(a.ItemName, a.Count - amount);
        }

        // Операторы сравнения
        public static bool operator ==(ItemStack a, ItemStack b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.ItemName == b.ItemName && a.Count == b.Count;
        }

        public static bool operator !=(ItemStack a, ItemStack b)
        {
            return !(a == b);
        }

        // Переопределение Equals и GetHashCode (требуется при перегрузке == и !=)
        public override bool Equals(object obj)
        {
            return obj is ItemStack stack && this == stack;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ItemName, Count);
        }

        public override string ToString()
        {
            return $"{ItemName} x{Count}";
        }

        // --- Дополнительное задание ---

        // Разделение на несколько частей
        public List<ItemStack> Split(int parts)
        {
            if (parts <= 0) throw new ArgumentException("Количество частей должно быть больше нуля.");

            List<ItemStack> result = new List<ItemStack>();
            int baseAmount = Count / parts;
            int remainder = Count % parts;

            if (baseAmount == 0) throw new InvalidOperationException("Недостаточно предметов для разделения на столько частей.");

            for (int i = 0; i < parts; i++)
            {
                int amount = baseAmount + (i == 0 ? remainder : 0);
                result.Add(new ItemStack(ItemName, amount));
            }
            return result;
        }

        // Метод с переполнением
        public static List<ItemStack> SplitWithOverflow(ItemStack a, ItemStack b, int maxSize)
        {
            if (a.ItemName != b.ItemName) throw new InvalidOperationException("Разные предметы.");

            int total = a.Count + b.Count;
            List<ItemStack> result = new List<ItemStack>();

            while (total > 0)
            {
                int take = Math.Min(total, maxSize);
                result.Add(new ItemStack(a.ItemName, take));
                total -= take;
            }
            return result;
        }
    }

    public class Program
    {
        private static List<ItemStack> _stacks = new List<ItemStack>();

        private static void Main()
        {
            LoadStacks("stacks.txt");

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n1 - Создать стопку");
                Console.WriteLine("2 - Объединить стопки");
                Console.WriteLine("3 - Разделить стопку");
                Console.WriteLine("4 - Сравнить стопки");
                Console.WriteLine("5 - Показать все стопки");
                Console.WriteLine("6 - Объединить с переполнением (доп)");
                Console.WriteLine("0 - Выход");
                Console.Write("> ");

                string choice = Console.ReadLine();
                try
                {
                    switch (choice)
                    {
                        case "1":
                            CreateStack();
                            break;
                        case "2":
                            MergeStacks();
                            break;
                        case "3":
                            SplitStack();
                            break;
                        case "4":
                            CompareStacks();
                            break;
                        case "5":
                            PrintStacks();
                            break;
                        case "6":
                            MergeWithOverflow();
                            break;
                        case "0":
                            running = false;
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

        private static void LoadStacks(string path)
        {
            if (!File.Exists(path)) return;
            string[] lines = File.ReadAllLines(path);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split('|');
                if (parts.Length == 2)
                {
                    _stacks.Add(new ItemStack(parts[0], int.Parse(parts[1])));
                }
            }
        }

        private static void CreateStack()
        {
            Console.Write("Название предмета: ");
            string name = Console.ReadLine();
            Console.Write("Количество: ");
            int count = int.Parse(Console.ReadLine());
            _stacks.Add(new ItemStack(name, count));
            Console.WriteLine("Стопка создана.");
        }

        private static void MergeStacks()
        {
            PrintStacks();
            Console.Write("Индекс первой стопки: ");
            int i1 = int.Parse(Console.ReadLine());
            Console.Write("Индекс второй стопки: ");
            int i2 = int.Parse(Console.ReadLine());

            ItemStack result = _stacks[i1] + _stacks[i2];

            // Удаляем старые, добавляем новую (сначала удаляем с большим индексом)
            if (i1 > i2) { _stacks.RemoveAt(i1); _stacks.RemoveAt(i2); }
            else { _stacks.RemoveAt(i2); _stacks.RemoveAt(i1); }

            _stacks.Add(result);
            Console.WriteLine($"Результат: {result}");
        }

        private static void SplitStack()
        {
            PrintStacks();
            Console.Write("Индекс стопки: ");
            int i = int.Parse(Console.ReadLine());
            Console.Write("На сколько частей разделить: ");
            int parts = int.Parse(Console.ReadLine());

            List<ItemStack> newStacks = _stacks[i].Split(parts);
            _stacks.RemoveAt(i);
            _stacks.AddRange(newStacks);
            Console.WriteLine("Стопка разделена.");
        }

        private static void CompareStacks()
        {
            PrintStacks();
            Console.Write("Индекс первой стопки: ");
            int i1 = int.Parse(Console.ReadLine());
            Console.Write("Индекс второй стопки: ");
            int i2 = int.Parse(Console.ReadLine());

            if (_stacks[i1] == _stacks[i2])
                Console.WriteLine("Стопки равны.");
            else
                Console.WriteLine("Стопки не равны.");
        }

        private static void PrintStacks()
        {
            Console.WriteLine("\nТекущие стопки:");
            for (int i = 0; i < _stacks.Count; i++)
            {
                Console.WriteLine($"{i}: {_stacks[i]}");
            }
        }

        private static void MergeWithOverflow()
        {
            PrintStacks();
            Console.Write("Индекс первой стопки: ");
            int i1 = int.Parse(Console.ReadLine());
            Console.Write("Индекс второй стопки: ");
            int i2 = int.Parse(Console.ReadLine());
            Console.Write("Максимальный размер стопки: ");
            int maxSize = int.Parse(Console.ReadLine());

            List<ItemStack> result = ItemStack.SplitWithOverflow(_stacks[i1], _stacks[i2], maxSize);

            if (i1 > i2) { _stacks.RemoveAt(i1); _stacks.RemoveAt(i2); }
            else { _stacks.RemoveAt(i2); _stacks.RemoveAt(i1); }

            _stacks.AddRange(result);

            Console.WriteLine("Результат слияния:");
            foreach (var st in result)
            {
                Console.WriteLine(st);
            }
        }
    }
}