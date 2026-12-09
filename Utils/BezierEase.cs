/**
 * Adapted from https://github.com/gre/bezier-easing
 * BezierEasing - use bezier curve for transition easing function
 * by Gaëtan Renaudeau 2014 - 2015 – MIT License
 *
 * Algebraic solver by Dmitry Baranovskiy
 * http://dmitry.baranovskiy.com/bezier-easing.html
 * 
 * Adapted by Stefyfresh
 * Converted to C# from the original JS source
 */

using UnityEngine;

namespace UNANIMATED.Utils
{
    public class BezierEase(float x1, float y1, float x2, float y2)
    {
        private readonly float x1 = Mathf.Clamp01(x1);
        private readonly float y1 = y1;
        private readonly float x2 = Mathf.Clamp01(x2);
        private readonly float y2 = y2;


        public float Progress(float t)
        {
            if ((x1 == y1 && x2 == y2) || !(t > 0 && t < 1))
            {
                return Mathf.Clamp01(t);
            }

            float a = (3 * x1 - 3 * x2 + 1) / 2;
            float b = x2 - 2 * x1;
            float c = x1;

            float ay = 3 * y1 - 3 * y2 + 1;
            float by = 3 * (y2 - 2 * y1);
            float cy = 3 * y1;

            return Y(X2T(t, a, b, c), ay, by, cy);
        }


        public float DOTweenEase(float time, float duration, float overshootOrAmplitude, float period)
        {
            float t = time / duration;
            return Progress(t);
        }


        private float X2T(float x, float a, float b, float c)
        {
            float j = 1 / Mathf.Max(c, Mathf.Sqrt(x));
            float k = x * j;
            float l = k * j;
            float s = c * j;
            float q = b * l;
            float m = s * s + q;
            float h = -s * (s * s + 1.5f * q) - a * k * l;
            float D = h * h - m * m * m;
            float v;
            // m = 0: a single real root. Near D = 0 (double root), rounding can flip the
            // sign of D: the trigonometric form handles it, picking the largest root
            if (IsFalsy(m) || D > 1e-12 * h * h)
            {
                // one real root (Cardano), taking the cube root that does not cancel
                float U = -Mathf.Pow(h < 0 ? h - Mathf.Sqrt(D) : h + Mathf.Sqrt(D), 1f / 3f);
                // || 0: triple root, m = h = 0

                if (U == 0) v = 0;
                else v = IsFalsy(U + m / U) ? 0 : U + m / U;
            }
            else
            {
                // three real roots, take the largest
                float r = Mathf.Sqrt(m);
                v = 2 * r * Mathf.Cos(Mathf.Acos(Mathf.Max(-1, Mathf.Min(1, -h / (m * r)))) / 3);
            }
            return Mathf.Min(1, k / (v + s));
        }


        private float Y(float t, float ay, float by, float cy) => ((ay * t + by) * t + cy) * t;


        private bool IsFalsy(float x) => x == 0 || float.IsNaN(x) || float.IsInfinity(x);
    }
}