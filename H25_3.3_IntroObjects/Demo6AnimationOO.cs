using H25_3._3_IntroObjects.AnimationOO;

namespace H25_3._3_IntroObjects
{
    internal class Demo6AnimationOO
    {
        public static void Run()
        {
            var gameObjects = new GameObject[]
            {

                new GameObject
                {
                    Col = 17,
                    Row = 15,
                    RowSpeed = 0,
                    Text = "Per",
                    TextColor = ConsoleColor.Red,
                    BackColor = ConsoleColor.DarkGreen,
                },
                new GameObject
                {
                    Col = 7,
                    Row = 20,
                    RowSpeed = 0,
                    Text = "Terje",
                    TextColor = ConsoleColor.Cyan,
                    BackColor = ConsoleColor.DarkBlue,
                }
            };

            while (true)
            {
                Console.Clear();
                foreach (var gameObject in gameObjects)
                {
                    gameObject.WriteAndUpdate();
                }

                Thread.Sleep(100);
            }
        }
    }
}
