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
    public partial class frmAddShipment : Form
    {
        private string GenerateTrackingID()
        {
            return "SHP-" + DateTime.Now.ToString("yyyyMMddHHmm");
        }
        public frmAddShipment()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void numWeight_ValueChanged(object sender, EventArgs e)
        {
            AutoCalculatePrice();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. التحقق العقلاني من المدخلات (Validation)
            if (string.IsNullOrWhiteSpace(txtSenderName.Text) || string.IsNullOrWhiteSpace(txtReceiverName.Text))
            {
                MessageBox.Show("يرجى إدخال أسماء المرسل والمستلم.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cmbShipmentType.SelectedIndex == -1)
            {
                MessageBox.Show("يرجى اختيار فرع الوجهة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. محاكاة عملية الحفظ
            // ملاحظة: هنا سنضع كود SQL لاحقاً لحفظ البيانات في قاعدة البيانات
            MessageBox.Show("تم تجهيز بيانات الشحنة بنجاح وسيتم حفظها في قاعدة البيانات.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // 3. تنظيف الواجهة بعد الحفظ
            btnClear.PerformClick();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // مسح بيانات المرسل والمستلم
            txtSenderName.Clear();
            txtSenderPhone.Clear();
            txtReceiverName.Clear();
            txtReceiverPhone.Clear();

            // مسح تفاصيل الشحن
            txtTrackingNum.Clear();
            cmbShipmentType.SelectedIndex = -1; // إعادة الكومبوبوكس للحالة الفارغة
            numWeight.Value = 0; // إعادة الوزن للصفر

            // مسح التكلفة
            txtTotalAmount.Text = "0";
            GenerateTracking();

            // وضع المؤشر في أول خانة (اسم المرسل) للبدء من جديد
            txtSenderName.Focus();
        }

        private void cmbDestination_SelectedIndexChanged(object sender, EventArgs e)
        {
            AutoCalculatePrice();
        }
        private void AutoCalculatePrice()
        {
            
            decimal weight = numWeight.Value;
            decimal pricePerKilo = 1000;
            decimal shippingFees = 0;

            // تحديد الرسوم بناءً على وجهة الشحن (Location)
            // ملاحظة: تأكد أن القيم (عدن، تعز) موجودة في الـ Items الخاصة بالـ ComboBox
            if (cmbShipmentType.Text == "عدن") shippingFees = 2000;
            else if (cmbShipmentType.Text == "تعز") shippingFees = 1000;
            else if (cmbShipmentType.Text == "صنعاء") shippingFees = 1500;
            else shippingFees = 500;

            decimal total = (weight * pricePerKilo) + shippingFees;

            // عرض النتيجة في التكست بوكس الخاص بك
            txtTotalAmount.Text = total.ToString();
        }
      
        private void cmbBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            AutoCalculatePrice();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            // التأكد من وجود بيانات قبل الطباعة
            if (string.IsNullOrWhiteSpace(txtSenderName.Text) || numWeight.Value <= 0)
            {
                MessageBox.Show("عذراً، لا يمكن طباعة فاتورة فارغة. يرجى إدخال بيانات الشحنة أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // هنا تضع كود فتح تقرير الطباعة (مثل Crystal Reports أو FastReport) لاحقاً
            MessageBox.Show("جاري تحضير ملصق الشحنة رقم: " + txtTrackingNum.Text, "طباعة", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void frmAddShipment_Load(object sender, EventArgs e)
        {
            GenerateTracking();
        }
        private void GenerateTracking()
{
    // توليد رقم عشوائي بسيط
    Random rnd = new Random();
    txtTrackingNum.Text = "TRK-" + rnd.Next(100000, 999999).ToString();
}

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. التأكد من فتح الاتصال
                if (DatabaseHelper.con.State == ConnectionState.Closed)
                    DatabaseHelper.con.Open();

                // 2. جملة SQL المحدثة (تتضمن جميع الأعمدة المطلوبة في جدولك)
                // تم استبعاد ShipmentID لأن القاعدة تولده تلقائياً
                string sql = @"INSERT INTO Shipments 
            (Status, ShipmentType, Weight, Price, Location, RegistrationDate, PaymentDate, IssueDate, CustomerID, EmployeeID, BranchID) 
            VALUES (@Status, @Type, @Weight, @Price, @Loc, @RegDate, @PayDate, @IssueDate, @CID, @EID, @BID)";

                SqlCommand cmd = new SqlCommand(sql, DatabaseHelper.con);

                // 3. ربط القيم من واجهتك
                cmd.Parameters.AddWithValue("@Status", cmbStatus.Text);
                cmd.Parameters.AddWithValue("@Type", cmbShipmentType.Text);
                cmd.Parameters.AddWithValue("@Weight", numWeight.Value);

                // تحويل السعر من نص إلى رقم
                decimal price = 0;
                decimal.TryParse(txtTotalAmount.Text, out price);
                cmd.Parameters.AddWithValue("@Price", price);

                cmd.Parameters.AddWithValue("@Loc", cmbDestinationBranch.Text);
                cmd.Parameters.AddWithValue("@RegDate", dtpRegistrationDate.Value);
                cmd.Parameters.AddWithValue("@PayDate", dtpPaymentDate.Value);

                // 4. معالجة الحقول الإجبارية التي سببت أخطاء
                cmd.Parameters.AddWithValue("@IssueDate", DateTime.Now); // حل مشكلة NULL في IssueDate

                // استبدل السطور القديمة بهذا التعديل
                cmd.Parameters.AddWithValue("@CID", DBNull.Value); // يرسل قيمة فارغة بدلاً من 1
                cmd.Parameters.AddWithValue("@EID", DBNull.Value);
                cmd.Parameters.AddWithValue("@BID", DBNull.Value);
                // 5. التنفيذ
                cmd.ExecuteNonQuery();

                MessageBox.Show("تم حفظ الشحنة بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 6. تفريغ الحقول بعد الحفظ
                ClearFields();
            }
            catch (Exception ex)
            {
                // عرض الخطأ بالتفصيل في حال حدوثه
                MessageBox.Show("حدث خطأ أثناء الحفظ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                DatabaseHelper.con.Close();
            }
        }

        private void btnPrint_Click_1(object sender, EventArgs e)
        {
            string invoice = "--- فاتورة شحنة جديدة ---\n";
            invoice += "رقم الشحنة: " + txtTrackingNum.Text + "\n";
            invoice += "المرسل: " + txtSenderName.Text + "\n";
            invoice += "المستلم: " + txtReceiverName.Text + "\n";
            invoice += "الوزن: " + numWeight.Value + " كجم\n";
            invoice += "الوجهة: " + cmbDestinationBranch.Text + "\n";
            invoice += "الإجمالي: " + txtTotalAmount.Text + " ريال\n";
            invoice += "تاريخ التسجيل: " + dtpRegistrationDate.Value.ToShortDateString();

            // عرض الفاتورة
            MessageBox.Show(invoice, "معاينة الفاتورة قبل الطباعة");
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void ClearFields()
        {
            // مسح صناديق النصوص
            txtTrackingNum.Clear();
            txtSenderName.Clear();
            txtSenderPhone.Clear();
            txtReceiverName.Clear();
            txtReceiverPhone.Clear();
            txtTotalAmount.Text = "0";
            cmbDestinationBranch.SelectedIndex = -1;
            // إعادة ضبط الوزن والقوائم
            numWeight.Value = 0;
            cmbShipmentType.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;

            // إعادة التاريخ لليوم الحالي
            dtpRegistrationDate.Value = DateTime.Now;

            txtTrackingNum.Focus();
        }
    }
}
