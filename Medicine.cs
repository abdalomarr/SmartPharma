using System;

namespace SmartPharma
{
    public class Medicine
    {
        
        // الخصائص الأساسية للدواء المطلوبة في مشروعك
        public string Barcode { get; set; }
        public string TradeName { get; set; }
        public string ScientificName { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public DateTime ExpiryDate { get; set; }

        // ربط الدواء بالشركة المصنعة (مفهوم الـ Composition في OOP)
        public Company Manufacturer { get; set; }
        public string ManufacturerName => Manufacturer != null ? Manufacturer.CompanyName : "بدون شركة";

        // المشيد (Constructor) لإنشاء كائن دواء جديد بجميع بياناته
        public Medicine(string barcode, string tradeName, string scientificName, double price, int quantity, DateTime expiryDate, Company manufacturer)
        {
            Barcode = barcode;
            TradeName = tradeName;
            ScientificName = scientificName;
            Price = price;
            Quantity = quantity;
            ExpiryDate = expiryDate;
            Manufacturer = manufacturer;
        }
    }
}