using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp2
{
    public class BigNumber : IComparable<BigNumber>
    {
        private const int BASE_VALUE = 1000;
        private readonly List<int> number;

        public static BigNumber Zero => new BigNumber(0);

        public BigNumber()
        {
            number = new List<int> { 0 };
        }

        public BigNumber(int value) : this(value.ToString())
        {
        }

        public BigNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                number = new List<int> { 0 };
                return;
            }

            value = value.Trim();

            if (value[0] == '-')
                throw new ArgumentException("BigNumber поддерживает только неотрицательные числа.");

            number = new List<int>();

            for (int i = value.Length; i > 0; i -= 3)
            {
                int start = Math.Max(0, i - 3);
                int length = i - start;
                string part = value.Substring(start, length);
                number.Add(int.Parse(part));
            }

            Normalize();
        }

        private BigNumber(List<int> blocks)
        {
            number = new List<int>(blocks);
            Normalize();
        }

        private void Normalize()
        {
            while (number.Count > 1 && number[number.Count - 1] == 0)
            {
                number.RemoveAt(number.Count - 1);
            }
        }

        public bool IsZero()
        {
            return number.Count == 1 && number[0] == 0;
        }

        public int CompareTo(BigNumber other)
        {
            if (other == null)
                return 1;

            if (number.Count != other.number.Count)
                return number.Count.CompareTo(other.number.Count);

            for (int i = number.Count - 1; i >= 0; i--)
            {
                if (number[i] != other.number[i])
                    return number[i].CompareTo(other.number[i]);
            }

            return 0;
        }

        public BigNumber Add(BigNumber other)
        {
            List<int> result = new List<int>();
            int carry = 0;
            int maxLength = Math.Max(number.Count, other.number.Count);

            for (int i = 0; i < maxLength; i++)
            {
                int a = i < number.Count ? number[i] : 0;
                int b = i < other.number.Count ? other.number[i] : 0;

                int sum = a + b + carry;
                result.Add(sum % BASE_VALUE);
                carry = sum / BASE_VALUE;
            }

            if (carry > 0)
            {
                result.Add(carry);
            }

            return new BigNumber(result);
        }

        public BigNumber Subtract(BigNumber other)
        {
            if (CompareTo(other) < 0)
                throw new InvalidOperationException("Нельзя вычесть большее число из меньшего.");

            List<int> result = new List<int>();
            int borrow = 0;

            for (int i = 0; i < number.Count; i++)
            {
                int a = number[i] - borrow;
                int b = i < other.number.Count ? other.number[i] : 0;

                if (a < b)
                {
                    a += BASE_VALUE;
                    borrow = 1;
                }
                else
                {
                    borrow = 0;
                }

                result.Add(a - b);
            }

            return new BigNumber(result);
        }

        public BigNumber Multiply(int multiplier)
        {
            if (multiplier < 0)
                throw new ArgumentException("Множитель должен быть неотрицательным.");

            if (multiplier == 0 || IsZero())
                return new BigNumber(0);

            List<int> result = new List<int>();
            long carry = 0;

            for (int i = 0; i < number.Count; i++)
            {
                long current = (long)number[i] * multiplier + carry;
                result.Add((int)(current % BASE_VALUE));
                carry = current / BASE_VALUE;
            }

            while (carry > 0)
            {
                result.Add((int)(carry % BASE_VALUE));
                carry /= BASE_VALUE;
            }

            return new BigNumber(result);
        }

        public BigNumber Divide(int divisor)
        {
            if (divisor <= 0)
                throw new ArgumentException("Делитель должен быть больше нуля.");

            if (IsZero())
                return new BigNumber(0);

            List<int> temp = new List<int>();
            long remainder = 0;

            for (int i = number.Count - 1; i >= 0; i--)
            {
                long current = remainder * BASE_VALUE + number[i];
                temp.Add((int)(current / divisor));
                remainder = current % divisor;
            }

            temp.Reverse();
            return new BigNumber(temp);
        }

        public BigNumber Multiply(double factor)
        {
            if (factor < 0)
                throw new ArgumentException("Множитель должен быть неотрицательным.");

            int scale = 1000;
            int scaledFactor = (int)Math.Round(factor * scale);

            BigNumber temp = Multiply(scaledFactor);
            return temp.Divide(scale);
        }

        public BigNumber MultiplyPow(double factor, int times)
        {
            BigNumber result = new BigNumber(ToString());

            for (int i = 0; i < times; i++)
            {
                result = result.Multiply(factor);
            }

            return result;
        }

        public static BigNumber operator +(BigNumber a, BigNumber b)
        {
            return a.Add(b);
        }

        public static BigNumber operator -(BigNumber a, BigNumber b)
        {
            return a.Subtract(b);
        }

        public static bool operator >(BigNumber a, BigNumber b)
        {
            return a.CompareTo(b) > 0;
        }

        public static bool operator <(BigNumber a, BigNumber b)
        {
            return a.CompareTo(b) < 0;
        }

        public static bool operator >=(BigNumber a, BigNumber b)
        {
            return a.CompareTo(b) >= 0;
        }

        public static bool operator <=(BigNumber a, BigNumber b)
        {
            return a.CompareTo(b) <= 0;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            for (int i = number.Count - 1; i >= 0; i--)
            {
                if (i == number.Count - 1)
                    sb.Append(number[i].ToString());
                else
                    sb.Append(number[i].ToString("D3"));
            }

            string result = sb.ToString().TrimStart('0');
            return result == "" ? "0" : result;
        }
    }
}