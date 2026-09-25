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

        /// <summary>
        /// Изменяет позицию существа
        /// </summary>
        /// <param name="xy">Новая координа существа</param>
        public virtual void MoveTo((int, int) xy) {
            _X = xy.Item1;
            _Y = xy.Item2;
        }

        /// <summary>
        /// Возвращает глобальный айди сущности
        /// </summary>
        /// <returns>Возвращает глобальный айди сущности</returns>
        public int GetId() {
            return _id;
        }

        /// <summary>
        /// Возвращает позицию существа
        /// </summary>
        /// <returns>Возвращает позицию существа</returns>
        public (int, int) GetPos() {
            return (_X, _Y);
        }
    }
}
