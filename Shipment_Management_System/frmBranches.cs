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
    public partial class frmBranches : Form
    {
        public frmBranches()
        {
            InitializeComponent();
        }

        private void dgvBranches_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                // استدعاء الدالة التي قمنا بكتابتها سابقاً لجلب البيانات
                LoadBranches();
                MessageBox.Show("تم تحديث قائمة الفروع بنجاح", "تحديث", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء التحديث: " + ex.Message);
            }

        }

        private void dgvBranches_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.RowIndex >= 0)
            //{
            //    DataGridViewRow row = dgvBranches.Rows[e.RowIndex];
            //    txtBranchName.Text = row.Cells["ColumnName"].Value.ToString();
            //    txtBranchManager.Text = row.Cells["ColumnManager"].Value.ToString();
            //}
        }
        public void LoadBranches()
        {
            // 1. الاستعلام مع تسمية الأعمدة بالعربي
            string selectQuery = "SELECT BranchID AS 'الرقم', BranchName AS 'اسم الفرع', " +
                                 "BranchManagerName AS 'المدير', BranchPhone AS 'الهاتف', " +
                                 "Governorate AS 'المحافظة', Address AS 'العنوان', " +
                                 "BranchStatus AS 'الحالة' FROM Branches";

            SqlDataAdapter da = new SqlDataAdapter(selectQuery, DatabaseHelper.con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvBranches.DataSource = dt;


            // 2. توزيع الأعمدة على كامل العرض (لحل مشكلة نقص البيانات)
            dgvBranches.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // 3. تلوين الصفوف (سطر أبيض وسطر ملون) لسهولة القراءة
            dgvBranches.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);

            // 4. تنسيق العناوين (Headers) 
            dgvBranches.EnableHeadersVisualStyles = false;
            dgvBranches.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dgvBranches.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBranches.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 10, FontStyle.Bold);

            // 5. توسيط النصوص في جميع الخلايا
            dgvBranches.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvBranches.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

          
            // dgvBranches.Columns["الرقم"].Visible = false;

            // 7. إخفاء العمود الصغير في جهة اليسار
            dgvBranches.RowHeadersVisible = false;
            dgvBranches.DataSource = dt;

            // 1. تقليص مساحة الأعمدة لتناسب المحتوى فقط بدلاً من ملء الشاشة
            dgvBranches.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            // 2. تقليل ارتفاع الصفوف لجعل الجدول يستوعب بيانات أكثر
            dgvBranches.RowTemplate.Height = 25;

            // 3. تصغير حجم الخط قليلاً ليوفر مساحة أكبر للعرض
            dgvBranches.DefaultCellStyle.Font = new Font("Tahoma", 8);

            // 4. التأكد من أن عمود "اسم الفرع" ظاهر وموجود في الترتيب الأول أو الثاني
            if (dgvBranches.Columns.Contains("اسم الفرع"))
            {
                dgvBranches.Columns["اسم الفرع"].DisplayIndex = 0; // نقله لأول عمود من اليمين
                dgvBranches.Columns["اسم الفرع"].Width = 120;      // تحديد عرض ثابت إذا لزم الأمر
            }
            dgvBranches.Columns["العنوان"].MinimumWidth = 150;
        }
        private void btnAddBranch_Click(object sender, EventArgs e)
        {
            try
            {
                // نستخدم نص الاتصال من الكلاس المساعد
                string query = string.Format(
                    "INSERT INTO Branches (BranchName, BranchManagerName, BranchPhone, Governorate, Address, BranchStatus) VALUES ('{0}', '{1}', {2}, '{3}', '{4}', '{5}')",
                    txtBranchName.Text, txtBranchManager.Text, int.Parse(txtBranchPhone.Text), cmbProvince.Text, txtBranchAddress.Text, cmbBranchStatus.Text);

                DatabaseHelper.ExecuteCommand(query);
                MessageBox.Show("تم الاتصال بنجاح وحفظ بيانات الفرع!");
                LoadBranches(); // لتحديث الجدول الأزرق فوراً
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: تأكد من إدخال رقم الهاتف بشكل صحيح. " + ex.Message);
            }
        }


        private void ClearFields()
        {
            txtBranchName.Clear();     
            txtBranchManager.Clear();  
            txtBranchPhone.Clear();    
            txtBranchAddress.Clear();   

            cmbProvince.SelectedIndex = -1;
            cmbBranchStatus.SelectedIndex = -1;

            txtBranchName.Focus();
        }

        private void btnDeleteBranch_Click(object sender, EventArgs e)
        {
            // 1. التأكد من أن المستخدم اختار سطراً من الجدول
            if (dgvBranches.SelectedRows.Count > 0)
            {
                // 2. تأكيد الحذف من المستخدم (خطوة أمان)
                DialogResult result = MessageBox.Show("هل أنت متأكد من حذف هذا الفرع نهائياً؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        // 3. الحصول على رقم الفرع من السطر المختار
                        // Cells[0] تعني العمود الأول الذي يحتوي على رقم الفرع (BranchID)
                        string branchID = dgvBranches.SelectedRows[0].Cells[0].Value.ToString();

                        // 4. استعلام الحذف بناءً على الرقم
                        string query = "DELETE FROM Branches WHERE BranchID = " + branchID;

                        // 5. تنفيذ الحذف عبر كلاس المساعدة
                        DatabaseHelper.ExecuteCommand(query);

                        MessageBox.Show("تم حذف الفرع بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // 6. تحديث الجدول فوراً لإزالة السطر المحذوف
                        LoadBranches();
                        ClearFields();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("لا يمكن حذف الفرع لأنه مرتبطة ببيانات أخرى (مثل موظفين أو شحنات). " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("يرجى اختيار فرع من الجدول أولاً للقيام بعملية الحذف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
