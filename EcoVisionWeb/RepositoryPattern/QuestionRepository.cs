using EcoVisionWeb.DataTransfareO;
using EcoVisionWeb.ClassesModel;
using EcoVisionWeb.RepositoryPattern.IRepositoryPattern;

namespace EcoVisionWeb.RepositoryPattern
{
    public class QuestionRepository : Repository<Question>, IQuestionRepository
    {
        private AppDbContext _appContext;

        public QuestionRepository(AppDbContext appContext) : base(appContext)
        {
            _appContext = appContext;
        }

        public void Update(Question obj)
        {
            _appContext.Questions.Update(obj);
        }
    }
}
