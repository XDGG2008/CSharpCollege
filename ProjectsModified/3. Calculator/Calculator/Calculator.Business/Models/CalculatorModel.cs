using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator.Business.Models
{
    public class CalculatorModel
    {
        public double RegisterX { get; internal set; }

        internal double RegisterY { get; set; }

        internal string OperationCode { get; set; }

        public bool IsLastDigitPressed { get; set; }

        /// <summary>
        /// True when user is entering the fractional part
        /// </summary>
        internal bool IsFractionalPart { get; set; }

        /// <summary>
        /// Current scale for fractional digits (0.1, 0.01, ...)
        /// </summary>
        internal double FractionalScale { get; set; } = 0.1;

        /// <summary>
        /// Expression shown to the user, e.g. "12+4-6"
        /// </summary>
        public string Expression { get; set; } = "";

        /// <summary>
        /// String representation of the current number being entered
        /// </summary>
        public string CurrentNumber { get; set; } = "0";
    }
}
