namespace EcoVisionWeb.ClassesModel.ViewModels
{
    public class QuestionAnswerDistribution
    {
        public string QuestionText { get; set; } // نص السؤال
        public int YesCount { get; set; } // عدد الإجابات "نعم"
        public int NoCount { get; set; } // عدد الإجابات "لا"
    }
}
