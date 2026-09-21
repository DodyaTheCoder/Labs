using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SnakeBody : DirectionalEntity {
        public SnakeBody _PrevBody { get; set; }
        protected SnakeBody _NextBody { get; set; }
        public SnakeBody((int, int) xy, Direction dir) : base(xy, dir) { }
        public SnakeBody(SnakeBody prevbody) : base((prevbody._X-prevbody.GetDir().val.Item1,prevbody._Y-prevbody.GetDir().val.Item2), prevbody.GetDir()) { 
            _PrevBody = prevbody;
        }

        public override void Move2Dir(int gW, int gH) {
            base.Move2Dir(gW, gH);
            ChangeDir(Direction.From2Points((_X,_Y), (_PrevBody._X,_PrevBody._Y)));
        }

        public SnakeBody Expand() { 
            if (_NextBody == null) {
                _NextBody = new SnakeBody(this);
                return _NextBody;
            } else {
                return _NextBody.Expand();
            }
        }

        public SnakeBody GetNextBody() {
            return _NextBody;
        }
    }
}
