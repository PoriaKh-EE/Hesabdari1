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
            label8 = new Label();
            label9 = new Label();
            cmbProfile = new ComboBox();
            btnAddProfile = new Button();
            btnDelProfile = new Button();
            btnBackup = new Button();
            btnRestore = new Button();
            label3 = new Label();
            label4 = new Label();
            cmbBankAccount = new ComboBox();
            label5 = new Label();
            label6 = new Label();
            btnExit = new Button();
            lblBalance = new Label();
            btnBankManage = new Button();
            SuspendLayout();
            // 
            // btnAddPerson
            // 
            btnAddPerson.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnAddPerson.Location = new Point(400, 148);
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
            btnViewAccount.Text = "مشاهده تراکنش ها";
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
            lstPeople.Size = new Size(350, 193);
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
            btnDeletePerson.Location = new Point(400, 240);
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
            btnEdit.Location = new Point(400, 194);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(150, 40);
            btnEdit.TabIndex = 6;
            btnEdit.Text = "ویرایش";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += button1_Click;
            // 
            // btnDelAll
            // 
            btnDelAll.Location = new Point(12, 353);
            btnDelAll.Name = "btnDelAll";
            btnDelAll.Size = new Size(104, 38);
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
            btnReport.Location = new Point(122, 351);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(240, 40);
            btnReport.TabIndex = 9;
            btnReport.Text = "دریافت گزارش کلی";
            btnReport.UseVisualStyleBackColor = true;
            btnReport.Click += btnReport_Click;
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
            // label3
            // 
            label3.BackColor = SystemColors.Control;
            label3.Font = new Font("B Nazanin", 18F, FontStyle.Bold | FontStyle.Italic | FontStyle.Underline, GraphicsUnit.Point, 178);
            label3.ForeColor = Color.OrangeRed;
            label3.Location = new Point(368, 89);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.No;
            label3.Size = new Size(182, 38);
            label3.TabIndex = 56;
            label3.Text = "بدهی/بستانکاری";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            label4.BackColor = SystemColors.Control;
            label4.Font = new Font("B Nazanin", 18F, FontStyle.Bold | FontStyle.Italic | FontStyle.Underline, GraphicsUnit.Point, 178);
            label4.ForeColor = SystemColors.MenuHighlight;
            label4.Location = new Point(738, 94);
            label4.Name = "label4";
            label4.RightToLeft = RightToLeft.No;
            label4.Size = new Size(182, 38);
            label4.TabIndex = 57;
            label4.Text = "مدیریت حساب";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmbBankAccount
            // 
            cmbBankAccount.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBankAccount.Font = new Font("B Nazanin", 18F, FontStyle.Bold, GraphicsUnit.Point, 178);
            cmbBankAccount.FormattingEnabled = true;
            cmbBankAccount.Location = new Point(581, 162);
            cmbBankAccount.Name = "cmbBankAccount";
            cmbBankAccount.RightToLeft = RightToLeft.Yes;
            cmbBankAccount.Size = new Size(257, 46);
            cmbBankAccount.TabIndex = 58;
            cmbBankAccount.SelectedIndexChanged += cmbBankAccount_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.BackColor = SystemColors.Control;
            label5.Font = new Font("B Nazanin", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 178);
            label5.Location = new Point(858, 162);
            label5.Name = "label5";
            label5.RightToLeft = RightToLeft.No;
            label5.Size = new Size(72, 38);
            label5.TabIndex = 59;
            label5.Text = ":حساب";
            label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            label6.BackColor = SystemColors.Control;
            label6.Font = new Font("B Nazanin", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 178);
            label6.Location = new Point(858, 240);
            label6.Name = "label6";
            label6.RightToLeft = RightToLeft.No;
            label6.Size = new Size(72, 38);
            label6.TabIndex = 60;
            label6.Text = ":موجودی";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnExit
            // 
            btnExit.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            btnExit.Location = new Point(770, 351);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(150, 40);
            btnExit.TabIndex = 61;
            btnExit.Text = "خروج";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += button1_Click_1;
            // 
            // lblBalance
            // 
            lblBalance.BackColor = SystemColors.Control;
            lblBalance.Font = new Font("B Nazanin", 20.25F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 178);
            lblBalance.Location = new Point(581, 240);
            lblBalance.Name = "lblBalance";
            lblBalance.RightToLeft = RightToLeft.No;
            lblBalance.Size = new Size(257, 38);
            lblBalance.TabIndex = 62;
            lblBalance.Text = "صفر تومان ";
            lblBalance.TextAlign = ContentAlignment.MiddleRight;
            lblBalance.Click += lblBalance_Click;
            // 
            // btnBankManage
            // 
            btnBankManage.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnBankManage.Location = new Point(770, 305);
            btnBankManage.Name = "btnBankManage";
            btnBankManage.Size = new Size(150, 40);
            btnBankManage.TabIndex = 63;
            btnBankManage.Text = "مدیریت حساب ها";
            btnBankManage.UseVisualStyleBackColor = true;
            btnBankManage.Click += btnBankManage_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(932, 397);
            Controls.Add(btnBankManage);
            Controls.Add(lblBalance);
            Controls.Add(btnExit);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(cmbBankAccount);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(btnRestore);
            Controls.Add(btnBackup);
            Controls.Add(btnDelProfile);
            Controls.Add(btnAddProfile);
            Controls.Add(cmbProfile);
            Controls.Add(label9);
            Controls.Add(label8);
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
        private Label label3;
        private Label label4;
        private ComboBox cmbBankAccount;
        private Label label5;
        private Label label6;
        private Button btnExit;
        private Label lblBalance;
        private Button btnBankManage;
    }
}
