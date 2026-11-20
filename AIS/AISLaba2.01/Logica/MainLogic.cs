using Adaptive;
using AISLaba2._01;
using BDAccess;
using Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Logica
{
    public class MainLogic : IMainLogic {
        private readonly EntityHandler _ehandler;
        private readonly UnitOfWork _uow;
        private readonly InputHandler _inputh;
        private readonly string nick = File.ReadAllText(@"C:\Users\User\Desktop\Программирование\лабы\Labs\AIS\AISLaba2.01\nick.txt");
        private event Action<int[]> _drawevent;
        private event Action<Dictionary<string, Action>> _handlekeysevent;

        public MainLogic(ILFabric fab) {
            _uow = new UnitOfWork(nick);
            _inputh = new InputHandler();

            _ehandler = new EntityHandler();
            LoadEnts();
            _ehandler.Instaniate();
        }

        public void StartGame() {
            while (GlobalInformation.gaming)
            {
                _handlekeysevent?.Invoke(_inputh.key);
                int[] frame = GetFrame();
                _drawevent?.Invoke(frame);
                Thread.Sleep(250);
            }
        }

        /// <summary>
        /// Подписывает метод отрисовки на событие _drawevent
        /// </summary>
        /// <param name="drawmeth">метод который будет подписан</param>
        public void SubscribeDraw(Action<int[]> drawmeth) {
            _drawevent += drawmeth;
        }

        public void SubscribeHandleKeys(Action<Dictionary<string, Action>> keys) { 
            _handlekeysevent += keys;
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

            _ehandler.FillEnts(SaveSerializer.DeserializeEnts(_uow.saves.Get(((Access2Ents)_uow.saves).GetIdByName(nick))));
        }

        /// <summary>
        /// сохраняет сущностей в базу данных
        /// </summary>
        private void SaveEnts() {
            _uow.saves.Clear(((Access2Ents)_uow.saves).GetIdByName(nick));
            _uow.saves.Update(SaveSerializer.SerializeEnts(nick, _ehandler.GetEntites()));
        }

        /// <summary>
        /// заканчивает игру поражением
        /// </summary>
        private void EndGame() {
            GlobalInformation.gaming = false;
            _uow.recs.Update(new DBREntity() {Id = 0, Nickname = nick, TopScore = GlobalInformation.score});
            _uow.saves.Clear(((Access2Ents)_uow.saves).GetIdByName(nick));
        }

        public InputHandler GetInputHandler() {
            return _inputh;
        }
    }
}
