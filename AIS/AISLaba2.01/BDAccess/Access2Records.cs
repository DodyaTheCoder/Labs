using AISLaba2._01;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDAccess
{
    public class Access2Records : IRepository<DBREntity>
    {
        EFContext con;

        public Access2Records() {
            con = new EFContext();
        }

        public DBREntity Get(int id) { 
            throw new NotImplementedException();
        }

        public void Clear(int id) {
            throw new NotImplementedException();
        }

        public void Update(DBREntity toupp) {
            if (!con.Records.Any(a => a.Nickname == toupp.Nickname))
            {
                Insert(toupp);
            }
            else
            {
                DBREntity tochange = con.Records.First(a => a.Nickname == toupp.Nickname);
                if (tochange.TopScore < toupp.TopScore)
                {
                    tochange.TopScore = toupp.TopScore;
                }
            }
            con.SaveChanges();
            ReplaceNRecord();
        }

        /// <summary>
        /// Обновляет игркока с ником nick если он набрал больше очков чем его его предыдущий рекорд
        /// </summary>
        /// <param name="nick">Ник пользователя у которого будет обновлен рекорд</param>
        /// <param name="record">Предполагаемый новый рекорд</param>
        public void Insert(DBREntity toadd) 
        {
            con.Records.AddRange(new DBREntity { Nickname = toadd.Nickname, TopScore = toadd.TopScore });
            con.SaveChanges();
            ReplaceNRecord();
        }

        /// <summary>
        /// Обновляет рекорды после изменения
        /// </summary>
        private void ReplaceNRecord() {
            for (int i = con.Records.Count(); i > 1; i--) { 
                if (con.Records.First(u => u.Id == i).TopScore > con.Records.First(u => u.Id == i-1).TopScore) {
                    Change2Recs(i, i - 1);
                }
            }
        }

        /// <summary>
        /// меняет все значения кроме id 2-х строчек местами
        /// </summary>
        /// <param name="id1">id первой строчки</param>
        /// <param name="id2">id второй строчки</param>
        private void Change2Recs(int id1, int id2) {
            var row1 = con.Records.First(u => u.Id == id1);
            var row2 = con.Records.First(u => u.Id == id2);

            string tn = row1.Nickname;
            int ts = row1.TopScore;

            row1.Nickname = row2.Nickname;
            row1.TopScore = row2.TopScore;

            row2.Nickname = tn;
            row2.TopScore = ts;

            con.SaveChanges();
        }
    }
}
