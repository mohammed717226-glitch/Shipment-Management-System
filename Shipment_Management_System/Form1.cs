using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace Shipment_Management_System
{
   
    public partial class frmLogin : Form
    {
        // دالة لفتح أي واجهة داخل الـ Panel المركزي
        private void OpenChildForm(Form childForm)
        {
            // إذا كان هناك واجهة مفتوحة مسبقاً، نغلقها
          //  pnlContainer.Controls.Clear();

            // إعداد الواجهة الجديدة لتناسب الـ Panel
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None; // بدون إطار
            childForm.Dock = DockStyle.Fill; // تملأ المساحة بالكامل

           // pnlContainer.Controls.Add(childForm);
            childForm.Show();
        }

        // الآن، عند الضغط على زر الفروع مثلاً، تستدعيها هكذا:
        private void btnBranches_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmBranches());
        }
        public frmLogin()
        {
            InitializeComponent();
            // وضع المؤشر تلقائياً في خانة اسم المستخدم عند الفتح
            this.ActiveControl = cmbEmployeeName;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            try
            {
                // جلب اسم الموظف ورقم تعريفه
                string query = "SELECT EmployeeID, EmployeeName FROM Employees";
                SqlDataAdapter da = new SqlDataAdapter(query, DatabaseHelper.con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // ربط البيانات بالـ ComboBox
                cmbEmployeeName.DataSource = dt;
                cmbEmployeeName.DisplayMember = "EmployeeName"; // ما يراه المستخدم
                cmbEmployeeName.ValueMember = "EmployeeID";    // القيمة البرمجية الخلفية

                cmbEmployeeName.SelectedIndex = -1; // ترك الخانة فارغة عند البداية
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل تحميل قائمة الموظفين: " + ex.Message);
            }
        }

        // كود زر تسجيل الدخول
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // التحقق من أن المستخدم اختار اسماً وأدخل كلمة مرور
            if (cmbEmployeeName.SelectedIndex == -1 || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("من فضلك اختر اسمك وأدخل كلمة المرور");
                return;
            }

            try
            {
                // استعلام SQL للتأكد من مطابقة البيانات
                string query = string.Format("SELECT * FROM Employees WHERE EmployeeName = '{0}' AND [Password] = '{1}'",
                                              cmbEmployeeName.Text, txtPassword.Text);

                SqlDataAdapter da = new SqlDataAdapter(query, DatabaseHelper.con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("تم الدخول بنجاح!");
                    frmMain main = new frmMain();
                    main.Show();
                    this.Hide(); // إخفاء شاشة الدخول
                }
                else
                {
                    MessageBox.Show("كلمة المرور غير صحيحة!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ: " + ex.Message);
            }

        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            // نفتح واجهة استعلام العميل كنافذة مستقلة (Dialog)
            frmCustomerPortal portal = new frmCustomerPortal();
            portal.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtUser_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("هل أنت متأكد من إغلاق النظام؟", "خروج",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin.PerformClick(); // محاكاة الضغط على زر الدخول
            }
        }
    }
}
