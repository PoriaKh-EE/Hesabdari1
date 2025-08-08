namespace Hesabdari1
{
    partial class GlobalReport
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
            lblTotal = new Label();
            btnCancel = new Button();
            listPeople = new ListView();
            colName = new ColumnHeader();
            colType = new ColumnHeader();
            colAmount = new ColumnHeader();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            lblNumTx = new Label();
            lblDate = new Label();
            lblCur = new Label();
            lblSum = new Label();
            btnExport = new Button();
            checkAll = new CheckBox();
            cmbCurrency = new ComboBox();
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
            checkDones = new CheckBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label8 = new Label();
            btnSubmit = new Button();
            SuspendLayout();
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("B Nazanin", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblTotal.Location = new Point(640, 381);
            lblTotal.Name = "lblTotal";
            lblTotal.RightToLeft = RightToLeft.No;
            lblTotal.Size = new Size(128, 45);
            lblTotal.TabIndex = 18;
            lblTotal.Text = ":جمع کل";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("B Nazanin", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 178);
            btnCancel.Location = new Point(640, 559);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(124, 48);
            btnCancel.TabIndex = 28;
            btnCancel.Text = "خروج";
            btnCancel.Click += btnCancel_Click;
            // 
            // listPeople
            // 
            listPeople.Columns.AddRange(new ColumnHeader[] { colName, colType, colAmount });
            listPeople.Font = new Font("B Nazanin", 13F, FontStyle.Bold);
            listPeople.FullRowSelect = true;
            listPeople.GridLines = true;
            listPeople.Location = new Point(12, 146);
            listPeople.Name = "listPeople";
            listPeople.RightToLeft = RightToLeft.Yes;
            listPeople.RightToLeftLayout = true;
            listPeople.Size = new Size(454, 407);
            listPeople.TabIndex = 29;
            listPeople.UseCompatibleStateImageBehavior = false;
            listPeople.View = View.Details;
            listPeople.ColumnClick += ListPeople_ColumnClick;
            // 
            // colName
            // 
            colName.Text = "نام";
            colName.Width = 150;
            // 
            // colType
            // 
            colType.Text = "نوع";
            colType.TextAlign = HorizontalAlignment.Center;
            colType.Width = 80;
            // 
            // colAmount
            // 
            colAmount.Text = "مبلغ";
            colAmount.TextAlign = HorizontalAlignment.Center;
            colAmount.Width = 210;
            // 
            // label1
            // 
            label1.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label1.Location = new Point(355, 9);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.No;
            label1.Size = new Size(100, 30);
            label1.TabIndex = 30;
            label1.Text = ":نوع ارز";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            label2.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label2.Location = new Point(341, 55);
            label2.Name = "label2";
            label2.RightToLeft = RightToLeft.No;
            label2.Size = new Size(114, 30);
            label2.TabIndex = 31;
            label2.Text = ":تاریخ";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            label3.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label3.Location = new Point(314, 100);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.No;
            label3.Size = new Size(141, 30);
            label3.TabIndex = 32;
            label3.Text = ":تعداد تراکنش ها";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblNumTx
            // 
            lblNumTx.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblNumTx.Location = new Point(12, 100);
            lblNumTx.Name = "lblNumTx";
            lblNumTx.RightToLeft = RightToLeft.No;
            lblNumTx.Size = new Size(248, 30);
            lblNumTx.TabIndex = 33;
            lblNumTx.Text = ":تعداد تراکنش ها";
            lblNumTx.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDate
            // 
            lblDate.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblDate.Location = new Point(12, 55);
            lblDate.Name = "lblDate";
            lblDate.RightToLeft = RightToLeft.No;
            lblDate.Size = new Size(248, 30);
            lblDate.TabIndex = 34;
            lblDate.Text = ":تعداد تراکنش ها";
            lblDate.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCur
            // 
            lblCur.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblCur.Location = new Point(12, 9);
            lblCur.Name = "lblCur";
            lblCur.RightToLeft = RightToLeft.No;
            lblCur.Size = new Size(248, 30);
            lblCur.TabIndex = 35;
            lblCur.Text = ":تعداد تراکنش ها";
            lblCur.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSum
            // 
            lblSum.BorderStyle = BorderStyle.Fixed3D;
            lblSum.FlatStyle = FlatStyle.Popup;
            lblSum.Font = new Font("B Nazanin", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 178);
            lblSum.Location = new Point(489, 444);
            lblSum.Name = "lblSum";
            lblSum.RightToLeft = RightToLeft.No;
            lblSum.Size = new Size(279, 51);
            lblSum.TabIndex = 36;
            lblSum.Text = "9000000000 (بدهی)";
            lblSum.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnExport
            // 
            btnExport.Font = new Font("B Nazanin", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 178);
            btnExport.Location = new Point(12, 561);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(124, 44);
            btnExport.TabIndex = 37;
            btnExport.Text = "اکسل";
            btnExport.Click += btnExport_Click;
            // 
            // checkAll
            // 
            checkAll.AutoSize = true;
            checkAll.Location = new Point(645, 279);
            checkAll.Name = "checkAll";
            checkAll.Size = new Size(47, 19);
            checkAll.TabIndex = 84;
            checkAll.Text = "همه";
            checkAll.UseVisualStyleBackColor = true;
            checkAll.CheckedChanged += checkAll_CheckedChanged;
            // 
            // cmbCurrency
            // 
            cmbCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCurrency.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            cmbCurrency.Items.AddRange(new object[] { "ریال", "دلار", "طلا" });
            cmbCurrency.Location = new Point(489, 147);
            cmbCurrency.Name = "cmbCurrency";
            cmbCurrency.Size = new Size(203, 34);
            cmbCurrency.TabIndex = 83;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(563, 246);
            label14.Name = "label14";
            label14.Size = new Size(12, 15);
            label14.TabIndex = 82;
            label14.Text = "/";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(630, 246);
            label15.Name = "label15";
            label15.Size = new Size(12, 15);
            label15.TabIndex = 81;
            label15.Text = "/";
            // 
            // txtYearTo
            // 
            txtYearTo.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtYearTo.Location = new Point(489, 240);
            txtYearTo.Name = "txtYearTo";
            txtYearTo.RightToLeft = RightToLeft.No;
            txtYearTo.Size = new Size(72, 33);
            txtYearTo.TabIndex = 80;
            // 
            // txtMonthTo
            // 
            txtMonthTo.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtMonthTo.Location = new Point(583, 240);
            txtMonthTo.Name = "txtMonthTo";
            txtMonthTo.RightToLeft = RightToLeft.No;
            txtMonthTo.Size = new Size(42, 33);
            txtMonthTo.TabIndex = 79;
            // 
            // txtDayTo
            // 
            txtDayTo.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtDayTo.Location = new Point(650, 240);
            txtDayTo.Name = "txtDayTo";
            txtDayTo.RightToLeft = RightToLeft.No;
            txtDayTo.Size = new Size(42, 33);
            txtDayTo.TabIndex = 78;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(563, 206);
            label13.Name = "label13";
            label13.Size = new Size(12, 15);
            label13.TabIndex = 77;
            label13.Text = "/";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(630, 206);
            label12.Name = "label12";
            label12.Size = new Size(12, 15);
            label12.TabIndex = 76;
            label12.Text = "/";
            // 
            // txtYearFrom
            // 
            txtYearFrom.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtYearFrom.Location = new Point(489, 200);
            txtYearFrom.Name = "txtYearFrom";
            txtYearFrom.RightToLeft = RightToLeft.No;
            txtYearFrom.Size = new Size(72, 33);
            txtYearFrom.TabIndex = 75;
            // 
            // txtMonthFrom
            // 
            txtMonthFrom.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtMonthFrom.Location = new Point(583, 200);
            txtMonthFrom.Name = "txtMonthFrom";
            txtMonthFrom.RightToLeft = RightToLeft.No;
            txtMonthFrom.Size = new Size(42, 33);
            txtMonthFrom.TabIndex = 74;
            // 
            // txtDayFrom
            // 
            txtDayFrom.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtDayFrom.Location = new Point(650, 200);
            txtDayFrom.Name = "txtDayFrom";
            txtDayFrom.RightToLeft = RightToLeft.No;
            txtDayFrom.Size = new Size(42, 33);
            txtDayFrom.TabIndex = 73;
            // 
            // checkDones
            // 
            checkDones.AutoSize = true;
            checkDones.Location = new Point(553, 326);
            checkDones.Name = "checkDones";
            checkDones.Size = new Size(40, 19);
            checkDones.TabIndex = 72;
            checkDones.Text = "بله";
            checkDones.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label7.Location = new Point(613, 321);
            label7.Name = "label7";
            label7.RightToLeft = RightToLeft.Yes;
            label7.Size = new Size(151, 30);
            label7.TabIndex = 71;
            label7.Text = "شامل تسویه شده ها؟";
            label7.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label6.Location = new Point(698, 243);
            label6.Name = "label6";
            label6.RightToLeft = RightToLeft.Yes;
            label6.Size = new Size(66, 30);
            label6.TabIndex = 70;
            label6.Text = "تاریخ تا:";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            label5.Font = new Font("B Nazanin", 24F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label5.Location = new Point(491, 9);
            label5.Name = "label5";
            label5.RightToLeft = RightToLeft.Yes;
            label5.Size = new Size(266, 76);
            label5.TabIndex = 69;
            label5.Text = "گزارش کلی:";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label4.Location = new Point(697, 203);
            label4.Name = "label4";
            label4.RightToLeft = RightToLeft.Yes;
            label4.Size = new Size(67, 30);
            label4.TabIndex = 68;
            label4.Text = "تاریخ از:";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label8.Location = new Point(729, 147);
            label8.Name = "label8";
            label8.RightToLeft = RightToLeft.Yes;
            label8.Size = new Size(35, 30);
            label8.TabIndex = 67;
            label8.Text = "ارز:";
            label8.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnSubmit
            // 
            btnSubmit.Font = new Font("B Nazanin", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 178);
            btnSubmit.Location = new Point(640, 505);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(124, 48);
            btnSubmit.TabIndex = 85;
            btnSubmit.Text = "دریافت";
            btnSubmit.Click += btnSubmit_Click;
            // 
            // GlobalReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(786, 611);
            Controls.Add(btnSubmit);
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
            Controls.Add(label8);
            Controls.Add(btnExport);
            Controls.Add(lblSum);
            Controls.Add(lblCur);
            Controls.Add(lblDate);
            Controls.Add(lblNumTx);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(listPeople);
            Controls.Add(lblTotal);
            Controls.Add(btnCancel);
            Name = "GlobalReport";
            RightToLeft = RightToLeft.No;
            RightToLeftLayout = true;
            Text = "گزارش کل";
            Load += GlobalReport_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTotal;
        private Button btnCancel;
        private ListView listPeople;
        private ColumnHeader colName;
        private ColumnHeader colType;
        private ColumnHeader colAmount;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label lblNumTx;
        private Label lblDate;
        private Label lblCur;
        private Label lblSum;
        private Button btnExport;
        private CheckBox checkAll;
        private ComboBox cmbCurrency;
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
        private CheckBox checkDones;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label8;
        private Button btnSubmit;
    }
}