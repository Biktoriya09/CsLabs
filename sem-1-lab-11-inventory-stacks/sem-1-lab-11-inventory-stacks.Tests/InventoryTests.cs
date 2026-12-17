using Sem1Lab11;

namespace Sem1Lab11Tests
{
    [TestFixture]
    [NonParallelizable]
    public class InventoryTests
    {
        private static List<ItemStack> LoadInventory()
        {
            string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "stacks.txt");
            return Program.LoadStacks(path);
        }

        private static string RunCommands(List<ItemStack> stacks, string commands)
        {
            TextReader oldInput = Console.In;
            TextWriter oldOutput = Console.Out;
            using StringReader input = new StringReader(commands + "\n0\n");
            using StringWriter output = new StringWriter();

            try
            {
                Console.SetIn(input);
                Console.SetOut(output);
                Program.RunMenu(stacks);
                return output.ToString();
            }
            finally
            {
                Console.SetIn(oldInput);
                Console.SetOut(oldOutput);
            }
        }

        [Test]
        public void LoadStacks_ReadsAllInitialItems()
        {
            List<ItemStack> stacks = LoadInventory();

            Assert.That(stacks, Is.EqualTo(new[]
            {
                new ItemStack("Камень", 700),
                new ItemStack("Камень", 500),
                new ItemStack("Факел", 40),
                new ItemStack("Железный слиток", 8)
            }));
        }

        [TestCase("2")]
        [TestCase("6")]
        public void MergeMenu_SameIndex_LeavesBothStacksInPlace(string command)
        {
            List<ItemStack> stacks = LoadInventory();
            ItemStack[] before = stacks.ToArray();

            string output = RunCommands(stacks, command + "\n0\n0\n5");

            Assert.That(output, Does.Contain("Нельзя объединить стопку с самой собой"));
            Assert.That(output, Does.Not.Contain("Максимальный размер стопки:"));
            Assert.That(stacks, Is.EqualTo(before));
            Assert.That(stacks[0], Is.SameAs(before[0]));
            Assert.That(stacks[1], Is.SameAs(before[1]));
        }

        [TestCase("2\n-1")]
        [TestCase("2\n0\n4")]
        [TestCase("2\n0\n2")]
        [TestCase("3\n0\n701")]
        [TestCase("3\n0\n0")]
        [TestCase("4\nx")]
        [TestCase("1\nКамень\n2147483648")]
        [TestCase("6\n0\n1\n0")]
        [TestCase("6\n0\n1\n-5")]
        [TestCase("6\n0\n1\nтекст")]
        public void Menu_InvalidInput_KeepsInventoryAndReturnsToMenu(string commands)
        {
            List<ItemStack> stacks = LoadInventory();
            List<ItemStack> expected = new List<ItemStack>(stacks);
            expected.Add(new ItemStack("Медь", 5));

            // После отказа должна выполниться следующая команда.
            string output = RunCommands(stacks, commands + "\n1\nМедь\n5");

            Assert.That(stacks, Is.EqualTo(expected));
            Assert.That(output, Does.Not.Contain("Index was out of range"));
        }

        [TestCase("0\n1")]
        [TestCase("1\n0")]
        public void MergeMenu_BothOrders_PreservesOtherItems(string indices)
        {
            List<ItemStack> stacks = LoadInventory();

            RunCommands(stacks, "6\n" + indices + "\n999");

            Assert.That(stacks, Is.EqualTo(new[]
            {
                new ItemStack("Факел", 40),
                new ItemStack("Железный слиток", 8),
                new ItemStack("Камень", 999),
                new ItemStack("Камень", 201)
            }));
        }

        [Test]
        public void Menu_CanMergeDifferentStacksWithEqualContents()
        {
            List<ItemStack> stacks = new List<ItemStack>();

            string output = RunCommands(stacks, "1\nКамень\n11\n3\n0\n3\n4\n1\n2\n2\n1\n2");

            Assert.That(output, Does.Contain("Стопки равны."));
            Assert.That(stacks, Is.EqualTo(new[] { new ItemStack("Камень", 5), new ItemStack("Камень", 6) }));
        }

        [Test]
        public void Merge_SameObject_IsRejectedByBothOperations()
        {
            ItemStack stack = new ItemStack("Камень", 7);

            Assert.Throws<InvalidOperationException>(() => { _ = stack + stack; });
            Assert.Throws<InvalidOperationException>(() => ItemStack.SplitWithOverflow(stack, stack, 10));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void SplitWithOverflow_RejectsNonPositiveLimit(int limit)
        {
            ItemStack first = new ItemStack("Камень", 7);
            ItemStack second = new ItemStack("Камень", 5);

            Assert.Throws<ArgumentException>(() => ItemStack.SplitWithOverflow(first, second, limit));
        }

        [Test]
        public void Merge_CountExceedsIntMaxValue_PreservesItemsWithLimit()
        {
            ItemStack first = new ItemStack("Камень", int.MaxValue);
            ItemStack second = new ItemStack("Камень", 1);

            Assert.Throws<InvalidOperationException>(() => { _ = first + second; });
            List<ItemStack> result = ItemStack.SplitWithOverflow(first, second, int.MaxValue);
            Assert.That(result, Is.EqualTo(new[] { first, second }));
        }

        [Test]
        public void Split_AllRemainderGoesToFirstStack()
        {
            List<ItemStack> parts = new ItemStack("Факел", 11).Split(3);

            Assert.That(parts[0].Count, Is.EqualTo(5));
            Assert.That(parts[1].Count, Is.EqualTo(3));
            Assert.That(parts[2].Count, Is.EqualTo(3));
            Assert.That(parts[1], Is.Not.SameAs(parts[2]));
        }
    }
}