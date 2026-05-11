using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba9_with6laba
{
    internal class QuadraticEquation
    {
        private double _a;
        private double _b;
        private double _c;

        public QuadraticEquation(double _a, double _b, double _c)
        {
            this._a = _a;
            this._b = _b;
            this._c = _c;
        }
        public QuadraticEquation(QuadraticEquation eq)
        {
            this._a = eq._a;
            this._b = eq._b;
            this._c = eq._c;
        }
        public double A
        {
            get
            {
                return _a;
            }
            set
            {
                _a = value;
            }
        }
        public double B
        {
            get
            {
                return _b;
            }
            set
            {
                _b = value;
            }
        }
        public double C
        {
            get
            {
                return _c;
            }
            set
            {
                _c = value;
            }
        }
        
        public double GetDiscriminant()
        {
            return _b * _b - 4 * _a * _c;
        }
        public double[] GetRoots()
        {
            if (_a == 0)
            {
                if (_b == 0)
                {
                    return new double[0];
                }
                else
                {
                    double root = -_c / _b;
                    return new double[] { root };
                }
            }

            double discriminant = GetDiscriminant();
            if (discriminant < 0)
            {
                return new double[0];
            }
            else if (discriminant == 0)
            {
                double root = -_b / (2 * _a);
                return new double[] { root };
            }
            else
            {
                double sqrtD = Math.Sqrt(discriminant);
                double root1 = (-_b - sqrtD) / (2 * _a);
                double root2 = (-_b + sqrtD) / (2 * _a);

                return new double[] { root1, root2 };
            }
        }
        public static void PrintRoots(QuadraticEquation eq)
        {
            double[] roots = eq.GetRoots();

            Console.WriteLine("Уравнение: {0}", eq);
            Console.WriteLine("Дискриминант: D = {0}",
                eq.GetDiscriminant());

            if (roots.Length == 0)
            {
                Console.WriteLine("Корней нет D < 0");
            }
            else if (roots.Length == 1)
            {
                Console.WriteLine("Один корень: x = {0}",
                    roots[0]);
            }
            else
            {
                Console.WriteLine("Два корня: x = {0}, x = {1}",
                    roots[0], roots[1]);
            }
            Console.WriteLine();
        }
        
        public static QuadraticEquation operator ++(QuadraticEquation eq)
        {
            eq._a += 1;
            eq._b += 1;
            eq._c += 1;
            return eq;
        }
        public static QuadraticEquation operator --(QuadraticEquation eq)
        {
            eq._a -= 1;
            eq._b -= 1;
            eq._c -= 1;
            return eq;
        }

        public static implicit operator double(QuadraticEquation eq)
        {
            return eq.GetDiscriminant();
        }
        public static explicit operator bool(QuadraticEquation eq)
        {
            double[] roots = eq.GetRoots();
            if (roots.Length > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool operator ==(QuadraticEquation eq1, QuadraticEquation eq2)
        {
            if (ReferenceEquals(eq1, null) && ReferenceEquals(eq2, null))
            {
                return true;
            }
            if (ReferenceEquals(eq1, null) || ReferenceEquals(eq2, null))
            {
                return false;
            }
            return eq1._a == eq2._a && eq1._b == eq2._b && eq1._c == eq2._c;
        }
        public static bool operator !=(QuadraticEquation eq1, QuadraticEquation eq2)
        {
            return !(eq1 == eq2);
        }

        public override string ToString()
        {
            return "\n" + _a + "x^2 + " + _b + "x + " + _c + " = 0 ";
        }
    }
}
