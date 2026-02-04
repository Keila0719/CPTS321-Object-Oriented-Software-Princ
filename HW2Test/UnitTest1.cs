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

        [Test]
		/* 
		 * <summary> Testing for the normal case. This is to test if the input of normal expected values 
         * run as how the code is expected to. It will have a list of numbers that is in the range of 
         * {0, 20,000} </summary>
         */
		public void NormalTestDistinctNumbersHashSet()
		{
			// 1. Testing for Normal Case:
			// - Having normal values from the range of {0, 20,000}
			List<int> normalList = new List<int> { 1, 1, 3, 7, 6, 6, 5, 7, 7, 9 };
		}

		
	}
}
