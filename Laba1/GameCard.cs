using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Лаба1
{
    enum CardType {
        [Description("Защита")] DEFA,
        [Description("Атака")] ATTACKO,
        [Description("Саботаж")] AMOGUS,
        [Description("Манёвр уклонения")] DODGE,
        [Description("Боевое построение")] SPARTA,
        [Description("Внутренний контроль")] CIVILWAR };

    internal class Defa : GameCard, IComparable {
        public sbyte Compare<T>(T card) where T : GameCard {
            if (card is Defa) {
                return 0;
            } else if (card is Attacko) {
                return 1;
            } else if (card is Amogus) {
                return -1;
            } else if (card is Dodge) {
                return 0;
            } else if (card is Sparta) {
                return 1;
            } else if (card is CivilWar) {
                return 0;
            } else {
                return 2;
            }
        }

        public override string ToString()
        {
            return "Защита";
        }
    }

    internal class Attacko : GameCard, IComparable
    {
        public sbyte Compare<T>(T card) where T : GameCard
        {
            if (card is Defa)
            {
                return -1;
            }
            else if (card is Attacko)
            {
                return 0;
            }
            else if (card is Amogus)
            {
                return 1;
            }
            else if (card is Dodge)
            {
                return -1;
            }
            else if (card is Sparta)
            {
                return 0;
            }
            else if (card is CivilWar)
            {
                return 1;
            }
            else
            {
                throw new Exception();
            }
        }

        public override string ToString()
        {
            return "Атака";
        }
    }

    internal class Amogus : GameCard, IComparable
    {
        public sbyte Compare<T>(T card) where T : GameCard
        {
            if (card is Defa)
            {
                return 1;
            }
            else if (card is Attacko)
            {
                return -1;
            }
            else if (card is Amogus)
            {
                return 0;
            }
            else if (card is Dodge)
            {
                return 0;
            }
            else if (card is Sparta)
            {
                return -1;
            }
            else if (card is CivilWar)
            {
                return -1;
            }
            else
            {
                throw new Exception();
            }
        }

        public override string ToString()
        {
            return "Саботаж";
        }
    }

    internal class Dodge : GameCard, IComparable
    {
        public sbyte Compare<T>(T card) where T : GameCard
        {
            if (card is Defa)
            {
                return 0;
            }
            else if (card is Attacko)
            {
                return 1;
            }
            else if (card is Amogus)
            {
                return 0;
            }
            else if (card is Dodge)
            {
                return 0;
            }
            else if (card is Sparta)
            {
                return 1;
            }
            else if (card is CivilWar)
            {
                return 0;
            }
            else
            {
                throw new Exception();
            }
        }

        public override string ToString()
        {
            return "Манёвр уклонения";
        }
    }

    internal class Sparta : GameCard, IComparable
    {
        public sbyte Compare<T>(T card) where T : GameCard
        {
            if (card is Defa)
            {
                return -1;
            }
            else if (card is Attacko)
            {
                return 0;
            }
            else if (card is Amogus)
            {
                return 1;
            }
            else if (card is Dodge)
            {
                return -1;
            }
            else if (card is Sparta)
            {
                return 0;
            }
            else if (card is CivilWar)
            {
                return 1;
            }
            else
            {
                throw new Exception();
            }
        }

        public override string ToString()
        {
            return "Боевое построение";
        }
    }

    internal class CivilWar : GameCard, IComparable
    {
        public sbyte Compare<T>(T card) where T : GameCard
        {
            if (card is Defa)
            {
                return 0;
            }
            else if (card is Attacko)
            {
                return -1;
            }
            else if (card is Amogus)
            {
                return 1;
            }
            else if (card is Dodge)
            {
                return 0;
            }
            else if (card is Sparta)
            {
                return -1;
            }
            else if (card is CivilWar)
            {
                return 0;
            }
            else
            {
                throw new Exception();
            }
        }

        public override string ToString() {
            return "Внутренний контроль";
        }
    }

    internal class GameCard {
        //public CardType Type { get; private set; }

       // public GameCard(CardType type)
        //{
          //  this.Type = type;
        //}
    }

    internal class GameCards {

        public static GameCard[] cards =
        {
            new Defa(),
            new Attacko(),
            new Amogus(),
            new Dodge(),
            new Sparta(),
            new CivilWar()
        };

        public static sbyte[,] comparison = {
                { 0 , 1 , -1 , 0 , 1 , 0 },
                { -1, 0 , 1 , -1 , 0 , 1 },
                { 1 , -1 , 0 , 0 , -1 , -1 },
                { 0 , 1 , 0 , 0 , 1 , 0 },
                { -1 , 0 , 1, -1 , 0 , 1 },
                { 0 , -1 , 1 , 0 , -1 , 0 }
            };
        

        public static string[] UndefinedCard =
            {
                "---------------------------",
                "|                         |",
                "|                         |",
                "|                         |",
                "|                         |",
                "|                         |",
                "|            ?            |",
                "|                         |",
                "|                         |",
                "|                         |",
                "|                         |",
                "|                         |",
                "---------------------------"
            };

        public static string[] AttackCard =
            {
                "---------------------------",
                "|          Атака          |",
                "|                         |",
                "|                         |",
                "|                         |",
                "|                         |",
                "|                         |",
                "|                         |",
                "|                         |",
                "| Снизить манёвренность,  |",
                "|но усилить мощность      |",
                "|орудий                   |",
                "---------------------------"
            };

        public static string[] DefenseCard =
            {
                "---------------------------",
                "|          Защита         |",
                "|                         |",
                "|                         |",
                "|                         |",
                "|                         |",
                "|                         |",
                "|                         |",
                "|                         |",
                "| Снизить манёвренность и |",
                "|отключить орудия, но     |",
                "|раскрыть защитный барбер |",
                "---------------------------"
            };

        public static string[] AmogusCard =
            {
                "---------------------------",
                "|          Саботаж        |",
                "|                         |",
                "|                         |",
                "| Снизить манёвренность,  |",
                "|но потратить ресурсы на  |",
                "|удаленный взлом систем   |",
                "|врага, чтобы не дать ему |",
                "|совершить успешную защиту|",
                "|и пока враг в            |",
                "|растеренности, атаковать |",
                "|во всю мощь              |",
                "---------------------------"
            };

        public static string[] DodgeCard =
            {
                "---------------------------",
                "|    Манёвр  уклонения    |",
                "|                         |",
                "|                         |",
                "|                         |",
                "|                         |",
                "| Повысить манёвренность и|",
                "|прекратить атаки, чтобы  |",
                "|уклониться от атаки      |",
                "|противника. После        |",
                "|использования эта карта  |",
                "|уничтожается             |",
                "---------------------------"
            };

        public static string[] SpartaCard =
            {
                "---------------------------",
                "|    Боевое построение    |",
                "|                         |",
                "|                         |",
                "|                         |",
                "|                         |",
                "|                         |",
                "| Снизить манёвренность,  |",
                "|слегка повысить мощность |",
                "|орудий и защиты, а так же|",
                "| не дать врагу совершить |",
                "|саботаж                  |",
                "---------------------------"
            };

        public static string[] CivilWarCard =
            {
                "---------------------------",
                "|   Внутренний контроль   |",
                "|                         |",
                "|                         |",
                "|                         |",
                "|                         |",
                "| Снизить манёвренность и |",
                "|отключить орудия, но в   |",
                "|случае саботажа, провести|",
                "|контрвзлом и нанести урон|",
                "|вражескому кораблю       |",
                "|изнутри                  |",
                "---------------------------"
            };
    }
}
