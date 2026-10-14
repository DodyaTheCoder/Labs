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
        public IDbConnection con = new SqliteConnection(@"Data Source=C:\Users\User\Desktop\Программирование\лабы\Labs\AIS\AISLaba2.01\BasaDann.db");

        /// <summary>
        /// Подключается к таблице пользователя с ником nick
        /// </summary>
        /// <param name="nick">Ник игрока изменение сохраненного прогресса которого производится</param>
        public Access2Ents(string nick) {
            SQLitePCL.Batteries_V2.Init();
            con.Open();
            con.Execute($@"
                CREATE TABLE IF NOT EXISTS Users (
                    id INTEGER,
                    nick VARCHAR(20),
                    data TEXT
                );");
            con.Close();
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
            con.Open();
            DBEntity ent = new DBEntity() { id = toadd.id, nick = toadd.nick, data = toadd.data };
            con.Execute($@"INSERT INTO Users (id, nick, data) VALUES (@id, @nick, @data)", ent);
            con.Close();
        }

        /// <summary>
        /// Полностью очищает таблицу
        /// </summary>
        public void Clear(int id) { 
            con.Open();
            con.Execute(@"DELETE FROM Users WHERE id = @id", new { id });
            con.Close();
        }

        /// <summary>
        /// Возвращает таблицу в виде списка сущностей типа DBEntity
        /// </summary>
        /// <returns>Возвращает таблицу в виде списка сущностей типа DBEntity</returns>
        public DBEntity Get(int id) { 
            con.Open();

            DBEntity ent = con.QueryFirst<DBEntity>($@"SELECT * FROM Users WHERE id = @id", new { id });

            con.Close();

            return ent;
        }

        public int GetIdByName(string nick) {
            con.Open();
            int id = con.QueryFirst<int>("SELECT id FROM Users WHERE nick = @nick", new { nick });
            con.Close();

            return id;
        }
    }
}
