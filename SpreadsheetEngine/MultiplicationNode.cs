// <copyright file="MultiplicationNode.cs" company="Keila Holcombe 011896868">
// Copyright (c) Keila Holcombe. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Text;
using static SpreadsheetEngine.OperatorNode;

namespace SpreadsheetEngine
{
    /// <summary>
    /// Deals with when the nodes are multiplying each other.
    /// </summary>
    internal class MultiplicationNode : OperatorNode
    {
		/// <summary>
		/// Initializes the base by storing the character of operator that will store '*'
		/// Initializes a new instance of the <see cref="MultiplicationNode"/> class.
		/// </summary>
		public MultiplicationNode(char operators)
			: base(operators)
		{
		}

		/// <summary>
		/// Evaluates the expression of when the OperatorNode is a multiplication.
		/// </summary>
		/// <returns>Evaluated value of the expression.</returns>
		public override double Evaluate()
		{
			return Left.Evaluate() * Right.Evaluate();
		}
	}
}
