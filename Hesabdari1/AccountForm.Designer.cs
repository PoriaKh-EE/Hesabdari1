namespace Hesabdari1
{
    partial class AccountForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AccountForm));
            lblName = new Label();
            listTransactions = new ListView();
            colDate = new ColumnHeader();
            colType = new ColumnHeader();
            colAmount = new ColumnHeader();
            colCur = new ColumnHeader();
            colDesc = new ColumnHeader();
            btnAdd = new Button();
            btnDelete = new Button();
            btnSave = new Button();
            pictureBox1 = new PictureBox();
            btnEdit = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.Font = new Font("B Nazanin", 16F, FontStyle.Bold);
            lblName.Location = new Point(20, 10);
            lblName.Name = "lblName";
            lblName.RightToLeft = RightToLeft.Yes;
            lblName.Size = new Size(981, 35);
            lblName.TabIndex = 0;
            lblName.Text = "نام شخص: ---";
            lblName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // listTransactions
            // 
            listTransactions.Columns.AddRange(new ColumnHeader[] { colDate, colType, colAmount, colCur, colDesc });
            listTransactions.Font = new Font("B Nazanin", 13F, FontStyle.Bold);
            listTransactions.FullRowSelect = true;
            listTransactions.GridLines = true;
            listTransactions.Location = new Point(12, 60);
            listTransactions.Name = "listTransactions";
            listTransactions.RightToLeft = RightToLeft.Yes;
            listTransactions.RightToLeftLayout = true;
            listTransactions.Size = new Size(989, 300);
            listTransactions.TabIndex = 1;
            listTransactions.UseCompatibleStateImageBehavior = false;
            listTransactions.View = View.Details;
            listTransactions.SelectedIndexChanged += listTransactions_SelectedIndexChanged;
            listTransactions.DoubleClick += ListTransactions_DoubleClick;

            // 
            // colDate
            // 
            colDate.Text = "تاریخ";
            colDate.Width = 200;
            // 
            // colType
            // 
            colType.Text = "نوع";
            colType.TextAlign = HorizontalAlignment.Center;
            colType.Width = 150;
            // 
            // colAmount
            // 
            colAmount.Text = "مبلغ";
            colAmount.TextAlign = HorizontalAlignment.Center;
            colAmount.Width = 150;
            // 
            // colCur
            // 
            colCur.Text = "ارز";
            colCur.TextAlign = HorizontalAlignment.Center;
            colCur.Width = 80;
            // 
            // colDesc
            // 
            colDesc.Text = "توضیحات";
            colDesc.TextAlign = HorizontalAlignment.Center;
            colDesc.Width = 420;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnAdd.Location = new Point(12, 441);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 40);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "افزودن";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnDelete.Location = new Point(138, 375);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 40);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "حذف";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnSave.Location = new Point(881, 441);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 40);
            btnSave.TabIndex = 4;
            btnSave.Text = "ذخیره";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.Center;
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Cursor = Cursors.Hand;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(949, 366);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(52, 56);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // btnEdit
            // 
            btnEdit.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnEdit.Location = new Point(12, 375);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(120, 40);
            btnEdit.TabIndex = 7;
            btnEdit.Text = "ویرایش";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // AccountForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1013, 493);
            Controls.Add(btnEdit);
            Controls.Add(pictureBox1);
            Controls.Add(btnSave);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(listTransactions);
            Controls.Add(lblName);
            Font = new Font("B Nazanin", 10F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "AccountForm";
            RightToLeft = RightToLeft.Yes;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "حساب شخص";
            Load += AccountForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.ListView listTransactions;
        private System.Windows.Forms.ColumnHeader colDate;
        private System.Windows.Forms.ColumnHeader colType;
        private System.Windows.Forms.ColumnHeader colAmount;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSave;
        private ColumnHeader colDesc;
        private PictureBox pictureBox1;
        private ColumnHeader colCur;
        private Button btnEdit;
    }
}
