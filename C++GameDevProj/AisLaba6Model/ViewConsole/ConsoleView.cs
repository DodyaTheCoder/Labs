using Shared;

namespace ViewConsole
{
    public class ConsoleView : IView
    {
        public int RenderChooseScene(List<string> listik) {
            int mous = 0;

            while (true) {
                for (int i = 0; i < listik.Count; i++) { 
                    if (i == mous) {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"[{listik[i]}]");
                    } else {
                        Console.WriteLine($" {listik[i]}");
                    }
                    Console.ResetColor();
                }
                
                ConsoleKey key = Console.ReadKey(false).Key;

                ClearAll();

                if (key == ConsoleKey.DownArrow) {
                    mous = mous < listik.Count - 1 ? mous+1 : 0;
                } else if (key == ConsoleKey.UpArrow) {
                    mous = mous > 0 ? mous-1 : listik.Count-1;
                } else if (key == ConsoleKey.Enter) {
                    break;
                }
            }

            return mous;
        }

        public void ShowInfo(string info) {
            Console.WriteLine($"{info}\nНажмите любую кнопку, чтобы продолжить");
            Console.ReadKey(false);
            ClearAll();
        }

        public T RenderInputScene<T>(string desc) where T : IParsable<T> {
            while (true) { 
                Console.Write($"{desc}: ");
                string? inp = Console.ReadLine();

                ClearAll();

                if (T.TryParse(inp, null, out T? res)) {
                    return res;
                }

                Console.WriteLine("Некорректный ввод, пробуй еще");
            }
        }

        public void Init() { }

        private void ClearAll()
        {
            Console.Clear();
            Console.Write("\x1b[3J\x1b[1;1H");
        }
    }
}
