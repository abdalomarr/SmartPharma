using System;
using System.Windows.Forms;

namespace SmartPharma
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            // لكي تفتح الشاشة في منتصف شاشة الكمبيوتر تلقائياً
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // التحقق من بيانات الدخول (يمكنك تغييرها هنا)
            if (username == "admin" && password == "1234")
            {
                MessageBox.Show("تم تسجيل الدخول بنجاح! مرحباً بك في نظام SmartPharma.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 1. إخفاء شاشة تسجيل الدخول الحالية
                this.Hide();

                // 2. فتح الشاشة الرئيسية (MainForm)
                MainForm main = new MainForm();

                // حدث في حال إغلاق الشاشة الرئيسية يقوم بإنهاء البرنامج بالكامل من الخلفية
                main.FormClosed += (s, args) => Application.Exit();

                main.Show();
            }
            else
            {
                MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة!", "فشل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
