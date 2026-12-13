using System.Globalization;
using FloatingPointSnippets;

// Verification runner. Not part of the published snippets.

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Examples.Representation();
Console.WriteLine();
Examples.SpecialValues();
Console.WriteLine();
Examples.Comparisons();
Console.WriteLine();
Examples.MinMax();
Console.WriteLine();
Examples.FusedMultiplyAdd(0.1, 10.0, -1.0);
Console.WriteLine();
Examples.DoubleRounding();
Console.WriteLine();
Examples.IntegerConversions([double.NaN, 1e10, 300.7, 2.5]);
Console.WriteLine();
Examples.Tolerances();
Console.WriteLine();
Examples.Formatting();

foreach (var (expected, actual, relative, absolute, result) in new[]
{
    (double.MaxValue, -double.MaxValue, 1.5, 0.0, false),
    (double.MaxValue, -double.MaxValue, 2.0, 0.0, true),
    (double.MaxValue, -double.MaxValue, 0.0, double.MaxValue, false),
    (double.MaxValue, double.BitDecrement(double.MaxValue), 1e-15, 0.0, true),
    (double.MaxValue, double.BitDecrement(double.MaxValue), 0.0, 0.0, false),
    (0.0, double.Epsilon, 0.0, 0.0, false),
    (0.0, double.Epsilon, 0.0, double.Epsilon, true),
    (double.NaN, double.NaN, 0.0, 0.0, true),
    (double.NaN, 0.0, 1.0, 1.0, false),
    (double.PositiveInfinity, double.PositiveInfinity, 0.0, 0.0, true),
    (double.PositiveInfinity, double.MaxValue, 1.0, 0.0, false),
    (double.PositiveInfinity, double.NegativeInfinity, 1.0, 0.0, false),
    (-0.0, 0.0, 0.0, 0.0, true)
})
{
    if (Examples.AreClose(expected, actual, relative, absolute) != result)
    {
        throw new InvalidOperationException($"Unexpected tolerance result for {expected} and {actual}.");
    }
}

foreach (double invalid in new[] { -1.0, double.NaN, double.PositiveInfinity, double.NegativeInfinity })
{
    foreach (bool isRelative in new[] { true, false })
    {
        try
        {
            Examples.AreClose(1, 1, isRelative ? invalid : 0, isRelative ? 0 : invalid);
            throw new InvalidOperationException("An invalid tolerance was accepted.");
        }
        catch (ArgumentOutOfRangeException exception)
            when (exception.ParamName == (isRelative ? "relativeTolerance" : "absoluteTolerance"))
        {
        }
    }
}
