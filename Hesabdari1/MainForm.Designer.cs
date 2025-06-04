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
            SuspendLayout();
            // 
            // btnAddPerson
            // 
            btnAddPerson.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnAddPerson.Location = new Point(400, 50);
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
            btnViewAccount.Location = new Point(400, 230);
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
            lstPeople.Location = new Point(30, 50);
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
            label1.Location = new Point(30, 15);
            label1.Name = "label1";
            label1.Size = new Size(350, 30);
            label1.TabIndex = 4;
            label1.Text = "لیست اشخاص";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnDeletePerson
            // 
            btnDeletePerson.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnDeletePerson.Location = new Point(400, 142);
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
            btnEdit.Location = new Point(400, 96);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(150, 40);
            btnEdit.TabIndex = 6;
            btnEdit.Text = "ویرایش";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += button1_Click;
            // 
            // btnDelAll
            // 
            btnDelAll.Location = new Point(30, 285);
            btnDelAll.Name = "btnDelAll";
            btnDelAll.Size = new Size(75, 23);
            btnDelAll.TabIndex = 7;
            btnDelAll.Text = "حذف همه";
            btnDelAll.UseVisualStyleBackColor = true;
            btnDelAll.Click += btnDelAll_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(580, 320);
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
    }
}
