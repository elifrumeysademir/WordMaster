namespace WordMaster.Forms
{
    partial class frmDailyWords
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
            this.progressBar = new DevExpress.XtraEditors.ProgressBarControl();
            this.panelFront = new DevExpress.XtraEditors.PanelControl();
            this.pictureSound = new System.Windows.Forms.PictureBox();
            this.lblEnglish = new DevExpress.XtraEditors.LabelControl();
            this.panelBack = new DevExpress.XtraEditors.PanelControl();
            this.lblTurkish = new DevExpress.XtraEditors.LabelControl();
            this.lblExample = new DevExpress.XtraEditors.LabelControl();
            this.btnNext = new DevExpress.XtraEditors.SimpleButton();
            this.btnStartQuiz = new DevExpress.XtraEditors.SimpleButton();
            this.btnBack = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.progressBar.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelFront)).BeginInit();
            this.panelFront.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureSound)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelBack)).BeginInit();
            this.panelBack.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Appearance.Font = new System.Drawing.Font("Book Antiqua", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Appearance.ForeColor = System.Drawing.Color.Indigo;
            this.lblTitle.Appearance.Options.UseFont = true;
            this.lblTitle.Appearance.Options.UseForeColor = true;
            this.lblTitle.Appearance.Options.UseTextOptions = true;
            this.lblTitle.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblTitle.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTitle.Location = new System.Drawing.Point(150, 50);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(450, 60);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Günlük Kelimeler";
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(150, 120);
            this.progressBar.Name = "progressBar";
            this.progressBar.Properties.Maximum = 20;
            this.progressBar.Properties.ShowTitle = true;
            this.progressBar.Size = new System.Drawing.Size(450, 30);
            this.progressBar.TabIndex = 1;
            // 
            // panelFront
            // 
            this.panelFront.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.panelFront.Appearance.Options.UseBackColor = true;
            this.panelFront.Controls.Add(this.pictureSound);
            this.panelFront.Controls.Add(this.lblEnglish);
            this.panelFront.Location = new System.Drawing.Point(225, 170);
            this.panelFront.Name = "panelFront";
            this.panelFront.Size = new System.Drawing.Size(300, 400);
            this.panelFront.TabIndex = 2;
            this.panelFront.Click += new System.EventHandler(this.panelFront_Click);
            // 
            // pictureSound
            // 
            this.pictureSound.BackColor = System.Drawing.Color.Transparent;
            this.pictureSound.Location = new System.Drawing.Point(390, 10);
            this.pictureSound.Name = "pictureSound";
            this.pictureSound.Size = new System.Drawing.Size(40, 40);
            this.pictureSound.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureSound.TabIndex = 6;
            this.pictureSound.TabStop = false;
            this.pictureSound.Click += new System.EventHandler(this.pictureSound_Click);
            // 
            // lblEnglish
            // 
            this.lblEnglish.Appearance.Font = new System.Drawing.Font("Microsoft PhagsPa", 28.2F, System.Drawing.FontStyle.Bold);
            this.lblEnglish.Appearance.Options.UseFont = true;
            this.lblEnglish.Appearance.Options.UseTextOptions = true;
            this.lblEnglish.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblEnglish.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblEnglish.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEnglish.Location = new System.Drawing.Point(2, 2);
            this.lblEnglish.Name = "lblEnglish";
            this.lblEnglish.Size = new System.Drawing.Size(296, 396);
            this.lblEnglish.TabIndex = 7;
            this.lblEnglish.Text = "Word";
            this.lblEnglish.Click += new System.EventHandler(this.panelFront_Click);
            // 
            // panelBack
            // 
            this.panelBack.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panelBack.Appearance.Options.UseBackColor = true;
            this.panelBack.Controls.Add(this.lblTurkish);
            this.panelBack.Controls.Add(this.lblExample);
            this.panelBack.Location = new System.Drawing.Point(225, 170);
            this.panelBack.Name = "panelBack";
            this.panelBack.Size = new System.Drawing.Size(300, 400);
            this.panelBack.TabIndex = 3;
            this.panelBack.Visible = false;
            this.panelBack.Click += new System.EventHandler(this.panelBack_Click);
            // 
            // lblTurkish
            // 
            this.lblTurkish.Appearance.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.lblTurkish.Appearance.Options.UseFont = true;
            this.lblTurkish.Appearance.Options.UseTextOptions = true;
            this.lblTurkish.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblTurkish.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTurkish.Location = new System.Drawing.Point(50, 50);
            this.lblTurkish.Name = "lblTurkish";
            this.lblTurkish.Size = new System.Drawing.Size(350, 50);
            this.lblTurkish.TabIndex = 0;
            this.lblTurkish.Text = "Anlamı";
            this.lblTurkish.Click += new System.EventHandler(this.panelBack_Click);
            // 
            // lblExample
            // 
            this.lblExample.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Italic);
            this.lblExample.Appearance.Options.UseFont = true;
            this.lblExample.Appearance.Options.UseTextOptions = true;
            this.lblExample.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblExample.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblExample.Location = new System.Drawing.Point(30, 130);
            this.lblExample.Name = "lblExample";
            this.lblExample.Size = new System.Drawing.Size(390, 120);
            this.lblExample.TabIndex = 1;
            this.lblExample.Text = "Örnek Cümle";
            this.lblExample.Click += new System.EventHandler(this.panelBack_Click);
            // 
            // btnNext
            // 
            this.btnNext.Location = new System.Drawing.Point(400, 590);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(200, 50);
            this.btnNext.TabIndex = 4;
            this.btnNext.Text = "Sıradaki Kelime";
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnStartQuiz
            // 
            this.btnStartQuiz.Location = new System.Drawing.Point(150, 590);
            this.btnStartQuiz.Name = "btnStartQuiz";
            this.btnStartQuiz.Size = new System.Drawing.Size(200, 50);
            this.btnStartQuiz.TabIndex = 5;
            this.btnStartQuiz.Text = "Quiz\'e Başla";
            this.btnStartQuiz.Click += new System.EventHandler(this.btnStartQuiz_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(12, 12);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 23);
            this.btnBack.TabIndex = 7;
            this.btnBack.Text = "Geri";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // frmDailyWords
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(752, 653);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnStartQuiz);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.panelBack);
            this.Controls.Add(this.panelFront);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximumSize = new System.Drawing.Size(770, 700);
            this.MinimumSize = new System.Drawing.Size(770, 700);
            this.Name = "frmDailyWords";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Daily Words";
            this.Load += new System.EventHandler(this.frmDailyWords_Load);
            ((System.ComponentModel.ISupportInitialize)(this.progressBar.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelFront)).EndInit();
            this.panelFront.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureSound)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelBack)).EndInit();
            this.panelBack.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblTitle;
        private DevExpress.XtraEditors.ProgressBarControl progressBar;
        private DevExpress.XtraEditors.PanelControl panelFront;
        private DevExpress.XtraEditors.PanelControl panelBack;
        private DevExpress.XtraEditors.LabelControl lblEnglish;
        private DevExpress.XtraEditors.LabelControl lblTurkish;
        private DevExpress.XtraEditors.LabelControl lblExample;
        private DevExpress.XtraEditors.SimpleButton btnNext;
        private DevExpress.XtraEditors.SimpleButton btnStartQuiz;
        private DevExpress.XtraEditors.SimpleButton btnBack;
        private System.Windows.Forms.PictureBox pictureSound;
    }
}