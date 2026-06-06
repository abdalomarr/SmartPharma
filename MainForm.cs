using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartPharma
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnManageInventory_Click(object sender, EventArgs e)
        {
            // إنشاء كائن (Object) من شاشة إدارة الأدوية التي أنشأناها تواً
            InventoryForm inventory = new InventoryForm();

            // إظهار الشاشة للمستخدم
            inventory.Show();
        }

        private void btnPOS_Click(object sender, EventArgs e)
        {
           
                POSForm pos = new POSForm();
                pos.Show();
            
        }

        private void btnReports_Click(object sender, EventArgs e)
        {

            //  ReportsForm reports = new ReportsForm();
            // reports.Show();

            ReportsForm reports = new ReportsForm();
            reports.ShowDialog(); // فتح واجهة التقارير كنافذة منبثقة
        }

        private void btnOpenCompanies_Click_1(object sender, EventArgs e)
        {
            CompanyForm compForm = new CompanyForm();
            compForm.ShowDialog();
        }
    }
}
