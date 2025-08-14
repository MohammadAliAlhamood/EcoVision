using EcoVisionWeb.ClassesModel;
using System.Collections.Generic;

namespace EcoVisionWeb.AI
{
    // واجهة الخدمة التي تحدد طرق التحليل الرئيسية
    public interface IAIAnalysisService
    {
        double AnalyzeSentiment(string questionText); // تحليل الشعور بناءً على نص السؤال
        int ClassifyResponse(string questionText); // تصنيف النصوص إلى فئات محددة
        Dictionary<string, double> AnalyzeSurveyResponses(ICollection<Response> responses); // لتحليل الردود على مستوى الاستبيان
    }
}
