namespace Shipment_Management_System
{
    partial class frmCustomerPortal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCustomerPortal));
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblLocation = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnTrack = new System.Windows.Forms.Button();
            this.txtTrackID = new System.Windows.Forms.TextBox();
            this.labe = new System.Windows.Forms.Label();
            this.pnlResultContainer = new System.Windows.Forms.Panel();
            this.lblLastUpdate = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.pnlResultContainer.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Times New Roman", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(211, 37);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(221, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "نظام تتبع الشحنات الذكي";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStatus.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.Blue;
            this.lblStatus.Location = new System.Drawing.Point(0, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(607, 29);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "الحالة";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblStatus.Visible = false;
            // 
            // lblLocation
            // 
            this.lblLocation.Location = new System.Drawing.Point(220, 85);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(163, 23);
            this.lblLocation.TabIndex = 2;
            this.lblLocation.Text = "الموقع الحالي";
            this.lblLocation.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLocation.Visible = false;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Blue;
            this.panel1.Controls.Add(this.lblTitle);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(607, 100);
            this.panel1.TabIndex = 5;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnTrack);
            this.groupBox1.Controls.Add(this.txtTrackID);
            this.groupBox1.Controls.Add(this.labe);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(0, 100);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(607, 100);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "جزء البحث";
            // 
            // btnTrack
            // 
            this.btnTrack.BackColor = System.Drawing.Color.White;
            this.btnTrack.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnTrack.BackgroundImage")));
            this.btnTrack.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnTrack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTrack.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnTrack.Location = new System.Drawing.Point(192, 39);
            this.btnTrack.Name = "btnTrack";
            this.btnTrack.Size = new System.Drawing.Size(31, 32);
            this.btnTrack.TabIndex = 25;
            this.btnTrack.UseVisualStyleBackColor = false;
            this.btnTrack.Click += new System.EventHandler(this.btnTrack_Click);
            // 
            // txtTrackID
            // 
            this.txtTrackID.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.txtTrackID.Location = new System.Drawing.Point(192, 39);
            this.txtTrackID.MaxLength = 9;
            this.txtTrackID.Name = "txtTrackID";
            this.txtTrackID.Size = new System.Drawing.Size(258, 32);
            this.txtTrackID.TabIndex = 24;
            // 
            // labe
            // 
            this.labe.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.labe.Location = new System.Drawing.Point(138, 39);
            this.labe.Name = "labe";
            this.labe.Size = new System.Drawing.Size(48, 32);
            this.labe.TabIndex = 23;
            this.labe.Text = "بحث";
            // 
            // pnlResultContainer
            // 
            this.pnlResultContainer.Controls.Add(this.lblLastUpdate);
            this.pnlResultContainer.Controls.Add(this.lblStatus);
            this.pnlResultContainer.Controls.Add(this.lblLocation);
            this.pnlResultContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlResultContainer.Location = new System.Drawing.Point(0, 200);
            this.pnlResultContainer.Name = "pnlResultContainer";
            this.pnlResultContainer.Size = new System.Drawing.Size(607, 262);
            this.pnlResultContainer.TabIndex = 7;
            // 
            // lblLastUpdate
            // 
            this.lblLastUpdate.Location = new System.Drawing.Point(220, 129);
            this.lblLastUpdate.Name = "lblLastUpdate";
            this.lblLastUpdate.Size = new System.Drawing.Size(158, 23);
            this.lblLastUpdate.TabIndex = 3;
            this.lblLastUpdate.Text = "تاريخ اخر تحديث";
            this.lblLastUpdate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLastUpdate.Visible = false;
            // 
            // frmCustomerPortal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(607, 462);
            this.Controls.Add(this.pnlResultContainer);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "frmCustomerPortal";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "واجهة استعلام العميل";
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.pnlResultContainer.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnTrack;
        private System.Windows.Forms.TextBox txtTrackID;
        private System.Windows.Forms.Label labe;
        private System.Windows.Forms.Panel pnlResultContainer;
        private System.Windows.Forms.Label lblLastUpdate;
    }
}