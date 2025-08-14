using EcoVisionWeb.DataTransfareO;
using EcoVisionWeb.ClassesModel;
using EcoVisionWeb.RepositoryPattern.IRepositoryPattern;

namespace EcoVisionWeb.RepositoryPattern
{
    public class SurveyRepository : Repository<Survey>, ISurveyRepository
    {
        private AppDbContext _appContext;

        public SurveyRepository(AppDbContext appContext) : base(appContext)
        {
            _appContext = appContext;
        }

        public void Update(Survey obj)
        {
            _appContext.Surveys.Update(obj);
        }
    }
}
