// <copyright file="Form1.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Spreadsheet_Keila_Holcombe
{
    using System.ComponentModel;
    using System.Security.Cryptography;
    using SpreadsheetEngine;

    public partial class Form1 : Form
    {
		private Spreadsheet spreadsheet;
		public Form1()
        {
            this.spreadsheet = new Spreadsheet(50, 26);

            InitializeComponent();
            this.InitializeDataGrid();
			this.spreadsheet.CellPropertyChanged += this.CellPropertyChanged;
		}

        /// <summary>
        /// Initializes the data grid view. Clear what the grid has for column and row. 
        /// Then add 26 colums with their name being from A - Z and also
        /// having 50 rows for each columns with the name being from 1 - 50.
        /// Referenced the following website to help implement the method:
        /// https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.datagridviewcolumn?view=windowsdesktop-10.0
        /// https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.datagridviewrow.headercell?view=windowsdesktop-10.0
        /// </summary>
        public void InitializeDataGrid()
        {
            // Clear what the grid had for column and row
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();

            dataGridView1.Size = new Size(300, 200);

            // Create A-Z columns
            this.dataGridView1.ColumnCount = 26;

            // Set the column header names A-Z
            for (int i = 0; i < 26; i++)
            {
                // inserting letters with ASCII numbers
                char letter = (char)(65 + i);
                dataGridView1.Columns[i].Name = letter.ToString();
            }

            // Create 1 - 50 rows
            this.dataGridView1.RowCount = 50;
            this.dataGridView1.RowHeadersVisible = true;

            // Set the column header names 1 - 50 rows
            for (int i = 0; i < 50; i++)
            {
                // inserting letters with ASCII numbers
                this.dataGridView1.Rows[i].HeaderCell.Value = i.ToString();
            }
        }

		/// <summary>
		/// For the following code, I referenced:
		/// https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.datagridviewrow.cells?view=windowsdesktop-10.0
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void CellPropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			Cell currentCell = (Cell)sender;
			int row = currentCell.RowIndex;
			int column = currentCell.ColumnIndex;
			// Check if the property name of e is value or text
			if (e.PropertyName == "Value")
			{
				this.dataGridView1.Rows[row].Cells[column].Value = currentCell.Value;
			}
		}

	}
}
