using NUnit.Framework;
using Sem1Lab08;

namespace Sem1Lab08Tests
{
    [TestFixture]
    public class ExampleTests
    {
        // ==================== Cell как структура ====================

        [Test]
        public void SetCell_ChangesCellType()
        {
            Map map = new Map(5, 5);
            map.SetCell(2, 2, CellType.Wall);
            Assert.That(map.GetCell(2, 2).Type, Is.EqualTo(CellType.Wall));
        }

        [Test]
        public void GetCell_ReturnsCopy_ModifyingItDoesNotAffectMap()
        {
            Map map = new Map(5, 5);
            map.SetCell(1, 1, CellType.Wall);

            Cell copy = map.GetCell(1, 1);
            copy.Type = CellType.Lava;

            Assert.That(map.GetCell(1, 1).Type, Is.EqualTo(CellType.Wall));
        }

        [Test]
        public void SetCell_DoesNotAffectNeighbours()
        {
            Map map = new Map(3, 3);
            map.SetCell(1, 1, CellType.Water);
            Assert.That(map.GetCell(0, 0).Type, Is.EqualTo(CellType.Ground));
            Assert.That(map.GetCell(2, 2).Type, Is.EqualTo(CellType.Ground));
        }

        // ==================== Player как структура ====================

        [Test]
        public void PlacePlayer_SetsPositionAndFlag()
        {
            Map map = new Map(5, 5);
            map.PlacePlayer(2, 3);
            Assert.That(map.Player.IsPlaced, Is.True);
            Assert.That(map.Player.Position.X, Is.EqualTo(2));
            Assert.That(map.Player.Position.Y, Is.EqualTo(3));
        }

        [Test]
        public void MovePlayer_ChangesPosition()
        {
            Map map = new Map(5, 5);
            map.PlacePlayer(1, 1);
            map.MovePlayer(3, 4);

            Assert.That(map.Player.Position.X, Is.EqualTo(3));
            Assert.That(map.Player.Position.Y, Is.EqualTo(4));
        }

        // ==================== Clone (глубокая копия) ====================

        [Test]
        public void Clone_CellsAreIndependent()
        {
            Map map = new Map(3, 3);
            map.SetCell(0, 0, CellType.Wall);
            Map copy = map.Clone();

            copy.SetCell(0, 0, CellType.Lava);

            Assert.That(map.GetCell(0, 0).Type, Is.EqualTo(CellType.Wall));
            Assert.That(copy.GetCell(0, 0).Type, Is.EqualTo(CellType.Lava));
        }

        [Test]
        public void Clone_PlayerIsIndependent()
        {
            Map map = new Map(3, 3);
            map.PlacePlayer(0, 0);
            Map copy = map.Clone();

            copy.MovePlayer(2, 2);

            Assert.That(map.Player.Position.X, Is.EqualTo(0));
            Assert.That(map.Player.Position.Y, Is.EqualTo(0));
            Assert.That(copy.Player.Position.X, Is.EqualTo(2));
        }

        [Test]
        public void Clone_CopiesPlayerPosition()
        {
            Map map = new Map(3, 3);
            map.PlacePlayer(1, 2);
            Map copy = map.Clone();

            Assert.That(copy.Player.IsPlaced, Is.True);
            Assert.That(copy.Player.Position.X, Is.EqualTo(1));
            Assert.That(copy.Player.Position.Y, Is.EqualTo(2));
        }

        // ==================== Восстановление снимка ====================

        [Test]
        public void RestoreSnapshot_ReplacesMapState()
        {
            Map map = new Map(3, 3);
            map.SetCell(0, 0, CellType.Wall);
            Map snapshot = map.Clone();

            map.SetCell(0, 0, CellType.Lava);
            map.SetCell(1, 1, CellType.Water);

            map = snapshot.Clone();

            Assert.That(map.GetCell(0, 0).Type, Is.EqualTo(CellType.Wall));
            Assert.That(map.GetCell(1, 1).Type, Is.EqualTo(CellType.Ground));
        }

        [Test]
        public void Snapshot_IsUnaffectedByLaterMapChanges()
        {
            Map map = new Map(3, 3);
            map.SetCell(2, 2, CellType.Wall);
            Map snapshot = map.Clone();

            map.SetCell(2, 2, CellType.Lava);
            map.SetCell(0, 0, CellType.Water);

            Assert.That(snapshot.GetCell(2, 2).Type, Is.EqualTo(CellType.Wall));
            Assert.That(snapshot.GetCell(0, 0).Type, Is.EqualTo(CellType.Ground));
        }

        // ==================== Render ====================

        [Test]
        public void Render_UsesCorrectSymbols()
        {
            Map map = new Map(4, 1);
            map.SetCell(0, 0, CellType.Ground);
            map.SetCell(1, 0, CellType.Wall);
            map.SetCell(2, 0, CellType.Water);
            map.SetCell(3, 0, CellType.Lava);

            Assert.That(map.Render(), Is.EqualTo(".#~^"));
        }

        [Test]
        public void Render_ShowsPlayerOverCell()
        {
            Map map = new Map(3, 3);
            map.SetCell(1, 1, CellType.Water);
            map.PlacePlayer(1, 1);

            string[] lines = map.Render().Split('\n');
            Assert.That(lines[1][1], Is.EqualTo('P'));
        }

        [Test]
        public void Render_HasCorrectSize()
        {
            Map map = new Map(5, 4);
            string[] lines = map.Render().Split('\n');
            Assert.That(lines.Length, Is.EqualTo(4));
            Assert.That(lines[0].Length, Is.EqualTo(5));
        }
    }
}