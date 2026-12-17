using System.Text;
using GameReplay;

namespace sem_1_lab_12_game_world
{
    public class Player
    {
        public const int MaxHealth = 30;

        public int X { get; }
        public int Y { get; }
        public int Health { get; private set; } = MaxHealth;

        public Player(int x = 0, int y = 0)
        {
            X = x;
            Y = y;
        }

        public void TakeDamage(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Урон не может быть отрицательным.");
            }

            Health -= Math.Min(amount, Health);
        }

        public void Heal(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Лечение не может быть отрицательным.");
            }

            Health += Math.Min(amount, MaxHealth - Health);
        }
    }

    public abstract class GameObject
    {
        public int X { get; }
        public int Y { get; }
        public abstract char MapSymbol { get; }

        protected GameObject(int x, int y)
        {
            X = x;
            Y = y;
        }

        public abstract string Interact(Player player);
    }

    public class Monster : GameObject
    {
        private const int Damage = 10;
        public override char MapSymbol => 'M';

        public Monster(int x = 0, int y = 0) : base(x, y)
        {
        }

        public override string Interact(Player player)
        {
            int oldHealth = player.Health;
            player.TakeDamage(Damage);
            if (oldHealth < Damage)
            {
                return $"Монстр атаковал. Здоровье: {player.Health}.";
            }

            return $"Монстр нанёс {Damage} урона. Здоровье: {player.Health}.";
        }
    }

    public class Campfire : GameObject
    {
        private const int Healing = 5;
        public override char MapSymbol => 'F';

        public Campfire(int x = 0, int y = 0) : base(x, y)
        {
        }

        public override string Interact(Player player)
        {
            int oldHealth = player.Health;
            player.Heal(Healing);
            int restored = player.Health - oldHealth;
            if (restored == 0)
            {
                return "У игрока уже полное здоровье.";
            }

            return $"Костёр восстановил {restored} здоровья. Здоровье: {player.Health}.";
        }
    }

    public class Chest : GameObject
    {
        private bool _isOpen;
        public override char MapSymbol => _isOpen ? 'c' : 'C';

        public Chest(int x = 0, int y = 0) : base(x, y)
        {
        }

        public override string Interact(Player player)
        {
            if (_isOpen)
            {
                return "Сундук уже открыт.";
            }

            _isOpen = true;
            return "Сундук открыт.";
        }
    }

    public class Trap : GameObject
    {
        private const int Damage = 15;
        private bool _triggered;
        public override char MapSymbol => _triggered ? 't' : 'T';

        public Trap(int x = 0, int y = 0) : base(x, y)
        {
        }

        public override string Interact(Player player)
        {
            if (_triggered)
            {
                return "Ловушка уже сработала.";
            }

            _triggered = true;
            player.TakeDamage(Damage);
            return $"Ловушка сработала. Здоровье: {player.Health}.";
        }
    }

    public class World
    {
        private readonly string[] _rows;
        private readonly GameObject?[,] _objects;

        public int Width { get; }
        public int Height { get; }
        public Player Player { get; }

        public static World Load(string path)
        {
            return new World(path);
        }

        public World(string path)
        {
            string[] lines = File.ReadAllLines(path);
            string[] size = lines[0].Split('|');
            Width = int.Parse(size[0]);
            Height = int.Parse(size[1]);

            _rows = new string[Height];
            _objects = new GameObject[Height, Width];
            int playerX = 0;
            int playerY = 0;

            for (int y = 0; y < Height; y++)
            {
                _rows[y] = lines[y + 1];
                for (int x = 0; x < Width; x++)
                {
                    char symbol = _rows[y][x];
                    if (symbol == 'P')
                    {
                        playerX = x;
                        playerY = y;
                    }
                    else
                    {
                        _objects[y, x] = CreateObject(symbol, x, y);
                    }
                }
            }

            Player = new Player(playerX, playerY);
        }

        private static GameObject? CreateObject(char symbol, int x, int y)
        {
            switch (symbol)
            {
                case 'M':
                    return new Monster(x, y);
                case 'F':
                    return new Campfire(x, y);
                case 'C':
                    return new Chest(x, y);
                case 'T':
                    return new Trap(x, y);
                default:
                    return null;
            }
        }

        public GameObject? FindAt(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
            {
                return null;
            }

            return _objects[y, x];
        }

        public string[] GetMapRows()
        {
            string[] rows = new string[Height];
            for (int y = 0; y < Height; y++)
            {
                char[] row = _rows[y].ToCharArray();
                for (int x = 0; x < Width; x++)
                {
                    GameObject? gameObject = _objects[y, x];
                    if (gameObject != null)
                    {
                        row[x] = gameObject.MapSymbol;
                    }
                }

                rows[y] = new string(row);
            }

            return rows;
        }
    }

    public static class GameLogExtensions
    {
        public static void AppendGameEvent(this StringBuilder log, int step, ReplayCell target, string result)
        {
            log.Append($"Ход {step} | ({target.X}, {target.Y}) | ");
            log.AppendLine(result);
        }
    }

    public class GameSession : IReplaySession
    {
        private readonly World _world;
        private readonly ReplayCell[] _targets;
        private readonly StringBuilder _log = new StringBuilder();
        private readonly string _logPath;
        private int _completedSteps;

        public GameSession(World world, string interactionsPath, string logPath = "game.log")
        {
            _world = world;
            _targets = LoadTargets(interactionsPath);
            _logPath = logPath;
        }

        private static ReplayCell[] LoadTargets(string path)
        {
            string[] lines = File.ReadAllLines(path);
            ReplayCell[] targets = new ReplayCell[lines.Length];

            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');
                int x = int.Parse(parts[0]);
                int y = int.Parse(parts[1]);
                targets[i] = new ReplayCell(x, y);
            }

            return targets;
        }

        public ReplayFrame GetFrame()
        {
            ReplayCell? lastTarget = null;
            if (_completedSteps > 0)
            {
                lastTarget = _targets[_completedSteps - 1];
            }

            return new ReplayFrame(_world.GetMapRows(), _world.Player.Health,
                _completedSteps, _targets.Length, lastTarget, _log.ToString());
        }

        public void Step()
        {
            if (_completedSteps >= _targets.Length)
            {
                return;
            }

            ReplayCell target = _targets[_completedSteps];
            GameObject? gameObject = _world.FindAt(target.X, target.Y);
            string result = "Объект для взаимодействия отсутствует.";
            if (gameObject != null)
            {
                result = gameObject.Interact(_world.Player);
            }

            _completedSteps++;
            _log.AppendGameEvent(_completedSteps, target, result);
            if (_completedSteps == _targets.Length)
            {
                _log.AppendLine($"Итоговое здоровье: {_world.Player.Health}.");
                File.WriteAllText(_logPath, _log.ToString());
            }
        }
    }

    internal static class Program
    {
        private static void Main()
        {
            string folder = AppContext.BaseDirectory;
            World world = World.Load(Path.Combine(folder, "world.txt"));
            GameSession session = new GameSession(world, Path.Combine(folder, "interactions.txt"));
            ReplayScreen.Run(session);
        }
    }
}
