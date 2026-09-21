
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public class SnakeHead : SnakeBody {
        public SnakeHead((int, int) xy, Direction dir) : base(xy, dir) {
            _NextBody = new SnakeBody(this);
        }

        public override void Move2Dir() {
            MoveTo((_X + GetDir().val.Item1, _Y + GetDir().val.Item2));
        }
    }
}
