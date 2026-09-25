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

        /// <summary>
        /// Сдвигает сущность по его направлению
        /// </summary>
        /// <param name="gW">Ширина игрового поля</param>
        /// <param name="gH">Высота игрового поля</param>
        public virtual void Move2Dir(int gW, int gH) {
            int nx = _X + _dir.val.Item1;
            int ny = _Y + _dir.val.Item2;
            if (_X + _dir.val.Item1 < 0) nx = gW-1;
            if (_Y + _dir.val.Item2 < 0) ny = gH-1;
            if (_X + _dir.val.Item1 > gW-1) nx = 0;
            if (_Y + _dir.val.Item2 > gH-1) ny = 0;
            MoveTo((nx,ny));
        }

        /// <summary>
        /// Изменяет напраление направленной сущности
        /// </summary>
        /// <param name="ndir">Новое направление сущности</param>
        public void ChangeDir(Direction ndir) {
            _dir = ndir;
        }

        /// <summary>
        /// Возвращает текущее направление сущности
        /// </summary>
        /// <returns>Возвращает текущее направление сущности</returns>
        public Direction GetDir() { 
            return _dir;
        }
    }
}
