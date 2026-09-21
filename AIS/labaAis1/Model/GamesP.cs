using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model {

    //<summary>
    //Это класс отдельной сессии, конкретного игрока из игры dota 2, с ее свойствами (NickName - ник игрока чью игру мы рассматриваем, HeroName - имя героя на котором играл человек, KDA - Kills Deaths Assists, GameTime - сколько шла игра по времени)
    //</summary>
    public class GameP {
        public string NickName { get; set; }

        public string HeroName { get; set; }

        public List<byte> KDA { get; set; }

        public float GameTime { get; set; }
    }
}
