namespace WordMaster.Forms
{
    partial class frmSettings
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new DevExpress.XtraEditors.LabelControl();
            this.lblDailyGoal = new DevExpress.XtraEditors.LabelControl();
            this.txtDailyGoal = new DevExpress.XtraEditors.TextEdit();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            this.btnClose = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.txtDailyGoal.Properties)).BeginInit();
            this.SuspendLayout();

            // 
            // lblTitle
            // 
            this.lblTitle.Appearance.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(27)))), ((int)(((byte)(154)))));
            this.lblTitle.Location = new System.Drawing.Point(135, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(89, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "AYARLAR";

            // 
            // lblDailyGoal
            // 
            this.lblDailyGoal.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblDailyGoal.Location = new System.Drawing.Point(50, 100);
            this.lblDailyGoal.Name = "lblDailyGoal";
            this.lblDailyGoal.Size = new System.Drawing.Size(149, 21);
            this.lblDailyGoal.TabIndex = 1;
            this.lblDailyGoal.Text = "Günlük Kelime Hedefi:";

            // 
            // txtDailyGoal
            // 
            this.txtDailyGoal.Location = new System.Drawing.Point(210, 97);
            this.txtDailyGoal.Name = "txtDailyGoal";
            this.txtDailyGoal.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtDailyGoal.Size = new System.Drawing.Size(100, 28);
            this.txtDailyGoal.TabIndex = 2;

            // 
            // btnSave
            // 
            this.btnSave.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(100, 180);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(150, 40);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "KAYDET";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(330, 10);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(30, 30);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "X";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // 
            // frmSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(229)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(370, 270);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtDailyGoal);
            this.Controls.Add(this.lblDailyGoal);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmSettings";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ayarlar";
            this.Load += new System.EventHandler(this.frmSettings_Load);
            ((System.ComponentModel.ISupportInitialize)(this.txtDailyGoal.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblTitle;
        private DevExpress.XtraEditors.LabelControl lblDailyGoal;
        private DevExpress.XtraEditors.TextEdit txtDailyGoal;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnClose;
    }
}
