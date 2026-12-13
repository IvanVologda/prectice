namespace newton;

internal class Program
{
    static void Main(string[] args)
    {
        List<double> X = [0, 1, 2, 3];
        List<double> Y = [2, 8, 10, 8];
        List<double> A = CalculationCoeffs(X, Y);
        double xToFind = 1.5;
        double result = NewtonInterpolate(X, A, xToFind);
        Console.WriteLine($"Результат интерполяции: {result}");

        double start = 1;
        double end = 2;
        int iter = 3;
        double pdk = MethodBisection(start, end, iter, X, A);
        Console.WriteLine($"Момент достижения ПДК: {pdk}");

        double a = 0;
        double b = 3;
        int n1 = 3;
        int n2 = 6;
        double I1 = MethodTrapezoid(a, b, n1, X, A);
        Console.WriteLine($"Количество загрязнений: {I1}");
        double I2 = MethodTrapezoid(a, b, n2, X, A);
        Console.WriteLine($"Количество загрязнений: {I2}");
        double error = RuleRunge(I1, I2);
        Console.WriteLine($"Погрешность: {error}");
    }

    static List<double> CalculationCoeffs(List<double> X, List<double> Y)
    {
        List<double> divDiff = new List<double>(Y);
        List<double> a = new List<double>();

        int n = X.Count;

        a.Add(Y[0]);

        Console.WriteLine($"Коэффициент а0: {a[0]}");

        for (int k = 1; k <= n - 1; k++)
        {
            for (int i = 0; i < n - k; i++)
            {
                divDiff[i] = (divDiff[i + 1] - divDiff[i]) / (X[i + k] - X[i]);
            }

            a.Add(divDiff[0]);
            Console.WriteLine($"Коэффициент а{k}: {a[k]}");
            divDiff.RemoveAt(divDiff.Count - 1);
        }

        return a;
    }

    static double NewtonInterpolate(List<double> X, List<double> a, double xToFind)
    {
        double result = 0;
        int n = X.Count;
        double multiplier = 1;

        for (int i = 0; i < n; i++)
        {
            result += a[i] * multiplier;
            multiplier *= (xToFind - X[i]);
        }

        return result;
    }

    static double MethodBisection(double start, double end, int iter, List<double> X, List<double> a)
    {
        double middle = 0;
        double error = 0;

        for (int i = 0; i < iter; i++)
        {
            middle = (end + start) / 2;
            error = Math.Abs((end - start) / 2);
            Console.WriteLine($"Итерация №{i + 1}. Погрешность: {error}");

            if ((NewtonInterpolate(X, a, middle) - 9) * (NewtonInterpolate(X, a, start) - 9) < 0)
            {
                end = middle;
            }
            else if ((NewtonInterpolate(X, a, middle) - 9) * (NewtonInterpolate(X, a, end) - 9) < 0)
            {
                start = middle;
            }
        }

        return NewtonInterpolate(X, a, middle) - 9;
    }

    static double MethodTrapezoid(double a, double b, int n, List<double> X, List<double> A)
    {
        double h = (b - a) / n;
        Console.WriteLine($"Число разбиений = {n}");
        double result = NewtonInterpolate(X, A, a) + NewtonInterpolate(X, A, b);

        for (double i = a + h; i < b; i += h)
        {
            result += 2 * NewtonInterpolate(X, A, i);
        }

        return result * (h / 2);
    }

    static double RuleRunge(double I1, double I2)
    {
        int orderOfAccuracy = 2;
        double error = Math.Abs(I2 - I1)/(Math.Pow(2, orderOfAccuracy) - 1);
        return error;
    }
}
