using Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public class EntityHandler {
        private List<DirectionalEntity> _dirent = new List<DirectionalEntity>();

        public EntityHandler() { }

        /// <summary>
        /// Заменяет список сущностей
        /// </summary>
        /// <param name="ndirent">Новый список сущностей</param>
        public void FillEnts(List<DirectionalEntity> ndirent) { 
            _dirent = ndirent;
        }

        /// <summary>
        /// Инициализация. Сделано костыльно, потому что.
        /// </summary>
        public void Instaniate() {
            if (_dirent.Count == 0) { 
                _dirent.Add(new SnakeHead((GlobalInformation.gameWidth / 2, GlobalInformation.gameHeight / 2), new Direction("up")));
                SpawnApple<Yabloko>(true);

                ExpandSnake();
            }
        }

        /// <summary>
        /// Обновляет направленных существ
        /// </summary>
        public void UpdateDirEntities() {
            foreach (var ent in _dirent) {
                if (ent is SnakeHead) { 
                    ent.ChangeDir(GlobalInformation.SnakeDir);
                }
                
                ent.Move2Dir(GlobalInformation.gameWidth, GlobalInformation.gameHeight);
            }
        }
        
        /// <summary>
        /// Обновляет тикающих существ
        /// </summary>
        public void UpdateTicking() { 
            foreach (var ent in _dirent) { 
                if (ent is ITickng tickin) { 
                    tickin.Tick();
                }
            }
        }

        /// <summary>
        /// Обновляет коллизию
        /// </summary>
        public bool UpdateCollision() {
            SnakeHead snake = GetSnakeHead();
            for (int i = 0; i < _dirent.Count; i++) {
                if (_dirent[i] is Yabloko ya && ya.GetPos() == snake.GetPos() && ya.Eat()) {
                    _dirent.RemoveAt(i);
                    SpawnApple<Yabloko>(true);
                    i--;
                    ExpandSnake();
                } else if (_dirent[i] is SnakeBody && _dirent[i] != snake && _dirent[i].GetPos() == snake.GetPos()) {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Вписывает всех существующих существ в буффер
        /// </summary>
        public void WriteEntities2Buffer() {
            GlobalInformation.FrameBuffer = new int[GlobalInformation.gameWidth*GlobalInformation.gameHeight];
            foreach (var ent in _dirent) {
                GlobalInformation.FrameBuffer[ent.GetPos().Item1 + ent.GetPos().Item2*GlobalInformation.gameHeight] = GlobalInformation.Converter[ent.GetType()];
            }
        }

        /// <summary>
        /// Расширяет змею
        /// </summary>
        public void ExpandSnake() {
            _dirent.Add(GetSnakeHead().Expand());
            GlobalInformation.score++;
        }

        /// <summary>
        /// Возвращает голову змеи
        /// </summary>
        /// <returns>Возвращает голову змеи</returns>
        /// <exception cref="Exception">Если головы змеи нет, то что-то явно пошло не так</exception>
        public SnakeHead GetSnakeHead() { 
            foreach (var ent in _dirent) { 
                if (ent is SnakeHead sn) {
                    return sn;
                }
            }
            throw new Exception("У вас змея потерялась");
        }

        /// <summary>
        /// Сдвигает точку на n единиц вправо, если точка упирается в край, то она перемещается в 0 точку по x и смещается ниже по y
        /// </summary>
        /// <param name="point">Перемещаемая точка</param>
        /// <param name="n">Количество единиц смещения</param>
        /// <returns>Возвращает новую точку</returns>
        /// <exception cref="Exception">Если y оказался больше высоты, значит что-то пошло не так</exception>
        public (int, int) MovePoint((int,int) point,int n) {
            int x = n % GlobalInformation.gameHeight;
            int y = n / GlobalInformation.gameHeight;
            (int, int) ret = (point.Item1+x, point.Item2+y);
            if (ret.Item1 >= GlobalInformation.gameWidth) { 
                ret = (ret.Item1-GlobalInformation.gameWidth,ret.Item2+1);
            }
            if (ret.Item2 >= GlobalInformation.gameHeight) {
                throw new Exception("У вас позиция фигни Y был " + ret.Item2);
            }
            return ret;
        }

        /// <summary>
        /// Создает сущность унаследованную от Yabloko
        /// </summary>
        /// <typeparam name="T">Наследник Yabloko</typeparam>
        /// <param name="rnd">true - позиция яблока будет рандомной, false - конкретной</param>
        /// <param name="pos">Конкретная позиция яблока, игнорируется если rnd = true</param>
        public void SpawnApple<T>(bool rnd, (int x,int y) pos = default) where T : Yabloko, new() { 
            T apple = new T();

            if (rnd) {
                (int, int) apos = (GlobalInformation.rnd.Next(0, GlobalInformation.gameWidth-1), GlobalInformation.rnd.Next(0, GlobalInformation.gameHeight-1));
            again:
                apos = MovePoint(apos, 1);
                foreach (var ent in _dirent) { 
                    if (ent.GetPos() == apos) { 
                        goto again;
                    }
                }

                apple.Init(apos);
            } else {
                apple.Init(pos);
            }

            _dirent.Add(apple);
        }

        /// <summary>
        /// Возвращает список всех сущностей
        /// </summary>
        /// <returns>Возвращает список всех сущностей</returns>
        public List<DirectionalEntity> GetEntites() {
            return _dirent;
        }
    }
}
