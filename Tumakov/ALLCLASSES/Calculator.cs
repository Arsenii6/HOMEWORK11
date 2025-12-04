using DeveloperInfoAttributes;
using RationalNumbers;
using System.Reflection;

namespace Calculators
{
    public class Calculator
    {
        [DeveloperInfo("Сидоров Алексей")]
        public RationalNumber Add(RationalNumber a, RationalNumber b)
        {
            long lcm = LCM(a.GetPrivateDenominator(), b.GetPrivateDenominator());
            long newNumerator = a.GetPrivateNumerator() * (lcm / a.GetPrivateDenominator()) +
                               b.GetPrivateNumerator() * (lcm / b.GetPrivateDenominator());
            return new RationalNumber(newNumerator, lcm);
        }

        [DeveloperInfo("Кузнецова Ольга", "10.02.2024")]
        public RationalNumber Multiply(RationalNumber a, RationalNumber b)
        {
            return new RationalNumber(a.GetPrivateNumerator() * b.GetPrivateNumerator(),
                                     a.GetPrivateDenominator() * b.GetPrivateDenominator());
        }

        private static long LCM(long a, long b)
        {
            return Math.Abs(a * b) / GCD(a, b);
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
    }
    public static class RationalNumberExtensions
    {
        public static long GetPrivateNumerator(this RationalNumber rn)
        {
            var field = typeof(RationalNumber).GetField("numerator",
                BindingFlags.NonPublic | BindingFlags.Instance);
            return (long)field.GetValue(rn);
        }

        public static long GetPrivateDenominator(this RationalNumber rn)
        {
            var field = typeof(RationalNumber).GetField("denominator",
                BindingFlags.NonPublic | BindingFlags.Instance);
            return (long)field.GetValue(rn);
        }
    }
}
