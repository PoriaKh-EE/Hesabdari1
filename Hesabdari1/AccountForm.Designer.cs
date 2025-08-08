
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
            colDone = new ColumnHeader();
            colDesc = new ColumnHeader();
            btnAdd = new Button();
            btnDelete = new Button();
            btnSave = new Button();
            pictureBox1 = new PictureBox();
            btnEdit = new Button();
            cmbCur = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            cmbType = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtToman = new TextBox();
            txtDollar = new TextBox();
            txtGold = new TextBox();
            lblToman = new Label();
            lblDollar = new Label();
            lblGold = new Label();
            label10 = new Label();
            label11 = new Label();
            txtDayFrom = new TextBox();
            txtMonthFrom = new TextBox();
            txtYearFrom = new TextBox();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            label15 = new Label();
            txtYearTo = new TextBox();
            txtMonthTo = new TextBox();
            txtDayTo = new TextBox();
            btnDate = new Button();
            btnRent = new Button();
            btnAi = new Button();
            label3 = new Label();
            label7 = new Label();
            label8 = new Label();
            cmbDone = new ComboBox();
            label9 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.Font = new Font("B Nazanin", 16F, FontStyle.Bold);
            lblName.Location = new Point(643, 10);
            lblName.Name = "lblName";
            lblName.RightToLeft = RightToLeft.Yes;
            lblName.Size = new Size(714, 35);
            lblName.TabIndex = 0;
            lblName.Text = "نام شخص: ---";
            lblName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // listTransactions
            // 
            listTransactions.Columns.AddRange(new ColumnHeader[] { colDate, colType, colAmount, colCur, colDone, colDesc });
            listTransactions.Font = new Font("B Nazanin", 13F, FontStyle.Bold);
            listTransactions.FullRowSelect = true;
            listTransactions.GridLines = true;
            listTransactions.Location = new Point(12, 60);
            listTransactions.Name = "listTransactions";
            listTransactions.RightToLeft = RightToLeft.Yes;
            listTransactions.RightToLeftLayout = true;
            listTransactions.Size = new Size(1216, 373);
            listTransactions.TabIndex = 1;
            listTransactions.UseCompatibleStateImageBehavior = false;
            listTransactions.View = View.Details;
            listTransactions.ColumnClick += listTransactions_ColumnClick;
            listTransactions.SelectedIndexChanged += listTransactions_SelectedIndexChanged;
            listTransactions.DoubleClick += ListTransactions_DoubleClick;
            listTransactions.MouseClick += listTransactions_MouseClick;
            // 
            // colDate
            // 
            colDate.Text = "تاریخ";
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
            colAmount.Width = 150;
            // 
            // colCur
            // 
            colCur.Text = "ارز";
            colCur.TextAlign = HorizontalAlignment.Center;
            colCur.Width = 80;
            // 
            // colDone
            // 
            colDone.Text = "تسویه";
            colDone.TextAlign = HorizontalAlignment.Center;
            colDone.Width = 80;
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
            btnAdd.Location = new Point(12, 468);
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
            pictureBox1.Location = new Point(1177, -2);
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
            btnEdit.Location = new Point(12, 514);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(120, 40);
            btnEdit.TabIndex = 7;
            btnEdit.Text = "ویرایش";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // cmbCur
            // 
            cmbCur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCur.FormattingEnabled = true;
            cmbCur.Items.AddRange(new object[] { "ریال", "طلا", "دلار", "همه" });
            cmbCur.Location = new Point(20, 12);
            cmbCur.Name = "cmbCur";
            cmbCur.Size = new Size(121, 28);
            cmbCur.TabIndex = 8;
            cmbCur.SelectedIndexChanged += cmbCur_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(147, 15);
            label1.Name = "label1";
            label1.Size = new Size(26, 23);
            label1.TabIndex = 9;
            label1.Text = "ارز:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(344, 15);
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
            cmbType.Location = new Point(206, 12);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(121, 28);
            cmbType.TabIndex = 10;
            cmbType.SelectedIndexChanged += cmbType_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("B Nazanin", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label4.Location = new Point(837, 475);
            label4.Name = "label4";
            label4.Size = new Size(50, 33);
            label4.TabIndex = 13;
            label4.Text = "ریال:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("B Nazanin", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label5.Location = new Point(691, 475);
            label5.Name = "label5";
            label5.Size = new Size(47, 33);
            label5.TabIndex = 14;
            label5.Text = "دلار:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("B Nazanin", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label6.Location = new Point(538, 475);
            label6.Name = "label6";
            label6.Size = new Size(42, 33);
            label6.TabIndex = 15;
            label6.Text = "طلا:";
            // 
            // txtToman
            // 
            txtToman.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtToman.Location = new Point(744, 506);
            txtToman.Name = "txtToman";
            txtToman.ReadOnly = true;
            txtToman.Size = new Size(152, 38);
            txtToman.TabIndex = 16;
            txtToman.TextChanged += textBox1_TextChanged;
            // 
            // txtDollar
            // 
            txtDollar.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtDollar.Location = new Point(586, 506);
            txtDollar.Name = "txtDollar";
            txtDollar.ReadOnly = true;
            txtDollar.Size = new Size(152, 38);
            txtDollar.TabIndex = 17;
            // 
            // txtGold
            // 
            txtGold.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtGold.Location = new Point(425, 506);
            txtGold.Name = "txtGold";
            txtGold.ReadOnly = true;
            txtGold.Size = new Size(152, 38);
            txtGold.TabIndex = 18;
            // 
            // lblToman
            // 
            lblToman.AutoSize = true;
            lblToman.Location = new Point(843, 546);
            lblToman.Name = "lblToman";
            lblToman.Size = new Size(53, 23);
            lblToman.TabIndex = 19;
            lblToman.Text = "label7";
            // 
            // lblDollar
            // 
            lblDollar.AutoSize = true;
            lblDollar.Location = new Point(685, 546);
            lblDollar.Name = "lblDollar";
            lblDollar.Size = new Size(53, 23);
            lblDollar.TabIndex = 20;
            lblDollar.Text = "label8";
            // 
            // lblGold
            // 
            lblGold.AutoSize = true;
            lblGold.Location = new Point(525, 546);
            lblGold.Name = "lblGold";
            lblGold.Size = new Size(52, 23);
            lblGold.TabIndex = 21;
            lblGold.Text = "label9";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label10.Location = new Point(1157, 471);
            label10.Name = "label10";
            label10.Size = new Size(67, 30);
            label10.TabIndex = 22;
            label10.Text = "تاریخ از:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label11.Location = new Point(1157, 515);
            label11.Name = "label11";
            label11.Size = new Size(66, 30);
            label11.TabIndex = 23;
            label11.Text = "تاریخ تا:";
            // 
            // txtDayFrom
            // 
            txtDayFrom.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtDayFrom.Location = new Point(1109, 475);
            txtDayFrom.Name = "txtDayFrom";
            txtDayFrom.RightToLeft = RightToLeft.No;
            txtDayFrom.Size = new Size(42, 33);
            txtDayFrom.TabIndex = 24;
            txtDayFrom.TextChanged += txtDayFrom_TextChanged;
            txtDayFrom.KeyPress += ValidateNumericInput;
            // 
            // txtMonthFrom
            // 
            txtMonthFrom.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtMonthFrom.Location = new Point(1042, 475);
            txtMonthFrom.Name = "txtMonthFrom";
            txtMonthFrom.RightToLeft = RightToLeft.No;
            txtMonthFrom.Size = new Size(42, 33);
            txtMonthFrom.TabIndex = 25;
            txtMonthFrom.TextChanged += txtMonthFrom_TextChanged;
            txtMonthFrom.KeyPress += ValidateNumericInput;
            // 
            // txtYearFrom
            // 
            txtYearFrom.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtYearFrom.Location = new Point(948, 475);
            txtYearFrom.Name = "txtYearFrom";
            txtYearFrom.RightToLeft = RightToLeft.No;
            txtYearFrom.Size = new Size(72, 33);
            txtYearFrom.TabIndex = 26;
            txtYearFrom.TextChanged += txtYearFrom_TextChanged;
            txtYearFrom.KeyPress += ValidateNumericInput;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(1089, 481);
            label12.Name = "label12";
            label12.Size = new Size(14, 23);
            label12.TabIndex = 30;
            label12.Text = "/";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(1022, 481);
            label13.Name = "label13";
            label13.Size = new Size(14, 23);
            label13.TabIndex = 31;
            label13.Text = "/";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(1022, 521);
            label14.Name = "label14";
            label14.Size = new Size(14, 23);
            label14.TabIndex = 36;
            label14.Text = "/";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(1089, 521);
            label15.Name = "label15";
            label15.Size = new Size(14, 23);
            label15.TabIndex = 35;
            label15.Text = "/";
            // 
            // txtYearTo
            // 
            txtYearTo.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtYearTo.Location = new Point(948, 515);
            txtYearTo.Name = "txtYearTo";
            txtYearTo.RightToLeft = RightToLeft.No;
            txtYearTo.Size = new Size(72, 33);
            txtYearTo.TabIndex = 34;
            txtYearTo.TextChanged += txtYearTo_TextChanged;
            txtYearTo.KeyPress += ValidateNumericInput;
            // 
            // txtMonthTo
            // 
            txtMonthTo.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtMonthTo.Location = new Point(1042, 515);
            txtMonthTo.Name = "txtMonthTo";
            txtMonthTo.RightToLeft = RightToLeft.No;
            txtMonthTo.Size = new Size(42, 33);
            txtMonthTo.TabIndex = 33;
            txtMonthTo.TextChanged += txtMonthTo_TextChanged;
            txtMonthTo.KeyPress += ValidateNumericInput;
            // 
            // txtDayTo
            // 
            txtDayTo.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtDayTo.Location = new Point(1109, 515);
            txtDayTo.Name = "txtDayTo";
            txtDayTo.RightToLeft = RightToLeft.No;
            txtDayTo.Size = new Size(42, 33);
            txtDayTo.TabIndex = 32;
            txtDayTo.TextChanged += txtDayTo_TextChanged;
            txtDayTo.KeyPress += ValidateNumericInput;
            // 
            // btnDate
            // 
            btnDate.Font = new Font("B Nazanin", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 178);
            btnDate.Location = new Point(901, 476);
            btnDate.Name = "btnDate";
            btnDate.Size = new Size(41, 86);
            btnDate.TabIndex = 37;
            btnDate.Text = "جمع";
            btnDate.UseVisualStyleBackColor = true;
            btnDate.Click += btnDate_Click;
            // 
            // btnRent
            // 
            btnRent.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnRent.Location = new Point(172, 468);
            btnRent.Name = "btnRent";
            btnRent.Size = new Size(120, 40);
            btnRent.TabIndex = 38;
            btnRent.Text = "اجاره";
            btnRent.UseVisualStyleBackColor = true;
            btnRent.Click += btnRent_Click;
            // 
            // btnAi
            // 
            btnAi.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnAi.Location = new Point(172, 516);
            btnAi.Name = "btnAi";
            btnAi.Size = new Size(120, 40);
            btnAi.TabIndex = 39;
            btnAi.Text = "دستیار";
            btnAi.UseVisualStyleBackColor = true;
            btnAi.Click += btnAi_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label3.Location = new Point(64, 436);
            label3.Name = "label3";
            label3.Size = new Size(68, 30);
            label3.TabIndex = 40;
            label3.Text = "تراکنش:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label7.Location = new Point(248, 436);
            label7.Name = "label7";
            label7.Size = new Size(44, 30);
            label7.TabIndex = 41;
            label7.Text = "ابزار:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(531, 15);
            label8.Name = "label8";
            label8.Size = new Size(44, 23);
            label8.TabIndex = 43;
            label8.Text = "تسویه:";
            // 
            // cmbDone
            // 
            cmbDone.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDone.FormattingEnabled = true;
            cmbDone.Items.AddRange(new object[] { "شده", "نشده", "همه" });
            cmbDone.Location = new Point(393, 12);
            cmbDone.Name = "cmbDone";
            cmbDone.Size = new Size(121, 28);
            cmbDone.TabIndex = 42;
            cmbDone.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label9.Location = new Point(1017, 436);
            label9.Name = "label9";
            label9.Size = new Size(206, 30);
            label9.TabIndex = 44;
            label9.Text = "جمع تمام تراکنش های لیست:";
            // 
            // AccountForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1234, 612);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(cmbDone);
            Controls.Add(label7);
            Controls.Add(label3);
            Controls.Add(btnAi);
            Controls.Add(btnRent);
            Controls.Add(btnDate);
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
            Controls.Add(lblGold);
            Controls.Add(lblDollar);
            Controls.Add(lblToman);
            Controls.Add(txtGold);
            Controls.Add(txtDollar);
            Controls.Add(txtToman);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(cmbType);
            Controls.Add(label1);
            Controls.Add(cmbCur);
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

        private Label lblName;
        private ListView listTransactions;
        private ColumnHeader colDate;
        private ColumnHeader colType;
        private ColumnHeader colAmount;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnSave;
        private ColumnHeader colDesc;
        private PictureBox pictureBox1;
        private ColumnHeader colCur;
        private ColumnHeader colDone;
        private Button btnEdit;
        private ComboBox cmbCur;
        private Label label1;
        private Label label2;
        private ComboBox cmbType;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtToman;
        private TextBox txtDollar;
        private TextBox txtGold;
        private Label lblToman;
        private Label lblDollar;
        private Label lblGold;
        private Label label10;
        private Label label11;
        private TextBox txtDayFrom;
        private TextBox txtMonthFrom;
        private TextBox txtYearFrom;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label15;
        private TextBox txtYearTo;
        private TextBox txtMonthTo;
        private TextBox txtDayTo;
        private Button btnDate;
        private Button btnRent;
        private Button btnAi;
        private Label label3;
        private Label label7;
        private Label label8;
        private ComboBox cmbDone;
        private Label label9;
    }
}