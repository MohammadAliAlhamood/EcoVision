using EcoVisionWeb.DataTransfareO;
using EcoVisionWeb.ClassesModel;
using EcoVisionWeb.RepositoryPattern.IRepositoryPattern;

namespace EcoVisionWeb.RepositoryPattern
{
    public class SurveyResponseRepository : Repository<SurveyResponse>, ISurveyResponseRepository
    {
        private AppDbContext _appContext;
        public SurveyResponseRepository(AppDbContext appContext) : base(appContext)
        {
            _appContext = appContext; 

        }

        public void Update(SurveyResponse obj)
        {
            _appContext.SurveyResponses.Update(obj);
        }
    }
}
