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
        private static string connection = @"Data Source=C:\Users\User\Desktop\Программирование\лабы\DodyaTheCoder\Labs\AIS\AISLaba2.01\BasaDann.db";

        public Access2Postgre() {
            SQLitePCL.Batteries_V2.Init();

            using (IDbConnection con = new SqliteConnection(connection)) {
                con.Open();
                con.Execute(@"
                    CREATE TABLE IF NOT EXISTS Entities (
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
                con.Execute(@"INSERT INTO Entities (id, type, x, y, dx, dy) VALUES (@id, @type, @x, @y, @dx, @dy)", ent);
            }
        }

        public void DeleteEnts() { 
            using (IDbConnection con = new SqliteConnection(connection)) {
                con.Open();
                con.Execute(@"DELETE FROM Entities");
            }
        }

        public List<DBEntity> Get() { 
            List<DBEntity> ents = new List<DBEntity>();
            using (IDbConnection con = new SqliteConnection(connection)) {
                con.Open();

                ents = con.Query<DBEntity>(@"SELECT * FROM Entities").ToList();
            }

            return ents;
        }
    }
}
