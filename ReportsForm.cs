using System;
using System.Windows.Forms;
using System.Linq;

namespace SmartPharma
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
        }

        // حدث يتم استدعاؤه تلقائياً عند فتح الشاشة لحساب الأرقام فوراً
        private void ReportsForm_Load(object sender, EventArgs e)
        {
            CalculateFinancials();
        }

        // دالة تقوم بقراءة فواتير الذاكرة وحساب الأرباح برمجياً
        private void CalculateFinancials()
        {
            // 1. حساب عدد الأصناف الفريدة في المستودع حالياً
            int totalMedicinesCount = PharmacyManager.MedicinesList.Count;

            // 2. حساب عدد الفواتير التي قام الصيدلاني ببيعها
            int totalInvoices = PharmacyManager.SalesHistory.Count;

            // 3. حساب إجمالي الأموال الناتجة عن المبيعات (جمع توتل كل الفواتير)
            double totalSalesAmount = PharmacyManager.SalesHistory.Sum(invoice => invoice.TotalAmount);

            // عرض النتائج المذهلة على الشاشة للمستخدم
            lblTotalMedicines.Text = $"عدد الأصناف بالمخزن: {totalMedicinesCount} صنف";
            lblInvoicesCount.Text = $"عدد الفواتير الصادرة: {totalInvoices} فاتورة";
            lblTotalSales.Text = $"إجمالي المبيعات : {totalSalesAmount:N2} ل.س";
        }

        // زر التحديث اليدوي في حال أراد الصيدلاني إعادة الحساب
        private void btnRefreshReports_Click_1(object sender, EventArgs e)
        {

            try
            {
                // 1. جلب التواريخ من أدوات الاختيار الزمني بالواجهة
                DateTime startDate = dtpStart.Value.Date;
                DateTime endDate = dtpEnd.Value.Date.AddDays(1).AddTicks(-1);

                // 2. تحديث الحقول العامة للواجهة الأساسية (تأكد من مطابقة أسماء الـ Labels لديك)
                decimal totalSales = PharmacyManager.SalesHistory.Sum(sale => (decimal)sale.TotalAmount);
                lblTotalSales.Text = $"إجمالي المبيعات: {totalSales:N2} ل.س";
                lblInvoicesCount.Text = $"عدد الفواتير الصادرة: {PharmacyManager.SalesHistory.Count}";

                // هنا قمنا بحساب عدد الأصناف مباشرة وعرضها (تأكد من اسم الليبل الصحيح لديك بدلاً من lblItemsCount إذا استمر الخطأ)
                // lblItemsCount.Text = $"عدد الأصناف بالمخزن: {PharmacyManager.MedicinesList.Count}";

                // 3. فلترة الفواتير ضمن المجال الزمني المحدد
                var filteredInvoices = PharmacyManager.SalesHistory
                    .Where(inv => inv.SaleDate >= startDate && inv.SaleDate <= endDate)
                    .ToList();

                // 4. تجميع البيانات عبر الـ ID الخاص بالدواء لحل أخطاء الـ InvoiceItem

                // 4. استخراج البيانات المطلوبة بالربط الآمن عبر الباركود المشترك بين الفاتورة والمخزن
                // 4. استخراج البيانات المطلوبة بالاعتماد المباشر على كائن الدواء المخزن داخل عنصر الفاتورة
                var reportData = filteredInvoices
                    .SelectMany(inv => inv.Items)
                    .Where(item => item.Medication != null) // تأمين الكود لضمان عدم وجود عناصر فارغة
                    .GroupBy(item => item.Medication.Barcode) // التجميع باستخدام باركود الدواء الفريد
                    .Select(g => {
                // جلب أول عنصر في المجموعة للوصول لبيانات الدواء الثابتة
                var medicine = g.First().Medication;

                        string medName = medicine.TradeName;          // اسم الدواء التجاري الصحيح بمشروعك
                string compName = medicine.ManufacturerName;  // اسم الشركة المصنعة الصحيح بمشروعك

                // حساب إجمالي الكميات المباعة (بناءً على الخاصية QuantitySold لديك)
                int totalQty = g.Sum(item => item.QuantitySold);

                // حساب الأرباح: بما أن التكلفة غير محددة بشكل مستقل، سنفترض أن الأرباح تعتمد على نسبة مئوية (مثلاً 20%) 
                // أو إذا كان سعر البيع المخزن بالفاتورة يختلف عن السعر الحالي بالمخزن.
                // سنقوم بحساب إجمالي قيمة المبيعات لهذا الدواء:
                double totalSalesValue = g.Sum(item => medicine.Price * item.QuantitySold);

                // صافي الربح التقديري (مثال: 20% من قيمة المبيعات، أو يمكنك تعديل الحسبة بحسب رغبتك)
                double netProfit = totalSalesValue * 0.20;

                        return new
                        {
                            MedicineName = medName,                                // يظهر في العمود الأول
                    CompanyName = compName,                                // يظهر في العمود الثاني
                    TotalQuantity = totalQty,                              // إجمالي الكمية المباعة
                    NetProfit = netProfit                                  // صافي الأرباح (ل.س)
                };
                    }).ToList();
                // 5. تطبيق ميزة الترتيب (تصاعدي أو تنازلي) بناءً على صافي الأرباح (شرط الأستاذ)
                if (rbAscending.Checked)
                {
                    reportData = reportData.OrderBy(m => m.NetProfit).ToList();
                }
                else
                {
                    reportData = reportData.OrderByDescending(m => m.NetProfit).ToList();
                }

               

                // 6. ربط النتيجة بجدول العرض وتسمية الأعمدة بالعربية أمام المشرف
                dgvReports.DataSource = reportData;

                if (dgvReports.Columns["MedicineName"] != null) dgvReports.Columns["MedicineName"].HeaderText = "اسم الدواء";
                if (dgvReports.Columns["CompanyName"] != null) dgvReports.Columns["CompanyName"].HeaderText = "الشركة المصنعة";
                if (dgvReports.Columns["TotalQuantity"] != null) dgvReports.Columns["TotalQuantity"].HeaderText = "إجمالي الكمية المباعة";
                if (dgvReports.Columns["NetProfit"] != null) dgvReports.Columns["NetProfit"].HeaderText = "صافي الأرباح (ل.س)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء معالجة التقارير: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
