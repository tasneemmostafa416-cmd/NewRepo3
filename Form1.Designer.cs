namespace WinFormsApp4
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnNext = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnPhone = new TextBox();
            txtAge = new TextBox();
            txtName = new TextBox();
            rbEmergency = new RadioButton();
            SuspendLayout();
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.SteelBlue;
            btnNext.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNext.ForeColor = Color.White;
            btnNext.Location = new Point(436, 293);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(136, 41);
            btnNext.TabIndex = 0;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(12, 50);
            label1.Name = "label1";
            label1.Size = new Size(80, 31);
            label1.TabIndex = 1;
            label1.Text = "Name:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(26, 105);
            label2.Name = "label2";
            label2.Size = new Size(60, 31);
            label2.TabIndex = 2;
            label2.Text = "Aga:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 162);
            label3.Name = "label3";
            label3.Size = new Size(83, 31);
            label3.TabIndex = 3;
            label3.Text = "Phone:";
            label3.Click += label3_Click;
            // 
            // btnPhone
            // 
            btnPhone.BackColor = Color.Honeydew;
            btnPhone.Location = new Point(165, 168);
            btnPhone.Name = "btnPhone";
            btnPhone.Size = new Size(125, 27);
            btnPhone.TabIndex = 4;
            // 
            // txtAge
            // 
            txtAge.BackColor = Color.Honeydew;
            txtAge.Location = new Point(165, 111);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(125, 27);
            txtAge.TabIndex = 5;
            // 
            // txtName
            // 
            txtName.BackColor = Color.Honeydew;
            txtName.Location = new Point(165, 56);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 6;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // rbEmergency
            // 
            rbEmergency.AutoSize = true;
            rbEmergency.BackColor = Color.Tomato;
            rbEmergency.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbEmergency.ForeColor = SystemColors.ButtonHighlight;
            rbEmergency.Location = new Point(67, 260);
            rbEmergency.Name = "rbEmergency";
            rbEmergency.Size = new Size(124, 29);
            rbEmergency.TabIndex = 7;
            rbEmergency.TabStop = true;
            rbEmergency.Text = "emergiency";
            rbEmergency.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(rbEmergency);
            Controls.Add(txtName);
            Controls.Add(txtAge);
            Controls.Add(btnPhone);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnNext);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox btnPhone;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.RadioButton rbEmergency;
        public Label label1;
        public Label label2;
        public Button btnNext;
    }
}
