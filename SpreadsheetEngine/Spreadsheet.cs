// <copyright file="Spreadsheet.cs" company="Keila Holcombe 011896868">
// Copyright (c) Keila Holcombe. All rights reserved.
// </copyright>
using System.ComponentModel;

namespace SpreadsheetEngine
{
    /// <summary>
    /// Store the 2D array of cells in the spreadsheet.
    /// </summary>
    public class Spreadsheet
    {
        /// <summary>
        /// Create an 2d array where it will store the SpreadSheetCell for each position.
        /// The website that I referenced:
        /// https://stackoverflow.com/questions/549399/c-sharp-creating-an-array-of-arrays.
        /// </summary>
        private readonly Cell[,] cells;

        /// <summary>
        /// Stores each cell name and what they are referencing
        /// </summary>
        private Dictionary<string, HashSet<string>> dependency = new Dictionary<string, HashSet<string>>();

        /// <summary>
        /// Store the current cell's reference list to dependency.
        /// </summary>
        /// <param name="currentCell"> The cell name of the current cell.</param>
        /// <param name="reference"> A list of referencing cells.</param>
        public void SetDependency(string currentCell, HashSet<string> reference)
        {
            // Set the current parentCell and what it's referencing into dependency
            this.dependency[currentCell] = reference;
        }

        /// <summary>
        /// Get the referencing cells of the current cell from the dependency dictionary.
        /// </summary>
        /// <param name="currentCell"> The cell name of the current cell.</param>
        /// <returns> Return the current cell's referencing cells.</returns>
        public HashSet<string> GetDependency(string currentCell)
        {
            return this.dependency[currentCell];
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Spreadsheet"/> class.
        /// Initializes the spreadsheet with the row count and column. Also initialize each cells.
        /// </summary>
        /// <param name="rows"> Number of total amount of rows the shreadsheet would have.</param>
        /// <param name="columns">Number of total amount of columns the shreadsheet would have.</param>
        public Spreadsheet(int rows, int columns)
        {
            // Initialize the row and column Count
            this.RowCount = rows;
            this.ColumnCount = columns;
            this.cells = new Cell[rows, columns];

            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    // Initializing the 2D array based on the row size and column size
                    this.cells[row, column] = new SpreadsheetCell(row, column);

                    // Got helped by Venera
                    this.cells[row, column].PropertyChanged += this.Spreadsheet_PropertyChanged;
                }
            }
        }

        /// <summary>
        /// Initializing the event of PropertyChangedEventHandler.
        /// </summary>
        public event PropertyChangedEventHandler CellPropertyChanged = static (sender, e) => { };

        /// <summary>
        /// Gets the number of columns in the spreadsheet.
        /// </summary>
        public int ColumnCount { get; }

        /// <summary>
        /// Gets the number of rows in the spreadsheet.
        /// </summary>
        public int RowCount { get; }

        /// <summary>
        /// Gets the cell at the position at the specified column and row indicies.
        /// </summary>
        /// <param name="rowIndex"> The index of row of the finding cell.</param>
        /// <param name="columnIndex">The index of column of the finding cell.</param>
        /// <returns> returns the cell at the specific column and row indicies.</returns>
        public Cell? GetCell(int rowIndex, int columnIndex)
        {
            // Check if the current cell is within the boundrary.
            if (columnIndex >= 0 && columnIndex < this.ColumnCount)
            {
                if (rowIndex >= 0 && rowIndex < this.RowCount)
                {
                    return this.cells[rowIndex, columnIndex];
                }
            }

            // If they are not in bounds, return null
            return null;
        }

        /// <summary>
        /// Gets the cell's name at the specified column and row indicies.
        /// </summary>
        /// <param name="cellName"> The name of the cell.</param>
        /// <returns> returns the cell by the name.</returns>
        public Cell? GetCell(string cellName)
        {
            // Check if the string is empty or not. If empty, return null.
            if (cellName == string.Empty)
            {
                return null;
            }

            int index = 0;

            // Count how many letters are in the cell name
            while (index < cellName.Length && char.IsLetter(cellName[index]))
            {
                index++;
            }

            // Parsing the string seprate the column and row
            string columnPart = cellName.Substring(0, index);
            string rowPart = cellName.Substring(index);

            // Try to convert the string row to int row
            if (!int.TryParse(rowPart, out int rowIndex))
            {
                return null;
            }

            // Since the spreadsheet starts by 1 but array starts from 0, decrease the row index by 1
            rowIndex -= 1;

            int columnIndex = 0;

            // Since we have a string of column, change it to ASCII number for each letter and subtract it by 'A' to get the columnIndex
            for (int i = 0; i < columnPart.Length; i++)
            {
                columnIndex *= 26;
                columnIndex += columnPart[i] - 'A' + 1;
            }

            // Same reason as rowIndex, decrease by 1 to set it the first to be 0.
            columnIndex -= 1;

            // Return the cell at the position by calling the other GetCell method
            return this.GetCell(rowIndex, columnIndex);
        }

        public void throwException(string exceptionType)
        {
            if (exceptionType == "#REF!")
            {

            }
            else if (exceptionType == "#VALUE!")
            {

            }
            else if (exceptionType == "#NAME?")
            {

            }
            else
            {
                return;
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="exoression"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public string? EvaluateCell(string expression)
        {
            // If the string is empty, it means it only had the =
            if (string.IsNullOrEmpty(expression))
            {
                return string.Empty;
            }

            // From the expression, build a tree
            ExpressionTree expressionTree = new ExpressionTree(expression);

            // Get the list of Cell that this tree is referencing
            List<string> reference = expressionTree.GetVariableNames();

            // For each cell that this tree is referencing, get the value and set that variable
            for (int i = 0; i < reference.Count; i++)
            {
                // Get the current cell that is referencing
                Cell? currentCell = this.GetCell(reference[i]);

                // Check if the referencing cell is a invalid reference or not
                if (currentCell == null)
                {
                    // This will mean that cell doesn't exist in the spreadsheet, invalid reference
                    return "#REF!";
                }

                // Get the current cell's value
                string currentValue = currentCell.Value;

                // Check if the string currentValue is able to convert to a numerical value
                if (!double.TryParse(currentValue, out double doubleValue))
                {
                    // This will mean wrong data type
                    return "#VALUE!";
                }

                // Set that reference name and value as variable
                expressionTree.SetVariable(reference[i], doubleValue);
            }

            // Evaluate the tree
            double? testValue = expressionTree.Evaluate();

            // Check if it was an invalid formula
            if (testValue == null)
            {
                // This will mean the entered formula was invalid
                return "#NAME?";
            }

            // Return the evaluated value
            string newValue = testValue.ToString();
            return newValue;
        }

        /// <summary>
        /// Spreadsheet event handler that will handle the text and value setters.
        /// For this section, I have got some guidence from Professor Venera.
        /// </summary>
        /// <param name="sender"> The cell that has changed.</param>
        /// <param name="e">The changing property.</param>
        private void Spreadsheet_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            // Get the cell from the sender
            SpreadsheetCell cell = (SpreadsheetCell)sender!;

            // Check if the property name is text, if not return
            if (e.PropertyName != "Text")
            {
                return;
            }

            // Store the new text of this cell
            string newValue = cell.Text;

            // Check if this cell's text starts with '='. Otherwise, the value must be computed based on the formula that comes after the '='
            if (!string.IsNullOrEmpty(cell.Text))
            {
                if (cell.Text.Substring(0, 1).Equals("="))
                {
                    // Get the rest of the text after '='
                    string expression = cell.Text.Substring(1);

                    // Check if it's null or empty, if it is, throw exception
                    if (string.IsNullOrEmpty(expression))
                    {
                        newValue = "=";
                    }
                    else
                    {
                        // Evaluate the current cell
                        newValue = this.EvaluateCell(expression);
                    }
                }

                // Store the new text to the cell's value
                cell.SetValue(newValue);
            }

            // After changing the value of the cell, call the event
            this.CellPropertyChanged(sender, new PropertyChangedEventArgs("Value"));
        }

        private void Spreadsheet_ReferenceChanged(object? sender, PropertyChangedEventArgs e)
        {

        }

        /// <summary>
        /// Manages the cell class by inheriting that class and allowing setting values.
        /// </summary>
        private class SpreadsheetCell : Cell
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="SpreadsheetCell"/> class.
            /// Initialize the SpreadsheetCell by calling the base class.
            /// </summary>
            /// <param name="currentRow">The number of the current row.</param>
            /// <param name="currentColumn">The number of the current column.</param>
            public SpreadsheetCell(int currentRow, int currentColumn)
                : base(currentRow, currentColumn)
            {
            }

            /// <summary>
            /// Sets the current's cell's value as the new value.
            /// </summary>
            /// <param name="newValue"> New string of the value that will be set to the cell's value.</param>
            public void SetValue(string newValue)
            {
                this.value = newValue;
            }
        }
    }
}
