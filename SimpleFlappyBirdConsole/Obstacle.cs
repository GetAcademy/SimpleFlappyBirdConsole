namespace SimpleFlappyBirdConsole
{
    internal class Obstacle
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int GapY { get; set; }
        public int GapSize { get; set; }

        public Obstacle(int x, int screenHeight)
        {
            X = x;
            Y = 0;
            Width = 2;
            Height = screenHeight - 2; // -2 for bakken
            GapY = screenHeight / 2 - 2; // Sentrer gapet
            GapSize = 6;
        }

        public void Update()
        {
            X -= 1;
        }

        public void Draw()
        {
            Console.ForegroundColor = ConsoleColor.Green;

            // Tegn øvre del av hinderet
            for (int i = 0; i < GapY; i++)
            {
                Console.SetCursorPosition(X, i);
                Console.Write("██");
            }

            // Tegn nedre del av hinderet
            for (int i = GapY + GapSize; i < Height; i++)
            {
                Console.SetCursorPosition(X, i);
                Console.Write("██");
            }

            Console.ResetColor();
        }

        public bool IsOffScreen()
        {
            return X < -Width;
        }

        public bool CheckCollision(Bird bird)
        {
            // Sjekk om fuglen overlapper med hinderet
            bool withinX = bird.X < X + Width && bird.X + bird.Width > X;
            bool withinUpperPart = bird.Y < GapY;
            bool withinLowerPart = bird.Y + bird.Height > GapY + GapSize;

            return withinX && (withinUpperPart || withinLowerPart);
        }
    }
}
