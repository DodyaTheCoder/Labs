using BDAccess;
using Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public class MainLogic {
        private readonly EntityHandler _ehandler;
        private readonly Access2Ents _dbacc;
        private readonly Access2Records _dbracc;
        private readonly string nick = File.ReadAllText(@"C:\Users\User\Desktop\Программирование\лабы\Labs\AIS\AISLaba2.01\nick.txt");

        public MainLogic() {
            _dbracc = new Access2Records();
            _dbacc = new Access2Ents(nick);

            _ehandler = new EntityHandler();
            LoadEnts();
            _ehandler.Instaniate();
        }

        /// <summary>
        /// Возвращает следующий кадр игры в виде буффера
        /// </summary>
        /// <returns>Возвращает буффер</returns>
        public int[] GetFrame() {
            if (!GlobalInformation.stopped) { 
                _ehandler.UpdateDirEntities();
                _ehandler.UpdateTicking();

                if (!_ehandler.UpdateCollision()) {
                    EndGame();
                }
                _ehandler.WriteEntities2Buffer();
            } else {
                SaveEnts();
            }

            return GlobalInformation.FrameBuffer;
        }
        /// <summary>
        /// Загружает сущности из сохранения
        /// </summary>
        private void LoadEnts() {
            List<DirectionalEntity> ents = new List<DirectionalEntity>();
            SnakeBody body;
            SnakeBody prev = null;

            foreach (var ent in _dbacc.GetAll()) {
                if (ent.type == 1) {
                    Yabloko yab = new Yabloko();
                    yab.Init((ent.x, ent.y));
                    ents.Add(yab);
                } else if (ent.type == 2) {
                    foreach (var enta in ents.AsEnumerable().Reverse().ToList()) { 
                        if (enta is SnakeBody sn) { 
                            body = new SnakeBody(sn, (ent.x, ent.y), new Direction((ent.dx, ent.dy)));
                            prev.SetNextBody(body);
                            ents.Add(body);
                            break;
                        }
                    }
                    GlobalInformation.score++;
                } else if (ent.type == 3) {
                    SnakeHead head = new SnakeHead((ent.x, ent.y), new Direction((ent.dx, ent.dy)));
                    prev = head;
                    GlobalInformation.SnakeDir = new Direction((ent.dx, ent.dy));
                    ents.Add(head);
                }
            }
            GlobalInformation.score--;

            _ehandler.FillEnts(ents);
        }

        /// <summary>
        /// сохраняет сущностей в базу данных
        /// </summary>
        private void SaveEnts() {
            _dbacc.ClearAll();
            foreach (var ent in _ehandler.GetEntites())
            {
                _dbacc.Insert(new DBEntity() { id = ent.GetId(), type = GlobalInformation.Converter[ent.GetType()], x = ent.GetPos().Item1, y = ent.GetPos().Item2, dx = ent.GetDir().val.Item1, dy = ent.GetDir().val.Item2});
            }
        }

        /// <summary>
        /// заканчивает игру поражением
        /// </summary>
        private void EndGame() {
            GlobalInformation.gaming = false;
            _dbracc.Insert(new DBREntity() {Id = 0, Nickname = nick, TopScore = GlobalInformation.score});
            _dbacc.ClearAll();
        }
    }
}
