using EcoVisionWeb.ClassesModel;
using Accord.MachineLearning;
using Accord.MachineLearning.VectorMachines;
using Accord.MachineLearning.VectorMachines.Learning;
using Accord.Statistics.Kernels;
using EcoVisionWeb.RepositoryPattern.IRepositoryPattern;
using System.Collections.Generic;
using System.Linq;

namespace EcoVisionWeb.AI
{
    // خدمة AIAnalysisService لتحليل وتصنيف النصوص باستخدام خوارزمية SVM
    public class AIAnalysisService : IAIAnalysisService
    {
        private SupportVectorMachine<Gaussian> _svm; // نموذج SVM لتحليل وتصنيف النصوص
        private readonly IUnitOfWork _unitOfWork; // للوصول إلى البيانات من المستودع

        public AIAnalysisService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            // تهيئة نموذج SVM مع Gaussian kernel لتحليل البيانات
            var kernel = new Gaussian(sigma: 1.0);
            _svm = new SupportVectorMachine<Gaussian>(kernel: kernel, inputs: 2);

            // تدريب النموذج على بيانات حقيقية
            TrainModelWithRealData();
        }

        private void TrainModelWithRealData()
        {
            // جلب الإجابات الحقيقية من قاعدة البيانات
            var responses = _unitOfWork.response
                .GetAll(includeProperties: "Respondent,Question")
                .ToList();

            // استخراج الخصائص والتصنيفات من البيانات الحقيقية
            var inputs = new List<double[]>();
            var outputs = new List<int>();

            foreach (var response in responses)
            {
                // استخراج الميزات من إجابة المشارك
                double[] features = ExtractFeatures(response.Question.Text);
                int label = response.Answer ? 1 : -1; // تحديد التصنيف بناءً على قيمة Answer

                inputs.Add(features);
                outputs.Add(label);
            }

            // تدريب النموذج باستخدام بيانات حقيقية
            var teacher = new SequentialMinimalOptimization<Gaussian>()
            {
                Complexity = 100 // ضبط المعاملات كما يلزم
            };
            _svm = teacher.Learn(inputs.ToArray(), outputs.ToArray());
        }

        // تحليل النص وتقدير مدى إيجابية أو سلبية الرأي
        public double AnalyzeSentiment(string questionText)
        {
            double[] features = ExtractFeatures(questionText);
            return _svm.Decide(features) ? 1.0 : -1.0; // 1.0: إيجابي، -1.0: سلبي
        }

        // تصنيف النصوص إلى فئات بناءً على تحليل النموذج
        public int ClassifyResponse(string questionText)
        {
            double[] features = ExtractFeatures(questionText);
            bool decision = _svm.Decide(features);
            return decision ? 1 : -1; // عائد 1 للفئة الإيجابية، -1 للفئة السلبية
        }

        // تحليل الردود على الاستبيان مثل متوسط التقييم أو التحليل العاطفي
        public Dictionary<string, double> AnalyzeSurveyResponses(ICollection<Response> responses)
        {
            var results = new Dictionary<string, double>();

            foreach (var response in responses)
            {
                double sentimentScore = AnalyzeSentiment(response.Question.Text);
                results.Add(response.Respondent.FullName, sentimentScore);
            }
            return results;
        }

        // دالة مساعدة لاستخراج خصائص من النص (بناء ميزات بسيطة للنموذج)
        private double[] ExtractFeatures(string text)
        {
            return new double[]
            {
                text.Length,                // طول النص
                text.Split(' ').Length      // عدد الكلمات في النص
            };
        }
    }
}
