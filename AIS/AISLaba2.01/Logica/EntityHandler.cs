using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public class EntityHandler {
        private List<DirectionalEntity> _dirent = new List<DirectionalEntity>();
        private Dictionary<Type, int> _converter = new Dictionary<Type, int> { { typeof(Yabloko), 1 }, { typeof(SnakeBody), 2 }, { typeof(SnakeHead), 3 } };

        public EntityHandler() {
        }

        public void Instaniate() {
            _dirent.Add(new SnakeHead((GlobalInformation.gameWidth / 2, GlobalInformation.gameHeight / 2), new Direction("up")));
            SpawnApple<Yabloko>(true);

            ExpandSnake();
        }

        public void UpdateDirEntities() { 
            foreach (var ent in _dirent) {
                if (ent is SnakeHead) { 
                    ent.ChangeDir(GlobalInformation.SnakeDir);
                }
                
                ent.Move2Dir(GlobalInformation.gameWidth, GlobalInformation.gameHeight);
            }
        }

        public void UpdateTicking() { 
            foreach (var ent in _dirent) { 
                if (ent is ITickng tickin) { 
                    tickin.Tick();
                }
            }
        }

        public void UpdateCollision() {
            SnakeHead snake = GetSnakeHead();
            for (int i = 0; i < _dirent.Count; i++) {
                if (_dirent[i] is Yabloko ya && ya.GetPos() == snake.GetPos() && ya.Eat()) {
                    _dirent.RemoveAt(i);
                    SpawnApple<Yabloko>(true);
                    i--;
                    ExpandSnake();
                } else if (_dirent[i] is SnakeBody && _dirent[i] != snake && _dirent[i].GetPos() == snake.GetPos()) {
                    GlobalInformation.gaming = false;
                }
            }
        }
        public void WriteEntities2Buffer() {
            GlobalInformation.FrameBuffer = new int[GlobalInformation.gameWidth *GlobalInformation.gameHeight];
            foreach (var ent in _dirent) {
                GlobalInformation.FrameBuffer[ent.GetPos().Item1 + ent.GetPos().Item2 * GlobalInformation.gameHeight] = _converter[ent.GetType()];
            }
        }

        public void ExpandSnake() {
            _dirent.Add(GetSnakeHead().Expand());
        }

        public SnakeHead GetSnakeHead() { 
            foreach (var ent in _dirent) { 
                if (ent is SnakeHead sn) {
                    return sn;
                }
            }
            throw new Exception("У вас змея потерялась");
        }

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
    }
}
