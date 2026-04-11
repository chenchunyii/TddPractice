using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using TddPractice.Core;

namespace TddPractice.Tests
{
    public class BowlingGameTests
    {
        private BowlingGame _bowlingGame;
        [SetUp]
        public void Setup()
        {
            _bowlingGame = new BowlingGame();
        }

        [Test]
        public void Test1()
        {
            int result = _bowlingGame.CalculateTenPinBowlingScore();
            Assert.That(result, Is.EqualTo(0));
        }
    }
}