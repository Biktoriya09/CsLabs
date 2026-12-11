using System;
using System.Collections.Generic;
using System.IO;

namespace Sem1Lab09
{
    public class Character
    {
        // Имя и максимальное здоровье не меняются после создания
        public string Name { get; }
        public int MaxHealth { get; }

        public string ClassName { get; }
        public int Level { get; private set; }
        public int Experience { get; private set; }
        public int Health { get; private set; }
        public int Gold { get; private set; }
        public int Strength { get; private set; }
        public int Defense { get; private set; }

        // Инкапсуляция инвентаря: снаружи доступен только для чтения
        private readonly List<string> _inventory = new List<string>();
        public IReadOnlyList<string> Inventory => _inventory;

        public Character(string name, string className, int maxHealth, int level, int exp, int gold, int strength, int defense)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя не может быть пустым.");
            if (maxHealth <= 0)
                throw new ArgumentException("Максимальное здоровье должно быть больше нуля.");

            Name = name;
            ClassName = className;
            MaxHealth = maxHealth;
            Level = level;
            Experience = exp;
            Gold = gold;
            Strength = strength;
            Defense = defense;
            Health = maxHealth;
        }

        public void TakeDamage(int amount)
        {
            if (amount < 0) throw new ArgumentException("Урон не может быть отрицательным.");

            Health -= amount;
            if (Health < 0) Health = 0;
        }

        public void Heal(int amount)
        {
            if (amount < 0) throw new ArgumentException("Лечение не может быть отрицательным.");

            Health += amount;
            if (Health > MaxHealth) Health = MaxHealth;
        }

        public void AddExperience(int amount)
        {
            if (amount < 0) throw new ArgumentException("Опыт не может быть отрицательным.");
            Experience += amount;
        }

        public void AddGold(int amount)
        {
            if (amount < 0) throw new ArgumentException("Золото не может быть отрицательным.");
            Gold += amount;
        }

        public void SpendGold(int amount)
        {
            if (amount < 0) throw new ArgumentException("Количество золота не может быть отрицательным.");
            if (amount > Gold) throw new InvalidOperationException("Недостаточно золота.");

            Gold -= amount;
        }

        public void LevelUp()
        {
            Level++;
        }

        public void AddItem(string item)
        {
            if (string.IsNullOrWhiteSpace(item))
                throw new ArgumentException("Название предмета не может быть пустым.");
            _inventory.Add(item);
        }

        public void RemoveItem(string item)
        {
            if (!_inventory.Contains(item))
                throw new InvalidOperationException("Предмет не найден в инвентаре.");
            _inventory.Remove(item);
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Имя: {Name} ({ClassName})");
            Console.WriteLine($"Уровень: {Level}, Опыт: {Experience}");
            Console.WriteLine($"Здоровье: {Health} / {MaxHealth}");
            Console.WriteLine($"Золото: {Gold}");
            Console.WriteLine($"Сила: {Strength}, Защита: {Defense}");
            Console.WriteLine($"Инвентарь: {(Inventory.Count == 0 ? "пусто" : string.Join(", ", Inventory))}");
        }
    }

    public class Program
    {
        private static void Main()
        {
            Character player = LoadCharacter("character.txt");

            if (player == null)
            {
                Console.WriteLine("Не удалось загрузить персонажа. Программа завершена.");
                Console.ReadLine();
                return;
            }

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n1 - Показать информацию");
                Console.WriteLine("2 - Получить урон");
                Console.WriteLine("3 - Восстановить здоровье");
                Console.WriteLine("4 - Получить опыт");
                Console.WriteLine("5 - Получить золото");
                Console.WriteLine("6 - Потратить золото");
                Console.WriteLine("7 - Повысить уровень");
                Console.WriteLine("8 - Добавить предмет");
                Console.WriteLine("9 - Удалить предмет");
                Console.WriteLine("0 - Выход");
                Console.Write("> ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            player.PrintInfo();
                            break;
                        case "2":
                            Console.Write("Введите урон: ");
                            player.TakeDamage(int.Parse(Console.ReadLine()));
                            break;
                        case "3":
                            Console.Write("Введите количество лечения: ");
                            player.Heal(int.Parse(Console.ReadLine()));
                            break;
                        case "4":
                            Console.Write("Введите количество опыта: ");
                            player.AddExperience(int.Parse(Console.ReadLine()));
                            break;
                        case "5":
                            Console.Write("Введите количество золота: ");
                            player.AddGold(int.Parse(Console.ReadLine()));
                            break;
                        case "6":
                            Console.Write("Введите сумму для траты: ");
                            player.SpendGold(int.Parse(Console.ReadLine()));
                            break;
                        case "7":
                            player.LevelUp();
                            Console.WriteLine("Уровень повышен!");
                            break;
                        case "8":
                            Console.Write("Введите название предмета: ");
                            player.AddItem(Console.ReadLine());
                            break;
                        case "9":
                            Console.Write("Введите название предмета: ");
                            player.RemoveItem(Console.ReadLine());
                            break;
                        case "0":
                            running = false;
                            break;
                        default:
                            Console.WriteLine("Неверная команда.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка: введено не число.");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка ввода: {ex.Message}");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"Ошибка действия: {ex.Message}");
                }
            }
        }

        private static Character LoadCharacter(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine($"Файл {path} не найден.");
                return null;
            }

            try
            {
                string[] parts = File.ReadAllText(path).Trim().Split('|');
                if (parts.Length < 8) throw new FormatException("Неверный формат файла.");

                return new Character(
                    parts[0],
                    parts[1],
                    int.Parse(parts[2]),
                    int.Parse(parts[3]),
                    int.Parse(parts[4]),
                    int.Parse(parts[5]),
                    int.Parse(parts[6]),
                    int.Parse(parts[7])
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при чтении: {ex.Message}");
                return null;
            }
        }
    }
}
