using NUnit.Framework;
using Sem1Lab07;
using System;

namespace Sem1Lab07Tests
{
    [TestFixture]
    public class ExampleTests
    {
        [Test]
        public void BuildTree_SimpleNested_ReturnsCorrectIndent()
        {
            string[] lines =
            {
                "A",
                "BEGIN B",
                "BEGIN C",
                "END",
                "BEGIN D",
                "END",
                "END",
                "BEGIN E",
                "END"
            };

            string result = Program.BuildTree(lines);
            string expected =
                "A" + Environment.NewLine +
                "├─B" + Environment.NewLine +
                "│ ├─C" + Environment.NewLine +
                "│ └─D" + Environment.NewLine +
                "└─E";

            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void BuildTree_SingleChild_NoExtraIndent()
        {
            string[] lines =
            {
                "Root",
                "BEGIN Child",
                "END"
            };

            string result = Program.BuildTree(lines);
            string expected =
                "Root" + Environment.NewLine +
                "├─Child";

            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void BuildTree_ThreeLevels_IndentIncreases()
        {
            string[] lines =
            {
                "A",
                "BEGIN B",
                "BEGIN C",
                "BEGIN D",
                "END",
                "END",
                "END"
            };

            string result = Program.BuildTree(lines);
            string expected =
                "A" + Environment.NewLine +
                "├─B" + Environment.NewLine +
                "│ ├─C" + Environment.NewLine +
                "│ │ ├─D";

            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void BuildTree_EmptyFile_ReturnsFirstLineOnly()
        {
            string[] lines = { "Root" };
            string result = Program.BuildTree(lines);
            Assert.That(result, Is.EqualTo("Root"));
        }

        [Test]
        public void BuildTree_DoesNotThrow_OnEmptyLines()
        {
            string[] lines =
            {
                "A",
                "",
                "BEGIN B",
                "",
                "END"
            };

            Assert.DoesNotThrow(() => Program.BuildTree(lines));
        }
    }
}
