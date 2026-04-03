using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TddPractice.Core;

namespace TddPractice.Tests
{
    public class ABCProblemTests
    {

        [TestCase("A", true)]
        [TestCase("BARK", true)]
        [TestCase("BOOK", false)]
        [TestCase("TREAT", true)]
        [TestCase("COMMON", false)]
        [TestCase("SQUAD", true)]
        [TestCase("CONFUSE", true)]
        public void CanMakeWord_Word_RetrunResult(string word, bool expected)
        {
            bool result = new ABCProblem().CanMakeWord(word);
            Assert.That(result, Is.EqualTo(expected));
        }
    }
}