using EcoVisionWeb.ClassesModel;

namespace EcoVisionWeb.RepositoryPattern.IRepositoryPattern
{
    public interface ISurveyResponseRepository : IRepository <SurveyResponse>
    {
        void Update(SurveyResponse obj);
    }
}
