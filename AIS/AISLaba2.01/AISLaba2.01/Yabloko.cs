using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Yabloko : DirectionalEntity,ITickng {
        public Yabloko() : base(default, Direction.NULL) { }

        public virtual void Init((int, int) xy) {
            _X = xy.Item1;
            _Y = xy.Item2;
            ChangeDir(Direction.NULL);
        }

        public virtual bool Eat() {
            return true;
        }

        public virtual void Tick() { }
    }
}
