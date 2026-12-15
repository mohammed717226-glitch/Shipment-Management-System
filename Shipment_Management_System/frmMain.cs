using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Shipment_Management_System
{
    public partial class frmMain : Form
    {
        private void openChildForm(Form childForm)
        {
            // إذا كان هناك واجهة مفتوحة مسبقاً، نقوم بإغلاقها
            if (pnlContainer.Controls.Count > 0)
                pnlContainer.Controls.Clear();

            childForm.TopLevel = false; // مهم جداً لجعل الواجهة تعمل كأداة داخل بانل
            childForm.FormBorderStyle = FormBorderStyle.None; // إخفاء حدود الواجهة الداخلية
            childForm.Dock = DockStyle.Fill; // لتملأ البانل بالكامل

            pnlContainer.Controls.Add(childForm); // إضافة الواجهة للبانل
            childForm.Show(); // إظهارها
        }
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {

        }

        private void btnBranches_Click(object sender, EventArgs e)
        {
            openChildForm(new frmBranches());
    // تفريغ البانل من أي واجهة سابقة
    pnlContainer.Controls.Clear();
    
    // إنشاء كائن من واجهة الفروع
    frmBranches frm = new frmBranches();
    
    // إعدادات العرض داخل البانل
    frm.TopLevel = false;
    frm.Dock = DockStyle.Fill;
    
    // إضافة الواجهة للبانل وإظهارها
    pnlContainer.Controls.Add(frm);
    frm.Show();

        }

        private void btnShipments_Click(object sender, EventArgs e)
        {
            openChildForm(new frmAddShipment());
        }

        private void btnOperationts_Click(object sender, EventArgs e)
        {
            openChildForm(new frmUpdateStatus());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            openChildForm(new frmLogin());
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            openChildForm(new frmEmployees());
        }
    }
}
