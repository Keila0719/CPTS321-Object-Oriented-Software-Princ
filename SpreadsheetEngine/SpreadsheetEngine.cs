// <copyright file="SpreadsheetEngine.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace SpreadsheetEngine
{
	using System;
	using System.Collections.Generic;
	using System.ComponentModel;
	using System.Text;
	using static System.Net.Mime.MediaTypeNames;

	/// <summary>
	/// Store the 2D array of cells in the spreadsheet.
	/// </summary>
	public class Spreadsheet
	{
		/// <summary>
		/// Manages the cell class by inheriting that class and allowing setting values.
		/// </summary>
		private class SpreadsheetCell : Cell
		{
			public SpreadsheetCell(int currentRow, int currentColmn) : base(currentRow, currentColmn) { }


			public void SetValue(string newValue)
			{
				this.value = newValue;
			}
		}

		/// <summary>
		/// Create an 2d array where it will store the SpreadSheetCell for each position.
		/// The website that I referenced:
		/// https://stackoverflow.com/questions/549399/c-sharp-creating-an-array-of-arrays
		/// </summary>
		private Cell[,] cells;

		public event PropertyChangedEventHandler CellPropertyChanged = delegate { };

		/// <summary>
		/// Initializes a new instance of the <see cref="Spreadsheet"/> class.
		/// Initializes the spreadsheet with the row count and column. Also 
		/// </summary>
		/// <param name="rows"> Number of total amount of rows the shreadsheet would have.</param>
		/// <param name="columns">Number of total amount of columns the shreadsheet would have.</param>
		public Spreadsheet(int rows, int columns)
		{
			
		}

		public int RowCount { get; }
		public int ColumnCount { get; }

		/// <summary>
		/// Gets the cell at the position at the specified column and row indicies.
		/// </summary>
		/// <param name="rowIndex"> The index of row of the finding cell.</param>
		/// <param name="columnIndex">The index of column of the finding cell.</param>
		/// <returns> returns the cell at the specific column and row indicies </returns>
		public Cell? GetCell(int rowIndex, int columnIndex)
		{
			
		}

		/// <summary>
		/// Gets the cell's name at the specified column and row indicies
		/// </summary>
		/// <param name="cellName"> The name of the cell.</param>
		/// <returns> returns the cell by the name</returns>
		public Cell? GetCell(string cellName)
		{
			
		}

		// Got some guidence from Professor Venera :D
		private void Spreadsheet_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			
		}
	}
}
