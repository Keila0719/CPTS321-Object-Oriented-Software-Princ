namespace Spreadsheet_Keila_Holcombe
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
			InitializeDataGrid();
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

			dataGridView1.ColumnCount = 26;

			// Set the column header names A-Z
			for (int i = 0; i < 26; i++)
			{
				// inserting letters with ASCII numbers
				char letter = (char)(65 + i);
				dataGridView1.Columns[i].Name = letter.ToString();
			}

			// Create 1 - 50 rows
			dataGridView1.RowCount = 50;
			dataGridView1.RowHeadersVisible = true;

			// Set the column header names 1 - 50 rows
			for (int i = 0; i < 50; i++)
			{
				// inserting letters with ASCII numbers
				dataGridView1.Rows[i].HeaderCell.Value = (i + 1).ToString();
			}
		}
	}
}
