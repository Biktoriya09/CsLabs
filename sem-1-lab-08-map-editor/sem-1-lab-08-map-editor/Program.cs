using System;
using System.IO;

namespace Sem1Lab08
{
    public enum CellType
    {
        Ground = 0,
        Wall = 1,
        Water = 2,
        Lava = 3
    }

    public struct Position
    {
        public int X;
        public int Y;

        public Position(int x, int y)
        {
            X = x;
            Y = y;
        }
    }

    public struct Cell
    {
        public CellType Type;

        public Cell(CellType type)
        {
            Type = type;
        }
    }

    public struct Player
    {
        public Position Position;
        public bool IsPlaced;
    }

    public class Map
    {
        public int Width;
        public int Height;
        public Cell[,] Cells;
        public Player Player;

        public Map(int width, int height)
        {
            Width = width;
            Height = height;
            Cells = new Cell[width, height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Cells[x, y] = new Cell(CellType.Ground);
                }
            }
        }

        public void SetCell(int x, int y, CellType type)
        {
            Cells[x, y] = new Cell(type);
        }

        public Cell GetCell(int x, int y)
        {
            return Cells[x, y];
        }

        public void PlacePlayer(int x, int y)
        {
            Player p = Player;
            p.Position = new Position(x, y);
            p.IsPlaced = true;
            Player = p;
        }

        public void MovePlayer(int x, int y)
        {
            Player p = Player;
            p.Position = new Position(x, y);
            p.IsPlaced = true;
            Player = p;
        }

        // Глубокая копия для снимка
        public Map Clone()
        {
            Map copy = new Map(Width, Height);
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    copy.Cells[x, y] = Cells[x, y];
                }
            }
            copy.Player = Player;
            return copy;
        }

        public string Render()
        {
            string result = "";
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (Player.IsPlaced && Player.Position.X == x && Player.Position.Y == y)
                    {
                        result += "P";
                    }
                    else
                    {
                        result += CellSymbol(Cells[x, y].Type);
                    }
                }
                if (y < Height - 1)
                {
                    result += "\n";
                }
            }
            return result;
        }

        private static char CellSymbol(CellType type)
        {
            switch (type)
            {
                case CellType.Wall: return '#';
                case CellType.Water: return '~';
                case CellType.Lava: return '^';
                default: return '.';
            }
        }
    }

    public class Program
    {
        private static Map _map;
        private static Map _snapshot;

        private static void Main()
        {
            _map = LoadMap("map.txt");

            bool running = true;
            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("1 - Показать карту");
                Console.WriteLine("2 - Изменить клетку");
                Console.WriteLine("3 - Переместить игрока");
                Console.WriteLine("4 - Создать снимок карты");
                Console.WriteLine("5 - Восстановить снимок");
                Console.WriteLine("0 - Выход");
                Console.Write("> ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine(_map.Render());
                        break;
                    case "2":
                        ChangeCell();
                        break;
                    case "3":
                        MovePlayerCommand();
                        break;
                    case "4":
                        _snapshot = _map.Clone();
                        Console.WriteLine("Снимок создан.");
                        break;
                    case "5":
                        if (_snapshot == null)
                        {
                            Console.WriteLine("Снимка ещё нет.");
                        }
                        else
                        {
                            _map = _snapshot.Clone();
                            Console.WriteLine("Снимок восстановлен.");
                        }
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Неизвестная команда.");
                        break;
                }
            }
        }

        private static void ChangeCell()
        {
            Console.Write("X: ");
            int x = int.Parse(Console.ReadLine());
            Console.Write("Y: ");
            int y = int.Parse(Console.ReadLine());

            Console.WriteLine("Тип: 1-земля, 2-стена, 3-вода, 4-лава");
            Console.Write("> ");
            string t = Console.ReadLine();

            CellType type = CellType.Ground;
            if (t == "2") type = CellType.Wall;
            else if (t == "3") type = CellType.Water;
            else if (t == "4") type = CellType.Lava;

            _map.SetCell(x, y, type);
        }

        private static void MovePlayerCommand()
        {
            Console.Write("X: ");
            int x = int.Parse(Console.ReadLine());
            Console.Write("Y: ");
            int y = int.Parse(Console.ReadLine());

            _map.MovePlayer(x, y);
        }

        public static Map LoadMap(string path)
        {
            string[] lines = File.ReadAllLines(path);
            string[] parts = lines[0].Split('|');
            int width = int.Parse(parts[0]);
            int height = int.Parse(parts[1]);

            Map map = new Map(width, height);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    char c = lines[y + 1][x];
                    CellType type = CellType.Ground;
                    if (c == '#') type = CellType.Wall;
                    else if (c == '~') type = CellType.Water;
                    else if (c == '^') type = CellType.Lava;
                    map.SetCell(x, y, type);
                }
            }
            return map;
        }
    }
}
