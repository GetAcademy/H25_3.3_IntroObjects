using H25_3._3_IntroObjects.AnimationNonOO;

namespace H25_3._3_IntroObjects
{
    internal class Demo5AnimationNonOO
    {
        public static void Run()
        {
            var gameObject = new GameObject
            {
                Col = 7,
                Row = 17,
                RowSpeed = 0,
                Text = "Terje",
                TextColor = ConsoleColor.Cyan,
                BackColor = ConsoleColor.DarkBlue,
            };

            while (true)
            {
                Console.Clear();
                Write(gameObject);
                Update(gameObject);
                Thread.Sleep(100);
            }
        }

        public static void Write(GameObject gameObject)
        {
            if (gameObject.Row > 0)
            {
                MyConsole.Write(gameObject.Text, gameObject.Col,
                    gameObject.Row, gameObject.TextColor, gameObject.BackColor);
            }
        }

        public static void Update(GameObject gameObject)
        {
            gameObject.Row += gameObject.RowSpeed;
            gameObject.RowSpeed++; // = gravitasjon
            if (gameObject.Row >= Console.BufferHeight - 1)
            {
                gameObject.Row = Console.BufferHeight - 1;
                gameObject.RowSpeed = -6;
            }
        }
    }
}
