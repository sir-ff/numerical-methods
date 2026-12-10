using System;

class Program
{
    static double LeftRect(Func<double, double> f, double a, double b, int n)
    {
        double h = (b - a) / n;
        double s = 0;
        for (int i = 0; i < n; i++) s += f(a + i * h);
        return s * h;
    }

    static double MidRect(Func<double, double> f, double a, double b, int n)
    {
        double h = (b - a) / n;
        double s = 0;
        for (int i = 0; i < n; i++) s += f(a + (i + 0.5) * h);
        return s * h;
    }

    static double Trapezoid(Func<double, double> f, double a, double b, int n)
    {
        double h = (b - a) / n;
        double s = (f(a) + f(b)) / 2;
        for (int i = 1; i < n; i++) s += f(a + i * h);
        return s * h;
    }

    static double Simpson(Func<double, double> f, double a, double b, int n)
    {
        if (n % 2 != 0) throw new ArgumentException("n must be even");
        double h = (b - a) / n;
        double s = f(a) + f(b);
        for (int i = 1; i < n; i++) s += f(a + i * h) * (i % 2 == 0 ? 2 : 4);
        return s * h / 3;
    }

    static double Gauss2(Func<double, double> f, double a, double b, int m)
    {
        const double t = 0.5773502692;
        double h = (b - a) / m;
        double s = 0;
        for (int k = 0; k < m; k++)
        {
            double c = a + (k + 0.5) * h, half = h / 2;
            s += f(c - half * t) + f(c + half * t);
        }
        return s * h / 2;
    }

    static void Main()
    {
        int[] ns = { 10, 20, 40, 80 };
        Console.WriteLine("Сверка на ∫₀¹ x² dx (n = 10)");
        Func<double, double> f1 = x => x * x;
        double exact1 = 1.0 / 3.0;

        double l1 = LeftRect(f1, 0, 1, 10), errL1 = Math.Abs(l1 - exact1);
        double m1 = MidRect(f1, 0, 1, 10),  errM1 = Math.Abs(m1 - exact1);
        double t1 = Trapezoid(f1, 0, 1, 10), errT1 = Math.Abs(t1 - exact1);

        Console.WriteLine($"Левые:    {l1:F6} | ошибка: {errL1:E2}");
        Console.WriteLine($"Средние:  {m1:F6} | ошибка: {errM1:E2}");
        Console.WriteLine($"Трапеции: {t1:F6} | ошибка: {errT1:E2}");
        Console.WriteLine($"Отношение ошибок: {errT1 / errM1:F2}\n");

        Console.WriteLine("Главный расчёт sin(x) на [0; π]");
        Func<double, double> fSin = Math.Sin;
        double exactSin = 2.0;

        double prevErrMid = 0, prevErrTrap = 0;
        foreach (int n in ns)
        {
            double valM = MidRect(fSin, 0, Math.PI, n);
            double errM = Math.Abs(valM - exactSin);
            double ratioM = prevErrMid > 0 ? prevErrMid / errM : 0;

            double valT = Trapezoid(fSin, 0, Math.PI, n);
            double errT = Math.Abs(valT - exactSin);
            double ratioT = prevErrTrap > 0 ? prevErrTrap / errT : 0;

            Console.WriteLine($"n={n,2} | Средние: {valM:F8} ({errM:E2}, отн: {ratioM:F1}) | Трапеции: {valT:F8} ({errT:E2}, отн: {ratioT:F1})");
            prevErrMid = errM;
            prevErrTrap = errT;
        }
        Console.WriteLine();

        Console.WriteLine("Левые против трапеций");

        foreach (int n in new[] { 10, 20, 40 })
        {
            double l = LeftRect(fSin, 0, Math.PI, n);
            double t = Trapezoid(fSin, 0, Math.PI, n);
            Console.WriteLine($"sin, n={n,2}: Left = {l:F12}, Trap = {t:F12}");
        }
        double prevErrL = 0;
        foreach (int n in ns)
        {
            double errL = Math.Abs(LeftRect(f1, 0, 1, n) - exact1);
            double ratio = prevErrL > 0 ? prevErrL / errL : 0;
            Console.WriteLine($"x²,  n={n,2}: ошибка левых = {errL:E2} (падение в {ratio:F2} раз)");
            prevErrL = errL;
        }
        Console.WriteLine();

        Console.WriteLine("Цена точности (< 1e-6)");
        int nMid = FindMinN(n => Math.Abs(MidRect(fSin, 0, Math.PI, n) - exactSin) < 1e-6);
        int nTrap = FindMinN(n => Math.Abs(Trapezoid(fSin, 0, Math.PI, n) - exactSin) < 1e-6);

        int callsMid = nMid;
        int callsTrap = nTrap + 1;
        Console.WriteLine($"Средние:  n = {nMid}, вызовов = {callsMid}, значение = {MidRect(fSin, 0, Math.PI, nMid):F8}");
        Console.WriteLine($"Трапеции: n = {nTrap}, вызовов = {callsTrap}, значение = {Trapezoid(fSin, 0, Math.PI, nTrap):F8}");
        Console.WriteLine($"Трапеции дороже средних в {(double)callsTrap / callsMid:F2} раза.\n");

        Console.WriteLine("Симпсон на x³ (n=2) и на sin(x)");
        double simpCube = Simpson(x => x * x * x, 0, 1, 2);
        Console.WriteLine($"∫₀¹ x³ dx (n=2): {simpCube:F16} (ошибка: {Math.Abs(simpCube - 0.25):E2})");

        double prevErrS = 0;
        foreach (int n in ns)
        {
            double valS = Simpson(fSin, 0, Math.PI, n);
            double errS = Math.Abs(valS - exactSin);
            double ratio = prevErrS > 0 ? prevErrS / errS : 0;
            Console.WriteLine($"sin, n={n,2}: {valS:F8} | ошибка: {errS:E2} (отношение: {ratio:F1})");
            prevErrS = errS;
        }
        Console.WriteLine();

        Console.WriteLine("Гаусс-2 на sin(x)");
        double prevErrG = 0;
        foreach (int m in ns)
        {
            double valG = Gauss2(fSin, 0, Math.PI, m);
            double errG = Math.Abs(valG - exactSin);
            double ratio = prevErrG > 0 ? prevErrG / errG : 0;
            Console.WriteLine($"sin, m={m,2} (вызовов {2 * m,3}): {valG:F8} | ошибка: {errG:E2} (отношение: {ratio:F1})");
            prevErrG = errG;
        }
        Console.WriteLine();

        Console.WriteLine("Сквозная таблица ошибок (метод × n)");
        Console.WriteLine("Метод (цена при n=80) |   n = 10   |   n = 20   |   n = 40   |   n = 80");
        Console.WriteLine($"средние (80)          | {Math.Abs(MidRect(fSin, 0, Math.PI, 10) - 2):E2} | {Math.Abs(MidRect(fSin, 0, Math.PI, 20) - 2):E2} | {Math.Abs(MidRect(fSin, 0, Math.PI, 40) - 2):E2} | {Math.Abs(MidRect(fSin, 0, Math.PI, 80) - 2):E2}");
        Console.WriteLine($"трапеции (81)         | {Math.Abs(Trapezoid(fSin, 0, Math.PI, 10) - 2):E2} | {Math.Abs(Trapezoid(fSin, 0, Math.PI, 20) - 2):E2} | {Math.Abs(Trapezoid(fSin, 0, Math.PI, 40) - 2):E2} | {Math.Abs(Trapezoid(fSin, 0, Math.PI, 80) - 2):E2}");
        Console.WriteLine($"параболы (81)         | {Math.Abs(Simpson(fSin, 0, Math.PI, 10) - 2):E2} | {Math.Abs(Simpson(fSin, 0, Math.PI, 20) - 2):E2} | {Math.Abs(Simpson(fSin, 0, Math.PI, 40) - 2):E2} | {Math.Abs(Simpson(fSin, 0, Math.PI, 80) - 2):E2}");
        Console.WriteLine($"Гаусс-2 (160)         | {Math.Abs(Gauss2(fSin, 0, Math.PI, 10) - 2):E2} | {Math.Abs(Gauss2(fSin, 0, Math.PI, 20) - 2):E2} | {Math.Abs(Gauss2(fSin, 0, Math.PI, 40) - 2):E2} | {Math.Abs(Gauss2(fSin, 0, Math.PI, 80) - 2):E2}\n");

        int variant = 1;
        RunPersonalVariant(variant);

        Console.WriteLine("Контрольный заезд на изломе ∫₀¹ √x dx (m = 32)");

        Func<double, double> fSqrt = Math.Sqrt;
        double exactSqrt = 2.0 / 3.0;
        int mBreak = 32;

        double mBr = MidRect(fSqrt, 0, 1, mBreak);
        double tBr = Trapezoid(fSqrt, 0, 1, mBreak);
        double sBr = Simpson(fSqrt, 0, 1, mBreak);
        double gBr = Gauss2(fSqrt, 0, 1, mBreak);

        Console.WriteLine($"Средние  (32 вызова): {mBr:F8} | ошибка: {Math.Abs(mBr - exactSqrt):E2}");
        Console.WriteLine($"Трапеции (33 вызова): {tBr:F8} | ошибка: {Math.Abs(tBr - exactSqrt):E2}");
        Console.WriteLine($"Параболы (33 вызова): {sBr:F8} | ошибка: {Math.Abs(sBr - exactSqrt):E2}");
        Console.WriteLine($"Гаусс-2  (64 вызова): {gBr:F8} | ошибка: {Math.Abs(gBr - exactSqrt):E2}");
    }

    static int FindMinN(Func<int, bool> isAccurateEnough)
    {
        int high = 1;
        while (!isAccurateEnough(high)) high *= 2;
        int low = high / 2;
        for (int n = low + 1; n <= high; n++)
        {
            if (isAccurateEnough(n)) return n;
        }
        return high;
    }

    static void RunPersonalVariant(int variant)
    {
        Console.WriteLine($"Личный заезд (Вариант {variant})");
        Func<double, double> f;
        double a, b, exact;
        string title;

        switch (variant)
        {
            case 1: title = "∫₀¹ x·eˣ dx"; f = x => x * Math.Exp(x); a = 0; b = 1; exact = 1.0; break;
            case 2: title = "∫₀¹ ln(1+x) dx"; f = x => Math.Log(1 + x); a = 0; b = 1; exact = 2 * Math.Log(2) - 1; break;
            case 3: title = "∫₀² dx/(1+x)"; f = x => 1.0 / (1 + x); a = 0; b = 2; exact = Math.Log(3); break;
            case 4: title = "∫₁ᵉ ln(x) dx"; f = Math.Log; a = 1; b = Math.E; exact = 1.0; break;
            case 5: title = "∫₀¹ 4/(1+x²) dx"; f = x => 4.0 / (1 + x * x); a = 0; b = 1; exact = Math.PI; break;
            default: throw new ArgumentException("Вариант должен быть от 1 до 5");
        }

        // Цена около 20 вызовов: средние и Гаусс-2 на 10 кусках, трапеции и параболы на 20
        double resM = MidRect(f, a, b, 10);
        double resT = Trapezoid(f, a, b, 20);
        double resS = Simpson(f, a, b, 20);
        double resG = Gauss2(f, a, b, 10);

        Console.WriteLine($"Интеграл: {title}, точный ответ: {exact:F8}");
        Console.WriteLine($"Средние  (10 кусков, 10 вызовов): {resM:F8} | ошибка: {Math.Abs(resM - exact):E2}");
        Console.WriteLine($"Трапеции (20 кусков, 21 вызов):   {resT:F8} | ошибка: {Math.Abs(resT - exact):E2}");
        Console.WriteLine($"Параболы (20 кусков, 21 вызов):   {resS:F8} | ошибка: {Math.Abs(resS - exact):E2}");
        Console.WriteLine($"Гаусс-2  (10 кусков, 20 вызовов): {resG:F8} | ошибка: {Math.Abs(resG - exact):E2}\n");
    }
}
