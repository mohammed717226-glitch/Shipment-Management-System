namespace Shipment_Management_System
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlSiderbar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnEmployees = new System.Windows.Forms.Button();
            this.btnBranches = new System.Windows.Forms.Button();
            this.btnOperationts = new System.Windows.Forms.Button();
            this.btnShipments = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlContainer = new System.Windows.Forms.Panel();
            this.pnlSiderbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSiderbar
            // 
            this.pnlSiderbar.BackColor = System.Drawing.Color.Teal;
            this.pnlSiderbar.Controls.Add(this.btnLogout);
            this.pnlSiderbar.Controls.Add(this.btnEmployees);
            this.pnlSiderbar.Controls.Add(this.btnBranches);
            this.pnlSiderbar.Controls.Add(this.btnOperationts);
            this.pnlSiderbar.Controls.Add(this.btnShipments);
            this.pnlSiderbar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSiderbar.Location = new System.Drawing.Point(0, 0);
            this.pnlSiderbar.Margin = new System.Windows.Forms.Padding(10);
            this.pnlSiderbar.Name = "pnlSiderbar";
            this.pnlSiderbar.Padding = new System.Windows.Forms.Padding(10);
            this.pnlSiderbar.Size = new System.Drawing.Size(200, 499);
            this.pnlSiderbar.TabIndex = 2;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(10, 390);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(20);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(180, 52);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "تسجل الدخول";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnEmployees
            // 
            this.btnEmployees.BackColor = System.Drawing.Color.Gray;
            this.btnEmployees.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEmployees.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnEmployees.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmployees.ForeColor = System.Drawing.Color.White;
            this.btnEmployees.Location = new System.Drawing.Point(10, 442);
            this.btnEmployees.Margin = new System.Windows.Forms.Padding(20);
            this.btnEmployees.Name = "btnEmployees";
            this.btnEmployees.Size = new System.Drawing.Size(180, 47);
            this.btnEmployees.TabIndex = 3;
            this.btnEmployees.Text = "إدارة الموظفين";
            this.btnEmployees.UseVisualStyleBackColor = false;
            this.btnEmployees.Click += new System.EventHandler(this.btnEmployees_Click);
            // 
            // btnBranches
            // 
            this.btnBranches.BackColor = System.Drawing.Color.Maroon;
            this.btnBranches.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBranches.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnBranches.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBranches.ForeColor = System.Drawing.Color.White;
            this.btnBranches.Location = new System.Drawing.Point(10, 104);
            this.btnBranches.Margin = new System.Windows.Forms.Padding(10);
            this.btnBranches.Name = "btnBranches";
            this.btnBranches.Size = new System.Drawing.Size(180, 48);
            this.btnBranches.TabIndex = 2;
            this.btnBranches.Text = "إدارة الفروع";
            this.btnBranches.UseVisualStyleBackColor = false;
            this.btnBranches.Click += new System.EventHandler(this.btnBranches_Click);
            // 
            // btnOperationts
            // 
            this.btnOperationts.BackColor = System.Drawing.Color.Navy;
            this.btnOperationts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOperationts.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnOperationts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOperationts.ForeColor = System.Drawing.Color.White;
            this.btnOperationts.Location = new System.Drawing.Point(10, 57);
            this.btnOperationts.Margin = new System.Windows.Forms.Padding(10);
            this.btnOperationts.Name = "btnOperationts";
            this.btnOperationts.Size = new System.Drawing.Size(180, 47);
            this.btnOperationts.TabIndex = 1;
            this.btnOperationts.Text = "تحديث الحالة";
            this.btnOperationts.UseVisualStyleBackColor = false;
            this.btnOperationts.Click += new System.EventHandler(this.btnOperationts_Click);
            // 
            // btnShipments
            // 
            this.btnShipments.BackColor = System.Drawing.Color.Green;
            this.btnShipments.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShipments.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnShipments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShipments.ForeColor = System.Drawing.Color.White;
            this.btnShipments.Location = new System.Drawing.Point(10, 10);
            this.btnShipments.Margin = new System.Windows.Forms.Padding(10);
            this.btnShipments.Name = "btnShipments";
            this.btnShipments.Size = new System.Drawing.Size(180, 47);
            this.btnShipments.TabIndex = 0;
            this.btnShipments.Text = "إضافة شحنة";
            this.btnShipments.UseVisualStyleBackColor = false;
            this.btnShipments.Click += new System.EventHandler(this.btnShipments_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(200, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(823, 57);
            this.pnlHeader.TabIndex = 3;
            // 
            // pnlContainer
            // 
            this.pnlContainer.BackColor = System.Drawing.Color.White;
            this.pnlContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContainer.Location = new System.Drawing.Point(200, 57);
            this.pnlContainer.Name = "pnlContainer";
            this.pnlContainer.Size = new System.Drawing.Size(823, 442);
            this.pnlContainer.TabIndex = 5;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1023, 499);
            this.Controls.Add(this.pnlContainer);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSiderbar);
            this.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.Name = "frmMain";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "القائمة الرئيسية";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.pnlSiderbar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSiderbar;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnEmployees;
        private System.Windows.Forms.Button btnBranches;
        private System.Windows.Forms.Button btnOperationts;
        private System.Windows.Forms.Button btnShipments;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlContainer;

    }
}