using System.Text;

namespace Borromeo_Calculator
{
    public partial class Calculator : Form
    {
        private StringBuilder sb = new StringBuilder();
        private bool fromOp = true;
        private bool fromEquals = false;
        private Stack<double> numbers = new Stack<double>();
        private Stack<char> ops = new Stack<char>();
        public Calculator()
        {
            InitializeComponent();
        }

        private void DigitButtonClick(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string digit = btn.Text;

            if (fromEquals)
            {
                fromEquals = false;
                ClearAll();
                fromOp = false;
                tfDisplay.Text = digit;
            }
            else
            {
                if (fromOp)
                {
                    tfDisplay.Text = digit;
                    fromOp = false;
                }
                else
                {
                    tfDisplay.Text += digit;
                }
            }

            evaluate(digit[0]);
        }

        private void btnDot_Click(object sender, EventArgs e)
        {
            if (fromEquals)
            {
                fromEquals = false;
                ClearAll();
                fromOp = false;
                tfDisplay.Text = "0.";
            }
            else
            {
                if (fromOp)
                {
                    tfDisplay.Text = "0.";
                    fromOp = false;
                }
                else
                {
                    tfDisplay.Text += ".";
                }
            }

            evaluate('.');
        }

        private void OperatorButtonClick(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            char op = btn.Text[0];

            if (fromOp)
            {
                if (tfDisplay.Text.Length > 0)
                {
                    tfDisplay.Text = tfDisplay.Text.Substring(0, tfDisplay.Text.Length - 1) + op;
                    if (ops.Count > 0) ops.Pop();
                    ops.Push(op);
                }
                return;
            }
            else
            {
                tfDisplay.Text += op;
            }

            fromOp = true;
            evaluate(op);
        }

        private void btnEquals_Click(object sender, EventArgs e)
        {
            if (numbers.Count > 0 && ops.Count > 0)
            {
                evaluate('=');
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void ClearAll()
        {
            fromOp = true;
            tfDisplay.Clear();
            sb.Clear();
            numbers.Clear();
            ops.Clear();
            lblSummary.Text = "";
        }

        private void btnBackspace_Click(object sender, EventArgs e)
        {
            if (tfDisplay.Text.Length == 1 || fromEquals)
            {
                ClearAll();
                return;
            }

            char lastChar = tfDisplay.Text[tfDisplay.Text.Length - 1];
            tfDisplay.Text = tfDisplay.Text.Substring(0, tfDisplay.Text.Length - 1);

            if (char.IsDigit(lastChar) || lastChar == '.')
            {
                if (sb.Length > 0)
                {
                    sb.Remove(sb.Length - 1, 1);
                }
                else
                {
                    if (numbers.Count > 0)
                    {
                        string prev = numbers.Pop().ToString();
                        if (prev.Length > 0)
                        {
                            sb.Append(prev.Substring(0, prev.Length - 1));
                        }
                    }
                }
            }
            else if ("+-*/".Contains(lastChar))
            {
                if (ops.Count > 0)
                    ops.Pop();

                fromOp = false;
            }

            if (tfDisplay.Text.Length == 0)
            {
                ClearAll();
            }
        }

        private void evaluate(char c)
        {
            double num, res;

            if (char.IsDigit(c) || c == '.')
            {
                if (fromEquals)
                {
                    fromEquals = false;
                    numbers.Clear();
                    ops.Clear();
                }
                sb.Append(c);
            }
            else if (c == '=')
            {
                if (!fromEquals)
                {
                    num = double.Parse(sb.ToString());
                    res = compute(numbers.Peek(), ops.Peek(), num);
                    numbers.Push(num);
                    numbers.Push(res);
                }
                else
                {
                    numbers.Push(compute(numbers.Pop(), ops.Peek(), numbers.Peek()));
                }

                tfDisplay.Text = (numbers.Peek() % 1 == 0)
                    ? string.Format("{0:0}", numbers.Peek())
                    : numbers.Peek().ToString();

                fromEquals = true;
                fromOp = false;
                sb.Clear();
            }
            else
            {
                if (!fromEquals)
                {
                    num = double.Parse(sb.ToString());
                    if (ops.Count == 0)
                    {
                        ops.Push(c);
                        numbers.Push(num);
                    }
                    else
                    {
                        numbers.Push(compute(numbers.Peek(), ops.Peek(), num));
                        ops.Push(c);
                    }
                }
                else
                {
                    ops.Push(c);
                    fromEquals = false;
                }

                tfDisplay.Text = (numbers.Peek() % 1 == 0)
                    ? string.Format("{0:0}{1}", numbers.Peek(), c)
                    : numbers.Peek() + c.ToString();

                fromOp = true;
                sb.Clear();
            }
        }

        private double compute(double a, char op, double b)
        {
            lblSummary.Text = (a % 1 == 0 ? string.Format("{0:0}", a) : a.ToString()) + " " + op;
            lblSummary.Text += (b % 1 == 0 ? " " + string.Format("{0:0}", b) : " " + b);
            lblSummary.Text += " = ";

            switch (op)
            {
                case '+': return a + b;
                case '-': return a - b;
                case '*': return a * b;
                case '/': return a / b;
            }
            return 0;
        }

        private void Calculator_Load(object sender, EventArgs e)
        {

        }
    }
}
