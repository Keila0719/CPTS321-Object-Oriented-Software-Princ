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
        [SetUp]
        public void Setup()
        {
        }


		/* 
		 * <summary> Testing for the normal case. This is to test if the input of normal expected values 
         * run as how the code is expected to. It will have a list of numbers that is in the range of 
         * {0, 20,000} </summary>
         */
		[Test]
		public void NormalTestDistinctNumbersHashSet()
		{
			// 1. Testing for Normal Case:
			// - Having normal values from the range of {0, 20,000}
			List<int> normalList = new List<int> { 1, 1, 3, 7, 6, 6, 5, 7, 7, 9 };
			int resultNormalList = DistinctNumbersHashSet(normalList);
			ClassicAssert.AreEqual(6, resultNormalList);
		}

		/* 
		 * <summary> Testing for the boundary case. This is to test if the input of boundary values for input/ 
		 * To test this, it would have a list of number that is at the end of the boundary of {0, 20000} such as
		 * 0 and 20,000. It will also test for an empty list. It will also test for empty list </summary>
		 */
		[Test]
		public void BoundaryTestDistinctNumbersHashSet()
		{
			// Testing for the numbers at the boundary or the end
			List<int> boundaryEndList = new List<int> { 0, 20000, 0, 20000 };
			int resultBoundaryEndList = DistinctNumbersHashSet(boundaryEndList);
			ClassicAssert.AreEqual(2, resultBoundaryEndList);

			// Testing for an empty list
			List<int> boundaryEmptyList = new List<int> { };
			int resultBoundaryEmptyList = DistinctNumbersHashSet(boundaryEmptyList);
			ClassicAssert.AreEqual(0, resultBoundaryEmptyList);
		}

	}
}
