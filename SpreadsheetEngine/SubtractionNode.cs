// <copyright file="SubtractionNode.cs" company="Keila Holcombe 011896868">
// Copyright (c) Keila Holcombe. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Text;
using static SpreadsheetEngine.OperatorNode;

namespace SpreadsheetEngine
{
    /// <summary>
    /// Deals with when the classes are subtracting each other
    /// </summary>
    internal class SubtractionNode : OperatorNode
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="SubtractionNode"/> class.
		/// </summary>
		public SubtractionNode(char operators)
			: base(operators)
		{
		}

		/// <summary>
		/// Evaluates the expression when the Operatornode is a subtraction.
		/// </summary>
		/// <returns>Evaluated value of the expression.</returns>
		public override double Evaluate()
		{
			return Left.Evaluate() - Right.Evaluate();
		}
	}
}
