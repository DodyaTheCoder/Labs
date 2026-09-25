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

        /// <summary>
        /// Костыль служащий для инициализации вместо конструктора
        /// </summary>
        /// <param name="xy">Координата яблока</param>
        public virtual void Init((int, int) xy) {
            _X = xy.Item1;
            _Y = xy.Item2;
            ChangeDir(Direction.NULL);
        }

        /// <summary>
        /// Вызывается в момент съедения яблока змейкой
        /// </summary>
        /// <returns>Возвращает успешно съедено яблоко или нет</returns>
        public virtual bool Eat() {
            return true;
        }

        /// <summary>
        /// Вызывается в момент каждого тика
        /// </summary>
        public virtual void Tick() { }
    }
}
