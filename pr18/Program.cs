using System;

namespace QuadratureDuel
{
    class Counter
    {
        public int Count { get; private set; }
        private readonly Func<double, double> _f;

        public Counter(Func<double, double> f)
        {
            _f = f;
            Count = 0;
        }

        public double Eval(double x)
        {
            Count++;
            return _f(x);
        }

        public void Reset() => Count = 0;
    }

    class Program
    {
        static double MidRect(Func<double, double> f, double a, double b, int n)
        {
            double h = (b - a) / n, s = 0;
            for (int i = 0; i < n; i++) s += f(a + (i + 0.5) * h);
            return s * h;
        }

        static double Trapezoid(Func<double, double> f, double a, double b, int n)
        {
            double h = (b - a) / n, s = (f(a) + f(b)) / 2.0;
            for (int i = 1; i < n; i++) s += f(a + i * h);
            return s * h;
        }

        static double Simpson(Func<double, double> f, double a, double b, int m)
        {
            if (m % 2 != 0)
                throw new ArgumentException("Число разбиений m для метода Симпсона должно быть чётным.");

            double h = (b - a) / m, s = f(a) + f(b);
            for (int i = 1; i < m; i++) s += f(a + i * h) * (i % 2 == 0 ? 2.0 : 4.0);
            return s * h / 3.0;
        }

        static double Gauss2(double a, double b, Func<double, double> f)
        {
            double m = (a + b) / 2.0, t = (b - a) / 2.0;
            double node = 0.577350269189626;
            return t * (f(m - t * node) + f(m + t * node));
        }

        static double Gauss2Comp(Func<double, double> f, double a, double b, int m)
        {
            double h = (b - a) / m, s = 0;
            for (int k = 0; k < m; k++) s += Gauss2(a + k * h, a + (k + 1) * h, f);
            return s;
        }

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Проверка на x^2 по [0; 1] (точный ответ 1/3)");
            double exact1 = 1.0 / 3.0;
            var cntSq = new Counter(x => x * x);

            PrintResult("Средние (n=10)", MidRect(cntSq.Eval, 0, 1, 10), exact1, cntSq);
            PrintResult("Трапеции (n=10)", Trapezoid(cntSq.Eval, 0, 1, 10), exact1, cntSq);
            PrintResult("Параболы (m=10)", Simpson(cntSq.Eval, 0, 1, 10), exact1, cntSq);
            PrintResult("Гаусс-2 сост. (m=10)", Gauss2Comp(cntSq.Eval, 0, 1, 10), exact1, cntSq);
            PrintResult("Гаусс-2 (1 отрезок)", Gauss2(0, 1, cntSq.Eval), exact1, cntSq);

            Console.WriteLine("\nПеренос на [0; 2] для e^x (точный ответ e^2 - 1)");
            double exact2 = Math.Exp(2) - 1.0;
            var cntExp = new Counter(Math.Exp);

            double g2Exp = Gauss2(0, 2, cntExp.Eval);
            double errG2Exp = Math.Abs(g2Exp - exact2);
            PrintResult("Гаусс-2 (1 отрезок)", g2Exp, exact2, cntExp);

            double trapExp = Trapezoid(cntExp.Eval, 0, 2, 2);
            double errTrapExp = Math.Abs(trapExp - exact2);
            PrintResult("Трапеции (n=2)", trapExp, exact2, cntExp);

            double simpExp = Simpson(cntExp.Eval, 0, 2, 2);
            PrintResult("Параболы (m=2)", simpExp, exact2, cntExp);

            Console.WriteLine($"Отношение ошибок (Трапеции / Гаусс-2): {errTrapExp / errG2Exp:F1} раз");

            Console.WriteLine("\nСоставной Гаусс-2 на sin(x) по [0; π]");
            Console.WriteLine("  m |    Ответ    |   Ошибка   | Вызовов | Падение ошибки");
            double exact3 = 2.0;
            var cntSin = new Counter(Math.Sin);
            double prevErr = 0;

            int[] mValues = { 1, 2, 4, 8, 16 };
            foreach (int m in mValues)
            {
                cntSin.Reset();
                double ans = Gauss2Comp(cntSin.Eval, 0, Math.PI, m);
                double err = Math.Abs(ans - exact3);
                string drop = prevErr == 0 ? "   —   " : $"{prevErr / err,6:F1}x";
                Console.WriteLine($"{m,3} | {ans:F8} | {err:E2} | {cntSin.Count,7} | {drop}");
                prevErr = err;
            }

            Console.WriteLine("\nДуэль на sin(x) при цене ~20 вызовов");
            PrintResult("Средние (n=20)", MidRect(cntSin.Eval, 0, Math.PI, 20), exact3, cntSin);
            PrintResult("Трапеции (n=20)", Trapezoid(cntSin.Eval, 0, Math.PI, 20), exact3, cntSin);
            PrintResult("Параболы (m=20)", Simpson(cntSin.Eval, 0, Math.PI, 20), exact3, cntSin);
            PrintResult("Гаусс-2 (m=10)", Gauss2Comp(cntSin.Eval, 0, Math.PI, 10), exact3, cntSin);

            Console.WriteLine("\nНегладкая функция √x по [0; 1] (m=32)");
            double exact5 = 2.0 / 3.0;
            var cntSqrt = new Counter(Math.Sqrt);

            PrintResult("Средние (n=32)", MidRect(cntSqrt.Eval, 0, 1, 32), exact5, cntSqrt);
            double trapSqrt32 = Trapezoid(cntSqrt.Eval, 0, 1, 32);
            PrintResult("Трапеции (n=32)", trapSqrt32, exact5, cntSqrt);
            PrintResult("Параболы (m=32)", Simpson(cntSqrt.Eval, 0, 1, 32), exact5, cntSqrt);
            double g2Sqrt32 = Gauss2Comp(cntSqrt.Eval, 0, 1, 32);
            PrintResult("Гаусс-2 (m=32)", g2Sqrt32, exact5, cntSqrt);

            double ratioSqrt = Math.Abs(trapSqrt32 - exact5) / Math.Abs(g2Sqrt32 - exact5);
            Console.WriteLine($"Отрыв Гаусса-2 от трапеций на √x (m=32): в {ratioSqrt:F0} раз");

            Console.WriteLine("\nОценка ошибки без точного ответа: |S(64) - S(32)|");
            double g2Sqrt64 = Gauss2Comp(Math.Sqrt, 0, 1, 64);
            Console.WriteLine($"√x:   S(32)={g2Sqrt32:F8}, S(64)={g2Sqrt64:F8}, |S(64)-S(32)|={Math.Abs(g2Sqrt64 - g2Sqrt32):E2} (ист. ошибка: {Math.Abs(g2Sqrt32 - exact5):E2})");

            double g2Sin32 = Gauss2Comp(Math.Sin, 0, Math.PI, 32);
            double g2Sin64 = Gauss2Comp(Math.Sin, 0, Math.PI, 64);
            Console.WriteLine($"sin:  S(32)={g2Sin32:F8}, S(64)={g2Sin64:F8}, |S(64)-S(32)|={Math.Abs(g2Sin64 - g2Sin32):E2} (ист. ошибка: {Math.Abs(g2Sin32 - exact3):E2})");

        }

        static void PrintResult(string name, double result, double exact, Counter counter)
        {
            double error = Math.Abs(result - exact);
            Console.WriteLine($"{name,-22} | Ответ: {result:F8} | Ошибка: {error:E2} | Вызовов: {counter.Count}");
            counter.Reset();
        }
    }
}
