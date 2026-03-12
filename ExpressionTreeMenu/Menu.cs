using System;
using System.Collections.Generic;
using System.Text;
using SpreadsheetEngine;

namespace ExpressionTreeMenu
{
	/// <summary>
	/// Creates a menu so that the users create expressions and variables and evaluate them.
	/// </summary>
    public class Menu
    {
		private ExpressionTree expressionTree;

		/// <summary>
		/// Stores the string of expression and allows a getter and setter for it.
		/// </summary>
		public string Expression { get; set; }

		/// <summary>
		/// Stores the name of the variable and allow access bu getters and setters.
		/// </summary>
		public string VariableName { get; set; }

		/// <summary>
		/// Stores the value of the variable and allow access by getters and setters.
		/// </summary>
		public double VariableValue { get; set; }


		/// <summary>
		/// Initializes the expression and the expressionTree.
		/// </summary>
		public Menu()
		{
			this.Expression = "";
			this.expressionTree = new ExpressionTree(this.Expression);

		}

		/// <summary>
		/// Displays the menu to the user and allow them to create expression, variable, and evaluate expressions.
		/// </summary>
		public void ShowMenu()
		{
			int input = 0;
			do
			{
				// Display the menu to the user
				Console.WriteLine("Menu (current expression = \"" + this.Expression + "\")");
				Console.WriteLine("\t1 = Enter a new expression");
				Console.WriteLine("\t2 = Set a variable value");
				Console.WriteLine("\t3 = Evaluate tree");
				Console.WriteLine("\t4 = Quit");

				// Stores user's answer to what they want to do
				String answer = Console.ReadLine();

				// Check which choice the user decided
				switch (answer)
				{
					// If the user choose if they want to create expression
					case "1":
						// Get the user's expression
						Console.WriteLine("Enter new expression: ");
						this.Expression = Console.ReadLine();

						// New expression came in so create the tree
						expressionTree.BuildExpressionTree(this.Expression);
						break;

					// If the user choose if they want to create variable
					case "2":
						// Get the variable name
						Console.WriteLine("Enter variable name: ");
						this.VariableName = Console.ReadLine();

						// Get the value for that variable
						Console.WriteLine("Enter variable value: ");
						string valueString = Console.ReadLine();

						// Convert the variable value to a double number
						this.VariableValue = double.Parse(valueString);

						// Store variable name to the dictionary by calling SetVariable method()
						expressionTree.SetVariable(this.VariableName, this.VariableValue);
						break;

					// If the user choose if they want to evaluate the expression
					case "3":
						// This will later store the evaluated value
						double? evaluateTree = 0;

						// Evaluate the tree
						evaluateTree = expressionTree.Evaluate();

						// Check if the value of evaluating tree is not null
						if (evaluateTree == null)
						{
							Console.WriteLine("Invalid expression");
							break;
						}

						// Print the result as well as rounding the answer to the 4th decimal place so it won't be too long
						Console.WriteLine("Evaluated answer: " + Math.Round((double)evaluateTree, 4));
						break;

					case "4":
						// Exit the program
						input = 4;
						Console.WriteLine("Done");
						break;

					default:
						// ignore invalid input
						break;
				}
			} while (input != 4);
		}
	}
}
