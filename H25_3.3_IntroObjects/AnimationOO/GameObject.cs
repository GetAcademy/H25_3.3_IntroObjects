namespace H25_3._3_IntroObjects.AnimationOO
{
    internal class GameObject
    {
        public int Col;
        public int Row;
        public int RowSpeed;
        public string Text;
        public ConsoleColor TextColor;
        public ConsoleColor BackColor;

        public void WriteAndUpdate()
        {
            Write();
            Update();
        }

        public void Write()
        {
            if (Row > 0)
            {
                MyConsole.Write(Text, Col, Row, TextColor, BackColor);
            }
        }

        public void Update()
        {
            Row += RowSpeed;
            RowSpeed++; // = gravitasjon
            if (Row >= Console.BufferHeight - 1)
            {
                Row = Console.BufferHeight - 1;
                RowSpeed = -6;
            }
        }
    }
}
