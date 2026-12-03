using System;

namespace TumakovLab2
{
    public class Rational
    {
        public int Numerator { get; private set; }
        public int Denominator { get; private set; }

        public Rational(int numerator, int denominator)
        {
            if (denominator == 0)
            {
                throw new ArgumentException("Знаменатель не может быть равен нулю.");
            }
            else if (denominator < 0)
            {
                Numerator = -numerator;
                Denominator = -denominator;
            }
            else
            {
                Numerator = numerator;
                Denominator = denominator;
            }
        }

        public Rational(int numerator)
            : this(numerator, 1)
        {
        }

        public Rational()
            : this(0, 1)
        {
        }

        private static int Compare(Rational left, Rational right)
        {
            int leftScaled = left.Numerator * right.Denominator;
            int rightScaled = right.Numerator * left.Denominator;

            if (leftScaled < rightScaled)
            {
                return -1;
            }
            else if (leftScaled > rightScaled)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return false;
            }
            else if (obj is Rational)
            {
                Rational other = (Rational)obj;
                return Compare(this, other) == 0;
            }
            else
            {
                return false;
            }
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + Numerator.GetHashCode();
            hash = hash * 31 + Denominator.GetHashCode();
            return hash;
        }

        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }

        public static bool operator ==(Rational left, Rational right)
        {
            if (ReferenceEquals(left, null) && ReferenceEquals(right, null))
            {
                return true;
            }
            else if (ReferenceEquals(left, null) || ReferenceEquals(right, null))
            {
                return false;
            }
            else
            {
                return Compare(left, right) == 0;
            }
        }

        public static bool operator !=(Rational left, Rational right)
        {
            return !(left == right);
        }

        public static bool operator <(Rational left, Rational right)
        {
            return Compare(left, right) < 0;
        }

        public static bool operator >(Rational left, Rational right)
        {
            return Compare(left, right) > 0;
        }

        public static bool operator <=(Rational left, Rational right)
        {
            return Compare(left, right) <= 0;
        }

        public static bool operator >=(Rational left, Rational right)
        {
            return Compare(left, right) >= 0;
        }

        public static Rational operator +(Rational left, Rational right)
        {
            int num = left.Numerator * right.Denominator + right.Numerator * left.Denominator;
            int den = left.Denominator * right.Denominator;
            return new Rational(num, den);
        }

        public static Rational operator -(Rational left, Rational right)
        {
            int num = left.Numerator * right.Denominator - right.Numerator * left.Denominator;
            int den = left.Denominator * right.Denominator;
            return new Rational(num, den);
        }

        public static Rational operator *(Rational left, Rational right)
        {
            int num = left.Numerator * right.Numerator;
            int den = left.Denominator * right.Denominator;
            return new Rational(num, den);
        }

        public static Rational operator /(Rational left, Rational right)
        {
            if (right.Numerator == 0)
            {
                throw new DivideByZeroException("Деление на ноль.");
            }
            else
            {
                int num = left.Numerator * right.Denominator;
                int den = left.Denominator * right.Numerator;
                return new Rational(num, den);
            }
        }

        public static Rational operator %(Rational left, Rational right)
        {
            Rational quotient = left / right;
            int intPart = quotient.Numerator / quotient.Denominator;
            return left - (right * new Rational(intPart));
        }

        public static Rational operator ++(Rational r)
        {
            return r + new Rational(1);
        }

        public static Rational operator --(Rational r)
        {
            return r - new Rational(1);
        }

        public static implicit operator float(Rational r)
        {
            return (float)r.Numerator / r.Denominator;
        }

        public static implicit operator int(Rational r)
        {
            return r.Numerator / r.Denominator;
        }

        public static explicit operator Rational(float value)
        {
            int den = 1000000;
            int num = (int)(value * den);
            return new Rational(num, den);
        }

        public static explicit operator Rational(int value)
        {
            return new Rational(value);
        }
    }
}