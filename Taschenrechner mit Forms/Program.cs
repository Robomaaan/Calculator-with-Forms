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

    public enum CalculatorBase
    {
        Decimal,
        Binary,
        Hexadecimal
    }

    public class CalculatorForm : Form
    {
        private readonly TextBox txtDisplay;
        private readonly Label lblExpression;
        private readonly Label lblMode;

        private readonly Dictionary<string, Button> buttons = new();
        private readonly List<string> tokens = new();

        private bool startNewEntry = true;
        private bool resultJustShown = false;

        private CalculatorBase currentBase = CalculatorBase.Decimal;
        private readonly string decimalSeparator;

        public CalculatorForm()
        {
            decimalSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

            Text = "Taschenrechner";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = true;
            ClientSize = new Size(560, 700);
            BackColor = Color.FromArgb(240, 240, 240);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            KeyPreview = true;

            lblMode = new Label
            {
                Text = "Modus: DEC",
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.DimGray,
                Padding = new Padding(10, 6, 0, 0)
            };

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
                Height = 140,
                BackColor = Color.White
            };

            displayPanel.Controls.Add(txtDisplay);
            displayPanel.Controls.Add(lblExpression);
            displayPanel.Controls.Add(lblMode);

            Controls.Add(CreateButtonPanel());
            Controls.Add(displayPanel);

            KeyPress += CalculatorForm_KeyPress;
            KeyDown += CalculatorForm_KeyDown;

            UpdateButtonStates();
            UpdateExpressionPreview();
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
                RowCount = 6,
                ColumnCount = 6,
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(240, 240, 240)
            };

            for (int i = 0; i < 6; i++)
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6667f));

            for (int i = 0; i < 6; i++)
                table.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6667f));

            AddButton(table, "⌫", 0, 0, Backspace_Click, Color.FromArgb(230, 230, 230));
            AddButton(table, "CE", 0, 1, CE_Click, Color.FromArgb(230, 230, 230));
            AddButton(table, "AC", 0, 2, AC_Click, Color.FromArgb(230, 230, 230));
            AddButton(table, "(", 0, 3, LeftParen_Click, Color.FromArgb(230, 230, 230));
            AddButton(table, ")", 0, 4, RightParen_Click, Color.FromArgb(230, 230, 230));
            AddButton(table, "=", 0, 5, Equal_Click, Color.FromArgb(0, 120, 215), Color.White);

            AddButton(table, "x²", 1, 0, Square_Click, Color.FromArgb(230, 230, 230));
            AddButton(table, "√", 1, 1, Sqrt_Click, Color.FromArgb(230, 230, 230));
            AddButton(table, "DEC", 1, 2, DecMode_Click, Color.FromArgb(230, 230, 230));
            AddButton(table, "BIN", 1, 3, BinMode_Click, Color.FromArgb(230, 230, 230));
            AddButton(table, "HEX", 1, 4, HexMode_Click, Color.FromArgb(230, 230, 230));
            AddButton(table, "±", 1, 5, PlusMinus_Click, Color.FromArgb(230, 230, 230));

            AddButton(table, "A", 2, 0, Input_Click);
            AddButton(table, "B", 2, 1, Input_Click);
            AddButton(table, "C", 2, 2, Input_Click);
            AddButton(table, "D", 2, 3, Input_Click);
            AddButton(table, "E", 2, 4, Input_Click);
            AddButton(table, "F", 2, 5, Input_Click);

            AddButton(table, "7", 3, 0, Input_Click);
            AddButton(table, "8", 3, 1, Input_Click);
            AddButton(table, "9", 3, 2, Input_Click);
            AddButton(table, "÷", 3, 3, Operator_Click, Color.FromArgb(230, 230, 230));
            AddButton(table, "×", 3, 4, Operator_Click, Color.FromArgb(230, 230, 230));
            AddButton(table, "−", 3, 5, Operator_Click, Color.FromArgb(230, 230, 230));

            AddButton(table, "4", 4, 0, Input_Click);
            AddButton(table, "5", 4, 1, Input_Click);
            AddButton(table, "6", 4, 2, Input_Click);
            AddButton(table, "+", 4, 3, Operator_Click, Color.FromArgb(230, 230, 230));
            AddButton(table, decimalSeparator, 4, 4, Decimal_Click, Color.FromArgb(230, 230, 230));
            AddSpacer(table, 4, 5);

            AddButton(table, "1", 5, 0, Input_Click);
            AddButton(table, "2", 5, 1, Input_Click);
            AddButton(table, "3", 5, 2, Input_Click);
            AddButton(table, "0", 5, 3, Input_Click);
            AddSpacer(table, 5, 4);
            AddSpacer(table, 5, 5);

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
            buttons[text] = btn;
        }

        private void AddSpacer(TableLayoutPanel table, int row, int col)
        {
            Panel spacer = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(4),
                BackColor = Color.FromArgb(240, 240, 240)
            };

            table.Controls.Add(spacer, col, row);
        }

        private void Input_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn)
                return;

            AppendInput(btn.Text.ToUpperInvariant());
        }

        private void AppendInput(string value)
        {
            if (!IsValueAllowedInCurrentBase(value))
                return;

            if (IsErrorText(txtDisplay.Text))
                ResetAll();

            if (resultJustShown)
            {
                tokens.Clear();
                lblExpression.Text = "";
                txtDisplay.Text = value;
                startNewEntry = false;
                resultJustShown = false;
                UpdateExpressionPreview();
                return;
            }

            if (startNewEntry)
            {
                txtDisplay.Text = txtDisplay.Text == "-0" ? "-" + value : value;
                startNewEntry = false;
                UpdateExpressionPreview();
                return;
            }

            if (txtDisplay.Text == "0")
            {
                txtDisplay.Text = value;
                UpdateExpressionPreview();
                return;
            }

            if (txtDisplay.Text == "-0")
            {
                txtDisplay.Text = "-" + value;
                UpdateExpressionPreview();
                return;
            }

            txtDisplay.Text += value;
            UpdateExpressionPreview();
        }

        private void Decimal_Click(object? sender, EventArgs e)
        {
            if (currentBase != CalculatorBase.Decimal)
                return;

            if (IsErrorText(txtDisplay.Text))
                ResetAll();

            if (resultJustShown)
            {
                tokens.Clear();
                lblExpression.Text = "";
                txtDisplay.Text = "0" + decimalSeparator;
                startNewEntry = false;
                resultJustShown = false;
                UpdateExpressionPreview();
                return;
            }

            if (startNewEntry)
            {
                txtDisplay.Text = "0" + decimalSeparator;
                startNewEntry = false;
                UpdateExpressionPreview();
                return;
            }

            if (txtDisplay.Text == "-0")
            {
                txtDisplay.Text = "-0" + decimalSeparator;
                UpdateExpressionPreview();
                return;
            }

            if (!txtDisplay.Text.Contains(decimalSeparator))
            {
                txtDisplay.Text += decimalSeparator;
                UpdateExpressionPreview();
            }
        }

        private void Operator_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn || IsErrorText(txtDisplay.Text))
                return;

            string op = DisplayOperatorToInternal(btn.Text);

            if (resultJustShown)
            {
                tokens.Clear();
                tokens.Add(txtDisplay.Text);
                resultJustShown = false;
            }
            else if (!startNewEntry)
            {
                tokens.Add(txtDisplay.Text);
            }
            else
            {
                if (tokens.Count == 0)
                {
                    if (op == "-")
                    {
                        txtDisplay.Text = "-0";
                        startNewEntry = false;
                        UpdateExpressionPreview();
                    }
                    return;
                }

                if (tokens[^1] == "(" && op == "-")
                {
                    txtDisplay.Text = "-0";
                    startNewEntry = false;
                    UpdateExpressionPreview();
                    return;
                }

                if (IsOperator(tokens[^1]))
                {
                    tokens[^1] = op;
                    UpdateExpressionPreview();
                    return;
                }

                if (tokens[^1] == "(")
                    return;
            }

            tokens.Add(op);
            startNewEntry = true;
            UpdateExpressionPreview();
        }

        private void LeftParen_Click(object? sender, EventArgs e)
        {
            if (IsErrorText(txtDisplay.Text))
                ResetAll();

            if (resultJustShown)
            {
                tokens.Clear();
                txtDisplay.Text = "0";
                resultJustShown = false;
                startNewEntry = true;
            }

            if (!startNewEntry)
            {
                tokens.Add(txtDisplay.Text);
                tokens.Add("*");
                startNewEntry = true;
            }
            else if (tokens.Count > 0 && (IsNumberToken(tokens[^1]) || tokens[^1] == ")"))
            {
                tokens.Add("*");
            }

            tokens.Add("(");
            UpdateExpressionPreview();
        }

        private void RightParen_Click(object? sender, EventArgs e)
        {
            if (IsErrorText(txtDisplay.Text))
                return;

            if (!startNewEntry)
            {
                tokens.Add(txtDisplay.Text);
                startNewEntry = true;
            }

            if (tokens.Count == 0)
                return;

            string last = tokens[^1];
            if (IsOperator(last) || last == "(")
                return;

            if (GetOpenParenthesisBalance(tokens) <= 0)
                return;

            tokens.Add(")");
            UpdateExpressionPreview();
        }

        private void Equal_Click(object? sender, EventArgs e)
        {
            if (IsErrorText(txtDisplay.Text))
                return;

            try
            {
                List<string> expression = BuildExpressionForEvaluation();
                if (expression.Count == 0)
                    return;

                CalculatorBase activeBase = currentBase;
                decimal result = EvaluateExpression(expression, activeBase);

                lblExpression.Text = BuildExpressionText(expression) + " =";
                txtDisplay.Text = FormatNumber(result, activeBase);

                tokens.Clear();
                startNewEntry = true;
                resultJustShown = true;
            }
            catch (DivideByZeroException)
            {
                ShowError("Kann nicht durch 0 teilen");
            }
            catch (Exception ex)
            {
                ShowError(string.IsNullOrWhiteSpace(ex.Message) ? "Ungültiger Ausdruck" : ex.Message);
            }
        }

        private void Square_Click(object? sender, EventArgs e)
        {
            ApplyUnaryOperation(x => x * x, "sqr");
        }

        private void Sqrt_Click(object? sender, EventArgs e)
        {
            ApplyUnaryOperation(
                x =>
                {
                    if (x < 0)
                        throw new InvalidOperationException("Wurzel aus negativer Zahl nicht möglich.");

                    return (decimal)Math.Sqrt((double)x);
                },
                "sqrt");
        }

        private void ApplyUnaryOperation(Func<decimal, decimal> operation, string operationName)
        {
            if (IsErrorText(txtDisplay.Text))
                return;

            try
            {
                decimal value = ParseNumber(txtDisplay.Text, currentBase);
                decimal result = operation(value);

                if (currentBase != CalculatorBase.Decimal && !IsWholeNumber(result))
                    throw new InvalidOperationException("In BIN/HEX sind nur ganze Ergebnisse möglich.");

                string oldText = txtDisplay.Text;
                txtDisplay.Text = FormatNumber(result, currentBase);
                lblExpression.Text = $"{operationName}({oldText})";

                tokens.Clear();
                startNewEntry = true;
                resultJustShown = true;
            }
            catch (Exception ex)
            {
                ShowError(string.IsNullOrWhiteSpace(ex.Message) ? "Ungültige Eingabe" : ex.Message);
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
                UpdateExpressionPreview();
                return;
            }

            txtDisplay.Text = txtDisplay.Text.StartsWith("-")
                ? txtDisplay.Text[1..]
                : "-" + txtDisplay.Text;

            UpdateExpressionPreview();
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

            UpdateExpressionPreview();
        }

        private void CE_Click(object? sender, EventArgs e)
        {
            if (IsErrorText(txtDisplay.Text))
            {
                ResetAll();
                return;
            }

            txtDisplay.Text = "0";
            startNewEntry = true;
            resultJustShown = false;
            UpdateExpressionPreview();
        }

        private void AC_Click(object? sender, EventArgs e)
        {
            ResetAll();
        }

        private void ResetAll()
        {
            txtDisplay.Text = "0";
            lblExpression.Text = "";
            tokens.Clear();
            startNewEntry = true;
            resultJustShown = false;
        }

        private void DecMode_Click(object? sender, EventArgs e) => ConvertCurrentBase(CalculatorBase.Decimal);
        private void BinMode_Click(object? sender, EventArgs e) => ConvertCurrentBase(CalculatorBase.Binary);
        private void HexMode_Click(object? sender, EventArgs e) => ConvertCurrentBase(CalculatorBase.Hexadecimal);

        private void ConvertCurrentBase(CalculatorBase targetBase)
        {
            if (currentBase == targetBase)
            {
                UpdateButtonStates();
                return;
            }

            try
            {
                string newDisplay = IsErrorText(txtDisplay.Text)
                    ? "0"
                    : ConvertNumberString(txtDisplay.Text, currentBase, targetBase);

                List<string> convertedTokens = new();

                foreach (string token in tokens)
                {
                    if (IsNumberToken(token))
                        convertedTokens.Add(ConvertNumberString(token, currentBase, targetBase));
                    else
                        convertedTokens.Add(token);
                }

                currentBase = targetBase;
                txtDisplay.Text = newDisplay;
                tokens.Clear();
                tokens.AddRange(convertedTokens);

                UpdateButtonStates();
                UpdateExpressionPreview();
            }
            catch (Exception ex)
            {
                ShowError(string.IsNullOrWhiteSpace(ex.Message) ? "Umrechnung fehlgeschlagen" : ex.Message);
            }
        }

        private string ConvertNumberString(string text, CalculatorBase fromBase, CalculatorBase toBase)
        {
            decimal value = ParseNumber(text, fromBase);
            return FormatNumber(value, toBase);
        }

        private List<string> BuildExpressionForEvaluation()
        {
            List<string> expression = new(tokens);

            if (!startNewEntry)
                expression.Add(txtDisplay.Text);

            while (expression.Count > 0 && IsOperator(expression[^1]))
                expression.RemoveAt(expression.Count - 1);

            if (expression.Count == 0)
                return expression;

            if (GetOpenParenthesisBalance(expression) != 0)
                throw new InvalidOperationException("Klammern sind nicht ausgeglichen.");

            return expression;
        }

        private decimal EvaluateExpression(List<string> expression, CalculatorBase numberBase)
        {
            List<string> rpn = ConvertToRpn(expression);
            return EvaluateRpn(rpn, numberBase);
        }

        private List<string> ConvertToRpn(List<string> expression)
        {
            List<string> output = new();
            Stack<string> operators = new();

            foreach (string token in expression)
            {
                if (IsNumberToken(token))
                {
                    output.Add(token);
                }
                else if (IsOperator(token))
                {
                    while (operators.Count > 0 &&
                           IsOperator(operators.Peek()) &&
                           GetPrecedence(operators.Peek()) >= GetPrecedence(token))
                    {
                        output.Add(operators.Pop());
                    }

                    operators.Push(token);
                }
                else if (token == "(")
                {
                    operators.Push(token);
                }
                else if (token == ")")
                {
                    bool foundOpening = false;

                    while (operators.Count > 0)
                    {
                        string top = operators.Pop();

                        if (top == "(")
                        {
                            foundOpening = true;
                            break;
                        }

                        output.Add(top);
                    }

                    if (!foundOpening)
                        throw new InvalidOperationException("Fehlerhafte Klammersetzung.");
                }
                else
                {
                    throw new InvalidOperationException("Unbekanntes Token.");
                }
            }

            while (operators.Count > 0)
            {
                string top = operators.Pop();

                if (top == "(" || top == ")")
                    throw new InvalidOperationException("Fehlerhafte Klammersetzung.");

                output.Add(top);
            }

            return output;
        }

        private decimal EvaluateRpn(List<string> rpn, CalculatorBase numberBase)
        {
            Stack<decimal> stack = new();

            foreach (string token in rpn)
            {
                if (IsNumberToken(token))
                {
                    stack.Push(ParseNumber(token, numberBase));
                    continue;
                }

                if (stack.Count < 2)
                    throw new InvalidOperationException("Ungültiger Ausdruck.");

                decimal b = stack.Pop();
                decimal a = stack.Pop();

                decimal result = token switch
                {
                    "+" => a + b,
                    "-" => a - b,
                    "*" => a * b,
                    "/" => b == 0m ? throw new DivideByZeroException() : a / b,
                    _ => throw new InvalidOperationException("Unbekannter Operator.")
                };

                if (numberBase != CalculatorBase.Decimal && !IsWholeNumber(result))
                    throw new InvalidOperationException("In BIN/HEX sind nur ganze Ergebnisse möglich.");

                stack.Push(result);
            }

            if (stack.Count != 1)
                throw new InvalidOperationException("Ungültiger Ausdruck.");

            return stack.Pop();
        }

        private decimal ParseNumber(string text, CalculatorBase numberBase)
        {
            if (numberBase == CalculatorBase.Decimal)
            {
                if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal value))
                    return value;

                if (decimal.TryParse(text.Replace(",", "."), NumberStyles.Number, CultureInfo.InvariantCulture, out value))
                    return value;

                throw new InvalidOperationException("Ungültige Dezimalzahl.");
            }

            bool negative = text.StartsWith("-");
            string digits = negative ? text[1..] : text;

            if (string.IsNullOrWhiteSpace(digits))
                throw new InvalidOperationException("Ungültige Zahl.");

            int numberBaseInt = numberBase == CalculatorBase.Binary ? 2 : 16;
            long result = 0;

            foreach (char rawChar in digits.ToUpperInvariant())
            {
                int digit;

                if (rawChar >= '0' && rawChar <= '9')
                    digit = rawChar - '0';
                else if (rawChar >= 'A' && rawChar <= 'F')
                    digit = 10 + (rawChar - 'A');
                else
                    throw new InvalidOperationException("Ungültige Zahl für den aktuellen Modus.");

                if (digit >= numberBaseInt)
                    throw new InvalidOperationException("Ungültige Zahl für den aktuellen Modus.");

                checked
                {
                    result = result * numberBaseInt + digit;
                }
            }

            return negative ? -result : result;
        }

        private string FormatNumber(decimal value, CalculatorBase numberBase)
        {
            if (numberBase == CalculatorBase.Decimal)
                return value.ToString("G29", CultureInfo.CurrentCulture);

            if (!IsWholeNumber(value))
                throw new InvalidOperationException("In BIN/HEX sind nur ganze Ergebnisse möglich.");

            long longValue;
            try
            {
                longValue = checked((long)value);
            }
            catch
            {
                throw new InvalidOperationException("Wert zu groß für BIN/HEX.");
            }

            bool negative = longValue < 0;
            ulong absValue = ToAbsoluteUInt64(longValue);
            int targetBase = numberBase == CalculatorBase.Binary ? 2 : 16;

            string converted = ConvertUnsignedToBase(absValue, targetBase);
            return negative ? "-" + converted : converted;
        }

        private ulong ToAbsoluteUInt64(long value)
        {
            if (value >= 0)
                return (ulong)value;

            return (ulong)(-(value + 1)) + 1UL;
        }

        private string ConvertUnsignedToBase(ulong value, int targetBase)
        {
            if (value == 0)
                return "0";

            const string chars = "0123456789ABCDEF";
            List<char> result = new();

            while (value > 0)
            {
                ulong remainder = value % (ulong)targetBase;
                result.Add(chars[(int)remainder]);
                value /= (ulong)targetBase;
            }

            result.Reverse();
            return new string(result.ToArray());
        }

        private void UpdateExpressionPreview()
        {
            if (resultJustShown)
                return;

            List<string> preview = new(tokens);

            if (!startNewEntry && !IsErrorText(txtDisplay.Text))
                preview.Add(txtDisplay.Text);

            lblExpression.Text = BuildExpressionText(preview);
        }

        private string BuildExpressionText(IEnumerable<string> sourceTokens)
        {
            List<string> parts = new();

            foreach (string token in sourceTokens)
            {
                parts.Add(token switch
                {
                    "*" => "×",
                    "/" => "÷",
                    "-" => "−",
                    _ => token
                });
            }

            return string.Join(" ", parts);
        }

        private string DisplayOperatorToInternal(string displayOperator)
        {
            return displayOperator switch
            {
                "×" => "*",
                "÷" => "/",
                "−" => "-",
                "+" => "+",
                _ => displayOperator
            };
        }

        private int GetPrecedence(string op)
        {
            return op switch
            {
                "+" => 1,
                "-" => 1,
                "*" => 2,
                "/" => 2,
                _ => 0
            };
        }

        private int GetOpenParenthesisBalance(IEnumerable<string> sourceTokens)
        {
            int balance = 0;

            foreach (string token in sourceTokens)
            {
                if (token == "(") balance++;
                if (token == ")") balance--;
            }

            return balance;
        }

        private bool IsNumberToken(string token)
        {
            return !IsOperator(token) && token != "(" && token != ")";
        }

        private bool IsOperator(string token)
        {
            return token == "+" || token == "-" || token == "*" || token == "/";
        }

        private bool IsWholeNumber(decimal value)
        {
            return decimal.Truncate(value) == value;
        }

        private bool IsValueAllowedInCurrentBase(string value)
        {
            if (currentBase == CalculatorBase.Decimal)
                return value.Length == 1 && char.IsDigit(value[0]);

            if (currentBase == CalculatorBase.Binary)
                return value == "0" || value == "1";

            return value.Length == 1 && "0123456789ABCDEF".Contains(value);
        }

        private bool IsErrorText(string text)
        {
            return text == "Kann nicht durch 0 teilen"
                || text == "Ungültiger Ausdruck"
                || text == "Ungültige Dezimalzahl."
                || text == "Ungültige Zahl."
                || text == "Ungültige Zahl für den aktuellen Modus."
                || text == "Wurzel aus negativer Zahl nicht möglich."
                || text == "In BIN/HEX sind nur ganze Ergebnisse möglich."
                || text == "Klammern sind nicht ausgeglichen."
                || text == "Fehlerhafte Klammersetzung."
                || text == "Ungültige Eingabe"
                || text == "Umrechnung fehlgeschlagen"
                || text == "Wert zu groß für BIN/HEX.";
        }

        private void ShowError(string message)
        {
            txtDisplay.Text = message;
            lblExpression.Text = "";
            tokens.Clear();
            startNewEntry = true;
            resultJustShown = true;
        }

        private void UpdateButtonStates()
        {
            lblMode.Text = currentBase switch
            {
                CalculatorBase.Decimal => "Modus: DEC",
                CalculatorBase.Binary => "Modus: BIN",
                CalculatorBase.Hexadecimal => "Modus: HEX",
                _ => "Modus: DEC"
            };

            SetButtonEnabled("A", currentBase == CalculatorBase.Hexadecimal);
            SetButtonEnabled("B", currentBase == CalculatorBase.Hexadecimal);
            SetButtonEnabled("C", currentBase == CalculatorBase.Hexadecimal);
            SetButtonEnabled("D", currentBase == CalculatorBase.Hexadecimal);
            SetButtonEnabled("E", currentBase == CalculatorBase.Hexadecimal);
            SetButtonEnabled("F", currentBase == CalculatorBase.Hexadecimal);

            bool isBinary = currentBase == CalculatorBase.Binary;
            SetButtonEnabled("2", !isBinary);
            SetButtonEnabled("3", !isBinary);
            SetButtonEnabled("4", !isBinary);
            SetButtonEnabled("5", !isBinary);
            SetButtonEnabled("6", !isBinary);
            SetButtonEnabled("7", !isBinary);
            SetButtonEnabled("8", !isBinary);
            SetButtonEnabled("9", !isBinary);

            SetButtonEnabled(decimalSeparator, currentBase == CalculatorBase.Decimal);

            HighlightModeButton("DEC", currentBase == CalculatorBase.Decimal);
            HighlightModeButton("BIN", currentBase == CalculatorBase.Binary);
            HighlightModeButton("HEX", currentBase == CalculatorBase.Hexadecimal);
        }

        private void SetButtonEnabled(string text, bool enabled)
        {
            if (buttons.TryGetValue(text, out Button? btn))
                btn.Enabled = enabled;
        }

        private void HighlightModeButton(string text, bool active)
        {
            if (!buttons.TryGetValue(text, out Button? btn))
                return;

            btn.BackColor = active ? Color.FromArgb(0, 120, 215) : Color.FromArgb(230, 230, 230);
            btn.ForeColor = active ? Color.White : Color.Black;
        }

        private void CalculatorForm_KeyPress(object? sender, KeyPressEventArgs e)
        {
            char c = char.ToUpperInvariant(e.KeyChar);

            if (char.IsDigit(c))
            {
                AppendInput(c.ToString());
                e.Handled = true;
                return;
            }

            if (currentBase == CalculatorBase.Hexadecimal && c >= 'A' && c <= 'F')
            {
                AppendInput(c.ToString());
                e.Handled = true;
                return;
            }

            switch (c)
            {
                case '+':
                    SimulateOperator("+");
                    e.Handled = true;
                    break;

                case '-':
                    SimulateOperator("-");
                    e.Handled = true;
                    break;

                case '*':
                    SimulateOperator("*");
                    e.Handled = true;
                    break;

                case '/':
                    SimulateOperator("/");
                    e.Handled = true;
                    break;

                case '(':
                    LeftParen_Click(null, EventArgs.Empty);
                    e.Handled = true;
                    break;

                case ')':
                    RightParen_Click(null, EventArgs.Empty);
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

                case Keys.Delete:
                    CE_Click(null, EventArgs.Empty);
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Escape:
                    AC_Click(null, EventArgs.Empty);
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Add:
                    SimulateOperator("+");
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Subtract:
                    SimulateOperator("-");
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Multiply:
                    SimulateOperator("*");
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Divide:
                    SimulateOperator("/");
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Decimal:
                    Decimal_Click(null, EventArgs.Empty);
                    e.SuppressKeyPress = true;
                    break;
            }
        }

        private void SimulateOperator(string op)
        {
            string displayOp = op switch
            {
                "*" => "×",
                "/" => "÷",
                "-" => "−",
                "+" => "+",
                _ => op
            };

            Button fakeButton = new Button { Text = displayOp };
            Operator_Click(fakeButton, EventArgs.Empty);
        }
    }
}