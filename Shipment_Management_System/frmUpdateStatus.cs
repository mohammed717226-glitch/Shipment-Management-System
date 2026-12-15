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
    public partial class frmUpdateStatus : Form
    {
        public frmUpdateStatus()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pnlMainContainer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            try
            {
                // التحقق من إدخال رقم الشحنة في txtSearchTrack
                if (string.IsNullOrEmpty(txtSearchTrack.Text.Trim()))
                {
                    MessageBox.Show("يرجى إدخال رقم الشحنة للبحث.");
                    return;
                }

                if (DatabaseHelper.con.State == ConnectionState.Closed) DatabaseHelper.con.Open();

                // جلب الحالة والفرع الحالي
                string sql = "SELECT Status, Location FROM Shipments WHERE ShipmentID = @ID";
                SqlCommand cmd = new SqlCommand(sql, DatabaseHelper.con);
                cmd.Parameters.AddWithValue("@ID", txtSearchTrack.Text.Trim());

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    // إسناد القيم للقوائم المنسدلة في واجهتك
                    cmbNewStatus.Text = dr["Status"].ToString();    // قائمة الحالات
                    cmbBranchUpdate.Text = dr["Location"].ToString(); // قائمة الفروع

                    MessageBox.Show("تم العثور على بيانات الشحنة، يمكنك التحديث الآن.");
                }
                else
                {
                    MessageBox.Show("عذراً، رقم الشحنة غير موجود.");
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في جلب البيانات: " + ex.Message);
            }
            finally { DatabaseHelper.con.Close(); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
    {
        if (DatabaseHelper.con.State == ConnectionState.Closed) DatabaseHelper.con.Open();

        // تحديث الحالة، الموقع، وتاريخ الإصدار
        string sql = @"UPDATE Shipments 
                       SET Status = @NewStatus, 
                           Location = @NewLocation, 
                           IssueDate = @UpdateDate 
                       WHERE ShipmentID = @ID";

        SqlCommand cmd = new SqlCommand(sql, DatabaseHelper.con);
        
        // جلب القيم من القوائم المنسدلة في واجهة التحديث
        cmd.Parameters.AddWithValue("@NewStatus", cmbNewStatus.Text);
        cmd.Parameters.AddWithValue("@NewLocation", cmbBranchUpdate.Text);
        cmd.Parameters.AddWithValue("@UpdateDate", DateTime.Now); // تحديث التوقيت الزمني
        cmd.Parameters.AddWithValue("@ID", txtSearchTrack.Text.Trim());

        int result = cmd.ExecuteNonQuery();

        if (result > 0)
        {
            MessageBox.Show("تم تحديث مسار الشحنة بنجاح!", "تحديث النظام", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            MessageBox.Show("فشل التحديث، تأكد من صحة رقم الشحنة.");
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show("خطأ أثناء التحديث: " + ex.Message);
    }
    finally { DatabaseHelper.con.Close(); }
        }

        private void frmUpdateStatus_Load(object sender, EventArgs e)
        {
            // 1. تعبئة قائمة الحالات (cmbStatusUpdate)
            cmbNewStatus.Items.Clear();
            cmbNewStatus.Items.Add("قيد التجهيز");
            cmbNewStatus.Items.Add("قيد النقل");
            cmbNewStatus.Items.Add("وصلت للفرع");
            cmbNewStatus.Items.Add("خرجت للتوصيل");
            cmbNewStatus.Items.Add("تم التسليم");
            cmbNewStatus.Items.Add("مرتجع");

            // 2. تعبئة قائمة الفروع (cmbBranchUpdate)
            cmbBranchUpdate.Items.Clear();
            cmbBranchUpdate.Items.Add("صنعاء");
            cmbBranchUpdate.Items.Add("عدن");
            cmbBranchUpdate.Items.Add("تعز");
            cmbBranchUpdate.Items.Add("إب");
            cmbBranchUpdate.Items.Add("ذمار"); // كما ظهر في واجهتك السابقة
            cmbBranchUpdate.Items.Add("المكلا");

            // 3. ضبط الخصائص لتسهيل الاختيار
            cmbNewStatus.DropDownStyle = ComboBoxStyle.DropDownList; // يمنع الموظف من الكتابة اليدوية
            cmbBranchUpdate.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void lblCurrentInfo_Click(object sender, EventArgs e)
        {

        }
    }
}
