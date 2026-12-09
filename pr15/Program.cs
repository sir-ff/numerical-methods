using System;
using System.Linq;

class Program
{
    static double[] Diagonal(double[] xs, double[] ys)
    {
        int n = xs.Length;
        double[] d = (double[])ys.Clone();
        for (int k = 0; k < n - 1; k++)
            for (int i = n - 1; i > k; i--)
                d[i] = (d[i] - d[i - 1]) / (xs[i] - xs[i - k - 1]);
        return d;
    }

    static double Newton(double[] xs, double[] d, double x)
    {
        double p = 0, w = 1;
        for (int k = 0; k < d.Length; k++)
        {
            p += d[k] * w;
            w *= (x - xs[k]);
        }
        return p;
    }
    
    static double[] AddPoint(double[] xs, double[] d, double xNew, double yNew)
    {
        double p = 0, w = 1;
        for (int k = 0; k < d.Length; k++)
        {
            p += d[k] * w;
            w *= (xNew - xs[k]);
        }
        double[] nd = new double[d.Length + 1];
        Array.Copy(d, nd, d.Length);
        nd[d.Length] = (yNew - p) / w;

        return nd;
    }

    static string FormatArray(double[] arr)
    {
        return string.Join("; ", arr.Select(v => v.ToString("F4")));
    }

    static void Main()
    {
        Console.WriteLine("ПЕРВЫЙ ПРОГОН");
        double[] xs1 = { 1, 3, 5 };
        double[] ys1 = { 2, 6, 4 };
        double[] d1 = Diagonal(xs1, ys1);

        Console.WriteLine($"Диагональ: {FormatArray(d1)}");
        Console.WriteLine($"P2 = {Newton(xs1, d1, 2):F4}, P4 = {Newton(xs1, d1, 4):F4}, P6 = {Newton(xs1, d1, 6):F4}");

        double[] diffs1 = xs1.Select((x, i) => Newton(xs1, d1, x) - ys1[i]).ToArray();
        Console.WriteLine($"Разности в узлах: {FormatArray(diffs1)}");

        Console.WriteLine("\nНаращивание точкой 6; 3");
        double[] d1New = AddPoint(xs1, d1, 6, 3);
        double[] xs1New = { 1, 3, 5, 6 };
        Console.WriteLine($"Новая диагональ: {FormatArray(d1New)}");
        Console.WriteLine($"P4 в старых узлах: {Newton(xs1New, d1New, 1):F4}; {Newton(xs1New, d1New, 3):F4}; {Newton(xs1New, d1New, 5):F4}");
        Console.WriteLine($"P42 = {Newton(xs1New, d1New, 2):F4}, P44 = {Newton(xs1New, d1New, 4):F4}, P46 = {Newton(xs1New, d1New, 6):F4}");

        Console.WriteLine("\nВТОРОЙ ПРОГОН");
        double[] xs2 = { 1, 2, 4 };
        double[] ys2 = { 3.5, 4.6, 6.7 };
        double[] d2 = Diagonal(xs2, ys2);
        Console.WriteLine($"Диагональ: {FormatArray(d2)}");
        Console.WriteLine($"P(3) = {Newton(xs2, d2, 3):F4}");

        Console.WriteLine("\nЧЕТВЁРТАЯ ТОЧКА 6; 9.8");
        double[] d2New = AddPoint(xs2, d2, 6, 9.8);
        double[] xs2New = { 1, 2, 4, 6 };
        Console.WriteLine($"Новая диагональ: {FormatArray(d2New)}");
        double[] testPoints = { 1.5, 3, 3.5, 5 };
        foreach (double pt in testPoints)
        {
            Console.WriteLine($"x = {pt:F1}: P3 = {Newton(xs2, d2, pt):F4} -> P4 = {Newton(xs2New, d2New, pt):F4}");
        }
        Console.WriteLine($"Проверка нового узла P4 = {Newton(xs2New, d2New, 6):F4}");

        Console.WriteLine("\nПОРЯДОК УЗЛОВ");
        double[] xsOrder = { 4, 1, 2 };
        double[] ysOrder = { 6.7, 3.5, 4.6 };
        double[] dOrder = Diagonal(xsOrder, ysOrder);
        Console.WriteLine($"Диагональ после перестановки: {FormatArray(dOrder)}");
        double[] diffsOrder = xsOrder.Select((x, i) => Newton(xsOrder, dOrder, x) - ysOrder[i]).ToArray();
        Console.WriteLine($"Проверка узлов: {FormatArray(diffsOrder)}");
        Console.WriteLine($"P3 = {Newton(xsOrder, dOrder, 3):F4}");

        Console.WriteLine("\nОХОТА");
        Func<double, double> f = x => 1.0 / (1.0 + x * x);
        int[] nodeCounts = { 3, 5, 7, 9, 11, 13, 15, 17, 19, 21 };

        foreach (int n in nodeCounts)
        {
            double[] xNodes = new double[n];
            double[] yNodes = new double[n];
            double step = 10.0 / (n - 1);
            for (int i = 0; i < n; i++)
            {
                xNodes[i] = -5.0 + i * step;
                yNodes[i] = f(xNodes[i]);
            }

            double[] diag = Diagonal(xNodes, yNodes);
            double maxErr = -1;
            double maxErrX = 0;

            for (double x = -5.0; x <= 5.0001; x += 0.05)
            {
                double err = Math.Abs(Newton(xNodes, diag, x) - f(x));
                if (err > maxErr)
                {
                    maxErr = err;
                    maxErrX = x;
                }
            }
            Console.WriteLine($"n = {n,2}: max |P(x) - f(x)| = {maxErr,10:F4} в точке x = {maxErrX,6:F2}");
        }
    }
}
