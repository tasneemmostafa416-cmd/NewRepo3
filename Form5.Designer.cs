namespace WinFormsApp4
{
    partial class Form5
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
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.MidnightBlue;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(0, 9);
            label1.Name = "label1";
            label1.Size = new Size(252, 49);
            label1.TabIndex = 0;
            label1.Text = "Choose  the language";
            label1.Click += label1_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Honeydew;
            button1.Location = new Point(52, 86);
            button1.Name = "button1";
            button1.Size = new Size(143, 29);
            button1.TabIndex = 1;
            button1.Text = "Arabic";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Honeydew;
            button2.Location = new Point(52, 144);
            button2.Name = "button2";
            button2.Size = new Size(143, 29);
            button2.TabIndex = 2;
            button2.Text = "Englisn";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Honeydew;
            button3.Location = new Point(52, 207);
            button3.Name = "button3";
            button3.Size = new Size(143, 29);
            button3.TabIndex = 3;
            button3.Text = "Turkish";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.Honeydew;
            button4.Location = new Point(52, 267);
            button4.Name = "button4";
            button4.Size = new Size(143, 29);
            button4.TabIndex = 4;
            button4.Text = "French";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.Honeydew;
            button5.Location = new Point(52, 332);
            button5.Name = "button5";
            button5.Size = new Size(143, 29);
            button5.TabIndex = 5;
            button5.Text = "Spanish";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.Honeydew;
            button6.Location = new Point(52, 390);
            button6.Name = "button6";
            button6.Size = new Size(143, 29);
            button6.TabIndex = 6;
            button6.Text = "Italian";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label1);
            Name = "Form5";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form5";
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
    }
}