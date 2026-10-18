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
            GlobalInformation.score--;

            _ehandler.FillEnts(SaveSerializer.DeserializeEnts(_dbacc.Get(_dbacc.GetIdByName(nick))));
        }

        /// <summary>
        /// сохраняет сущностей в базу данных
        /// </summary>
        private void SaveEnts() {
            _dbacc.Clear(_dbacc.GetIdByName(nick));
            _dbacc.Update(SaveSerializer.SerializeEnts(nick, _ehandler.GetEntites()));
        }

        /// <summary>
        /// заканчивает игру поражением
        /// </summary>
        private void EndGame() {
            GlobalInformation.gaming = false;
            _dbracc.Update(new DBREntity() {Id = 0, Nickname = nick, TopScore = GlobalInformation.score});
            _dbacc.Clear(_dbacc.GetIdByName(nick));
        }
    }
}
