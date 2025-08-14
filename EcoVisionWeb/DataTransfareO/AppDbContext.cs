using EcoVision.ClassesModel;
using EcoVisionWeb.ClassesModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace EcoVisionWeb.DataTransfareO
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<AppUser> AppUsers { get; set; }
        public DbSet<Respondent> Respondents { get; set; }
        public DbSet<Survey> Surveys { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Response> Responses { get; set; }
        public DbSet<SurveyResponse> SurveyResponses { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Respondent>().HasData(
                new Respondent { Id = 1, FullName = "Ahmed Ali", Category = "موظف حكومي", Age = 34, Gender = "ذكر", EmploymentType = "قطاع عام" },
                new Respondent { Id = 2, FullName = "Sarah Khaled", Category = "مدير تنفيذي", Age = 42, Gender = "أنثى", EmploymentType = "قطاع خاص" },
                new Respondent { Id = 3, FullName = "Omar Saeed", Category = "صاحب مشروع", Age = 29, Gender = "ذكر", EmploymentType = "عمل حر" },
                new Respondent { Id = 4, FullName = "Huda Hassan", Category = "موظف خاص", Age = 37, Gender = "أنثى", EmploymentType = "قطاع خاص" },
                new Respondent { Id = 5, FullName = "Khaled Mansour", Category = "رئيس شركة", Age = 50, Gender = "ذكر", EmploymentType = "قطاع خاص" },
                new Respondent { Id = 6, FullName = "Layla Nabil", Category = "صاحب مشروع", Age = 27, Gender = "أنثى", EmploymentType = "عمل حر" },
                new Respondent { Id = 7, FullName = "Mohamed Adel", Category = "موظف حكومي", Age = 30, Gender = "ذكر", EmploymentType = "قطاع عام" },
                new Respondent { Id = 8, FullName = "Yasmeen Sameh", Category = "مدير فني", Age = 38, Gender = "أنثى", EmploymentType = "قطاع خاص" },
                new Respondent { Id = 9, FullName = "Sami Salem", Category = "صاحب محل", Age = 40, Gender = "ذكر", EmploymentType = "قطاع خاص" },
                new Respondent { Id = 10, FullName = "Amal Youssef", Category = "مدير تنفيذي", Age = 35, Gender = "أنثى", EmploymentType = "قطاع خاص" },
                new Respondent { Id = 11, FullName = "Nadia Ali", Category = "صاحب مشروع", Age = 33, Gender = "أنثى", EmploymentType = "عمل حر" },
                new Respondent { Id = 12, FullName = "Hassan Karim", Category = "موظف حكومي", Age = 36, Gender = "ذكر", EmploymentType = "قطاع عام" },
                new Respondent { Id = 13, FullName = "Salim Fathy", Category = "مدير فني", Age = 44, Gender = "ذكر", EmploymentType = "قطاع خاص" },
                new Respondent { Id = 14, FullName = "Aisha Omar", Category = "مدير تنفيذي", Age = 32, Gender = "أنثى", EmploymentType = "قطاع خاص" },
                new Respondent { Id = 15, FullName = "Tariq Zain", Category = "صاحب محل", Age = 28, Gender = "ذكر", EmploymentType = "قطاع خاص" },
                new Respondent { Id = 16, FullName = "Rania Hussein", Category = "موظف خاص", Age = 40, Gender = "أنثى", EmploymentType = "قطاع خاص" },
                new Respondent { Id = 17, FullName = "Ola Samir", Category = "موظف حكومي", Age = 45, Gender = "أنثى", EmploymentType = "قطاع عام" },
                new Respondent { Id = 18, FullName = "Fadi Said", Category = "مدير تنفيذي", Age = 41, Gender = "ذكر", EmploymentType = "قطاع خاص" },
                new Respondent { Id = 19, FullName = "Hanan Omar", Category = "صاحب مشروع", Age = 39, Gender = "أنثى", EmploymentType = "عمل حر" },
                new Respondent { Id = 20, FullName = "Amira Khalil", Category = "مدير فني", Age = 31, Gender = "أنثى", EmploymentType = "قطاع خاص" },
                new Respondent { Id = 21, FullName = "Mustafa Ali", Category = "موظف خاص", Age = 38, Gender = "ذكر", EmploymentType = "قطاع خاص" },
                new Respondent { Id = 22, FullName = "Dina Rami", Category = "صاحب محل", Age = 34, Gender = "أنثى", EmploymentType = "قطاع خاص" },
                new Respondent { Id = 23, FullName = "Omar Sami", Category = "رئيس شركة", Age = 52, Gender = "ذكر", EmploymentType = "قطاع خاص" },
                new Respondent { Id = 24, FullName = "Mona Fathy", Category = "موظف حكومي", Age = 37, Gender = "أنثى", EmploymentType = "قطاع عام" },
                new Respondent { Id = 25, FullName = "Rasha Ali", Category = "صاحب مشروع", Age = 29, Gender = "أنثى", EmploymentType = "عمل حر" },
                new Respondent { Id = 26, FullName = "Karim Zaki", Category = "مدير تنفيذي", Age = 44, Gender = "ذكر", EmploymentType = "قطاع خاص" },
                new Respondent { Id = 27, FullName = "Hany Kamel", Category = "موظف خاص", Age = 39, Gender = "ذكر", EmploymentType = "قطاع خاص" },
                new Respondent { Id = 28, FullName = "Sara Hassan", Category = "موظف حكومي", Age = 42, Gender = "أنثى", EmploymentType = "قطاع عام" },
                new Respondent { Id = 29, FullName = "Nour Ali", Category = "صاحب محل", Age = 30, Gender = "ذكر", EmploymentType = "قطاع خاص" },
                new Respondent { Id = 30, FullName = "Layla Hani", Category = "موظف خاص", Age = 25, Gender = "أنثى", EmploymentType = "قطاع خاص" }
            );
            modelBuilder.Entity<Survey>().HasData(
             new Survey { Id = 1, Title = "تحليل رضا الموظفين", CreatedDate = DateTime.Now.AddMonths(-6) },
             new Survey { Id = 2, Title = "الاحتياجات التدريبية", CreatedDate = DateTime.Now.AddMonths(-5) },
             new Survey { Id = 3, Title = "اتجاهات السوق الحالية", CreatedDate = DateTime.Now.AddMonths(-4) },
             new Survey { Id = 4, Title = "تقييم الأداء الوظيفي", CreatedDate = DateTime.Now.AddMonths(-3) },
             new Survey { Id = 5, Title = "أثر العمل عن بعد", CreatedDate = DateTime.Now.AddMonths(-2) },
             new Survey { Id = 6, Title = "تحليل استقرار الموظفين", CreatedDate = DateTime.Now.AddMonths(-1) },
             new Survey { Id = 7, Title = "دراسة مستوى الرضا عن الرواتب", CreatedDate = DateTime.Now.AddMonths(-7) },
             new Survey { Id = 8, Title = "تحليل الطلب على التدريب التقني", CreatedDate = DateTime.Now.AddMonths(-8) },
             new Survey { Id = 9, Title = "دراسة تحسين بيئة العمل", CreatedDate = DateTime.Now.AddMonths(-9) },
             new Survey { Id = 10, Title = "قياس ولاء الموظفين", CreatedDate = DateTime.Now.AddMonths(-10) },
             new Survey { Id = 11, Title = "تقييم الأداء الوظيفي للشركات الصغيرة", CreatedDate = DateTime.Now.AddMonths(-11) },
             new Survey { Id = 12, Title = "تحليل احتياجات الموظفين الجدد", CreatedDate = DateTime.Now.AddMonths(-12) },
             new Survey { Id = 13, Title = "دراسة تحسين تواصل الشركات", CreatedDate = DateTime.Now.AddMonths(-13) },
             new Survey { Id = 14, Title = "تحليل توجهات الموظفين المهنية", CreatedDate = DateTime.Now.AddMonths(-14) },
             new Survey { Id = 15, Title = "أثر التكنولوجيا على الأداء الوظيفي", CreatedDate = DateTime.Now.AddMonths(-15) },
new Survey { Id = 16, Title = "تحليل احتياجات سوق العمل", CreatedDate = DateTime.Now.AddMonths(-16) },
    new Survey { Id = 17, Title = "تحليل احتياجات العاملين عن بعد", CreatedDate = DateTime.Now.AddMonths(-17) },
    new Survey { Id = 18, Title = "استطلاع الرأي حول مزايا العمل", CreatedDate = DateTime.Now.AddMonths(-18) },
    new Survey { Id = 19, Title = "تحليل دور التدريب في تحسين الأداء", CreatedDate = DateTime.Now.AddMonths(-19) },
    new Survey { Id = 20, Title = "تحليل احتياجات الشركات الناشئة", CreatedDate = DateTime.Now.AddMonths(-20) },
    new Survey { Id = 21, Title = "قياس رضا العملاء الداخليين", CreatedDate = DateTime.Now.AddMonths(-21) },
    new Survey { Id = 22, Title = "تحليل ثقافة الشركات", CreatedDate = DateTime.Now.AddMonths(-22) },
    new Survey { Id = 23, Title = "قياس مستوى التحفيز عند الموظفين", CreatedDate = DateTime.Now.AddMonths(-23) },
    new Survey { Id = 24, Title = "تحليل العوامل المؤثرة على الإنتاجية", CreatedDate = DateTime.Now.AddMonths(-24) },
    new Survey { Id = 25, Title = "استطلاع احتياجات القيادة التنفيذية", CreatedDate = DateTime.Now.AddMonths(-25) },
    new Survey { Id = 26, Title = "تحليل مرونة بيئة العمل", CreatedDate = DateTime.Now.AddMonths(-26) },
    new Survey { Id = 27, Title = "تحليل رضا العاملين عن نظم الحوافز", CreatedDate = DateTime.Now.AddMonths(-27) },
    new Survey { Id = 28, Title = "تأثير ضغوط العمل على الأداء", CreatedDate = DateTime.Now.AddMonths(-28) },
    new Survey { Id = 29, Title = "دراسة حول الرفاهية الوظيفية", CreatedDate = DateTime.Now.AddMonths(-29) },
    new Survey { Id = 30, Title = "تحليل مستوى التدريب الوظيفي", CreatedDate = DateTime.Now.AddMonths(-30) }
);
            modelBuilder.Entity<Question>().HasData(
                new Question { Id = 1, Text = "هل أنت راضٍ عن وظيفتك الحالية؟", QuestionType = "نعم/لا", SurveyId = 1 },
                new Question { Id = 2, Text = "هل تحتاج إلى تدريب إضافي؟", QuestionType = "نعم/لا", SurveyId = 2 },
                new Question { Id = 3, Text = "هل تصف بيئة العمل في الشركة بأنها مناسبة؟", QuestionType = "نعم/لا", SurveyId = 9 },
                new Question { Id = 4, Text = "هل تفضل العمل عن بعد؟", QuestionType = "نعم/لا", SurveyId = 5 },
                new Question { Id = 5, Text = "هل تشعر أن راتبك الحالي ملائم؟", QuestionType = "نعم/لا", SurveyId = 7 },
                new Question { Id = 6, Text = "هل تشعر بالرضا عن فرص التدريب المقدمة لك؟", QuestionType = "نعم/لا", SurveyId = 8 },
                new Question { Id = 7, Text = "هل تشعر بأن عملك محل تقدير؟", QuestionType = "نعم/لا", SurveyId = 10 },
                new Question { Id = 8, Text = "هل تشعر بالتوازن بين العمل والحياة؟", QuestionType = "نعم/لا", SurveyId = 19 },
                new Question { Id = 9, Text = "هل تشعر بأن الشركة تدعم تطورك الوظيفي؟", QuestionType = "نعم/لا", SurveyId = 8 },
                new Question { Id = 10, Text = "هل ترغب في المزيد من المرونة في أوقات العمل؟", QuestionType = "نعم/لا", SurveyId = 26 },
                new Question { Id = 11, Text = "هل تشعر بالانتماء إلى الشركة؟", QuestionType = "نعم/لا", SurveyId = 22 },
                new Question { Id = 12, Text = "هل أنت راضٍ عن نظام الحوافز في الشركة؟", QuestionType = "نعم/لا", SurveyId = 27 },
                new Question { Id = 13, Text = "هل تشعر بأن الضغوط في عملك مناسبة؟", QuestionType = "نعم/لا", SurveyId = 28 },
                new Question { Id = 14, Text = "هل تشعر بأن الحوافز المقدمة كافية؟", QuestionType = "نعم/لا", SurveyId = 18 },
                new Question { Id = 15, Text = "هل أنت راضٍ عن توافر الأدوات التكنولوجية الحديثة في العمل؟", QuestionType = "نعم/لا", SurveyId = 15 },
                new Question { Id = 16, Text = "هل تعتبر فرص الترقية بالشركة كافية؟", QuestionType = "نعم/لا", SurveyId = 4 },
                new Question { Id = 17, Text = "هل تشعر بأن العمل الحالي يوفر فرصاً للتقدم؟", QuestionType = "نعم/لا", SurveyId = 3 },
                new Question { Id = 18, Text = "هل تشعر أن ثقافة الشركة إيجابية؟", QuestionType = "نعم/لا", SurveyId = 22 },
                new Question { Id = 19, Text = "هل تحتاج إلى دعم إضافي من المدير المباشر؟", QuestionType = "نعم/لا", SurveyId = 4 },
                new Question { Id = 20, Text = "هل تعتبر بيئة العمل مرنة؟", QuestionType = "نعم/لا", SurveyId = 26 },
                new Question { Id = 21, Text = "هل ترى أن القيادة التنفيذية توفر دعماً كافياً؟", QuestionType = "نعم/لا", SurveyId = 25 },
                new Question { Id = 22, Text = "هل ترغب في فرص إضافية للتطوير الشخصي؟", QuestionType = "نعم/لا", SurveyId = 23 },
                new Question { Id = 23, Text = "هل تشعر بأن العمل يحقق لك أهدافك المهنية؟", QuestionType = "نعم/لا", SurveyId = 30 },
                new Question { Id = 24, Text = "هل ترى أن الضغوط في العمل تؤثر على إنتاجيتك؟", QuestionType = "نعم/لا", SurveyId = 28 },
                new Question { Id = 25, Text = "هل ترغب في تحسين بيئة العمل؟", QuestionType = "نعم/لا", SurveyId = 24 },
                new Question { Id = 26, Text = "هل تشعر بالرضا عن مستوى التقدير المهني؟", QuestionType = "نعم/لا", SurveyId = 23 },
                new Question { Id = 27, Text = "هل تشعر بأن التدريب الذي حصلت عليه كان فعالاً؟", QuestionType = "نعم/لا", SurveyId = 19 },
                new Question { Id = 28, Text = "هل تود العمل على تطوير مهاراتك؟", QuestionType = "نعم/لا", SurveyId = 29 },
                new Question { Id = 29, Text = "هل ترى أن فريق العمل يدعمك بشكل كافٍ؟", QuestionType = "نعم/لا", SurveyId = 20 },
                new Question { Id = 30, Text = "هل تشعر بأن العمل يساهم في نموك الشخصي؟", QuestionType = "نعم/لا", SurveyId = 1 }
            );

            modelBuilder.Entity<SurveyResponse>().HasData(
                new SurveyResponse { Id = 1, RespondentId = 1, SurveyId = 1, ResponseDate = DateTime.Now.AddDays(-30) },
                new SurveyResponse { Id = 2, RespondentId = 2, SurveyId = 2, ResponseDate = DateTime.Now.AddDays(-29) },
                new SurveyResponse { Id = 3, RespondentId = 3, SurveyId = 3, ResponseDate = DateTime.Now.AddDays(-28) },
                new SurveyResponse { Id = 4, RespondentId = 4, SurveyId = 4, ResponseDate = DateTime.Now.AddDays(-27) },
                new SurveyResponse { Id = 5, RespondentId = 5, SurveyId = 5, ResponseDate = DateTime.Now.AddDays(-26) },
                new SurveyResponse { Id = 6, RespondentId = 6, SurveyId = 6, ResponseDate = DateTime.Now.AddDays(-25) },
                new SurveyResponse { Id = 7, RespondentId = 7, SurveyId = 7, ResponseDate = DateTime.Now.AddDays(-24) },
                new SurveyResponse { Id = 8, RespondentId = 8, SurveyId = 8, ResponseDate = DateTime.Now.AddDays(-23) },
                new SurveyResponse { Id = 9, RespondentId = 9, SurveyId = 9, ResponseDate = DateTime.Now.AddDays(-22) },
                new SurveyResponse { Id = 10, RespondentId = 10, SurveyId = 10, ResponseDate = DateTime.Now.AddDays(-21) },
                new SurveyResponse { Id = 11, RespondentId = 11, SurveyId = 11, ResponseDate = DateTime.Now.AddDays(-20) },
                new SurveyResponse { Id = 12, RespondentId = 12, SurveyId = 12, ResponseDate = DateTime.Now.AddDays(-19) },
                new SurveyResponse { Id = 13, RespondentId = 13, SurveyId = 13, ResponseDate = DateTime.Now.AddDays(-18) },
                new SurveyResponse { Id = 14, RespondentId = 14, SurveyId = 14, ResponseDate = DateTime.Now.AddDays(-17) },
                new SurveyResponse { Id = 15, RespondentId = 15, SurveyId = 15, ResponseDate = DateTime.Now.AddDays(-16) },
                new SurveyResponse { Id = 16, RespondentId = 16, SurveyId = 16, ResponseDate = DateTime.Now.AddDays(-15) },
                new SurveyResponse { Id = 17, RespondentId = 17, SurveyId = 17, ResponseDate = DateTime.Now.AddDays(-14) },
                new SurveyResponse { Id = 18, RespondentId = 18, SurveyId = 18, ResponseDate = DateTime.Now.AddDays(-13) },
                new SurveyResponse { Id = 19, RespondentId = 19, SurveyId = 19, ResponseDate = DateTime.Now.AddDays(-12) },
                new SurveyResponse { Id = 20, RespondentId = 20, SurveyId = 20, ResponseDate = DateTime.Now.AddDays(-11) },
                new SurveyResponse { Id = 21, RespondentId = 21, SurveyId = 21, ResponseDate = DateTime.Now.AddDays(-10) },
                new SurveyResponse { Id = 22, RespondentId = 22, SurveyId = 22, ResponseDate = DateTime.Now.AddDays(-9) },
                new SurveyResponse { Id = 23, RespondentId = 23, SurveyId = 23, ResponseDate = DateTime.Now.AddDays(-8) },
                new SurveyResponse { Id = 24, RespondentId = 24, SurveyId = 24, ResponseDate = DateTime.Now.AddDays(-7) },
                new SurveyResponse { Id = 25, RespondentId = 25, SurveyId = 25, ResponseDate = DateTime.Now.AddDays(-6) },
                new SurveyResponse { Id = 26, RespondentId = 26, SurveyId = 26, ResponseDate = DateTime.Now.AddDays(-5) },
                new SurveyResponse { Id = 27, RespondentId = 27, SurveyId = 27, ResponseDate = DateTime.Now.AddDays(-4) },
                new SurveyResponse { Id = 28, RespondentId = 28, SurveyId = 28, ResponseDate = DateTime.Now.AddDays(-3) },
                new SurveyResponse { Id = 29, RespondentId = 29, SurveyId = 29, ResponseDate = DateTime.Now.AddDays(-2) },
                new SurveyResponse { Id = 30, RespondentId = 30, SurveyId = 30, ResponseDate = DateTime.Now.AddDays(-1) }
            );
            modelBuilder.Entity<Response>().HasData(
                new Response { Id = 1, Answer = true, QuestionId = 1, RespondentId = 1 },  // راضٍ للغاية
                new Response { Id = 2, Answer = true, QuestionId = 2, RespondentId = 2 },  // نعم، أحتاج تدريب
                new Response { Id = 3, Answer = true, QuestionId = 4, RespondentId = 3 },  // بيئة العمل جيدة بشكل عام
                new Response { Id = 4, Answer = true, QuestionId = 5, RespondentId = 4 },  // أفضّل العمل عن بعد
                new Response { Id = 5, Answer = false, QuestionId = 6, RespondentId = 5 },  // الراتب غير كافٍ
                new Response { Id = 6, Answer = true, QuestionId = 7, RespondentId = 6 },  // التدريب المتاح جيد
                new Response { Id = 7, Answer = true, QuestionId = 8, RespondentId = 7 },  // أحتاج لدورات في القيادة
                new Response { Id = 8, Answer = true, QuestionId = 9, RespondentId = 8 },  // العلاقة مع المدير جيدة
                new Response { Id = 9, Answer = true, QuestionId = 10, RespondentId = 9 }, // نعم، أشعر بالتقدير
                new Response { Id = 10, Answer = false, QuestionId = 11, RespondentId = 10 }, // شركة متوسطة الحجم
                new Response { Id = 11, Answer = true, QuestionId = 12, RespondentId = 11 }, // أدوات التكنولوجيا مرضية
                new Response { Id = 12, Answer = false, QuestionId = 24, RespondentId = 12 }, // مرونة العمل غير كافية
                new Response { Id = 13, Answer = false, QuestionId = 21, RespondentId = 13 }, // لا أعمل ساعات إضافية
                new Response { Id = 14, Answer = true, QuestionId = 22, RespondentId = 14 }, // الشركة تدعم التطور المهني
                new Response { Id = 15, Answer = true, QuestionId = 23, RespondentId = 15 }, // الفوائد الصحية كافية
                new Response { Id = 16, Answer = true, QuestionId = 24, RespondentId = 16 }, // أحتاج إلى مرونة أكبر في أوقات العمل
                new Response { Id = 17, Answer = true, QuestionId = 25, RespondentId = 17 }, // الجانب المالي
                new Response { Id = 18, Answer = true, QuestionId = 27, RespondentId = 18 }, // الضغوط ناتجة عن قلة الموظفين
                new Response { Id = 19, Answer = false, QuestionId = 28, RespondentId = 19 }, // فرص الترقية محدودة
                new Response { Id = 20, Answer = true, QuestionId = 29, RespondentId = 20 }, // نعم، أشعر بالانتماء
                new Response { Id = 21, Answer = false, QuestionId = 30, RespondentId = 21 }, // التدريب غير كافٍ
                new Response { Id = 22, Answer = true, QuestionId = 4, RespondentId = 22 },  // العلاقات بين الموظفين جيدة
                new Response { Id = 23, Answer = false, QuestionId = 2, RespondentId = 23 }, // لا، لا أحتاج إلى تدريب
                new Response { Id = 24, Answer = false, QuestionId = 15, RespondentId = 24 }, // تجهيزات العمل تحتاج إلى تحسين
                new Response { Id = 25, Answer = true, QuestionId = 8, RespondentId = 25 },  // أحتاج للتدريب على تقنيات جديدة
                new Response { Id = 26, Answer = true, QuestionId = 10, RespondentId = 26 }, // أشعر بالتقدير
                new Response { Id = 27, Answer = false, QuestionId = 16, RespondentId = 27 }, // الحوافز غير مشجعة
                new Response { Id = 28, Answer = true, QuestionId = 6, RespondentId = 28 },  // أحتاج لزيادة الرواتب
                new Response { Id = 29, Answer = true, QuestionId = 8, RespondentId = 29 },  // أحتاج إلى دورات القيادة
                new Response { Id = 30, Answer = true, QuestionId = 14, RespondentId = 30 }  // التوازن بين العمل والحياة مناسب
            );
        }
    }
}
