namespace Shipment_Management_System
{
    partial class frmUpdateStatus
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmUpdateStatus));
            this.btnUpdate = new System.Windows.Forms.Button();
            this.lblCurrentInfo = new System.Windows.Forms.Label();
            this.cmbNewStatus = new System.Windows.Forms.ComboBox();
            this.cmbBranchUpdate = new System.Windows.Forms.ComboBox();
            this.gbSearch = new System.Windows.Forms.GroupBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearchTrack = new System.Windows.Forms.TextBox();
            this.lab = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlMainContainer = new System.Windows.Forms.Panel();
            this.gbAction = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gbSearch.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlMainContainer.SuspendLayout();
            this.gbAction.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.SlateGray;
            this.btnUpdate.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnUpdate.Location = new System.Drawing.Point(427, 29);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(84, 42);
            this.btnUpdate.TabIndex = 2;
            this.btnUpdate.Text = "تحديث";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // lblCurrentInfo
            // 
            this.lblCurrentInfo.BackColor = System.Drawing.Color.White;
            this.lblCurrentInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCurrentInfo.Location = new System.Drawing.Point(8, 10);
            this.lblCurrentInfo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCurrentInfo.Name = "lblCurrentInfo";
            this.lblCurrentInfo.Size = new System.Drawing.Size(524, 23);
            this.lblCurrentInfo.TabIndex = 3;
            this.lblCurrentInfo.Text = "اضغط زر البحث لعرض البيانات";
            this.lblCurrentInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCurrentInfo.Click += new System.EventHandler(this.lblCurrentInfo_Click);
            // 
            // cmbNewStatus
            // 
            this.cmbNewStatus.FormattingEnabled = true;
            this.cmbNewStatus.Items.AddRange(new object[] {
            "تم الإستلام",
            "في الطريق "});
            this.cmbNewStatus.Location = new System.Drawing.Point(263, 112);
            this.cmbNewStatus.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.cmbNewStatus.Name = "cmbNewStatus";
            this.cmbNewStatus.Size = new System.Drawing.Size(149, 31);
            this.cmbNewStatus.TabIndex = 4;
            this.cmbNewStatus.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // cmbBranchUpdate
            // 
            this.cmbBranchUpdate.FormattingEnabled = true;
            this.cmbBranchUpdate.Location = new System.Drawing.Point(65, 112);
            this.cmbBranchUpdate.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.cmbBranchUpdate.Name = "cmbBranchUpdate";
            this.cmbBranchUpdate.Size = new System.Drawing.Size(139, 31);
            this.cmbBranchUpdate.TabIndex = 5;
            // 
            // gbSearch
            // 
            this.gbSearch.Controls.Add(this.btnSearch);
            this.gbSearch.Controls.Add(this.txtSearchTrack);
            this.gbSearch.Controls.Add(this.lab);
            this.gbSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbSearch.ForeColor = System.Drawing.Color.Navy;
            this.gbSearch.Location = new System.Drawing.Point(8, 33);
            this.gbSearch.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.gbSearch.Name = "gbSearch";
            this.gbSearch.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.gbSearch.Size = new System.Drawing.Size(524, 142);
            this.gbSearch.TabIndex = 6;
            this.gbSearch.TabStop = false;
            this.gbSearch.Text = "البحث عن الشحنة";
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.White;
            this.btnSearch.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSearch.BackgroundImage")));
            this.btnSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Location = new System.Drawing.Point(215, 44);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(31, 32);
            this.btnSearch.TabIndex = 22;
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click_1);
            // 
            // txtSearchTrack
            // 
            this.txtSearchTrack.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.txtSearchTrack.Location = new System.Drawing.Point(215, 44);
            this.txtSearchTrack.MaxLength = 9;
            this.txtSearchTrack.Name = "txtSearchTrack";
            this.txtSearchTrack.Size = new System.Drawing.Size(258, 32);
            this.txtSearchTrack.TabIndex = 21;
            // 
            // lab
            // 
            this.lab.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.lab.Location = new System.Drawing.Point(161, 44);
            this.lab.Name = "lab";
            this.lab.Size = new System.Drawing.Size(48, 32);
            this.lab.TabIndex = 20;
            this.lab.Text = "بحث";
            this.lab.Click += new System.EventHandler(this.label9_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.Navy;
            this.pnlHeader.Controls.Add(this.label1);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(540, 65);
            this.pnlHeader.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(169, 22);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(193, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "تحديث مسار الشحنة";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // pnlMainContainer
            // 
            this.pnlMainContainer.BackColor = System.Drawing.Color.GhostWhite;
            this.pnlMainContainer.Controls.Add(this.gbAction);
            this.pnlMainContainer.Controls.Add(this.gbSearch);
            this.pnlMainContainer.Controls.Add(this.lblCurrentInfo);
            this.pnlMainContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainContainer.Location = new System.Drawing.Point(0, 65);
            this.pnlMainContainer.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pnlMainContainer.Name = "pnlMainContainer";
            this.pnlMainContainer.Padding = new System.Windows.Forms.Padding(8, 10, 8, 10);
            this.pnlMainContainer.Size = new System.Drawing.Size(540, 397);
            this.pnlMainContainer.TabIndex = 8;
            this.pnlMainContainer.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMainContainer_Paint);
            // 
            // gbAction
            // 
            this.gbAction.Controls.Add(this.label3);
            this.gbAction.Controls.Add(this.label2);
            this.gbAction.Controls.Add(this.btnUpdate);
            this.gbAction.Controls.Add(this.cmbBranchUpdate);
            this.gbAction.Controls.Add(this.cmbNewStatus);
            this.gbAction.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbAction.ForeColor = System.Drawing.Color.Navy;
            this.gbAction.Location = new System.Drawing.Point(8, 175);
            this.gbAction.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.gbAction.Name = "gbAction";
            this.gbAction.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.gbAction.Size = new System.Drawing.Size(524, 215);
            this.gbAction.TabIndex = 7;
            this.gbAction.TabStop = false;
            this.gbAction.Text = "تحديث الحالة";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(85, 82);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(106, 23);
            this.label3.TabIndex = 7;
            this.label3.Text = "قائمة الفروع";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(285, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(114, 23);
            this.label2.TabIndex = 6;
            this.label2.Text = "قائمة الحالات";
            // 
            // frmUpdateStatus
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(540, 462);
            this.Controls.Add(this.pnlMainContainer);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "frmUpdateStatus";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "واجهة تحديث الحالة";
            this.Load += new System.EventHandler(this.frmUpdateStatus_Load);
            this.gbSearch.ResumeLayout(false);
            this.gbSearch.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlMainContainer.ResumeLayout(false);
            this.gbAction.ResumeLayout(false);
            this.gbAction.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Label lblCurrentInfo;
        private System.Windows.Forms.ComboBox cmbNewStatus;
        private System.Windows.Forms.ComboBox cmbBranchUpdate;
        private System.Windows.Forms.GroupBox gbSearch;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlMainContainer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbAction;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtSearchTrack;
        private System.Windows.Forms.Label lab;
    }
}