using System;

    double LeftRect(Func<double, double> f, double a, double b, int n)
    {
        double h = (b - a) / n, s = 0;
        for (int i = 0; i < n; i++) s += f(a + i * h);
        return h * s;
    }

    double RightRect(Func<double, double> f, double a, double b, int n)
    {
        double h = (b - a) / n, s = 0;
        for (int i = 1; i <= n; i++) s += f(a + i * h);
        return h * s;
    }

    double MidRect(Func<double, double> f, double a, double b, int n)
    {
        double h = (b - a) / n, s = 0;
        for (int i = 0; i < n; i++) s += f(a + (i + 0.5) * h);
        return h * s;
    }

    double Trapeze(Func<double, double> f, double a, double b, int n)
    {
        double h = (b - a) / n, s = f(a) + f(b);
        for (int i = 1; i < n; i++) s += 2 * f(a + i * h);
        return h * s / 2;
    }

    double Simpson(Func<double, double> f, double a, double b, int n)
    {
        if (n % 2 != 0)
            throw new ArgumentException("Число разбиений n для метода Симпсона должно быть чётным.");

        double h = (b - a) / n, s = f(a) + f(b);
        for (int i = 1; i < n; i++) s += f(a + i * h) * (i % 2 == 0 ? 2 : 4);
        return h * s / 3;
    }

    Console.WriteLine("=== Проверка на полиноме: int_0^1 x^3 dx = 0.25 (n = 2) ===");
    Func<double, double> fCube = x => x * x * x;
    double exactCube = 0.25;

    double midCube = MidRect(fCube, 0, 1, 2);
    double trapCube = Trapeze(fCube, 0, 1, 2);
    double simpCube = Simpson(fCube, 0, 1, 2);

    Console.WriteLine($"Средние  {midCube:F6}  ошибка {Math.Abs(midCube - exactCube):F6}");
    Console.WriteLine($"Трапеции {trapCube:F6}  ошибка {Math.Abs(trapCube - exactCube):F6}");
    Console.WriteLine($"Симпсон  {simpCube:F9}  ошибка {Math.Abs(simpCube - exactCube):E2}");
    Console.WriteLine($"Симпсон точен (|S - 0.25| < 1e-12): {Math.Abs(simpCube - exactCube) < 1e-12}");
    Console.WriteLine();

    Func<double, double> fGauss = x => Math.Exp(-x * x);
    double exactGauss = 0.746824132812427;

    Console.WriteLine("Сходимость при удвоении сетки");
    Console.WriteLine("  n |   Трапеции   | Ошибка (Т) |   Симпсон    | Ошибка (С) | Падение (Т / С)");
    Console.WriteLine("----+--------------+------------+--------------+------------+----------------");

    double prevEt = 0, prevEs = 0;
    int[] gridSizes = { 10, 20, 40, 80, 160 };

    foreach (int n in gridSizes)
    {
        double tVal = Trapeze(fGauss, 0, 1, n);
        double sVal = Simpson(fGauss, 0, 1, n);
        double et = Math.Abs(tVal - exactGauss);
        double es = Math.Abs(sVal - exactGauss);

        string drop = n == 10 ? "-" : $"{prevEt / et:F1} / {prevEs / es:F1}";
        Console.WriteLine($"{n,3} | {tVal:F9}  | {et:E2}   | {sVal:F9}  | {es:E2}   | {drop}");

        prevEt = et;
        prevEs = es;
    }
    Console.WriteLine();

    Console.WriteLine("Точность под заказ");
    double eps = 1e-6;

    int nTrap = 2;
    while (Math.Abs(Trapeze(fGauss, 0, 1, nTrap) - exactGauss) >= eps)
    {
        nTrap++;
    }

    int nSimp = 2;
    while (Math.Abs(Simpson(fGauss, 0, 1, nSimp) - exactGauss) >= eps)
    {
        nSimp += 2;
    }

    Console.WriteLine($"Трапеции: min n = {nTrap}, I = {Trapeze(fGauss, 0, 1, nTrap):F9}");
    Console.WriteLine($"Симпсон:  min n = {nSimp},  I = {Simpson(fGauss, 0, 1, nSimp):F9}");
