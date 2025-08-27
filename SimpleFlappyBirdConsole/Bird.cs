namespace SimpleFlappyBirdConsole
{
    internal class Bird
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        private double velocity;

        public Bird(int x, int y)
        {
            X = x;
            Y = y;
            Width = 2;
            Height = 1;
            velocity = 0;
        }

        public void Jump()
        {
            velocity = -4;
        }

        public void Update()
        {
            velocity += 0.8; // Tyngdekraft
            Y += (int)velocity;

            // Begrens fuglen til skjermen
            if (Y < 0) Y = 0;
        }

        public void Draw()
        {
            Console.SetCursorPosition(X, Y);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("██");
            Console.ResetColor();
        }
    }
}
