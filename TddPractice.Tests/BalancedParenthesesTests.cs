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
        [TestCase("{}")]
        [TestCase("[]")]
        [TestCase("[{}]")]
        [TestCase("([{}])")]
        public void CheckStringBalance_InputBalancedParentheses_ReturnTrue(string s)
        {
            bool isBalanced = _balancedParentheses.CheckStringBalance(s);
            Assert.That(isBalanced, Is.True);
        }

        [TestCase("(]")]
        [TestCase("[[[[[[{)]]]]]]")]
        [TestCase("(])")]
        public void CheckStringBalance_InputUnbalancedParentheses_ReturnFalse(string s)
        {
            bool isBalanced = _balancedParentheses.CheckStringBalance(s);
            Assert.That(isBalanced, Is.False);
        }

        [TestCase("")]
        public void CheckStringBalance_EmptyString_ReturnTrue(string s)
        {
            bool isBalanced = _balancedParentheses.CheckStringBalance(s);
            Assert.That(isBalanced, Is.True);
        }

        [TestCase("(")]
        [TestCase("[")]
        [TestCase("{")]
        [TestCase(")")]
        [TestCase("]")]
        [TestCase("}")]
        public void CheckStringBalance_SingleBracket_ReturnFalse(string s)
        {
            bool isBalanced = _balancedParentheses.CheckStringBalance(s);
            Assert.That(isBalanced, Is.False);
        }

        [TestCase(")(")]
        [TestCase("][")]
        [TestCase("}{")]
        public void CheckStringBalance_IncorrectOrder_ReturnFalse(string s)
        {
            bool isBalanced = _balancedParentheses.CheckStringBalance(s);
            Assert.That(isBalanced, Is.False);
        }

        [TestCase("({)}")]
        [TestCase("[({)]}")]
        public void CheckStringBalance_CrossedBrackets_ReturnFalse(string s)
        {
            bool isBalanced = _balancedParentheses.CheckStringBalance(s);
            Assert.That(isBalanced, Is.False);
        }

    }
}