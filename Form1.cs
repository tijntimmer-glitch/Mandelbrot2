namespace Mandelbrot
{
    public partial class Form1 : Form
    {
        public Form1() //Initialize the window and its components
        {
            InitializeComponent();
        }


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

            if (!int.TryParse(textBox4.Text, out int iterations) || iterations <= 0) // Validate user input for number of iterations
            {
                MessageBox.Show("The number of iterations must be a whole number greater than 0.");
                textBox4.Focus();
                return;
            }
            RenderMandelbrot(userX, userY, scale, iterations);
        }

        private int MandelNumber(double x, double y, int max_interations) //Formula for calculating the amount of interations 
        {
            double a = 0;
            double b = 0;
            int iterations = 0;

            while (iterations < max_interations && a * a + b * b < 4)
            {
                double NewA = a * a - b * b + x;
                double Newb = 2 * a * b + y;
                a = NewA;
                b = Newb;
                iterations++;
            }
            return iterations;
        }
        private void RenderMandelbrot(double x, double y, double scale, int iterations) // Implementation for rendering the Mandelbrot set
        {
            int width = pictureBox1.Width;
            int height = pictureBox1.Height;
            Bitmap bitmap = new Bitmap(width, height);
            for (int px = 0; px < width; px++)
            {
                for (int py = 0; py < height; py++)
                {
                    double x0 = x + (px - width / 2) * scale / width;
                    double y0 = y + (py - height / 2) * scale / width;
                    int inter = MandelNumber(x0, y0, iterations);

                }

                double x0 = userX + (x - width / 2) * scale / width;
                double y0 = userY + (y - height / 2) * scale / width;
            }
        }
    }
}
