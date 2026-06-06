using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;  // تفعيل محرك البحث والفلترة الذكي
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace SmartPharma
{
    public partial class CompanyForm : Form
    {
        public CompanyForm()
        {
            InitializeComponent();
            RefreshGrid(); // تحديث الجدول فور فتح الشاشة
        }

        // دالة تحديث وعرض البيانات في الجدول
        private void RefreshGrid()
        {
            dgvCompanies.DataSource = null;
            dgvCompanies.DataSource = PharmacyManager.CompaniesList; // ربط الجدول بالقائمة المركزية

            // تحسين المظهر وتحويل العناوين للعربية
            if (dgvCompanies.Columns["CompanyID"] != null)
                dgvCompanies.Columns["CompanyID"].HeaderText = "رقم الشركة";
            if (dgvCompanies.Columns["CompanyName"] != null)
                dgvCompanies.Columns["CompanyName"].HeaderText = "اسم الشركة";
        }

       

       
        // دالة مساعدة لتفريغ خانات النص بعد كل عملية
        private void ClearFields()
        {
            txtCompanyID.Clear();
            txtCompanyName.Clear();
        }

        // حدث عند الضغط على سطر في الجدول لنقل البيانات إلى خانات النص تلقائياً (تسهيلاً للتعديل والحذف)
        private void dgvCompanies_SelectionChanged(object sender, EventArgs e)
        {

            // 1. التأكد من أن الجدول يحتوي على صفوف ومن وجود صف محدد حالياً بشكل صحيح
            if (dgvCompanies.CurrentRow != null && dgvCompanies.CurrentRow.Index >= 0)
            {
                // 2. جلب كائن الشركة المرتبط بالسطر الحالي بأمان
                Company selectedCompany = dgvCompanies.CurrentRow.DataBoundItem as Company;

                if (selectedCompany != null)
                {
                    // 3. تحويل الرقم int إلى string لعرضه في التكست بوكس دون مشاكل
                    txtCompanyID.Text = selectedCompany.CompanyID.ToString();
                    txtCompanyName.Text = selectedCompany.CompanyName;
                }
            }
        }


        // 1. حدث زر إضافة شركة جديدة
        private void btnAddCompany_Click_1(object sender, EventArgs e)
        {
           
                // 1. التحقق من أن الحقول ليست فارغة
                if (string.IsNullOrWhiteSpace(txtCompanyID.Text) || string.IsNullOrWhiteSpace(txtCompanyName.Text))
                {
                    MessageBox.Show("الرجاء تعبئة جميع الحقول أولاً!", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. استدعاء كلاس الفاليوديشن المركزي لفحص اسم الشركة (تطبيق خطوتك الذكية)
                if (!ValidationHelper.IsValidName(txtCompanyName.Text))
                {
                    MessageBox.Show("خطأ: اسم الشركة يجب أن يحتوي على حروف فقط ولا يمكن أن يحتوي على أرقام!", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 3. الفحص الآمن: التأكد من أن حقل المعرف يحتوي على رقم صحيح فقط
                if (!int.TryParse(txtCompanyID.Text, out int companyIdValue))
                {
                    MessageBox.Show("الرجاء إدخال رقم صحيح فقط في حقل رقم الشركة!", "خطأ في التنسيق", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 4. فحص منع تكرار رقم الشركة
                bool isExist = PharmacyManager.CompaniesList.Any(c => c.CompanyID == companyIdValue);
                if (isExist)
                {
                    MessageBox.Show("رقم هذه الشركة موجود مسبقاً!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 5. إنشاء كائن جديد من كلاس الشركة بأمان
                Company newCompany = new Company(companyIdValue, txtCompanyName.Text);

                // 6. إضافة الشركة للقائمة المركزية وتحديث الجدول
                PharmacyManager.CompaniesList.Add(newCompany);
                RefreshGrid();
                ClearFields();
                MessageBox.Show("تم إضافة الشركة بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            

           
        }


        // 3. حدث زر حذف شركة
        private void btnDeleteCompany_Click_1(object sender, EventArgs e)
        {
            // 1. التأكد أولاً من أن حقل رقم الشركة ليس فارغاً
            if (string.IsNullOrWhiteSpace(txtCompanyID.Text))
            {
                MessageBox.Show("الرجاء إدخال رقم الشركة المراد حذفها أولاً!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. الفحص الآمن: التأكد من أن المدخل في حقل الرقم هو عدد صحيح
            if (!int.TryParse(txtCompanyID.Text, out int idValue))
            {
                MessageBox.Show("الرجاء إدخال رقم صحيح وصالح في حقل رقم الشركة!", "خطأ في التنسيق", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. البحث في القائمة المركزية (PharmacyManager) عن الشركة التي تطابق هذا الرقم الفريد
            Company companyToRemove = PharmacyManager.CompaniesList.FirstOrDefault(c => c.CompanyID == idValue);

            // 4. تنفيذ عملية الحذف إذا تم العثور على الرقم
            if (companyToRemove != null)
            {
                // رسالة تأكيدية تظهر اسم الشركة التي سيتم حذفها بناءً على رقمها لزيادة الأمان
                var result = MessageBox.Show($"هل أنت متأكد من حذف شركة: {companyToRemove.CompanyName} (رقم: {companyToRemove.CompanyID})؟",
                                             "تأكيد الحذف",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // الحذف الفعلي من القائمة المركزية
                    PharmacyManager.CompaniesList.Remove(companyToRemove);

                    // تحديث الجدول وتفريغ الخانات
                    RefreshGrid();
                    ClearFields();

                    MessageBox.Show("تم حذف الشركة بنجاح من النظام!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                // إذا لم يعثر البرنامج على أي شركة تحمل هذا الرقم
                MessageBox.Show($"عذراً، لا توجد أي شركة مسجلة بالرقم ({idValue}) في النظام!", "لم يتم العثور على بيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }


        // 2. حدث زر تعديل شركة محددة
        private void btnEditCompany_Click_1(object sender, EventArgs e)
        {
            // 1. التأكد من أن حقل رقم الشركة الأصلي يحتوي على القيمة المراد تعديلها
            if (string.IsNullOrWhiteSpace(txtCompanyID.Text))
            {
                MessageBox.Show("الرجاء تحديد الشركة المراد تعديلها من الجدول أو إدخال رقمها الأصلي أولاً!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. التحقق من أن حقول البيانات المعدلة الجديدة ليست فارغة
            if (string.IsNullOrWhiteSpace(txtUpdateID.Text) || string.IsNullOrWhiteSpace(txtUpdateName.Text))
            {
                MessageBox.Show("الرجاء إدخال البيانات الجديدة في خانات (الرقم المعدل) و (الاسم المعدل) أولاً!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. الفحص الآمن للرقم القديم والرقم الجديد لمنع انهيار البرنامج (FormatException)
            if (!int.TryParse(txtCompanyID.Text, out int originalID))
            {
                MessageBox.Show("رقم الشركة الأصلي غير صحيح!", "خطأ في التنسيق", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtUpdateID.Text, out int newID))
            {
                MessageBox.Show("الرجاء إدخال رقم صحيح وصالح في حقل الرقم المعدل الجديد!", "خطأ في التنسيق", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 4. استدعاء كلاس الفاليوديشن المركزي (ValidationHelper) للتأكد من خلو الاسم الجديد من الأرقام
            if (!ValidationHelper.IsValidName(txtUpdateName.Text))
            {
                MessageBox.Show("خطأ: الاسم المعدل الجديد يجب أن يحتوي على حروف فقط ولا يمكن أن يحتوي على أرقام!", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 5. فحص مهم جداً: إذا قام المستخدم بتغيير الرقم إلى رقم شركة أخرى موجودة بالفعل في النظام (منع تكرار الـ ID المحدث)
            if (originalID != newID)
            {
                bool isIdBusy = PharmacyManager.CompaniesList.Any(c => c.CompanyID == newID);
                if (isIdBusy)
                {
                    MessageBox.Show($"خطأ: الرقم المعدل الجديد ({newID}) مستخدم بالفعل لشركة أخرى! الرجاء اختيار رقم فريد.", "تنبيه تكرار البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // 6. البحث عن الشركة الأصلية في القائمة المركزية باستخدام الرقم الأصلي المأخوذ من txtCompanyID
            Company companyToUpdate = PharmacyManager.CompaniesList.FirstOrDefault(c => c.CompanyID == originalID);

            // 7. تنفيذ عملية التحديث الشاملة للبيانات
            if (companyToUpdate != null)
            {
                // تحديث الرقم والاسم معاً لتصبح مطابقة تماماً للمدخلات المعدلة
                companyToUpdate.CompanyID = newID;
                companyToUpdate.CompanyName = txtUpdateName.Text.Trim();

                // 8. تحديث الجدول (DataGrid) وتفريغ جميع الخانات
                RefreshGrid();
                ClearFields(); // تفريغ حقول الإضافة الأساسية

                // تفريغ حقول التعديل الجديدة
                txtUpdateID.Clear();
                txtUpdateName.Clear();

                MessageBox.Show("تم تحديث بيانات الشركة بنجاح وتحويلها إلى البيانات المعدلة الجديدة!", "نجاح العملية", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"عذراً، لم يتم العثور على الشركة ذات الرقم الأصلي ({originalID}) في النظام لتعديلها!", "خطأ في البحث", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}