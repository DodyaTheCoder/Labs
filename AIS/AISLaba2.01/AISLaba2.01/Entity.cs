using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public abstract class Entity {
        private int _id;
        protected static int _total_entities = 0;
        protected int _X;
        protected int _Y;

        public Entity((int,int) xy) {
            _X = xy.Item1;
            _Y = xy.Item2;
            _id = _total_entities;
            _total_entities++;
        }

        public virtual void MoveTo((int, int) xy) {
            _X = xy.Item1;
            _Y = xy.Item2;
        }

        public int GetId() {
            return _id;
        }

        public (int, int) GetPos() {
            return (_X, _Y);
        }
    }
}
