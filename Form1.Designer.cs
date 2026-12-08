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
            label5 = new Label();
            label6 = new Label();
            button4 = new Button();
            button5 = new Button();
            button7 = new Button();
            button6 = new Button();
            button8 = new Button();
            button9 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // Middenpunt x label
            // 
            label1.AutoSize = true;
            label1.Location = new Point(37, 36);
            label1.Name = "label1";
            label1.Size = new Size(127, 25);
            label1.TabIndex = 0;
            label1.Text = "Middenpunt x:";
            // 
            // Middenpunt Y label
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 97);
            label2.Name = "label2";
            label2.Size = new Size(128, 25);
            label2.TabIndex = 1;
            label2.Text = "Middenpunt y:";
            // 
            // X textbox
            // 
            textBox1.Location = new Point(207, 36);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(150, 31);
            textBox1.TabIndex = 3;
            textBox1.Text = "0";
            // 
            // y textbox
            // 
            textBox2.Location = new Point(207, 91);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(150, 31);
            textBox2.TabIndex = 4;
            textBox2.Text = "0";
            // 
            // Mandelbrot picturebox
            // 
            pictureBox1.Location = new Point(552, 68);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1000, 1000);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            pictureBox1.MouseClick += pictureBox1_MouseClick;
            // 
            // Scale label
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 151);
            label3.Name = "label3";
            label3.Size = new Size(66, 25);
            label3.TabIndex = 6;
            label3.Text = "Schaal:";
            // 
            // Scale textbox
            // 
            textBox3.Location = new Point(207, 145);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(150, 31);
            textBox3.TabIndex = 7;
            textBox3.Text = "1";
            // 
            // max iterations label
            // 
            label4.AutoSize = true;
            label4.Location = new Point(36, 205);
            label4.Name = "label4";
            label4.Size = new Size(167, 25);
            label4.TabIndex = 8;
            label4.Text = "Max aantal iteraties:";
            // 
            // Kleuren label
            // 
            label5.AutoSize = true;
            label5.Location = new Point(36, 363);
            label5.Name = "label5";
            label5.Size = new Size(74, 25);
            label5.TabIndex = 13;
            label5.Text = "Kleuren:";
            // 
            // Voorbeelden label
            // 
            label6.AutoSize = true;
            label6.Location = new Point(310, 363);
            label6.Name = "label6";
            label6.Size = new Size(117, 25);
            label6.TabIndex = 14;
            label6.Text = "Voorbeelden:";
            // 
            // Iterations textbox
            // 
            textBox4.Location = new Point(207, 199);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(150, 31);
            textBox4.TabIndex = 9;
            textBox4.Text = "100";
            // 
            // Generate button
            // 
            button1.Location = new Point(36, 259);
            button1.Name = "button1";
            button1.Size = new Size(263, 60);
            button1.TabIndex = 2;
            button1.Text = "Click to generate the mandelbrot set";
            button1.UseVisualStyleBackColor = true;
            button1.Click += generate_Click;
            // 
            // Reset button
            // 
            button2.Location = new Point(331, 259);
            button2.Name = "button2";
            button2.Size = new Size(111, 60);
            button2.TabIndex = 10;
            button2.Text = "Reset";
            button2.UseVisualStyleBackColor = true;
            button2.Click += reset_Click;
            // 
            // Abyss color button
            // 
            button3.Location = new Point(38, 503);
            button3.Name = "button3";
            button3.Size = new Size(180, 60);
            button3.TabIndex = 11;
            button3.Text = "Abyss";
            button3.Click += abyss_Click;
            // 
            // Voorbeeld 1 button
            // 
            button4.Location = new Point(310, 416);
            button4.Name = "button4";
            button4.Size = new Size(180, 60);
            button4.TabIndex = 15;
            button4.Text = "River";
            button4.UseVisualStyleBackColor = true;
            button4.Click += voorbeeld1Click;
            // 
            // Voorbeeld 2 button
            // 
            button5.Location = new Point(310, 503);
            button5.Name = "button5";
            button5.Size = new Size(180, 60);
            button5.TabIndex = 16;
            button5.Text = "Skyscraper";
            button5.Click += voorbeeld2Click;
            // 
            // Sunlight color button
            // 
            button6.Location = new Point(38, 593);
            button6.Name = "button6";
            button6.Size = new Size(181, 60);
            button6.TabIndex = 18;
            button6.Text = "Sunlight";
            button6.UseVisualStyleBackColor = true;
            button6.Click += sunlight_Click;
            // 
            // Voorbeeld 3 button
            // 
            button7.Location = new Point(310, 593);
            button7.Name = "button7";
            button7.Size = new Size(180, 60);
            button7.TabIndex = 17;
            button7.Text = "Star";
            button7.UseVisualStyleBackColor = true;
            button7.Click += voorbeeld3Click;
            // 
            // Black and white color button
            // 
            button8.Location = new Point(37, 416);
            button8.Name = "button8";
            button8.Size = new Size(181, 60);
            button8.TabIndex = 19;
            button8.Text = "Black and white";
            button8.UseVisualStyleBackColor = true;
            button8.Click += blackwhite_Click;
            //
            // light grey button
            //
            button9.Location = new Point(37, 680);
            button9.Name = "button9";
            button9.Size = new Size(180, 60);
            button9.TabIndex = 21;
            button9.Text = "light grey";
            button9.UseVisualStyleBackColor = true;
            button9.Click += lightgrey_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(1620, 1080);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(button6);
            Controls.Add(button7);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(label6);
            Controls.Add(label5);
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
        private Label label5;
        private Label label6;
        private Button button4;
        private Button button5;
        private Button button7;
        private Button button6;
        private Button button8;
        private Button button9;
    }
}
