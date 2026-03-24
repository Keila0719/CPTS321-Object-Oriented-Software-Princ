// <copyright file="CellManager.cs" company="Keila Holcombe 011896868">
// Copyright (c) Keila Holcombe. All rights reserved.
// </copyright>

namespace SpreadsheetEngine
{
    /// <summary>
    /// Manages different cells and creating the cells from the information given.
    /// </summary>
    internal class CellManager
    {
        /// <summary>
        /// Gets the reference of the expressionTree object.
        /// </summary>
        private ExpressionTree expressionTree;

        /// <summary>
        /// Initializes a new instance of the <see cref="CellManager"/> class.
        /// </summary>
        /// <param name="tree"> Access the expressionTree.</param>
        public CellManager(ExpressionTree tree)
        {
            this.expressionTree = tree;
        }

        /// <summary>
        /// Create a operator node for each type of operator.
        /// </summary>
        /// <param name="operators"> character of operator.</param>
        /// <returns>The node of the new created node for that operator.</returns>
        /// <exception cref="NotSupportedException"> If there are other operator, return a exception.</exception>
        public OperatorNode CreateOperatorNode(char operators)
        {
            // Check which operator it is and create a node for it.
            switch (operators)
            {
                case '+':
                    return new AdditionNode(operators);
                case '-':
                    return new SubtractionNode(operators);
                case '*':
                    return new MultiplicationNode(operators);
                case '/':
                    return new DivisionNode(operators);
                default: // if it is not any of the operators that we support, throw an exception:
                    throw new NotSupportedException(
                        "Operator " + operators.ToString() + " not supported.");
            }
        }

        /// <summary>
        /// Converts the string inputted to a variable node or a constantnode.
        /// Referenced the following to check how to see if a string is a number or not.
        /// https://stackoverflow.com/questions/894263/identify-if-a-string-is-a-number.
        /// </summary>
        /// <param name="expression"> Expression of the part where it will be converted to node.</param>
        /// <returns> The converted node.</returns>
        public Node ConvertToNode(string expression)
        {
            // If we are able to make the expression as double, it's a number so convert it to constantNode, otherwise, variableNOde
            if (double.TryParse(expression, out double doubleValue))
            {
                return new ConstantNode(doubleValue);
            }
            else
            {
                return new VariableNode(expression, this.expressionTree);
            }
        }
    }
}