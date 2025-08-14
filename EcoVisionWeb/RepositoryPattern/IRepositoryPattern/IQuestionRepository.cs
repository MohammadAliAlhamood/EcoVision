using EcoVisionWeb.ClassesModel;
namespace EcoVisionWeb.RepositoryPattern.IRepositoryPattern
{
    public interface IQuestionRepository : IRepository<Question>
    {
        void Update(Question obj);
    }
}
