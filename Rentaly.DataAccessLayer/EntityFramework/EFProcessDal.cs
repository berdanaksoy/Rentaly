using Rentaly.DataAccessLayer.Abstract;
using Rentaly.DataAccessLayer.Concrete;
using Rentaly.DataAccessLayer.RepositoryDesignPattern;
using Rentaly.EntityLayer.Entities;

namespace Rentaly.DataAccessLayer.EntityFramework
{
    public class EFProcessDal : GenericRepository<Process>, IProcessDal
    {
        public EFProcessDal(RentalyContext context) : base(context)
        {
        }
    }
}
