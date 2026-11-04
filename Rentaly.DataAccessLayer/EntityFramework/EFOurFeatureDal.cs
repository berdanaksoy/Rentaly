using Rentaly.DataAccessLayer.Abstract;
using Rentaly.DataAccessLayer.Concrete;
using Rentaly.DataAccessLayer.RepositoryDesignPattern;
using Rentaly.EntityLayer.Entities;

namespace Rentaly.DataAccessLayer.EntityFramework
{
    public class EFOurFeatureDal : GenericRepository<OurFeature>, IOurFeatureDal
    {
        public EFOurFeatureDal(RentalyContext context) : base(context)
        {
        }
    }
}
