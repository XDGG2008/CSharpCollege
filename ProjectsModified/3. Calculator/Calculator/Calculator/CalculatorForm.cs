using Calculator.Business.Models;
using Calculator.Business.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class CalculatorForm : Form
    {
        private CalculatorModel _calculatorModel = new CalculatorModel();
        private CalculatorService _calculatorService = new CalculatorService();

        public CalculatorForm()
        {
            InitializeComponent();
            // Make form resizable
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;

            // === Добавленные кнопки: точка, корень, пи ===
            var decimalButton = new Button
            {
                Text = ".",
                Font = new Font("Microsoft Sans Serif", 27.75F),
                Size = new Size(75, 59),
                Location = new Point(93, 313),
                Name = "DecimalButton"
            };
            decimalButton.Click += DecimalButton_Click;
            this.Controls.Add(decimalButton);

            var sqrtButton = new Button
            {
                Text = "√",
                Font = new Font("Microsoft Sans Serif", 24F),
                Size = new Size(75, 59),
                Location = new Point(12, 313),
                Name = "SqrtButton"
            };
            sqrtButton.Click += SqrtButton_Click;
            this.Controls.Add(sqrtButton);

            var piButton = new Button
            {
                Text = "π",
                Font = new Font("Microsoft Sans Serif", 24F),
                Size = new Size(75, 59),
                Location = new Point(255, 313),
                Name = "PiButton"
            };
            piButton.Click += PiButton_Click;
            this.Controls.Add(piButton);

            // Увеличиваем высоту формы, чтобы кнопки влезли
            this.ClientSize = new Size(463, 420);
        }

        private void DigitButton_Click(object sender, EventArgs e)
        {
            var digitString = ((Button)sender).Text;
            _calculatorService.PressDigit(_calculatorModel, digitString);
            DisplayResult();
        }

        private void DecimalButton_Click(object sender, EventArgs e)
        {
            _calculatorService.PressDecimal(_calculatorModel);
            DisplayResult();
        }

        private void DisplayResult()
        {
            // Show full expression if available, otherwise current value
            if (!string.IsNullOrEmpty(_calculatorModel.Expression) && !_calculatorModel.IsLastDigitPressed)
            {
                DisplayLabel.Text = _calculatorModel.Expression;
            }
            else if (!string.IsNullOrEmpty(_calculatorModel.Expression) && _calculatorModel.IsLastDigitPressed)
            {
                var expr = _calculatorModel.Expression;
                if (expr.EndsWith("+") || expr.EndsWith("-") || expr.EndsWith("*") || expr.EndsWith("/"))
                {
                    DisplayLabel.Text = expr + _calculatorModel.CurrentNumber;
                }
                else
                {
                    DisplayLabel.Text = _calculatorModel.CurrentNumber;
                }
            }
            else
            {
                DisplayLabel.Text = _calculatorModel.CurrentNumber;
            }
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            _calculatorService.PressClear(_calculatorModel);
            DisplayResult();
        }

        private void MoveXToYButton_Click(object sender, EventArgs e)
        {
            _calculatorService.PressMoveXToY(_calculatorModel);
            DisplayResult();
        }

        private void OperationButton_Click(object sender, EventArgs e)
        {
            var operationCode = ((Button)sender).Text;
            _calculatorService.PressOperation(_calculatorModel, operationCode);
            DisplayResult();
        }

        private void SqrtButton_Click(object sender, EventArgs e)
        {
            _calculatorService.PressOperation(_calculatorModel, "√");
            DisplayResult();
        }

        private void PiButton_Click(object sender, EventArgs e)
        {
            _calculatorService.PressOperation(_calculatorModel, "π");
            DisplayResult();
        }
    }
}
