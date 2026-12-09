using Tumakov_hw11.Attributes;

namespace Tumakov_hw11.RationalNumber
{
    [DeveloperInfo("Кобызева Елизавета", "2026-12-09")]
    public class Number
    {
        public int Numerator { get; set; }
        public int Denominator { get; set; }

        internal Number(int numerator, int denominator)
        {
            Numerator = numerator;
            Denominator = denominator;
        }

        public static bool operator ==(Number num1, Number num2)
        {
            return num1.Equals(num2);
        }

        public static bool operator !=(Number num1, Number num2)
        {
            return !num1.Equals(num2);
        }

        public static bool operator >(Number num1, Number num2)
        {
            return (num1.Numerator * num2.Denominator) > (num1.Denominator * num2.Numerator);
        }

        public static bool operator <(Number num1, Number num2)
        {
            return (num1.Numerator * num2.Denominator) < (num1.Denominator * num2.Numerator);
        }

        public static bool operator >=(Number num1, Number num2)
        {
            return (num1.Numerator * num2.Denominator) >= (num1.Denominator * num2.Numerator);
        }

        public static bool operator <=(Number num1, Number num2)
        {
            return (num1.Numerator * num2.Denominator) <= (num1.Denominator * num2.Numerator); ;
        }

        public static Number operator ++(Number num1)
        {
            return new Number(num1.Numerator + num1.Denominator, num1.Denominator);
        }

        public static Number operator -(Number num1, Number num2)
        {
            return new Number(num1.Numerator * num2.Denominator - num1.Denominator * num2.Numerator, num1.Denominator * num2.Denominator);
        }

        public static Number operator +(Number num1, Number num2)
        {
            return new Number(num1.Numerator * num2.Denominator + num1.Denominator * num2.Numerator, num1.Denominator * num2.Denominator);
        }

        public static Number operator *(Number num1, Number num2)
        {
            return new Number(num1.Numerator * num2.Numerator, num1.Denominator * num2.Denominator);
        }

        public static Number operator /(Number num1, Number num2)
        {
            return new Number(num1.Numerator * num2.Denominator, num1.Denominator * num2.Numerator);
        }

        public static Number operator %(Number num1, Number num2)
        {
            return AddNumber.NewNumber(num1.Numerator / num1.Denominator % num2.Numerator * num2.Denominator);
        }

        public override bool Equals(Object obj1)
        {
            Number num1 = GCD(obj1 as Number);
            if (num1 is not null && this is not null)
            {
                return num1.Denominator * this.Numerator == num1.Numerator * this.Denominator;
            }
            return false;
        }

        public override string ToString()
        {
            return $"{this.Numerator} / {this.Denominator}";
        }

        public static Number GCD(Number num)
        {
            if (num is null) { return null; }

            int num1 = Math.Abs(num.Numerator);
            int num2 = num.Denominator;
            while (num2 != 0)
            {
                int box = num1 % num2;
                num1 = num2;
                num2 = box;
            }
            int gcd = num1;

            return new Number(num.Numerator / gcd, num.Denominator / gcd);
        }
    }
}
