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
            label14 = new Label();
            label15 = new Label();
            txtYearTo = new TextBox();
            txtMonthTo = new TextBox();
            txtDayTo = new TextBox();
            label13 = new Label();
            label12 = new Label();
            txtYearFrom = new TextBox();
            txtMonthFrom = new TextBox();
            txtDayFrom = new TextBox();
            label11 = new Label();
            label10 = new Label();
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
            listTransactions.Location = new Point(6, 70);
            listTransactions.Name = "listTransactions";
            listTransactions.RightToLeft = RightToLeft.Yes;
            listTransactions.RightToLeftLayout = true;
            listTransactions.Size = new Size(1216, 459);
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
            colDate.Width = 120;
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
            colAmount.Width = 200;
            // 
            // colBalanceBefore
            // 
            colBalanceBefore.Text = "موجودی قبل";
            colBalanceBefore.TextAlign = HorizontalAlignment.Center;
            colBalanceBefore.Width = 200;
            // 
            // colBalanceAfter
            // 
            colBalanceAfter.Text = "موجودی بعد";
            colBalanceAfter.TextAlign = HorizontalAlignment.Center;
            colBalanceAfter.Width = 200;
            // 
            // colDesc
            // 
            colDesc.Text = "توضیحات";
            colDesc.TextAlign = HorizontalAlignment.Center;
            colDesc.Width = 416;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.Control;
            btnAdd.FlatAppearance.BorderColor = Color.FromArgb(0, 192, 0);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnAdd.Location = new Point(264, 559);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 40);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "افزودن";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.Control;
            btnDelete.FlatAppearance.BorderColor = Color.Red;
            btnDelete.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnDelete.Location = new Point(12, 560);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 40);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "حذف";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.Control;
            btnSave.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnSave.ForeColor = SystemColors.ControlText;
            btnSave.Location = new Point(1109, 560);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 40);
            btnSave.TabIndex = 4;
            btnSave.Text = "خروج";
            btnSave.UseVisualStyleBackColor = false;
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
            btnEdit.BackColor = SystemColors.Control;
            btnEdit.FlatAppearance.BorderColor = Color.Yellow;
            btnEdit.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnEdit.Location = new Point(138, 559);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(120, 40);
            btnEdit.TabIndex = 7;
            btnEdit.Text = "ویرایش";
            btnEdit.UseVisualStyleBackColor = false;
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
            label3.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label3.Location = new Point(327, 530);
            label3.Name = "label3";
            label3.Size = new Size(57, 26);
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
            lblBalance.Location = new Point(400, 558);
            lblBalance.Name = "lblBalance";
            lblBalance.RightToLeft = RightToLeft.No;
            lblBalance.Size = new Size(294, 48);
            lblBalance.TabIndex = 64;
            lblBalance.Text = "صفر ریال ";
            lblBalance.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            label6.BackColor = SystemColors.Control;
            label6.Font = new Font("B Nazanin", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 178);
            label6.Location = new Point(700, 565);
            label6.Name = "label6";
            label6.RightToLeft = RightToLeft.No;
            label6.Size = new Size(64, 38);
            label6.TabIndex = 63;
            label6.Text = ":موجودی";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(844, 582);
            label14.Name = "label14";
            label14.Size = new Size(14, 23);
            label14.TabIndex = 76;
            label14.Text = "/";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(911, 582);
            label15.Name = "label15";
            label15.Size = new Size(14, 23);
            label15.TabIndex = 75;
            label15.Text = "/";
            // 
            // txtYearTo
            // 
            txtYearTo.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtYearTo.Location = new Point(770, 576);
            txtYearTo.Name = "txtYearTo";
            txtYearTo.RightToLeft = RightToLeft.No;
            txtYearTo.Size = new Size(72, 33);
            txtYearTo.TabIndex = 74;
            txtYearTo.TextChanged += txtYearTo_TextChanged;
            // 
            // txtMonthTo
            // 
            txtMonthTo.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtMonthTo.Location = new Point(864, 576);
            txtMonthTo.Name = "txtMonthTo";
            txtMonthTo.RightToLeft = RightToLeft.No;
            txtMonthTo.Size = new Size(42, 33);
            txtMonthTo.TabIndex = 73;
            txtMonthTo.TextChanged += txtMonthTo_TextChanged;
            // 
            // txtDayTo
            // 
            txtDayTo.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtDayTo.Location = new Point(931, 576);
            txtDayTo.Name = "txtDayTo";
            txtDayTo.RightToLeft = RightToLeft.No;
            txtDayTo.Size = new Size(42, 33);
            txtDayTo.TabIndex = 72;
            txtDayTo.TextChanged += txtDayTo_TextChanged;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(844, 542);
            label13.Name = "label13";
            label13.Size = new Size(14, 23);
            label13.TabIndex = 71;
            label13.Text = "/";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(911, 542);
            label12.Name = "label12";
            label12.Size = new Size(14, 23);
            label12.TabIndex = 70;
            label12.Text = "/";
            // 
            // txtYearFrom
            // 
            txtYearFrom.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtYearFrom.Location = new Point(770, 536);
            txtYearFrom.Name = "txtYearFrom";
            txtYearFrom.RightToLeft = RightToLeft.No;
            txtYearFrom.Size = new Size(72, 33);
            txtYearFrom.TabIndex = 69;
            txtYearFrom.TextChanged += txtYearFrom_TextChanged;
            // 
            // txtMonthFrom
            // 
            txtMonthFrom.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtMonthFrom.Location = new Point(864, 536);
            txtMonthFrom.Name = "txtMonthFrom";
            txtMonthFrom.RightToLeft = RightToLeft.No;
            txtMonthFrom.Size = new Size(42, 33);
            txtMonthFrom.TabIndex = 68;
            txtMonthFrom.TextChanged += txtMonthFrom_TextChanged;
            // 
            // txtDayFrom
            // 
            txtDayFrom.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtDayFrom.Location = new Point(931, 536);
            txtDayFrom.Name = "txtDayFrom";
            txtDayFrom.RightToLeft = RightToLeft.No;
            txtDayFrom.Size = new Size(42, 33);
            txtDayFrom.TabIndex = 67;
            txtDayFrom.TextChanged += txtDayFrom_TextChanged;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label11.Location = new Point(979, 576);
            label11.Name = "label11";
            label11.Size = new Size(66, 30);
            label11.TabIndex = 66;
            label11.Text = "تاریخ تا:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label10.Location = new Point(979, 532);
            label10.Name = "label10";
            label10.Size = new Size(67, 30);
            label10.TabIndex = 65;
            label10.Text = "تاریخ از:";
            // 
            // BankManage
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1234, 612);
            Controls.Add(label14);
            Controls.Add(label15);
            Controls.Add(txtYearTo);
            Controls.Add(txtMonthTo);
            Controls.Add(txtDayTo);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(txtYearFrom);
            Controls.Add(txtMonthFrom);
            Controls.Add(txtDayFrom);
            Controls.Add(label11);
            Controls.Add(label10);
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
        private Label label14;
        private Label label15;
        private TextBox txtYearTo;
        private TextBox txtMonthTo;
        private TextBox txtDayTo;
        private Label label13;
        private Label label12;
        private TextBox txtYearFrom;
        private TextBox txtMonthFrom;
        private TextBox txtDayFrom;
        private Label label11;
        private Label label10;
    }
}