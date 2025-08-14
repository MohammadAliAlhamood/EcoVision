using EcoVisionWeb.ClassesModel;

namespace EcoVisionWeb.RepositoryPattern.IRepositoryPattern
{
    public interface IResponseRepository : IRepository<Response>
    {
        void Update(Response obj);

    }
}
