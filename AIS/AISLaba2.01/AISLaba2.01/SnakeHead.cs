
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public class SnakeHead : SnakeBody {
        public SnakeHead((int, int) xy, Direction dir) : base(xy, dir) { }

        /// <summary>
        /// Двигает вперед по направлению. Если сдвиг выходит за карту, перемещает объект на противоположную сторону
        /// </summary>
        /// <param name="gW">Ширина поля</param>
        /// <param name="gH">Высота поля</param>
        public override void Move2Dir(int gW, int gH) {
            int nx = _X + GetDir().val.Item1;
            int ny = _Y + GetDir().val.Item2;
            if (_X + GetDir().val.Item1 < 0) nx = gW - 1;
            if (_Y + GetDir().val.Item2 < 0) ny = gH - 1;
            if (_X + GetDir().val.Item1 > gW - 1) nx = 0;
            if (_Y + GetDir().val.Item2 > gH - 1) ny = 0;
            MoveTo((nx, ny));
        }
    }
}
