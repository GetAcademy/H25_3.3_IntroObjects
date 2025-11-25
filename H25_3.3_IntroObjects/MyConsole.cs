namespace H25_3._3_IntroObjects
{
    internal class MyConsole
    {
        public static string AskForText(string question)
        {
            Console.Write(question);
            return Console.ReadLine()!;
        }

        public static char AskForChar(string question)
        {
            Console.Write(question);
            var consoleKeyInfo = Console.ReadKey();
            Console.WriteLine();
            return consoleKeyInfo.KeyChar;
        }

        public static int AskForInt(string question)
        {
            var answer = AskForText(question);
            return int.Parse(answer);
        }

        public static float AskForFloat(string question)
        {
            var answer = AskForText(question);
            return float.Parse(answer);
        }

        public static bool AskForBool(string question)
        {
            var answer = AskForText(question + "(ja/nei)? ");
            return answer.ToLower() == "ja";
        }

        public static bool? AskForBoolOrNull(string question)
        {
            var answer = AskForText(question + "(ja/nei)? ");
            if (answer.ToLower() == "ja") return true;
            if (answer.ToLower() == "nei") return false;
            return null;
        }

        public static void Write(int col, int row, params string[] texts)
        {
            for (var i = 0; i < texts.Length; i++)
            {
                Write(texts[i], col, row + i);
            }
        }

        public static void Write(string text, int col, int row,
            ConsoleColor foreColor = ConsoleColor.White,
            ConsoleColor backColor = ConsoleColor.Black
            )
        {
            var originalBackgroundColor = Console.BackgroundColor;
            var originalForegroundColor = Console.ForegroundColor;
            Console.BackgroundColor = backColor;
            Console.ForegroundColor = foreColor;
            Console.SetCursorPosition(col, row);
            Console.WriteLine(text);
            Console.BackgroundColor = originalBackgroundColor;
            Console.ForegroundColor = originalForegroundColor;
        }
    }
}
