using System;
using System.IO;

namespace kalori_takip
{
    internal class Program
    {
        static int currentLine;

        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.White;

            while (true)
            {
                ShowMenu();
            }
        }

        static void ShowMenu()
        {
            Console.Clear();
            currentLine = 0; // clearing the screen

            CenterText("====================================");
            CenterText("      CALORIE TRACKING SYSTEM      ");
            CenterText("====================================");

            currentLine += 2;

            CenterText("1 - Start Calculation");
            CenterText("2 - Exit");

            currentLine += 2;

            string choice = AskString("Select an option");

            switch (choice)
            {
                case "1":
                    StartCalculator();
                    break;

                case "2":
                    Console.Clear();
                    currentLine = 0;
                    CenterText("Program closed.");
                    Console.ReadKey();
                    Environment.Exit(0);
                    break;

                default:
                    CenterText("Invalid option!");
                    Console.ReadKey();
                    break;
            }
        }

        static void StartCalculator()
        {
            Console.Clear();
            currentLine = 0; // cursor reset at each screen

            CenterText("====================================");
            CenterText("        CALORIE CALCULATOR         ");
            CenterText("====================================");

            currentLine += 2;

            double weight = AskDouble("Please enter your weight (kg):");
            double height = AskDouble("Please enter your height (cm):");
            int age = AskInt("Please enter your age:");

            char gender;

            while (true)
            {
                string input = AskString("Please enter your gender (M/F):").ToUpper();

                if (input == "M" || input == "F")
                {
                    gender = input[0];
                    break;
                }

                CenterText("Invalid input! Use M or F");
            }

            int steps = AskInt("Daily step count:");
            double stepCalories = weight * steps * 0.0005;
            int calorieTaken = AskInt("How many calories did you take today?:");

            double bmr;

            if (gender == 'M')
            {
                bmr = 10 * weight + 6.25 * height - 5 * age + 5;
            }
            else
            {
                bmr = 10 * weight + 6.25 * height - 5 * age - 161;
            }

            double dailyCalorieNeed = bmr + stepCalories;
            double remainingCalories = dailyCalorieNeed - calorieTaken;
            double dailyLostWeight = remainingCalories / 7700;

            Console.Clear();
            currentLine = 0; // reset result segment

            CenterText("====================================");
            CenterText("             RESULTS               ");
            CenterText("====================================");

            currentLine += 2;

            CenterText($"Daily calorie need : {dailyCalorieNeed:F2} kcal");
            CenterText($"Calorie deficit    : {remainingCalories:F2} kcal");
            CenterText($"Estimated fat loss : {dailyLostWeight:F3} kg/day");

            currentLine++;

            if (remainingCalories > 0)
            {
                CenterText("Status: You are losing weight");
            }
            else
            {
                CenterText("Status: You are gaining weight");
            }

            // SAVE
            string date = DateTime.Now.ToString("yyyy-MM-dd");
            string data = $"{date} | {weight}kg | {height}cm | age:{age} | {gender} | steps:{steps} | kcal:{calorieTaken} | need:{dailyCalorieNeed:F2} | deficit:{remainingCalories:F2}";

            // file path  + create
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string path = Path.Combine(desktopPath, "kalori.txt");

            File.AppendAllText(path, data + Environment.NewLine);

            currentLine += 2;

            CenterText("Saved to Desktop!");
            CenterText(path);

            currentLine += 2;

            CenterText("Press any key to return menu...");
            Console.ReadKey();
        }

        static void CenterText(string text)
        {
            int left = (Console.WindowWidth - text.Length) / 2;
            Console.SetCursorPosition(Math.Max(0, left), currentLine);
            Console.WriteLine(text);
            currentLine++;
        }

        static string AskString(string text)
        {
            CenterText(text);

            string inputText = "> ";
            int left = (Console.WindowWidth - inputText.Length) / 2;

            Console.SetCursorPosition(Math.Max(0, left), currentLine);
            Console.Write(inputText);

            string input = Console.ReadLine();
            currentLine += 2;

            return input ?? string.Empty; // fixing null ref
        }

        static double AskDouble(string text)
        {
            // used tryparse instead of trycatch cause it was bugging  
            while (true)
            {
                if (double.TryParse(AskString(text), out double result))
                {
                    return result;
                }
                CenterText("Invalid input! Please enter a valid number.");
            }
        }

        static int AskInt(string text)
        {
            // used tryparse instead of trycatch cause it was bugging  
            while (true)
            {
                if (int.TryParse(AskString(text), out int result))
                {
                    return result;
                }
                CenterText("Invalid input! Please enter a valid integer.");
            }
        }
    }
}