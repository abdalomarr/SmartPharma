using System;

namespace SmartPharma
{
    public class Company
    {
        // الخصائص الأساسية للشركة المصنعة
        public int CompanyID { get; set; }
        public string CompanyName { get; set; }

        // المشيّد (Constructor) الخاص بك
        public Company(int id, string name)
        {
            CompanyID = id;
            CompanyName = name;
        }
    }
}