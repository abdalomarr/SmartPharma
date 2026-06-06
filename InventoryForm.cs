using System;
using System.Windows.Forms;

namespace SmartPharma
{
    public partial class InventoryForm : Form
    {
        private void ClearFields()
        {
            txtBarcode.Clear();
            txtTradeName.Clear();
            txtScientificName.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();

            // إعادة التاريخ إلى تاريخ اليوم الافتراضي
            dtpExpiryDate.Value = DateTime.Today;

            // إعادة اختيار أول شركة تلقائياً
            if (cmbCompanies.Items.Count > 0)
            {
                cmbCompanies.SelectedIndex = 0;
            }

            // وضع مؤشر الكتابة تلقائياً في خانة الباركود لتجهيز الإدخال الجديد
            txtBarcode.Focus();
        }
        public InventoryForm()
        {
            InitializeComponent();
            LoadInitialData();
        }

        // حدث عند تحميل الشاشة (تعبئة الشركات الافتراضية والجدول)
        private void InventoryForm_Load(object sender, EventArgs e)
        {
            LoadInitialData();
            RefreshGrid();
        }

        // دالة لحقن بيانات شركات افتراضية إذا كانت القائمة فارغة
        private void LoadInitialData()
        {
            if (PharmacyManager.CompaniesList.Count == 0)
            {
                PharmacyManager.AddCompany(1, "أفاميا");
                PharmacyManager.AddCompany(2, "يونيفارما");
                PharmacyManager.AddCompany(3, "أوباري");
            }

            // تنظيف القائمة أولاً
            cmbCompanies.DataSource = null;

            // ربط مصدر البيانات بالقائمة بالذاكرة
            cmbCompanies.DataSource = PharmacyManager.CompaniesList;

            // (تحديد الخاصية النصية المراد إظهارها (تأكد من مطابقة اسم خاصية اسم الشركة في كلاس Company
            cmbCompanies.DisplayMember = "CompanyName";

            // تحديد الخاصية البرمجية التي تمثل القيمة (المعرّف)
            cmbCompanies.ValueMember = "CompanyID";
        }

        // دالة لتحديث عرض البيانات داخل الجدول
        private void RefreshGrid()
        {
            // 1. تصفير مصدر البيانات القديم
            dgvMedicines.DataSource = null;

            // 2. تفعيل التوليد التلقائي مؤقتاً لربط القائمة
            dgvMedicines.AutoGenerateColumns = true;
            dgvMedicines.DataSource = PharmacyManager.MedicinesList;

            // 3. إخفاء العمود المعقد القديم الذي يسبب المشكلة ويظهر فارغاً أو باسم الكلاس
            if (dgvMedicines.Columns["Manufacturer"] != null)
            {
                dgvMedicines.Columns["Manufacturer"].Visible = false;
            }

            // 4. (تحسين مظهر بقية الأعمدة وتغيير أسمائها للغة العربية (خطوة اختيارية لشكل احترافي 
            if (dgvMedicines.Columns["Barcode"] != null) dgvMedicines.Columns["Barcode"].HeaderText = "رقم الدواء";
            if (dgvMedicines.Columns["TradeName"] != null) dgvMedicines.Columns["TradeName"].HeaderText = "الاسم التجاري";
            if (dgvMedicines.Columns["ScientificName"] != null) dgvMedicines.Columns["ScientificName"].HeaderText = "الاسم العلمي";
            if (dgvMedicines.Columns["Price"] != null) dgvMedicines.Columns["Price"].HeaderText = "السعر";
            if (dgvMedicines.Columns["Quantity"] != null) dgvMedicines.Columns["Quantity"].HeaderText = "الكمية";
            if (dgvMedicines.Columns["ExpiryDate"] != null) dgvMedicines.Columns["ExpiryDate"].HeaderText = "تاريخ الصلاحية";
            if (dgvMedicines.Columns["ManufacturerName"] != null) dgvMedicines.Columns["ManufacturerName"].HeaderText = "الشركة المصنعة";
        }


        // دالة مساعدة لتفريغ حقول الإدخال بعد النجاح

        // برمجة زر إضافة دواء جديد
        private void btnAddMedicine_Click_1(object sender, EventArgs e)
        {
            try
            {
                // 1.( فحص حقل الباركود (وجود بيانات + أرقام فقط
                if (!ValidationHelper.IsRequiredValid(txtBarcode.Text))
                {
                    MessageBox.Show("الرجاء إدخال رقم الدواء/الباركود أولاً!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtBarcode.Focus();
                    return;
                }
                if (!ValidationHelper.IsBarcodeNumeric(txtBarcode.Text))
                {
                    MessageBox.Show("يجب أن يحتوي باركود الدواء على أرقام فقط وبدون حروف!", "خطأ في البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtBarcode.Clear();
                    txtBarcode.Focus();
                    return;
                }

                // 2. فحص الاسم التجاري (حروف فقط بدون أرقام)
                if (!ValidationHelper.IsTextOnly(txtTradeName.Text))
                {
                    MessageBox.Show("يجب أن يحتوي الاسم التجاري على حروف فقط وبدون أرقام!", "خطأ في البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTradeName.Focus();
                    return;
                }

                // 3. فحص الاسم العلمي (حروف فقط بدون أرقام)
                if (!ValidationHelper.IsTextOnly(txtScientificName.Text))
                {
                    MessageBox.Show("يجب أن يحتوي الاسم العلمي على حروف فقط وبدون أرقام!", "خطأ في البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtScientificName.Focus();
                    return;
                }

                // 4. فحص السعر
                if (!ValidationHelper.IsPriceValid(txtPrice.Text, out double price))
                {
                    MessageBox.Show("الرجاء إدخال سعر صحيح وموجب!", "خطأ في البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPrice.Focus();
                    return;
                }

                // 5. فحص الكمية
                if (!ValidationHelper.IsQuantityValid(txtQuantity.Text, out int quantity))
                {
                    MessageBox.Show("الرجاء إدخال كمية صحيحة وموجبة!", "خطأ في البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtQuantity.Focus();
                    return;
                }

                // 6. قراءة بقية المتغيرات بعد نجاح الفحص بالكامل
                string barcode = txtBarcode.Text.Trim();
                string tradeName = txtTradeName.Text.Trim();
                string scientificName = txtScientificName.Text.Trim();
                DateTime expiryDate = dtpExpiryDate.Value;

                // 1. قراءة النص الظاهر داخل القائمة المنسدلة مباشرة لضمان عدم قراءة الكائن بشكل خاطئ
                string selectedCompanyName = cmbCompanies.Text.Trim();

                // 2. البحث عن الشركة بناءً على النص الصحيح
                Company selectedCompany = PharmacyManager.CompaniesList.Find(c => c.CompanyName.Trim() == selectedCompanyName);
                // 3. خطوة أمان إضافية: إذا لم يجد كائن الشركة المناسب بناءً على الاسم المكتوب
                if (selectedCompany == null)
                {
                    // التأكد أولاً من أن قائمة الشركات تحتوي على عناصر على الأقل لتفادي توقف البرنامج
                    if (PharmacyManager.CompaniesList.Count > 0)
                    {
                        // نأخذ أول شركة متاحة في القائمة مباشرة باستخدام الفهرس بدلاً من دالة FirstOrDefault
                        selectedCompany = PharmacyManager.CompaniesList[0];
                    }
                }

                // إنشاء الكائن وحفظه في الذاكرة
                Medicine newMed = new Medicine(barcode, tradeName, scientificName, price, quantity, expiryDate, selectedCompany);
                bool isAdded = PharmacyManager.AddMedicine(newMed);

                if (isAdded)
                {
                    MessageBox.Show("تم إضافة الدواء بنجاح إلى مخزن الذاكرة!", "نجاح العملية", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    RefreshGrid();  // تحديث جدول العرض
                    ClearFields();  // السطر السحري لتفريغ الحقول تلقائياً
                }
                else
                {
                    MessageBox.Show("عذراً، هذا الباركود مسجل مسبقاً لدواء آخر!", "تكرار البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtBarcode.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ غير متوقع: {ex.Message}", "خطأ نظام", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnShowExpired_Click(object sender, EventArgs e)
        {
            
                // استدعاء دالة الفلترة من مدير النظام وعرضها في الجدول
                dgvMedicines.DataSource = null;
                dgvMedicines.DataSource = PharmacyManager.GetExpiredMedicines();

                if (dgvMedicines.Rows.Count == 0)
                {
                    MessageBox.Show("لا يوجد أدوية منتهية الصلاحية في المخزن حالياً.", "تقرير الصلاحية", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
           
                string searchWord = txtSearch.Text.Trim();
                if (string.IsNullOrEmpty(searchWord))
                {
                    RefreshGrid(); // إذا كان حقل البحث فارغاً، اعرض كل الأدوية
                    return;
                }

                dgvMedicines.DataSource = null;
                dgvMedicines.DataSource = PharmacyManager.SearchMedicines(searchWord);
            
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
           
                RefreshGrid();
            
        }
    }
}