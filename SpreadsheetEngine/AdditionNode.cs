// <copyright file="AdditionNode.cs" company="Keila Holcombe 011896868">
// Copyright (c) Keila Holcombe. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Text;
using static SpreadsheetEngine.OperatorNode;

namespace SpreadsheetEngine
{
	/// <summary>
	/// Deals with the situation of when the nodes are adding together.
	/// </summary>
	internal class AdditionNode : OperatorNode
	{
		/// <summary>
		/// Initializes the base operator by the char operator which is '+'
		/// Initializes a new instance of the <see cref="AdditionNode"/> class.
		/// </summary>
		public AdditionNode(char operators)
			: base(operators)
		{
		}

		/// <summary>
		/// Evaluates the expression when the operatorNode stores an addition.
		/// </summary>
		/// <returns> Value of the evaluated number of expression.</returns>
		public override double Evaluate()
		{
			return Left.Evaluate() + Right.Evaluate();
		}
	}
}
