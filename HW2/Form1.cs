namespace HW2
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
			RunDistinctIntegers();
		}
		private void RunDistinctIntegers() // this is your method
		{
			
		}

		/*
		 * <summary> This method will accept a list int that contains random integer number and 
		 * cound how many distinct numbers are in the list </summary>
		 * <param name="randomNumbers"> List of random integer numbers </param>
		 * <returns> Count the number of distinct numbers in the list </returns>
		 */
		public int DistinctNumbersHashSet(List<int> randomNumbers)
		{
			// Create a HashSet to store distinct numbers
			HashSet<int> distinctNumbers = new HashSet<int>();
			// Storing the random numbers from the randomNumber list into a HashSet
			int length = randomNumbers.Count;
			for (int i = 0; i < length; i++)
			{
				// Adding numbers to the HashSet
				distinctNumbers.Add(randomNumbers[i]);
			}

			// Count the amount of distinct numbers by getting the amount of values inside the hashset
			int distinctCount = distinctNumbers.Count;
			// Return the distinct number value
			return distinctCount;
		}

	}
}
