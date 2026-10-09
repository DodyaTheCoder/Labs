using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Dapper;
using System.Collections.Generic;
using AISLaba2._01;


namespace BDAccess
{

    public class Access2Ents : IRepository<DBEntity> {
        public static string connection = @"Data Source=C:\Users\User\Desktop\Программирование\лабы\Labs\AIS\AISLaba2.01\BasaDann.db";
        private string _nick;

        /// <summary>
        /// Подключается к таблице пользователя с ником nick
        /// </summary>
        /// <param name="nick">Ник игрока изменение сохраненного прогресса которого производится</param>
        public Access2Ents(string nick) {
            _nick = nick;
            SQLitePCL.Batteries_V2.Init();

            using (IDbConnection con = new SqliteConnection(connection)) {
                con.Open();
                con.Execute($@"
                    CREATE TABLE IF NOT EXISTS Load_{_nick} (
                        id INTEGER,
                        type INTEGER,
                        x INTEGER,
                        y INTEGER,
                        dx INTEGER,
                        dy INTEGER
                    );");
            }
        }

        /// <summary>
        /// Вставляет в Сохранение сущность
        /// </summary>
        /// <param name="id">Айди сущности</param>
        /// <param name="type">Тип сущности (Можно посмотреть существующие типы в GlobalInformation.converter)</param>
        /// <param name="x">Позиция сущности по x</param>
        /// <param name="y">Позиция сущности по y</param>
        /// <param name="dx">x компонента вектора взгляда сущности</param>
        /// <param name="dy">y компонента вектора взгляда сущности</param>
        public void Insert(DBEntity toadd) { 
            using (IDbConnection con = new SqliteConnection(connection)) {
                con.Open();
                DBEntity ent = new DBEntity() { id = toadd.id, type = toadd.type, x = toadd.x, y = toadd.y, dx = toadd.dx, dy = toadd.dy };
                con.Execute($@"INSERT INTO Load_{_nick} (id, type, x, y, dx, dy) VALUES (@id, @type, @x, @y, @dx, @dy)", ent);
            }
        }

        /// <summary>
        /// Полностью очищает таблицу
        /// </summary>
        public void ClearAll() { 
            using (IDbConnection con = new SqliteConnection(connection)) {
                con.Open();
                con.Execute($@"DELETE FROM Load_{_nick}");
            }
        }

        /// <summary>
        /// Возвращает таблицу в виде списка сущностей типа DBEntity
        /// </summary>
        /// <returns>Возвращает таблицу в виде списка сущностей типа DBEntity</returns>
        public List<DBEntity> GetAll() { 
            List<DBEntity> ents = new List<DBEntity>();
            using (IDbConnection con = new SqliteConnection(connection)) {
                con.Open();

                ents = con.Query<DBEntity>($@"SELECT * FROM Load_{_nick}").ToList();
            }

            return ents;
        }
    }
}
