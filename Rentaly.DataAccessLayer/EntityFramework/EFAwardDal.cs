using Rentaly.DataAccessLayer.Abstract;
using Rentaly.DataAccessLayer.Concrete;
using Rentaly.DataAccessLayer.RepositoryDesignPattern;
using Rentaly.EntityLayer.Entities;

namespace Rentaly.DataAccessLayer.EntityFramework
{
    public class EFAwardDal : GenericRepository<Award>, IAwardDal
    {
        public EFAwardDal(RentalyContext context) : base(context)
        {
        }
    }
}
