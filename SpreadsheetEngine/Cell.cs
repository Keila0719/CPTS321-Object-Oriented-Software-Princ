using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace SpreadsheetEngine
{
    /// <summary>
    /// Represets an abstract class of Cells which provides the base structure 
    /// of when dealing with cells.
    /// </summary>
    public abstract class Cell
    {
		/// <summary>
		/// Stores the string of text 
		/// </summary>
		protected string text;

        /// <summary>
        /// Stores the string of values
        /// </summary>
        protected string value;
        
        /// <summary>
        /// Initializes the protected variables declared in the class
        /// </summary>
        /// <param name="rowIndex"></param>
        /// <param name="columnIndex"></param>
        protected Cell (int rowIndex, int columnIndex)
        {
            this.RowIndex = rowIndex;
            this.ColumnIndex = columnIndex;
            this.Text = "";
            this.value = "";
        }

        /// <summary>
        /// Gets the text variable or sets the text variable after checking with the value
        /// </summary>
		protected string Text 
        {
            get { return Text}
            set { if (value == this.text) { return; }
                this.text = value;
                this.PropertyChanged(this, new PropertyChangedEventArgs(Text));

            }
        }

		/// <summary>
		/// Gets the text variable or sets the text variable by using the value
		/// </summary>
		protected string Value
        {
            get { return Value; }
            set { if (value == this.value) { return; }
                this.value = value;
                this.PropertyChanged(this, new PropertyChangedEventArgs(Value))

        }

        /// <summary>
        /// Gets the number that the RowIndex is currently storing
        /// </summary>
        protected int RowIndex { get; }

		/// <summary>
		/// Gets the number that the ColumnIndex is currently storing
		/// </summary>
		protected int ColumnIndex { get; }
        
    }
}
