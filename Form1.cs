using System.Diagnostics.Eventing.Reader;

namespace calculator
{
    public partial class calculator : Form
    {
        public calculator()
        {
            InitializeComponent();
        }
        string CalTotal;
        decimal num1;
        decimal num2;
        string option;
        decimal result = 0.0m;

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + btn1.Text;
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + btn2.Text;
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + btn3.Text;
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + btn4.Text;
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + btn5.Text;
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + btn6.Text;
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + btn7.Text;
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + btn8.Text;
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + btn9.Text;
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + btn0.Text;
        }

        private void btn_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + btn00.Text;
        }

        private void btnn_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + btnn.Text;
        }

        private void btnplus_Click(object sender, EventArgs e)
        {
            option = "+";
            num1 = Convert.ToDecimal(textBox1.Text);
            textBox1.Clear();
        }

        private void btnminus_Click(object sender, EventArgs e)
        {
            option = "-";
            num1 = Convert.ToDecimal(textBox1.Text);
            textBox1.Clear();
        }

        private void btndivi_Click(object sender, EventArgs e)
        {
            option = "/";
            num1 = Convert.ToDecimal(textBox1.Text);
            textBox1.Clear();
        }

        private void btnmutiply_Click(object sender, EventArgs e)
        {
            option = "*";
            num1 = Convert.ToDecimal(textBox1.Text);
            textBox1.Clear();
        }

        private void btnequal_Click(object sender, EventArgs e)
        {
            num2 = Convert.ToDecimal(textBox1.Text);
            if (option.Equals("+"))
                result = num1 + num2;
            else if (option.Equals("-"))
                result = num1 - num2;
            else if (option.Equals("/"))
                result = num1 / num2;
            else if (option.Equals("*"))
                result = num1 * num2;
            textBox1.Text = result.ToString();

        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            textBox1.Clear();
        }
    }
}
