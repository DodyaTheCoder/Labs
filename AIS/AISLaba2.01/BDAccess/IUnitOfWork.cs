using BDAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AISLaba2._01
{
    public interface IUnitOfWork
    {
        IRepository<DBEntity> saves { get; } 
        IRepository<DBREntity> recs { get; }
    }
}
