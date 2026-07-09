using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawidy.Domain.Entities;
using Mawidy.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Mawidy.Infrastructure.Persistence
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            // Apply any pending migrations automatically on startup
            await context.Database.MigrateAsync();

            // Force update Governorates to clean Arabic names, emojis, and regions
            var govUpdates = new List<Governorate>
            {
                new Governorate { Id =  1, Name = "القاهرة", NameAr = "القاهرة", NameEn = "Cairo", Region = "القاهرة الكبرى", Emoji = "🕌", SortOrder = 1, CenterLatitude = 30.0626, CenterLongitude = 31.2497 },
                new Governorate { Id =  2, Name = "الجيزة", NameAr = "الجيزة", NameEn = "Giza", Region = "القاهرة الكبرى", Emoji = "📐", SortOrder = 2, CenterLatitude = 30.0131, CenterLongitude = 31.2089 },
                new Governorate { Id =  3, Name = "القليوبية", NameAr = "القليوبية", NameEn = "Qalyubia", Region = "القاهرة الكبرى", Emoji = "🌳", SortOrder = 3, CenterLatitude = 30.3292, CenterLongitude = 31.2168 },
                new Governorate { Id =  4, Name = "الإسكندرية", NameAr = "الإسكندرية", NameEn = "Alexandria", Region = "الساحل الشمالي", Emoji = "⚓", SortOrder = 4, CenterLatitude = 31.2001, CenterLongitude = 29.9187 },
                new Governorate { Id =  5, Name = "البحيرة", NameAr = "البحيرة", NameEn = "Beheira", Region = "الدلتا", Emoji = "🌾", SortOrder = 5, CenterLatitude = 30.8480, CenterLongitude = 30.3436 },
                new Governorate { Id =  6, Name = "الغربية", NameAr = "الغربية", NameEn = "Gharbia", Region = "الدلتا", Emoji = "🏭", SortOrder = 6, CenterLatitude = 30.8753, CenterLongitude = 31.0364 },
                new Governorate { Id =  7, Name = "المنوفية", NameAr = "المنوفية", NameEn = "Monufia", Region = "الدلتا", Emoji = "📝", SortOrder = 7, CenterLatitude = 30.5965, CenterLongitude = 30.9876 },
                new Governorate { Id =  8, Name = "الدقهلية", NameAr = "الدقهلية", NameEn = "Dakahlia", Region = "الدلتا", Emoji = "📚", SortOrder = 8, CenterLatitude = 31.0409, CenterLongitude = 31.3819 },
                new Governorate { Id =  9, Name = "الشرقية", NameAr = "الشرقية", NameEn = "Sharqia", Region = "الدلتا", Emoji = "🐴", SortOrder = 9, CenterLatitude = 30.7226, CenterLongitude = 31.7231 },
                new Governorate { Id = 10, Name = "كفر الشيخ", NameAr = "كفر الشيخ", NameEn = "Kafr el-Sheikh", Region = "الدلتا", Emoji = "🐟", SortOrder = 10, CenterLatitude = 31.1107, CenterLongitude = 30.9388 },
                new Governorate { Id = 11, Name = "دمياط", NameAr = "دمياط", NameEn = "Damietta", Region = "الدلتا", Emoji = "⛵", SortOrder = 11, CenterLatitude = 31.4165, CenterLongitude = 31.8133 },
                new Governorate { Id = 12, Name = "الإسماعيلية", NameAr = "الإسماعيلية", NameEn = "Ismailia", Region = "مدن القناة", Emoji = "🥭", SortOrder = 12, CenterLatitude = 30.5965, CenterLongitude = 32.2715 },
                new Governorate { Id = 13, Name = "بورسعيد", NameAr = "بورسعيد", NameEn = "Port Said", Region = "مدن القناة", Emoji = "🚢", SortOrder = 13, CenterLatitude = 31.2565, CenterLongitude = 32.2841 },
                new Governorate { Id = 14, Name = "السويس", NameAr = "السويس", NameEn = "Suez", Region = "مدن القناة", Emoji = "🌊", SortOrder = 14, CenterLatitude = 29.9668, CenterLongitude = 32.5498 },
                new Governorate { Id = 15, Name = "شمال سيناء", NameAr = "شمال سيناء", NameEn = "North Sinai", Region = "سيناء", Emoji = "🌴", SortOrder = 15, CenterLatitude = 30.2841, CenterLongitude = 33.6259 },
                new Governorate { Id = 16, Name = "جنوب سيناء", NameAr = "جنوب سيناء", NameEn = "South Sinai", Region = "سيناء", Emoji = "⛰️", SortOrder = 16, CenterLatitude = 28.5388, CenterLongitude = 33.9981 },
                new Governorate { Id = 17, Name = "الفيوم", NameAr = "الفيوم", NameEn = "Faiyum", Region = "الصعيد", Emoji = "🏺", SortOrder = 17, CenterLatitude = 29.3084, CenterLongitude = 30.8428 },
                new Governorate { Id = 18, Name = "بني سويف", NameAr = "بني سويف", NameEn = "Beni Suef", Region = "الصعيد", Emoji = "🏛️", SortOrder = 18, CenterLatitude = 29.0661, CenterLongitude = 31.0994 },
                new Governorate { Id = 19, Name = "المنيا", NameAr = "المنيا", NameEn = "Minya", Region = "الصعيد", Emoji = "🏹", SortOrder = 19, CenterLatitude = 28.0871, CenterLongitude = 30.7618 },
                new Governorate { Id = 20, Name = "أسيوط", NameAr = "أسيوط", NameEn = "Asyut", Region = "الصعيد", Emoji = "🦅", SortOrder = 20, CenterLatitude = 27.1809, CenterLongitude = 31.1837 },
                new Governorate { Id = 21, Name = "سوهاج", NameAr = "سوهاج", NameEn = "Sohag", Region = "الصعيد", Emoji = "🏺", SortOrder = 21, CenterLatitude = 26.5569, CenterLongitude = 31.6948 },
                new Governorate { Id = 22, Name = "قنا", NameAr = "قنا", NameEn = "Qena", Region = "الصعيد", Emoji = "🏺", SortOrder = 22, CenterLatitude = 26.1551, CenterLongitude = 32.7160 },
                new Governorate { Id = 23, Name = "الأقصر", NameAr = "الأقصر", NameEn = "Luxor", Region = "الصعيد", Emoji = "👑", SortOrder = 23, CenterLatitude = 25.6872, CenterLongitude = 32.6396 },
                new Governorate { Id = 24, Name = "أسوان", NameAr = "أسوان", NameEn = "Aswan", Region = "الصعيد", Emoji = "☀️", SortOrder = 24, CenterLatitude = 24.0889, CenterLongitude = 32.8998 },
                new Governorate { Id = 25, Name = "مطروح", NameAr = "مطروح", NameEn = "Matrouh", Region = "الساحل الشمالي", Emoji = "🏖️", SortOrder = 25, CenterLatitude = 31.3543, CenterLongitude = 27.2373 },
                new Governorate { Id = 26, Name = "البحر الأحمر", NameAr = "البحر الأحمر", NameEn = "Red Sea", Region = "الساحل الشرقي", Emoji = "🐠", SortOrder = 26, CenterLatitude = 24.6826, CenterLongitude = 34.1531 },
                new Governorate { Id = 27, Name = "الوادي الجديد", NameAr = "الوادي الجديد", NameEn = "New Valley", Region = "الصحراء الغربية", Emoji = "🌴", SortOrder = 27, CenterLatitude = 25.4889, CenterLongitude = 29.0000 }
            };

            foreach (var gov in govUpdates)
            {
                var existing = await context.Governorates.FindAsync(gov.Id);
                if (existing != null)
                {
                    existing.Name = gov.NameAr;
                    existing.NameAr = gov.NameAr;
                    existing.NameEn = gov.NameEn;
                    existing.Region = gov.Region;
                    existing.Emoji = gov.Emoji;
                    existing.SortOrder = gov.SortOrder;
                }
            }
            await context.SaveChangesAsync();

            // Detect Mojibake in seeded data
            bool mustReSeed = false;
            var testOp = await context.Operators.FirstOrDefaultAsync(o => o.Key == "vodafone");
            if (testOp != null && (testOp.NameAr.Contains("U") || testOp.NameAr.Contains("?") || testOp.NameAr.Contains("O")))
            {
                mustReSeed = true;
            }

            if (mustReSeed)
            {
                // Clear existing corrupted seeded data to avoid duplicate key or formatting issues
                context.LegalCases.RemoveRange(context.LegalCases);
                context.CourtServices.RemoveRange(context.CourtServices);
                context.CourtDepartments.RemoveRange(context.CourtDepartments);
                context.Branches.RemoveRange(context.Branches);
                context.Districts.RemoveRange(context.Districts);
                context.ServiceDocuments.RemoveRange(context.ServiceDocuments);
                context.OperatorServices.RemoveRange(context.OperatorServices);
                context.Operators.RemoveRange(context.Operators);
                await context.SaveChangesAsync();
            }

            if (!await context.Operators.AnyAsync())
            {
                var cairo = await context.Governorates.FindAsync(1);
                var giza = await context.Governorates.FindAsync(2);
                var alex = await context.Governorates.FindAsync(4);
                var qalyubia = await context.Governorates.FindAsync(3);
                var gharbia = await context.Governorates.FindAsync(6);

                // 1. Seed Operators
                var operators = new List<Operator>
                {
                    new Operator { Key = "vodafone", NameAr = "فودافون", Color = "#E53935", BgColor = "#ffebee", Emoji = "🔴", Hotline = "19888" },
                    new Operator { Key = "orange", NameAr = "أورنج", Color = "#E65100", BgColor = "#fff3e0", Emoji = "🍊", Hotline = "16500" },
                    new Operator { Key = "etisalat", NameAr = "اتصالات من e&", Color = "#1565C0", BgColor = "#e3f2fd", Emoji = "💚", Hotline = "19500" },
                    new Operator { Key = "we", NameAr = "المصرية للاتصالات WE", Color = "#2E7D32", BgColor = "#e8f5e9", Emoji = "💜", Hotline = "15500" },
                    new Operator { Key = "civil_registry", NameAr = "السجل المدني", Color = "#0D47A1", BgColor = "#E3F2FD", Emoji = "🪪", Hotline = "153" },
                    new Operator { Key = "nbe", NameAr = "البنك الأهلي المصري", Color = "#1B5E20", BgColor = "#E8F5E9", Emoji = "🏦", Hotline = "19623" },
                    new Operator { Key = "banquemisr", NameAr = "بنك مصر", Color = "#FFC107", BgColor = "#FFFDE7", Emoji = "🏦", Hotline = "19888" },
                    new Operator { Key = "cib", NameAr = "البنك التجاري الدولي CIB", Color = "#0277BD", BgColor = "#E1F5FE", Emoji = "🏦", Hotline = "19666" },
                    new Operator { Key = "qnb", NameAr = "بنك قطر الوطني الأهلي QNB", Color = "#311B92", BgColor = "#EDE7F6", Emoji = "🏦", Hotline = "19700" },
                    new Operator { Key = "alexbank", NameAr = "بنك الإسكندرية", Color = "#E65100", BgColor = "#FFF3E0", Emoji = "🏦", Hotline = "19033" },
                    new Operator { Key = "hospital_generic", NameAr = "المستشفيات والعيادات الطبية", Color = "#D32F2F", BgColor = "#FFEBEE", Emoji = "🏥", Hotline = "137" }
                };

                await context.Operators.AddRangeAsync(operators);
                await context.SaveChangesAsync();

                var opMap = operators.ToDictionary(o => o.Key, o => o.Id);

                // 2. Seed Operator Services
                var services = new List<OperatorService>();

                // Telecom Services
                foreach (var opKey in new[] { "vodafone", "orange", "etisalat", "we" })
                {
                    int opId = opMap[opKey];
                    services.Add(new OperatorService { OperatorId = opId, ServiceKey = "new", Icon = "📱", NameAr = "استخراج خط جديد", EstimatedTime = "حوالي 20 دقيقة" });
                    services.Add(new OperatorService { OperatorId = opId, ServiceKey = "sim", Icon = "💳", NameAr = "استبدال شريحة SIM", EstimatedTime = "حوالي 10 دقائق" });
                    services.Add(new OperatorService { OperatorId = opId, ServiceKey = "pkg", Icon = "📦", NameAr = "تحديث / تفعيل باقات", EstimatedTime = "فوري" });
                    services.Add(new OperatorService { OperatorId = opId, ServiceKey = "bill", Icon = "🧾", NameAr = "دفع الفواتير", EstimatedTime = "فوري" });
                    services.Add(new OperatorService { OperatorId = opId, ServiceKey = "trans", Icon = "🔄", NameAr = "تحويل ملكية الخط", EstimatedTime = "حوالي 30 دقيقة" });
                    services.Add(new OperatorService { OperatorId = opId, ServiceKey = "comp", Icon = "💬", NameAr = "تقديم شكوى", EstimatedTime = "خلال 48 ساعة" });
                    services.Add(new OperatorService { OperatorId = opId, ServiceKey = "esim", Icon = "📲", NameAr = "تفعيل eSIM", EstimatedTime = "حوالي 15 دقيقة" });
                    if (opKey == "vodafone" || opKey == "orange")
                    {
                        services.Add(new OperatorService { OperatorId = opId, ServiceKey = "roam", Icon = "✈️", NameAr = "تفعيل التجوال الدولي", EstimatedTime = "فوري" });
                    }
                    if (opKey == "etisalat" || opKey == "we")
                    {
                        services.Add(new OperatorService { OperatorId = opId, ServiceKey = "fiber", Icon = "🌐", NameAr = "اشتراك Fiber/ADSL", EstimatedTime = "حسب توفر الفني" });
                    }
                    if (opKey == "we")
                    {
                        services.Add(new OperatorService { OperatorId = opId, ServiceKey = "land", Icon = "📞", NameAr = "خط أرضي جديد", EstimatedTime = "3 أيام عمل" });
                    }
                }

                // Civil Registry Services
                int civilOpId = opMap["civil_registry"];
                services.Add(new OperatorService { OperatorId = civilOpId, ServiceKey = "id_card", NameAr = "استخراج بطاقة الرقم القومي", Icon = "🪪", EstimatedTime = "حوالي 45 دقيقة" });
                services.Add(new OperatorService { OperatorId = civilOpId, ServiceKey = "birth_cert", NameAr = "استخراج شهادة ميلاد", Icon = "📄", EstimatedTime = "حوالي 15 دقيقة" });
                services.Add(new OperatorService { OperatorId = civilOpId, ServiceKey = "marriage_cert", NameAr = "استخراج وثيقة زواج", Icon = "💍", EstimatedTime = "حوالي 20 دقيقة" });
                services.Add(new OperatorService { OperatorId = civilOpId, ServiceKey = "death_cert", NameAr = "استخراج شهادة وفاة", Icon = "🖤", EstimatedTime = "حوالي 15 دقيقة" });

                // Hospital Services
                int hospOpId = opMap["hospital_generic"];
                services.Add(new OperatorService { OperatorId = hospOpId, ServiceKey = "er", NameAr = "الطوارئ والاستقبال", Icon = "🚑", EstimatedTime = "حوالي 15 دقيقة" });
                services.Add(new OperatorService { OperatorId = hospOpId, ServiceKey = "outpatient", NameAr = "العيادات الخارجية", Icon = "🩺", EstimatedTime = "حوالي 40 دقيقة" });
                services.Add(new OperatorService { OperatorId = hospOpId, ServiceKey = "lab", NameAr = "التحاليل الطبية", Icon = "🔬", EstimatedTime = "حوالي 20 دقيقة" });
                services.Add(new OperatorService { OperatorId = hospOpId, ServiceKey = "xray", NameAr = "الأشعة والتصوير", Icon = "📷", EstimatedTime = "حوالي 30 دقيقة" });
                services.Add(new OperatorService { OperatorId = hospOpId, ServiceKey = "pharmacy", NameAr = "الصيدلية", Icon = "💊", EstimatedTime = "حوالي 10 دقائق" });

                await context.OperatorServices.AddRangeAsync(services);

                // 3. Seed Service Documents
                var docs = new List<ServiceDocument>
                {
                    new ServiceDocument { ServiceKey = "new", DocType = DocType.Required, TextAr = "بطاقة الرقم القومي سارية للفرع", NoteAr = "أصل + صورة", SortOrder = 1 },
                    new ServiceDocument { ServiceKey = "new", DocType = DocType.Required, TextAr = "الحضور الشخصي للعميل", NoteAr = "لا يمكن التوكيل", SortOrder = 2 },
                    new ServiceDocument { ServiceKey = "new", DocType = DocType.Optional, TextAr = "صورة المستندات الداعمة", NoteAr = "للحفظ في السجلات", SortOrder = 3 },
                    new ServiceDocument { ServiceKey = "sim", DocType = DocType.Required, TextAr = "بطاقة الرقم القومي", NoteAr = "أصل + صورة", SortOrder = 1 },
                    new ServiceDocument { ServiceKey = "sim", DocType = DocType.Required, TextAr = "حضور صاحب الخط شخصياً", NoteAr = "لا يقبل التوكيلات", SortOrder = 2 },
                    new ServiceDocument { ServiceKey = "pkg", DocType = DocType.Required, TextAr = "رقم الخط المراد تجديده", NoteAr = "يجب أن يكون باسمك", SortOrder = 1 },
                    new ServiceDocument { ServiceKey = "bill", DocType = DocType.Required, TextAr = "رقم الخط أو رقم الحساب", NoteAr = "موجود في الفاتورة", SortOrder = 1 },
                    new ServiceDocument { ServiceKey = "trans", DocType = DocType.Required, TextAr = "بطاقة الرقم القومي للمالك الجديد", NoteAr = "أصل + صورتين", SortOrder = 1 },
                    new ServiceDocument { ServiceKey = "trans", DocType = DocType.Required, TextAr = "بطاقة الرقم القومي للمالك الحالي", NoteAr = "أصل + صورة", SortOrder = 2 },
                    // Civil Registry Docs
                    new ServiceDocument { ServiceKey = "id_card", DocType = DocType.Required, TextAr = "استمارة الرقم القومي مستوفاة", NoteAr = "تباع في السجل", SortOrder = 1 },
                    new ServiceDocument { ServiceKey = "id_card", DocType = DocType.Required, TextAr = "مستند إثبات شخصية أو حضور أب/أم", NoteAr = "من الوالدين حالة البطاقة الأولى", SortOrder = 2 },
                    new ServiceDocument { ServiceKey = "birth_cert", DocType = DocType.Required, TextAr = "طلب استخراج شهادة الميلاد", NoteAr = "يسحب من المنفذ", SortOrder = 1 },
                    new ServiceDocument { ServiceKey = "birth_cert", DocType = DocType.Required, TextAr = "صورة بطاقة الرقم القومي للمستخرج", NoteAr = "الأب أو الأم", SortOrder = 2 }
                };

                await context.ServiceDocuments.AddRangeAsync(docs);

                // 4. Seed Districts
                var districts = new List<District>
                {
                    // Cairo (1)
                    new District { GovernorateId = cairo.Id, NameAr = "مدينة نصر", Type = "حي" },
                    new District { GovernorateId = cairo.Id, NameAr = "المعادي", Type = "حي" },
                    new District { GovernorateId = cairo.Id, NameAr = "مصر الجديدة", Type = "حي" },
                    new District { GovernorateId = cairo.Id, NameAr = "وسط البلد", Type = "مركز" },
                    new District { GovernorateId = cairo.Id, NameAr = "المهندسين", Type = "حي" },
                    new District { GovernorateId = cairo.Id, NameAr = "القاهرة الجديدة", Type = "مدينة" },
                    // Giza (2)
                    new District { GovernorateId = giza.Id, NameAr = "6 أكتوبر", Type = "مدينة" },
                    new District { GovernorateId = giza.Id, NameAr = "الشيخ زايد", Type = "مدينة" },
                    // Alexandria (3)
                    new District { GovernorateId = alex.Id, NameAr = "سيدي بشر", Type = "حي" },
                    new District { GovernorateId = alex.Id, NameAr = "المنشية", Type = "حي" },
                    new District { GovernorateId = alex.Id, NameAr = "وسط الإسكندرية", Type = "حي" },
                    // Qalyubia (8)
                    new District { GovernorateId = qalyubia.Id, NameAr = "بنها", Type = "مدينة" },
                    new District { GovernorateId = qalyubia.Id, NameAr = "الخانكة", Type = "مدينة" },
                    // Gharbia (9)
                    new District { GovernorateId = gharbia.Id, NameAr = "طنطا", Type = "مدينة" }
                };

                await context.Districts.AddRangeAsync(districts);
                await context.SaveChangesAsync();

                var distMap = districts.GroupBy(d => d.NameAr).ToDictionary(g => g.Key, g => g.First().Id);
                int GetDistId(string name) => distMap.TryGetValue(name, out var id) ? id : districts[0].Id;

                // 5. Seed Branches
                var branches = new List<Branch>();

                // Vodafone Branches
                int vId = opMap["vodafone"];
                branches.Add(new Branch { Name = "فودافون - فرع مدينة نصر", Address = "شارع مصطفى النحاس، مدينة نصر", NameAr = "فرع مصطفى النحاس", Area = "مدينة نصر", Latitude = 30.0566, Longitude = 31.3411, GovernorateId = cairo.Id, DistrictId = GetDistId("مدينة نصر"), OperatorId = vId, Status = BranchStatus.Open, WaitTime = "25 دقيقة", QueueCount = 8, DistanceKm = 1.2, Rating = 4.2 });
                branches.Add(new Branch { Name = "فودافون - فرع المهندسين", Address = "شارع جامعة الدول العربية، المهندسين", NameAr = "فرع جامعة الدول", Area = "المهندسين", Latitude = 30.0522, Longitude = 31.2012, GovernorateId = giza.Id, DistrictId = GetDistId("المهندسين"), OperatorId = vId, Status = BranchStatus.Open, WaitTime = "15 دقيقة", QueueCount = 4, DistanceKm = 2.5, Rating = 4.5 });
                branches.Add(new Branch { Name = "فودافون - فرع المعادي", Address = "شارع 9، المعادي", NameAr = "فرع شارع 9", Area = "المعادي", Latitude = 29.9602, Longitude = 31.2611, GovernorateId = cairo.Id, DistrictId = GetDistId("المعادي"), OperatorId = vId, Status = BranchStatus.Open, WaitTime = "5 دقائق", QueueCount = 1, DistanceKm = 4.0, Rating = 3.9 });

                // Orange Branches
                int oId = opMap["orange"];
                branches.Add(new Branch { Name = "أورنج - فرع مصر الجديدة", Address = "شارع الميرغني، مصر الجديدة", NameAr = "فرع الميرغني", Area = "مصر الجديدة", Latitude = 30.0901, Longitude = 31.3255, GovernorateId = cairo.Id, DistrictId = GetDistId("مصر الجديدة"), OperatorId = oId, Status = BranchStatus.Open, WaitTime = "10 دقائق", QueueCount = 3, DistanceKm = 3.1, Rating = 4.1 });
                branches.Add(new Branch { Name = "أورنج - فرع الدقي", Address = "شارع التحرير، الدقي", NameAr = "فرع التحرير", Area = "المهندسين", Latitude = 30.0388, Longitude = 31.2111, GovernorateId = giza.Id, DistrictId = GetDistId("المهندسين"), OperatorId = oId, Status = BranchStatus.Open, WaitTime = "30 دقيقة", QueueCount = 12, DistanceKm = 0.5, Rating = 3.8 });

                // Find districts map with check
                int cairoNewGovId = GetDistId("القاهرة الجديدة");
                int tagamuDistId = cairoNewGovId != districts[0].Id ? cairoNewGovId : GetDistId("مدينة نصر");

                // Etisalat Branches
                int eId = opMap["etisalat"];
                branches.Add(new Branch { Name = "اتصالات - فرع التجمع الخامس", Address = "شارع التسعين الشمالي، التجمع الخامس", NameAr = "فرع التسعين", Area = "القاهرة الجديدة", Latitude = 30.0266, Longitude = 31.4811, GovernorateId = cairo.Id, DistrictId = tagamuDistId, OperatorId = eId, Status = BranchStatus.Open, WaitTime = "20 دقيقة", QueueCount = 6, DistanceKm = 5.2, Rating = 4.3 });

                // WE Branches
                int weId = opMap["we"];
                branches.Add(new Branch { Name = "وي - فرع وسط البلد", Address = "شارع طلعت حرب، وسط البلد", NameAr = "فرع طلعت حرب", Area = "وسط البلد", Latitude = 30.0466, Longitude = 31.2388, GovernorateId = cairo.Id, DistrictId = GetDistId("وسط البلد"), OperatorId = weId, Status = BranchStatus.Open, WaitTime = "12 دقيقة", QueueCount = 4, DistanceKm = 1.0, Rating = 4.0 });

                // Civil Registry Branches
                branches.Add(new Branch { Name = "سجل مدني مدينة نصر أول", Address = "بجوار قسم أول مدينة نصر، القاهرة", NameAr = "سجل مدني مدينة نصر", Area = "مدينة نصر", Latitude = 30.0592, Longitude = 31.3391, GovernorateId = cairo.Id, DistrictId = GetDistId("مدينة نصر"), OperatorId = civilOpId, Status = BranchStatus.Open, WaitTime = "45 دقيقة", QueueCount = 20, DistanceKm = 1.4, Rating = 3.5 });
                branches.Add(new Branch { Name = "سجل مدني مصر الجديدة", Address = "شارع الحجاز، مصر الجديدة", NameAr = "سجل مدني مصر الجديدة", Area = "مصر الجديدة", Latitude = 30.1002, Longitude = 31.3355, GovernorateId = cairo.Id, DistrictId = GetDistId("مصر الجديدة"), OperatorId = civilOpId, Status = BranchStatus.Open, WaitTime = "35 دقيقة", QueueCount = 15, DistanceKm = 2.8, Rating = 3.7 });
                branches.Add(new Branch { Name = "سجل مدني الدقي", Address = "بجوار مجلس مدينة الجيزة، الدقي", NameAr = "سجل مدني الدقي", Area = "المهندسين", Latitude = 30.0411, Longitude = 31.2122, GovernorateId = giza.Id, DistrictId = GetDistId("المهندسين"), OperatorId = civilOpId, Status = BranchStatus.Open, WaitTime = "50 دقيقة", QueueCount = 25, DistanceKm = 0.8, Rating = 3.2 });

                // Bank Branches
                int nbeId = opMap["nbe"];
                branches.Add(new Branch { Name = "البنك الأهلي المصري - فرع مصطفى النحاس", Address = "شارع مصطفى النحاس، مدينة نصر", NameAr = "فرع مصطفى النحاس", Area = "مدينة نصر", Latitude = 30.0571, Longitude = 31.3418, GovernorateId = cairo.Id, DistrictId = GetDistId("مدينة نصر"), OperatorId = nbeId, Status = BranchStatus.Open, WaitTime = "30 دقيقة", QueueCount = 10, DistanceKm = 1.3, Rating = 4.4 });

                int bmId = opMap["banquemisr"];
                branches.Add(new Branch { Name = "بنك مصر - فرع المهندسين", Address = "شارع البطل أحمد عبد العزيز، المهندسين", NameAr = "فرع البطل أحمد عبد العزيز", Area = "المهندسين", Latitude = 30.0531, Longitude = 31.2025, GovernorateId = giza.Id, DistrictId = GetDistId("المهندسين"), OperatorId = bmId, Status = BranchStatus.Open, WaitTime = "25 دقيقة", QueueCount = 9, DistanceKm = 2.6, Rating = 4.1 });

                int cibId = opMap["cib"];
                branches.Add(new Branch { Name = "البنك التجاري الدولي CIB - فرع الزمالك", Address = "شارع 26 يوليو، الزمالك", NameAr = "فرع الزمالك", Area = "وسط البلد", Latitude = 30.0601, Longitude = 31.2199, GovernorateId = cairo.Id, DistrictId = GetDistId("وسط البلد"), OperatorId = cibId, Status = BranchStatus.Open, WaitTime = "15 دقيقة", QueueCount = 5, DistanceKm = 1.9, Rating = 4.6 });

                await context.Branches.AddRangeAsync(branches);
                await context.SaveChangesAsync();

                // Seed Court Departments
                var courts = await context.Courts.ToListAsync();
                if (courts.Count >= 6)
                {
                    var dept1 = new CourtDepartment { CourtId = courts[0].Id, Name = "دائرة مدنية أولى" };
                    var dept2 = new CourtDepartment { CourtId = courts[0].Id, Name = "دائرة مدنية ثانية" };
                    var dept3 = new CourtDepartment { CourtId = courts[1].Id, Name = "دائرة الأحوال الشخصية" };
                    var dept4 = new CourtDepartment { CourtId = courts[2].Id, Name = "دائرة مدنية أولى" };
                    var dept5 = new CourtDepartment { CourtId = courts[3].Id, Name = "دائرة الاستئناف العالي" };
                    var dept6 = new CourtDepartment { CourtId = courts[4].Id, Name = "دائرة جنائية" };
                    var dept7 = new CourtDepartment { CourtId = courts[5].Id, Name = "دائرة جنح" };

                    var departments = new List<CourtDepartment> { dept1, dept2, dept3, dept4, dept5, dept6, dept7 };

                    // Seed standard departments for all other courts to prevent empty dropdowns
                    foreach (var court in courts)
                    {
                        if (!departments.Any(d => d.CourtId == court.Id))
                        {
                            departments.Add(new CourtDepartment { CourtId = court.Id, Name = "دائرة مدنية أولى" });
                            departments.Add(new CourtDepartment { CourtId = court.Id, Name = "دائرة جنائية" });
                            departments.Add(new CourtDepartment { CourtId = court.Id, Name = "دائرة الأسرة والأحوال الشخصية" });
                        }
                    }

                    await context.CourtDepartments.AddRangeAsync(departments);
                    await context.SaveChangesAsync();

                    // Seed Court Services
                    var svc1 = new CourtService { Name = "جلسة محاكمة", Description = "حضور جلسة المحكمة للادعاء أو الدفاع", EstimatedTime = TimeSpan.FromMinutes(60), RequiredDocumentsJson = "[\"بطاقة الرقم القومي سارية\",\"ملف القضية\",\"توكيل المحامي إن وجد\"]" };
                    var svc2 = new CourtService { Name = "تقديم مستندات", Description = "تقديم الأوراق والمستندات الرسمية لملف القضية", EstimatedTime = TimeSpan.FromMinutes(30), RequiredDocumentsJson = "[\"بطاقة الرقم القومي\",\"أصل وصور المستندات المراد تقديمها\"]" };
                    var svc3 = new CourtService { Name = "استخراج حكم", Description = "طلب الحصول على نسخة رسمية من حكم المحكمة", EstimatedTime = TimeSpan.FromHours(3), RequiredDocumentsJson = "[\"بطاقة الرقم القومي\",\"رقم القضية وسنتها\",\"طلب رسمي معبأ\"]" };
                    var svc4 = new CourtService { Name = "توثيق مستند", Description = "توثيق العقود والتوكيلات الرسمية", EstimatedTime = TimeSpan.FromMinutes(45), RequiredDocumentsJson = "[\"بطاقة الرقم القومي للموثقين\",\"أصل المستند\",\"شهادة الشهود\"]" };
                    var svc5 = new CourtService { Name = "تقديم استئناف", Description = "الطعن في الأحكام القضائية الصادرة", EstimatedTime = TimeSpan.FromMinutes(45), RequiredDocumentsJson = "[\"نسخة الحكم المراد استئنافه\",\"مذكرة أسباب الاستئناف\"]" };
                    var svc6 = new CourtService { Name = "وساطة وتحكيم", Description = "جلسة تسوية ودية للأطراف", EstimatedTime = TimeSpan.FromMinutes(90), RequiredDocumentsJson = "[\"موافقة الطرفين على التحكيم\",\"تقرير النزاع\"]" };
                    var svc7 = new CourtService { Name = "استشارة قانونية", Description = "جلسة استشارية مع المستشار القانوني للمحكمة", EstimatedTime = TimeSpan.FromMinutes(30), RequiredDocumentsJson = "[\"المستندات المتعلقة بالاستشارة\"]" };

                    var servicesList = new List<CourtService> { svc1, svc2, svc3, svc4, svc5, svc6, svc7 };
                    await context.CourtServices.AddRangeAsync(servicesList);
                    await context.SaveChangesAsync();

                    // Seed Legal Cases
                    var cases = new List<LegalCase>
                    {
                        new()
                        {
                            CaseNumber = "2025/4821",
                            Year = 2025,
                            CourtId = courts[0].Id,
                            DepartmentId = dept1.Id,
                            Type = "دعوى مدنية في محكمة شمال القاهرة الابتدائية",
                            Status = "نشط",
                            Plaintiff = "أحمد محمد علي",
                            Defendant = "شركة النيل للمقاولات",
                            TimelineEvents = new List<CaseTimelineEvent>
                            {
                                new() { Status = TimelineEventStatus.Done, Title = "تسجيل الدعوى", EventDate = new DateTime(2025, 10, 10), Note = "" },
                                new() { Status = TimelineEventStatus.Done, Title = "حفظ الملف وإرساله", EventDate = new DateTime(2025, 10, 12), Note = "" },
                                new() { Status = TimelineEventStatus.Done, Title = "الجلسة الأولى في الموعد", EventDate = new DateTime(2025, 11, 5), Note = "" },
                                new() { Status = TimelineEventStatus.Done, Title = "تقديم المستندات", EventDate = new DateTime(2025, 12, 10), Note = "" },
                                new() { Status = TimelineEventStatus.Active, Title = "الجلسة القادمة للنظر", EventDate = new DateTime(2026, 1, 20), Note = "الحضور قبل الموعد بـ 15 دقيقة" },
                                new() { Status = TimelineEventStatus.Pending, Title = "صدور الحكم النهائي", EventDate = new DateTime(2026, 1, 20).AddDays(12), Note = "" }
                            }
                        },
                        new()
                        {
                            CaseNumber = "2024/1190",
                            Year = 2024,
                            CourtId = courts[1].Id,
                            DepartmentId = dept3.Id,
                            Type = "دعوى أسرة في محكمة الأسرة بالمعادي",
                            Status = "حكم صادر",
                            Plaintiff = "سارة أحمد حسن",
                            Defendant = "محمود علي محمود",
                            TimelineEvents = new List<CaseTimelineEvent>
                            {
                                new() { Status = TimelineEventStatus.Done, Title = "تسجيل الدعوى", EventDate = new DateTime(2024, 3, 15), Note = "" },
                                new() { Status = TimelineEventStatus.Done, Title = "جلسة تسوية ووساطة", EventDate = new DateTime(2024, 4, 10), Note = "" },
                                new() { Status = TimelineEventStatus.Done, Title = "الجلسة الأولى للنظر", EventDate = new DateTime(2024, 5, 20), Note = "" },
                                new() { Status = TimelineEventStatus.Done, Title = "تقديم الدفوع", EventDate = new DateTime(2024, 7, 15), Note = "" },
                                new() { Status = TimelineEventStatus.Done, Title = "الجلسة الأخيرة للمرافعة", EventDate = new DateTime(2024, 9, 20), Note = "" },
                                new() { Status = TimelineEventStatus.Active, Title = "صدور الحكم", EventDate = new DateTime(2026, 1, 1), Note = "طلب استخراج نسخة رسمية من الحكم" }
                            }
                        }
                    };

                    await context.LegalCases.AddRangeAsync(cases);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
