namespace CurrencyConverter
{
    partial class MainForm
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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.btnFavorites = new System.Windows.Forms.Button();
            this.btnConvert = new System.Windows.Forms.Button();
            this.btnRates = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.lblAppName = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlConvertCard = new System.Windows.Forms.Panel();
            this.lblConvertTitle = new System.Windows.Forms.Label();
            this.pnlHistoryCard = new System.Windows.Forms.Panel();
            this.lblHistoryTitle = new System.Windows.Forms.Label();
            this.pnlRatesCard = new System.Windows.Forms.Panel();
            this.lblRatesTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlConvertCard.SuspendLayout();
            this.pnlHistoryCard.SuspendLayout();
            this.pnlRatesCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnHistory);
            this.pnlSidebar.Controls.Add(this.btnFavorites);
            this.pnlSidebar.Controls.Add(this.btnConvert);
            this.pnlSidebar.Controls.Add(this.btnRates);
            this.pnlSidebar.Controls.Add(this.btnHome);
            this.pnlSidebar.Controls.Add(this.lblAppName);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSidebar.Location = new System.Drawing.Point(823, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(230, 699);
            this.pnlSidebar.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.Location = new System.Drawing.Point(38, 391);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(155, 36);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "تسجيل الخروج";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnHistory
            // 
            this.btnHistory.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHistory.Location = new System.Drawing.Point(34, 321);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(159, 39);
            this.btnHistory.TabIndex = 5;
            this.btnHistory.Text = "التحليل التاريخي";
            this.btnHistory.UseVisualStyleBackColor = true;
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // btnFavorites
            // 
            this.btnFavorites.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFavorites.Location = new System.Drawing.Point(34, 259);
            this.btnFavorites.Name = "btnFavorites";
            this.btnFavorites.Size = new System.Drawing.Size(159, 35);
            this.btnFavorites.TabIndex = 4;
            this.btnFavorites.Text = "المفضلة";
            this.btnFavorites.UseVisualStyleBackColor = true;
            this.btnFavorites.Click += new System.EventHandler(this.btnFavorites_Click);
            // 
            // btnConvert
            // 
            this.btnConvert.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConvert.Location = new System.Drawing.Point(38, 198);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(155, 33);
            this.btnConvert.TabIndex = 3;
            this.btnConvert.Text = " تحويل العملات";
            this.btnConvert.UseVisualStyleBackColor = true;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);
            // 
            // btnRates
            // 
            this.btnRates.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRates.Location = new System.Drawing.Point(38, 132);
            this.btnRates.Name = "btnRates";
            this.btnRates.Size = new System.Drawing.Size(155, 36);
            this.btnRates.TabIndex = 2;
            this.btnRates.Text = "اسعار العملات";
            this.btnRates.UseVisualStyleBackColor = true;
            this.btnRates.Click += new System.EventHandler(this.btnRates_Click);
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.White;
            this.btnHome.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHome.Location = new System.Drawing.Point(72, 82);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(92, 30);
            this.btnHome.TabIndex = 1;
            this.btnHome.Text = "الرئيسية";
            this.btnHome.UseVisualStyleBackColor = false;
            // 
            // lblAppName
            // 
            this.lblAppName.AutoSize = true;
            this.lblAppName.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppName.ForeColor = System.Drawing.SystemColors.Window;
            this.lblAppName.Location = new System.Drawing.Point(12, 24);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(196, 28);
            this.lblAppName.TabIndex = 0;
            this.lblAppName.Text = "نظام تحويل العملات";
            this.lblAppName.Click += new System.EventHandler(this.lblAppName_Click);
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(242)))), ((int)(((byte)(248)))));
            this.pnlContent.Controls.Add(this.pnlConvertCard);
            this.pnlContent.Controls.Add(this.pnlHistoryCard);
            this.pnlContent.Controls.Add(this.pnlRatesCard);
            this.pnlContent.Controls.Add(this.lblDescription);
            this.pnlContent.Controls.Add(this.lblWelcome);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(823, 699);
            this.pnlContent.TabIndex = 1;
            this.pnlContent.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlContent_Paint);
            // 
            // pnlConvertCard
            // 
            this.pnlConvertCard.BackColor = System.Drawing.Color.White;
            this.pnlConvertCard.Controls.Add(this.lblConvertTitle);
            this.pnlConvertCard.Location = new System.Drawing.Point(294, 223);
            this.pnlConvertCard.Name = "pnlConvertCard";
            this.pnlConvertCard.Size = new System.Drawing.Size(212, 150);
            this.pnlConvertCard.TabIndex = 0;
            // 
            // lblConvertTitle
            // 
            this.lblConvertTitle.AutoSize = true;
            this.lblConvertTitle.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConvertTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.lblConvertTitle.Location = new System.Drawing.Point(32, 58);
            this.lblConvertTitle.Name = "lblConvertTitle";
            this.lblConvertTitle.Size = new System.Drawing.Size(150, 24);
            this.lblConvertTitle.TabIndex = 1;
            this.lblConvertTitle.Text = "تحويل العملات ";
            // 
            // pnlHistoryCard
            // 
            this.pnlHistoryCard.BackColor = System.Drawing.Color.White;
            this.pnlHistoryCard.Controls.Add(this.lblHistoryTitle);
            this.pnlHistoryCard.Location = new System.Drawing.Point(569, 223);
            this.pnlHistoryCard.Name = "pnlHistoryCard";
            this.pnlHistoryCard.Size = new System.Drawing.Size(210, 150);
            this.pnlHistoryCard.TabIndex = 0;
            // 
            // lblHistoryTitle
            // 
            this.lblHistoryTitle.AutoSize = true;
            this.lblHistoryTitle.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHistoryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.lblHistoryTitle.Location = new System.Drawing.Point(26, 58);
            this.lblHistoryTitle.Name = "lblHistoryTitle";
            this.lblHistoryTitle.Size = new System.Drawing.Size(166, 24);
            this.lblHistoryTitle.TabIndex = 0;
            this.lblHistoryTitle.Text = "التحليل التاريخي";
            // 
            // pnlRatesCard
            // 
            this.pnlRatesCard.BackColor = System.Drawing.Color.White;
            this.pnlRatesCard.Controls.Add(this.lblRatesTitle);
            this.pnlRatesCard.Location = new System.Drawing.Point(42, 223);
            this.pnlRatesCard.Name = "pnlRatesCard";
            this.pnlRatesCard.Size = new System.Drawing.Size(217, 150);
            this.pnlRatesCard.TabIndex = 2;
            // 
            // lblRatesTitle
            // 
            this.lblRatesTitle.AutoSize = true;
            this.lblRatesTitle.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRatesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.lblRatesTitle.Location = new System.Drawing.Point(44, 58);
            this.lblRatesTitle.Name = "lblRatesTitle";
            this.lblRatesTitle.Size = new System.Drawing.Size(144, 24);
            this.lblRatesTitle.TabIndex = 0;
            this.lblRatesTitle.Text = "اسعار العملات";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblDescription.Location = new System.Drawing.Point(195, 139);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(450, 22);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "إدارة أسعار العملات وتحويل المبالغ ومتابعة التغيرات التاريخية";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Tahoma", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.lblWelcome.Location = new System.Drawing.Point(34, 52);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(569, 45);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "أهلاً بك في نظام تحويل العملات";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1053, 699);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "MainForm";
            this.Text = "الرئيسية - نظام تحويل العملات";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.pnlConvertCard.ResumeLayout(false);
            this.pnlConvertCard.PerformLayout();
            this.pnlHistoryCard.ResumeLayout(false);
            this.pnlHistoryCard.PerformLayout();
            this.pnlRatesCard.ResumeLayout(false);
            this.pnlRatesCard.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Button btnFavorites;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Button btnRates;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Panel pnlConvertCard;
        private System.Windows.Forms.Panel pnlHistoryCard;
        private System.Windows.Forms.Panel pnlRatesCard;
        private System.Windows.Forms.Label lblConvertTitle;
        private System.Windows.Forms.Label lblHistoryTitle;
        private System.Windows.Forms.Label lblRatesTitle;
    }
}