using Deli.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Deli.DATA
{
    public class GovernorateSeeder
    {
        private readonly DataContext _dbContext;

        public GovernorateSeeder(DataContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void SeedGovernorates(bool ignoreExistingRecords = false)
        {
            // Check if we need to seed data or if it already exists
            if (!ignoreExistingRecords &&  _dbContext.Governorates.Any())
                return;

            // Governorates with their associated states
           List<(string nameEn, string nameAr, List<(string stateNameEn, string stateNameAr)>)> govs = new List<(string nameEn, string nameAr, List<(string stateNameEn, string stateNameAr)>)>()
{
    ("Baghdad", "بغداد", new List<(string, string)>()
    {
        ("Kadhimiya", "الكاظمية"), ("Karrada", "الكرادة"), ("Salhiya", "الصالحية"),
        ("Mansour", "المنصور"), ("Adhamiya", "الأعظمية"), ("Sheikh Omar", "الشيخ عمر"),
        ("Jadriya", "الجادرية"), ("Saydiya", "السيدية"), ("Amin", "الأمين"),
        ("Doura", "الدورة"), ("Bayaa", "البياع"), ("Shaab", "الشعب"),
        ("Sadr City", "مدينة الصدر"), ("Zafaraniya", "الزعفرانية"), ("Youssifiya", "اليوسفية"),
        ("Husseiniya", "الحسينية"), ("Mushtal", "المشتل"), ("Hay Al-Jamiaa", "حي الجامعة"),
        ("Ram", "الرام"), ("Shaljia", "الشالجية")
    }),
    ("Basra", "البصرة", new List<(string, string)>()
    {
        ("Barjisiyah", "البرجسية"), ("Jubaila", "الجبيلة"), ("Tooba", "الطوبة"),
        ("Marbad", "المربد"), ("Qurna", "القرنة"), ("Madinah", "المدينة"),
        ("Hayaniyah", "الحيانية"), ("Awsat", "الأوسط"), ("Zahoor", "الزهور"),
        ("Jadid", "الجديد")
    }),
    ("Mosul", "الموصل", new List<(string, string)>()
    {
        ("Old Mosul", "الموصل القديمة"), ("Faisaliya", "الفيصلية"), ("Karamah", "الكرامة"),
        ("Adnaniya", "العدنانية"), ("Bab Jadid", "الباب الجديد"), ("Mathna", "المثنى"),
        ("Damr", "الدمار"), ("Hay Al-Jaish", "الجيش"), ("Noor", "النور")
    }),
    ("Erbil", "أربيل", new List<(string, string)>()
    {
        ("Sulaymaniyah", "السليمانية"), ("Corniche", "الكورنيش"), ("Al Medina", "المدينة"),
        ("Sheikh", "الشيخ"), ("Rabatah", "الرباط"), ("New Generation", "الجيل الجديد"),
        ("Jamila", "الجميلة"), ("Khudra", "الخضراء")
    }),
    ("Najaf", "النجف", new List<(string, string)>()
    {
        ("Mashkhab", "المشخاب"), ("Kufa", "الكوفة"), ("Haideriya", "الحيدرية"),
        ("Abbasiyah", "العباسية"), ("Najaf Jadida", "النجف الجديدة"), ("Manathira", "المناذرة"),
        ("Karamah", "الكرامة")
    }),
    ("Kirkuk", "كركوك", new List<(string, string)>()
    {
        ("Kirkuk Qadima", "المدينة القديمة"), ("Nasiriyah", "الناصرية"), ("Arak", "العرق"),
        ("Shirqat", "الشرقاط"), ("Janoub", "الجنوب"), ("Shamal", "الشمال"), ("Ramadi", "الرمادي")
    }),
    ("Sulaymaniyah", "السليمانية", new List<(string, string)>()
    {
        ("Wusta", "الوسطى"), ("Sheikh", "الشيخ"), ("Sulaymaniyah Qadima", "السليمانية القديمة"),
        ("Madinah Jadida", "المدينة الجديدة"), ("Industrial Zone", "المنطقة الصناعية"),
        ("Husseiniya", "الحسينية")
    }),
    ("Dhi Qar", "ذي قار", new List<(string, string)>()
    {
        ("Nasiriyah", "الناصرية"), ("Jabayish", "الجبايش"), ("Shatra", "الشطرة"),
        ("Rafai", "الرفاعي"), ("Duwairij", "الدويرج"), ("Qaim", "القائم"), ("Bathah", "البطحاء")
    }),
    ("Anbar", "الأنبار", new List<(string, string)>()
    {
        ("Ramadi", "الرمادي"), ("Fallujah", "الفلوجة"), ("Qaim", "القائم"),
        ("Hit", "هيت"), ("Karmah", "الكرمة"), ("Jazirah", "الجزيرة")
    }),
    ("Karbala", "كربلاء", new List<(string, string)>()
    {
        ("Al Medina", "المدينة"), ("Abbasiyah", "العباسية"), ("Hay Al-Askari", "الحي العسكري"),
        ("Al-Qura", "القرى"), ("Kulliya", "الكلية"), ("Muhafadha", "المحافظة")
    }),
    ("Duhok", "دهوك", new List<(string, string)>()
    {
        ("Al Medina", "المدينة"), ("Maql", "المعقل"), ("Qadaa Duhok", "قضاء دهوك"),
        ("Koye", "كوي"), ("Bamarni", "بامرني"), ("Sheikhan", "شيخان")
    }),
    ("Muthanna", "المثنى", new List<(string, string)>()
    {
        ("Samawah", "السماوة"), ("Rumaitha", "الرميثة"), ("Nasiriyah", "الناصرية"),
        ("Naimiyah", "النعيمية"), ("Rahimiyah", "الرحيمية")
    }),
    ("Qadisiyyah", "القادسية", new List<(string, string)>()
    {
        ("Diwaniyah", "الديوانية"), ("Shamiyah", "الشامية"), ("Jubail", "الجبيل"),
        ("Al-Qura", "القرى"), ("Busiyah", "البصية")
    }),
    ("Wasit", "واسط", new List<(string, string)>()
    {
        ("Kut", "الكوت"), ("Nasiriyah", "الناصرية"), ("Jubail", "الجبيل"),
        ("Maimouna", "الميمونة"), ("Aziziyah", "العزيزية")
    }),
    ("Babylon", "بابل", new List<(string, string)>()
    {
        ("Hilla", "الحلة"), ("Al Medina", "المدينة"), ("Qasim", "القاسم"),
        ("Musaib", "المسيب"), ("Latifiya", "اللطيفية"), ("Hai", "الحي"), ("Sheikh", "الشيخ")
    }),
    ("Nineveh", "نينوى", new List<(string, string)>()
    {
        ("Mosul", "الموصل"),
        ("Al-Baaj", "البعاج"),
        ("Sinjar", "سنجار"),
        ("Tel Afar", "تلعفر"),
        ("Hamdaniya", "الحمادية"),
        ("Bashiqa", "باشيقا")
    }),
    ("Saladin", "صلاح الدين", new List<(string, string)>()
    {
        ("Tikrit", "تكريت"),
        ("Samarra", "سامراء"),
        ("Balad", "بلد"),
        ("Dujail", "الدجيل"),
        ("Shirqat", "الشرقاط"),
        ("Tuz Khurmatu", "توزخرماتو")
    }),
    ("Maysan", "الميسان", new List<(string, string)>()
    {
        ("Amara", "العمارة"),
        ("Ali Al-Gharbi", "علي الغربي"),
        ("Al-Majar", "المجر"),
        ("Al-Kahla", "الكحلاء"),
        ("Al-Suq", "السوق")
    })
};

            // Step 1: Create Governorate entities and save them to the database
            var governorates = govs.Select(gov => new Governorate
            {
                Name = gov.nameEn,
                ArName = gov.nameAr
            }).ToList();

            // Save Governorates first to get their IDs
             _dbContext.Governorates.AddRange(governorates);
             _dbContext.SaveChanges(); // This will assign IDs to governorates

            // Step 2: Create and add State entities with the correct governorateId
            var states = new List<State>();

            foreach (var governorate in governorates)
            {
                var govData = govs.First(g => g.nameEn == governorate.Name);

                foreach (var stateData in govData.Item3)
                {
                    var state = new State
                    {
                        Name = stateData.stateNameEn,
                        ArName = stateData.stateNameAr,
                        governorateId = governorate.Id // Assign the saved governorate's ID
                    };
                    states.Add(state);
                }
            }

            // Add the states to the database
             _dbContext.States.AddRange(states);
             _dbContext.SaveChanges();
        }
    }
}
