using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using TddPractice.Core;

namespace TddPractice.Tests
{
    public class ClosestToZeroTests
    {
        private ClosestToZero _closestToZero;

        [SetUp]
        public void Setup()
        {
            _closestToZero = new ClosestToZero();
        }

        [TestCase(null)]
        [TestCase(new int[] { })]
        public void FindTheClosestToZero_NullOrEmptyInput_ReturnNull(int[]? input)
        {
            int? result = _closestToZero.FindTheClosestToZero(input);

            Assert.That(result, Is.Null);
        }

        [TestCase(new int[] { 1 }, 1)]
        [TestCase(new int[] { 22 }, 22)]
        [TestCase(new int[] { 333 }, 333)]
        public void FindTheClosestToZero_SingleElement_RetrunSameElement(int[] input, int excepted)
        {
            int? result = _closestToZero.FindTheClosestToZero(input);

            Assert.That(result, Is.EqualTo(excepted));
        }

        [TestCase(new int[] { 1, -1 }, 1)]
        [TestCase(new int[] { 1, -1, 2, -2 }, 1)]
        [TestCase(new int[] { 2, -2, 3, 4, 5, -2 }, 2)]
        public void FindTheClosestToZero_Tie_RetrunPositive(int[] input, int excepted)
        {
            int? result = _closestToZero.FindTheClosestToZero(input);

            Assert.That(result, Is.EqualTo(excepted));
        }

        [TestCase(new int[] { 1, 2, 3, 4, 5 }, 1)]
        [TestCase(new int[] { 2, 3, 4, 5 }, 2)]
        [TestCase(new int[] { 3, 4, 5 }, 3)]
        [TestCase(new int[] { 3, 4, 5, 0 }, 0)]
        public void FindTheClosestToZero_GeneralInput_ReturnCorrectEelement(int[] input, int excepted)
        {
            int? result = _closestToZero.FindTheClosestToZero(input);

            Assert.That(result, Is.EqualTo(excepted));
        }
    }
}