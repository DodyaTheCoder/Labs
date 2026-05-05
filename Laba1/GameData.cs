using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Лаба1
{
    internal class GameData {
        public byte numcards;
        public DrawPhase drawPhase;
        public float PlayerHp = 100;
        public float EnemyHp = 100;
        public float MaxHp = 100;
        public float BaseAttack;
        public bool shouldRenderEnemyInv;

        public GameData(byte num, DrawPhase phase, float MaxHp, float BaseAttack, bool shouldornot) { 
            numcards = num;
            drawPhase = phase;
            this.PlayerHp = this.EnemyHp = this.MaxHp = MaxHp;
            this.BaseAttack = BaseAttack;
            shouldRenderEnemyInv = shouldornot;
        }
    }
}
