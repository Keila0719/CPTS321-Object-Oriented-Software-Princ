// <copyright file="Cell.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;

    /// <summary>
    /// Represets an abstract class of Cells which provides the base structure 
    /// of when dealing with cells. Stores the text and value for a single cell.
    /// </summary>
    public abstract class Cell : INotifyPropertyChanged
    {
        /// <summary>
        /// Stores the string of text. Represents the exact text that was entered into the cell.
        /// </summary>
        protected string text;

        /// <summary>
        /// Stores the string of values. Represents the evaluated value of the cell.
        /// </summary>
        protected string value;

        public event PropertyChangedEventHandler PropertyChanged = delegate{ };

        /// <summary>
        /// Initializes a new instance of the <see cref="Cell"/> class.
        /// Initializes the protected variables declared in the class.
        /// </summary>
        /// <param name="rowIndex"> The index of the cell's row.</param>
        /// <param name="columnIndex"> The index of the cell's column.</param>
        protected Cell(int rowIndex, int columnIndex)
        {
            // Initialize each variables
            this.RowIndex = rowIndex;
            this.ColumnIndex = columnIndex;
            this.text = string.Empty;
            this.value = string.Empty;
        }

        /// <summary>
        /// Gets the number that the RowIndex is currently storing.
        /// </summary>
        public int RowIndex { get; }

        /// <summary>
        /// Gets the number that the ColumnIndex is currently storing.
        /// </summary>
        public int ColumnIndex { get; }

        /// <summary>
        /// Gets or sets the text variable or sets the text variable after checking with the value.
        /// </summary>
        public string Text
        {
            get
            {
                return this.text;
            }

            set
            {
                if (this.text == value) { return; }
                this.text = value;
                this.PropertyChanged(this, new PropertyChangedEventArgs("Text"));
            }
        }

        /// <summary>
        /// Gets the text variable or sets the text variable by using the value.
        /// </summary>
        public string Value
        {
            get { return this.value; }
        }
    }
}
