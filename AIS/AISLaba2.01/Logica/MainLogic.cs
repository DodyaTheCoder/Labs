using BDAccess;
using Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public class MainLogic {
        private EntityHandler _ehandler;
        private Access2Postgre _dbacc;

        public MainLogic() {
            _dbacc = new Access2Postgre();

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
                _ehandler.UpdateCollision();
                _ehandler.WriteEntities2Buffer();
            } else {
                _dbacc.DeleteEnts();
                foreach (var ent in _ehandler.GetEntites()) {
                    Debug.WriteLine(ent.GetDir().val.Item1);
                    _dbacc.Insert(ent.GetId(), GlobalInformation.Converter[ent.GetType()], ent.GetPos().Item1, ent.GetPos().Item2, ent.GetDir().val.Item1, ent.GetDir().val.Item2);
                }
            }

            return GlobalInformation.FrameBuffer;
        }

        private void LoadEnts() {
            List<DirectionalEntity> ents = new List<DirectionalEntity>();


            foreach (var ent in _dbacc.Get()) {
                if (ent.type == 1) {
                    Yabloko yab = new Yabloko();
                    yab.Init((ent.x, ent.y));
                    ents.Add(yab);
                } else if (ent.type == 2) {
                    SnakeBody body;
                    foreach (var enta in ents.AsEnumerable().Reverse().ToList()) { 
                        if (enta is SnakeBody sn) { 
                            body = new SnakeBody(sn, (ent.x, ent.y), new Direction((ent.dx, ent.dy)));
                            ents.Add(body);
                            break;
                        }
                    }
                } else if (ent.type == 3) {
                    SnakeHead head = new SnakeHead((ent.x, ent.y), new Direction((ent.dx, ent.dy)));
                    GlobalInformation.SnakeDir = new Direction((ent.dx, ent.dy));
                    ents.Add(head);
                }
            }

            _ehandler.FillEnts(ents);
        }
    }
}
