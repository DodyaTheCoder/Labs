using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Access2DB
{
    public class AccessAccess {
        string path = Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName, "SnakeBase.accdb");
        string connection = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={path};Persist Security Info=False;";

        //public async Task<GameInfo> Get() {
        //    Console.WriteLine("KOOOOOOOOOOOOOOYX " + path);
        //    using (var db = new OleDbConnection(connection)) {

        //        var pesp = await db.QueryFirstOrDefaultAsync<GameInfo>(@"SELECT TOP 1 * FROM [GameInfo] ORDER BY [Id] ASC");

        //        return pesp;
        //    }
        //}
    }
}
