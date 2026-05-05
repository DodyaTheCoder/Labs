using System;
using System.Collections.Generic;
using System.Text;

namespace Laba4
{
    internal static class Renderer
    {
        public static void RenderMainMenu() {
            RenderButton("Инвентарь");
            RenderButton("Крафт");
            RenderButton("Поиски Ресурсов");
            RenderButton("Пропустить день");
        }

        public static void RenderInventory() { 
            for (int i = 0; i < GameData.PlayerItems.Count(); i++) {
                ItemStack item = GameData.PlayerItems[i];

                RenderButton($"{item.Name}: {item.Count}");
            }
        }

        public static void RenderSearching() {
            RenderButton("Отправиться на поиск железа");
            RenderButton("Отправиться на поиск меди");
            RenderButton("Отправиться на поиск кремния");
            RenderButton("Отправиться на поиск песка");
            RenderButton("Отправиться на поиск растений");
        }

        public static void RenderButton(string text) {
            Console.ForegroundColor = ConsoleColor.White;
            int addshit = GameData.IsCurrentButtChoosed() ? 1 : 0;

            Console.SetCursorPosition(GameData.RenderType == RenderType.LEFTHANDED ? 1-addshit : Console.WindowWidth - text.Length - 3 + addshit,3+3*GameData.ButtCounter);
            
            if (GameData.IsCurrentButtChoosed()) {
                Console.Write('>');
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(text);
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write('<');
            } else Console.Write(text);

            GameData.ButtCounter++;
        }

        public static void RenderRecipe(string text) { 
            Console.ForegroundColor = ConsoleColor.White;
            int addshit = GameData.IsCurrentButtChoosed() ? 1 : 0;
            // тут проблема в том, что я рендерю два листа enough и another, а тут какого-то хуя использую обычный RecipeManager.Recipes
            Console.SetCursorPosition(GameData.RenderType == RenderType.LEFTHANDED ? 1-addshit : Console.WindowWidth - text.Length - 3 + addshit,3+GameData.ButtCounter);
            
            if (GameData.IsCurrentButtChoosed()) {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write('>');
                Console.ForegroundColor = RecipeManager.Recipes[GameData.ChoosedButton].IsEnoughMaterials() ? ConsoleColor.Green : ConsoleColor.White;
                Console.Write(text);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write('<');
                Console.ForegroundColor = ConsoleColor.White;
            } else {
                Console.ForegroundColor = RecipeManager.Recipes[GameData.ButtCounter].IsEnoughMaterials() ? ConsoleColor.Green : ConsoleColor.White;
                Console.Write(text); 
            }

            GameData.ButtCounter++;
        }

        public static void Clear() {
            Console.SetCursorPosition(0, 0);
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Write(new string(' ', Console.WindowHeight*Console.WindowWidth));
        }

        public static void RenderHUD() {
            Console.SetCursorPosition(0, 0);
            Console.WriteLine($"Осталось {GameData.HoursLeft} часов до конца дня");
            Console.WriteLine($"Сытость: {GameData.Saturation}");
        }

        public static void RenderLowSMsg() {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.SetCursorPosition(Console.WindowWidth/2 - 10, Console.WindowHeight/2);
            Console.Write("У ВАС МАЛО НАСЫЩЕНИЯ");
            Console.ResetColor();
        }

        public static void RenderCrafting() {
            List<Recipe> enough = RecipeManager.Recipes.Where(item => item.IsEnoughMaterials()).ToList();
            List<Recipe> another = RecipeManager.Recipes.Where(item => !item.IsEnoughMaterials()).ToList();

            for (int i = 0; i < enough.Count; i++) {
                RenderRecipe($"[{enough[i].Result.Name}]");
            }

            for (int i = 0; i < another.Count; i++) {
                RenderRecipe($"[{another[i].Result.Name}]");
            }
        }
    }
}
