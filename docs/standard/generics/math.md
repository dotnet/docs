---
description: "Learn more about interfaces for generic math in .NET."
title: Generic math
titleSuffix: .NET
ms.date: 11/12/2026
ai-usage: ai-assisted
---
# Generic math

.NET 7 introduces new math-related generic interfaces to the base class library. The availability of these interfaces means you can constrain a type parameter of a generic type or method to be "number-like". In addition, C# 11 and later lets you define [`static virtual` interface members](../../csharp/language-reference/keywords/interface.md#static-abstract-and-virtual-members). Because operators must be declared as `static`, this new C# feature lets operators be declared in the new interfaces for number-like types.

Together, these innovations allow you to perform mathematical operations generically&mdash;that is, without having to know the exact type you're working with. For example, if you wanted to write a method that adds two numbers, previously you had to add an overload of the method for each type (for example, `static int Add(int first, int second)` and `static float Add(float first, float second)`). Now you can write a single, generic method, where the type parameter is constrained to be a number-like type. For example:

```csharp
static T Add<T>(T left, T right)
    where T : INumber<T>
{
    return left + right;
}
```

In this method, the type parameter `T` implements <xref:System.Numerics.INumber`1>, which inherits <xref:System.Numerics.IAdditionOperators`3> and its [+ operator](xref:System.Numerics.IAdditionOperators`3.op_Addition(`0,`1)). The method accepts real numeric types such as `int`, `float`, and `decimal`. To also accept unordered types such as <xref:System.Numerics.Complex>, use <xref:System.Numerics.INumberBase`1> instead. For addition alone, <xref:System.Numerics.IAdditionOperators`3> is sufficient.

The generic examples in this article require C# 11 or later. Visual Basic doesn't support calls to static abstract interface members through a type parameter.

Library authors will benefit most from the generic math interfaces, because they can simplify their code base by removing "redundant" overloads. Other developers will benefit indirectly, because the APIs they consume may start supporting more types.

## The interfaces

The interfaces were designed to be both fine-grained enough that users can define their own interfaces on top, while also being granular enough that they're easy to consume. To that extent, there are a few core numeric interfaces that most users will interact with, such as <xref:System.Numerics.INumber`1> and <xref:System.Numerics.IBinaryInteger`1>. The more fine-grained interfaces, such as <xref:System.Numerics.IAdditionOperators`3> and <xref:System.Numerics.ITrigonometricFunctions`1>, support these types and are available for developers who define their own domain-specific numeric interfaces.

- [Numeric interfaces](#numeric-interfaces)
- [Operator interfaces](#operator-interfaces)
- [Function interfaces](#function-interfaces)
- [Parsing and formatting interfaces](#parsing-and-formatting-interfaces)

### Numeric interfaces

This section describes the interfaces in <xref:System.Numerics?displayProperty=fullName> that describe number-like types and the functionality available to them.

| Interface name                                         | Description                                                                                            |
|--------------------------------------------------------|--------------------------------------------------------------------------------------------------------|
| <xref:System.Numerics.IBinaryFloatingPointIeee754`1> | Exposes APIs common to *binary* floating-point types<sup>1</sup> with IEEE 754-style semantics. |
| <xref:System.Numerics.IBinaryInteger`1>              | Exposes APIs common to binary integers<sup>2</sup>.                                                    |
| <xref:System.Numerics.IBinaryNumber`1>               | Exposes APIs common to binary numbers.                                                                 |
| <xref:System.Numerics.IDecimalFloatingPointIeee754`1> | Exposes IEEE decimal operations such as `Quantize` and `GetQuantum`. Available in .NET 11 and later. |
| <xref:System.Numerics.IFloatingPoint`1>              | Exposes APIs common to floating-point types.                                                           |
| <xref:System.Numerics.IFloatingPointIeee754`1>       | Exposes IEEE 754-style special values and operations, without restricting the radix to 2.             |
| <xref:System.Numerics.INumber`1>                     | Exposes APIs common to comparable number types (effectively the "real" number domain).                 |
| <xref:System.Numerics.INumberBase`1>                 | Exposes APIs common to all number types (effectively the "complex" number domain).                     |
| <xref:System.Numerics.ISignedNumber`1>               | Exposes APIs common to all signed number types (such as the concept of `NegativeOne`).                 |
| <xref:System.Numerics.IUnsignedNumber`1>             | Exposes APIs common to all unsigned number types.                                                      |
| <xref:System.Numerics.IAdditiveIdentity`2>           | Exposes the concept of `(x + T.AdditiveIdentity) == x`.                                                |
| <xref:System.Numerics.IMinMaxValue`1>                | Exposes the concept of `T.MinValue` and `T.MaxValue`.                                                  |
| <xref:System.Numerics.IMultiplicativeIdentity`2>     | Exposes the concept of `(x * T.MultiplicativeIdentity) == x`.                                          |

<sup>1</sup>The binary floating-point types include <xref:System.Double> (`double`), <xref:System.Half>, <xref:System.Single> (`float`), <xref:System.Runtime.InteropServices.NFloat>, and, in .NET 11 and later, <xref:System.Numerics.BFloat16>. `BFloat16` isn't an IEEE-defined format. For format and API guarantees, see [Work with IEEE 754 floating-point in .NET](../floating-point.md).

<sup>2</sup>The binary [integer types](../../csharp/language-reference/builtin-types/integral-numeric-types.md) are <xref:System.Byte> (`byte`), <xref:System.Int16> (`short`), <xref:System.Int32> (`int`), <xref:System.Int64> (`long`), <xref:System.Int128>, <xref:System.IntPtr> (`nint`), <xref:System.SByte> (`sbyte`), <xref:System.UInt16> (`ushort`), <xref:System.UInt32> (`uint`), <xref:System.UInt64> (`ulong`), <xref:System.UInt128>, and <xref:System.UIntPtr> (`nuint`).

Use <xref:System.Numerics.INumber`1> for real-number comparisons, or <xref:System.Numerics.INumberBase`1> for arithmetic and classification that can also accept complex values. Neither interface supplies square root. Require <xref:System.Numerics.IRootFunctions`1> when your algorithm needs root functions, or <xref:System.Numerics.IFloatingPointIeee754`1> when it also needs IEEE-style special values and operations. A constraint doesn't guarantee that every operation is correctly rounded; follow the selected type's API contracts.

Several of the interfaces are also implemented by various other types, including <xref:System.Char>, <xref:System.DateOnly>, <xref:System.DateTime>, <xref:System.DateTimeOffset>, <xref:System.Decimal>, <xref:System.Guid>, <xref:System.TimeOnly>, and <xref:System.TimeSpan>.

The following table shows some of the core APIs exposed by each interface.

| Interface                                        | API name             | Description                                                                                              |
|--------------------------------------------------|----------------------|----------------------------------------------------------------------------------------------------------|
| <xref:System.Numerics.IBinaryInteger`1>        | `DivRem`             | Computes the quotient and remainder simultaneously.                                                      |
|                                                  | `LeadingZeroCount`   | Counts the number of leading zero bits in the binary representation.                                     |
|                                                  | `PopCount`           | Counts the number of set bits in the binary representation.                                              |
|                                                  | `RotateLeft`         | Rotates bits left, sometimes also called a circular left shift.                                          |
|                                                  | `RotateRight`        | Rotates bits right, sometimes also called a circular right shift.                                        |
|                                                  | `TrailingZeroCount`  | Counts the number of trailing zero bits in the binary representation.                                    |
| <xref:System.Numerics.IFloatingPoint`1>        | `Ceiling`            | Rounds the value towards positive infinity. +4.5 becomes +5, and -4.5 becomes -4.                        |
|                                                  | `Floor`              | Rounds the value towards negative infinity. +4.5 becomes +4, and -4.5 becomes -5.                        |
|                                                  | `Round`              | Rounds the value using the specified rounding mode.                                                      |
|                                                  | `Truncate`           | Rounds the value towards zero. +4.5 becomes +4, and -4.5 becomes -4.                                     |
| <xref:System.Numerics.IFloatingPointIeee754`1> | `E`                  | Gets a value representing Euler's number for the type.                                                   |
|                                                  | `Epsilon`            | Gets the smallest representable value that's greater than zero for the type.                             |
|                                                  | `NaN`                | Gets a value representing `NaN` for the type.                                                            |
|                                                  | `NegativeInfinity`   | Gets a value representing `-Infinity` for the type.                                                      |
|                                                  | `NegativeZero`       | Gets a value representing `-Zero` for the type.                                                          |
|                                                  | `Pi`                 | Gets a value representing `Pi` for the type.                                                             |
|                                                  | `PositiveInfinity`   | Gets a value representing `+Infinity` for the type.                                                      |
|                                                  | `Tau`                | Gets a value representing `Tau` (`2 * Pi`) for the type.                                                 |
|                                                  | (Other)              | (Implements the full set of interfaces listed under [Function interfaces](#function-interfaces).)        |
| <xref:System.Numerics.INumber`1>               | `Clamp`              | Restricts a value to no more and no less than the specified min and max value.                           |
|                                                  | `CopySign`           | Sets the sign of a specified value to the same as another specified value.                               |
|                                                  | `Max`                | Returns the greater of two values, returning `NaN` if either input is `NaN`.                             |
|                                                  | `MaxNumber`          | Returns the greater of two values, returning the number if one input is `NaN`.                           |
|                                                  | `Min`                | Returns the lesser of two values, returning `NaN` if either input is `NaN`.                              |
|                                                  | `MinNumber`          | Returns the lesser of two values, returning the number if one input is `NaN`.                            |
|                                                  | `Sign`               | Returns -1 for negative values, 0 for zero, and +1 for positive values.                                  |
| <xref:System.Numerics.INumberBase`1>           | `One`                | Gets the value 1 for the type.                                                                           |
|                                                  | `Radix`              | Gets the radix, or base, for the type. <xref:System.Int32> returns 2. <xref:System.Decimal> returns 10.  |
|                                                  | `Zero`               | Gets the value 0 for the type.                                                                           |
|                                                  | `CreateChecked`      | Converts with the destination type's checked range policy. Doesn't require an exact representation.<sup>1</sup> |
|                                                  | `CreateSaturating`   | Converts with the destination type's saturation policy.<sup>1</sup>                                   |
|                                                  | `CreateTruncating`   | Discards excess precision. For integer inputs and bounded integer destinations, retains the low-order bits.<sup>1</sup> |
|                                                  | `IsComplexNumber`    | Returns true if the value has a non-zero real part and a non-zero imaginary part.                        |
|                                                  | `IsEvenInteger`      | Returns true if the value is an even integer. 2.0 returns `true`, and 2.2 returns `false`.               |
|                                                  | `IsFinite`           | Returns true if the value is not infinite and not `NaN`.                                                 |
|                                                  | `IsImaginaryNumber`  | Returns true if the value has a zero real part. This means `0` is imaginary and `1 + 1i` isn't.         |
|                                                  | `IsInfinity`         | Returns true if the value represents infinity.                                                           |
|                                                  | `IsInteger`          | Returns true if the value is an integer. 2.0 and 3.0 return `true`, and 2.2 and 3.1 return `false`.      |
|                                                  | `IsNaN`              | Returns true if the value represents `NaN`.                                                              |
|                                                  | `IsNegative`         | Returns true if the value is negative. This includes -0.0.                                               |
|                                                  | `IsPositive`         | Returns true if the value is positive. This includes 0 and +0.0.                                         |
|                                                  | `IsRealNumber`       | Returns true if the value has a zero imaginary part. This means 0 is real as are all `INumber<T>` types. |
|                                                  | `IsZero`             | Returns true if the value represents zero. This includes 0, +0.0, and -0.0.                              |
|                                                  | `MaxMagnitude`       | Returns the value with a greater absolute value, returning `NaN` if either input is `NaN`.               |
|                                                  | `MaxMagnitudeNumber` | Returns the value with a greater absolute value, returning the number if one input is `NaN`.             |
|                                                  | `MinMagnitude`       | Returns the value with a lesser absolute value, returning `NaN` if either input is `NaN`.                |
|                                                  | `MinMagnitudeNumber` | Returns the value with a lesser absolute value, returning the number if one input is `NaN`.              |
| <xref:System.Numerics.ISignedNumber`1>         | `NegativeOne`        | Gets the value -1 for the type.                                                                          |

<sup>1</sup>To help understand the behavior of the three `Create*` methods, consider the following examples.

Example when given a value that's too large:

- `byte.CreateChecked(384)` will throw an <xref:System.OverflowException>.
- `byte.CreateSaturating(384)` returns 255 because 384 is greater than <xref:System.Byte.MaxValue?displayProperty=nameWithType> (which is 255).
- `byte.CreateTruncating(384)` returns 128 because it takes the lowest 8 bits (384 has a hex representation of `0x0180`, and the lowest 8 bits is `0x80`, which is 128).

Example when given a value that's too small:

- `byte.CreateChecked(-384)` will throw an <xref:System.OverflowException>.
- `byte.CreateSaturating(-384)` returns 0 because -384 is smaller than <xref:System.Byte.MinValue?displayProperty=nameWithType> (which is 0).
- `byte.CreateTruncating(-384)` returns 128 because it takes the lowest 8 bits (the 32-bit two's-complement representation of -384 is `0xFFFFFE80`, whose lowest 8 bits are `0x80`).

The `Create*` methods also have some special considerations for IEEE 754 floating-point types, like `float` and `double`, as they have the special values `PositiveInfinity`, `NegativeInfinity`, and `NaN`:

- For a binary IEEE 754 destination such as `float` or `double`, all three `Create*` APIs round to the destination format and can produce infinity rather than throw. Overflow depends on the rounded result: a source just above `float.MaxValue` can still round to `float.MaxValue`. Infinity starts at the [rounding overflow threshold](../floating-point.md#between-floating-point-types), not immediately beyond the largest finite value. For example, `float.CreateChecked(1e300)` returns `float.PositiveInfinity`, while `float.CreateChecked(3.4028235e38)` returns `float.MaxValue` even though the input exceeds `float.MaxValue`.
- When the source is a floating-point type and the destination is a bounded integer type, the fractional part is discarded. `CreateChecked` throws an <xref:System.OverflowException> for `NaN` and out-of-range values. `CreateSaturating` and `CreateTruncating` both clamp to `MinValue` or `MaxValue` and return 0 for `NaN`; they don't wrap around. For example, `byte.CreateTruncating(384.0)` returns 255.

<xref:System.Numerics.BigInteger> has no finite minimum or maximum. Its conversions from finite floating-point values discard the fractional part without clamping to a fixed-width range. `BigInteger.CreateSaturating` and `BigInteger.CreateTruncating` map NaN to zero but throw `OverflowException` for either infinity.

For more information about floating-point conversions, see [Work with IEEE 754 floating-point in .NET](../floating-point.md#conversions).

### Operator interfaces

The operator interfaces correspond to the various operators available to the C# language.

- They explicitly don't pair operations such as multiplication and division since that isn't correct for all types. For example, `Matrix4x4 * Matrix4x4` is valid, but `Matrix4x4 / Matrix4x4` isn't valid.
- They typically allow the input and result types to differ to support scenarios such as dividing two integers to obtain a `double`, for example, `3 / 2 = 1.5`, or calculating the average of a set of integers.

<!-- These produce false positives -->
<!-- markdownlint-disable MD038 -->
| Interface name                                     | Defined operators                        |
|----------------------------------------------------|------------------------------------------|
| <xref:System.Numerics.IAdditionOperators`3>      | `x + y`                                  |
| <xref:System.Numerics.IBitwiseOperators`3>       | `x & y`, 'x &#124; y', `x ^ y`, and `~x` |
| <xref:System.Numerics.IComparisonOperators`3>    | `x < y`, `x > y`, `x <= y`, and `x >= y` |
| <xref:System.Numerics.IDecrementOperators`1>     | `--x` and `x--`                          |
| <xref:System.Numerics.IDivisionOperators`3>      | `x / y`                                  |
| <xref:System.Numerics.IEqualityOperators`3>      | `x == y` and `x != y`                    |
| <xref:System.Numerics.IIncrementOperators`1>     | `++x` and `x++`                          |
| <xref:System.Numerics.IModulusOperators`3>       | `x % y`                                  |
| <xref:System.Numerics.IMultiplyOperators`3>      | `x * y`                                  |
| <xref:System.Numerics.IShiftOperators`3>         | `x << y` and `x >> y`                    |
| <xref:System.Numerics.ISubtractionOperators`3>   | `x - y`                                  |
| <xref:System.Numerics.IUnaryNegationOperators`2> | `-x`                                     |
| <xref:System.Numerics.IUnaryPlusOperators`2>     | `+x`                                     |
<!-- markdownlint-enable MD038 -->

> [!NOTE]
> Some of the interfaces define a checked operator in addition to a regular unchecked operator. Checked operators are called in checked contexts and allow a user-defined type to define overflow behavior. If you implement a checked operator, for example, <xref:System.Numerics.ISubtractionOperators`3.op_CheckedSubtraction(`0,`1)>, you must also implement the unchecked operator, for example, <xref:System.Numerics.ISubtractionOperators`3.op_Subtraction(`0,`1)>.

### Function interfaces

The function interfaces define common mathematical APIs that apply more broadly than to a specific [numeric interface](#numeric-interfaces). These interfaces are all implemented by <xref:System.Numerics.IFloatingPointIeee754`1>, and may get implemented by other relevant types in the future.

| Interface name                                     | Description                                                                                                              |
|----------------------------------------------------|--------------------------------------------------------------------------------------------------------------------------|
| <xref:System.Numerics.IExponentialFunctions`1>   | Exposes exponential functions supporting `e^x`, `e^x - 1`, `2^x`, `2^x - 1`, `10^x`, and `10^x - 1`.                     |
| <xref:System.Numerics.IHyperbolicFunctions`1>    | Exposes hyperbolic functions supporting `acosh(x)`, `asinh(x)`, `atanh(x)`, `cosh(x)`, `sinh(x)`, and `tanh(x)`.         |
| <xref:System.Numerics.ILogarithmicFunctions`1>   | Exposes logarithmic functions supporting `ln(x)`, `ln(x + 1)`, `log2(x)`, `log2(x + 1)`, `log10(x)`, and `log10(x + 1)`. |
| <xref:System.Numerics.IPowerFunctions`1>         | Exposes power functions supporting `x^y`.                                                                                |
| <xref:System.Numerics.IRootFunctions`1>          | Exposes root functions supporting `cbrt(x)` and `sqrt(x)`.                                                               |
| <xref:System.Numerics.ITrigonometricFunctions`1> | Exposes trigonometric functions supporting `acos(x)`, `asin(x)`, `atan(x)`, `cos(x)`, `sin(x)`, and `tan(x)`.            |

### Parsing and formatting interfaces

Parsing and formatting are core concepts in programming. They're commonly used when converting user input to a given type or displaying a type to the user. These interfaces are in the <xref:System> namespace.

| Interface name                     | Description                                                                                      |
|------------------------------------|--------------------------------------------------------------------------------------------------|
| <xref:System.IParsable`1> | Exposes support for `T.Parse(string, IFormatProvider)` and `T.TryParse(string, IFormatProvider, out TSelf)`.  |
| <xref:System.ISpanParsable`1> | Exposes support for `T.Parse(ReadOnlySpan<char>, IFormatProvider)` and `T.TryParse(ReadOnlySpan<char>, IFormatProvider, out TSelf)`. |
| <xref:System.IFormattable><sup>1</sup> | Exposes support for `value.ToString(string, IFormatProvider)`. |
| <xref:System.ISpanFormattable><sup>1</sup> | Exposes support for `value.TryFormat(Span<char>, out int, ReadOnlySpan<char>, IFormatProvider)`. |

<sup>1</sup>This interface isn't new, nor is it generic. However, it's implemented by all number types and represents the inverse operation of `IParsable`.

The following C# program parses two integers through <xref:System.IParsable`1> and calculates their average as a `double`. The input type implements <xref:System.Numerics.INumberBase`1>, and the result type implements <xref:System.Numerics.IFloatingPoint`1> so the result can retain a fractional part.

To avoid integer truncation and overflow in the input type, convert each operand to the result type **before** arithmetic. The calculation still follows the result type's precision and range, including possible intermediate overflow. `CreateChecked` checks range, not exactness.

:::code language="csharp" source="./snippets/math/csharp/Program.cs" id="GenericAverage":::

For inputs `5` and `6`, the program displays `Result: 5.5`.

## See also

- [Generic math in .NET 7 (blog post)](https://devblogs.microsoft.com/dotnet/dotnet-7-generic-math/)
