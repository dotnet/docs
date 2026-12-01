using System.Globalization;
using System.Numerics;

namespace FloatingPointSnippets;

public static class Examples
{
    public static void Representation()
    {
        // <Representation>
        double sum = 0.1 + 0.2;
        Console.WriteLine(sum == 0.3);                    // False
        Console.WriteLine(sum);                           // 0.30000000000000004
        Console.WriteLine(0.1m + 0.2m == 0.3m);           // True

        Console.WriteLine((BigInteger)1e22);              // 10000000000000000000000
        Console.WriteLine((BigInteger)1e23);              // 99999999999999991611392
        Console.WriteLine(9007199254740993.0 == 9007199254740992.0); // True
        // </Representation>
    }

    public static void SpecialValues()
    {
        // <SpecialValues>
        double nan = double.NaN;
        double negativeZero = -0.0;

        Console.WriteLine(nan == double.NaN);             // False
        Console.WriteLine(double.IsNaN(nan));             // True
        Console.WriteLine(negativeZero == 0.0);           // True
        Console.WriteLine(double.IsNegative(negativeZero)); // True
        Console.WriteLine(1.0 / negativeZero);            // -Infinity
        Console.WriteLine(double.IsSubnormal(double.Epsilon)); // True
        // </SpecialValues>
    }

    public static void Comparisons()
    {
        // <Comparisons>
        double nan = double.NaN;
        Console.WriteLine(nan.Equals(double.NaN));        // True
        Console.WriteLine(nan.CompareTo(double.NegativeInfinity)); // -1

        Console.WriteLine(-0.0 == 0.0);                   // True
        Console.WriteLine((-0.0).CompareTo(0.0));         // 0

        var totalOrder = new TotalOrderIeee754Comparer<double>();
        Console.WriteLine(totalOrder.Compare(-0.0, 0.0)); // -1

        double[] values = [1.0, 0.0, -0.0, -1.0];
        Array.Sort(values, totalOrder);
        Console.WriteLine(string.Join(", ", values));     // -1, -0, 0, 1

        Console.WriteLine(BitConverter.DoubleToInt64Bits(-0.0) == BitConverter.DoubleToInt64Bits(0.0)); // False
        // </Comparisons>
    }

    public static void MinMax()
    {
        // <MinMax>
        Console.WriteLine(double.Max(1.0, double.NaN));        // NaN
        Console.WriteLine(double.MaxNumber(1.0, double.NaN));  // 1
        Console.WriteLine(double.Max(-0.0, 0.0));              // 0
        Console.WriteLine(double.Min(-0.0, 0.0));              // -0
        Console.WriteLine(double.MaxMagnitude(-3.0, 2.0));     // -3
        // </MinMax>
    }

    // <FusedMultiplyAdd>
    public static void FusedMultiplyAdd(double a, double b, double c)
    {
        Console.WriteLine(a * b + c);                          // 0
        Console.WriteLine(double.FusedMultiplyAdd(a, b, c));   // 5.551115123125783E-17
    }
    // </FusedMultiplyAdd>

    public static void DoubleRounding()
    {
        // <DoubleRounding>
        double value = 1.0 + double.ScaleB(1.0, -11) + double.ScaleB(1.0, -40);

        Half direct = (Half)value;
        Half throughFloat = (Half)(float)value;

        Console.WriteLine(direct);                             // 1.001
        Console.WriteLine(throughFloat);                       // 1
        // </DoubleRounding>
    }

    // <IntegerConversions>
    public static void IntegerConversions(double[] values)
    {
        foreach (double value in values)
        {
            Console.WriteLine($"{value}: (int) {(int)value}, (byte) {(byte)value}, Convert.ToInt32 {TryConvert(value)}");
        }

        static string TryConvert(double value)
        {
            try
            {
                return Convert.ToInt32(value).ToString(CultureInfo.InvariantCulture);
            }
            catch (OverflowException)
            {
                return "OverflowException";
            }
        }
    }
    // NaN: (int) 0, (byte) 0, Convert.ToInt32 OverflowException
    // 10000000000: (int) 2147483647, (byte) 255, Convert.ToInt32 OverflowException
    // 300.7: (int) 300, (byte) 255, Convert.ToInt32 301
    // 2.5: (int) 2, (byte) 2, Convert.ToInt32 2
    // </IntegerConversions>

    public static void Tolerances()
    {
        // <Tolerances>
        double machineEpsilon = double.BitIncrement(1.0) - 1.0;
        Console.WriteLine(double.Epsilon);                     // 5E-324
        Console.WriteLine(machineEpsilon);                     // 2.220446049250313E-16

        double nearZero = double.Sin(double.Pi);
        Console.WriteLine(nearZero);                           // 1.2246467991473532E-16
        Console.WriteLine(AreClose(0.0, nearZero, relativeTolerance: 1e-12, absoluteTolerance: 0.0));   // False
        Console.WriteLine(AreClose(0.0, nearZero, relativeTolerance: 1e-12, absoluteTolerance: 1e-15)); // True
        Console.WriteLine(AreClose(1e20, 1e20 + 1e5, relativeTolerance: 1e-12, absoluteTolerance: 1e-15)); // True
        // </Tolerances>
    }

    // <AreClose>
    public static bool AreClose(double expected, double actual, double relativeTolerance, double absoluteTolerance)
    {
        if (!double.IsFinite(relativeTolerance) || relativeTolerance < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(relativeTolerance));
        }

        if (!double.IsFinite(absoluteTolerance) || absoluteTolerance < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(absoluteTolerance));
        }

        if (double.IsNaN(expected) || double.IsNaN(actual))
        {
            return double.IsNaN(expected) && double.IsNaN(actual);
        }

        if (expected == actual)
        {
            return true;
        }

        if (double.IsInfinity(expected) || double.IsInfinity(actual))
        {
            return false;
        }

        double difference = double.Abs(expected - actual);
        if (difference <= absoluteTolerance)
        {
            return true;
        }

        double scale = double.Max(double.Abs(expected), double.Abs(actual));
        if (double.IsPositiveInfinity(difference))
        {
            // Opposite signs can overflow the subtraction, so normalize first.
            return double.Abs(expected / scale - actual / scale) <= relativeTolerance;
        }

        return difference / scale <= relativeTolerance;
    }
    // </AreClose>

    public static void Formatting()
    {
        // <Formatting>
        float single = 0.1f;
        Console.WriteLine(single.ToString(CultureInfo.InvariantCulture));           // 0.1
        Console.WriteLine(((double)single).ToString(CultureInfo.InvariantCulture)); // 0.10000000149011612

        string text = (-0.0).ToString(CultureInfo.InvariantCulture);
        Console.WriteLine(text);                                                    // -0
        Console.WriteLine(double.IsNegative(double.Parse(text, CultureInfo.InvariantCulture))); // True
        // </Formatting>
    }
}
