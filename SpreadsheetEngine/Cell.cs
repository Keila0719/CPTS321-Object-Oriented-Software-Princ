// <copyright file="Cell.cs" company="Keila Holcombe 011896868">
// Copyright (c) Keila Holcombe. All rights reserved.
// </copyright>
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace SpreadsheetEngine
{
    /// <summary>
    /// Represets an abstract class of Cells which provides the base structure 
    /// of when dealing with cells. Stores the text and value for a single cell.
    /// </summary>
    public abstract class Cell(int rowIndex, int columnIndex) : INotifyPropertyChanged
    {
        /// <summary>
        /// Stores the string of values. Represents the evaluated value of the cell.
        /// </summary>
        protected string value = string.Empty;

        // Backing event field for PropertyChanged

        /// <inheritdoc/>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Gets the number that the RowIndex is currently storing.
        /// </summary>
        public int RowIndex { get; } = rowIndex;

        /// <summary>
        /// Gets the number that the ColumnIndex is currently storing.
        /// </summary>
        public int ColumnIndex { get; } = columnIndex;

        private string text = string.Empty;

        /// <summary>
        /// Gets or sets the text variable or sets the text variable after checking with the value.
        /// </summary>
        public string Text
        {
            get => this.text;

            set
            {
                if (this.text == value)
                {
                    return;
                }

                text = value;
                this.OnPropertyChanged(nameof(this.Text));
            }
        }

        /// <summary>
        /// Gets the text variable or sets the text variable by using the value.
        /// </summary>
        public string Value
        {
            get { return this.value; }
        }

        // Protected method to raise the event
        protected void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
