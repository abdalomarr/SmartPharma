using System;
using System.Collections.Generic;

namespace SmartPharma
{
    // 1. كلاس يمثل عنصراً واحداً (سطر) داخل الفاتورة
    public class InvoiceItem
    {
        public Medicine Medication { get; set; } // الدواء المباع
        public int QuantitySold { get; set; }     // الكمية المباعة

        // خاصية تحسب إجمالي هذا السطر تلقائياً (سعر الدواء * الكمية)
        public double SubTotal
        {
            get { return Medication.Price * QuantitySold; }
        }

        // المشيد (Constructor) للبند
        public InvoiceItem(Medicine medication, int quantitySold)
        {
            Medication = medication;
            QuantitySold = quantitySold;
        }
    }

    // 2. كلاس الفاتورة الكاملة
    public class Invoice
    {
        public int InvoiceID { get; set; }
        public DateTime SaleDate { get; set; }
        public List<InvoiceItem> Items { get; set; } // قائمة تحتوي على كافة الأدوية في هذه الفاتورة

        // خاصية تحسب إجمالي الفاتورة بالكامل بجمع كافة السطور
        public double TotalAmount
        {
            get
            {
                double total = 0;
                foreach (var item in Items)
                {
                    total += item.SubTotal;
                }
                return total;
            }
        }

        // المشيد (Constructor) للفاتورة
        public Invoice(int id, DateTime saleDate)
        {
            InvoiceID = id;
            SaleDate = saleDate;
            Items = new List<InvoiceItem>();
        }
    }
}