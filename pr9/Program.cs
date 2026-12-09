using System;
using System.Globalization;

namespace PracticalWork9
{
    class Program
    {
        static void Main(string[] args)
        {
            
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            RunPart1And2();
            Console.WriteLine(new string('', 65));
            RunPart3();
        }
        
        static int PieceIndex(double[] xs, double x)
        {
            int i = 0;
            while (i < xs.Length - 2 && x > xs[i + 1]) i++;
            return i;
        }

        static double LinearSpline(double[] xs, double[] ys, double x)
        {
            int i = PieceIndex(xs, x);
            double k = (ys[i + 1] - ys[i]) / (xs[i + 1] - xs[i]);
            return ys[i] + k * (x - xs[i]);
        }

        static double[] Gauss(double[] a, double[] r)
        {
            int n = r.Length;
            double[,] m = new double[n, n + 1];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++) m[i, j] = a[i * n + j];
                m[i, n] = r[i];
            }

            for (int k = 0; k < n; k++)
            {
                int maxRow = k;
                for (int i = k + 1; i < n; i++)
                    if (Math.Abs(m[i, k]) > Math.Abs(m[maxRow, k])) maxRow = i;

                for (int j = k; j <= n; j++)
                {
                    double tmp = m[k, j];
                    m[k, j] = m[maxRow, j];
                    m[maxRow, j] = tmp;
                }

                for (int i = k + 1; i < n; i++)
                {
                    double factor = m[i, k] / m[k, k];
                    for (int j = k; j <= n; j++) m[i, j] -= factor * m[k, j];
                }
            }

            double[] x = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                double sum = 0;
                for (int j = i + 1; j < n; j++) sum += m[i, j] * x[j];
                x[i] = (m[i, n] - sum) / m[i, i];
            }
            return x;
        }

        static double[] SolveM(double[] xs, double[] ys)
        {
            int n = xs.Length - 1;
            double[] h = new double[n];
            for (int i = 0; i < n; i++) h[i] = xs[i + 1] - xs[i];

            int m = n - 1;
            double[] a = new double[m * m];
            double[] r = new double[m];

            for (int i = 0; i < m; i++)
            {
                if (i > 0) a[i * m + i - 1] = h[i];
                a[i * m + i] = 2 * (h[i] + h[i + 1]);
                if (i < m - 1) a[i * m + i + 1] = h[i + 1];

                r[i] = 6 * ((ys[i + 2] - ys[i + 1]) / h[i + 1] - (ys[i + 1] - ys[i]) / h[i]);
            }

            double[] mi = Gauss(a, r);
            double[] M = new double[n + 1];
            M[0] = 0;
            M[n] = 0;
            for (int i = 0; i < m; i++) M[i + 1] = mi[i];
            return M;
        }

        static void GetCubicCoeffs(double[] xs, double[] ys, double[] M, out double[] b, out double[] c, out double[] d)
        {
            int n = xs.Length - 1;
            b = new double[n];
            c = new double[n];
            d = new double[n];

            for (int i = 0; i < n; i++)
            {
                double h = xs[i + 1] - xs[i];
                b[i] = (ys[i + 1] - ys[i]) / h - h * (2 * M[i] + M[i + 1]) / 6.0;
                c[i] = M[i] / 2.0;
                d[i] = (M[i + 1] - M[i]) / (6.0 * h);
            }
        }

        static double CubicValue(double[] xs, double[] ys, double[] M, double x)
        {
            GetCubicCoeffs(xs, ys, M, out double[] b, out double[] c, out double[] d);
            int j = PieceIndex(xs, x);
            double t = x - xs[j];
            return ys[j] + b[j] * t + c[j] * t * t + d[j] * t * t * t;
        }

        static double[] DividedDifferences(double[] xs, double[] ys)
        {
            int n = xs.Length;
            double[] coef = (double[])ys.Clone();
            for (int j = 1; j < n; j++)
            {
                for (int i = n - 1; i >= j; i--)
                {
                    coef[i] = (coef[i] - coef[i - 1]) / (xs[i] - xs[i - j]);
                }
            }
            return coef;
        }

        static double NewtonValue(double[] xs, double[] coef, double x)
        {
            int n = coef.Length;
            double res = coef[n - 1];
            for (int i = n - 2; i >= 0; i--)
            {
                res = res * (x - xs[i]) + coef[i];
            }
            return res;
        }

        static void RunPart1And2()
        {
            Console.WriteLine("СКВОЗНОЙ ПРИМЕР\n");
            double[] xs = { 1.0, 3.0, 5.0 };
            double[] ys = { 2.0, 6.0, 4.0 };

            Console.WriteLine("Линейный сплайн");
            for (int i = 0; i < xs.Length - 1; i++)
            {
                double k = (ys[i + 1] - ys[i]) / (xs[i + 1] - xs[i]);
                Console.WriteLine($"Кусок [{xs[i]}; {xs[i + 1]}]: наклон k = {k}, формула s(x) = {ys[i]} + ({k})*(x - {xs[i]})");
            }
            Console.WriteLine($"В узлах: s(1) = {LinearSpline(xs, ys, 1)}, s(3) = {LinearSpline(xs, ys, 3)}, s(5) = {LinearSpline(xs, ys, 5)}");
            Console.WriteLine($"За краем таблицы (предупреждение: экстраполяция): LinearSpline(7) = {LinearSpline(xs, ys, 7)}\n");

            Console.WriteLine("Кубический сплайн");
            double[] M = SolveM(xs, ys);
            Console.WriteLine($"Массив M: [{string.Join(", ", M)}]");
            GetCubicCoeffs(xs, ys, M, out double[] b, out double[] c, out double[] d);
            for (int i = 0; i < xs.Length - 1; i++)
            {
                Console.WriteLine($"S{i}(x) на [{xs[i]}; {xs[i + 1]}]: {ys[i]} + ({b[i]})*t + ({c[i]})*t^2 + ({d[i]})*t^3");
            }
            Console.WriteLine($"В узлах: S(1) = {CubicValue(xs, ys, M, 1)}, S(3) = {CubicValue(xs, ys, M, 3)}, S(5) = {CubicValue(xs, ys, M, 5)}\n");

            double tLeft = 3.0 - xs[0];
            double valLeft = ys[0] + b[0] * tLeft + c[0] * tLeft * tLeft + d[0] * tLeft * tLeft * tLeft;
            double slopeLeft = b[0] + 2 * c[0] * tLeft + 3 * d[0] * tLeft * tLeft;
            double curvLeft = 2 * c[0] + 6 * d[0] * tLeft;

            double tRight = 3.0 - xs[1];
            double valRight = ys[1];
            double slopeRight = b[1];
            double curvRight = 2 * c[1];

            Console.WriteLine("Проверка склейки в узле x = 3");
            Console.WriteLine($"Кубический слева:  значение = {valLeft}, наклон = {slopeLeft}, кривизна = {curvLeft}");
            Console.WriteLine($"Кубический справа: значение = {valRight}, наклон = {slopeRight}, кривизна = {curvRight}");
            double k0 = (ys[1] - ys[0]) / (xs[1] - xs[0]);
            double k1 = (ys[2] - ys[1]) / (xs[2] - xs[1]);
            Console.WriteLine($"Ломаная: наклон слева = {k0}, наклон справа = {k1} (стык с изломом)\n");

            double[] newtonCoef = DividedDifferences(xs, ys);
            Console.WriteLine("Сетка 1.0 - 7.0 (шаг 0.5):");
            Console.WriteLine("  x  | Ломаная | Кубический | Ньютон (ПР8) | Ньютон - Ломаная");
            Console.WriteLine(new string('-', 65));
            for (double x = 1.0; x <= 7.001; x += 0.5)
            {
                double lin = LinearSpline(xs, ys, x);
                double cub = CubicValue(xs, ys, M, x);
                double newt = NewtonValue(xs, newtonCoef, x);
                string note = x > 5.0 ? " (за краем)" : "";
                Console.WriteLine($"{x,4:F1} | {lin,7:F4} | {cub,10:F4} | {newt,12:F4} | {newt - lin,16:F4}{note}");
            }
            Console.WriteLine();
        }

        static void RunPart3()
        {
            Console.WriteLine("ОХОТА ЗА КРАЕМ ТАБЛИЦЫ\n");
            double[] xs = { 0.0, 0.5, 1.0 };
            double[] ys = new double[xs.Length];
            for (int i = 0; i < xs.Length; i++) ys[i] = Math.Sin(xs[i]);

            Console.WriteLine($"Узлы: [{string.Join(", ", xs)}]");
            Console.WriteLine($"Значения sin(x): [{ys[0]:F6}, {ys[1]:F6}, {ys[2]:F6}]");

            double k0 = (ys[1] - ys[0]) / (xs[1] - xs[0]);
            double k1 = (ys[2] - ys[1]) / (xs[2] - xs[1]);
            double[] coef = DividedDifferences(xs, ys);
            double[] M = SolveM(xs, ys);

            Console.WriteLine($"Наклоны ломаной: k0 = {k0:F6}, k1 = {k1:F6}");
            Console.WriteLine($"Разделенная разность Ньютона f[x0,x1,x2] = {coef[2]:F6}");
            Console.WriteLine($"Кубический сплайн: M1 = {M[1]:F6}\n");
            
            Console.WriteLine("Ошибки прогноза за краем (сетка 1.0 - 5.0, шаг 0.5):");
            Console.WriteLine("  x  |  sin(x) | |Лом. - sin| | |Куб. - sin| | |Ньют. - sin|");
            Console.WriteLine(new string('-', 62));

            double maxErrLin = 0, xMaxLin = 0;
            double maxErrCub = 0, xMaxCub = 0;
            double maxErrNewt = 0, xMaxNewt = 0;

            for (double x = 1.0; x <= 5.001; x += 0.5)
            {
                double exact = Math.Sin(x);
                double errLin = Math.Abs(LinearSpline(xs, ys, x) - exact);
                double errCub = Math.Abs(CubicValue(xs, ys, M, x) - exact);
                double errNewt = Math.Abs(NewtonValue(xs, coef, x) - exact);

                if (errLin > maxErrLin) { maxErrLin = errLin; xMaxLin = x; }
                if (errCub > maxErrCub) { maxErrCub = errCub; xMaxCub = x; }
                if (errNewt > maxErrNewt) { maxErrNewt = errNewt; xMaxNewt = x; }

                Console.WriteLine($"{x,4:F1} | {exact,7:F4} | {errLin,12:F4} | {errCub,12:F4} | {errNewt,13:F4}");
            }

            Console.WriteLine("\nИтоги охоты");
            Console.WriteLine($"Ломаная:    макс. ошибка = {maxErrLin:F4} в точке x = {xMaxLin:F1}");
            Console.WriteLine($"Кубический: макс. ошибка = {maxErrCub:F4} в точке x = {xMaxCub:F1}");
            Console.WriteLine($"Ньютон:     макс. ошибка = {maxErrNewt:F4} в точке x = {xMaxNewt:F1}");
            Console.WriteLine($"РЕКОРД: Метод Ньютона (макс. ошибка {maxErrNewt:F4} в точке x = {xMaxNewt:F1})\n");

            Console.WriteLine("Добавление четвёртого узла x = 1.5");
            double[] xs4 = { 0.0, 0.5, 1.0, 1.5 };
            double[] ys4 = new double[xs4.Length];
            for (int i = 0; i < xs4.Length; i++) ys4[i] = Math.Sin(xs4[i]);

            double kNew = (ys4[3] - ys4[2]) / (xs4[3] - xs4[2]);
            double[] coef4 = DividedDifferences(xs4, ys4);
            Console.WriteLine($"Новый узел: sin(1.5) = {ys4[3]:F6}, наклон нового куска на [1.0; 1.5] = {kNew:F6}\n");

            Console.WriteLine("Замер на участке 1.0 - 1.5 с шагом 0.1 (теперь внутри таблицы):");
            Console.WriteLine("  x  | Ломаная (3 узла -> 4 узла) | Ньютон (3 узла -> 4 узла)");
            Console.WriteLine(new string('-', 62));

            double maxLin4 = 0, maxNewt4 = 0;
            for (double x = 1.0; x <= 1.501; x += 0.1)
            {
                double exact = Math.Sin(x);
                double errLin3 = Math.Abs(LinearSpline(xs, ys, x) - exact);
                double errLin4 = Math.Abs(LinearSpline(xs4, ys4, x) - exact);
                double errNewt3 = Math.Abs(NewtonValue(xs, coef, x) - exact);
                double errNewt4 = Math.Abs(NewtonValue(xs4, coef4, x) - exact);

                if (errLin4 > maxLin4) maxLin4 = errLin4;
                if (errNewt4 > maxNewt4) maxNewt4 = errNewt4;

                Console.WriteLine($"{x,4:F1} |      {errLin3:F4}  ->  {errLin4:F4}     |     {errNewt3:F4}  ->  {errNewt4:F4}");
            }
            Console.WriteLine($"\nМакс. ошибка на [1.0; 1.5] после добавления узла: Ломаная = {maxLin4:F4}, Ньютон = {maxNewt4:F4}");
        }
    }
}