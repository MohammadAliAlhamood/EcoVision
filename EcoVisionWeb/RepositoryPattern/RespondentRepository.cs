using EcoVisionWeb.DataTransfareO;
using EcoVisionWeb.ClassesModel;
using EcoVisionWeb.RepositoryPattern.IRepositoryPattern;

namespace EcoVisionWeb.RepositoryPattern
{
    public class RespondentRepository : Repository<Respondent>, IRespondentRepository
    {
        private AppDbContext _appContext;

        public RespondentRepository(AppDbContext appContext) : base(appContext)
        {
            _appContext = appContext;

        }

        public void Update(Respondent obj)
        {
            _appContext.Respondents.Update(obj);
        }
    }
}
