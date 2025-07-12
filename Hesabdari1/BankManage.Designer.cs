namespace Hesabdari1
{
    partial class BankManage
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
            lblName = new Label();
            listTransactions = new ListView();
            colDate = new ColumnHeader();
            colType = new ColumnHeader();
            colAmount = new ColumnHeader();
            colBalanceBefore = new ColumnHeader();
            colBalanceAfter = new ColumnHeader();
            colDesc = new ColumnHeader();
            btnAdd = new Button();
            btnDelete = new Button();
            btnSave = new Button();
            pictureBox1 = new PictureBox();
            btnEdit = new Button();
            label2 = new Label();
            cmbType = new ComboBox();
            btnAddAcc = new Button();
            btnRemoveAcc = new Button();
            label3 = new Label();
            cmbBank = new ComboBox();
            lblBalance = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.Font = new Font("B Nazanin", 16F, FontStyle.Bold);
            lblName.Location = new Point(1141, 15);
            lblName.Name = "lblName";
            lblName.RightToLeft = RightToLeft.Yes;
            lblName.Size = new Size(81, 35);
            lblName.TabIndex = 0;
            lblName.Text = "حساب:";
            lblName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // listTransactions
            // 
            listTransactions.Columns.AddRange(new ColumnHeader[] { colDate, colType, colAmount, colBalanceBefore, colBalanceAfter, colDesc });
            listTransactions.Font = new Font("B Nazanin", 13F, FontStyle.Bold);
            listTransactions.FullRowSelect = true;
            listTransactions.GridLines = true;
            listTransactions.Location = new Point(13, 70);
            listTransactions.Name = "listTransactions";
            listTransactions.RightToLeft = RightToLeft.Yes;
            listTransactions.RightToLeftLayout = true;
            listTransactions.Size = new Size(1216, 467);
            listTransactions.TabIndex = 1;
            listTransactions.UseCompatibleStateImageBehavior = false;
            listTransactions.View = View.Details;
            listTransactions.ColumnClick += listTransactions_ColumnClick;
            listTransactions.SelectedIndexChanged += listTransactions_SelectedIndexChanged;
            listTransactions.DoubleClick += ListTransactions_DoubleClick;
            // 
            // colDate
            // 
            colDate.Text = "تاریخ تراکنش";
            colDate.Width = 100;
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
            // colBalanceBefore
            // 
            colBalanceBefore.Text = "موجودی قبل";
            colBalanceBefore.TextAlign = HorizontalAlignment.Center;
            colBalanceBefore.Width = 150;
            // 
            // colBalanceAfter
            // 
            colBalanceAfter.Text = "موجودی بعد";
            colBalanceAfter.TextAlign = HorizontalAlignment.Center;
            colBalanceAfter.Width = 150;
            // 
            // colDesc
            // 
            colDesc.Text = "توضیحات";
            colDesc.TextAlign = HorizontalAlignment.Center;
            colDesc.Width = 416;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnAdd.Location = new Point(273, 559);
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
            btnDelete.Location = new Point(12, 560);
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
            btnSave.Location = new Point(1109, 560);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 40);
            btnSave.TabIndex = 4;
            btnSave.Text = "خروج";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.Center;
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Cursor = Cursors.Hand;
            pictureBox1.Image = Properties.Resources.OIP;
            pictureBox1.Location = new Point(1051, 543);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(52, 56);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // btnEdit
            // 
            btnEdit.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnEdit.Location = new Point(147, 559);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(120, 40);
            btnEdit.TabIndex = 7;
            btnEdit.Text = "ویرایش";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(156, 18);
            label2.Name = "label2";
            label2.Size = new Size(30, 23);
            label2.TabIndex = 11;
            label2.Text = "نوع:";
            // 
            // cmbType
            // 
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.FormattingEnabled = true;
            cmbType.Items.AddRange(new object[] { "بدهی", "بستانکاری", "همه" });
            cmbType.Location = new Point(18, 15);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(121, 28);
            cmbType.TabIndex = 10;
            cmbType.SelectedIndexChanged += cmbType_SelectedIndexChanged;
            // 
            // btnAddAcc
            // 
            btnAddAcc.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnAddAcc.Location = new Point(791, 10);
            btnAddAcc.Name = "btnAddAcc";
            btnAddAcc.Size = new Size(120, 40);
            btnAddAcc.TabIndex = 38;
            btnAddAcc.Text = "حساب جدید";
            btnAddAcc.UseVisualStyleBackColor = true;
            btnAddAcc.Click += btnAddAcc_Click;
            // 
            // btnRemoveAcc
            // 
            btnRemoveAcc.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnRemoveAcc.Location = new Point(665, 10);
            btnRemoveAcc.Name = "btnRemoveAcc";
            btnRemoveAcc.Size = new Size(120, 40);
            btnRemoveAcc.TabIndex = 39;
            btnRemoveAcc.Text = "حذف حساب";
            btnRemoveAcc.UseVisualStyleBackColor = true;
            btnRemoveAcc.Click += btnRemoveAcc_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label3.Location = new Point(416, 565);
            label3.Name = "label3";
            label3.Size = new Size(68, 30);
            label3.TabIndex = 40;
            label3.Text = "تراکنش:";
            // 
            // cmbBank
            // 
            cmbBank.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBank.Font = new Font("B Nazanin", 18F, FontStyle.Bold, GraphicsUnit.Point, 178);
            cmbBank.FormattingEnabled = true;
            cmbBank.Items.AddRange(new object[] { "بدهی", "بستانکاری", "همه" });
            cmbBank.Location = new Point(917, 10);
            cmbBank.Name = "cmbBank";
            cmbBank.Size = new Size(218, 46);
            cmbBank.TabIndex = 42;
            cmbBank.SelectedIndexChanged += cmbBank_SelectedIndexChanged;
            // 
            // lblBalance
            // 
            lblBalance.BackColor = SystemColors.Control;
            lblBalance.Font = new Font("B Nazanin", 20.25F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 178);
            lblBalance.Location = new Point(508, 554);
            lblBalance.Name = "lblBalance";
            lblBalance.RightToLeft = RightToLeft.No;
            lblBalance.Size = new Size(403, 48);
            lblBalance.TabIndex = 64;
            lblBalance.Text = "صفر تومان ";
            lblBalance.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            label6.BackColor = SystemColors.Control;
            label6.Font = new Font("B Nazanin", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 178);
            label6.Location = new Point(857, 561);
            label6.Name = "label6";
            label6.RightToLeft = RightToLeft.No;
            label6.Size = new Size(136, 38);
            label6.TabIndex = 63;
            label6.Text = ":موجودی";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // BankManage
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1234, 612);
            Controls.Add(lblBalance);
            Controls.Add(label6);
            Controls.Add(cmbBank);
            Controls.Add(label3);
            Controls.Add(btnRemoveAcc);
            Controls.Add(btnAddAcc);
            Controls.Add(label2);
            Controls.Add(cmbType);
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
            Name = "BankManage";
            RightToLeft = RightToLeft.Yes;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "حساب ها";
            Load += BankManageForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private ListView listTransactions;
        private ColumnHeader colDate;
        private ColumnHeader colType;
        private ColumnHeader colAmount;
        private ColumnHeader colBalanceBefore;
        private ColumnHeader colBalanceAfter;
        private ColumnHeader colDesc;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnSave;
        private PictureBox pictureBox1;
        private Button btnEdit;
        private Label label2;
        private ComboBox cmbType;
        private Button btnAddAcc;
        private Button btnRemoveAcc;
        private Label label3;
        private ComboBox cmbBank;
        private Label lblBalance;
        private Label label6;
    }
}