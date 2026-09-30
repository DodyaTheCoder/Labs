using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Dapper;


namespace BDAccess
{

    public class Access2Postgre {
        private static string connection = "Data Source=BasaDann.db";

        public Access2Postgre() { 

            using (IDbConnection con = new SqliteConnection(connection)) {
                con.Open();
                con.Execute(@"
                    CREATE TABLE IF NOT EXISTS Products (
                        id INTEGER,
                        type INTEGER,
                        x INTEGER,
                        y INTEGER
                    );");
            }
        }

        public void Insert(int id, int type, int x, int y) { 
            using (IDbConnection con = new SqliteConnection(connection)) {
                con.Open();
                DBEntity ent = new DBEntity() { id = id, type = type, x = x, y = y };
                con.Execute(@"INSERT INTO Products (id, type, x, y) VALUES (@id, @type, @x, @y)", ent);

            }
        }
    }
}
