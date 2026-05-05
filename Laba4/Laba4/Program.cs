namespace Laba4
{
    internal class Program
    {
        public static void Main() {
            Console.CursorVisible = false;
            RecipeManager.RegisterRecipes();
            GameLogic.MainCycle();
        }
    }
}