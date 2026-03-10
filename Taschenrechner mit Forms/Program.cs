using System.Globalization;

namespace WindowsStyleCalculator
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new CalculatorForm());
        }
    }

    public class CalculatorForm : Form
    {
        private readonly TextBox txtDisplay;
        private readonly Label lblExpression;

        private decimal firstValue = 0m;
        private string currentOperator = "";
        private bool startNewEntry = true;
        private bool resultJustShown = false;

        private readonly string decimalSeparator;

        public CalculatorForm()
        {
            decimalSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

            Text = "Taschenrechner";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = true;
            ClientSize = new Size(360, 520);
            BackColor = Color.FromArgb(240, 240, 240);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            lblExpression = new Label
            {
                Text = "",
                TextAlign = ContentAlignment.MiddleRight,
                Dock = DockStyle.Top,
                Height = 35,
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                ForeColor = Color.DimGray,
                Padding = new Padding(0, 10, 10, 0)
            };

            txtDisplay = new TextBox
            {
                Text = "0",
                ReadOnly = true,
                Dock = DockStyle.Top,
                Height = 70,
                Font = new Font("Segoe UI", 24F, FontStyle.Regular),
                TextAlign = HorizontalAlignment.Right,
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                Margin = new Padding(0),
            };

            Panel displayPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 110,
                BackColor = Color.White
            };

            displayPanel.Controls.Add(txtDisplay);
            displayPanel.Controls.Add(lblExpression);

            Controls.Add(CreateButtonPanel());
            Controls.Add(displayPanel);

            KeyPreview = true;
            KeyDown += CalculatorForm_KeyDown;
        }

        private Panel CreateButtonPanel()
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(8),
                BackColor = Color.FromArgb(240, 240, 240)
            };

            TableLayoutPanel table = new TableLayoutPanel
            {
                RowCount = 5,
                ColumnCount = 4,
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(240, 240, 240)
            };

            for (int i = 0; i < 4; i++)
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

            for (int i = 0; i < 5; i++)
                table.RowStyles.Add(new RowStyle(SizeType.Percent, 20f));

            AddButton(table, "⌫", 0, 0, Backspace_Click, Color.FromArgb(230, 230, 230));
            AddButton(table, "CE", 0, 1, CE_Click, Color.FromArgb(230, 230, 230));
            AddButton(table, "C", 0, 2, C_Click, Color.FromArgb(230, 230, 230));
            AddButton(table, "÷", 0, 3, Operator_Click, Color.FromArgb(230, 230, 230));

            AddButton(table, "7", 1, 0, Number_Click);
            AddButton(table, "8", 1, 1, Number_Click);
            AddButton(table, "9", 1, 2, Number_Click);
            AddButton(table, "×", 1, 3, Operator_Click, Color.FromArgb(230, 230, 230));

            AddButton(table, "4", 2, 0, Number_Click);
            AddButton(table, "5", 2, 1, Number_Click);
            AddButton(table, "6", 2, 2, Number_Click);
            AddButton(table, "−", 2, 3, Operator_Click, Color.FromArgb(230, 230, 230));

            AddButton(table, "1", 3, 0, Number_Click);
            AddButton(table, "2", 3, 1, Number_Click);
            AddButton(table, "3", 3, 2, Number_Click);
            AddButton(table, "+", 3, 3, Operator_Click, Color.FromArgb(230, 230, 230));

            AddButton(table, "±", 4, 0, PlusMinus_Click, Color.FromArgb(230, 230, 230));
            AddButton(table, "0", 4, 1, Number_Click);
            AddButton(table, decimalSeparator, 4, 2, Decimal_Click);
            AddButton(table, "=", 4, 3, Equal_Click, Color.FromArgb(0, 120, 215), Color.White);

            panel.Controls.Add(table);
            return panel;
        }

        private void AddButton(
            TableLayoutPanel table,
            string text,
            int row,
            int col,
            EventHandler clickHandler,
            Color? backColor = null,
            Color? foreColor = null)
        {
            Button btn = new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                Margin = new Padding(4),
                Font = new Font("Segoe UI", 14F, FontStyle.Regular),
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor ?? Color.White,
                ForeColor = foreColor ?? Color.Black,
                TabStop = false
            };

            btn.FlatAppearance.BorderSize = 0;
            btn.Click += clickHandler;

            table.Controls.Add(btn, col, row);
        }

        private void Number_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;

            if (startNewEntry || txtDisplay.Text == "0" || resultJustShown)
            {
                txtDisplay.Text = btn.Text;
                startNewEntry = false;
                resultJustShown = false;
            }
            else
            {
                txtDisplay.Text += btn.Text;
            }
        }

        private void Decimal_Click(object? sender, EventArgs e)
        {
            if (startNewEntry || resultJustShown)
            {
                txtDisplay.Text = "0" + decimalSeparator;
                startNewEntry = false;
                resultJustShown = false;
                return;
            }

            if (!txtDisplay.Text.Contains(decimalSeparator))
            {
                txtDisplay.Text += decimalSeparator;
            }
        }

        private void Operator_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;

            decimal currentValue = ParseDisplay();

            if (!string.IsNullOrEmpty(currentOperator) && !startNewEntry && !resultJustShown)
            {
                firstValue = Calculate(firstValue, currentValue, currentOperator);
                txtDisplay.Text = FormatDecimal(firstValue);
            }
            else
            {
                firstValue = currentValue;
            }

            currentOperator = btn.Text;
            lblExpression.Text = $"{FormatDecimal(firstValue)} {currentOperator}";
            startNewEntry = true;
            resultJustShown = false;
        }

        private void Equal_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentOperator))
                return;

            decimal secondValue = ParseDisplay();

            try
            {
                decimal result = Calculate(firstValue, secondValue, currentOperator);
                lblExpression.Text = $"{FormatDecimal(firstValue)} {currentOperator} {FormatDecimal(secondValue)} =";
                txtDisplay.Text = FormatDecimal(result);

                firstValue = result;
                currentOperator = "";
                startNewEntry = true;
                resultJustShown = true;
            }
            catch (DivideByZeroException)
            {
                txtDisplay.Text = "Kann nicht durch 0 teilen";
                lblExpression.Text = "";
                firstValue = 0m;
                currentOperator = "";
                startNewEntry = true;
                resultJustShown = true;
            }
        }

        private void C_Click(object? sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            lblExpression.Text = "";
            firstValue = 0m;
            currentOperator = "";
            startNewEntry = true;
            resultJustShown = false;
        }

        private void CE_Click(object? sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            startNewEntry = true;
            resultJustShown = false;
        }

        private void Backspace_Click(object? sender, EventArgs e)
        {
            if (startNewEntry || resultJustShown)
                return;

            if (txtDisplay.Text.Length > 1)
            {
                txtDisplay.Text = txtDisplay.Text[..^1];

                if (txtDisplay.Text == "-" || txtDisplay.Text == "")
                    txtDisplay.Text = "0";
            }
            else
            {
                txtDisplay.Text = "0";
            }
        }

        private void PlusMinus_Click(object? sender, EventArgs e)
        {
            if (txtDisplay.Text == "0" || txtDisplay.Text == "0" + decimalSeparator)
                return;

            if (txtDisplay.Text.StartsWith("-"))
                txtDisplay.Text = txtDisplay.Text[1..];
            else
                txtDisplay.Text = "-" + txtDisplay.Text;
        }

        private decimal ParseDisplay()
        {
            if (decimal.TryParse(txtDisplay.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal value))
                return value;

            if (decimal.TryParse(txtDisplay.Text.Replace(",", "."), NumberStyles.Number, CultureInfo.InvariantCulture, out value))
                return value;

            return 0m;
        }

        private string FormatDecimal(decimal value)
        {
            return value.ToString("G29", CultureInfo.CurrentCulture);
        }

        private decimal Calculate(decimal a, decimal b, string op)
        {
            return op switch
            {
                "+" => a + b,
                "−" => a - b,
                "×" => a * b,
                "÷" => b == 0 ? throw new DivideByZeroException() : a / b,
                _ => b
            };
        }

        private void CalculatorForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9 && !e.Shift)
            {
                SimulateNumberPress((e.KeyCode - Keys.D0).ToString());
                return;
            }

            if (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9)
            {
                SimulateNumberPress((e.KeyCode - Keys.NumPad0).ToString());
                return;
            }

            switch (e.KeyCode)
            {
                case Keys.Add:
                    SimulateOperatorPress("+");
                    break;

                case Keys.Subtract:
                    SimulateOperatorPress("−");
                    break;

                case Keys.Multiply:
                    SimulateOperatorPress("×");
                    break;

                case Keys.Divide:
                    SimulateOperatorPress("÷");
                    break;

                case Keys.Enter:
                    Equal_Click(null, EventArgs.Empty);
                    break;

                case Keys.Back:
                    Backspace_Click(null, EventArgs.Empty);
                    break;

                case Keys.Delete:
                    CE_Click(null, EventArgs.Empty);
                    break;

                case Keys.Escape:
                    C_Click(null, EventArgs.Empty);
                    break;

                case Keys.Oemcomma:
                case Keys.Decimal:
                    Decimal_Click(null, EventArgs.Empty);
                    break;
            }
        }

        private void SimulateNumberPress(string number)
        {
            Button fakeButton = new Button { Text = number };
            Number_Click(fakeButton, EventArgs.Empty);
        }

        private void SimulateOperatorPress(string op)
        {
            Button fakeButton = new Button { Text = op };
            Operator_Click(fakeButton, EventArgs.Empty);
        }
    }
}