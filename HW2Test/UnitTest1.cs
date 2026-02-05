using System;
using System.Collections.Generic;
using System.Text;
using HW2;
using NUnit.Framework.Legacy;
using NUnit.Framework;
using NUnit.Framework.Internal;


namespace HW2Test
{
    [TestFixture]
    public class Tests
    {
		DistinctNumbers distinctNumbers = new DistinctNumbers();
		[SetUp]
        public void Setup()
        {
        }

		/* duplicate
		 * <summary> Normal Case: Testing for the normal case. This is to test if the input of normal expected values 
         * run as how the code is expected to. It will have a list of numbers that is in the range of {0, 20,000} </summary>
         */
		[Test]
		public void TestDistinctNumbersHashSet_WithDuplicate()
		{
			// Having normal values from the range of {0, 20,000}
			List<int> normalList = new List<int> { 1, 1, 3, 7, 6, 6, 5, 7, 7, 9 };
			// Calling the method and storing the number of distinct numbers returned
			int resultNormalList = distinctNumbers.DistinctNumbersHashSet(normalList);
			// Asserting that the result is as expected
			ClassicAssert.AreEqual(6, resultNormalList);
		}

		/* 
		 * <summary> Boundary Case: Testing for the boundary case. This is to test if the input of boundary values for input. 
		 * To test this, it would have a list of number that is at the end of the boundary of {0, 20000} such as
		 * 0 and 20,000. </summary>
		 */
		[Test]
		public void TestDistinctNumbersHashSet_LimitNumbers()
		{
			// Testing for the numbers at the boundary or the end
			List<int> boundaryEndList = new List<int> { 0, 20000, 0, 20000 };
			// Calling the method and storing the number of distinct numbers returned
			int resultBoundaryEndList = distinctNumbers.DistinctNumbersHashSet(boundaryEndList);
			// Asserting that the result is as expected
			ClassicAssert.AreEqual(2, resultBoundaryEndList);
		}

		/* 
		 * <summary> Boundary Case: Testing for the boundary case. This is to test if the input of boundary values for input/ 
		 * To test this, it will test for empty list </summary>
		 */
		[Test]
		public void TestDistinctNumbersHashSet_EmptyList()
		{
			// Testing for an empty list
			List<int> boundaryEmptyList = new List<int> { };
			// Calling the method and storing the number of distinct numbers returned
			int resultBoundaryEmptyList = distinctNumbers.DistinctNumbersHashSet(boundaryEmptyList);
			// Asserting that the result is as expected
			ClassicAssert.AreEqual(0, resultBoundaryEmptyList);
		}


		/* 
		 * <summary> Error Case: Testing for the error case. This is to test the values that will cause an error or overflow.
		 * It will test with values like negative numbers or numbers that are out of the boundary of
		 * {0, 20,000} </summary>
		 */
		[Test]
		public void TestDistinctNumbersHashSet_OutBoundary()
		{
			// Negative values or something out of the boundary of {0, 20,000}
			List<int> errorList = new List<int> { -4, -203, 20003, 203213 };
			// Calling the method and storing the number of distinct numbers returned
			int resultError = distinctNumbers.DistinctNumbersHashSet(errorList);
			// Asserting that the result is as expected
			ClassicAssert.AreEqual(4, resultError);
		}
	}
}
