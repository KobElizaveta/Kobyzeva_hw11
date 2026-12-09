namespace Tumakov_hw11.RationalNumber
{
    public class AddNumber
    {
        public static Number NewNumber(int numerator, int denominator)
        {
            return new Number(numerator, denominator);
        }

        public static Number NewNumber(float number)
        {
            (int num, int denom) = ToCommonFraction(number);
            return new Number(num, denom);
        }

        public static Number NewNumber(float numerator, float denominator)
        {
            (int num1, int denom1) = ToCommonFraction(numerator);
            (int num2, int denom2) = ToCommonFraction(denominator);
            return new Number(num1 * denom2, denom1 * num2);
        }

        public static Number NewNumber(string number)
        {
            string[] nums = number.Split("/");
            if (nums.Length != 2) { return null; }
            if (int.TryParse(nums[0].Trim(), out int num1) && int.TryParse(nums[1].Trim(), out int num2))
            {
                return NewNumber(num1, num2);
            }
            return null;
        }

        public static (int num, int demon) ToCommonFraction(float number)
        {
            int denom = 1;
            while (number != (int)number)
            {
                number *= 10;
                denom *= 10;
            }

            int num1 = Math.Abs((int)number);
            int num2 = denom;
            while (num2 != 0)
            {
                int box = num1 % num2;
                num1 = num2;
                num2 = box;
            }
            int gcd = num1;

            return ((int)number / gcd, denom / gcd);
        }
    }
}
