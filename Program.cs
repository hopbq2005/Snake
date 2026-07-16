public class Program
{
    static int width = 40;

    static int height = 20;

    static int score = 0;

    static int offsetX = 2;
    static int offsetY = 1;

    static List<(int x, int y)> snake = new List<(int x, int y)>();
    static (int x, int y) food;
    static int dx = 1, dy = 0;
    static Random rand = new Random();

    static (int x, int y) lastTail = (-1, -1);
    static (int x, int y)? previousFood;
    static bool foodUpdated = false;

    public static void Main(string[] args)
    {
        Console.CursorVisible = false;
        InitializeGame();
        RenderInitialScene();
        GameLoop();
    }
    static void InitializeGame()
    {
        snake.Clear();
        snake.Add((5, 5));
        snake.Add((4, 5));
        snake.Add((3, 5));
        SpawnFood();
    }
    static void GameLoop()
    {
        while (true)
        {
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;
                ChangeDirection(key);
            }

            MoveSnake();

            if (CheckCollision())
            {
                Console.SetCursorPosition(offsetX, offsetY + height + 1);
                Console.WriteLine("Game Over!");
                Console.WriteLine($"Final Score: {score}");
                break;
            }

            Draw();
            System.Threading.Thread.Sleep(100);
        }
    }

    private static void MoveSnake()
    {
        var head = snake[0];
        var newHead = (head.x + dx, head.y + dy);
        var currentTail = snake.Last();

        if (newHead == food)
        {
            score += 10;
            snake.Insert(0, newHead);
            previousFood = food;
            SpawnFood();
            foodUpdated = true;
            lastTail = (-1, -1);
        }
        else
        {
            snake.Insert(0, newHead);
            snake.RemoveAt(snake.Count - 1);
            lastTail = currentTail;
        }
    }

    private static void ChangeDirection(ConsoleKey key)
    {
        if (key == ConsoleKey.W && dy != 1) { dx = 0; dy = -1; }
        if (key == ConsoleKey.S && dy != -1) { dx = 0; dy = 1; }
        if (key == ConsoleKey.A && dx != 1) { dx = -1; dy = 0; }
        if (key == ConsoleKey.D && dx != -1) { dx = 1; dy = 0; }
    }

    static void SpawnFood()
    {
        food = (rand.Next(1, width - 1), rand.Next(1, height - 1));
    }
    static bool CheckCollision()
    {
        var head = snake[0];
        if(head.x <= 0 || head.x >= width - 1 || head.y <= 0 || head.y >= height - 1)
            return true;
        for (int i = 1; i < snake.Count; i++)
        {
            if (snake[i] == head)
                return true;
        }
        return false;
    }
    static void RenderInitialScene()
    {
        Console.Clear();
        DrawBorder();
        foreach (var part in snake)
        {
            DrawAt(part, '0');
        }
        DrawAt(food, '*');
        DrawScore();
    }

    static void Draw()
    {
        if (lastTail.x >= 0)
        {
            DrawAt(lastTail, ' ');
        }

        if (foodUpdated && previousFood.HasValue)
        {
            DrawAt(previousFood.Value, ' ');
        }

        DrawAt(snake[0], '0');
        if (foodUpdated)
        {
            DrawAt(food, '*');
            foodUpdated = false;
            previousFood = null;
        }

        DrawScore();
    }

    static void DrawBorder()
    {
        for (int x = 0; x < width; x++)
        {
            var c = x % 2 == 0 ? '#' : ' ';
            DrawAt((x, 0), c);
            DrawAt((x, height - 1), c);
        }

        for (int y = 1; y < height - 1; y++)
        {
            DrawAt((0, y), '#');
            DrawAt((width - 1, y), '#');
        }
    }

    static void DrawAt((int x, int y) position, char c)
    {
        Console.SetCursorPosition(position.x + offsetX, position.y + offsetY);
        Console.Write(c);
    }

    static void DrawScore()
    {
        Console.SetCursorPosition(offsetX, offsetY + height);
        Console.Write($"Score: {score}".PadRight(width));
    }
}