using NUnit.Framework;
using Sem1Lab09;
using System;

namespace Sem1Lab09Tests
{
    [TestFixture]
    public class ExampleTests
    {
        private Character CreateTestCharacter()
        {
            return new Character("Hero", "Warrior", 100, 1, 0, 50, 15, 10);
        }

        // ==================== Конструктор и инкапсуляция ====================

        [Test]
        public void Constructor_Throws_WhenNameIsEmpty()
        {
            Assert.Throws<ArgumentException>(() =>
                new Character("", "Warrior", 100, 1, 0, 50, 15, 10));
        }

        [Test]
        public void Constructor_Throws_WhenMaxHealthIsNegative()
        {
            Assert.Throws<ArgumentException>(() =>
                new Character("Hero", "Warrior", -10, 1, 0, 50, 15, 10));
        }

        // ==================== Здоровье ====================

        [Test]
        public void TakeDamage_ReducesHealth()
        {
            var hero = CreateTestCharacter();
            hero.TakeDamage(30);
            Assert.That(hero.Health, Is.EqualTo(70));
        }

        [Test]
        public void TakeDamage_CannotGoBelowZero()
        {
            var hero = CreateTestCharacter();
            hero.TakeDamage(150);
            Assert.That(hero.Health, Is.EqualTo(0));
        }

        [Test]
        public void TakeDamage_Throws_WhenAmountIsNegative()
        {
            var hero = CreateTestCharacter();
            Assert.Throws<ArgumentException>(() => hero.TakeDamage(-5));
        }

        [Test]
        public void Heal_IncreasesHealth()
        {
            var hero = CreateTestCharacter();
            hero.TakeDamage(50);
            hero.Heal(20);
            Assert.That(hero.Health, Is.EqualTo(70));
        }

        [Test]
        public void Heal_CannotGoAboveMaxHealth()
        {
            var hero = CreateTestCharacter();
            hero.TakeDamage(10);
            hero.Heal(50);
            Assert.That(hero.Health, Is.EqualTo(100));
        }

        [Test]
        public void Heal_Throws_WhenAmountIsNegative()
        {
            var hero = CreateTestCharacter();
            Assert.Throws<ArgumentException>(() => hero.Heal(-10));
        }

        // ==================== Золото ====================

        [Test]
        public void SpendGold_ReducesGold()
        {
            var hero = CreateTestCharacter();
            hero.SpendGold(20);
            Assert.That(hero.Gold, Is.EqualTo(30));
        }

        [Test]
        public void SpendGold_Throws_WhenNotEnoughGold()
        {
            var hero = CreateTestCharacter();
            Assert.Throws<InvalidOperationException>(() => hero.SpendGold(100));
        }

        [Test]
        public void SpendGold_Throws_WhenAmountIsNegative()
        {
            var hero = CreateTestCharacter();
            Assert.Throws<ArgumentException>(() => hero.SpendGold(-5));
        }

        [Test]
        public void AddGold_IncreasesGold()
        {
            var hero = CreateTestCharacter();
            hero.AddGold(25);
            Assert.That(hero.Gold, Is.EqualTo(75));
        }

        [Test]
        public void AddGold_Throws_WhenAmountIsNegative()
        {
            var hero = CreateTestCharacter();
            Assert.Throws<ArgumentException>(() => hero.AddGold(-10));
        }

        // ==================== Опыт и Уровень ====================

        [Test]
        public void AddExperience_IncreasesExperience()
        {
            var hero = CreateTestCharacter();
            hero.AddExperience(50);
            Assert.That(hero.Experience, Is.EqualTo(50));
        }

        [Test]
        public void AddExperience_Throws_WhenAmountIsNegative()
        {
            var hero = CreateTestCharacter();
            Assert.Throws<ArgumentException>(() => hero.AddExperience(-10));
        }

        [Test]
        public void LevelUp_IncreasesLevel()
        {
            var hero = CreateTestCharacter();
            hero.LevelUp();
            Assert.That(hero.Level, Is.EqualTo(2));
        }

        // ==================== Инвентарь ====================

        [Test]
        public void AddItem_AddsToList()
        {
            var hero = CreateTestCharacter();
            hero.AddItem("Sword");
            Assert.That(hero.Inventory, Contains.Item("Sword"));
        }

        [Test]
        public void AddItem_Throws_WhenItemIsEmpty()
        {
            var hero = CreateTestCharacter();
            Assert.Throws<ArgumentException>(() => hero.AddItem(""));
        }

        [Test]
        public void RemoveItem_RemovesFromList()
        {
            var hero = CreateTestCharacter();
            hero.AddItem("Sword");
            hero.RemoveItem("Sword");
            Assert.That(hero.Inventory, Does.Not.Contain("Sword"));
        }

        [Test]
        public void RemoveItem_Throws_WhenItemNotFound()
        {
            var hero = CreateTestCharacter();
            Assert.Throws<InvalidOperationException>(() => hero.RemoveItem("Axe"));
        }
    }
}
