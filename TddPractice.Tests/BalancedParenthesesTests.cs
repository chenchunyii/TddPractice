using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using TddPractice.Core;

namespace TddPractice.Tests
{
    public class BalancedParenthesesTests
    {
        private BalancedParentheses _balancedParentheses;
        [SetUp]
        public void Setup()
        {
            _balancedParentheses = new BalancedParentheses();
        }

        [TestCase("()")]
        public void Test1(string s)
        {
            bool isBalanced = _balancedParentheses.CheckStringBalance(s);
            Assert.That(isBalanced, Is.True);
        }
    }
}