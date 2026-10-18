using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Dapper;
using System.Collections.Generic;
using AISLaba2._01;
using System;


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
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    nick VARCHAR(20) UNIQUE,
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
            con.Execute(@"INSERT INTO Users (nick, data) VALUES (@nick, @data)", new DBEntity { nick = toadd.nick, data = toadd.data });
            con.Close();
        }

        /// <summary>
        /// Полностью очищает таблицу
        /// </summary>
        public void Clear(int id) { 
            con.Open();
            con.Execute(@"UPDATE Users SET data = NULL WHERE id = @id", new { id });
            con.Close();
        }

        public void Update(DBEntity toapp) {
            con.Open();
            con.Execute(@"UPDATE Users SET data = @data WHERE id = @id;", new DBEntity { id = GetIdByName(toapp.nick), data = toapp.data });
            con.Close();
        }

        /// <summary>
        /// Возвращает таблицу в виде списка сущностей типа DBEntity
        /// </summary>
        /// <returns>Возвращает таблицу в виде списка сущностей типа DBEntity</returns>
        public DBEntity Get(int id) { 
            con.Open();

            DBEntity ent = con.QueryFirstOrDefault<DBEntity>($@"SELECT * FROM Users WHERE id = @id", new { id });

            con.Close();

            return ent;
        }

        /// <summary>
        /// Находит строку с переданным полем nick и возвращает id этой строки
        /// </summary>
        /// <param name="nick">nick по которому идет поиск</param>
        /// <returns>Возвращает id соответствующей строки</returns>
        public int GetIdByName(string nick) {
            con.Open();

            int? id = con.QueryFirstOrDefault<int?>("SELECT id FROM Users WHERE nick = @nick", new { nick });

            if (id.HasValue)
            {
                return id.Value;
            }
            Insert(new DBEntity { nick = nick, data = null });
            return GetIdByName(nick);
        }
    }
}
