using NUnit.Framework;
using Sem1Lab06;
using System.Collections.Generic;
using System.IO;

namespace Sem1Lab06Tests
{
    [TestFixture]
    public class ExampleTests
    {
        [Test]
        public void BuildHorizontalBar_ZeroValue_AllDots()
        {
            string bar = Program.BuildHorizontalBar(0, 20);
            Assert.That(bar, Is.EqualTo("...................."));
        }

        [Test]
        public void BuildHorizontalBar_FullValue_AllHashes()
        {
            string bar = Program.BuildHorizontalBar(100, 20);
            Assert.That(bar, Is.EqualTo("####################"));
        }

        [Test]
        public void BuildHorizontalBar_Half_ShouldBeHalfFilled()
        {
            string bar = Program.BuildHorizontalBar(50, 20);
            Assert.That(bar, Is.EqualTo("##########.........."));
        }

        [Test]
        public void BuildHorizontalBar_RoundsCorrectly()
        {
            // 33% от 20 = 6.6, округляем до 7
            string bar = Program.BuildHorizontalBar(33, 20);
            Assert.That(bar, Is.EqualTo("#######............."));
        }

        [Test]
        public void GetAggregatedValues_Scale1_ReturnsLast20()
        {
            var history = new List<int> { 10, 20, 30, 40, 50 };
            var result = Program.GetAggregatedValues(history, 1);

            Assert.That(result.Count, Is.EqualTo(20));
            Assert.That(result[15], Is.EqualTo(10));
            Assert.That(result[16], Is.EqualTo(20));
            Assert.That(result[19], Is.EqualTo(50));
            Assert.That(result[0], Is.EqualTo(-1)); // Пустые слоты заполнены -1
        }

        [Test]
        public void GetAggregatedValues_Scale2_AveragesPairs()
        {
            // 10,20 -> 15
            // 30,40 -> 35
            // 50,60 -> 55
            var history = new List<int> { 10, 20, 30, 40, 50, 60 };
            var result = Program.GetAggregatedValues(history, 2);

            Assert.That(result[17], Is.EqualTo(15));
            Assert.That(result[18], Is.EqualTo(35));
            Assert.That(result[19], Is.EqualTo(55));
        }

        [Test]
        public void GetAggregatedValues_EmptyHistory_ReturnsAllMinusOne()
        {
            var history = new List<int>();
            var result = Program.GetAggregatedValues(history, 10);

            foreach (var val in result)
            {
                Assert.That(val, Is.EqualTo(-1));
            }
        }

        [Test]
        public void LoadMeasurements_ReadsFileCorrectly()
        {
            string path = "measurements_test.txt";
            File.WriteAllText(path, "10|20|30\n40|50|60\n");

            Program.LoadMeasurements(path);

            Assert.That(Program.CpuHistory.Count, Is.EqualTo(2));
            Assert.That(Program.CpuHistory[0], Is.EqualTo(10));
            Assert.That(Program.RamHistory[1], Is.EqualTo(50));
            Assert.That(Program.TempHistory[1], Is.EqualTo(60));

            File.Delete(path);
        }
    }
}
