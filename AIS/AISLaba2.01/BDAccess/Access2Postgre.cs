using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Dapper;
using System.Collections.Generic;


namespace BDAccess
{

    public class Access2Postgre {
        public static string connection = @"Data Source=C:\Users\User\Desktop\Программирование\лабы\Labs\AIS\AISLaba2.01\BasaDann.db";
        private string _nick;

        public Access2Postgre(string nick) {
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

        public void Insert(int id, int type, int x, int y, int dx, int dy) { 
            using (IDbConnection con = new SqliteConnection(connection)) {
                con.Open();
                DBEntity ent = new DBEntity() { id = id, type = type, x = x, y = y, dx = dx, dy = dy };
                con.Execute($@"INSERT INTO Load_{_nick} (id, type, x, y, dx, dy) VALUES (@id, @type, @x, @y, @dx, @dy)", ent);
            }
        }

        public void DeleteEnts() { 
            using (IDbConnection con = new SqliteConnection(connection)) {
                con.Open();
                con.Execute($@"DELETE FROM Load_{_nick}");
            }
        }

        public List<DBEntity> Get() { 
            List<DBEntity> ents = new List<DBEntity>();
            using (IDbConnection con = new SqliteConnection(connection)) {
                con.Open();

                ents = con.Query<DBEntity>($@"SELECT * FROM Load_{_nick}").ToList();
            }

            return ents;
        }
    }
}
