namespace CurrencyConverter
{
    partial class RatesForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.pnlDate = new System.Windows.Forms.Panel();
            this.btnLoadRates = new System.Windows.Forms.Button();
            this.btnImportJson = new System.Windows.Forms.Button();
            this.lblBase = new System.Windows.Forms.Label();
            this.dtpRateDate = new System.Windows.Forms.DateTimePicker();
            this.lblDate = new System.Windows.Forms.Label();
            this.dgvRates = new System.Windows.Forms.DataGridView();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlDate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.lblTitle.Location = new System.Drawing.Point(195, 27);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(266, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "اسعار العملات";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblDescription.Location = new System.Drawing.Point(161, 85);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(312, 22);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "عرض وإدارة أسعار العملات حسب التاريخ";
            // 
            // pnlDate
            // 
            this.pnlDate.BackColor = System.Drawing.Color.White;
            this.pnlDate.Controls.Add(this.btnLoadRates);
            this.pnlDate.Controls.Add(this.btnImportJson);
            this.pnlDate.Controls.Add(this.lblBase);
            this.pnlDate.Controls.Add(this.dtpRateDate);
            this.pnlDate.Controls.Add(this.lblDate);
            this.pnlDate.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.pnlDate.Location = new System.Drawing.Point(49, 133);
            this.pnlDate.Name = "pnlDate";
            this.pnlDate.Size = new System.Drawing.Size(582, 190);
            this.pnlDate.TabIndex = 2;
            // 
            // btnLoadRates
            // 
            this.btnLoadRates.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(181)))));
            this.btnLoadRates.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoadRates.ForeColor = System.Drawing.Color.White;
            this.btnLoadRates.Location = new System.Drawing.Point(101, 75);
            this.btnLoadRates.Name = "btnLoadRates";
            this.btnLoadRates.Size = new System.Drawing.Size(157, 47);
            this.btnLoadRates.TabIndex = 4;
            this.btnLoadRates.Text = "عرض الاسعار";
            this.btnLoadRates.UseVisualStyleBackColor = false;
            this.btnLoadRates.Click += new System.EventHandler(this.btnLoadRates_Click);
            // 
            // btnImportJson
            // 
            this.btnImportJson.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.btnImportJson.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImportJson.ForeColor = System.Drawing.Color.White;
            this.btnImportJson.Location = new System.Drawing.Point(309, 75);
            this.btnImportJson.Name = "btnImportJson";
            this.btnImportJson.Size = new System.Drawing.Size(173, 54);
            this.btnImportJson.TabIndex = 3;
            this.btnImportJson.Text = "استيراد ملف JSON";
            this.btnImportJson.UseVisualStyleBackColor = false;
            this.btnImportJson.Click += new System.EventHandler(this.btnImportJson_Click);
            // 
            // lblBase
            // 
            this.lblBase.AutoSize = true;
            this.lblBase.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBase.Location = new System.Drawing.Point(197, 148);
            this.lblBase.Name = "lblBase";
            this.lblBase.Size = new System.Drawing.Size(202, 22);
            this.lblBase.TabIndex = 2;
            this.lblBase.Text = "العملة الأساسية: USD";
            // 
            // dtpRateDate
            // 
            this.dtpRateDate.CustomFormat = "yyyy-MM-dd";
            this.dtpRateDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpRateDate.Location = new System.Drawing.Point(116, 27);
            this.dtpRateDate.Name = "dtpRateDate";
            this.dtpRateDate.Size = new System.Drawing.Size(200, 23);
            this.dtpRateDate.TabIndex = 1;
            this.dtpRateDate.ValueChanged += new System.EventHandler(this.dtpRateDate_ValueChanged_1);
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.Location = new System.Drawing.Point(359, 28);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(188, 22);
            this.lblDate.TabIndex = 0;
            this.lblDate.Text = " :تاريخ اسعار العملات";
            // 
            // dgvRates
            // 
            this.dgvRates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRates.BackgroundColor = System.Drawing.Color.White;
            this.dgvRates.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRates.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCode,
            this.colName,
            this.colRate});
            this.dgvRates.Location = new System.Drawing.Point(49, 375);
            this.dgvRates.Name = "dgvRates";
            this.dgvRates.RowHeadersVisible = false;
            this.dgvRates.RowHeadersWidth = 51;
            this.dgvRates.RowTemplate.Height = 26;
            this.dgvRates.Size = new System.Drawing.Size(569, 310);
            this.dgvRates.TabIndex = 3;
            // 
            // colCode
            // 
            this.colCode.HeaderText = " رمز العملة";
            this.colCode.MinimumWidth = 6;
            this.colCode.Name = "colCode";
            // 
            // colName
            // 
            this.colName.HeaderText = "اسم العملة";
            this.colName.MinimumWidth = 6;
            this.colName.Name = "colName";
            // 
            // colRate
            // 
            this.colRate.HeaderText = " سعر الصرف مقابل USD";
            this.colRate.MinimumWidth = 6;
            this.colRate.Name = "colRate";
            // 
            // RatesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(242)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(653, 699);
            this.Controls.Add(this.dgvRates);
            this.Controls.Add(this.pnlDate);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblTitle);
            this.Name = "RatesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "اسعار العملات";
            this.Load += new System.EventHandler(this.RatesForm_Load);
            this.pnlDate.ResumeLayout(false);
            this.pnlDate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel pnlDate;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblBase;
        private System.Windows.Forms.DateTimePicker dtpRateDate;
        private System.Windows.Forms.Button btnLoadRates;
        private System.Windows.Forms.Button btnImportJson;
        private System.Windows.Forms.DataGridView dgvRates;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRate;
    }
}