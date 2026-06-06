using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Linq;

namespace SmartPharma
{
    public partial class POSForm : Form
    {
        // قائمة مؤقتة للاحتفاظ بعناصر الفاتورة الحالية قبل حفظها نهائياً
        private List<InvoiceItem> currentItems = new List<InvoiceItem>();
        private double invoiceTotal = 0;

        public POSForm()
        {
            InitializeComponent();
        }

        // دالة لتحديث جدول الفاتورة الحالية وحساب الإجمالي
        private void RefreshInvoiceGrid()
        {
            dgvCurrentInvoice.DataSource = null;
            dgvCurrentInvoice.DataSource = currentItems.Select(item => new
            {
                الباركود = item.Medication.Barcode,
                الاسم = item.Medication.TradeName,
                السعر_المفرد = item.Medication.Price,
                الكمية = item.QuantitySold,
                المجموع_الفرعي = item.SubTotal
            }).ToList();

            // حساب الإجمالي الكلي
            invoiceTotal = currentItems.Sum(item => item.SubTotal);
            lblTotalAmount.Text = $"إجمالي الفاتورة: {invoiceTotal:N2} ل.س";
        }
       
        // 1. زر إضافة دواء إلى الفاتورة المؤقتة
        private void btnAddToInvoice_Click_1(object sender, EventArgs e)
        {
           
                // 1. التحقق من صحة مدخلات الباركود (أرقام فقط)
                if (!ValidationHelper.IsBarcodeNumeric(txtPOSBarcode.Text))
                {
                    MessageBox.Show("الرجاء إدخال باركود صحيح (أرقام فقط)!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. تصحيح: تمرير صندوق الكمية الصحيح (txtPOSQuantity) بدلاً من الباركود لفحصه
                if (!ValidationHelper.IsQuantityValid(txtPOSQuantity.Text, out int qtySold) || qtySold <= 0)
                {
                    MessageBox.Show("الرجاء إدخال كمية مباعة صحيحة وأكبر من الصفر!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 3. تصحيح: جلب الباركود من صندوق الباركود الصحيح (txtPOSBarcode)
                string barcode = txtPOSBarcode.Text.Trim();

                // 4. البحث عن الدواء في مخزن الذاكرة المشترك (PharmacyManager) باستخدام الباركود المطابق
                Medicine shopMed = PharmacyManager.MedicinesList.Find(m => m.Barcode == barcode);

                if (shopMed == null)
                {
                    MessageBox.Show("هذا الدواء غير موجود في المخزن! تأكد من الرقم.", "غير موجود", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 5. التحقق الذكي من الكمية المتاحة (Business Logic Validation)
                if (shopMed.Quantity < qtySold)
                {
                    MessageBox.Show($"عذراً، الكمية المطلوبة غير متوفرة! المتاح في المخزن حالياً هو: {shopMed.Quantity} فقط.", "عجز في الكمية", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 6. هنا يمكنك إكمال منطق إضافة العنصر إلى جدول الفاتورة (DataGridView) الخاص بالـ POS
                // على سبيل المثال:
                 InvoiceItem newItem = new InvoiceItem(shopMed, qtySold);
                 currentItems.Add(newItem);
                 dgvCurrentInvoice.DataSource = null;
                 dgvCurrentInvoice.DataSource = currentItems;
            
            /*
            // 1. التحقق من صحة مدخلات الباركود والكمية باستخدام الكلاس المنفصل
            if (!ValidationHelper.IsBarcodeNumeric(txtPOSBarcode.Text))
            {
                MessageBox.Show("الرجاء إدخال باركود صحيح (أرقام فقط)!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidationHelper.IsQuantityValid(txtPOSBarcode.Text, out int qtySold) || qtySold <= 0)
            {
                MessageBox.Show("الرجاء إدخال كمية مباعة صحيحة وأكبر من الصفر!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string barcode = txtPOSQuantity.Text.Trim();

            // 2. البحث عن الدواء في مخزن الذاكرة المشترك (PharmacyManager)
            Medicine shopMed = PharmacyManager.MedicinesList.Find(m => m.Barcode == barcode);

            if (shopMed == null)
            {
                MessageBox.Show("هذا الدواء غير موجود في المخزن! تأكد من الرقم.", "غير موجود", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. التحقق الذكي من الكمية المتاحة (Business Logic Validation)
            if (shopMed.Quantity < qtySold)
            {
                MessageBox.Show($"عذراً، الكمية المطلوبة غير متوفرة! المتاح في المخزن حالياً هو: {shopMed.Quantity} فقط.", "عجز في الكمية", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }*/

        }
        // 2. زر تأكيد البيع وحفظ الفاتورة نهائياً وخصم المستودع
        private void btnSaveInvoice_Click_1(object sender, EventArgs e)
        {

            if (currentItems.Count == 0)
            {
                MessageBox.Show("لا يمكن حفظ فاتورة فارغة!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // إنشاء الفاتورة النهائية وتوليد رقم تلقائي لها
            int nextInvoiceId = PharmacyManager.SalesHistory.Count + 1;
            Invoice finalInvoice = new Invoice(nextInvoiceId, DateTime.Now);
            finalInvoice.Items = new List<InvoiceItem>(currentItems);

            // تأكيد الخصم الفعلي من المخزن (تحديث خصائص الكائنات في الذاكرة)
            foreach (var item in currentItems)
            {
                item.Medication.Quantity -= item.QuantitySold;
            }

            // حفظ الفاتورة في السجل العام للنظام
            PharmacyManager.SalesHistory.Add(finalInvoice);

            MessageBox.Show($"تم حفظ الفاتورة رقم #{finalInvoice.InvoiceID} بنجاح، وتحديث المخزن!", "نجاح البيع", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // تصفير الشاشة للفاتورة القادمة
            currentItems.Clear();
            RefreshInvoiceGrid();
        }
    }
}
