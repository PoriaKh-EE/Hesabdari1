namespace Hesabdari1
{
    partial class AiReport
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
            btnCancel = new Button();
            txtReport = new TextBox();
            txtApi = new TextBox();
            btnSubmit = new Button();
            label1 = new Label();
            SuspendLayout();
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
            // txtReport
            // 
            txtReport.Font = new Font("B Nazanin", 18F, FontStyle.Bold, GraphicsUnit.Point, 178);
            txtReport.Location = new Point(12, 12);
            txtReport.Multiline = true;
            txtReport.Name = "txtReport";
            txtReport.ScrollBars = ScrollBars.Vertical;
            txtReport.Size = new Size(1192, 546);
            txtReport.TabIndex = 36;
            txtReport.Text = "صبر کنید.";
            // 
            // txtApi
            // 
            txtApi.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtApi.Location = new Point(622, 568);
            txtApi.Name = "txtApi";
            txtApi.RightToLeft = RightToLeft.No;
            txtApi.Size = new Size(404, 33);
            txtApi.TabIndex = 37;
            // 
            // btnSubmit
            // 
            btnSubmit.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            btnSubmit.Location = new Point(1104, 568);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(100, 35);
            btnSubmit.TabIndex = 38;
            btnSubmit.Text = "دریافت";
            btnSubmit.Click += btnSubmit_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1032, 577);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.No;
            label1.Size = new Size(46, 15);
            label1.TabIndex = 39;
            label1.Text = "APIkey:";
            // 
            // AiReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1216, 611);
            Controls.Add(label1);
            Controls.Add(btnSubmit);
            Controls.Add(txtApi);
            Controls.Add(txtReport);
            Controls.Add(btnCancel);
            Name = "AiReport";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Text = "گزارش دستیار";
            Load += AiReport_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnCancel;
        private TextBox txtReport;
        private TextBox txtApi;
        private Button btnSubmit;
        private Label label1;
    }
}