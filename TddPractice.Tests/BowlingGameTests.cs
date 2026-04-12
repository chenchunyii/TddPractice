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

        [TestCase("")]
        [TestCase("t")]
        [TestCase("ee")]
        [TestCase("ssssssssss")]
        [TestCase("tttttttttttt")]
        [TestCase("||||||||||")]
        public void CalculateTenPinBowlingScore_InputEmptyOrNotAboutGameDetails_ReturnNull(string input)
        {
            int? result = _bowlingGame.CalculateTenPinBowlingScore(input);

            Assert.That(result, Is.EqualTo(null));
        }

        [TestCase("X|X|X|X|X|X|X|X|X|X||XX", 300)]
        [TestCase("9-|9-|9-|9-|9-|9-|9-|9-|9-|9-||", 90)]
        [TestCase("5/|5/|5/|5/|5/|5/|5/|5/|5/|5/||5", 150)]
        [TestCase("X|7/|9-|X|-8|8/|-6|X|X|X||81", 167)]
        public void CalculateTenPinBowlingScore_InputGameDetails_ReturnCorrectScore(string game, int expected)
        {
            int? result = _bowlingGame.CalculateTenPinBowlingScore(game);

            Assert.That(result, Is.EqualTo(expected));
        }
    }
}