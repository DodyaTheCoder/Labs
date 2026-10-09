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

        public SnakeBody(SnakeBody prevbody, (int, int) xy, Direction dir) : base(xy, dir) { 
            _PrevBody = prevbody;
        }

        /// <summary>
        /// Сдвигает по направлению
        /// </summary>
        /// <param name="gW">Ширина экрана</param>
        /// <param name="gH">Высота экрана</param>
        public override void Move2Dir(int gW, int gH) {
            base.Move2Dir(gW, gH);
            ChangeDir(Direction.From2Points((_X,_Y), (_PrevBody._X,_PrevBody._Y)));
        }

        /// <summary>
        /// Расширяет длину змейки. Если данное тело является "хвостом", то создается новое тело иначе просит следующее тело расшириться
        /// </summary>
        /// <returns>Возвращает новый "хвост" змеи</returns>
        public SnakeBody Expand() { 
            if (_NextBody == null) {
                _NextBody = new SnakeBody(this);
                return _NextBody;
            } else {
                return _NextBody.Expand();
            }
        }

        /// <summary>
        /// Возвращает следующее по порядку тело змеи
        /// </summary>
        /// <returns>Возвращает следующее тело змеи</returns>
        public SnakeBody GetNextBody() {
            return _NextBody;
        }

        /// <summary>
        /// Изменяет следующее по очереди тело змеи после этого
        /// </summary>
        /// <param name="nextbody">Новое значение следующего тела змеи</param>
        public void SetNextBody(SnakeBody nextbody) { 
            _NextBody = nextbody;
        }
    }
}
