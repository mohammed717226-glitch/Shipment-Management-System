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
    public partial class frmEmployees : Form
    {

        private void LoadRoles()
        {
            cmbRole.Items.Add("مدير ");
            cmbRole.Items.Add("موظف عمليات");
            cmbRole.Items.Add("موظف استقبال");
        }
        public frmEmployees()
        {
            InitializeComponent();
            LoadRoles();
        }

        private void btnAddEmp_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text.Length < 4)
            {
                MessageBox.Show("كلمة المرور يجب أن تكون قوية (أكثر من 4 أرقام)");
                return;
            }
   
        }

        private void pnlInput_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void ClearFields()
        {
            // تفريغ النصوص
            txtEmpName.Text = "";
            txtUserName.Text = "";
            txtPassword.Text = "";

            // إعادة اختيار القوائم للحالة الافتراضية
            if (cmbRole.Items.Count > 0) cmbRole.SelectedIndex = 0;
            if (cmbBranch.Items.Count > 0) cmbBranch.SelectedIndex = 0;

            // إعادة التاريخ لتاريخ اليوم
            dtpHireDate.Value = DateTime.Now;

            // نقل التركيز (Focus) لأول خانة ليسهل البدء من جديد
            txtEmpName.Focus();
        }
        private void btnAddEmp_Click_1(object sender, EventArgs e)
        {
            try
            {
                // تجهيز الاستعلام مع مراعاة ترتيب الأعمدة في جدولك
                string query = string.Format(
                    "INSERT INTO Employees (EmployeeName, jobRole, BranchID, HireDate, UserName, [Password]) " +
                    "VALUES ('{0}', '{1}', {2}, '{3}', '{4}', '{5}')",
                    txtEmpName.Text,
                    cmbRole.Text,            // القيمة من قائمة نوع الصلاحية
                    cmbBranch.SelectedValue, // رقم الفرع المختار
                    dtpHireDate.Value.ToString("yyyy-MM-dd"), // تحويل التاريخ لتنسيق يفهمه SQL
                    txtUserName.Text,
                    txtPassword.Text
                );

                DatabaseHelper.ExecuteCommand(query);
                MessageBox.Show("تم حفظ بيانات الموظف وتاريخ توظيفه بنجاح");
                LoadEmployees(); // لتحديث الجدول بالبيانات الجديدة
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في الإضافة: " + ex.Message);
            }
        }
        public void LoadEmployees()
        {
            // 1. استعلام الربط (Inner Join) لجلب اسم الفرع من جدول الفروع
            string query = @"SELECT E.EmployeeID AS 'الرقم', 
                            E.EmployeeName AS 'الاسم', 
                            E.Password AS 'كلمة المرور',
                            B.BranchName AS 'الفرع', 
                            E.jobRole AS 'الوظيفة', 
                            CONVERT(varchar, E.HireDate, 111) AS 'تاريخ التوظيف' 
                     FROM Employees E
                     INNER JOIN Branches B ON E.BranchID = B.BranchID";

            SqlDataAdapter da = new SqlDataAdapter(query, DatabaseHelper.con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvEmployees.DataSource = dt;

            // --- لمسات التنسيق الاحترافية ---

            // توزيع الأعمدة لتغطية كامل مساحة الجدول الزرقاء
            dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // تلوين الصفوف (سطر أبيض وسطر رمادي فاتح) لتسهيل القراءة
            dgvEmployees.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);

            // تنسيق العناوين (خلفية ملونة ونوع خط عريض)
            dgvEmployees.EnableHeadersVisualStyles = false;
            dgvEmployees.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 66, 91);
            dgvEmployees.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvEmployees.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // توسيط المحتوى داخل الخلايا
            dgvEmployees.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvEmployees.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // إخفاء العمود الصغير في جهة اليسار
            dgvEmployees.RowHeadersVisible = false;


            // 1. تقليص مساحة الأعمدة لتناسب المحتوى فقط بدلاً من ملء الشاشة
            dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            // 2. تقليل ارتفاع الصفوف لجعل الجدول يستوعب بيانات أكثر
            dgvEmployees.RowTemplate.Height = 25;

            // 3. تصغير حجم الخط قليلاً ليوفر مساحة أكبر للعرض
            dgvEmployees.DefaultCellStyle.Font = new Font("Tahoma", 8);

            // 4. التأكد من أن عمود "اسم الفرع" ظاهر وموجود في الترتيب الأول أو الثاني
            if (dgvEmployees.Columns.Contains("اسم الفرع"))
            {
                dgvEmployees.Columns["اسم الفرع"].DisplayIndex = 0; // نقله لأول عمود من اليمين
                dgvEmployees.Columns["اسم الفرع"].Width = 120;      // تحديد عرض ثابت إذا لزم الأمر
            }
        }

        private void dgvEmployees_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // التأكد من أن المستخدم ضغط على سطر يحتوي بيانات وليس على العناوين
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvEmployees.Rows[e.RowIndex];

                // تعبئة الخانات بناءً على أسماء الأعمدة التي حددتها في دالة LoadEmployees
                txtEmpName.Text = row.Cells["الاسم"].Value.ToString();
                cmbRole.Text = row.Cells["الوظيفة"].Value.ToString();

                // ملاحظة: إذا كنت تريد جلب بقية البيانات (كلمة المرور واسم المستخدم)
                // يجب أن تكون هذه الأعمدة موجودة في استعلام SELECT داخل LoadEmployees

                if (row.Cells["تاريخ التوظيف"].Value != DBNull.Value)
                {
                    dtpHireDate.Value = Convert.ToDateTime(row.Cells["تاريخ التوظيف"].Value);
                }
            }
        }

        private void btnSerachEmp_Click(object sender, EventArgs e)
        {
          
        }

        private void txtSearchEmp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSerachEmp.PerformClick();
                // استدعاء كود زر البحث تلقائياً
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.SelectedRows.Count > 0)
            {
                try
                {
                    // الحصول على رقم الموظف المراد تعديله
                    string id = dgvEmployees.SelectedRows[0].Cells["الرقم"].Value.ToString();

                    // صياغة استعلام التعديل بناءً على الأعمدة في جدولك
                    string query = string.Format(
                        "UPDATE Employees SET EmployeeName='{0}', jobRole='{1}', BranchID={2}, HireDate='{3}', UserName='{4}', [Password]='{5}' WHERE EmployeeID={6}",
                        txtEmpName.Text,
                        cmbRole.Text,
                        cmbBranch.SelectedValue,
                        dtpHireDate.Value.ToString("yyyy-MM-dd"),
                        txtUserName.Text,
                        txtPassword.Text,
                        id
                    );

                    DatabaseHelper.ExecuteCommand(query);
                    MessageBox.Show("تم تحديث بيانات الموظف بنجاح");
                    LoadEmployees(); // إنعاش الجدول لرؤية التعديلات
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ أثناء التعديل: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("يرجى اختيار الموظف من الجدول لتعديل بياناته");
            }
        }

        private void txtEmpPass_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnDeleteEmp_Click(object sender, EventArgs e)
        {
            // التأكد من أن المستخدم اختار موظفاً من الجدول
    if (dgvEmployees.SelectedRows.Count > 0)
    {
        // رسالة تأكيد لحماية البيانات من الحذف الخطأ
        if (MessageBox.Show("هل أنت متأكد من حذف هذا الموظف؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            try
            {
                // الحصول على رقم الموظف من العمود الأول (EmployeeID)
                string id = dgvEmployees.SelectedRows[0].Cells["الرقم"].Value.ToString();

                string query = "DELETE FROM Employees WHERE EmployeeID = " + id;
                DatabaseHelper.ExecuteCommand(query);

                MessageBox.Show("تم حذف الموظف بنجاح");
                LoadEmployees(); // تحديث الجدول فوراً
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في الحذف: " + ex.Message);
            }
        }
    }
    else
    {
        MessageBox.Show("يرجى تحديد موظف من الجدول أولاً");
    }
        }

        private void frmEmployees_Load(object sender, EventArgs e)
        {
            FillBranchCombo(); // جلب الفروع المضافة مسبقاً
            LoadEmployees(); 
        }
        public void FillBranchCombo()
        {
            try
            {
                // 1. استعلام لجلب رقم الفرع واسمه من جدول الفروع الذي صممته
                string query = "SELECT BranchID, BranchName FROM Branches";

                // 2. تنفيذ الاستعلام وتعبئة البيانات في DataTable
                SqlDataAdapter da = new SqlDataAdapter(query, DatabaseHelper.con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // 3. ربط الـ ComboBox بالبيانات
                cmbBranch.DataSource = dt;

                // ما يراه المستخدم (اسم الفرع)
                cmbBranch.DisplayMember = "BranchName";

                // ما يتم تخزينه في جدول الموظفين (رقم الفرع)
                cmbBranch.ValueMember = "BranchID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في جلب الفروع: " + ex.Message);
            }
        }

        private void btnClearFields_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void txtSearchEmp_TextChanged(object sender, EventArgs e)
        {
            try
            {
                // 1. التأكد من أن الجدول يحتوي على بيانات مربوطة بـ DataTable
                if (dgvEmployees.DataSource != null)
                {
                    // 2. جلب النص المكتوب في مربع البحث ومسح الفراغات الزائدة
                    string filterValue = txtSearchEmp.Text.Trim();

                    // 3. تحويل مصدر البيانات إلى DataTable لتمكين الفلترة
                    DataTable dt = (DataTable)dgvEmployees.DataSource;

                    if (string.IsNullOrEmpty(filterValue))
                    {
                        // إذا مسحت النص، يتم عرض جميع الموظفين تلقائياً
                        dt.DefaultView.RowFilter = string.Empty;
                    }
                    else
                    {
                        dt.DefaultView.RowFilter = string.Format("[الاسم] LIKE '{0}%'", filterValue);
                    }
                }
            }
            catch (Exception ex)
            {
                // نتجاهل الأخطاء البسيطة أثناء الكتابة لضمان سلاسة البرنامج
            }
        }
    }
}
