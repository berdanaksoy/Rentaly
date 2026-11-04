using Rentaly.DataAccessLayer.Abstract;
using Rentaly.DataAccessLayer.Concrete;
using Rentaly.DataAccessLayer.RepositoryDesignPattern;
using Rentaly.EntityLayer.Entities;

namespace Rentaly.DataAccessLayer.EntityFramework
{
    public class EFFaqDal : GenericRepository<Faq>, IFaqDal
    {
        public EFFaqDal(RentalyContext context) : base(context)
        {
        }
    }
}
