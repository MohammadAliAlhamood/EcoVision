using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EcoVisionWeb.Migrations
{
    /// <inheritdoc />
    public partial class DBCON : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StreetAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Respondents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmploymentType = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Respondents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Surveys",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Surveys", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Questions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuestionType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SurveyId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Questions_Surveys_SurveyId",
                        column: x => x.SurveyId,
                        principalTable: "Surveys",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SurveyResponses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RespondentId = table.Column<int>(type: "int", nullable: false),
                    SurveyId = table.Column<int>(type: "int", nullable: false),
                    ResponseDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SurveyResponses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SurveyResponses_Respondents_RespondentId",
                        column: x => x.RespondentId,
                        principalTable: "Respondents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SurveyResponses_Surveys_SurveyId",
                        column: x => x.SurveyId,
                        principalTable: "Surveys",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Responses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Answer = table.Column<bool>(type: "bit", nullable: false),
                    QuestionId = table.Column<int>(type: "int", nullable: false),
                    RespondentId = table.Column<int>(type: "int", nullable: false),
                    SurveyResponseId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Responses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Responses_Questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "Questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Responses_Respondents_RespondentId",
                        column: x => x.RespondentId,
                        principalTable: "Respondents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Responses_SurveyResponses_SurveyResponseId",
                        column: x => x.SurveyResponseId,
                        principalTable: "SurveyResponses",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Respondents",
                columns: new[] { "Id", "Age", "Category", "EmploymentType", "FullName", "Gender" },
                values: new object[,]
                {
                    { 1, 34, "موظف حكومي", "قطاع عام", "Ahmed Ali", "ذكر" },
                    { 2, 42, "مدير تنفيذي", "قطاع خاص", "Sarah Khaled", "أنثى" },
                    { 3, 29, "صاحب مشروع", "عمل حر", "Omar Saeed", "ذكر" },
                    { 4, 37, "موظف خاص", "قطاع خاص", "Huda Hassan", "أنثى" },
                    { 5, 50, "رئيس شركة", "قطاع خاص", "Khaled Mansour", "ذكر" },
                    { 6, 27, "صاحب مشروع", "عمل حر", "Layla Nabil", "أنثى" },
                    { 7, 30, "موظف حكومي", "قطاع عام", "Mohamed Adel", "ذكر" },
                    { 8, 38, "مدير فني", "قطاع خاص", "Yasmeen Sameh", "أنثى" },
                    { 9, 40, "صاحب محل", "قطاع خاص", "Sami Salem", "ذكر" },
                    { 10, 35, "مدير تنفيذي", "قطاع خاص", "Amal Youssef", "أنثى" },
                    { 11, 33, "صاحب مشروع", "عمل حر", "Nadia Ali", "أنثى" },
                    { 12, 36, "موظف حكومي", "قطاع عام", "Hassan Karim", "ذكر" },
                    { 13, 44, "مدير فني", "قطاع خاص", "Salim Fathy", "ذكر" },
                    { 14, 32, "مدير تنفيذي", "قطاع خاص", "Aisha Omar", "أنثى" },
                    { 15, 28, "صاحب محل", "قطاع خاص", "Tariq Zain", "ذكر" },
                    { 16, 40, "موظف خاص", "قطاع خاص", "Rania Hussein", "أنثى" },
                    { 17, 45, "موظف حكومي", "قطاع عام", "Ola Samir", "أنثى" },
                    { 18, 41, "مدير تنفيذي", "قطاع خاص", "Fadi Said", "ذكر" },
                    { 19, 39, "صاحب مشروع", "عمل حر", "Hanan Omar", "أنثى" },
                    { 20, 31, "مدير فني", "قطاع خاص", "Amira Khalil", "أنثى" },
                    { 21, 38, "موظف خاص", "قطاع خاص", "Mustafa Ali", "ذكر" },
                    { 22, 34, "صاحب محل", "قطاع خاص", "Dina Rami", "أنثى" },
                    { 23, 52, "رئيس شركة", "قطاع خاص", "Omar Sami", "ذكر" },
                    { 24, 37, "موظف حكومي", "قطاع عام", "Mona Fathy", "أنثى" },
                    { 25, 29, "صاحب مشروع", "عمل حر", "Rasha Ali", "أنثى" },
                    { 26, 44, "مدير تنفيذي", "قطاع خاص", "Karim Zaki", "ذكر" },
                    { 27, 39, "موظف خاص", "قطاع خاص", "Hany Kamel", "ذكر" },
                    { 28, 42, "موظف حكومي", "قطاع عام", "Sara Hassan", "أنثى" },
                    { 29, 30, "صاحب محل", "قطاع خاص", "Nour Ali", "ذكر" },
                    { 30, 25, "موظف خاص", "قطاع خاص", "Layla Hani", "أنثى" }
                });

            migrationBuilder.InsertData(
                table: "Surveys",
                columns: new[] { "Id", "CreatedDate", "Title" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 5, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3371), "تحليل رضا الموظفين" },
                    { 2, new DateTime(2024, 6, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3391), "الاحتياجات التدريبية" },
                    { 3, new DateTime(2024, 7, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3393), "اتجاهات السوق الحالية" },
                    { 4, new DateTime(2024, 8, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3394), "تقييم الأداء الوظيفي" },
                    { 5, new DateTime(2024, 9, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3395), "أثر العمل عن بعد" },
                    { 6, new DateTime(2024, 10, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3396), "تحليل استقرار الموظفين" },
                    { 7, new DateTime(2024, 4, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3397), "دراسة مستوى الرضا عن الرواتب" },
                    { 8, new DateTime(2024, 3, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3398), "تحليل الطلب على التدريب التقني" },
                    { 9, new DateTime(2024, 2, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3400), "دراسة تحسين بيئة العمل" },
                    { 10, new DateTime(2024, 1, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3401), "قياس ولاء الموظفين" },
                    { 11, new DateTime(2023, 12, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3402), "تقييم الأداء الوظيفي للشركات الصغيرة" },
                    { 12, new DateTime(2023, 11, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3404), "تحليل احتياجات الموظفين الجدد" },
                    { 13, new DateTime(2023, 10, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3406), "دراسة تحسين تواصل الشركات" },
                    { 14, new DateTime(2023, 9, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3407), "تحليل توجهات الموظفين المهنية" },
                    { 15, new DateTime(2023, 8, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3409), "أثر التكنولوجيا على الأداء الوظيفي" },
                    { 16, new DateTime(2023, 7, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3410), "تحليل احتياجات سوق العمل" },
                    { 17, new DateTime(2023, 6, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3411), "تحليل احتياجات العاملين عن بعد" },
                    { 18, new DateTime(2023, 5, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3412), "استطلاع الرأي حول مزايا العمل" },
                    { 19, new DateTime(2023, 4, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3413), "تحليل دور التدريب في تحسين الأداء" },
                    { 20, new DateTime(2023, 3, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3414), "تحليل احتياجات الشركات الناشئة" },
                    { 21, new DateTime(2023, 2, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3416), "قياس رضا العملاء الداخليين" },
                    { 22, new DateTime(2023, 1, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3417), "تحليل ثقافة الشركات" },
                    { 23, new DateTime(2022, 12, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3418), "قياس مستوى التحفيز عند الموظفين" },
                    { 24, new DateTime(2022, 11, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3419), "تحليل العوامل المؤثرة على الإنتاجية" },
                    { 25, new DateTime(2022, 10, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3420), "استطلاع احتياجات القيادة التنفيذية" },
                    { 26, new DateTime(2022, 9, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3421), "تحليل مرونة بيئة العمل" },
                    { 27, new DateTime(2022, 8, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3422), "تحليل رضا العاملين عن نظم الحوافز" },
                    { 28, new DateTime(2022, 7, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3423), "تأثير ضغوط العمل على الأداء" },
                    { 29, new DateTime(2022, 6, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3424), "دراسة حول الرفاهية الوظيفية" },
                    { 30, new DateTime(2022, 5, 13, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3425), "تحليل مستوى التدريب الوظيفي" }
                });

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "QuestionType", "SurveyId", "Text" },
                values: new object[,]
                {
                    { 1, "نعم/لا", 1, "هل أنت راضٍ عن وظيفتك الحالية؟" },
                    { 2, "نعم/لا", 2, "هل تحتاج إلى تدريب إضافي؟" },
                    { 3, "نعم/لا", 9, "هل تصف بيئة العمل في الشركة بأنها مناسبة؟" },
                    { 4, "نعم/لا", 5, "هل تفضل العمل عن بعد؟" },
                    { 5, "نعم/لا", 7, "هل تشعر أن راتبك الحالي ملائم؟" },
                    { 6, "نعم/لا", 8, "هل تشعر بالرضا عن فرص التدريب المقدمة لك؟" },
                    { 7, "نعم/لا", 10, "هل تشعر بأن عملك محل تقدير؟" },
                    { 8, "نعم/لا", 19, "هل تشعر بالتوازن بين العمل والحياة؟" },
                    { 9, "نعم/لا", 8, "هل تشعر بأن الشركة تدعم تطورك الوظيفي؟" },
                    { 10, "نعم/لا", 26, "هل ترغب في المزيد من المرونة في أوقات العمل؟" },
                    { 11, "نعم/لا", 22, "هل تشعر بالانتماء إلى الشركة؟" },
                    { 12, "نعم/لا", 27, "هل أنت راضٍ عن نظام الحوافز في الشركة؟" },
                    { 13, "نعم/لا", 28, "هل تشعر بأن الضغوط في عملك مناسبة؟" },
                    { 14, "نعم/لا", 18, "هل تشعر بأن الحوافز المقدمة كافية؟" },
                    { 15, "نعم/لا", 15, "هل أنت راضٍ عن توافر الأدوات التكنولوجية الحديثة في العمل؟" },
                    { 16, "نعم/لا", 4, "هل تعتبر فرص الترقية بالشركة كافية؟" },
                    { 17, "نعم/لا", 3, "هل تشعر بأن العمل الحالي يوفر فرصاً للتقدم؟" },
                    { 18, "نعم/لا", 22, "هل تشعر أن ثقافة الشركة إيجابية؟" },
                    { 19, "نعم/لا", 4, "هل تحتاج إلى دعم إضافي من المدير المباشر؟" },
                    { 20, "نعم/لا", 26, "هل تعتبر بيئة العمل مرنة؟" },
                    { 21, "نعم/لا", 25, "هل ترى أن القيادة التنفيذية توفر دعماً كافياً؟" },
                    { 22, "نعم/لا", 23, "هل ترغب في فرص إضافية للتطوير الشخصي؟" },
                    { 23, "نعم/لا", 30, "هل تشعر بأن العمل يحقق لك أهدافك المهنية؟" },
                    { 24, "نعم/لا", 28, "هل ترى أن الضغوط في العمل تؤثر على إنتاجيتك؟" },
                    { 25, "نعم/لا", 24, "هل ترغب في تحسين بيئة العمل؟" },
                    { 26, "نعم/لا", 23, "هل تشعر بالرضا عن مستوى التقدير المهني؟" },
                    { 27, "نعم/لا", 19, "هل تشعر بأن التدريب الذي حصلت عليه كان فعالاً؟" },
                    { 28, "نعم/لا", 29, "هل تود العمل على تطوير مهاراتك؟" },
                    { 29, "نعم/لا", 20, "هل ترى أن فريق العمل يدعمك بشكل كافٍ؟" },
                    { 30, "نعم/لا", 1, "هل تشعر بأن العمل يساهم في نموك الشخصي؟" }
                });

            migrationBuilder.InsertData(
                table: "SurveyResponses",
                columns: new[] { "Id", "RespondentId", "ResponseDate", "SurveyId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2024, 10, 14, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3524), 1 },
                    { 2, 2, new DateTime(2024, 10, 15, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3529), 2 },
                    { 3, 3, new DateTime(2024, 10, 16, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3530), 3 },
                    { 4, 4, new DateTime(2024, 10, 17, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3531), 4 },
                    { 5, 5, new DateTime(2024, 10, 18, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3533), 5 },
                    { 6, 6, new DateTime(2024, 10, 19, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3534), 6 },
                    { 7, 7, new DateTime(2024, 10, 20, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3535), 7 },
                    { 8, 8, new DateTime(2024, 10, 21, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3536), 8 },
                    { 9, 9, new DateTime(2024, 10, 22, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3537), 9 },
                    { 10, 10, new DateTime(2024, 10, 23, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3538), 10 },
                    { 11, 11, new DateTime(2024, 10, 24, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3540), 11 },
                    { 12, 12, new DateTime(2024, 10, 25, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3541), 12 },
                    { 13, 13, new DateTime(2024, 10, 26, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3542), 13 },
                    { 14, 14, new DateTime(2024, 10, 27, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3543), 14 },
                    { 15, 15, new DateTime(2024, 10, 28, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3544), 15 },
                    { 16, 16, new DateTime(2024, 10, 29, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3545), 16 },
                    { 17, 17, new DateTime(2024, 10, 30, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3546), 17 },
                    { 18, 18, new DateTime(2024, 10, 31, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3547), 18 },
                    { 19, 19, new DateTime(2024, 11, 1, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3549), 19 },
                    { 20, 20, new DateTime(2024, 11, 2, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3550), 20 },
                    { 21, 21, new DateTime(2024, 11, 3, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3551), 21 },
                    { 22, 22, new DateTime(2024, 11, 4, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3553), 22 },
                    { 23, 23, new DateTime(2024, 11, 5, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3554), 23 },
                    { 24, 24, new DateTime(2024, 11, 6, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3555), 24 },
                    { 25, 25, new DateTime(2024, 11, 7, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3556), 25 },
                    { 26, 26, new DateTime(2024, 11, 8, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3557), 26 },
                    { 27, 27, new DateTime(2024, 11, 9, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3558), 27 },
                    { 28, 28, new DateTime(2024, 11, 10, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3559), 28 },
                    { 29, 29, new DateTime(2024, 11, 11, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3560), 29 },
                    { 30, 30, new DateTime(2024, 11, 12, 13, 41, 49, 752, DateTimeKind.Local).AddTicks(3562), 30 }
                });

            migrationBuilder.InsertData(
                table: "Responses",
                columns: new[] { "Id", "Answer", "QuestionId", "RespondentId", "SurveyResponseId" },
                values: new object[,]
                {
                    { 1, true, 1, 1, null },
                    { 2, true, 2, 2, null },
                    { 3, true, 4, 3, null },
                    { 4, true, 5, 4, null },
                    { 5, false, 6, 5, null },
                    { 6, true, 7, 6, null },
                    { 7, true, 8, 7, null },
                    { 8, true, 9, 8, null },
                    { 9, true, 10, 9, null },
                    { 10, false, 11, 10, null },
                    { 11, true, 12, 11, null },
                    { 12, false, 24, 12, null },
                    { 13, false, 21, 13, null },
                    { 14, true, 22, 14, null },
                    { 15, true, 23, 15, null },
                    { 16, true, 24, 16, null },
                    { 17, true, 25, 17, null },
                    { 18, true, 27, 18, null },
                    { 19, false, 28, 19, null },
                    { 20, true, 29, 20, null },
                    { 21, false, 30, 21, null },
                    { 22, true, 4, 22, null },
                    { 23, false, 2, 23, null },
                    { 24, false, 15, 24, null },
                    { 25, true, 8, 25, null },
                    { 26, true, 10, 26, null },
                    { 27, false, 16, 27, null },
                    { 28, true, 6, 28, null },
                    { 29, true, 8, 29, null },
                    { 30, true, 14, 30, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Questions_SurveyId",
                table: "Questions",
                column: "SurveyId");

            migrationBuilder.CreateIndex(
                name: "IX_Responses_QuestionId",
                table: "Responses",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_Responses_RespondentId",
                table: "Responses",
                column: "RespondentId");

            migrationBuilder.CreateIndex(
                name: "IX_Responses_SurveyResponseId",
                table: "Responses",
                column: "SurveyResponseId");

            migrationBuilder.CreateIndex(
                name: "IX_SurveyResponses_RespondentId",
                table: "SurveyResponses",
                column: "RespondentId");

            migrationBuilder.CreateIndex(
                name: "IX_SurveyResponses_SurveyId",
                table: "SurveyResponses",
                column: "SurveyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Responses");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Questions");

            migrationBuilder.DropTable(
                name: "SurveyResponses");

            migrationBuilder.DropTable(
                name: "Respondents");

            migrationBuilder.DropTable(
                name: "Surveys");
        }
    }
}
