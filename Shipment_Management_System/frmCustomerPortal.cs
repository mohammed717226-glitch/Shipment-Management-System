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
    public partial class frmCustomerPortal : Form
    {
        public frmCustomerPortal()
        {
            InitializeComponent();
        }

        private void btnTrack_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. تنظيف النص والتحقق من المدخلات
                string searchID = txtTrackID.Text.Trim();
                if (string.IsNullOrEmpty(searchID))
                {
                    MessageBox.Show("يرجى إدخال رقم التتبع أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. فتح الاتصال بقاعدة البيانات
                if (DatabaseHelper.con.State == ConnectionState.Closed)
                    DatabaseHelper.con.Open();

                // 3. جملة الاستعلام لجلب البيانات
                string sql = "SELECT Status, Location, IssueDate FROM Shipments WHERE ShipmentID = @ID";
                SqlCommand cmd = new SqlCommand(sql, DatabaseHelper.con);
                cmd.Parameters.AddWithValue("@ID", searchID);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    // 4. إسناد القيم للأدوات التي حددتها
                    lblStatus.Text = dr["Status"].ToString();
                    lblLocation.Text = dr["Location"].ToString();
                    lblLastUpdate.Text = dr["IssueDate"].ToString();

                    // 5. تفعيل خاصية الظهور لجميع الأدوات (النتائج والعناوين)
                    SetVisibility(true);
                    if (lblStatus.Text == "تم التسليم")
                        lblStatus.ForeColor = Color.Green;
                    else if (lblStatus.Text == "قيد النقل")
                        lblStatus.ForeColor = Color.Orange;
                    else
                        lblStatus.ForeColor = Color.Blue;
                    MessageBox.Show("تم العثور على الشحنة بنجاح!", "نظام التتبع", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // 6. في حال فشل البحث: إخفاء الأدوات مرة أخرى
                    SetVisibility(false);
                    MessageBox.Show("عذراً، رقم التتبع (" + searchID + ") غير موجود.", "نتيجة البحث", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في النظام: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                DatabaseHelper.con.Close();
            }
        }
        private void SetVisibility(bool isVisible)
        {
            // الأدوات التي اخترت أسماءها
            lblStatus.Visible = isVisible;
            lblLocation.Visible = isVisible;
            lblLastUpdate.Visible = isVisible;

            // ملاحظة: أضف أسماء الـ Labels التي تحتوي على نصوص "الحالة" و "الموقع" هنا أيضاً
            // مثال: lblTitle1.Visible = isVisible; 
        }
    }
}
