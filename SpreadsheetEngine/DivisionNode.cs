// <copyright file="DivisionNode.cs" company="Keila Holcombe 011896868">
// Copyright (c) Keila Holcombe. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Text;

using static SpreadsheetEngine.OperatorNode;

namespace SpreadsheetEngine
{
	/// <summary>
	/// Deals with when the nodes are dividing it's right and left subtrees.
	/// </summary>
	internal class DivisionNode : OperatorNode
	{
		/// <summary>
		/// Initializes the base by storing the character of operators '/'.
		/// Initializes a new instance of the <see cref="DivisionNode"/> class.
		/// </summary>
		public DivisionNode(char operators)
			: base(operators)
		{
		}

		/// <summary>
		/// Evaluates the expression of when the OperatorNode is division.
		/// </summary>
		/// <returns> The value of the expression.</returns>
		public override double Evaluate()
		{
			return Left.Evaluate() / Right.Evaluate();
		}

	}
}
