using NUnit.Framework;
using Sem1Lab11;
using System;
using System.Collections.Generic;

namespace Sem1Lab11Tests
{
    [TestFixture]
    public class ExampleTests
    {
        // ==================== Конструктор ====================

        [Test]
        public void Constructor_Throws_WhenCountIsZeroOrNegative()
        {
            Assert.Throws<ArgumentException>(() => new ItemStack("Камень", 0));
            Assert.Throws<ArgumentException>(() => new ItemStack("Камень", -5));
        }

        [Test]
        public void Constructor_Throws_WhenNameIsEmpty()
        {
            Assert.Throws<ArgumentException>(() => new ItemStack("", 10));
        }

        // ==================== Оператор + ====================

        [Test]
        public void OperatorPlus_MergesSameItems()
        {
            var a = new ItemStack("Камень", 25);
            var b = new ItemStack("Камень", 40);

            var result = a + b;

            Assert.That(result.ItemName, Is.EqualTo("Камень"));
            Assert.That(result.Count, Is.EqualTo(65));
        }

        [Test]
        public void OperatorPlus_Throws_WhenDifferentItems()
        {
            var a = new ItemStack("Камень", 25);
            var b = new ItemStack("Факел", 40);

            Assert.Throws<InvalidOperationException>(() => { var _ = a + b; });
        }

        // ==================== Оператор - ====================

        [Test]
        public void OperatorMinus_ReducesCount()
        {
            var stack = new ItemStack("Факел", 100);
            var result = stack - 25;

            Assert.That(result.Count, Is.EqualTo(75));
        }

        [Test]
        public void OperatorMinus_Throws_WhenAmountIsTooLarge()
        {
            var stack = new ItemStack("Факел", 10);
            Assert.Throws<InvalidOperationException>(() => { var _ = stack - 10; });
        }

        // ==================== Операторы == и != ====================

        [Test]
        public void OperatorEquals_ReturnsTrue_ForSameData()
        {
            var a = new ItemStack("Дерево", 50);
            var b = new ItemStack("Дерево", 50);

            Assert.That(a == b, Is.True);
            Assert.That(a != b, Is.False);
        }

        [Test]
        public void OperatorEquals_ReturnsFalse_ForDifferentData()
        {
            var a = new ItemStack("Дерево", 50);
            var b = new ItemStack("Дерево", 51);
            var c = new ItemStack("Камень", 50);

            Assert.That(a == b, Is.False);
            Assert.That(a == c, Is.False);
            Assert.That(a != b, Is.True);
        }

        [Test]
        public void ToString_ReturnsFormattedString()
        {
            var stack = new ItemStack("Железный слиток", 8);
            Assert.That(stack.ToString(), Is.EqualTo("Железный слиток x8"));
        }

        // ==================== Разделение ====================

        [Test]
        public void Split_DividesEvenly()
        {
            var stack = new ItemStack("Факел", 100);
            List<ItemStack> parts = stack.Split(4);

            Assert.That(parts.Count, Is.EqualTo(4));
            Assert.That(parts[0].Count, Is.EqualTo(25));
            Assert.That(parts[3].Count, Is.EqualTo(25));
        }

        [Test]
        public void Split_DistributesRemainderToFirstPart()
        {
            var stack = new ItemStack("Факел", 10);
            List<ItemStack> parts = stack.Split(3);

            // 10 / 3 = 3 (остаток 1) -> 4, 3, 3
            Assert.That(parts[0].Count, Is.EqualTo(4));
            Assert.That(parts[1].Count, Is.EqualTo(3));
            Assert.That(parts[2].Count, Is.EqualTo(3));
        }

        // ==================== Переполнение (доп) ====================

        [Test]
        public void SplitWithOverflow_CreatesMultipleStacks()
        {
            var a = new ItemStack("Камень", 700);
            var b = new ItemStack("Камень", 500);
            int maxSize = 999;

            List<ItemStack> result = ItemStack.SplitWithOverflow(a, b, maxSize);

            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result[0].Count, Is.EqualTo(999));
            Assert.That(result[1].Count, Is.EqualTo(201));
        }
    }
}
