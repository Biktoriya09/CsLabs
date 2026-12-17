using GameReplay;
using sem_1_lab_12_game_world;

namespace Sem1Lab12Tests
{
    [TestFixture]
    public class GameSessionTests
    {
        private string _folder = "";
        private string _logPath = "";
        private string _worldPath = "";
        private string _interactionsPath = "";

        [SetUp]
        public void SetUp()
        {
            _folder = Directory.CreateTempSubdirectory().FullName;
            _logPath = Path.Combine(_folder, "game.log");
            string testDirectory = TestContext.CurrentContext.TestDirectory;
            _worldPath = Path.Combine(testDirectory, "world.txt");
            _interactionsPath = Path.Combine(testDirectory, "interactions.txt");
        }

        [TearDown]
        public void TearDown()
        {
            Directory.Delete(_folder, true);
        }

        [Test]
        public void GetFrame_BeforeFirstMove_ReturnsInitialState()
        {
            World world = World.Load(_worldPath);
            GameSession session = new GameSession(world, _interactionsPath, _logPath);

            ReplayFrame frame = session.GetFrame();

            Assert.That(world.Width, Is.EqualTo(12));
            Assert.That(world.Height, Is.EqualTo(7));
            Assert.That(world.Player.X, Is.EqualTo(3));
            Assert.That(world.Player.Y, Is.EqualTo(2));
            Assert.That(frame.MapRows[2][3], Is.EqualTo('P'));
            Assert.That(frame.Health, Is.EqualTo(30));
            Assert.That(frame.CompletedSteps, Is.Zero);
            Assert.That(frame.TotalSteps, Is.EqualTo(18));
            Assert.That(frame.LastTarget, Is.Null);
            Assert.That(frame.LogText, Is.Empty);
            Assert.That(File.Exists(_logPath), Is.False);
        }

        [Test]
        public void GetFrame_OnlyTheSelectedChestOpensAndOldFrameKeepsItsMap()
        {
            GameSession session = new GameSession(World.Load(_worldPath), _interactionsPath, _logPath);
            ReplayFrame before = session.GetFrame();

            for (int i = 0; i < 5; i++)
            {
                session.Step();
            }

            ReplayFrame current = session.GetFrame();
            ReplayFrame repeated = session.GetFrame();

            Assert.That(before.MapRows[3][7], Is.EqualTo('C'));
            Assert.That(before.LogText, Is.Empty);
            Assert.That(current.MapRows[3][7], Is.EqualTo('c'));
            Assert.That(current.MapRows[5][9], Is.EqualTo('C'));
            Assert.That(current.LastTarget, Is.EqualTo(new ReplayCell(7, 3)));
            Assert.That(repeated.MapRows, Is.EqualTo(current.MapRows));
            Assert.That(repeated.LogText, Is.EqualTo(current.LogText));
            Assert.That(repeated.CompletedSteps, Is.EqualTo(5));
        }

        [Test]
        public void Step_CompleteScenario_MatchesExampleAndSavesOnlyAtTheEnd()
        {
            IReplaySession session = new GameSession(World.Load(_worldPath), _interactionsPath, _logPath);
            string examplePath = Path.Combine(TestContext.CurrentContext.TestDirectory, "example-game.log.txt");
            string[] expected = File.ReadAllLines(examplePath);
            int[] health = { 30, 20, 25, 15, 15, 15, 5, 10, 15, 15, 15, 15, 5, 0, 5, 5, 5, 10 };

            for (int i = 0; i < health.Length; i++)
            {
                Assert.That(File.Exists(_logPath), Is.False);
                session.Step();
                ReplayFrame frame = session.GetFrame();
                Assert.That(frame.CompletedSteps, Is.EqualTo(i + 1));
                Assert.That(frame.Health, Is.EqualTo(health[i]));
                Assert.That(frame.MapRows[2][3], Is.EqualTo('P'));
                Assert.That(frame.LogText, Does.Contain(expected[i]));
            }

            ReplayFrame last = session.GetFrame();
            Assert.That(File.ReadAllLines(_logPath), Is.EqualTo(expected));
            Assert.That(File.ReadAllText(_logPath), Is.EqualTo(last.LogText));
            Assert.That(last.LastTarget, Is.EqualTo(new ReplayCell(5, 4)));

            session.Step();
            ReplayFrame repeated = session.GetFrame();
            Assert.That(repeated.CompletedSteps, Is.EqualTo(18));
            Assert.That(repeated.LogText, Is.EqualTo(last.LogText));
            Assert.That(repeated.Health, Is.EqualTo(last.Health));
            Assert.That(repeated.MapRows, Is.EqualTo(last.MapRows));
            Assert.That(File.ReadAllLines(_logPath), Is.EqualTo(expected));
        }

        [TestCase(0, 1)]
        [TestCase(2, 2)]
        [TestCase(3, 2)]
        [TestCase(-1, 1)]
        [TestCase(0, -1)]
        [TestCase(12, 2)]
        [TestCase(1, 7)]
        public void Step_NoObject_RecordsTargetAndKeepsHealth(int x, int y)
        {
            string path = Path.Combine(_folder, "targets.txt");
            File.WriteAllText(path, $"{x}|{y}");
            GameSession session = new GameSession(World.Load(_worldPath), path, _logPath);

            session.Step();
            ReplayFrame frame = session.GetFrame();

            Assert.That(frame.LastTarget, Is.EqualTo(new ReplayCell(x, y)));
            Assert.That(frame.LogText, Does.Contain("Объект для взаимодействия отсутствует."));
            Assert.That(frame.Health, Is.EqualTo(30));
            Assert.That(frame.CompletedSteps, Is.EqualTo(1));
        }

        [Test]
        public void Step_TrapOnAnotherMap_DealsDamageOnlyOnce()
        {
            string map = Path.Combine(_folder, "world.txt");
            string moves = Path.Combine(_folder, "interactions.txt");
            File.WriteAllLines(map, new[] { "4|2", "P..T", "..M." });
            File.WriteAllLines(moves, new[] { "3|0", "3|0" });
            GameSession session = new GameSession(World.Load(map), moves, _logPath);

            session.Step();
            Assert.That(session.GetFrame().Health, Is.EqualTo(15));
            session.Step();
            ReplayFrame frame = session.GetFrame();

            Assert.That(frame.Health, Is.EqualTo(15));
            Assert.That(frame.MapRows[0][3], Is.EqualTo('t'));
            Assert.That(frame.LogText, Does.Contain("Ловушка уже сработала."));
            Assert.That(File.ReadAllText(_logPath), Is.EqualTo(frame.LogText));
        }

        [Test]
        public void Player_LargeAmounts_StayWithinHealthLimits()
        {
            Player player = new Player();
            player.TakeDamage(2);
            player.Heal(int.MaxValue);
            Assert.That(player.Health, Is.EqualTo(30));
            player.TakeDamage(int.MaxValue);
            Assert.That(player.Health, Is.Zero);
            new Campfire().Interact(player);
            Assert.That(player.Health, Is.EqualTo(5));
        }

        [Test]
        public void Player_NegativeValues_DoNotChangeHealth()
        {
            Player player = new Player();
            Assert.Throws<ArgumentException>(() => player.Heal(-1));
            Assert.Throws<ArgumentException>(() => player.TakeDamage(-1));
            Assert.That(player.Health, Is.EqualTo(30));
        }

        [Test]
        public void Step_PlayerStaysOnSpawnCellEvenAtZeroHealth()
        {
            string map = Path.Combine(_folder, "world.txt");
            string moves = Path.Combine(_folder, "interactions.txt");
            File.WriteAllLines(map, new[] { "5|3", "#####", "#MPF#", "#####" });
            File.WriteAllLines(moves, new[] { "1|1", "1|1", "1|1", "2|1", "3|1" });
            World world = World.Load(map);
            GameSession session = new GameSession(world, moves, _logPath);

            for (int i = 0; i < 3; i++)
            {
                session.Step();
            }

            Assert.That(world.Player.Health, Is.Zero);
            Assert.That(session.GetFrame().MapRows[1], Is.EqualTo("#MPF#"));

            session.Step();
            ReplayFrame frame = session.GetFrame();
            Assert.That(frame.LastTarget, Is.EqualTo(new ReplayCell(2, 1)));
            Assert.That(frame.LogText, Does.Contain("Ход 4 | (2, 1) | Объект для взаимодействия отсутствует."));
            Assert.That(frame.Health, Is.Zero);
            Assert.That(world.FindAt(2, 1), Is.Null);

            session.Step();
            Assert.That(world.Player.Health, Is.EqualTo(5));
            Assert.That(world.Player.X, Is.EqualTo(2));
            Assert.That(world.Player.Y, Is.EqualTo(1));
            Assert.That(session.GetFrame().MapRows[1], Is.EqualTo("#MPF#"));
        }
    }
}
