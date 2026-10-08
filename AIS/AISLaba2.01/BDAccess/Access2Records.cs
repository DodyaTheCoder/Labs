using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDAccess
{
    public class Access2Records
    {
        public Access2Records() { 
        }

        public void UpdateRecord(string nick, int record) 
        {

            using (EFContext con = new EFContext())
            {
                if (!con.Records.Any(a => a.Nickname == nick))
                {
                    con.Records.AddRange(new DBREntity { Nickname = nick, TopScore = record });
                } else {
                    DBREntity tochange = con.Records.First(a => a.Nickname == nick);
                    if (tochange.TopScore < record) { 
                        tochange.TopScore = record;
                    }
                }
                con.SaveChanges();
            }
        }
    }
}
