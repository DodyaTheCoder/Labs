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
            {"up", () => {if (GlobalInformation.SnakeDir.val != (0,1)) { GlobalInformation.SnakeDir = new Direction("down"); }}},
            {"down", () => {if (GlobalInformation.SnakeDir.val != (0,-1)) { GlobalInformation.SnakeDir = new Direction("up"); }}},
            {"left", () => {if (GlobalInformation.SnakeDir.val != (1,0)) { GlobalInformation.SnakeDir = new Direction("left"); }}},
            {"right", () => {if (GlobalInformation.SnakeDir.val != (-1,0)) { GlobalInformation.SnakeDir = new Direction("right"); }}},
            {"space", () => GlobalInformation.stopped = !GlobalInformation.stopped }
        };
    }
}
