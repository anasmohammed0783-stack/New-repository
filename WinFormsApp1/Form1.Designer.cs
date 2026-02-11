namespace WinFormsApp1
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            Btn_Plus = new Button();
            Btn_Subtract = new Button();
            btn_multipply = new Button();
            Btn_Divide = new Button();
            button5 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label_res = new Label();
            label4 = new Label();
            button7 = new Button();
            label5 = new Label();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(182, 51);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(182, 106);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 1;
            // 
            // Btn_Plus
            // 
            Btn_Plus.Location = new Point(451, 43);
            Btn_Plus.Name = "Btn_Plus";
            Btn_Plus.Size = new Size(75, 35);
            Btn_Plus.TabIndex = 2;
            Btn_Plus.Text = "+";
            Btn_Plus.UseVisualStyleBackColor = true;
            Btn_Plus.Click += button1_Click;
            // 
            // Btn_Subtract
            // 
            Btn_Subtract.Location = new Point(451, 114);
            Btn_Subtract.Name = "Btn_Subtract";
            Btn_Subtract.Size = new Size(75, 35);
            Btn_Subtract.TabIndex = 3;
            Btn_Subtract.Text = "-";
            Btn_Subtract.UseVisualStyleBackColor = true;
            Btn_Subtract.Click += button2_Click;
            // 
            // btn_multipply
            // 
            btn_multipply.Location = new Point(591, 114);
            btn_multipply.Name = "btn_multipply";
            btn_multipply.Size = new Size(75, 35);
            btn_multipply.TabIndex = 4;
            btn_multipply.Text = "x";
            btn_multipply.UseVisualStyleBackColor = true;
            btn_multipply.Click += button3_Click;
            // 
            // Btn_Divide
            // 
            Btn_Divide.Location = new Point(591, 43);
            Btn_Divide.Name = "Btn_Divide";
            Btn_Divide.Size = new Size(75, 35);
            Btn_Divide.TabIndex = 5;
            Btn_Divide.Text = "/";
            Btn_Divide.UseVisualStyleBackColor = true;
            Btn_Divide.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(127, 192);
            button5.Name = "button5";
            button5.Size = new Size(75, 35);
            button5.TabIndex = 6;
            button5.Text = "CLEAR";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(68, 59);
            label1.Name = "label1";
            label1.Size = new Size(64, 15);
            label1.TabIndex = 8;
            label1.Text = "NUMBER 1";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(68, 114);
            label2.Name = "label2";
            label2.Size = new Size(64, 15);
            label2.TabIndex = 9;
            label2.Text = "NUMBER 2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(86, 275);
            label3.Name = "label3";
            label3.Size = new Size(46, 15);
            label3.TabIndex = 11;
            label3.Text = "RESULT";
            label3.Click += label3_Click;
            // 
            // label_res
            // 
            label_res.AutoSize = true;
            label_res.Location = new Point(244, 275);
            label_res.Name = "label_res";
            label_res.Size = new Size(0, 15);
            label_res.TabIndex = 12;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(220, 275);
            label4.Name = "label4";
            label4.Size = new Size(0, 15);
            label4.TabIndex = 13;
            // 
            // button7
            // 
            button7.Location = new Point(257, 192);
            button7.Name = "button7";
            button7.Size = new Size(75, 35);
            button7.TabIndex = 14;
            button7.Text = "EXIT";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click_1;
            // 
            // label5
            // 
            label5.Location = new Point(0, 0);
            label5.Name = "label5";
            label5.Size = new Size(100, 23);
            label5.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(button7);
            Controls.Add(label4);
            Controls.Add(label_res);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button5);
            Controls.Add(Btn_Divide);
            Controls.Add(btn_multipply);
            Controls.Add(Btn_Subtract);
            Controls.Add(Btn_Plus);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private Button Btn_Plus;
        private Button Btn_Subtract;
        private Button btn_multipply;
        private Button Btn_Divide;
        private Button button5;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label_res;
        private Label label4;
        private Button button6;
        private Button button7;
        private Label label5;
    }
}
