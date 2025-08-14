using EcoVisionWeb.DataTransfareO;
using EcoVisionWeb.ClassesModel;
using EcoVisionWeb.RepositoryPattern.IRepositoryPattern;

namespace EcoVisionWeb.RepositoryPattern
{
    public class ResponseRepository : Repository<Response>, IResponseRepository
    {
        private AppDbContext _appContext;

        public ResponseRepository(AppDbContext appContext) : base(appContext)
        {
            _appContext = appContext;
        }

        public void Update(Response obj)
        {
            _appContext.Responses.Update(obj);
        }
    }
}
