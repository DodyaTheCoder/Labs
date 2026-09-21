using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public class InputHandler {
        public Dictionary<string, Action> key = new Dictionary<string, Action>() { 
            {"up", () => GlobalInformation.SnakeDir = new Direction("down")},
            {"down", () => GlobalInformation.SnakeDir = new Direction("up")},
            {"left", () => GlobalInformation.SnakeDir = new Direction("left")},
            {"right", () => GlobalInformation.SnakeDir = new Direction("right")}
        };
    }
}
