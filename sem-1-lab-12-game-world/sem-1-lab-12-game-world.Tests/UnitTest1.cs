using NUnit.Framework;
using sem_1_lab_12_game_world;
using System.Numerics;

namespace Sem1Lab12Tests
{
    [TestFixture]
    public class ExampleTests
    {
        // ==================== Player ====================

        [Test]
        public void Player_TakeDamage_ClampsToZero()
        {
            var player = new Player();
            player.TakeDamage(50);
            Assert.That(player.Health, Is.EqualTo(0));
        }

        [Test]
        public void Player_Heal_ClampsToMax()
        {
            var player = new Player();
            player.TakeDamage(20); // 10
            player.Heal(50);       // 30
            Assert.That(player.Health, Is.EqualTo(30));
        }

        // ==================== GameObjects ====================

        [Test]
        public void Monster_DealsDamage()
        {
            var player = new Player();
            var monster = new Monster();

            monster.Interact(player);

            Assert.That(player.Health, Is.EqualTo(20));
        }

        [Test]
        public void Campfire_HealsPlayer()
        {
            var player = new Player();
            player.TakeDamage(10); // 20
            var campfire = new Campfire();

            campfire.Interact(player);

            Assert.That(player.Health, Is.EqualTo(25));
        }

        [Test]
        public void Chest_ChangesStateAndSymbol()
        {
            var player = new Player();
            var chest = new Chest();

            Assert.That(chest.MapSymbol, Is.EqualTo('C'));

            string firstResult = chest.Interact(player);
            Assert.That(firstResult, Does.Contain("открыт"));
            Assert.That(chest.MapSymbol, Is.EqualTo('c'));

            string secondResult = chest.Interact(player);
            Assert.That(secondResult, Does.Contain("уже открыт"));
        }

        [Test]
        public void Trap_TriggersOnce()
        {
            var player = new Player();
            var trap = new Trap();

            Assert.That(trap.MapSymbol, Is.EqualTo('T'));

            string firstResult = trap.Interact(player);
            Assert.That(firstResult, Does.Contain("сработала"));
            Assert.That(player.Health, Is.EqualTo(15));

            string secondResult = trap.Interact(player);
            Assert.That(secondResult, Does.Contain("уже сработала"));
            Assert.That(player.Health, Is.EqualTo(15));
        }

        // ==================== World ====================

        [Test]
        public void World_LoadsObjectsAndPlayer()
        {
            var world = new World("world.txt");

            Assert.That(world.Player, Is.Not.Null);
            // В зависимости от вашего world.txt, координаты игрока и объектов могут отличаться
            // Эти проверки предполагают, что в файле есть стены и объекты
            Assert.That(world.Width, Is.GreaterThan(0));
            Assert.That(world.Height, Is.GreaterThan(0));
            Assert.That(world.FindAt(0, 0), Is.Null); // Обычно (0,0) стена или пустая клетка
        }
    }
}