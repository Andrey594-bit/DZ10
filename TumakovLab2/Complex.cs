using System;

namespace TumakovLab2
{
    public class Complex
    {
        public double Re { get; }
        public double Im { get; }

        public Complex(double re, double im)
        {
            Re = re;
            Im = im;
        }

        public Complex(double re)
            : this(re, 0)
        {
        }

        public Complex()
            : this(0, 0)
        {
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return false;
            }
            else if (obj is Complex)
            {
                Complex other = (Complex)obj;
                if (Re == other.Re && Im == other.Im)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + Re.GetHashCode();
            hash = hash * 31 + Im.GetHashCode();
            return hash;
        }

        public override string ToString()
        {
            if (Im >= 0)
            {
                return $"{Re} + {Im}i";
            }
            else
            {
                return $"{Re} - {-Im}i";
            }
        }

        public static bool operator ==(Complex left, Complex right)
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
                return left.Equals(right);
            }
        }

        public static bool operator !=(Complex left, Complex right)
        {
            return !(left == right);
        }

        public static Complex operator +(Complex left, Complex right)
        {
            return new Complex(left.Re + right.Re, left.Im + right.Im);
        }

        public static Complex operator -(Complex left, Complex right)
        {
            return new Complex(left.Re - right.Re, left.Im - right.Im);
        }

        public static Complex operator *(Complex left, Complex right)
        {
            double re = left.Re * right.Re - left.Im * right.Im;
            double im = left.Re * right.Im + left.Im * right.Re;
            return new Complex(re, im);
        }
    }
}