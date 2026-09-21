using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BuisnessLogic
{
    public class Logic
    {
        public Dictionary<ConsoleKey, Action> Binds;
        private string facing = "right";
        private List<GameP> Games = new List<GameP>();
        private int score = 0;
        private bool gaming = true;
        private int[] framebuff = new int[400];
        private List<SnakeBody> snakes = new List<SnakeBody>() { new SnakeBody(10,10), new SnakeBody(10,9) };
        private Dictionary<string, (int,int)> Dirv = new Dictionary<string, (int, int)>() {
            { "top", (0,-1) },
            { "left", (-1,0) },
            { "down", (0,1) },
            { "right", (1,0) }
        };
        private (int, int) yabloko;
        private Random rnd = new Random();

        public Logic() {
            Binds = new Dictionary<ConsoleKey, Action> {
                { ConsoleKey.W, () => facing = "top" },
                { ConsoleKey.A, () => facing = "left" },
                { ConsoleKey.S, () => facing = "down" },
                { ConsoleKey.D, () => facing = "right" }
            };
        }

        //<summary>
        //Добавляет игру в наш список игр
        //</summary>
        //<param name="nick">Ник игрока, которого мы рассматриваем</param>
        //<param name="heroname">Имя героя за которого играл рассматриваемый игрок</param>
        //<param name="kills">Количество убийств, которое совершил игрок за эту игру</param>
        //<param name="deaths">Количество смертей, которое постигло игрока за эту игру</param>
        //<param name="assists">Количество помощей, которое оказал игрок за эжту игру</param>
        //<param name="gametime">Длительность игры в минутах</param>
        public void AddGame(string nick, string heroname, byte kills, byte deaths, byte assists, float gametime) { 
            GameP game2add = new GameP() { 
                NickName = nick,
                HeroName = heroname,
                KDA = new List<byte> { kills, deaths, assists },
                GameTime = gametime
            };
            Games.Add(game2add);
        }

        public string GetAll() {
            string ret = string.Empty;
            foreach (GameP game in Games) {
                ret += "Аболтус " + game.NickName + " в этой сессии играл за " + game.HeroName + " со счетом " + game.KDA[0] + "/" + game.KDA[1] + "/" + game.KDA[2] + " игра длилась " + game.GameTime + " минут\n";
            }
            return ret;
        }

        public bool IsGaming() {
            return gaming;
        }

        public int[] GetFrame() {
            for (int i = snakes.Count()-1; i > 0; i--) {
                snakes[i].x = snakes[i - 1].x;
                snakes[i].y = snakes[i - 1].y;
            }

            snakes[0].x += Dirv[facing].Item1;
            snakes[0].y += Dirv[facing].Item2;
            if (snakes[0].x > 19) snakes[0].x = 0;
            if (snakes[0].x < 0) snakes[0].x = 19;
            if (snakes[0].y > 19) snakes[0].y = 0;
            if (snakes[0].y < 0) snakes[0].y = 19;
            if (framebuff[snakes[0].y*20 + snakes[0].x] == 2) {
                int vecx = snakes[snakes.Count - 1].x - snakes[snakes.Count - 2].x;
                int vecy = snakes[snakes.Count - 1].y - snakes[snakes.Count - 2].y;
                if (vecx > 1) vecx = -1;
                else if (vecx < -1) vecx = 1;
                if (vecy > 1) vecy = -1;
                else if (vecy < -1) vecy = 1;

                snakes.Add(new SnakeBody(snakes[snakes.Count-1].x + vecx,snakes[snakes.Count-1].y + vecy));
                yabloko = (rnd.Next(20), rnd.Next(20));
            }

            framebuff = new int[400];
            for (int i = 1; i < snakes.Count; i++) {
                framebuff[snakes[i].y*20 + snakes[i].x] = 1;
            }
            if (framebuff[snakes[0].y * 20 + snakes[0].x] == 1) gaming = false;
            framebuff[snakes[0].y*20 + snakes[0].x] = 3;

            while (framebuff[yabloko.Item1*20 + yabloko.Item2] != 0) { 
                yabloko = yabloko.Item1+1 <= 20 ? (yabloko.Item1+1, yabloko.Item2) : (0,yabloko.Item2+1);
            }
            framebuff[yabloko.Item1 * 20 + yabloko.Item2] = 2;

            
            return framebuff;
        }
    }
}
