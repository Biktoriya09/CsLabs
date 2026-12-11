using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace Sem1Lab10
{
    public class Player
    {
        public string Login { get; set; }
        public int Level { get; set; }
        public int Health { get; set; }
        public bool IsOnline { get; set; }

        public override string ToString()
        {
            return $"{Login} (Lvl: {Level}, HP: {Health}, {(IsOnline ? "Online" : "Offline")})";
        }
    }

    public class GameServer
    {
        // Список для последовательного вывода всех игроков
        public List<Player> PlayersList { get; } = new List<Player>();

        // Словарь для быстрого поиска по логину
        public Dictionary<string, Player> PlayersDict { get; } = new Dictionary<string, Player>();

        // Словарь для дополнительного задания (комнаты)
        public Dictionary<string, List<string>> Rooms { get; } = new Dictionary<string, List<string>>();

        public bool AddPlayer(Player player)
        {
            if (PlayersDict.ContainsKey(player.Login))
                return false;

            PlayersList.Add(player);
            PlayersDict.Add(player.Login, player);
            return true;
        }

        public bool DisconnectPlayer(string login)
        {
            if (PlayersDict.TryGetValue(login, out Player player))
            {
                player.IsOnline = false;
                return true;
            }
            return false;
        }

        public Player FindByLoginDict(string login)
        {
            PlayersDict.TryGetValue(login, out Player player);
            return player;
        }

        public Player FindByLoginList(string login)
        {
            foreach (var player in PlayersList)
            {
                if (player.Login == login)
                    return player;
            }
            return null;
        }

        public void LoadFromCsv(string path)
        {
            if (!File.Exists(path)) return;

            string[] lines = File.ReadAllLines(path);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split('|');
                if (parts.Length >= 4)
                {
                    var p = new Player
                    {
                        Login = parts[0],
                        Level = int.Parse(parts[1]),
                        Health = int.Parse(parts[2]),
                        IsOnline = bool.Parse(parts[3])
                    };
                    AddPlayer(p);
                }
            }
        }

        // --- Дополнительное задание: Комнаты ---
        public void CreateRoom(string roomName)
        {
            if (!Rooms.ContainsKey(roomName))
            {
                Rooms[roomName] = new List<string>();
            }
        }

        public void MovePlayerToRoom(string login, string roomName)
        {
            if (!PlayersDict.ContainsKey(login))
                throw new InvalidOperationException("Игрок не найден.");

            if (!Rooms.ContainsKey(roomName))
                throw new InvalidOperationException("Комната не найдена.");

            // Удаляем из всех старых комнат
            foreach (var room in Rooms.Values)
            {
                room.Remove(login);
            }

            // Добавляем в новую
            Rooms[roomName].Add(login);
        }
    }

    public class Program
    {
        private static void Main()
        {
            GameServer server = new GameServer();

            // Загрузка базы данных игроков
            Console.WriteLine("Загрузка игроков из players.csv...");
            server.LoadFromCsv("players.csv");
            Console.WriteLine($"Загружено игроков: {server.PlayersList.Count}");

            // Тест производительности (как требуется в задании)
            RunPerformanceTest(server);

            // Меню
            bool running = true;
            while (running)
            {
                Console.WriteLine("\n1 - Подключить игрока");
                Console.WriteLine("2 - Отключить игрока");
                Console.WriteLine("3 - Показать всех игроков");
                Console.WriteLine("4 - Найти игрока");
                Console.WriteLine("5 - Изменить характеристики");
                Console.WriteLine("6 - Показать информацию");
                Console.WriteLine("7 - Создать комнату (доп)");
                Console.WriteLine("8 - Переместить в комнату (доп)");
                Console.WriteLine("0 - Выход");
                Console.Write("> ");

                string choice = Console.ReadLine();
                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Логин: ");
                            string newLogin = Console.ReadLine();
                            Console.Write("Уровень: ");
                            int lvl = int.Parse(Console.ReadLine());
                            Console.Write("Здоровье: ");
                            int hp = int.Parse(Console.ReadLine());

                            if (server.AddPlayer(new Player { Login = newLogin, Level = lvl, Health = hp, IsOnline = true }))
                                Console.WriteLine("Игрок добавлен.");
                            else
                                Console.WriteLine("Ошибка: логин занят.");
                            break;

                        case "2":
                            Console.Write("Логин: ");
                            if (server.DisconnectPlayer(Console.ReadLine()))
                                Console.WriteLine("Игрок отключен.");
                            else
                                Console.WriteLine("Игрок не найден.");
                            break;

                        case "3":
                            foreach (var p in server.PlayersList)
                            {
                                Console.WriteLine(p);
                            }
                            break;

                        case "4":
                            Console.Write("Логин: ");
                            Player found = server.FindByLoginDict(Console.ReadLine());
                            Console.WriteLine(found != null ? found.ToString() : "Не найден.");
                            break;

                        case "5":
                            Console.Write("Логин: ");
                            Player edit = server.FindByLoginDict(Console.ReadLine());
                            if (edit != null)
                            {
                                Console.Write("Новый уровень: ");
                                edit.Level = int.Parse(Console.ReadLine());
                                Console.Write("Новое здоровье: ");
                                edit.Health = int.Parse(Console.ReadLine());
                                Console.WriteLine("Изменено.");
                            }
                            else Console.WriteLine("Не найден.");
                            break;

                        case "6":
                            Console.Write("Логин: ");
                            Player info = server.FindByLoginDict(Console.ReadLine());
                            if (info != null) Console.WriteLine(info.ToString());
                            else Console.WriteLine("Не найден.");
                            break;

                        case "7":
                            Console.Write("Название комнаты: ");
                            server.CreateRoom(Console.ReadLine());
                            Console.WriteLine("Комната создана.");
                            break;

                        case "8":
                            Console.Write("Логин: ");
                            string pLogin = Console.ReadLine();
                            Console.Write("Название комнаты: ");
                            string rName = Console.ReadLine();
                            server.MovePlayerToRoom(pLogin, rName);
                            Console.WriteLine("Перемещен.");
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

        private static void RunPerformanceTest(GameServer server)
        {
            if (server.PlayersList.Count == 0) return;

            string target = server.PlayersList[server.PlayersList.Count / 2].Login;
            int iterations = 10000;

            Console.WriteLine($"\nЗамер скорости поиска '{target}' ({iterations} раз):");

            // Поиск по списку (медленно)
            Stopwatch sw = Stopwatch.StartNew();
            for (int i = 0; i < iterations; i++)
            {
                server.FindByLoginList(target);
            }
            sw.Stop();
            Console.WriteLine($"Список (List): {sw.Elapsed.TotalMilliseconds:F2} мс");

            // Поиск по словарю (быстро)
            sw.Restart();
            for (int i = 0; i < iterations; i++)
            {
                server.FindByLoginDict(target);
            }
            sw.Stop();
            Console.WriteLine($"Словарь (Dict): {sw.Elapsed.TotalMilliseconds:F2} мс\n");
        }
    }
}