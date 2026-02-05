using System;
using System.Collections.Generic;
using System.Text;

namespace HW2
{
    public class DistinctNumbers
    {
		/*
		 * <summary> This method will accept a list int that contains random integer number and 
		 * count how many distinct numbers are in the list by using HashSet </summary>
		 * <param name="randomNumbers"> List of random integer numbers </param>
		 * <returns> Count the number of distinct numbers in the list </returns>
		 */
		public int FindDistinctNumbersHashSet(List<int> randomNumbers)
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

		/*
		 * <summary> This method will accept a list int that contains random numbers and will
		 * count how many distinct numbers are in the list by using nested for loops. There will
		 * be a if statement for checking duplicate and will only use O(1) memory. </summary>
		 * <param name="randomNumbers"> List of random integer numbers </param>
		 * <returns> Count the number of distinct numbers in the list </returns>
		 */
		public int FindDistinctNumberNestedForLoops(List<int> randomNumbers)
		{
			return 0;
		}
	}
}
