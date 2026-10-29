using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public static class GlobalInformation {
        public static Random rnd = new Random();
        public static int gameWidth = 20;
        public static int gameHeight = 20;
        public static int[] FrameBuffer = new int[gameWidth*gameHeight];
        public static bool gaming = true;
        public static Direction SnakeDir = new Direction("up");

        public static Dictionary<Type, int> Converter = new Dictionary<Type, int> { { typeof(Yabloko), 1 }, { typeof(SnakeBody), 2 }, { typeof(SnakeHead), 3 } };

        public static bool stopped = false;
        public static int score = 0;
    }
}
