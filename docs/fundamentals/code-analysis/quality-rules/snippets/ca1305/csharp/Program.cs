// <Snippet1>
using System.Globalization;

decimal price = 19.50m;

// Violates CA1305: omits IFormatProvider.
string example1 = price.ToString("N2");

// Violates CA1305: uses CurrentUICulture instead of CurrentCulture.
string example2 = price.ToString("N2", CultureInfo.CurrentUICulture);

// Satisfies CA1305: uses CurrentCulture for user-facing output.
string example3 = price.ToString("N2", CultureInfo.CurrentCulture);

// Satisfies CA1305: uses InvariantCulture for machine-readable output.
string example4 = string.Create(CultureInfo.InvariantCulture, $"{price:N2}");
// </Snippet1>

Console.WriteLine($"{example1}, {example2}, {example3}, {example4}");
