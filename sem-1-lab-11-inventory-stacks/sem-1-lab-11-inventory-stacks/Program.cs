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
            {
                throw new ArgumentException("Название предмета не может быть пустым.");
            }

            if (count <= 0)
            {
                throw new ArgumentException("Количество предметов должно быть больше нуля.");
            }

            ItemName = itemName.Trim();
            Count = count;
        }

        private static long GetTotal(ItemStack first, ItemStack second)
        {
            if (first is null || second is null)
            {
                throw new ArgumentNullException();
            }

            // Две разные стопки могут быть равны по содержимому.
            if (ReferenceEquals(first, second))
            {
                throw new InvalidOperationException("Нельзя объединить стопку с самой собой.");
            }

            if (first.ItemName != second.ItemName)
            {
                throw new InvalidOperationException("Нельзя объединить разные предметы.");
            }

            return (long)first.Count + second.Count;
        }

        public static ItemStack operator +(ItemStack first, ItemStack second)
        {
            long total = GetTotal(first, second);
            if (total > int.MaxValue)
            {
                throw new InvalidOperationException("Слишком много предметов для одной стопки.");
            }

            return new ItemStack(first.ItemName, (int)total);
        }

        public static ItemStack operator -(ItemStack stack, int amount)
        {
            if (stack is null)
            {
                throw new ArgumentNullException(nameof(stack));
            }

            if (amount <= 0)
            {
                throw new ArgumentException("Количество должно быть больше нуля.");
            }

            if (amount >= stack.Count)
            {
                throw new InvalidOperationException("В стопке должен остаться хотя бы один предмет.");
            }

            return new ItemStack(stack.ItemName, stack.Count - amount);
        }

        public static bool operator ==(ItemStack? first, ItemStack? second)
        {
            if (ReferenceEquals(first, second))
            {
                return true;
            }

            if (first is null || second is null)
            {
                return false;
            }

            return first.ItemName == second.ItemName && first.Count == second.Count;
        }

        public static bool operator !=(ItemStack? first, ItemStack? second)
        {
            return !(first == second);
        }

        public override bool Equals(object? obj)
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

        public List<ItemStack> Split(int parts)
        {
            if (parts <= 0)
            {
                throw new ArgumentException("Количество частей должно быть больше нуля.");
            }

            if (parts > Count)
            {
                throw new InvalidOperationException("Предметов меньше, чем частей.");
            }

            List<ItemStack> result = new List<ItemStack>();
            int partSize = Count / parts;
            int remainder = Count % parts;

            result.Add(new ItemStack(ItemName, partSize + remainder));
            for (int i = 1; i < parts; i++)
            {
                result.Add(new ItemStack(ItemName, partSize));
            }

            return result;
        }

        public static List<ItemStack> SplitWithOverflow(ItemStack first, ItemStack second, int maxSize)
        {
            if (maxSize <= 0)
            {
                throw new ArgumentException("Лимит должен быть больше нуля.");
            }

            long remaining = GetTotal(first, second);
            List<ItemStack> result = new List<ItemStack>();
            while (remaining > maxSize)
            {
                result.Add(new ItemStack(first.ItemName, maxSize));
                remaining -= maxSize;
            }

            result.Add(new ItemStack(first.ItemName, (int)remaining));
            return result;
        }
    }

    public class Program
    {
        private static void Main()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "stacks.txt");
            try
            {
                List<ItemStack> stacks = LoadStacks(path);
                RunMenu(stacks);
            }
            catch (IOException)
            {
                Console.WriteLine("Не удалось прочитать stacks.txt рядом с программой.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Нет доступа к stacks.txt.");
            }
        }

        public static List<ItemStack> LoadStacks(string path)
        {
            List<ItemStack> stacks = new List<ItemStack>();
            string[] lines = File.ReadAllLines(path);

            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');
                if (parts.Length != 2 || string.IsNullOrWhiteSpace(parts[0]) ||
                    !int.TryParse(parts[1], out int count) || count <= 0)
                {
                    Console.WriteLine($"Пропущена неверная строка {i + 1} в файле {Path.GetFileName(path)}.");
                    continue;
                }

                stacks.Add(new ItemStack(parts[0], count));
            }

            return stacks;
        }

        public static void RunMenu(List<ItemStack> stacks)
        {
            while (true)
            {
                Console.WriteLine("\n1 - Создать стопку");
                Console.WriteLine("2 - Объединить стопки");
                Console.WriteLine("3 - Разделить стопку");
                Console.WriteLine("4 - Сравнить стопки");
                Console.WriteLine("5 - Показать все стопки");
                Console.WriteLine("6 - Объединить с ограничением размера");
                Console.WriteLine("0 - Выход");
                Console.Write("> ");

                switch (Console.ReadLine())
                {
                    case "1":
                        CreateStack(stacks);
                        break;
                    case "2":
                        MergeStacks(stacks, false);
                        break;
                    case "3":
                        SplitStack(stacks);
                        break;
                    case "4":
                        CompareStacks(stacks);
                        break;
                    case "5":
                        PrintStacks(stacks);
                        break;
                    case "6":
                        MergeStacks(stacks, true);
                        break;
                    case "0":
                    case null:
                        return;
                    default:
                        Console.WriteLine("Нет такой команды.");
                        break;
                }
            }
        }

        private static void PrintStacks(List<ItemStack> stacks)
        {
            Console.WriteLine("\nТекущие стопки:");
            for (int i = 0; i < stacks.Count; i++)
            {
                Console.WriteLine($"{i}: {stacks[i]}");
            }
        }

        private static bool TryReadNumber(string prompt, int min, int max, out int number)
        {
            Console.Write(prompt);
            if (!int.TryParse(Console.ReadLine(), out number) || number < min || number > max)
            {
                Console.WriteLine($"Введите целое число от {min} до {max}.");
                return false;
            }

            return true;
        }

        private static void CreateStack(List<ItemStack> stacks)
        {
            Console.Write("Название предмета: ");
            string? name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Название предмета не может быть пустым.");
                return;
            }

            if (TryReadNumber("Количество: ", 1, int.MaxValue, out int count))
            {
                stacks.Add(new ItemStack(name, count));
                Console.WriteLine("Стопка создана.");
            }
        }

        private static bool TryChoosePair(List<ItemStack> stacks, out int firstIndex, out int secondIndex)
        {
            firstIndex = -1;
            secondIndex = -1;
            if (stacks.Count == 0)
            {
                Console.WriteLine("Инвентарь пуст.");
                return false;
            }

            PrintStacks(stacks);
            int lastIndex = stacks.Count - 1;
            return TryReadNumber("Индекс первой стопки: ", 0, lastIndex, out firstIndex) &&
                   TryReadNumber("Индекс второй стопки: ", 0, lastIndex, out secondIndex);
        }

        private static void RemovePair(List<ItemStack> stacks, int firstIndex, int secondIndex)
        {
            // Удаляем с конца, чтобы меньший индекс не сдвинулся.
            stacks.RemoveAt(Math.Max(firstIndex, secondIndex));
            stacks.RemoveAt(Math.Min(firstIndex, secondIndex));
        }

        private static void MergeStacks(List<ItemStack> stacks, bool withOverflow)
        {
            if (!TryChoosePair(stacks, out int firstIndex, out int secondIndex))
            {
                return;
            }

            if (firstIndex == secondIndex)
            {
                Console.WriteLine("Нельзя объединить стопку с самой собой.");
                return;
            }

            ItemStack first = stacks[firstIndex];
            ItemStack second = stacks[secondIndex];
            List<ItemStack> result;
            try
            {
                if (withOverflow)
                {
                    if (!TryReadNumber("Максимальный размер стопки: ", 1, int.MaxValue, out int maxSize))
                    {
                        return;
                    }

                    result = ItemStack.SplitWithOverflow(first, second, maxSize);
                }
                else
                {
                    result = new List<ItemStack> { first + second };
                }
            }
            catch (InvalidOperationException error)
            {
                Console.WriteLine(error.Message);
                return;
            }

            RemovePair(stacks, firstIndex, secondIndex);
            stacks.AddRange(result);
            Console.WriteLine("Результат слияния:");
            foreach (ItemStack stack in result)
            {
                Console.WriteLine(stack);
            }
        }

        private static void SplitStack(List<ItemStack> stacks)
        {
            if (stacks.Count == 0)
            {
                Console.WriteLine("Инвентарь пуст.");
                return;
            }

            PrintStacks(stacks);
            if (!TryReadNumber("Индекс стопки: ", 0, stacks.Count - 1, out int index))
            {
                return;
            }

            ItemStack stack = stacks[index];
            if (!TryReadNumber("На сколько частей разделить: ", 1, stack.Count, out int parts))
            {
                return;
            }

            List<ItemStack> result = stack.Split(parts);
            stacks.RemoveAt(index);
            stacks.AddRange(result);
            Console.WriteLine("Стопка разделена.");
        }

        private static void CompareStacks(List<ItemStack> stacks)
        {
            if (!TryChoosePair(stacks, out int firstIndex, out int secondIndex))
            {
                return;
            }

            if (stacks[firstIndex] == stacks[secondIndex])
            {
                Console.WriteLine("Стопки равны.");
            }
            else
            {
                Console.WriteLine("Стопки не равны.");
            }
        }
    }
}
