namespace SimpleFlappyBirdConsole
{
    internal class Game
    {
        private Bird bird;
        private Obstacle obstacle;
        private Ground ground;
        private int screenWidth;
        private int screenHeight;
        private bool gameOver;
        private bool gameRunning;

        public Game()
        {
            screenWidth = 80;
            screenHeight = 25;

            Console.CursorVisible = false;
            Console.SetWindowSize(screenWidth, screenHeight);
            Console.SetBufferSize(screenWidth, screenHeight);

            bird = new Bird(10, screenHeight / 2);
            obstacle = new Obstacle(screenWidth - 5, screenHeight);
            ground = new Ground(screenHeight - 2, screenWidth);

            gameOver = false;
            gameRunning = true;
        }

        public void Run()
        {
            Console.WriteLine("Trykk SPACE for å hoppe, ESC for å avslutte");
            Console.WriteLine("Trykk en tast for å starte...");
            Console.ReadKey();

            while (gameRunning)
            {
                if (!gameOver)
                {
                    HandleInput();
                    Update();
                    Draw();
                    Thread.Sleep(100); // Kontroller spillhastighet
                }
                else
                {
                    ShowGameOver();
                }
            }
        }

        private void HandleInput()
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Spacebar)
                {
                    bird.Jump();
                }
                else if (key.Key == ConsoleKey.Escape)
                {
                    gameRunning = false;
                }
            }
        }

        private void Update()
        {
            bird.Update();
            obstacle.Update();

            // Lag nytt hinder når det gamle er ute av skjermen
            if (obstacle.IsOffScreen())
            {
                obstacle = new Obstacle(screenWidth - 5, screenHeight);
            }

            // Sjekk kollisjoner
            if (obstacle.CheckCollision(bird) || ground.CheckCollision(bird))
            {
                gameOver = true;
            }
        }

        private void Draw()
        {
            Console.Clear();

            // Tegn alle objekter
            bird.Draw();
            obstacle.Draw();
            ground.Draw();

            // Tegn instruksjoner
            Console.SetCursorPosition(0, 0);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("SPACE = hopp, ESC = avslutt");
            Console.ResetColor();
        }

        private void ShowGameOver()
        {
            Console.Clear();
            Console.SetCursorPosition(screenWidth / 2 - 10, screenHeight / 2);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("GAME OVER!");
            Console.SetCursorPosition(screenWidth / 2 - 15, screenHeight / 2 + 2);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Trykk R for å spille igjen eller ESC for å avslutte");
            Console.ResetColor();

            ConsoleKeyInfo key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.R)
            {
                // Restart spillet
                bird = new Bird(10, screenHeight / 2);
                obstacle = new Obstacle(screenWidth - 5, screenHeight);
                gameOver = false;
            }
            else if (key.Key == ConsoleKey.Escape)
            {
                gameRunning = false;
            }
        }
    }
}
