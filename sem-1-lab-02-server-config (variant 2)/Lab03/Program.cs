using System;
using System.Globalization;
using System.IO;

namespace sem_1_lab_03_report_generator
{
    public class Program
    {
        public static string BuildReport(string[] lines)
        {
            DateTime eventDate = DateTime.MinValue;
            bool isEventRunning = false;

            string winner = "";
            int winnerPoints = 0;
            string questItem = "";
            string consolation = "";

            int warnings = 0;
            int errors = 0;

            foreach (string line in lines)
            {
                // Начало события
                if (line.Contains("Событие началось:"))
                {
                    isEventRunning = true;

                    string dateStr = line.Substring(0, 10);

                    eventDate = DateTime.ParseExact(
                        dateStr,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture
                    );

                    continue;
                }

                // Конец события
                if (isEventRunning && line.Contains("закрыто"))
                {
                    break;
                }

                // Игнорируем строки вне события
                if (!isEventRunning)
                {
                    continue;
                }

                // Победитель
                if (line.Contains("объявлены победителями"))
                {
                    int messageStart = line.IndexOf("] ") + 2;
                    int winnerEnd = line.IndexOf(
                        " объявлены победителями",
                        messageStart
                    );

                    if (messageStart >= 2 && winnerEnd > messageStart)
                    {
                        winner = line.Substring(
                            messageStart,
                            winnerEnd - messageStart
                        );
                    }
                }

                // Очки победителя
                if (winner != "" &&
                    line.Contains(winner + " получили ") &&
                    line.Contains(" очков события"))
                {
                    string marker = winner + " получили ";
                    int start = line.IndexOf(marker) + marker.Length;
                    int end = line.IndexOf(" очков", start);

                    if (end > start)
                    {
                        string pointsText = line.Substring(
                            start,
                            end - start
                        );

                        int parsedPoints;

                        if (int.TryParse(pointsText, out parsedPoints))
                        {
                            winnerPoints = parsedPoints;
                        }
                    }
                }

                // Ивентовый предмет
                if (winner != "" &&
                    line.Contains(winner + " получили ивентовый предмет:"))
                {
                    string marker = "ивентовый предмет:";
                    int start = line.IndexOf(marker) + marker.Length;

                    questItem = line.Substring(start).Trim();
                }

                // Утешительная награда
                if (line.Contains("утешительную награду:"))
                {
                    int messageStart = line.IndexOf("] ") + 2;
                    int gotIndex = line.IndexOf(" получили");

                    if (messageStart >= 2 && gotIndex > messageStart)
                    {
                        int colonIndex = line.IndexOf(": ", gotIndex);
                        int pointsStart = colonIndex + 2;
                        int pointsEnd = line.IndexOf(
                            " очков",
                            pointsStart
                        );

                        if (colonIndex >= 0 &&
                            pointsStart >= 2 &&
                            pointsEnd > pointsStart)
                        {
                            string teamName = line.Substring(
                                messageStart,
                                gotIndex - messageStart
                            );

                            string pointsText = line.Substring(
                                pointsStart,
                                pointsEnd - pointsStart
                            );

                            consolation =
                                "Утешительная награда " +
                                teamName + ": " +
                                pointsText + " очков";
                        }
                    }
                }

                // Технические счётчики
                if (line.Contains("[Warning]"))
                {
                    warnings++;
                }

                if (line.Contains("[Error]"))
                {
                    errors++;
                }
            }

            string result = "";

            result += "# Итоги события: Восстание Ледяного Пламени\n\n";
            result += "Дата: " +
                eventDate.ToString("dd.MM.yyyy") + "\n";
            result += "Победитель: " + winner + "\n";
            result += "Очки победителя: " + winnerPoints + "\n";
            result += "Ивентовый предмет: " + questItem + "\n";

            if (consolation != "")
            {
                result += consolation + "\n";
            }
            else
            {
                result += "Утешительная награда: \n";
            }

            result += "Предупреждений во время события: " +
                warnings + "\n";
            result += "Ошибок во время события: " + errors;

            return result;
        }

        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string[] lines = File.ReadAllLines("event_server.log");
            string report = BuildReport(lines);
            Console.WriteLine(report);
        }
    }
}