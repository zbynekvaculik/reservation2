using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Model;
using NHibernate.Criterion;

namespace DataAccess.Dao
{
    public class BookPathRemoteDao : DaoBase<BookPathRemote>
    {
        public BookPathRemoteDao() : base()
        {
            
        }

        public IList<BookPathRemote> GetPathsRemote(out int totalPaths)
        {
            totalPaths = session.CreateCriteria<BookPathRemote>()
                .SetProjection(Projections.RowCount())
                .UniqueResult<int>();

            return session.CreateCriteria<BookPathRemote>()
                .AddOrder(Order.Asc("PathSFTP"))
                .List<BookPathRemote>();
        }
    }
}
