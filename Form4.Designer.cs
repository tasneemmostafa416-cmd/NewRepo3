namespace WinFormsApp4
{
    partial class Form4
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
            label2 = new Label();
            radioCash = new RadioButton();
            groupBox1 = new GroupBox();
            radioVisa = new RadioButton();
            btnPay = new Button();
            lblPrice = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.MidnightBlue;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(21, 44);
            label1.Name = "label1";
            label1.Size = new Size(192, 31);
            label1.TabIndex = 0;
            label1.Text = "Detection Value:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(239, 55);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 1;
            // 
            // radioCash
            // 
            radioCash.AutoSize = true;
            radioCash.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radioCash.Location = new Point(19, 88);
            radioCash.Name = "radioCash";
            radioCash.Size = new Size(97, 42);
            radioCash.TabIndex = 2;
            radioCash.TabStop = true;
            radioCash.Text = "Cash";
            radioCash.UseVisualStyleBackColor = true;
            radioCash.CheckedChanged += radioCash_CheckedChanged_1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioVisa);
            groupBox1.Controls.Add(radioCash);
            groupBox1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(2, 112);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(364, 232);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Payment Via";
            // 
            // radioVisa
            // 
            radioVisa.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radioVisa.Location = new Point(19, 136);
            radioVisa.Name = "radioVisa";
            radioVisa.Size = new Size(136, 56);
            radioVisa.TabIndex = 4;
            radioVisa.TabStop = true;
            radioVisa.Text = "Visa";
            radioVisa.UseVisualStyleBackColor = true;
            radioVisa.CheckedChanged += radioVisa_CheckedChanged_1;
            // 
            // btnPay
            // 
            btnPay.BackColor = Color.SteelBlue;
            btnPay.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPay.Location = new Point(509, 351);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(237, 52);
            btnPay.TabIndex = 4;
            btnPay.Text = "Confirm Payment";
            btnPay.UseVisualStyleBackColor = false;
            btnPay.Click += button1_Click;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.BackColor = SystemColors.Control;
            lblPrice.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPrice.Location = new Point(245, 44);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(65, 28);
            lblPrice.TabIndex = 5;
            lblPrice.Text = "label3";
            lblPrice.Click += lblPrice_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(lblPrice);
            Controls.Add(btnPay);
            Controls.Add(groupBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form4";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form4";
            Load += Form4_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private RadioButton radioCash;
        private GroupBox groupBox1;
        private RadioButton radioVisa;
        private Button btnPay;
        private Label lblPrice;
    }
}