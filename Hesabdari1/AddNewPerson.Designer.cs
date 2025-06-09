namespace Hesabdari1
{
    partial class AddNewPerson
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
            label1 = new Label();
            txtName = new TextBox();
            btnCancel = new Button();
            btnSave = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtPhone = new TextBox();
            txtAdr = new TextBox();
            txtDesc = new TextBox();
            label5 = new Label();
            lblCurrentProfile = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            label1.Location = new Point(317, 85);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.Yes;
            label1.Size = new Size(34, 30);
            label1.TabIndex = 0;
            label1.Text = "نام:";
            label1.Click += label1_Click;
            // 
            // txtName
            // 
            txtName.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            txtName.Location = new Point(36, 78);
            txtName.Name = "txtName";
            txtName.RightToLeft = RightToLeft.Yes;
            txtName.Size = new Size(275, 37);
            txtName.TabIndex = 1;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnCancel.Location = new Point(312, 404);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 35);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "لغو";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            btnSave.Location = new Point(18, 404);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 35);
            btnSave.TabIndex = 3;
            btnSave.Text = "ذخیره";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            label2.Location = new Point(317, 135);
            label2.Name = "label2";
            label2.RightToLeft = RightToLeft.Yes;
            label2.Size = new Size(95, 30);
            label2.TabIndex = 4;
            label2.Text = "شماره تماس:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            label3.Location = new Point(317, 198);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.Yes;
            label3.Size = new Size(56, 30);
            label3.TabIndex = 5;
            label3.Text = "آدرس:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            label4.Location = new Point(317, 296);
            label4.Name = "label4";
            label4.RightToLeft = RightToLeft.Yes;
            label4.Size = new Size(80, 30);
            label4.TabIndex = 6;
            label4.Text = "توضیحات:";
            // 
            // txtPhone
            // 
            txtPhone.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            txtPhone.Location = new Point(36, 132);
            txtPhone.Name = "txtPhone";
            txtPhone.RightToLeft = RightToLeft.Yes;
            txtPhone.Size = new Size(275, 37);
            txtPhone.TabIndex = 2;
            txtPhone.KeyPress += txtPhone_KeyPress;
            // 
            // txtAdr
            // 
            txtAdr.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            txtAdr.Location = new Point(36, 195);
            txtAdr.Multiline = true;
            txtAdr.Name = "txtAdr";
            txtAdr.RightToLeft = RightToLeft.Yes;
            txtAdr.Size = new Size(275, 80);
            txtAdr.TabIndex = 3;
            // 
            // txtDesc
            // 
            txtDesc.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            txtDesc.Location = new Point(36, 296);
            txtDesc.Multiline = true;
            txtDesc.Name = "txtDesc";
            txtDesc.RightToLeft = RightToLeft.Yes;
            txtDesc.Size = new Size(275, 80);
            txtDesc.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            label5.Location = new Point(317, 28);
            label5.Name = "label5";
            label5.RightToLeft = RightToLeft.Yes;
            label5.Size = new Size(66, 30);
            label5.TabIndex = 8;
            label5.Text = "پروفایل:";
            // 
            // lblCurrentProfile
            // 
            lblCurrentProfile.Font = new Font("B Nazanin", 14F, FontStyle.Bold);
            lblCurrentProfile.Location = new Point(36, 28);
            lblCurrentProfile.Name = "lblCurrentProfile";
            lblCurrentProfile.RightToLeft = RightToLeft.Yes;
            lblCurrentProfile.Size = new Size(275, 30);
            lblCurrentProfile.TabIndex = 9;
            // 
            // AddNewPerson
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(423, 453);
            Controls.Add(lblCurrentProfile);
            Controls.Add(label5);
            Controls.Add(txtDesc);
            Controls.Add(txtAdr);
            Controls.Add(txtPhone);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(txtName);
            Controls.Add(label1);
            Font = new Font("B Nazanin", 10F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "AddNewPerson";
            RightToLeft = RightToLeft.Yes;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "افزودن شخص جدید";
            Load += AddNewPerson_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Button btnCancel;
        private Button btnSave;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtPhone;
        private TextBox txtAdr;
        private TextBox txtDesc;
        private Label label5;
        private Label lblCurrentProfile;
    }
}