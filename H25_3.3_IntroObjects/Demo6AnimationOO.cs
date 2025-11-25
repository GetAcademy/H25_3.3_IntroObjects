using H25_3._3_IntroObjects.AnimationOO;

namespace H25_3._3_IntroObjects
{
    internal class Demo6AnimationOO
    {
        public static void Run()
        {
            //var obj1 = new GameObject();
            //var obj2 = new GameObject();
            //obj1.Init(17, 15, 0, "Per", ConsoleColor.Red, ConsoleColor.DarkGreen);
            //obj2.Init(7, 20, 0, "Per", ConsoleColor.Cyan, ConsoleColor.DarkBlue);


            var gameObjects = new GameObject[]
            {
                new GameObject(17, 15, 0, "Per", ConsoleColor.Red, ConsoleColor.DarkGreen),                
                new GameObject(7, 20, 0, "Per", ConsoleColor.Cyan, ConsoleColor.DarkBlue),
                //new GameObject
                //{
                //    Col = 17,
                //    Row = 15,
                //    RowSpeed = 0,
                //    Text = "Per",
                //    TextColor = ConsoleColor.Red,
                //    BackColor = ConsoleColor.DarkGreen,
                //},
                //new GameObject
                //{
                //    Col = 7,
                //    Row = 20,
                //    RowSpeed = 0,
                //    Text = "Terje",
                //    TextColor = ConsoleColor.Cyan,
                //    BackColor = ConsoleColor.DarkBlue,
                //}
            };

            Console.CursorVisible = false;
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
