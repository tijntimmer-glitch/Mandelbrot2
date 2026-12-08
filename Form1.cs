using Microsoft.VisualBasic.Devices;
using System.Diagnostics.Eventing.Reader;

namespace Mandelbrot
{
    public partial class Form1 : Form
    {
        double userX = 0;
        double userY = 0;
        double Scale = 1;
        int max_iterations = 100;
        public Form1() //Initialize the window and its components
        {
            InitializeComponent();
            RenderMandelbrot(userX, userY, Scale, max_iterations);
            textBox1.Text = userX.ToString();
            textBox2.Text = userY.ToString();
            textBox3.Text = Scale.ToString();
            textBox4.Text = max_iterations.ToString();
        }


        private double currentScale;
        private int currentMaxIterations;

        private void button1_Click(object sender, EventArgs e) //Button to generate the mandelbrot set
        {
            if (!double.TryParse(textBox1.Text, out double userX)) // Validate user input for x value
            {
                MessageBox.Show("x must be a number.");
                textBox1.Focus();
                return;
            }

            if (!double.TryParse(textBox2.Text, out double userY)) // Validate user input for y value
            {
                MessageBox.Show("y must be a number.");
                textBox2.Focus();
                return;
            }

            if (!double.TryParse(textBox3.Text, out double scale)) // Validate user input for scale
            {
                MessageBox.Show("The scale must be a number.");
                textBox3.Focus();
                return;
            }

            if (!int.TryParse(textBox4.Text, out int max_iterations) || max_iterations <= 0) // Validate user input for number of iterations
            {
                MessageBox.Show("The number of iterations must be a whole number greater than 0.");
                textBox4.Focus();
                return;
            }
            currentScale = scale;
            currentMaxIterations = max_iterations;
            RenderMandelbrot(userX, userY, scale, max_iterations);
        }
        Color black = Color.FromArgb(0, 0, 0);
        Color white = Color.FromArgb(255, 0, 0);
        Color red = Color.FromArgb(255, 0, 0);
        Color yellow = Color.FromArgb(255, 255, 0);
        Color orange = Color.FromArgb(255, 150, 0);

        private int MandelNumber(double x, double y, int max_iterations) //Formula for calculating the amount of interations 
        {
            double a = 0;
            double b = 0;
            int iterations = 0;

            while (iterations < max_iterations && a * a + b * b < 4)
            {

                double NewA = a * a - b * b + x;
                double Newb = 2 * a * b + y;
                a = NewA;
                b = Newb;
                iterations++;
            }
            return iterations;
        }
        private void RenderMandelbrot(double centerX, double centerY, double scale, int max_iterations) //Formula to generate the mandelbrot set
        {
            int width = pictureBox1.Width;
            int height = pictureBox1.Height;
            Bitmap bitmap = new Bitmap(width, height);
            pictureBox1.Image = bitmap;
            for (int i = 0; i < width; i++)
            {
                double x = (4 * scale * i / width) - (2 * scale) + centerX;
                for (int j = 0; j < height; j++)
                {
                    double y = (4 * scale * j / height) - (2 * scale) + centerY;
                    int iterations = MandelNumber(x, y, max_iterations);
                    if (iterations == max_iterations)
                    {
                        bitmap.SetPixel(i, j, black);
                    }
                    else if (iterations % 2 == 0)
                    {
                        bitmap.SetPixel(i, j, Color.White);
                    }
                    else
                    {
                        bitmap.SetPixel(i, j, black);
                    }
                }
            }



        }

        private void pictureBox1_MouseClick(object sender, MouseEventArgs e) //zoom functie
        {
            double w = pictureBox1.Width;
            double h = pictureBox1.Height;


            double unitsPerPixel = 4 * Scale / w;


            double clickX = userX + (e.X - w / 2) * unitsPerPixel;
            double clickY = userY + (e.Y - h / 2) * unitsPerPixel;

            if (e.Button == MouseButtons.Left)
            {
                userX = clickX;
                userY = clickY;
                Scale /= 2;
            }
            else if (e.Button == MouseButtons.Right)
            {
                userX = clickX;
                userY = clickY;
                Scale *= 2;
            }

            textBox1.Text = userX.ToString();
            textBox2.Text = userY.ToString();
            textBox3.Text = Scale.ToString();

            RenderMandelbrot(userX, userY, Scale, max_iterations);
            pictureBox1.Invalidate();
        }





        private void button2_Click(object sender, EventArgs e) // reset button
        {
            double resetX = 0;
            double resetY = 0;
            double resetscale = 1;
            userX = resetX;
            userY = resetY;
            Scale = resetscale;
            int resetiterations = 100;
            max_iterations = resetiterations;
            textBox1.Text = userX.ToString();
            textBox2.Text = userY.ToString();
            textBox3.Text = Scale.ToString();
            textBox4.Text = max_iterations.ToString();
            RenderMandelbrot(userX, userY, Scale, max_iterations);
        }

        private void voorbeeld1Click(object sender, EventArgs e)
        {
            double Voorbeeld1_X = -0.108625;
            userX = Voorbeeld1_X;
            double Voorbeeld1_y = 0.9014428;
            userY = Voorbeeld1_y;
            double Voorbeeld1_scale = 3.8147E-6;
            Scale = Voorbeeld1_scale;
            int Voorbeeld1_iterations = 400;
            max_iterations = Voorbeeld1_iterations;
            textBox1.Text = userX.ToString();
            textBox2.Text = userY.ToString();
            textBox3.Text = Scale.ToString();
            textBox4.Text = max_iterations.ToString();

            RenderMandelbrot(userX, userY, Scale, max_iterations);
        }

        private void voorbeeld2Click(object sender, EventArgs e)
        {
            double Voorbeeld2_x = -0.10174218;
            userX = Voorbeeld2_x;
            double Voorbeeld2_y = 0.9503203125;
            userY = Voorbeeld2_y;
            double Voorbeeld2_scale = 0.0009765625;
            Scale = Voorbeeld2_scale;
            int Voorbeeld2_iterations = 100;
            max_iterations = Voorbeeld2_iterations;
            textBox1.Text = userX.ToString();
            textBox2.Text = userY.ToString();
            textBox3.Text = Scale.ToString();
            textBox4.Text = max_iterations.ToString();

            RenderMandelbrot(userX, userY, Scale, max_iterations);
        }

        private void voorbeeld3Click(object sender, EventArgs e)
        {
            double Voorbeeld3_x = 0.41264184570312523;
            userX = Voorbeeld3_x;
            double Voorbeeld3_y = -0.35538818359375;
            userY = Voorbeeld3_y;
            double Voorbeeld3_scale = 7.62939453125E-06;
            Scale = Voorbeeld3_scale;
            int Voorbeeld3_iterations = 110;
            max_iterations = Voorbeeld3_iterations;
            textBox1.Text = userX.ToString();
            textBox2.Text = userY.ToString();
            textBox3.Text = Scale.ToString();
            textBox4.Text = max_iterations.ToString();

            RenderMandelbrot(userX, userY, Scale, max_iterations);
        }

        private void rgb_Click(object sender, EventArgs e) // RGB button
        {
            //int iterations = MandelNumber(x, y, max_iterations);
            //if (iterations == max_iterations)
            //{
            //    bitmap.SetPixel(i, j, Color.Black);
            //}
            //else if (iterations % 2 == 0)
        }
    }
}