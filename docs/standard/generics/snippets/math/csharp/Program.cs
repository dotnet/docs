// <GenericAverage>
using System.Globalization;
using System.Numerics;

Console.Write("First integer: ");
int left = ParseInvariant<int>(Console.ReadLine() ?? throw new InvalidOperationException("Input ended."));

Console.Write("Second integer: ");
int right = ParseInvariant<int>(Console.ReadLine() ?? throw new InvalidOperationException("Input ended."));

Console.WriteLine($"Result: {Average<int, double>(left, right)}");

static TResult Average<T, TResult>(T first, T second)
    where T : INumberBase<T>
    where TResult : IFloatingPoint<TResult>
{
    TResult left = TResult.CreateChecked(first);
    TResult right = TResult.CreateChecked(second);
    return (left + right) / TResult.CreateChecked(2);
}

static T ParseInvariant<T>(string text) where T : IParsable<T> =>
    T.Parse(text, CultureInfo.InvariantCulture);
// </GenericAverage>

foreach (var (first, second, expected) in new[]
{
    (5, 6, 5.5),
    (int.MaxValue, int.MaxValue, (double)int.MaxValue),
    (int.MinValue, int.MinValue, (double)int.MinValue),
    (int.MinValue, int.MaxValue, -0.5)
})
{
    if (Average<int, double>(first, second) != expected)
    {
        throw new InvalidOperationException("The average used integer arithmetic before conversion.");
    }
}

if (byte.CreateTruncating(384) != 128 || byte.CreateTruncating(384.0) != 255 ||
    BigInteger.CreateTruncating(double.NaN) != BigInteger.Zero ||
    BigInteger.CreateSaturating(double.NaN) != BigInteger.Zero)
{
    throw new InvalidOperationException("A documented conversion result changed.");
}

foreach (double infinity in new[] { double.PositiveInfinity, double.NegativeInfinity })
{
    foreach (bool saturating in new[] { true, false })
    {
        try
        {
            _ = saturating ? BigInteger.CreateSaturating(infinity) : BigInteger.CreateTruncating(infinity);
            throw new InvalidOperationException("An infinity converted to BigInteger.");
        }
        catch (OverflowException)
        {
        }
    }
}
