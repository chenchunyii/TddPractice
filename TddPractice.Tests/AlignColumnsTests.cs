using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;

namespace TddPractice.Tests
{
    public class AlignColumnsTestts
    {
        private AlignColumns _alignColumns;
        [SetUp]
        public void Setup()
        {
            _alignColumns = new AlignColumns();
        }

        [TestCase("A$B", "A B", Description = "基本分割與單一空格")]
        [TestCase("Given$a$", "Given a", Description = "處理結尾錢字號")]
        [TestCase("a$b$\nccccc$d$", "a     b\nccccc d", Description = "多行長度不一")]
        [TestCase("a$b$c$\nd$", "a b c\nd", Description = "不是每一行的長度都一樣")]
        [TestCase("a$$c$\nd$ee$f$", "a    c\nd ee f", Description = "第一行中間是空的")]
        public void Align_WhenGivenInput_ShouldReturnExceptedAlignment(string input, string expected)
        {
            string result = _alignColumns.Align(input);
            Assert.That(result, Is.EqualTo(expected));
        }
    }
}