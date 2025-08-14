using EcoVisionWeb.ClassesModel;

namespace EcoVisionWeb.RepositoryPattern.IRepositoryPattern
{
    public interface IRespondentRepository : IRepository<Respondent>
    {
        void Update(Respondent obj);

    }
}
