using Deli.Entities;
using Microsoft.EntityFrameworkCore;

namespace Deli.DATA;

public class GovenorateSeeder
{   private DataContext _dbContext;

    public GovenorateSeeder(DataContext dbContext)
    {
        _dbContext = dbContext;
    }
   
   
public async Task SeedGovernorates(bool ignoreExistingRecords = false)
{
    if (!ignoreExistingRecords)
        if (await _dbContext.Governorates.AnyAsync())
            return;

   List<(string nameEn, string nameAr, List<(string stateNameEn, string stateNameAr)>)> govs = new List<(string nameEn, string nameAr, List<(string stateNameEn, string stateNameAr)>)>()
{
    ("Baghdad", "بغداد", new List<(string, string)>() 
    {
        ("Kadhimiya", "الكاظمية"),
        ("Karrada", "الكرادة"),
        ("Salhiya", "الصالحية"),
        ("Mansour", "المنصور"),
        ("Adhamiya", "الأعظمية"),
        ("Sheikh Omar", "الشيخ عمر"),
        ("Jadriya", "الجادرية"),
        ("Saydiya", "السيدية"),
        ("Amin", "الأمين"),
        ("Doura", "الدورة"),
        ("Bayaa", "البياع"),
        ("Shaab", "الشعب"),
        ("Sadr City", "مدينة الصدر"),
        ("Zafaraniya", "الزعفرانية"),
        ("Youssifiya", "اليوسفية"),
        ("Husseiniya", "الحسينية"),
        ("Mushtal", "المشتل"),
        ("Hay Al-Jamiaa", "حي الجامعة"),
        ("Ram", "الرام"),
        ("Shaljia", "الشالجية") 
    }),
    ("Basra", "البصرة", new List<(string, string)>() 
    {
        ("Barjisiyah", "البرجسية"),
        ("Jubaila", "الجبيلة"),
        ("Tooba", "الطوبة"),
        ("Marbad", "المربد"),
        ("Qurna", "القرنة"),
        ("Madinah", "المدينة"),
        ("Hayaniyah", "الحيانية"),
        ("Awsat", "الأوسط"),
        ("Zahoor", "الزهور"),
        ("Jadid", "الجديد")
    }),
    ("Mosul", "الموصل", new List<(string, string)>() 
    {
        ("Old Mosul", "الموصل القديمة"),  // Old City -> Old Mosul
        ("Faisaliya", "الفيصلية"),
        ("Karamah", "الكرامة"),
        ("Adnaniya", "العدنانية"),
        ("Bab Jadid", "الباب الجديد"),
        ("Mathna", "المثنى"),
        ("Damr", "الدمار"),
        ("Hay Al-Jaish", "الجيش"),
        ("Noor", "النور")
    }),
    ("Erbil", "أربيل", new List<(string, string)>() 
    {
        ("Sulaymaniyah", "السليمانية"),
        ("Corniche", "الكورنيش"),
        ("Al Medina", "المدينة"),  // City Center -> Al Medina
        ("Sheikh", "الشيخ"),
        ("Rabatah", "الرباط"),
        ("New Generation", "الجيل الجديد"),
        ("Jamila", "الجميلة"),
        ("Khudra", "الخضراء")
    }),
    ("Najaf", "النجف", new List<(string, string)>() 
    {
        ("Mashkhab", "المشخاب"),
        ("Kufa", "الكوفة"),
        ("Haideriya", "الحيدرية"),
        ("Abbasiyah", "العباسية"),
        ("Najaf Jadida", "النجف الجديدة"),  // New Najaf -> Najaf Jadida
        ("Manathira", "المناذرة"),
        ("Karamah", "الكرامة")
    }),
    ("Kirkuk", "كركوك", new List<(string, string)>() 
    {
        ("Kirkuk Qadima", "المدينة القديمة"),  // Old City -> Kirkuk Qadima
        ("Nasiriyah", "الناصرية"),
        ("Arak", "العرق"),
        ("Shirqat", "الشرقاط"),
        ("Janoub", "الجنوب"),
        ("Shamal", "الشمال"),
        ("Ramadi", "الرمادي")
    }),
    ("Sulaymaniyah", "السليمانية", new List<(string, string)>() 
    {
        ("Wusta", "الوسطى"),
        ("Sheikh", "الشيخ"),
        ("Sulaymaniyah Qadima", "السليمانية القديمة"),  // Old Sulaymaniyah -> Sulaymaniyah Qadima
        ("Madinah Jadida", "المدينة الجديدة"),  // New City -> Madinah Jadida
        ("Industrial Zone", "المنطقة الصناعية"),
        ("Husseiniya", "الحسينية")
    }),
    ("Dhi Qar", "ذي قار", new List<(string, string)>() 
    {
        ("Nasiriyah", "الناصرية"),
        ("Jabayish", "الجبايش"),
        ("Shatra", "الشطرة"),
        ("Rafai", "الرفاعي"),
        ("Duwairij", "الدويرج"),
        ("Qaim", "القائم"),
        ("Bathah", "البطحاء")
    }),
    ("Anbar", "الأنبار", new List<(string, string)>() 
    {
        ("Ramadi", "الرمادي"),
        ("Fallujah", "الفلوجة"),
        ("Qaim", "القائم"),
        ("Hit", "هيت"),
        ("Karmah", "الكرمة"),
        ("Jazirah", "الجزيرة")
    }),
    ("Karbala", "كربلاء", new List<(string, string)>() 
    {
        ("Al Medina", "المدينة"),  // City Center -> Al Medina
        ("Abbasiyah", "العباسية"),
        ("Hay Al-Askari", "الحي العسكري"),
        ("Al-Qura", "القرى"),  // Villages -> Al-Qura
        ("Kulliya", "الكلية"),
        ("Muhafadha", "المحافظة")
    }),
    ("Duhok", "دهوك", new List<(string, string)>() 
    {
        ("Al Medina", "المدينة"),  // City Center -> Al Medina
        ("Maql", "المعقل"),
        ("Qadaa Duhok", "قضاء دهوك"),  // Duhok District -> Qadaa Duhok
        ("Koye", "كوي"),
        ("Bamarni", "بامرني"),
        ("Sheikhan", "شيخان")
    }),
    ("Muthanna", "المثنى", new List<(string, string)>() 
    {
        ("Samawah", "السماوة"),
        ("Rumaitha", "الرميثة"),
        ("Nasiriyah", "الناصرية"),
        ("Naimiyah", "النعيمية"),
        ("Rahimiyah", "الرحيمية")
    }),
    ("Qadisiyyah", "القادسية", new List<(string, string)>() 
    {
        ("Diwaniyah", "الديوانية"),
        ("Shamiyah", "الشامية"),
        ("Jubail", "الجبيل"),
        ("Al-Qura", "القرى"),  // Villages -> Al-Qura
        ("Busiya", "البصية")
    }),
    ("Wasit", "واسط", new List<(string, string)>() 
    {
        ("Kut", "الكوت"),
        ("Nasiriyah", "الناصرية"),
        ("Jubail", "الجبيل"),
        ("Maimouna", "الميمونة"),
        ("Aziziyah", "العزيزية")
    }),
    ("Babylon", "بابل", new List<(string, string)>() 
    {
        ("Hilla", "الحلة"),
        ("Al Medina", "المدينة"),  // City Center -> Al Medina
        ("Qasim", "القاسم"),
        ("Musaib", "المسيب"),
        ("Latifiya", "اللطيفية"),
        ("Hai", "الحي"),
        ("Sheikh", "الشيخ")
    })
};

    

    var govsEntities = govs.Select(e => new Governorate()
    {
        Name = e.nameEn,
        ArName = e.nameAr,
        States = e.Item3
            .Select(state => new State()
            {
                Name = state.stateNameEn,
                ArName = state.stateNameAr
            }).ToList()
    });

    await _dbContext.AddRangeAsync(govsEntities);
    await _dbContext.SaveChangesAsync();
}

}