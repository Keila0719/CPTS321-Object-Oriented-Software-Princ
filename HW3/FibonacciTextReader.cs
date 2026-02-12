using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.LinkLabel;

namespace HW3
{
    public class FibonacciTextReader : TextReader
    {
		/// <summary>
		/// Stores the maximum number of Fibonacci numbers to generate.
		/// </summary>
		private int maxLine;

		/// <summary>
		/// Stores the current number of Fibonacci number it generated.
		/// </summary>
		private int currentLine;

		/// <summary>
		/// Creating a constructor that takes an integer as a parameter indicating the maximum number of lines available.
		/// </summary>
        /// <param name="maxLine"> The maximum number of Fibonacci numbers to generate. </param>
		public FibonacciTextReader(int maxLine)
        {
            this.maxLine = maxLine;
            this.currentLine = 1;
        }
    }
}
