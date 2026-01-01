namespace WordMaster.Forms
{
    partial class frmQuiz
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
            this.pnlTop = new DevExpress.XtraEditors.PanelControl();
            this.lblScore = new DevExpress.XtraEditors.LabelControl();
            this.lblProgress = new DevExpress.XtraEditors.LabelControl();
            this.btnClose = new DevExpress.XtraEditors.SimpleButton();
            
            this.pnlCenter = new DevExpress.XtraEditors.PanelControl();
            this.lblQuestion = new DevExpress.XtraEditors.LabelControl();
            this.lblWord = new DevExpress.XtraEditors.LabelControl();
            this.lblFeedback = new DevExpress.XtraEditors.LabelControl();
            
            this.pnlMultipleChoice = new DevExpress.XtraEditors.PanelControl();
            this.btnOpt1 = new DevExpress.XtraEditors.SimpleButton();
            this.btnOpt2 = new DevExpress.XtraEditors.SimpleButton();
            this.btnOpt3 = new DevExpress.XtraEditors.SimpleButton();
            this.btnOpt4 = new DevExpress.XtraEditors.SimpleButton();

            this.pnlTyping = new DevExpress.XtraEditors.PanelControl();
            this.txtAnswer = new DevExpress.XtraEditors.TextEdit();
            this.btnCheck = new DevExpress.XtraEditors.SimpleButton();

            this.pnlVoice = new DevExpress.XtraEditors.PanelControl();
            this.btnMic = new DevExpress.XtraEditors.SimpleButton();
            this.lblStatus = new DevExpress.XtraEditors.LabelControl();

            this.btnNext = new DevExpress.XtraEditors.SimpleButton();

            ((System.ComponentModel.ISupportInitialize)(this.pnlTop)).BeginInit();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlCenter)).BeginInit();
            this.pnlCenter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlMultipleChoice)).BeginInit();
            this.pnlMultipleChoice.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlTyping)).BeginInit();
            this.pnlTyping.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtAnswer.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlVoice)).BeginInit();
            this.pnlVoice.SuspendLayout();
            this.SuspendLayout();

            // 
            // frmQuiz
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(770, 700);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.pnlVoice);
            this.Controls.Add(this.pnlTyping);
            this.Controls.Add(this.pnlMultipleChoice);
            this.Controls.Add(this.pnlCenter);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmQuiz";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quiz";
            this.Load += new System.EventHandler(this.frmQuiz_Load);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(229)))), ((int)(((byte)(245))))); // #F3E5F5 Light Purple

            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.btnClose);
            this.pnlTop.Controls.Add(this.lblProgress);
            this.pnlTop.Controls.Add(this.lblScore);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(770, 60);
            this.pnlTop.TabIndex = 0;
            this.pnlTop.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(27)))), ((int)(((byte)(154))))); // #6A1B9A Dark Purple
            this.pnlTop.Appearance.Options.UseBackColor = true;
            this.pnlTop.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(730, 15);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(30, 30);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "X";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // 
            // lblScore
            // 
            this.lblScore.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblScore.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblScore.Location = new System.Drawing.Point(20, 20);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(55, 21);
            this.lblScore.TabIndex = 1;
            this.lblScore.Text = "Puan: 0";

            // 
            // lblProgress
            // 
            this.lblProgress.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblProgress.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblProgress.Location = new System.Drawing.Point(350, 20);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new System.Drawing.Size(32, 21);
            this.lblProgress.TabIndex = 2;
            this.lblProgress.Text = "1 / 10";

            // 
            // pnlCenter
            // 
            this.pnlCenter.Controls.Add(this.lblFeedback);
            this.pnlCenter.Controls.Add(this.lblWord);
            this.pnlCenter.Controls.Add(this.lblQuestion);
            this.pnlCenter.Location = new System.Drawing.Point(50, 80);
            this.pnlCenter.Name = "pnlCenter";
            this.pnlCenter.Size = new System.Drawing.Size(670, 150);
            this.pnlCenter.TabIndex = 1;
            this.pnlCenter.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlCenter.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.pnlCenter.Appearance.Options.UseBackColor = true;

            // 
            // lblQuestion
            // 
            this.lblQuestion.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblQuestion.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblQuestion.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblQuestion.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblQuestion.Location = new System.Drawing.Point(0, 0);
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.Size = new System.Drawing.Size(670, 30);
            this.lblQuestion.TabIndex = 0;
            this.lblQuestion.Text = "Soru metni buraya";

            // 
            // lblWord
            // 
            this.lblWord.Appearance.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblWord.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(27)))), ((int)(((byte)(154)))));
            this.lblWord.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblWord.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblWord.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblWord.Location = new System.Drawing.Point(0, 30);
            this.lblWord.Name = "lblWord";
            this.lblWord.Size = new System.Drawing.Size(670, 70);
            this.lblWord.TabIndex = 1;
            this.lblWord.Text = "WORD";

            // 
            // lblFeedback
            // 
            this.lblFeedback.Appearance.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblFeedback.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblFeedback.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblFeedback.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblFeedback.Location = new System.Drawing.Point(0, 110);
            this.lblFeedback.Name = "lblFeedback";
            this.lblFeedback.Size = new System.Drawing.Size(670, 40);
            this.lblFeedback.TabIndex = 2;
            this.lblFeedback.Text = "";

            // 
            // pnlMultipleChoice
            // 
            this.pnlMultipleChoice.Controls.Add(this.btnOpt4);
            this.pnlMultipleChoice.Controls.Add(this.btnOpt3);
            this.pnlMultipleChoice.Controls.Add(this.btnOpt2);
            this.pnlMultipleChoice.Controls.Add(this.btnOpt1);
            this.pnlMultipleChoice.Location = new System.Drawing.Point(50, 250);
            this.pnlMultipleChoice.Name = "pnlMultipleChoice";
            this.pnlMultipleChoice.Size = new System.Drawing.Size(670, 250);
            this.pnlMultipleChoice.TabIndex = 2;
            this.pnlMultipleChoice.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlMultipleChoice.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.pnlMultipleChoice.Appearance.Options.UseBackColor = true;

            // 
            // btnOpt1
            // 
            this.btnOpt1.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnOpt1.Location = new System.Drawing.Point(20, 20);
            this.btnOpt1.Name = "btnOpt1";
            this.btnOpt1.Size = new System.Drawing.Size(300, 50);
            this.btnOpt1.TabIndex = 0;
            this.btnOpt1.Text = "Option 1";

            // 
            // btnOpt2
            // 
            this.btnOpt2.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnOpt2.Location = new System.Drawing.Point(340, 20);
            this.btnOpt2.Name = "btnOpt2";
            this.btnOpt2.Size = new System.Drawing.Size(300, 50);
            this.btnOpt2.TabIndex = 1;
            this.btnOpt2.Text = "Option 2";

            // 
            // btnOpt3
            // 
            this.btnOpt3.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnOpt3.Location = new System.Drawing.Point(20, 90);
            this.btnOpt3.Name = "btnOpt3";
            this.btnOpt3.Size = new System.Drawing.Size(300, 50);
            this.btnOpt3.TabIndex = 2;
            this.btnOpt3.Text = "Option 3";

            // 
            // btnOpt4
            // 
            this.btnOpt4.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnOpt4.Location = new System.Drawing.Point(340, 90);
            this.btnOpt4.Name = "btnOpt4";
            this.btnOpt4.Size = new System.Drawing.Size(300, 50);
            this.btnOpt4.TabIndex = 3;
            this.btnOpt4.Text = "Option 4";

            // 
            // pnlTyping
            // 
            this.pnlTyping.Controls.Add(this.btnCheck);
            this.pnlTyping.Controls.Add(this.txtAnswer);
            this.pnlTyping.Location = new System.Drawing.Point(50, 250);
            this.pnlTyping.Name = "pnlTyping";
            this.pnlTyping.Size = new System.Drawing.Size(670, 250);
            this.pnlTyping.TabIndex = 3;
            this.pnlTyping.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlTyping.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.pnlTyping.Appearance.Options.UseBackColor = true;
            this.pnlTyping.Visible = false;

            // 
            // txtAnswer
            // 
            this.txtAnswer.Location = new System.Drawing.Point(135, 50);
            this.txtAnswer.Name = "txtAnswer";
            this.txtAnswer.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.txtAnswer.Properties.AutoHeight = false;
            this.txtAnswer.Size = new System.Drawing.Size(400, 40);
            this.txtAnswer.TabIndex = 0;

            // 
            // btnCheck
            // 
            this.btnCheck.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCheck.Location = new System.Drawing.Point(235, 110);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(200, 40);
            this.btnCheck.TabIndex = 1;
            this.btnCheck.Text = "KONTROL ET";
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);

            // 
            // pnlVoice
            // 
            this.pnlVoice.Controls.Add(this.lblStatus);
            this.pnlVoice.Controls.Add(this.btnMic);
            this.pnlVoice.Location = new System.Drawing.Point(50, 250);
            this.pnlVoice.Name = "pnlVoice";
            this.pnlVoice.Size = new System.Drawing.Size(670, 250);
            this.pnlVoice.TabIndex = 4;
            this.pnlVoice.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlVoice.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.pnlVoice.Appearance.Options.UseBackColor = true;
            this.pnlVoice.Visible = false;

            // 
            // btnMic
            // 
            this.btnMic.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
            // PlaceHolder image or text if no image
            this.btnMic.Text = "🎙"; 
            this.btnMic.Appearance.Font = new System.Drawing.Font("Segoe UI", 30F);
            this.btnMic.Location = new System.Drawing.Point(285, 50);
            this.btnMic.Name = "btnMic";
            this.btnMic.Size = new System.Drawing.Size(100, 100);
            this.btnMic.TabIndex = 0;
            this.btnMic.Click += new System.EventHandler(this.btnMic_Click);
            this.btnMic.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnMic.Appearance.BackColor = System.Drawing.Color.White;
            this.btnMic.Appearance.Options.UseBackColor = true;

            // 
            // lblStatus
            // 
            this.lblStatus.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStatus.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblStatus.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblStatus.Location = new System.Drawing.Point(0, 160);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(670, 20);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Hazır...";

            // 
            // btnNext
            // 
            this.btnNext.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnNext.Location = new System.Drawing.Point(285, 550);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(200, 50);
            this.btnNext.TabIndex = 5;
            this.btnNext.Text = "SONRAKİ";
            this.btnNext.Enabled = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);

            ((System.ComponentModel.ISupportInitialize)(this.pnlTop)).EndInit();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlCenter)).EndInit();
            this.pnlCenter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlMultipleChoice)).EndInit();
            this.pnlMultipleChoice.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlTyping)).EndInit();
            this.pnlTyping.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtAnswer.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlVoice)).EndInit();
            this.pnlVoice.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlTop;
        private DevExpress.XtraEditors.SimpleButton btnClose;
        private DevExpress.XtraEditors.LabelControl lblScore;
        private DevExpress.XtraEditors.LabelControl lblProgress;
        
        private DevExpress.XtraEditors.PanelControl pnlCenter;
        private DevExpress.XtraEditors.LabelControl lblQuestion;
        private DevExpress.XtraEditors.LabelControl lblWord;
        private DevExpress.XtraEditors.LabelControl lblFeedback;

        private DevExpress.XtraEditors.PanelControl pnlMultipleChoice;
        private DevExpress.XtraEditors.SimpleButton btnOpt1;
        private DevExpress.XtraEditors.SimpleButton btnOpt2;
        private DevExpress.XtraEditors.SimpleButton btnOpt3;
        private DevExpress.XtraEditors.SimpleButton btnOpt4;

        private DevExpress.XtraEditors.PanelControl pnlTyping;
        private DevExpress.XtraEditors.TextEdit txtAnswer;
        private DevExpress.XtraEditors.SimpleButton btnCheck;

        private DevExpress.XtraEditors.PanelControl pnlVoice;
        private DevExpress.XtraEditors.SimpleButton btnMic;
        private DevExpress.XtraEditors.LabelControl lblStatus;

        private DevExpress.XtraEditors.SimpleButton btnNext;
    }
}
