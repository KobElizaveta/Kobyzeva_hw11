using Tumakov_hw11.RationalNumber;

namespace Tumakov.Tests
{
    public class RatinalNumberTest
    {
        [Fact]
        public void RatinalNumber1() 
        { 
            var num1 = AddNumber.NewNumber(1, 2);
            var num2 = AddNumber.NewNumber(2, 3);
            var sum = num1 + num2;
            Assert.Equal("7 / 6", sum.ToString());
        }
    }
}
