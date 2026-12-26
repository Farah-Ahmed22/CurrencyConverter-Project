namespace CurrencyConverter
{
    partial class FavoritesForm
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
            this.pnlFavorites = new System.Windows.Forms.Panel();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.btnRemoveFavorite = new System.Windows.Forms.Button();
            this.btnAddFavorite = new System.Windows.Forms.Button();
            this.lblChooseCurrency = new System.Windows.Forms.Label();
            this.cmbFavoriteCurrency = new System.Windows.Forms.ColorDialog();
            this.dgvFavorites = new System.Windows.Forms.DataGridView();
            this.colNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.pnlFavorites.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.lblTitle.Location = new System.Drawing.Point(207, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(307, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "العملات المفضلة";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblDescription.Location = new System.Drawing.Point(214, 79);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(274, 22);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "إدارة العملات التي تفضل استخدامها";
            // 
            // pnlFavorites
            // 
            this.pnlFavorites.BackColor = System.Drawing.Color.White;
            this.pnlFavorites.Controls.Add(this.comboBox1);
            this.pnlFavorites.Controls.Add(this.btnRemoveFavorite);
            this.pnlFavorites.Controls.Add(this.btnAddFavorite);
            this.pnlFavorites.Controls.Add(this.lblChooseCurrency);
            this.pnlFavorites.Location = new System.Drawing.Point(65, 117);
            this.pnlFavorites.Name = "pnlFavorites";
            this.pnlFavorites.Size = new System.Drawing.Size(606, 204);
            this.pnlFavorites.TabIndex = 2;
            // 
            // comboBox1
            // 
            this.comboBox1.BackColor = System.Drawing.Color.White;
            this.comboBox1.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(240, 64);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(130, 30);
            this.comboBox1.TabIndex = 4;
            // 
            // btnRemoveFavorite
            // 
            this.btnRemoveFavorite.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnRemoveFavorite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveFavorite.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveFavorite.ForeColor = System.Drawing.Color.White;
            this.btnRemoveFavorite.Location = new System.Drawing.Point(77, 126);
            this.btnRemoveFavorite.Name = "btnRemoveFavorite";
            this.btnRemoveFavorite.Size = new System.Drawing.Size(197, 54);
            this.btnRemoveFavorite.TabIndex = 3;
            this.btnRemoveFavorite.Text = "حذف من المفضلة";
            this.btnRemoveFavorite.UseVisualStyleBackColor = false;
            // 
            // btnAddFavorite
            // 
            this.btnAddFavorite.BackColor = System.Drawing.Color.Navy;
            this.btnAddFavorite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddFavorite.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddFavorite.ForeColor = System.Drawing.Color.White;
            this.btnAddFavorite.Location = new System.Drawing.Point(318, 126);
            this.btnAddFavorite.Name = "btnAddFavorite";
            this.btnAddFavorite.Size = new System.Drawing.Size(176, 54);
            this.btnAddFavorite.TabIndex = 2;
            this.btnAddFavorite.Text = "إضافة للمفضلة";
            this.btnAddFavorite.UseVisualStyleBackColor = false;
            // 
            // lblChooseCurrency
            // 
            this.lblChooseCurrency.AutoSize = true;
            this.lblChooseCurrency.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChooseCurrency.Location = new System.Drawing.Point(140, 25);
            this.lblChooseCurrency.Name = "lblChooseCurrency";
            this.lblChooseCurrency.Size = new System.Drawing.Size(309, 24);
            this.lblChooseCurrency.TabIndex = 0;
            this.lblChooseCurrency.Text = "اختاري العملة لإضافتها للمفضلة";
            // 
            // cmbFavoriteCurrency
            // 
            this.cmbFavoriteCurrency.Color = System.Drawing.Color.Transparent;
            // 
            // dgvFavorites
            // 
            this.dgvFavorites.AllowUserToAddRows = false;
            this.dgvFavorites.AllowUserToDeleteRows = false;
            this.dgvFavorites.AllowUserToOrderColumns = true;
            this.dgvFavorites.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFavorites.BackgroundColor = System.Drawing.Color.White;
            this.dgvFavorites.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFavorites.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNumber,
            this.colCode,
            this.colName});
            this.dgvFavorites.Location = new System.Drawing.Point(65, 337);
            this.dgvFavorites.Name = "dgvFavorites";
            this.dgvFavorites.RowHeadersWidth = 51;
            this.dgvFavorites.RowTemplate.Height = 26;
            this.dgvFavorites.Size = new System.Drawing.Size(606, 221);
            this.dgvFavorites.TabIndex = 3;
            // 
            // colNumber
            // 
            this.colNumber.HeaderText = "الرقم";
            this.colNumber.MinimumWidth = 6;
            this.colNumber.Name = "colNumber";
            // 
            // colCode
            // 
            this.colCode.HeaderText = "رمز العملة";
            this.colCode.MinimumWidth = 6;
            this.colCode.Name = "colCode";
            // 
            // colName
            // 
            this.colName.HeaderText = "اسم العملة";
            this.colName.MinimumWidth = 6;
            this.colName.Name = "colName";
            // 
            // FavoritesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(242)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(744, 588);
            this.Controls.Add(this.dgvFavorites);
            this.Controls.Add(this.pnlFavorites);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblTitle);
            this.ForeColor = System.Drawing.Color.DarkBlue;
            this.Name = "FavoritesForm";
            this.Text = "العملات المفضلة";
            this.Load += new System.EventHandler(this.FavoritesForm_Load);
            this.pnlFavorites.ResumeLayout(false);
            this.pnlFavorites.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel pnlFavorites;
        private System.Windows.Forms.Label lblChooseCurrency;
        private System.Windows.Forms.ColorDialog cmbFavoriteCurrency;
        private System.Windows.Forms.Button btnRemoveFavorite;
        private System.Windows.Forms.Button btnAddFavorite;
        private System.Windows.Forms.DataGridView dgvFavorites;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.ColorDialog colorDialog1;
    }
}