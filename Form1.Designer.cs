namespace Mandelbrot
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
            label1 = new Label();
            label2 = new Label();
            button1 = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            textBox3 = new TextBox();
            label4 = new Label();
            textBox4 = new TextBox();
            button2 = new Button();
            button3 = new Button();
            checkBox1 = new CheckBox();
            label5 = new Label();
            label6 = new Label();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(37, 36);
            label1.Name = "label1";
            label1.Size = new Size(127, 25);
            label1.TabIndex = 0;
            label1.Text = "Middenpunt x:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 97);
            label2.Name = "label2";
            label2.Size = new Size(128, 25);
            label2.TabIndex = 1;
            label2.Text = "Middenpunt y:";
            // 
            // button1
            // 
            button1.Location = new Point(36, 259);
            button1.Name = "button1";
            button1.Size = new Size(263, 60);
            button1.TabIndex = 2;
            button1.Text = "Click to generate the mandelbrot set";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(207, 36);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(150, 31);
            textBox1.TabIndex = 3;
            textBox1.Text = "0";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(207, 91);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(150, 31);
            textBox2.TabIndex = 4;
            textBox2.Text = "0";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(552, 68);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1000, 1000);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            pictureBox1.MouseClick += pictureBox1_MouseClick;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 151);
            label3.Name = "label3";
            label3.Size = new Size(66, 25);
            label3.TabIndex = 6;
            label3.Text = "Schaal:";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(207, 145);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(150, 31);
            textBox3.TabIndex = 7;
            textBox3.Text = "1";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(36, 205);
            label4.Name = "label4";
            label4.Size = new Size(167, 25);
            label4.TabIndex = 8;
            label4.Text = "Max aantal iteraties:";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(207, 199);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(150, 31);
            textBox4.TabIndex = 9;
            textBox4.Text = "100";
            // 
            // button2
            // 
            button2.Location = new Point(331, 259);
            button2.Name = "button2";
            button2.Size = new Size(111, 60);
            button2.TabIndex = 10;
            button2.Text = "Reset";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(366, 170);
            button3.Name = "button3";
            button3.Size = new Size(180, 60);
            button3.TabIndex = 11;
            button3.Text = "RGB";
            button3.Click += rgb_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(57, 434);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(71, 29);
            checkBox1.TabIndex = 12;
            checkBox1.Text = "RGB";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(83, 363);
            label5.Name = "label5";
            label5.Size = new Size(74, 25);
            label5.TabIndex = 13;
            label5.Text = "Kleuren:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(331, 363);
            label6.Name = "label6";
            label6.Size = new Size(117, 25);
            label6.TabIndex = 14;
            label6.Text = "Voorbeelden:";
            // 
            // button4
            // 
            button4.Location = new Point(331, 429);
            button4.Name = "button4";
            button4.Size = new Size(129, 34);
            button4.TabIndex = 15;
            button4.Text = "Voorbeeld 1";
            button4.UseVisualStyleBackColor = true;
            button4.Click += voorbeeld1Click;
            // 
            // button5
            // 
            button5.Location = new Point(331, 486);
            button5.Name = "button5";
            button5.Size = new Size(129, 34);
            button5.TabIndex = 16;
            button5.Text = "Voorbeeld 2";
            button5.Click += voorbeeld2Click;
            // 
            // button6
            // 
            button6.Location = new Point(0, 0);
            button6.Name = "button6";
            button6.Size = new Size(75, 23);
            button6.TabIndex = 0;
            // 
            // button7
            // 
            button7.Location = new Point(331, 553);
            button7.Name = "button7";
            button7.Size = new Size(129, 34);
            button7.TabIndex = 17;
            button7.Text = "Voorbeeld 3";
            button7.UseVisualStyleBackColor = true;
            button7.Click += voorbeeld3Click;
            // 
            // Form1
            // 
            ClientSize = new Size(1620, 1080);
            Controls.Add(button7);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(checkBox1);
            Controls.Add(button2);
            Controls.Add(textBox4);
            Controls.Add(label4);
            Controls.Add(textBox3);
            Controls.Add(label3);
            Controls.Add(pictureBox1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button3);
            Name = "Form1";
            Text = "Mandelbrot Set Generator";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void Button4_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button button1;
        private TextBox textBox1;
        private TextBox textBox2;
        private PictureBox pictureBox1;
        private Label label3;
        private TextBox textBox3;
        private Label label4;
        private TextBox textBox4;
        private Button button2;
        private Button button3;
        private CheckBox checkBox1;
        private Label label5;
        private Label label6;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
    }
}
