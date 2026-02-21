using Core.DataAccess.EntityFramework;
using DataAccess.Abstarct;
using DataAccess.Context;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concrete
{
    public class EfOrderDetailDal : EfEntityRepositoryBase<MyContext, OrderDetail>, IOrderDetailDal
    {
        public EfOrderDetailDal(MyContext tcontext) : base(tcontext)
        {
        }
    }
}
