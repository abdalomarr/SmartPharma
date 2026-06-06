using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartPharma
{
    public static class PharmacyManager
    {
        // 1. (المخازن الافتراضية للبيانات في الذاكرة (قوائم استاتيكية
        public static List<Medicine> MedicinesList = new List<Medicine>();
        public static List<Company> CompaniesList = new List<Company>();
        

        // تم تجهيز هذه القائمة مسبقاً لتواريخ الفواتير والمبيعات لاحقاً
        // public static List<SaleInvoice> SalesHistory = new List<SaleInvoice>();

        // 2. دالة إضافة شركة جديدة
        public static void AddCompany(int id, string name)
        {
            Company newCompany = new Company(id, name);
            CompaniesList.Add(newCompany);
        }

        // 3. دالة إضافة دواء جديد (مع التحقق من عدم تكرار الباركود)
        public static bool AddMedicine(Medicine med)
        {
            // التحقق من أن الباركود غير موجود مسبقاً (مفهوم الـ Validation)
            if (MedicinesList.Any(m => m.Barcode == med.Barcode))
            {
                return false; // فشل الإضافة لأن الباركود مكرر
            }

            MedicinesList.Add(med);
            return true; // تمت الإضافة بنجاح
        }

        // 4. دالة جلب الأدوية المنتهية الصلاحية (لتلبية شروط المستند)
        public static List<Medicine> GetExpiredMedicines()
        {
            return MedicinesList.Where(m => m.ExpiryDate < DateTime.Today).ToList();
        }
        public static List<Medicine> SearchMedicines(string searchWord)
        {
            // التأكد من أن حقل البحث ليس فارغاً
            if (string.IsNullOrWhiteSpace(searchWord))
            {
                return MedicinesList;
            }

            // البحث بالاسم التجاري (TradeName) أو بالباركود (Barcode)
            // نستخدم .ToLower() لجعل البحث غير حساس لحالة الأحرف الإنجليزية
            return MedicinesList.Where(m =>
                (m.TradeName != null && m.TradeName.ToLower().Contains(searchWord.ToLower())) ||
                (m.Barcode != null && m.Barcode.Contains(searchWord))
            ).ToList();
        }
        // أضف هذا السطر داخل كلاس PharmacyManager ليصبح مخزناً للفواتير
        public static List<Invoice> SalesHistory = new List<Invoice>();
    }
}