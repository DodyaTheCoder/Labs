using BDAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AISLaba2._01
{
    public interface IUnitOfWork : IDisposable
    {
        Access2Ents saves { get; } 
        Access2Records recs { get; }


    }
}
