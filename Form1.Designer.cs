namespace calculator
{
    partial class calculator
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
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn0 = new Button();
            btn00 = new Button();
            btn9 = new Button();
            btnn = new Button();
            btn8 = new Button();
            btn7 = new Button();
            btn6 = new Button();
            btnclear = new Button();
            btnequal = new Button();
            btndivi = new Button();
            btnmutiply = new Button();
            btnplus = new Button();
            btnminus = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Cursor = Cursors.IBeam;
            textBox1.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(12, 39);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(380, 77);
            textBox1.TabIndex = 0;
            textBox1.Text = "0";
            textBox1.TextAlign = HorizontalAlignment.Right;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // btn1
            // 
            btn1.Location = new Point(12, 252);
            btn1.Name = "btn1";
            btn1.Size = new Size(65, 51);
            btn1.TabIndex = 1;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += button1_Click;
            // 
            // btn2
            // 
            btn2.Location = new Point(83, 252);
            btn2.Name = "btn2";
            btn2.Size = new Size(65, 51);
            btn2.TabIndex = 2;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += btn2_Click;
            // 
            // btn3
            // 
            btn3.Location = new Point(154, 252);
            btn3.Name = "btn3";
            btn3.Size = new Size(65, 51);
            btn3.TabIndex = 3;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += btn3_Click;
            // 
            // btn4
            // 
            btn4.Location = new Point(12, 195);
            btn4.Name = "btn4";
            btn4.Size = new Size(65, 51);
            btn4.TabIndex = 4;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += btn4_Click;
            // 
            // btn5
            // 
            btn5.Location = new Point(83, 195);
            btn5.Name = "btn5";
            btn5.Size = new Size(65, 51);
            btn5.TabIndex = 5;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += btn5_Click;
            // 
            // btn0
            // 
            btn0.Location = new Point(83, 309);
            btn0.Name = "btn0";
            btn0.Size = new Size(65, 51);
            btn0.TabIndex = 6;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += btn0_Click;
            // 
            // btn00
            // 
            btn00.Location = new Point(12, 309);
            btn00.Name = "btn00";
            btn00.Size = new Size(65, 51);
            btn00.TabIndex = 7;
            btn00.Text = "00";
            btn00.UseVisualStyleBackColor = true;
            btn00.Click += btn_Click;
            // 
            // btn9
            // 
            btn9.Location = new Point(154, 138);
            btn9.Name = "btn9";
            btn9.Size = new Size(65, 51);
            btn9.TabIndex = 8;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += btn9_Click;
            // 
            // btnn
            // 
            btnn.Location = new Point(154, 309);
            btnn.Name = "btnn";
            btnn.Size = new Size(65, 51);
            btnn.TabIndex = 9;
            btnn.Text = ".";
            btnn.UseVisualStyleBackColor = true;
            btnn.Click += btnn_Click;
            // 
            // btn8
            // 
            btn8.Location = new Point(83, 138);
            btn8.Name = "btn8";
            btn8.Size = new Size(65, 51);
            btn8.TabIndex = 10;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += btn8_Click;
            // 
            // btn7
            // 
            btn7.Location = new Point(12, 138);
            btn7.Name = "btn7";
            btn7.Size = new Size(65, 51);
            btn7.TabIndex = 11;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += btn7_Click;
            // 
            // btn6
            // 
            btn6.Location = new Point(154, 195);
            btn6.Name = "btn6";
            btn6.Size = new Size(65, 51);
            btn6.TabIndex = 12;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += btn6_Click;
            // 
            // btnclear
            // 
            btnclear.Location = new Point(296, 138);
            btnclear.Name = "btnclear";
            btnclear.Size = new Size(96, 108);
            btnclear.TabIndex = 14;
            btnclear.Text = "clear";
            btnclear.UseVisualStyleBackColor = true;
            btnclear.Click += btnclear_Click;
            // 
            // btnequal
            // 
            btnequal.BackColor = SystemColors.MenuHighlight;
            btnequal.Location = new Point(296, 252);
            btnequal.Name = "btnequal";
            btnequal.Size = new Size(96, 108);
            btnequal.TabIndex = 15;
            btnequal.Text = "=";
            btnequal.UseVisualStyleBackColor = false;
            btnequal.Click += btnequal_Click;
            // 
            // btndivi
            // 
            btndivi.Location = new Point(225, 138);
            btndivi.Name = "btndivi";
            btndivi.Size = new Size(65, 51);
            btndivi.TabIndex = 16;
            btndivi.Text = "/";
            btndivi.UseVisualStyleBackColor = true;
            btndivi.Click += btndivi_Click;
            // 
            // btnmutiply
            // 
            btnmutiply.Location = new Point(225, 195);
            btnmutiply.Name = "btnmutiply";
            btnmutiply.Size = new Size(65, 51);
            btnmutiply.TabIndex = 17;
            btnmutiply.Text = "*";
            btnmutiply.UseVisualStyleBackColor = true;
            btnmutiply.Click += btnmutiply_Click;
            // 
            // btnplus
            // 
            btnplus.Location = new Point(225, 252);
            btnplus.Name = "btnplus";
            btnplus.Size = new Size(65, 51);
            btnplus.TabIndex = 18;
            btnplus.Text = "+";
            btnplus.UseVisualStyleBackColor = true;
            btnplus.Click += btnplus_Click;
            // 
            // btnminus
            // 
            btnminus.Location = new Point(225, 309);
            btnminus.Name = "btnminus";
            btnminus.Size = new Size(65, 51);
            btnminus.TabIndex = 19;
            btnminus.Text = "-";
            btnminus.UseVisualStyleBackColor = true;
            btnminus.Click += btnminus_Click;
            // 
            // calculator
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(402, 366);
            Controls.Add(btnminus);
            Controls.Add(btnplus);
            Controls.Add(btnmutiply);
            Controls.Add(btndivi);
            Controls.Add(btnequal);
            Controls.Add(btnclear);
            Controls.Add(btn6);
            Controls.Add(btn7);
            Controls.Add(btn8);
            Controls.Add(btnn);
            Controls.Add(btn9);
            Controls.Add(btn00);
            Controls.Add(btn0);
            Controls.Add(btn5);
            Controls.Add(btn4);
            Controls.Add(btn3);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Controls.Add(textBox1);
            Name = "calculator";
            Text = "calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Button btn4;
        private Button btn5;
        private Button btn0;
        private Button btn00;
        private Button btn9;
        private Button btnn;
        private Button btn8;
        private Button btn7;
        private Button btn6;
        private Button btnclear;
        private Button btnequal;
        private Button btndivi;
        private Button btnmutiply;
        private Button btnplus;
        private Button btnminus;
    }
}
