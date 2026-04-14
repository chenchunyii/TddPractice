using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using TddPractice.Core;

namespace TddPractice.Tests
{
    public class CombinedNumberTestes
    {
        private CombinedNumber _combinedNumber;
        [SetUp]
        public void Setup()
        {
            _combinedNumber = new CombinedNumber();
        }

        [TestCase(null)]
        [TestCase(new int[] { })]
        public void FindLargestNumber_EmptyOrNullInput_RetrunNull(int[]? input)
        {
            string? result = _combinedNumber.FindLargestNumber(input);

            Assert.That(result, Is.Null);
        }

        [TestCase(new int[] { 1 }, "1")]
        [TestCase(new int[] { 111 }, "111")]
        [TestCase(new int[] { 111111 }, "111111")]
        public void FindLargestNumber_SingleElement_ReturnThatElement(int[] input, string expected)
        {
            string? result = _combinedNumber.FindLargestNumber(input);

            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(new int[] { 50, 2, 1, 9 }, "95021")]
        [TestCase(new int[] { 5, 50, 56 }, "56550")]
        [TestCase(new int[] { 420, 42, 423 }, "42423420")]
        public void FindLargestNumber_GeneralInput_ReturnLargestNumber(int[] input, string expected)
        {
            string? result = _combinedNumber.FindLargestNumber(input);

            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(new int[] { 0, 0 }, "0")]
        [TestCase(new int[] { 0, 0, 0 }, "0")]
        [TestCase(new int[] { 0, 0, 0, 0, 0, 0 }, "0")]
        public void FindLargestNumber_AllZero_ReturnZero(int[] input, string expected)
        {
            string? result = _combinedNumber.FindLargestNumber(input);

            Assert.That(result, Is.EqualTo(expected));
        }
    }
}