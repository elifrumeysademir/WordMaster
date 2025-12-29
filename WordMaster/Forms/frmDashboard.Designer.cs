namespace WordMaster.Forms
{
    partial class frmDashboard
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
            this.lblWelcome = new DevExpress.XtraEditors.LabelControl();
            this.lblStreak = new DevExpress.XtraEditors.LabelControl();
            this.lblLevel = new DevExpress.XtraEditors.LabelControl();
            this.lblDailyGoal = new DevExpress.XtraEditors.LabelControl();
            this.btnStartDaily = new DevExpress.XtraEditors.SimpleButton();
            this.btnSettings = new DevExpress.XtraEditors.SimpleButton();
            this.btnLogout = new DevExpress.XtraEditors.SimpleButton();
            this.chartProgress = new DevExpress.XtraCharts.ChartControl();
            ((System.ComponentModel.ISupportInitialize)(this.chartProgress)).BeginInit();
            this.SuspendLayout();
            // 
            // lblWelcome
            // 
            this.lblWelcome.Appearance.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblWelcome.Appearance.Options.UseFont = true;
            this.lblWelcome.Appearance.Options.UseTextOptions = true;
            this.lblWelcome.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblWelcome.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblWelcome.Location = new System.Drawing.Point(200, 50);
            this.lblWelcome.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(350, 60);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Hoş geldin, [Username]!";
            // 
            // lblStreak
            // 
            this.lblStreak.Appearance.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStreak.Appearance.Options.UseFont = true;
            this.lblStreak.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblStreak.Location = new System.Drawing.Point(150, 140);
            this.lblStreak.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblStreak.Name = "lblStreak";
            this.lblStreak.Size = new System.Drawing.Size(200, 50);
            this.lblStreak.TabIndex = 1;
            this.lblStreak.Text = "Günlük Seri: 0 🔥";
            // 
            // lblLevel
            // 
            this.lblLevel.Appearance.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblLevel.Appearance.Options.UseFont = true;
            this.lblLevel.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblLevel.Location = new System.Drawing.Point(380, 140);
            this.lblLevel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(200, 50);
            this.lblLevel.TabIndex = 2;
            this.lblLevel.Text = "Seviye: 1";
            // 
            // lblDailyGoal
            // 
            this.lblDailyGoal.Appearance.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDailyGoal.Appearance.Options.UseFont = true;
            this.lblDailyGoal.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblDailyGoal.Location = new System.Drawing.Point(150, 200);
            this.lblDailyGoal.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblDailyGoal.Name = "lblDailyGoal";
            this.lblDailyGoal.Size = new System.Drawing.Size(400, 50);
            this.lblDailyGoal.TabIndex = 3;
            this.lblDailyGoal.Text = "Günlük Hedef: 10 kelime";
            // 
            // btnStartDaily
            // 
            this.btnStartDaily.Appearance.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnStartDaily.Appearance.Options.UseFont = true;
            this.btnStartDaily.Location = new System.Drawing.Point(200, 280);
            this.btnStartDaily.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnStartDaily.Name = "btnStartDaily";
            this.btnStartDaily.Size = new System.Drawing.Size(350, 70);
            this.btnStartDaily.TabIndex = 4;
            this.btnStartDaily.Text = "Günlük Kelimeleri Başlat";
            this.btnStartDaily.Click += new System.EventHandler(this.btnStartDaily_Click);
            // 
            // btnSettings
            // 
            this.btnSettings.Location = new System.Drawing.Point(200, 520);
            this.btnSettings.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(350, 50);
            this.btnSettings.TabIndex = 5;
            this.btnSettings.Text = "Ayarlar";
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(200, 580);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(350, 50);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "Çıkış Yap";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // chartProgress
            // 
            this.chartProgress.Location = new System.Drawing.Point(100, 380);
            this.chartProgress.Name = "chartProgress";
            this.chartProgress.SeriesSerializable = new DevExpress.XtraCharts.Series[0];
            this.chartProgress.Size = new System.Drawing.Size(552, 120);
            this.chartProgress.TabIndex = 7;
            // 
            // frmDashboard
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(752, 653);
            this.Controls.Add(this.chartProgress);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.btnStartDaily);
            this.Controls.Add(this.lblDailyGoal);
            this.Controls.Add(this.lblLevel);
            this.Controls.Add(this.lblStreak);
            this.Controls.Add(this.lblWelcome);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximumSize = new System.Drawing.Size(770, 700);
            this.MinimumSize = new System.Drawing.Size(770, 700);
            this.Name = "frmDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WordMaster - Dashboard";
            ((System.ComponentModel.ISupportInitialize)(this.chartProgress)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion


        private DevExpress.XtraEditors.LabelControl lblWelcome;
        private DevExpress.XtraEditors.LabelControl lblStreak;
        private DevExpress.XtraEditors.LabelControl lblLevel;
        private DevExpress.XtraEditors.LabelControl lblDailyGoal;
        private DevExpress.XtraEditors.SimpleButton btnStartDaily;
        private DevExpress.XtraEditors.SimpleButton btnSettings;
        private DevExpress.XtraEditors.SimpleButton btnLogout;
        private DevExpress.XtraCharts.ChartControl chartProgress;
    }
}