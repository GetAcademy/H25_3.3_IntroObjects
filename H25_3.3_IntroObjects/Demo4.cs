namespace H25_3._3_IntroObjects
{
    internal class Demo4
    {
        public static void Run()
        {
            /*
                let a = {
                    b: {
                        c: [1,2,3]
                    }
                }
             */

            var a = new A
            {
                B = new B
                {
                    C = new int[] { 1, 2, 3 },
                },
            };
        }
    }
}
