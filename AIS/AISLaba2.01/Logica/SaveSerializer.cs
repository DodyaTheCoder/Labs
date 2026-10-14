using BDAccess;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public static class SaveSerializer
    {
        /// <summary>
        /// Превращает данные о списке сущностей в сохранение игрока
        /// </summary>
        /// <param name="nick">Ник игрока</param>
        /// <param name="ents">сущности</param>
        /// <returns>Возвращает новую строку базы данных в виде сущности DBEntity</returns>
        public static DBEntity SerializeEnts(string nick, List<DirectionalEntity> ents) {
            string data = "";

            foreach (var one in ents) {
                data += $" {GlobalInformation.Converter[one.GetType()]},{one.GetPos().Item1},{one.GetPos().Item2},{one.GetDir().val.Item1},{one.GetDir().val.Item2}";
            }
            data = data.Substring(1);

            DBEntity ent = new DBEntity() { nick = nick, data = data };

            return ent;
        }

        /// <summary>
        /// Превращает строку таблицы базы данных в список игровых сущностей
        /// </summary>
        /// <param name="enta">Сущность строки базы данных</param>
        /// <returns>Возвращает список игровыых сущностей</returns>
        public static List<DirectionalEntity> DeserializeEnts(DBEntity enta) {
            List<DirectionalEntity> ents = new List<DirectionalEntity>();
            if (enta.data == null) return ents;

            string dat = enta.data;
            string[] ldat = dat.Split(' ');
            string[] lsdat;
            int type;
            (int, int) pos;
            (int, int) dir;
            SnakeBody body;
            int prev = 0;

            foreach (string dent in ldat) {
                lsdat = dent.Split(',');
                type = int.Parse(lsdat[0]);
                pos = (int.Parse(lsdat[1]), int.Parse(lsdat[2]));
                dir = (int.Parse(lsdat[3]), int.Parse(lsdat[4]));

                if (type == 1)
                {
                    Yabloko yab = new Yabloko();
                    yab.Init(pos);
                    ents.Add(yab);
                }
                else if (type == 2)
                {
                    foreach (var ento in ents.AsEnumerable().Reverse().ToList())
                    {
                        if (ento is SnakeBody sn)
                        {
                            body = new SnakeBody(sn, pos, new Direction(dir));
                            ((SnakeBody)ents[prev]).SetNextBody(body);
                            prev = ents.Count;
                            ents.Add(body);
                            break;
                        }
                    }
                    GlobalInformation.score++;
                }
                else if (type == 3)
                {
                    SnakeHead head = new SnakeHead(pos, new Direction(dir));
                    prev = ents.Count;
                    GlobalInformation.SnakeDir = new Direction(dir);
                    ents.Add(head);
                }
            }

            return ents;
        }
    }
}
