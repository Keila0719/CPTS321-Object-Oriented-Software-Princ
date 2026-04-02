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
        private Dictionary<string, HashSet<string>> reference = new Dictionary<string, HashSet<string>>();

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

            // For each cell in the spreadsheet, initialize them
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


        /// <summary>
        /// This will update the reference dictionary by adding the current cell into each cell that is referencing. If there is no instance for the referenceCell,
        /// it will create one and add itself to it.
        /// </summary>
        /// <param name="referenceCell"> The name of the cell that is being referenced by currentcell.</param>
        /// <param name="currentCell"> The name of the current cell.</param>
        public void UpdateReference(string referenceCell, string currentCell)
        {
            // Check if the current reference exist in the dictionary or not
            if (this.reference.ContainsKey(referenceCell))
            {
                // add the currentCell into the hashset of the referenceCell
                this.reference[referenceCell].Add(currentCell);
            }
            else
            {
                // If it doesn't exist, Create one and add the currentCell into it
                this.reference[referenceCell] = new HashSet<string> { currentCell };
            }
        }

        /// <summary>
        /// Determine if the current new expression causes a circular reference..
        /// </summary>
        /// <param name="referenceCellName"> The current referencing cell name.</param>
        /// <param name="currentCellName"> The current cell name that we need to check.</param>
        /// <param name="visitedCell"> Stores the cell names of the cell that we visited.</param>
        /// <returns> true/false of either it was a circular reference or not.</returns>
        public bool CheckCircularReference(string referenceCellName, string currentCellName, HashSet<string> visitedCell)
        {
            // If the referenceCell and currentCell names are the same, return true
            if (referenceCellName == currentCellName)
            {
                return true;
            }

            // If we already visited this cell, return false so it won't loop forever
            else if (visitedCell.Contains(referenceCellName))
            {
                return false;
            }

            // Since we checked this reference Cell, add it to the visitedCell set
            else
            {
                visitedCell.Add(referenceCellName);
            }

            // Make sure this referenceCellName exist in the reference dictionary
            if (this.reference.ContainsKey(referenceCellName))
            {
                // For each cell inside the reference, repeat the process
                foreach (string checkCell in this.reference[referenceCellName])
                {
                    // Do the checkcircularreference method for this current cell.
                    if (this.CheckCircularReference(checkCell, currentCellName, visitedCell))
                    {
                        return true;
                    }
                }
            }

            // Otherwise, return false
            return false;
        }

        /// <summary>
        /// Evaluate the current cell by using expressionTree class to help evaluate the expression. Checks if it's actually an expression by checking
        /// for = and replace the value with error case when it's doing some invalid things.
        /// </summary>
        /// /// <param name="currentCellName"> The name of the current cell that is being evaluated.</param>
        /// <param name="expression"> The expression of the current cell.</param>
        /// <returns> String of the evaluated value.</returns>
        public string? EvaluateCell(string currentCellName, string expression)
        {
            // If the string is empty, it means it only had the =
            if (string.IsNullOrEmpty(expression))
            {
                return string.Empty;
            }

            // From the expression, build a tree
            ExpressionTree expressionTree = new ExpressionTree(expression);

            // Get the list of Cell that this tree is referencing
            List<string> referenceList = expressionTree.GetVariableNames();

            // For each cell that this tree is referencing, get the value and set that variable
            for (int i = 0; i < referenceList.Count; i++)
            {
                HashSet<string> visited = new HashSet<string>();
                if (this.CheckCircularReference(currentCellName, referenceList[i], visited))
                {
                    // This means there was a circular references.
                    return "#Circular Reference!";
                }
            }

            for (int i = 0; i < referenceList.Count; i++)
            {
                // Get the current cell that is referencing
                Cell? currentCell = this.GetCell(referenceList[i]);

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
                expressionTree.SetVariable(referenceList[i], doubleValue);

                // Update the dependency
                this.UpdateReference(referenceList[i], currentCellName);
            }

            // Evaluate the tree
            double? newValue = expressionTree.Evaluate();

            // Check if it was an invalid formula
            if (newValue == null)
            {
                // This will mean the entered formula was invalid
                return "#NAME?";
            }

            // Return the evaluated value
            string newStringValue = newValue.ToString();
            return newStringValue;
        }

        /// <summary>
        /// Get the current cell name that is under row and column.
        /// </summary>
        /// <param name="row"> The current cell's row number.</param>
        /// <param name="column"> The current cell's column number.</param>
        /// <returns> Name of the cell at position row, column.</returns>
        public string GetCellName(int row, int column)
        {
            // The place that will store the current cell's name.
            string currentCellName = string.Empty;

            // Since the column is from 0 in the array but is from 1 (A) in the spreadsheet, increase it by 1.
            column++;

            // while column is greater than 0, calculate the character of the current column.
            while (column > 0)
            {
                // Get the current column's letter one by one
                currentCellName = (char)('A' + ((column - 1) % 26)) + currentCellName;

                // Go to the next letter in case there are more than one letter
                column = column / 26;
            }

            // Add the row at the end of the name. Add 1 since 0 is actually 1 in spreadsheet
            currentCellName += row + 1;

            // Return the name of the cell
            return currentCellName;
        }

        /// <summary>
        /// Clear all the references that this current cell is doing inside the dictionary
        /// </summary>
        /// <param name="currentCell"> The name of the current cell.</param>
        public void ClearReference(string currentCell)
        {
            // Make sure there is something in the reference, if there is nothing, return and exit
            if (this.reference.Count == 0)
            {
                return;
            }

            // Get each of the cell name key and remove the currentCell from each of the HashSet designated to the cellName
            foreach (var cellName in this.reference.Keys)
            {
                this.reference[cellName].Remove(currentCell);
            }
        }

        /// <summary>
        /// Updates the value of the cell that is referencing the currentCell.
        /// </summary>
        /// <param name="currentCell"> The cell name that is being referenced.</param>
        private void UpdateReferenceCellValue(string currentCell)
        {
            // Check if there is a reference created for this currentCell
            if (this.reference.ContainsKey(currentCell))
            {
                // Get each of the cell name of the cell that is referencing the current cell
                foreach (string referenceName in this.reference[currentCell])
                {
                    // Get the cell of referenceName and convert it to spreadsheetCell so later we can set the value
                    SpreadsheetCell referenceCell = (SpreadsheetCell)this.GetCell(referenceName);

                    // Make sure if this cell's text starts with an =
                    if (referenceCell != null && referenceCell.Text.Substring(0, 1).Equals("="))
                    {
                        // Evaluate the expression and set the new value back to its cell
                        string newValue = this.EvaluateCell(referenceName, referenceCell.Text.Substring(1));

                        referenceCell.SetValue(newValue);


                        // Update the cell value of each cell that is referencing the current cell
                        this.UpdateReferenceCellValue(referenceName);
                        this.CellPropertyChanged?.Invoke(referenceCell, new PropertyChangedEventArgs("Value"));
                    }
                }
            }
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

            // Get the current cell's name
            string currentCellName = this.GetCellName(cell.RowIndex, cell.ColumnIndex);

            // Clear all the references that the current cell is having from the dictionary
            this.ClearReference(currentCellName);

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
                        newValue = this.EvaluateCell(currentCellName, expression);
                    }
                }
            }

            cell.SetValue(newValue);

            if (!string.IsNullOrEmpty(newValue))
            {
                if (newValue.Substring(0, 1) != "#")
                {
                    // Re-calculate the cells that was referencing the current cell
                    this.UpdateReferenceCellValue(currentCellName);
                }
            }

            // After changing the value of the cell, call the event
            this.CellPropertyChanged(sender, new PropertyChangedEventArgs("Value"));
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
                this.OnPropertyChanged(nameof(newValue));
            }
        }
    }
}
