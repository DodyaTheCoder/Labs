using BuisnessLogic;

public class Program
{
    private static Logic logica;

    static void Main(string[] args)
    {
        logica = new Logic();
        Console.Clear();
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.CursorVisible = false;

        while (logica.IsGaming())
        {
            HandleInput();
            Console.SetCursorPosition(0, 0);
            int[] frame = logica.GetFrame();
            foreach (int sym in frame)
            {
                if (Console.CursorLeft >= 20)
                {
                    int a = Console.CursorLeft - 20;
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|\n");
                    Console.CursorLeft += a;
                }

                if (sym == 0) { Console.Write(" "); }
                else if (sym == 1) { Console.ForegroundColor = ConsoleColor.Green; Console.Write("•"); }
                else if (sym == 2) { Console.ForegroundColor = ConsoleColor.Red; Console.Write("a"); }
                else if (sym == 3) { Console.ForegroundColor = ConsoleColor.Green; Console.Write("●"); }
            }
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("|\n--------------------");
            Thread.Sleep(250);
        }
    }

    private static void HandleInput() {
        if (Console.KeyAvailable) {
            ConsoleKey k = Console.ReadKey(true).Key;
            logica.Binds[k]?.Invoke();
        }
    }
}