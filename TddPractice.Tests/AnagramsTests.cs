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

        [TestCase("ab")]
        public void GenericAnagrams_InputAb_ReturnAbAndBa(string word)
        {
            HashSet<string> anagrams = _anagrams.MakeAnagrams(word);
            int count = anagrams.Count;

            Assert.That(anagrams, Has.Member("ab"));
            Assert.That(anagrams, Has.Member("ba"));
            Assert.That(count, Is.EqualTo(2));
        }

        [Test]
        public void GenericAnagrams_SingleString_ReturnSameSingleString()
        {
            string testSingleString = "c";
            HashSet<string> anagrams = _anagrams.MakeAnagrams(testSingleString);

            Assert.That(anagrams, Has.Member(testSingleString));
        }

        [Test]
        public void GenericAnagrams_EmptyString_RetrunEmptyString()
        {
            string testEmptyString = "";
            HashSet<string> anagrams = _anagrams.MakeAnagrams(testEmptyString);

            Assert.That(anagrams, Has.Member(testEmptyString));
        }

        [Test]
        public void GenericAnagrams_RepeatedCharators_ReturnSingleAnagram()
        {
            string testReapeatedCharactors = "aaaaaaaa";
            HashSet<string> anagrams = _anagrams.MakeAnagrams(testReapeatedCharactors);

            Assert.That(anagrams, Has.Member(testReapeatedCharactors));
            Assert.That(anagrams.Count, Is.EqualTo(1));
        }

        [Test]
        public void GenericAnagrams_ThreeCharactors_ReturnAllPermutation()
        {
            string testString = "abc";
            HashSet<string> anagrams = _anagrams.MakeAnagrams(testString);

            HashSet<string> expected = new HashSet<string>
            {
                "abc", "acb", "bac", "bca", "cab", "cba"
            };

            Assert.That(anagrams.Count, Is.EqualTo(expected.Count));

            foreach (string anagram in expected)
            {
                Assert.That(anagrams, Has.Member(anagram));
            }
        }
    }
}