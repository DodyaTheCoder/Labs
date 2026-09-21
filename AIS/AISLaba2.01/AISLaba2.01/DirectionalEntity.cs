using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public abstract class DirectionalEntity : Entity {
        private Direction _dir;
        public DirectionalEntity((int,int) xy, Direction dir) : base(xy) {
            _dir = dir;
        }

        public virtual void Move2Dir() {
            MoveTo((_X+_dir.val.Item1,_Y+_dir.val.Item2));
        }

        public void ChangeDir(Direction ndir) {
            _dir = ndir;
        }

        public Direction GetDir() { 
            return _dir;
        }
    }
}
