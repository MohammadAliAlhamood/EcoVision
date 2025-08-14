using EcoVisionWeb.DataTransfareO;
using EcoVisionWeb.RepositoryPattern.IRepositoryPattern;
namespace EcoVisionWeb.RepositoryPattern
{
    public class UnitOfWork : IUnitOfWork
    {
        private AppDbContext  _dbContext;
        public IQuestionRepository question { get; private set; }
        public IRespondentRepository respondent { get; private set; }
        public IResponseRepository response { get; private set; }
        public ISurveyRepository survey { get; private set; }
        public ISurveyResponseRepository surveyResponse { get; private set; }
        public UnitOfWork(AppDbContext  dbContext)
        {
            _dbContext = dbContext;
            question = new QuestionRepository(dbContext);
            respondent = new RespondentRepository(dbContext);
            response = new ResponseRepository(dbContext);
            survey = new SurveyRepository(dbContext);
            surveyResponse = new SurveyResponseRepository(dbContext);
        }
        public void Save()
        {
            _dbContext.SaveChanges();
        }
    }
}
