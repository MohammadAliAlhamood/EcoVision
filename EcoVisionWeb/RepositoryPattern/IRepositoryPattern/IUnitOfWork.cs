namespace EcoVisionWeb.RepositoryPattern.IRepositoryPattern
{
    public interface IUnitOfWork
    {
        IQuestionRepository question { get; }
        IRespondentRepository respondent { get; }
        IResponseRepository response { get; }
        ISurveyRepository survey { get; }
        ISurveyResponseRepository surveyResponse { get; }
        void Save();
    }
}
