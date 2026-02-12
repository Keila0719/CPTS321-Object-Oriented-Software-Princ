using System;
using System.Text;
using HW3;
using NUnit.Framework.Internal;

namespace HW3Test
{
    public class Tests
    {
        [SetUp]
        public void Setup(){}
		/// <summary>
		/// Testing ReadLine() method by inputting a positive number to test if it does correctly return the fibonacci value
		/// for when testing for a positive value
		/// </summary>
		[Test]
		public void TestReadLinePositive()
		{
			StringBuilder stringBuilder = new StringBuilder();
			FibonacciTextReader fibonacciTextReader = new FibonacciTextReader(1);
			string test = fibonacciTextReader.ReadLine();
			// Check how to check the test
			Assert.That(test, Is.EqualTo("0"));
		}

		/// <summary>
		/// Testing ReadLine() method by inputting a number zero to test if method would return null.
		/// </summary>
		[Test]
		public void TestReadLineZero()
		{
			StringBuilder stringBuilder = new StringBuilder();
			FibonacciTextReader fibonacciTextReader = new FibonacciTextReader(0);
			string test = fibonacciTextReader.ReadLine();
			// Check how to check the test
			Assert.That(test, Is.EqualTo(null));
		}

		/// <summary>
		/// Testing ReadLine() method by inputting a negative number to test if method would return null.
		/// </summary>
		[Test]
		public void TestReadLineNegative()
		{
			StringBuilder stringBuilder = new StringBuilder();
			FibonacciTextReader fibonacciTextReader = new FibonacciTextReader(-1);
			string test = fibonacciTextReader.ReadLine();
			// Check how to check the test
			Assert.That(test, Is.EqualTo(null));
		}

	}
}
