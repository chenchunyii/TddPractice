using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TddPractice.Core;

namespace TddPractice.Tests
{

    public class DaysOfXmasTests
    {
        private string _lyrics;
        private string[] _paragraphs;

        public DaysOfXmasTests()
        {
            _lyrics = DaysOfXmas.OutputLyrics();
            _paragraphs = _lyrics.Split("\n\n");
        }

        [TestCase(0, "On the first day of Christmas\nMy true love gave to me:\nA partridge in a pear tree.")]
        [TestCase(1, "On the second day of Christmas\nMy true love gave to me:\nTwo turtle doves and\nA partridge in a pear tree.")]
        [TestCase(2, "On the third day of Christmas\nMy true love gave to me:\nThree french hens\nTwo turtle doves and\nA partridge in a pear tree.")]
        [TestCase(3, "On the fourth day of Christmas\nMy true love gave to me:\nFour calling birds\nThree french hens\nTwo turtle doves and\nA partridge in a pear tree.")]
        [TestCase(4, "On the fifth day of Christmas\nMy true love gave to me:\nFive golden rings\nFour calling birds\nThree french hens\nTwo turtle doves and\nA partridge in a pear tree.")]
        [TestCase(5, "On the sixth day of Christmas\nMy true love gave to me:\nSix geese a-laying\nFive golden rings\nFour calling birds\nThree french hens\nTwo turtle doves and\nA partridge in a pear tree.")]
        [TestCase(6, "On the seventh day of Christmas\nMy true love gave to me:\nSeven swans a-swimming\nSix geese a-laying\nFive golden rings\nFour calling birds\nThree french hens\nTwo turtle doves and\nA partridge in a pear tree.")]
        [TestCase(7, "On the eighth day of Christmas\nMy true love gave to me:\nEight maids a-milking\nSeven swans a-swimming\nSix geese a-laying\nFive golden rings\nFour calling birds\nThree french hens\nTwo turtle doves and\nA partridge in a pear tree.")]
        [TestCase(8, "On the ninth day of Christmas\nMy true love gave to me:\nNine ladies dancing\nEight maids a-milking\nSeven swans a-swimming\nSix geese a-laying\nFive golden rings\nFour calling birds\nThree french hens\nTwo turtle doves and\nA partridge in a pear tree.")]
        [TestCase(9, "On the tenth day of Christmas\nMy true love gave to me:\nTen lords a-leaping\nNine ladies dancing\nEight maids a-milking\nSeven swans a-swimming\nSix geese a-laying\nFive golden rings\nFour calling birds\nThree french hens\nTwo turtle doves and\nA partridge in a pear tree.")]
        [TestCase(10, "On the eleventh day of Christmas\nMy true love gave to me:\nEleven pipers piping\nTen lords a-leaping\nNine ladies dancing\nEight maids a-milking\nSeven swans a-swimming\nSix geese a-laying\nFive golden rings\nFour calling birds\nThree french hens\nTwo turtle doves and\nA partridge in a pear tree.")]
        [TestCase(11, "On the twelfth day of Christmas\nMy true love gave to me:\nTwelve drummers drumming\nEleven pipers piping\nTen lords a-leaping\nNine ladies dancing\nEight maids a-milking\nSeven swans a-swimming\nSix geese a-laying\nFive golden rings\nFour calling birds\nThree french hens\nTwo turtle doves and\nA partridge in a pear tree.")]
        public void GetVerse_ReturnsCorrectVerse(int day, string expected)
        {
            Assert.That(_paragraphs[day], Is.EqualTo(expected));
        }
    }
}