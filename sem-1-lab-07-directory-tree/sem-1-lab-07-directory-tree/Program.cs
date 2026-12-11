using System;
using System.Collections.Generic;
using System.IO;

namespace Sem1Lab07
{
    public class Program
    {
        private static int _lineIndex;
        private static int _depth;
        private static string[] _lines = null!;

        private static void Main()
        {
            _lines = File.ReadAllLines("tree.txt");
            Console.WriteLine(_lines[0]);
            _lineIndex = 1;
            PrintTree();
            Console.ReadLine();
        }

        public static void PrintTree()
        {
            while (_lineIndex < _lines.Length)
            {
                string line = _lines[_lineIndex].Trim();

                if (line == "")
                {
                    _lineIndex++;
                    continue;
                }

                if (line == "END")
                {
                    _depth--;
                    _lineIndex++;
                    return;
                }

                if (line.StartsWith("BEGIN "))
                {
                    string name = line.Substring(6);
                    Console.Write(GetIndent());
                    Console.WriteLine("├─" + name);
                    _depth++;
                    _lineIndex++;
                    PrintTree();
                }
                else
                {
                    _lineIndex++;
                }
            }
        }

        private static string GetIndent()
        {
            string result = "";
            for (int i = 0; i < _depth; i++)
            {
                result += "│ ";
            }
            return result;
        }

        // Версия для юнит-тестов: возвращает дерево строкой
        public static string BuildTree(string[] lines)
        {
            _lines = lines;
            _lineIndex = 1;
            _depth = 0;

            var output = new List<string>();
            output.Add(lines[0]);

            BuildTreeRecursive(output);
            return string.Join(Environment.NewLine, output);
        }

        private static void BuildTreeRecursive(List<string> output)
        {
            while (_lineIndex < _lines.Length)
            {
                string line = _lines[_lineIndex].Trim();

                if (line == "")
                {
                    _lineIndex++;
                    continue;
                }

                if (line == "END")
                {
                    _depth--;
                    _lineIndex++;
                    return;
                }

                if (line.StartsWith("BEGIN "))
                {
                    string name = line.Substring(6);
                    output.Add(GetIndent() + "├─" + name);
                    _depth++;
                    _lineIndex++;
                    BuildTreeRecursive(output);
                }
                else
                {
                    _lineIndex++;
                }
            }
        }
    }
}
