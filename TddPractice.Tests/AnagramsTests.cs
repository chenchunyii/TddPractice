using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using TddPractice.Core;

namespace TddPractice.Tests
{
    public class AnagramsTests
    {
        private Anagrams _anagrams;

        [SetUp]
        public void Setup()
        {
            _anagrams = new Anagrams();
        }

        [TestCase("word")]
        public void MakeAnagrams_CheckLength_ReturnNot0(string word)
        {
            HashSet<string> anagrams = _anagrams.MakeAnagrams(word);
            int length = anagrams.Count;
            bool isValid = length > 0;
            Assert.That(isValid, Is.True);
        }
    }
}