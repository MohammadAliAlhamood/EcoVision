using EcoVisionWeb.ClassesModel;

namespace EcoVisionWeb.RepositoryPattern.IRepositoryPattern
{
    public interface ISurveyRepository : IRepository<Survey>
    {
        void Update(Survey obj);

    }
}
