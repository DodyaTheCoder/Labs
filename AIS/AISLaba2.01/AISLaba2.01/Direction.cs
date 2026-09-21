using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Model
{
    public class Direction {
        public readonly static Direction NULL = new Direction((0,0));

        public (int, int) val;
        public Direction((int,int) xy) {
            val = xy;
        }

        public Direction(string d) { 
            switch(d) {
                case "up":
                    val = (0, 1);
                    break;
                case "down":
                    val = (0, -1);
                    break;
                case "right":
                    val = (1, 0);
                    break;
                case "left":
                    val = (-1, 0);
                    break;
                default: 
                    throw new ArgumentException("Долбаеб");
            }
        }

        public static Direction From2Points((int, int) xy1, (int, int) xy2) {
            (int, int) xyret = (xy2.Item1 - xy1.Item1, xy2.Item2 - xy1.Item2);
            if (xyret.Item1 < -1) {
                xyret = (1, 0);
            } else if (xyret.Item2 < -1) {
                xyret = (0, 1);
            } else if (xyret.Item1 > 1) {
                xyret = (-1, 0);
            } else if (xyret.Item2 > 1) {
                xyret = (0, -1);
            }

            Direction ret = new Direction(xyret);
            return ret;
        }

        public static Direction operator -(Direction d) {
            return new Direction((-d.val.Item1, -d.val.Item2));
        }
    }
}
