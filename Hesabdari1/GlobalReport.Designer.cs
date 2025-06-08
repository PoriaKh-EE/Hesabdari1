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
            SuspendLayout();
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("B Nazanin", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblTotal.Location = new Point(118, 554);
            lblTotal.Name = "lblTotal";
            lblTotal.RightToLeft = RightToLeft.No;
            lblTotal.Size = new Size(128, 45);
            lblTotal.TabIndex = 18;
            lblTotal.Text = ":جمع کل";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            btnCancel.Location = new Point(12, 564);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 35);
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
            listPeople.Location = new Point(12, 138);
            listPeople.Name = "listPeople";
            listPeople.RightToLeftLayout = true;
            listPeople.Size = new Size(443, 367);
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
            label1.Location = new Point(12, 9);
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
            label2.Location = new Point(12, 54);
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
            label3.Location = new Point(12, 96);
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
            lblNumTx.Location = new Point(207, 96);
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
            lblDate.Location = new Point(207, 54);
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
            lblCur.Location = new Point(207, 9);
            lblCur.Name = "lblCur";
            lblCur.RightToLeft = RightToLeft.No;
            lblCur.Size = new Size(248, 30);
            lblCur.TabIndex = 35;
            lblCur.Text = ":تعداد تراکنش ها";
            lblCur.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSum
            // 
            lblSum.Font = new Font("B Nazanin", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 178);
            lblSum.Location = new Point(216, 554);
            lblSum.Name = "lblSum";
            lblSum.RightToLeft = RightToLeft.No;
            lblSum.Size = new Size(248, 51);
            lblSum.TabIndex = 36;
            lblSum.Text = "9000000000 (بدهی)";
            lblSum.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnExport
            // 
            btnExport.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            btnExport.Location = new Point(12, 511);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(100, 35);
            btnExport.TabIndex = 37;
            btnExport.Text = "اکسل";
            btnExport.Click += btnExport_Click;
            // 
            // GlobalReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(467, 611);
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
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Text = "گزارش کل";
            Load += GlobalReport_Load;
            ResumeLayout(false);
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
    }
}