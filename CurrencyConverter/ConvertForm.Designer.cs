namespace CurrencyConverter
{
    partial class ConvertForm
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
            this.pnlConverter = new System.Windows.Forms.Panel();
            this.lblAmount = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.lblFromCurrency = new System.Windows.Forms.Label();
            this.cmbFromCurrency = new System.Windows.Forms.ComboBox();
            this.lblToCurrency = new System.Windows.Forms.Label();
            this.cmbToCurrency = new System.Windows.Forms.ComboBox();
            this.btnSwap = new System.Windows.Forms.Button();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpConvertDate = new System.Windows.Forms.DateTimePicker();
            this.btnConvert = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.pnlResult = new System.Windows.Forms.Panel();
            this.lblResultTitle = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblResultCurrency = new System.Windows.Forms.Label();
            this.pnlConverter.SuspendLayout();
            this.pnlResult.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.lblTitle.Location = new System.Drawing.Point(231, 6);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(267, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "تحويل العملات";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblDescription.Location = new System.Drawing.Point(193, 61);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(318, 22);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "حوّل أموالك بسهولة بين العملات المختلفة";
            this.lblDescription.Click += new System.EventHandler(this.lblDescription_Click);
            // 
            // pnlConverter
            // 
            this.pnlConverter.BackColor = System.Drawing.Color.White;
            this.pnlConverter.Controls.Add(this.btnClear);
            this.pnlConverter.Controls.Add(this.btnConvert);
            this.pnlConverter.Controls.Add(this.dtpConvertDate);
            this.pnlConverter.Controls.Add(this.lblDate);
            this.pnlConverter.Controls.Add(this.btnSwap);
            this.pnlConverter.Controls.Add(this.cmbToCurrency);
            this.pnlConverter.Controls.Add(this.lblToCurrency);
            this.pnlConverter.Controls.Add(this.cmbFromCurrency);
            this.pnlConverter.Controls.Add(this.lblFromCurrency);
            this.pnlConverter.Controls.Add(this.txtAmount);
            this.pnlConverter.Controls.Add(this.lblAmount);
            this.pnlConverter.Location = new System.Drawing.Point(47, 95);
            this.pnlConverter.Name = "pnlConverter";
            this.pnlConverter.Size = new System.Drawing.Size(655, 314);
            this.pnlConverter.TabIndex = 2;
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmount.ForeColor = System.Drawing.Color.Navy;
            this.lblAmount.Location = new System.Drawing.Point(369, 40);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(192, 24);
            this.lblAmount.TabIndex = 0;
            this.lblAmount.Text = "المبلغ المراد تحويله";
            // 
            // txtAmount
            // 
            this.txtAmount.BackColor = System.Drawing.Color.White;
            this.txtAmount.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount.Location = new System.Drawing.Point(129, 37);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(100, 32);
            this.txtAmount.TabIndex = 1;
            // 
            // lblFromCurrency
            // 
            this.lblFromCurrency.AutoSize = true;
            this.lblFromCurrency.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFromCurrency.ForeColor = System.Drawing.Color.Navy;
            this.lblFromCurrency.Location = new System.Drawing.Point(73, 105);
            this.lblFromCurrency.Name = "lblFromCurrency";
            this.lblFromCurrency.Size = new System.Drawing.Size(143, 24);
            this.lblFromCurrency.TabIndex = 2;
            this.lblFromCurrency.Text = "العملة الاصلية";
            // 
            // cmbFromCurrency
            // 
            this.cmbFromCurrency.BackColor = System.Drawing.Color.White;
            this.cmbFromCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFromCurrency.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFromCurrency.FormattingEnabled = true;
            this.cmbFromCurrency.Location = new System.Drawing.Point(77, 145);
            this.cmbFromCurrency.Name = "cmbFromCurrency";
            this.cmbFromCurrency.Size = new System.Drawing.Size(121, 30);
            this.cmbFromCurrency.TabIndex = 3;
            // 
            // lblToCurrency
            // 
            this.lblToCurrency.AutoSize = true;
            this.lblToCurrency.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblToCurrency.ForeColor = System.Drawing.Color.Navy;
            this.lblToCurrency.Location = new System.Drawing.Point(370, 105);
            this.lblToCurrency.Name = "lblToCurrency";
            this.lblToCurrency.Size = new System.Drawing.Size(250, 24);
            this.lblToCurrency.TabIndex = 4;
            this.lblToCurrency.Text = "العملة المراد التحويل إليها";
            this.lblToCurrency.Click += new System.EventHandler(this.lblToCurrency_Click);
            // 
            // cmbToCurrency
            // 
            this.cmbToCurrency.BackColor = System.Drawing.Color.White;
            this.cmbToCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbToCurrency.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbToCurrency.FormattingEnabled = true;
            this.cmbToCurrency.Location = new System.Drawing.Point(458, 151);
            this.cmbToCurrency.Name = "cmbToCurrency";
            this.cmbToCurrency.Size = new System.Drawing.Size(121, 30);
            this.cmbToCurrency.TabIndex = 5;
            // 
            // btnSwap
            // 
            this.btnSwap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnSwap.ForeColor = System.Drawing.Color.White;
            this.btnSwap.Location = new System.Drawing.Point(301, 145);
            this.btnSwap.Name = "btnSwap";
            this.btnSwap.Size = new System.Drawing.Size(75, 44);
            this.btnSwap.TabIndex = 6;
            this.btnSwap.Text = "⇄ تبديل العملات";
            this.btnSwap.UseVisualStyleBackColor = false;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.ForeColor = System.Drawing.Color.Navy;
            this.lblDate.Location = new System.Drawing.Point(416, 221);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(176, 22);
            this.lblDate.TabIndex = 7;
            this.lblDate.Text = "تاريخ أسعار العملات";
            // 
            // dtpConvertDate
            // 
            this.dtpConvertDate.CalendarFont = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpConvertDate.CustomFormat = "yyyy-MM-dd";
            this.dtpConvertDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpConvertDate.Location = new System.Drawing.Point(401, 246);
            this.dtpConvertDate.Name = "dtpConvertDate";
            this.dtpConvertDate.Size = new System.Drawing.Size(200, 24);
            this.dtpConvertDate.TabIndex = 8;
            // 
            // btnConvert
            // 
            this.btnConvert.BackColor = System.Drawing.Color.Blue;
            this.btnConvert.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConvert.ForeColor = System.Drawing.Color.White;
            this.btnConvert.Location = new System.Drawing.Point(232, 236);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(95, 50);
            this.btnConvert.TabIndex = 9;
            this.btnConvert.Text = "تحويل الآن";
            this.btnConvert.UseVisualStyleBackColor = false;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Blue;
            this.btnClear.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(93, 236);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(94, 50);
            this.btnClear.TabIndex = 10;
            this.btnClear.Text = "مسح البيانات";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // pnlResult
            // 
            this.pnlResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.pnlResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResult.Controls.Add(this.lblResultCurrency);
            this.pnlResult.Controls.Add(this.lblResult);
            this.pnlResult.Controls.Add(this.lblResultTitle);
            this.pnlResult.Location = new System.Drawing.Point(76, 426);
            this.pnlResult.Name = "pnlResult";
            this.pnlResult.Size = new System.Drawing.Size(572, 201);
            this.pnlResult.TabIndex = 3;
            this.pnlResult.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlResult_Paint);
            // 
            // lblResultTitle
            // 
            this.lblResultTitle.AutoSize = true;
            this.lblResultTitle.BackColor = System.Drawing.SystemColors.HighlightText;
            this.lblResultTitle.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultTitle.ForeColor = System.Drawing.Color.Navy;
            this.lblResultTitle.Location = new System.Drawing.Point(395, 69);
            this.lblResultTitle.Name = "lblResultTitle";
            this.lblResultTitle.Size = new System.Drawing.Size(125, 22);
            this.lblResultTitle.TabIndex = 0;
            this.lblResultTitle.Text = "نتيجة التحويل";
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(245, 74);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(0, 17);
            this.lblResult.TabIndex = 1;
            // 
            // lblResultCurrency
            // 
            this.lblResultCurrency.AutoSize = true;
            this.lblResultCurrency.BackColor = System.Drawing.Color.White;
            this.lblResultCurrency.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultCurrency.ForeColor = System.Drawing.Color.Navy;
            this.lblResultCurrency.Location = new System.Drawing.Point(82, 69);
            this.lblResultCurrency.Name = "lblResultCurrency";
            this.lblResultCurrency.Size = new System.Drawing.Size(0, 22);
            this.lblResultCurrency.TabIndex = 2;
            // 
            // ConvertForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(242)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(739, 703);
            this.Controls.Add(this.pnlResult);
            this.Controls.Add(this.pnlConverter);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblTitle);
            this.Name = "ConvertForm";
            this.Text = "تحويل العملات";
            this.Load += new System.EventHandler(this.ConvertForm_Load);
            this.pnlConverter.ResumeLayout(false);
            this.pnlConverter.PerformLayout();
            this.pnlResult.ResumeLayout(false);
            this.pnlResult.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel pnlConverter;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.ComboBox cmbFromCurrency;
        private System.Windows.Forms.Label lblFromCurrency;
        private System.Windows.Forms.ComboBox cmbToCurrency;
        private System.Windows.Forms.Label lblToCurrency;
        private System.Windows.Forms.Button btnSwap;
        private System.Windows.Forms.DateTimePicker dtpConvertDate;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Panel pnlResult;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblResultTitle;
        private System.Windows.Forms.Label lblResultCurrency;
    }
}