using DeveloperInfoAttributes;
namespace RationalNumbers
{
    [DeveloperInfo("Иванов Иван", "15.12.2023")]
    [DeveloperInfo("Петрова Мария", "20.01.2024")]
    public class RationalNumber
    {
        private long numerator;
        private long denominator;

        public RationalNumber(long numerator, long denominator)
        {
            if (denominator == 0)
                throw new ArgumentException("Знаменатель не может быть равен нулю");

            this.numerator = numerator;
            this.denominator = denominator;
            Normalize();
        }

        private void Normalize()
        {
            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            long gcd = GCD(Math.Abs(numerator), Math.Abs(denominator));
            numerator /= gcd;
            denominator /= gcd;
        }

        private static long GCD(long a, long b)
        {
            while (b != 0)
            {
                long temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }
        private static long LCM(long a, long b)
        {
            return Math.Abs(a * b) / GCD(a, b);
        }

        public static bool operator ==(RationalNumber a, RationalNumber b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.numerator == b.numerator && a.denominator == b.denominator;
        }
        public static bool operator !=(RationalNumber a, RationalNumber b)
        {
            return !(a == b);
        }
        public static bool operator <(RationalNumber a, RationalNumber b)
        {
            long lcm = LCM(a.denominator, b.denominator);
            long numA = a.numerator * (lcm / a.denominator);
            long numB = b.numerator * (lcm / b.denominator);
            return numA < numB;
        }
        public static bool operator >(RationalNumber a, RationalNumber b)
        {
            long lcm = LCM(a.denominator, b.denominator);
            long numA = a.numerator * (lcm / a.denominator);
            long numB = b.numerator * (lcm / b.denominator);
            return numA > numB;
        }
        public static bool operator <=(RationalNumber a, RationalNumber b)
        {
            return a < b || a == b;
        }
        public static bool operator >=(RationalNumber a, RationalNumber b)
        {
            return a > b || a == b;
        }

        public static RationalNumber operator +(RationalNumber a, RationalNumber b)
        {
            long lcm = LCM(a.denominator, b.denominator);
            long newNumerator = a.numerator * (lcm / a.denominator) + b.numerator * (lcm / b.denominator);
            return new RationalNumber(newNumerator, lcm);
        }
        public static RationalNumber operator -(RationalNumber a, RationalNumber b)
        {
            long lcm = LCM(a.denominator, b.denominator);
            long newNumerator = a.numerator * (lcm / a.denominator) - b.numerator * (lcm / b.denominator);
            return new RationalNumber(newNumerator, lcm);
        }
        public static RationalNumber operator *(RationalNumber a, RationalNumber b)
        {
            return new RationalNumber(a.numerator * b.numerator, a.denominator * b.denominator);
        }
        public static RationalNumber operator /(RationalNumber a, RationalNumber b)
        {
            if (b.numerator == 0)
                throw new DivideByZeroException("Деление на ноль");
            return new RationalNumber(a.numerator * b.denominator, a.denominator * b.numerator);
        }
        public static RationalNumber operator %(RationalNumber a, RationalNumber b)
        {
            RationalNumber quotient = a / b;
            long wholePart = (long)(float)quotient;
            return a - (b * new RationalNumber(wholePart, 1));
        }
        public static RationalNumber operator ++(RationalNumber a)
        {
            return a + new RationalNumber(1, 1);
        }
        public static RationalNumber operator --(RationalNumber a)
        {
            return a - new RationalNumber(1, 1);
        }
        public static explicit operator float(RationalNumber value)
        {
            return (float)value.numerator / value.denominator;
        }

        public static explicit operator int(RationalNumber value)
        {
            return (int)(value.numerator / value.denominator);
        }
        public override bool Equals(object obj)
        {
            return Equals(obj as RationalNumber);
        }
        public bool Equals(RationalNumber other)
        {
            return other != null && this == other;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(numerator, denominator);
        }
        public override string ToString()
        {
            if (denominator == 1)
                return numerator.ToString();
            else
                return $"{numerator}/{denominator}";
        }
    }

}
