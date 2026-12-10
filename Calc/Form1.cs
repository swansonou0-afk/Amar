
using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Calc
{
    public partial class Form1 : Form
    {
        TextBox display;

        decimal firstNumber = 0;
        decimal memory = 0;

        string operation = "";
        bool newNumber = true;

        TableLayoutPanel panel;

        public Form1()
        {
            InitializeComponent();
            BuildCalculator();
        }

        void BuildCalculator()
        {
            this.Text = "Calculator";
            this.Size = new Size(340, 440);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(230, 230, 230);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            display = new TextBox();

            display.Text = "0";
            display.ReadOnly = true;
            display.TextAlign = HorizontalAlignment.Right;
            display.Font = new Font("Arial", 22);
            display.Dock = DockStyle.Fill;
            display.Margin = new Padding(10);

            panel = new TableLayoutPanel();

            panel.Dock = DockStyle.Fill;
            panel.ColumnCount = 6;
            panel.RowCount = 5;
            panel.Padding = new Padding(10);
            panel.BackColor = Color.FromArgb(230, 230, 230);

            for (int i = 0; i < 6; i++)
                panel.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 100f / 6));

            for (int i = 0; i < 5; i++)
                panel.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 20));

            AddButton("Delete", 0, 0, 3);
            AddButton("CE", 3, 0);
            AddButton("C", 4, 0, 2);

            string[,] buttons =
            {
                {"MC","7","8","9","/","√"},
                {"MR","4","5","6","*","%"},
                {"MS","1","2","3","-","1/x"},
                {"M+","0","+/-",".","+","="}
            };

            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 6; col++)
                {
                    AddButton(buttons[row, col],
                              col, row + 1);
                }
            }

            this.Controls.Clear();

            TableLayoutPanel main = new TableLayoutPanel();

            main.Dock = DockStyle.Fill;
            main.RowCount = 2; 
            main.ColumnCount = 1;

            main.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 65));

            main.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            main.Controls.Add(display, 0, 0);
            main.Controls.Add(panel, 0, 1);

            this.Controls.Add(main);
        }

        void AddButton(string text, int col, int row,
                       int span = 1)
        {
            Button btn = new Button();

            btn.Text = text;
            btn.Dock = DockStyle.Fill;
            btn.Margin = new Padding(3);

            btn.Font = new Font("Arial", 11);

            btn.BackColor = Color.FromArgb(215, 215, 215);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor =
                Color.FromArgb(190, 190, 190);

            btn.Tag = text;

            btn.Click += Button_Click;

            panel.Controls.Add(btn, col, row);

            if (span > 1)
                panel.SetColumnSpan(btn, span);
        }

        void Button_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            string value = btn.Tag.ToString();

            decimal number;

            decimal.TryParse(
                display.Text,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out number);

            if (value.Length == 1 &&
                char.IsDigit(value[0]))
            {
                if (newNumber || display.Text == "0")
                    display.Text = value;
                else
                    display.Text += value;

                newNumber = false;
                return;
            }

            if (value == ".")
            {
                if (newNumber)
                {
                    display.Text = "0.";
                    newNumber = false;
                }
                else if (!display.Text.Contains("."))
                {
                    display.Text += ".";
                }

                return;
            }

            if (value == "C")
            {
                display.Text = "0";
                firstNumber = 0;
                operation = "";
                newNumber = true;
                return;
            }

            if (value == "CE")
            {
                display.Text = "0";
                newNumber = true;
                return;
            }

            if (value == "Delete")
            {
                if (!newNumber && display.Text.Length > 0)
                {
                    display.Text =
                        display.Text.Substring(
                            0, display.Text.Length - 1);

                    if (display.Text == "" ||
                        display.Text == "-")
                        display.Text = "0";
                }

                return;
            }

            if (value == "+/-")
            {
                if (number != 0)
                    display.Text = (-number).ToString(
                        CultureInfo.InvariantCulture);

                return;
            }

            if (value == "√")
            {
                if (number < 0)
                {
                    display.Text = "Error";
                    newNumber = true;
                    return;
                }

                display.Text = Math.Sqrt((double)number)
                    .ToString("G", CultureInfo.InvariantCulture);

                newNumber = true;
                return;
            }

            if (value == "%")
            {
                display.Text = (number / 100).ToString(
                    CultureInfo.InvariantCulture);

                newNumber = true;
                return;
            }

            if (value == "1/x")
            {
                if (number == 0)
                {
                    display.Text = "Error";
                    newNumber = true;
                    return;
                }

                display.Text = (1 / number).ToString(
                    CultureInfo.InvariantCulture);

                newNumber = true;
                return;
            }

            if (value == "MC")
            {
                memory = 0;
                return;
            }

            if (value == "MR")
            {
                display.Text = memory.ToString(
                    CultureInfo.InvariantCulture);

                newNumber = true;
                return;
            }

            if (value == "MS")
            {
                memory = number;
                return;
            }

            if (value == "M+")
            {
                memory += number;
                return;
            }

            if (value == "=")
            {
                Calculate();
                operation = "";
                newNumber = true;
                return;
            }

            if (value == "+" || value == "-" ||
                value == "*" || value == "/")
            {
                if (operation != "" && !newNumber)
                    Calculate();

                firstNumber = decimal.Parse(
                    display.Text,
                    CultureInfo.InvariantCulture);

                operation = value;
                newNumber = true;
            }
        }

        void Calculate()
        {
            decimal secondNumber = decimal.Parse(
                display.Text,
                CultureInfo.InvariantCulture);

            decimal result = 0;

            switch (operation)
            {
                case "+":
                    result = firstNumber + secondNumber;
                    break;

                case "-":
                    result = firstNumber - secondNumber;
                    break;

                case "*":
                    result = firstNumber * secondNumber;
                    break;

                case "/":
                    if (secondNumber == 0)
                    {
                        display.Text = "Error";
                        return;
                    }

                    result = firstNumber / secondNumber;
                    break;

                default:
                    return;
            }

            display.Text = result.ToString(
                CultureInfo.InvariantCulture);

            firstNumber = result;
        }
    }
}
