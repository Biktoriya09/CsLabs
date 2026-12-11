using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace Sem1Lab05
{
    public class Position
    {
        public int X { get; set; }
        public int Y { get; set; }
    }

    public class SaveData
    {
        public string Character { get; set; }
        public string Map { get; set; }
        public Position Position { get; set; }
        public int Health { get; set; }
        public List<string> Inventory { get; set; }
    }

    public class SaveEntry
    {
        public string Name { get; set; }
        public string File { get; set; }
        public string UpdatedAt { get; set; }
    }

    public class Program
    {
        private const string IndexPath = "index.json";
        private const string SavesDir = "saves";
        private const string BackupsDir = "backups";
        private const string LogPath = "operations.log";

        public static void Main()
        {
            Directory.CreateDirectory(SavesDir);
            Directory.CreateDirectory(BackupsDir);

            List<SaveEntry> entries = LoadIndex(IndexPath);
            if (entries == null)
            {
                Console.WriteLine("Не удалось загрузить индекс. Программа завершена.");
                Console.ReadLine();
                return;
            }

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n--- Меню ---");
                Console.WriteLine("1. Показать список сохранений");
                Console.WriteLine("2. Посмотреть данные сохранения");
                Console.WriteLine("3. Изменить данные персонажа");
                Console.WriteLine("4. Создать резервную копию");
                Console.WriteLine("5. Восстановить резервную копию");
                Console.WriteLine("6. Удалить сохранение");
                Console.WriteLine("7. Выйти");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.WriteLine("\nСохранения:");
                        foreach (var entry in entries)
                        {
                            Console.WriteLine($" - {entry.Name} (файл: {entry.File}, изменён: {entry.UpdatedAt})");
                        }
                        break;

                    case "2":
                        SaveEntry viewEntry = AskForEntry(entries);
                        if (viewEntry != null)
                        {
                            SaveData save = LoadSave(SavesDir, viewEntry);
                            if (save != null)
                            {
                                PrintSave(viewEntry, save);
                                LogAction("Просмотр", viewEntry.Name);
                            }
                        }
                        break;

                    case "3":
                        SaveEntry editEntry = AskForEntry(entries);
                        if (editEntry != null)
                        {
                            SaveData save = LoadSave(SavesDir, editEntry);
                            if (save != null)
                            {
                                EditSave(save);
                                SaveGame(SavesDir, editEntry, save);
                                editEntry.UpdatedAt = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");
                                SaveIndex(IndexPath, entries);
                                LogAction("Изменение", editEntry.Name);
                            }
                        }
                        break;

                    case "4":
                        SaveEntry backupEntry = AskForEntry(entries);
                        if (backupEntry != null)
                        {
                            CreateBackup(SavesDir, BackupsDir, backupEntry);
                            LogAction("Резервное копирование", backupEntry.Name);
                        }
                        break;

                    case "5":
                        SaveEntry restoreEntry = AskForEntry(entries);
                        if (restoreEntry != null)
                        {
                            RestoreBackup(SavesDir, BackupsDir, restoreEntry);
                            LogAction("Восстановление", restoreEntry.Name);
                        }
                        break;

                    case "6":
                        SaveEntry deleteEntry = AskForEntry(entries);
                        if (deleteEntry != null)
                        {
                            DeleteSave(SavesDir, IndexPath, entries, deleteEntry);
                            LogAction("Удаление", deleteEntry.Name);
                        }
                        break;

                    case "7":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Неверный пункт меню.");
                        break;
                }
            }
        }

        public static void LogAction(string action, string saveName)
        {
            try
            {
                string logLine = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Действие: {action}, Сохранение: {saveName}\n";
                File.AppendAllText(LogPath, logLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка записи в журнал: {ex.Message}");
            }
        }

        public static List<SaveEntry> LoadIndex(string indexPath)
        {
            if (!File.Exists(indexPath))
            {
                Console.WriteLine("Файл индекса не найден.");
                return null;
            }

            try
            {
                string json = File.ReadAllText(indexPath);
                return JsonConvert.DeserializeObject<List<SaveEntry>>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при чтении индекса: {ex.Message}");
                return null;
            }
        }

        public static SaveData LoadSave(string savesDirectory, SaveEntry entry)
        {
            string path = Path.Combine(savesDirectory, entry.File);
            if (!File.Exists(path))
            {
                Console.WriteLine($"Файл сохранения '{entry.File}' не найден.");
                return null;
            }

            try
            {
                string json = File.ReadAllText(path);
                return JsonConvert.DeserializeObject<SaveData>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при чтении файла '{entry.File}': {ex.Message}");
                return null;
            }
        }

        public static void PrintSave(SaveEntry entry, SaveData save)
        {
            Console.WriteLine($"Имя сохранения: {entry.Name}");
            Console.WriteLine($"Персонаж: {save.Character}");
            Console.WriteLine($"Карта: {save.Map}");
            Console.WriteLine($"Позиция: X={save.Position.X}, Y={save.Position.Y}");
            Console.WriteLine($"Здоровье: {save.Health}");
            Console.WriteLine("Инвентарь:");
            if (save.Inventory != null && save.Inventory.Count > 0)
            {
                foreach (string item in save.Inventory)
                {
                    Console.WriteLine($" - {item}");
                }
            }
            else
            {
                Console.WriteLine(" (пусто)");
            }
        }

        public static SaveEntry FindByName(List<SaveEntry> entries, string name)
        {
            foreach (SaveEntry entry in entries)
            {
                if (string.Equals(entry.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    return entry;
                }
            }
            return null;
        }

        public static void SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
        {
            string path = Path.Combine(savesDirectory, entry.File);
            try
            {
                string json = JsonConvert.SerializeObject(save, Formatting.Indented);
                File.WriteAllText(path, json);
                Console.WriteLine("Данные сохранения записаны.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при записи сохранения: {ex.Message}");
            }
        }

        public static void SaveIndex(string indexPath, List<SaveEntry> entries)
        {
            try
            {
                string json = JsonConvert.SerializeObject(entries, Formatting.Indented);
                File.WriteAllText(indexPath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при записи индекса: {ex.Message}");
            }
        }

        public static void CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
        {
            string source = Path.Combine(savesDirectory, entry.File);
            string dest = Path.Combine(backupsDirectory, entry.File);

            if (!File.Exists(source))
            {
                Console.WriteLine("Исходный файл сохранения не найден.");
                return;
            }

            try
            {
                Directory.CreateDirectory(backupsDirectory);
                File.Copy(source, dest, overwrite: true);
                Console.WriteLine("Резервная копия создана.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при создании копии: {ex.Message}");
            }
        }

        public static void RestoreBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
        {
            string backupPath = Path.Combine(backupsDirectory, entry.File);
            string targetPath = Path.Combine(savesDirectory, entry.File);

            if (!File.Exists(backupPath))
            {
                Console.WriteLine("Резервная копия не найдена.");
                return;
            }

            try
            {
                File.Copy(backupPath, targetPath, overwrite: true);
                Console.WriteLine("Сохранение восстановлено из копии.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при восстановлении: {ex.Message}");
            }
        }

        public static void DeleteSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
        {
            string filePath = Path.Combine(savesDirectory, entry.File);
            if (File.Exists(filePath))
            {
                try
                {
                    File.Delete(filePath);
                    Console.WriteLine("Файл сохранения удалён.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при удалении файла: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Файл сохранения не найден, но запись из индекса будет удалена.");
            }

            entries.Remove(entry);
            SaveIndex(indexPath, entries);
            Console.WriteLine("Запись удалена из индекса.");
        }

        private static SaveEntry AskForEntry(List<SaveEntry> entries)
        {
            Console.Write("Введите имя сохранения: ");
            string name = Console.ReadLine();
            SaveEntry entry = FindByName(entries, name);
            if (entry == null)
            {
                Console.WriteLine("Сохранение с таким именем не найдено.");
            }
            return entry;
        }

        private static void EditSave(SaveData save)
        {
            Console.WriteLine("Оставьте поле пустым, чтобы не изменять его.");

            Console.Write($"Карта ({save.Map}): ");
            string input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                save.Map = input;

            Console.Write($"Координата X ({save.Position.X}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input) && int.TryParse(input, out int x))
                save.Position.X = x;

            Console.Write($"Координата Y ({save.Position.Y}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input) && int.TryParse(input, out int y))
                save.Position.Y = y;

            Console.Write($"Здоровье ({save.Health}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input) && int.TryParse(input, out int health))
                save.Health = health;

            Console.Write($"Инвентарь ({string.Join(", ", save.Inventory)}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                save.Inventory = new List<string>();
                foreach (string item in input.Split(','))
                {
                    save.Inventory.Add(item.Trim());
                }
            }
        }
    }
}
