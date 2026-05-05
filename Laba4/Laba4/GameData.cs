using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Laba4
{
    enum RenderType { RIGHTHANDED, LEFTHANDED }
    internal static class GameData
    {
        public static string GameStage { get; set; } = "Main";
        public static int ChoosedButton {  get; set; } = 0;
        public static int ButtCounter { get; set; } = 0;
        public static RenderType RenderType { get; set; } = RenderType.LEFTHANDED;
        public static int Saturation { get; set; } = 50;
        public static int HoursLeft { get; set; } = 16;
        public static List<ItemStack> PlayerItems { get; set; } = [];
        public static Random rnd = new Random();

        public static bool IsCurrentButtChoosed() { 
            return ButtCounter == ChoosedButton;
        }
    }
}
