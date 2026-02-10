namespace HW3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Use ReadToEnd() function to load all text from the reader and put it in the text box.
        /// </summary>
        /// <param name="sr"> The text file where it will read from. </param>
		private void LoadText(TextReader sr)
		{
			// Using ReadToEnd() to load all text from the reader and put it in the text box
			textBox1.Text = sr.ReadToEnd();
		}

		/// <summary>
		/// Open file and load by calling the LoadText() method. I referenced the following links to learn about how to open a file using openFileDialog:
		/// Referenced https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/how-to-open-files-using-the-openfiledialog-component
		/// Referenced https://learn.microsoft.com/en-us/dotnet/api/system.io.streamreader?view=net-10.0&redirectedfrom=MSDN
		/// </summary>
		/// 
		private void openFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Check if a user chose a valid file
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Get the file name
                string file = openFileDialog1.FileName;
                // Open file and save it to sr
				using (StreamReader sr = new StreamReader(file))
                {
                    // Load the file by calling LoadText() method
                    LoadText(sr);
                }
            }
        }

        private void loadFibonacciNumbersfirstToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Load Fibonacci numbers (first 50)
        }

        private void loadFibonacciNumbersfirst100ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Load Fibonacci numbers (first 100)
        }

        private void saveToFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Save to file...
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Text box
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            // menu strip
        }

        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // open file
        }

        private void saveFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // save file
        }
    }
}
