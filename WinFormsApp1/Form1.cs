namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private bool ValidateInputs()

        {

            double number;



            if (!double.TryParse(textBox1.Text, out number))
            {
                MessageBox.Show("Please enter a valid number in the first box.", "Input Error");
                return false;
            }

            if (!double.TryParse(textBox2.Text, out number))

            {

                MessageBox.Show("Please enter a valid number in the second box.", "Input Error");
                return false;

            }

            return true;
        }

        // This block of code will add the 2 numbers in the calculator to get the answer
        // by taking the values that are inputed in the text boxes converting them from text
        // in to numbers that will do the addition and give the final result on the label 
        private void button1_Click(object sender, EventArgs e)
        {


            double num1 = Convert.ToDouble(textBox1.Text);
            double num2 = Convert.ToDouble(textBox2.Text);
            double result = num1 + num2;
            label_res.Text = result.ToString();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        // This block of code will subtract the 2 numbers in the calculator to get the answer
        // by taking the values that are inputed in the text boxes converting them from text 
        // in to numbers that will do the subtraction and give the final result on the label.
        private void button2_Click(object sender, EventArgs e)
        {

            double num1 = Convert.ToDouble(textBox1.Text);
            double num2 = Convert.ToDouble(textBox2.Text);
            double result = num1 - num2;
            label_res.Text = result.ToString();
        }
        // This block of code will multipply the 2 numbers in the calculator to get the answer
        // by taking the values that are inputed in the text boxes converting them from text
        // in to numbers that will do the multipliction and give the final result on the label.
        private void button3_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;
            double num1 = Convert.ToDouble(textBox1.Text);
            double num2 = Convert.ToDouble(textBox2.Text);
            double result = num1 * num2;
            label_res.Text = result.ToString();
        }
        // This block of code will divide the 2 numbers in the calculator to get the answer
        // by taking the values that are inputed in the text boxes converting them from text
        // in to numbers that will do the divition and give the final result on the label.
        private void button4_Click(object sender, EventArgs e)
        {
            double num1 = Convert.ToDouble(textBox1.Text);
            double num2 = Convert.ToDouble(textBox2.Text);
            if (num2 == 0)
            {
                MessageBox.Show("cannot divide by zero.", "Math Error");
                return;
            }
            double result = num1 / num2;
            label_res.Text = result.ToString();
        }
        // This block of code will clear all the numbers in the calculator
        // so that you can make a new calculaion with different numbers by reseting the text boxes
        // by removing all the previous input and clear the displayed result.
        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            label_res.Text = "";
        }
        // This block of code will make you exit from the calculator
        // by clossing the application window to stop all the running processes related to the program.
        private void button7_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

