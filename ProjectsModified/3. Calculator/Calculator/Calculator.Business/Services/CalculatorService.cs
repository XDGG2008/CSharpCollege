using Calculator.Business.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator.Business.Services
{
    public class CalculatorService
    {
        public void PressDigit(CalculatorModel model, string digitString)
        {
            if (!int.TryParse(digitString, out var digit))
            {
                return;
            }

            if (!model.IsLastDigitPressed)
            {
                model.RegisterX = 0;
                model.CurrentNumber = "";
                model.IsFractionalPart = false;
                model.FractionalScale = 0.1;
            }

            if (model.IsFractionalPart)
            {
                model.RegisterX += digit * model.FractionalScale;
                model.FractionalScale *= 0.1;
                model.CurrentNumber += digit.ToString();
            }
            else
            {
                model.RegisterX = model.RegisterX * 10 + digit;
                if (model.CurrentNumber == "0" && digit == 0 && !model.IsLastDigitPressed)
                {
                    model.CurrentNumber = "0";
                }
                else if (model.CurrentNumber == "0")
                {
                    model.CurrentNumber = digit.ToString();
                }
                else
                {
                    model.CurrentNumber += digit.ToString();
                }
            }

            model.IsLastDigitPressed = true;
            UpdateExpressionDisplay(model);
        }

        public void PressDecimal(CalculatorModel model)
        {
            if (!model.IsLastDigitPressed)
            {
                model.RegisterX = 0;
                model.CurrentNumber = "0";
                model.IsLastDigitPressed = true;
            }

            if (model.IsFractionalPart)
            {
                return; // already has decimal
            }

            model.IsFractionalPart = true;
            model.FractionalScale = 0.1;
            if (!model.CurrentNumber.Contains("."))
            {
                model.CurrentNumber += ".";
            }
            UpdateExpressionDisplay(model);
        }

        public void PressClear(CalculatorModel model)
        {
            model.RegisterX = 0;
            model.RegisterY = 0;
            model.OperationCode = null;
            model.IsLastDigitPressed = false;
            model.IsFractionalPart = false;
            model.FractionalScale = 0.1;
            model.CurrentNumber = "0";
            model.Expression = "";
        }

        public void PressMoveXToY(CalculatorModel model)
        {
            model.RegisterY = model.RegisterX;
            model.IsLastDigitPressed = false;
            model.IsFractionalPart = false;
            model.FractionalScale = 0.1;
        }

        public void PressOperation(CalculatorModel model, string operationCode)
        {
            if (operationCode == "=")
            {
                PressEqual(model);
                return;
            }

            // Special unary operations
            if (operationCode == "√")
            {
                model.RegisterX = Math.Sqrt(model.RegisterX);
                model.CurrentNumber = FormatNumber(model.RegisterX);
                model.IsLastDigitPressed = false;
                model.IsFractionalPart = false;
                model.Expression = "√(" + model.Expression + ")" + " = " + model.CurrentNumber;
                return;
            }

            if (operationCode == "π")
            {
                model.RegisterX = Math.PI;
                model.CurrentNumber = FormatNumber(model.RegisterX);
                model.IsLastDigitPressed = true;
                model.IsFractionalPart = true;
                UpdateExpressionDisplay(model);
                return;
            }

            CompleteOperation(model);

            // Append previous number + operator to expression
            if (string.IsNullOrEmpty(model.Expression) || model.Expression.EndsWith("="))
            {
                model.Expression = model.CurrentNumber + operationCode;
            }
            else if (model.IsLastDigitPressed)
            {
                model.Expression += model.CurrentNumber + operationCode;
            }
            else
            {
                // replace last operator
                if (model.Expression.Length > 0)
                {
                    model.Expression = model.Expression.Substring(0, model.Expression.Length - 1) + operationCode;
                }
            }

            PressMoveXToY(model);
            model.OperationCode = operationCode;
            model.CurrentNumber = "0";
            model.IsLastDigitPressed = false;
            model.IsFractionalPart = false;
            model.FractionalScale = 0.1;
        }

        public void PressEqual(CalculatorModel model)
        {
            if (string.IsNullOrEmpty(model.OperationCode))
            {
                return;
            }

            var left = model.RegisterY;
            var right = model.RegisterX;
            var op = model.OperationCode;

            CompleteOperation(model);

            model.Expression = FormatNumber(left) + op + FormatNumber(right) + "=" + FormatNumber(model.RegisterX);
            model.CurrentNumber = FormatNumber(model.RegisterX);
            model.IsLastDigitPressed = false;
            model.IsFractionalPart = false;
            model.OperationCode = null;
        }

        private void CompleteOperation(CalculatorModel model)
        {
            if (string.IsNullOrEmpty(model.OperationCode))
            {
                return;
            }

            switch (model.OperationCode)
            {
                case "+":
                    model.RegisterX = model.RegisterY + model.RegisterX;
                    break;

                case "-":
                    model.RegisterX = model.RegisterY - model.RegisterX;
                    break;

                case "*":
                    model.RegisterX = model.RegisterY * model.RegisterX;
                    break;

                case "/":
                    if (model.RegisterX != 0)
                    {
                        model.RegisterX = model.RegisterY / model.RegisterX;
                    }
                    break;
            }
        }

        private void UpdateExpressionDisplay(CalculatorModel model)
        {
            // Expression is built on operations; current number is shown separately in UI if needed
        }

        private string FormatNumber(double value)
        {
            if (Math.Abs(value - Math.Round(value)) < 1e-10)
            {
                return ((long)Math.Round(value)).ToString(CultureInfo.InvariantCulture);
            }
            return value.ToString("G10", CultureInfo.InvariantCulture);
        }
    }
}
