using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace SpreadsheetEngine
{
    /// <summary>
    /// Deals with the expression tree by creating, storing, and evaluating the expression that the user declared.
    /// </summary>
    public class ExpressionTree
    {
        /// <summary>
        /// Stores the root of the expression trees.
        /// </summary>
        private Node root;

        /// <summary>
        /// Stores each variable names and the value into a dictionary.
        /// </summary>
        private Dictionary<string, double> variables = new Dictionary<string, double>();

		/// <summary>
        /// Initializes the root by building the tree from the new expression.
		/// Initializes a new instance of the <see cref="ExpressionTree"/> class.
		/// </summary>
		/// <param name="expression"></param> 
		public ExpressionTree(string expression)
		{
			this.root = BuildExpressionTree(expression);
		}

        /// <summary>
        /// Getter to get access to the variable dictionary.
        /// </summary>
        /// <returns> The current variable dictionary.</returns>
		public Dictionary<string, double> GetVariable()
		{
			return this.variables;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="ExpressionTree"/> class.
		/// </summary>
		/// <param name="expression">The string of the expression that would become an expression tree.</param>
		public ExpressionTree(string expression)
        {
            this.root = BuildExpressionTree(expression);
        }


        /// <summary>
        /// Sets the specified variable within the ExpressionTree variables dictionary.
        /// </summary>
        /// <param name="variableName"> Name of the variable location.</param>
        /// <param name="variableValue"> Value of the variable.</param>
        public void SetVariable(string variableName, double variableValue)
        {
			this.variables[variableName] = variableValue;
		}

		/// <summary>
		/// Builds the expression tree from the expression that is inputted.
		/// https://www.geeksforgeeks.org/dsa/expression-tree/.
		/// </summary>
		/// <param name="expression"> The string of expression that the tree is based on.</param>
		/// <returns> Root of the expression tree.</returns>
		public Node? BuildExpressionTree(string expression)
        {
        }

        /// <summary>
        /// Checks if tree is valid and evaluates the tree by calling the evaluate method.
        /// </summary>
        /// <returns> Value of the evaluated expression.</returns>
        public double? Evaluate()
        {
			if (this.root == null)
			{
				return null;
			}

			return this.root.Evaluate();
		}

    }
}