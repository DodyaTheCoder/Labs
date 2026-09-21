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
    }
}
