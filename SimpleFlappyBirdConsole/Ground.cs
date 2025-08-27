namespace SimpleFlappyBirdConsole
{
    internal class Ground
    {
        public int Y { get; set; }
        public int Width { get; set; }

        public Ground(int y, int width)
        {
            Y = y;
            Width = width;
        }

        public void Draw()
        {
            Console.SetCursorPosition(0, Y);
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            for (int i = 0; i < Width; i++)
            {
                Console.Write("═");
            }
            Console.ResetColor();
        }

        public bool CheckCollision(Bird bird)
        {
            return bird.Y + bird.Height >= Y;
        }
    }
}
