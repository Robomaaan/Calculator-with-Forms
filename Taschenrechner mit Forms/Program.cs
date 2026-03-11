using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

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

        // Interne Tokens: Zahlen + Operatoren (+, -, *, /)
        private readonly List<string> tokens = new();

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
            KeyPreview = true;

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
                Margin = new Padding(0)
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

            KeyPress += CalculatorForm_KeyPress;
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
            if (sender is not Button btn)
                return;

            string digit = btn.Text;

            if (resultJustShown)
            {
                tokens.Clear();
                lblExpression.Text = "";
                txtDisplay.Text = digit;
                startNewEntry = false;
                resultJustShown = false;
                return;
            }

            if (startNewEntry)
            {
                if (txtDisplay.Text == "-0")
                    txtDisplay.Text = "-" + digit;
                else
                    txtDisplay.Text = digit;

                startNewEntry = false;
                return;
            }

            if (txtDisplay.Text == "0")
            {
                txtDisplay.Text = digit;
                return;
            }

            if (txtDisplay.Text == "-0")
            {
                txtDisplay.Text = "-" + digit;
                return;
            }

            txtDisplay.Text += digit;
        }

        private void Decimal_Click(object? sender, EventArgs e)
        {
            if (resultJustShown)
            {
                tokens.Clear();
                lblExpression.Text = "";
                txtDisplay.Text = "0" + decimalSeparator;
                startNewEntry = false;
                resultJustShown = false;
                return;
            }

            if (startNewEntry)
            {
                txtDisplay.Text = "0" + decimalSeparator;
                startNewEntry = false;
                return;
            }

            if (txtDisplay.Text == "-0")
            {
                txtDisplay.Text = "-0" + decimalSeparator;
                return;
            }

            if (!txtDisplay.Text.Contains(decimalSeparator))
            {
                txtDisplay.Text += decimalSeparator;
            }
        }

        private void Operator_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn)
                return;

            if (IsErrorText(txtDisplay.Text))
                return;

            string op = DisplayOperatorToInternal(btn.Text);

            if (resultJustShown)
            {
                tokens.Clear();
                tokens.Add(NormalizeDisplayNumber());
                resultJustShown = false;
            }
            else if (!startNewEntry)
            {
                tokens.Add(NormalizeDisplayNumber());
            }
            else if (tokens.Count == 0)
            {
                tokens.Add("0");
            }

            if (tokens.Count > 0 && IsOperator(tokens[^1]))
                tokens[^1] = op;
            else
                tokens.Add(op);

            lblExpression.Text = BuildExpressionText();
            startNewEntry = true;
        }

        private void Equal_Click(object? sender, EventArgs e)
        {
            if (IsErrorText(txtDisplay.Text))
                return;

            List<string> expressionToEvaluate = new(tokens);

            if (!startNewEntry)
            {
                expressionToEvaluate.Add(NormalizeDisplayNumber());
            }
            else if (expressionToEvaluate.Count > 0 && IsOperator(expressionToEvaluate[^1]))
            {
                expressionToEvaluate.RemoveAt(expressionToEvaluate.Count - 1);
            }

            if (expressionToEvaluate.Count == 0)
                return;

            try
            {
                decimal result = EvaluateWithPrecedence(expressionToEvaluate);

                lblExpression.Text = BuildExpressionText(expressionToEvaluate) + " =";
                txtDisplay.Text = FormatDecimal(result);

                tokens.Clear();
                startNewEntry = true;
                resultJustShown = true;
            }
            catch (DivideByZeroException)
            {
                txtDisplay.Text = "Kann nicht durch 0 teilen";
                lblExpression.Text = "";
                tokens.Clear();
                startNewEntry = true;
                resultJustShown = true;
            }
            catch
            {
                txtDisplay.Text = "Ungültiger Ausdruck";
                lblExpression.Text = "";
                tokens.Clear();
                startNewEntry = true;
                resultJustShown = true;
            }
        }

        private void C_Click(object? sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            lblExpression.Text = "";
            tokens.Clear();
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
            if (startNewEntry || resultJustShown || IsErrorText(txtDisplay.Text))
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
            if (IsErrorText(txtDisplay.Text))
                return;

            if (resultJustShown)
            {
                tokens.Clear();
                lblExpression.Text = "";
                resultJustShown = false;
            }

            if (startNewEntry)
            {
                txtDisplay.Text = "-0";
                startNewEntry = false;
                return;
            }

            if (txtDisplay.Text.StartsWith("-"))
                txtDisplay.Text = txtDisplay.Text[1..];
            else
                txtDisplay.Text = "-" + txtDisplay.Text;
        }

        private decimal EvaluateWithPrecedence(List<string> expressionTokens)
        {
            if (expressionTokens.Count == 0 || expressionTokens.Count % 2 == 0)
                throw new InvalidOperationException();

            List<decimal> values = new();
            List<string> lowPriorityOperators = new();

            values.Add(ParseText(expressionTokens[0]));

            for (int i = 1; i < expressionTokens.Count; i += 2)
            {
                string op = expressionTokens[i];
                decimal nextValue = ParseText(expressionTokens[i + 1]);

                if (op == "*")
                {
                    values[^1] *= nextValue;
                }
                else if (op == "/")
                {
                    if (nextValue == 0m)
                        throw new DivideByZeroException();

                    values[^1] /= nextValue;
                }
                else if (op == "+" || op == "-")
                {
                    lowPriorityOperators.Add(op);
                    values.Add(nextValue);
                }
                else
                {
                    throw new InvalidOperationException("Unbekannter Operator.");
                }
            }

            decimal result = values[0];

            for (int i = 0; i < lowPriorityOperators.Count; i++)
            {
                if (lowPriorityOperators[i] == "+")
                    result += values[i + 1];
                else
                    result -= values[i + 1];
            }

            return result;
        }

        private bool IsOperator(string value)
        {
            return value == "+" || value == "-" || value == "*" || value == "/";
        }

        private bool IsErrorText(string text)
        {
            return text == "Kann nicht durch 0 teilen" || text == "Ungültiger Ausdruck";
        }

        private string NormalizeDisplayNumber()
        {
            return FormatDecimal(ParseText(txtDisplay.Text));
        }

        private decimal ParseText(string text)
        {
            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal value))
                return value;

            string normalized = text.Replace(",", ".");
            return decimal.Parse(normalized, CultureInfo.InvariantCulture);
        }

        private string FormatDecimal(decimal value)
        {
            return value.ToString("G29", CultureInfo.CurrentCulture);
        }

        private string DisplayOperatorToInternal(string displayOp)
        {
            return displayOp switch
            {
                "×" => "*",
                "÷" => "/",
                "−" => "-",
                "+" => "+",
                _ => displayOp
            };
        }

        private string InternalOperatorToDisplay(string internalOp)
        {
            return internalOp switch
            {
                "*" => "×",
                "/" => "÷",
                "-" => "−",
                "+" => "+",
                _ => internalOp
            };
        }

        private string BuildExpressionText()
        {
            return BuildExpressionText(tokens);
        }

        private string BuildExpressionText(List<string> sourceTokens)
        {
            List<string> parts = new();

            foreach (string token in sourceTokens)
            {
                if (IsOperator(token))
                    parts.Add(InternalOperatorToDisplay(token));
                else
                    parts.Add(token);
            }

            return string.Join(" ", parts);
        }

        private void CalculatorForm_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
            {
                SimulateNumberPress(e.KeyChar.ToString());
                e.Handled = true;
                return;
            }

            switch (e.KeyChar)
            {
                case '+':
                    SimulateOperatorPress("+");
                    e.Handled = true;
                    break;

                case '-':
                    SimulateOperatorPress("-");
                    e.Handled = true;
                    break;

                case '*':
                    SimulateOperatorPress("*");
                    e.Handled = true;
                    break;

                case '/':
                    SimulateOperatorPress("/");
                    e.Handled = true;
                    break;

                case ',':
                case '.':
                    Decimal_Click(null, EventArgs.Empty);
                    e.Handled = true;
                    break;

                case '=':
                    Equal_Click(null, EventArgs.Empty);
                    e.Handled = true;
                    break;

                case '\r':
                    Equal_Click(null, EventArgs.Empty);
                    e.Handled = true;
                    break;

                case '\b':
                    Backspace_Click(null, EventArgs.Empty);
                    e.Handled = true;
                    break;
            }
        }

        private void CalculatorForm_KeyDown(object? sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    Equal_Click(null, EventArgs.Empty);
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Add:
                    SimulateOperatorPress("+");
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Subtract:
                    SimulateOperatorPress("-");
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Multiply:
                    SimulateOperatorPress("*");
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Divide:
                    SimulateOperatorPress("/");
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Decimal:
                    Decimal_Click(null, EventArgs.Empty);
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Delete:
                    CE_Click(null, EventArgs.Empty);
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Escape:
                    C_Click(null, EventArgs.Empty);
                    e.SuppressKeyPress = true;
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
            Button fakeButton = new Button { Text = InternalOperatorToDisplay(op) };
            Operator_Click(fakeButton, EventArgs.Empty);
        }
    }
}