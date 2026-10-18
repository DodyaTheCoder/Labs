using AISLaba2._01;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDAccess
{
    public class UnitOfWork : IUnitOfWork
    {
        public IRepository<DBEntity> saves { get; }
        public IRepository<DBREntity> recs { get; }

        public UnitOfWork(string nick) { 
            saves = new Access2Ents(nick);
            recs = new Access2Records();
        }
    }
}
