namespace Hesabdari1
{
    partial class MainForm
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
            btnAddPerson = new Button();
            btnViewAccount = new Button();
            lstPeople = new ListBox();
            label1 = new Label();
            btnDeletePerson = new Button();
            btnEdit = new Button();
            btnDelAll = new Button();
            label2 = new Label();
            btnReport = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            checkDones = new CheckBox();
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
            cmbCurrency = new ComboBox();
            checkAll = new CheckBox();
            label8 = new Label();
            label9 = new Label();
            cmbProfile = new ComboBox();
            btnAddProfile = new Button();
            btnDelProfile = new Button();
            btnBackup = new Button();
            btnRestore = new Button();
            SuspendLayout();
            // 
            // btnAddPerson
            // 
            btnAddPerson.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnAddPerson.Location = new Point(400, 127);
            btnAddPerson.Name = "btnAddPerson";
            btnAddPerson.Size = new Size(150, 40);
            btnAddPerson.TabIndex = 0;
            btnAddPerson.Text = "افزودن شخص جدید";
            btnAddPerson.UseVisualStyleBackColor = true;
            btnAddPerson.Click += btnAddPerson_Click;
            // 
            // btnViewAccount
            // 
            btnViewAccount.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnViewAccount.Location = new Point(400, 307);
            btnViewAccount.Name = "btnViewAccount";
            btnViewAccount.Size = new Size(150, 40);
            btnViewAccount.TabIndex = 1;
            btnViewAccount.Text = "مشاهده حساب";
            btnViewAccount.UseVisualStyleBackColor = true;
            btnViewAccount.Click += btnViewAccount_Click;
            // 
            // lstPeople
            // 
            lstPeople.Font = new Font("B Nazanin", 13F, FontStyle.Bold);
            lstPeople.FormattingEnabled = true;
            lstPeople.ItemHeight = 27;
            lstPeople.Location = new Point(12, 127);
            lstPeople.Name = "lstPeople";
            lstPeople.RightToLeft = RightToLeft.Yes;
            lstPeople.Size = new Size(350, 220);
            lstPeople.TabIndex = 3;
            lstPeople.SelectedIndexChanged += lstPeople_SelectedIndexChanged;
            lstPeople.DoubleClick += lstPeople_DoubleClick;
            // 
            // label1
            // 
            label1.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            label1.Location = new Point(12, 94);
            label1.Name = "label1";
            label1.Size = new Size(350, 30);
            label1.TabIndex = 4;
            label1.Text = "لیست اشخاص";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnDeletePerson
            // 
            btnDeletePerson.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnDeletePerson.Location = new Point(400, 219);
            btnDeletePerson.Name = "btnDeletePerson";
            btnDeletePerson.Size = new Size(150, 40);
            btnDeletePerson.TabIndex = 5;
            btnDeletePerson.Text = "حذف";
            btnDeletePerson.UseVisualStyleBackColor = true;
            btnDeletePerson.Click += btnDeletePerson_Click;
            // 
            // btnEdit
            // 
            btnEdit.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnEdit.Location = new Point(400, 173);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(150, 40);
            btnEdit.TabIndex = 6;
            btnEdit.Text = "ویرایش";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += button1_Click;
            // 
            // btnDelAll
            // 
            btnDelAll.Location = new Point(30, 362);
            btnDelAll.Name = "btnDelAll";
            btnDelAll.Size = new Size(75, 23);
            btnDelAll.TabIndex = 7;
            btnDelAll.Text = "حذف همه";
            btnDelAll.UseVisualStyleBackColor = true;
            btnDelAll.Click += btnDelAll_Click;
            // 
            // label2
            // 
            label2.BorderStyle = BorderStyle.Fixed3D;
            label2.Location = new Point(556, 77);
            label2.Name = "label2";
            label2.Size = new Size(10, 314);
            label2.TabIndex = 8;
            label2.Text = ".";
            // 
            // btnReport
            // 
            btnReport.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnReport.Location = new Point(572, 345);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(348, 40);
            btnReport.TabIndex = 9;
            btnReport.Text = "دریافت";
            btnReport.UseVisualStyleBackColor = true;
            btnReport.Click += btnReport_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label3.Location = new Point(853, 148);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.Yes;
            label3.Size = new Size(35, 30);
            label3.TabIndex = 10;
            label3.Text = "ارز:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label4.Location = new Point(853, 194);
            label4.Name = "label4";
            label4.RightToLeft = RightToLeft.Yes;
            label4.Size = new Size(67, 30);
            label4.TabIndex = 11;
            label4.Text = "تاریخ از:";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            label5.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label5.Location = new Point(572, 86);
            label5.Name = "label5";
            label5.RightToLeft = RightToLeft.Yes;
            label5.Size = new Size(348, 30);
            label5.TabIndex = 12;
            label5.Text = "گزارش کلی";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label6.Location = new Point(853, 240);
            label6.Name = "label6";
            label6.RightToLeft = RightToLeft.Yes;
            label6.Size = new Size(66, 30);
            label6.TabIndex = 13;
            label6.Text = "تاریخ تا:";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label7.Location = new Point(768, 282);
            label7.Name = "label7";
            label7.RightToLeft = RightToLeft.Yes;
            label7.Size = new Size(151, 30);
            label7.TabIndex = 14;
            label7.Text = "شامل تسویه شده ها؟";
            label7.TextAlign = ContentAlignment.MiddleRight;
            // 
            // checkDones
            // 
            checkDones.AutoSize = true;
            checkDones.Location = new Point(708, 287);
            checkDones.Name = "checkDones";
            checkDones.Size = new Size(43, 27);
            checkDones.TabIndex = 15;
            checkDones.Text = "بله";
            checkDones.UseVisualStyleBackColor = true;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(709, 247);
            label14.Name = "label14";
            label14.Size = new Size(14, 23);
            label14.TabIndex = 46;
            label14.Text = "/";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(776, 247);
            label15.Name = "label15";
            label15.Size = new Size(14, 23);
            label15.TabIndex = 45;
            label15.Text = "/";
            // 
            // txtYearTo
            // 
            txtYearTo.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtYearTo.Location = new Point(635, 241);
            txtYearTo.Name = "txtYearTo";
            txtYearTo.RightToLeft = RightToLeft.No;
            txtYearTo.Size = new Size(72, 33);
            txtYearTo.TabIndex = 44;
            txtYearTo.KeyPress += ValidateNumericInput;
            // 
            // txtMonthTo
            // 
            txtMonthTo.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtMonthTo.Location = new Point(729, 241);
            txtMonthTo.Name = "txtMonthTo";
            txtMonthTo.RightToLeft = RightToLeft.No;
            txtMonthTo.Size = new Size(42, 33);
            txtMonthTo.TabIndex = 43;
            txtMonthTo.KeyPress += ValidateNumericInput;
            // 
            // txtDayTo
            // 
            txtDayTo.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtDayTo.Location = new Point(796, 241);
            txtDayTo.Name = "txtDayTo";
            txtDayTo.RightToLeft = RightToLeft.No;
            txtDayTo.Size = new Size(42, 33);
            txtDayTo.TabIndex = 42;
            txtDayTo.KeyPress += ValidateNumericInput;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(709, 207);
            label13.Name = "label13";
            label13.Size = new Size(14, 23);
            label13.TabIndex = 41;
            label13.Text = "/";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(776, 207);
            label12.Name = "label12";
            label12.Size = new Size(14, 23);
            label12.TabIndex = 40;
            label12.Text = "/";
            // 
            // txtYearFrom
            // 
            txtYearFrom.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtYearFrom.Location = new Point(635, 201);
            txtYearFrom.Name = "txtYearFrom";
            txtYearFrom.RightToLeft = RightToLeft.No;
            txtYearFrom.Size = new Size(72, 33);
            txtYearFrom.TabIndex = 39;
            txtYearFrom.KeyPress += ValidateNumericInput;
            // 
            // txtMonthFrom
            // 
            txtMonthFrom.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtMonthFrom.Location = new Point(729, 201);
            txtMonthFrom.Name = "txtMonthFrom";
            txtMonthFrom.RightToLeft = RightToLeft.No;
            txtMonthFrom.Size = new Size(42, 33);
            txtMonthFrom.TabIndex = 38;
            txtMonthFrom.KeyPress += ValidateNumericInput;
            // 
            // txtDayFrom
            // 
            txtDayFrom.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtDayFrom.Location = new Point(796, 201);
            txtDayFrom.Name = "txtDayFrom";
            txtDayFrom.RightToLeft = RightToLeft.No;
            txtDayFrom.Size = new Size(42, 33);
            txtDayFrom.TabIndex = 37;
            txtDayFrom.KeyPress += ValidateNumericInput;
            // 
            // cmbCurrency
            // 
            cmbCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCurrency.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            cmbCurrency.Items.AddRange(new object[] { "تومان", "دلار", "طلا" });
            cmbCurrency.Location = new Point(635, 148);
            cmbCurrency.Name = "cmbCurrency";
            cmbCurrency.Size = new Size(203, 34);
            cmbCurrency.TabIndex = 47;
            // 
            // checkAll
            // 
            checkAll.AutoSize = true;
            checkAll.Location = new Point(581, 247);
            checkAll.Name = "checkAll";
            checkAll.Size = new Size(48, 27);
            checkAll.TabIndex = 48;
            checkAll.Text = "همه";
            checkAll.UseVisualStyleBackColor = true;
            checkAll.CheckedChanged += checkAll_CheckedChanged;
            // 
            // label8
            // 
            label8.BorderStyle = BorderStyle.Fixed3D;
            label8.Location = new Point(12, 76);
            label8.Name = "label8";
            label8.Size = new Size(908, 10);
            label8.TabIndex = 49;
            label8.Text = ".";
            // 
            // label9
            // 
            label9.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label9.Location = new Point(837, 18);
            label9.Name = "label9";
            label9.RightToLeft = RightToLeft.Yes;
            label9.Size = new Size(83, 30);
            label9.TabIndex = 50;
            label9.Text = "پروفایل:";
            label9.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbProfile
            // 
            cmbProfile.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProfile.Font = new Font("B Nazanin", 18F, FontStyle.Bold, GraphicsUnit.Point, 178);
            cmbProfile.FormattingEnabled = true;
            cmbProfile.Location = new Point(581, 13);
            cmbProfile.Name = "cmbProfile";
            cmbProfile.RightToLeft = RightToLeft.Yes;
            cmbProfile.Size = new Size(257, 46);
            cmbProfile.TabIndex = 51;
            cmbProfile.SelectedIndexChanged += cmbProfile_SelectedIndexChanged;
            // 
            // btnAddProfile
            // 
            btnAddProfile.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            btnAddProfile.Location = new Point(462, 8);
            btnAddProfile.Name = "btnAddProfile";
            btnAddProfile.Size = new Size(104, 40);
            btnAddProfile.TabIndex = 52;
            btnAddProfile.Text = "افزودن پروفایل";
            btnAddProfile.UseVisualStyleBackColor = true;
            btnAddProfile.Click += btnAddProfile_Click;
            // 
            // btnDelProfile
            // 
            btnDelProfile.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            btnDelProfile.Location = new Point(352, 8);
            btnDelProfile.Name = "btnDelProfile";
            btnDelProfile.Size = new Size(104, 40);
            btnDelProfile.TabIndex = 53;
            btnDelProfile.Text = "حذف پروفایل";
            btnDelProfile.UseVisualStyleBackColor = true;
            btnDelProfile.Click += btnDelProfile_Click;
            // 
            // btnBackup
            // 
            btnBackup.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            btnBackup.Location = new Point(122, 8);
            btnBackup.Name = "btnBackup";
            btnBackup.Size = new Size(104, 40);
            btnBackup.TabIndex = 54;
            btnBackup.Text = "بکاپ";
            btnBackup.UseVisualStyleBackColor = true;
            btnBackup.Click += btnBackup_Click;
            // 
            // btnRestore
            // 
            btnRestore.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            btnRestore.Location = new Point(12, 8);
            btnRestore.Name = "btnRestore";
            btnRestore.Size = new Size(104, 40);
            btnRestore.TabIndex = 55;
            btnRestore.Text = "ریستور";
            btnRestore.UseVisualStyleBackColor = true;
            btnRestore.Click += btnRestore_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(932, 397);
            Controls.Add(btnRestore);
            Controls.Add(btnBackup);
            Controls.Add(btnDelProfile);
            Controls.Add(btnAddProfile);
            Controls.Add(cmbProfile);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(checkAll);
            Controls.Add(cmbCurrency);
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
            Controls.Add(checkDones);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(btnReport);
            Controls.Add(label2);
            Controls.Add(btnDelAll);
            Controls.Add(btnEdit);
            Controls.Add(btnDeletePerson);
            Controls.Add(label1);
            Controls.Add(lstPeople);
            Controls.Add(btnViewAccount);
            Controls.Add(btnAddPerson);
            Font = new Font("B Nazanin", 10F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "MainForm";
            RightToLeft = RightToLeft.Yes;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "نرم‌افزار حسابداری";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnAddPerson;
        private System.Windows.Forms.Button btnViewAccount;
        private System.Windows.Forms.ListBox lstPeople;
        private System.Windows.Forms.Label label1;
        private Button btnDeletePerson;
        private Button btnEdit;
        private Button btnDelAll;
        private Label label2;
        private Button btnReport;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private CheckBox checkDones;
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
        private ComboBox cmbCurrency;
        private CheckBox checkAll;

        private void ValidateNumericInput(object sender, KeyPressEventArgs e)
        {
            // Allow digits (0-9) and backspace
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true; // Block the input
            }

            // Optional: Limit length (e.g., 2 digits for day/month, 4 for year)
            TextBox textBox = (TextBox)sender;
            if (char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                int maxLength = (textBox.Name.Contains("Year")) ? 4 : 2;
                if (textBox.Text.Length >= maxLength && textBox.SelectedText.Length == 0)
                {
                    e.Handled = true;
                }
            }
        }

        private Label label8;
        private Label label9;
        private ComboBox cmbProfile;
        private Button btnAddProfile;
        private Button btnDelProfile;
        private Button btnBackup;
        private Button btnRestore;
    }
}
