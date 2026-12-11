---
title: Work with IEEE 754 floating-point in .NET
description: Learn how .NET floating-point types represent values, how NaN, infinity, and signed zero behave, and how to compare, convert, round, test, and format floating-point results correctly.
ms.author: tagoo
ms.date: 11/12/2026
ai-usage: ai-generated
dev_langs:
  - "csharp"
  - "vb"
---

# Work with IEEE 754 floating-point in .NET

.NET supports IEEE 754 formats, but not every floating-point type or API is IEEE 754-compliant. For example, `Half`, `float`, and `double` use the IEEE 754 binary16, binary32, and binary64 formats, respectively. `System.Decimal` is based on the Win32 `DECIMAL` type, rather than an IEEE 754 format. `BFloat16` follows IEEE 754-style semantics but isn't a format defined by IEEE 754.

A type's format doesn't guarantee that every operation is correctly rounded. Some APIs implement recommended IEEE 754 operations with platform-dependent accuracy; others are .NET extensions with their own contracts. Follow each API's documented guarantees for rounding, special values, and platform variation.

This article explains the behavior that matters when you write, test, or review floating-point code. For the full list of numeric types, see [Numerics in .NET](numerics.md). For the C# keywords and literal syntax, see [Floating-point numeric types](../csharp/language-reference/builtin-types/floating-point-numeric-types.md).

In .NET 7 and later, prefer static members on the numeric type, such as `double.Sqrt(x)` and `float.Sqrt(x)`. New math APIs are exposed directly on the numeric types rather than on the legacy <xref:System.Math> and <xref:System.MathF> classes, which remain available for compatibility.

## Choose a type

| Type | Format | Use it for |
|---|---|---|
| <xref:System.Half> | IEEE 754 binary16 | Compact storage and interchange, such as graphics and machine-learning data. Compute in `float` when you need more range or precision. |
| <xref:System.Numerics.BFloat16> | bfloat16, 8-bit exponent with 7 explicit significand bits; not an IEEE 754 format | Machine-learning data that needs the range of `float` in 16 bits. Introduced in .NET 11. |
| `float` (<xref:System.Single>) | IEEE 754 binary32 | Graphics, signal processing, and large arrays where 24 bits of precision is enough. |
| `double` (<xref:System.Double>) | IEEE 754 binary64 | General-purpose scientific and engineering computation. |
| <xref:System.Runtime.InteropServices.NFloat> | `float` on 32-bit platforms, `double` on 64-bit platforms | Interop with native APIs that use a platform-sized floating-point type, such as `CGFloat`. |
| <xref:System.Numerics.Decimal32>, <xref:System.Numerics.Decimal64>, <xref:System.Numerics.Decimal128> | IEEE 754 decimal32, decimal64, and decimal128 | Interchange with systems that use IEEE decimal formats. Introduced in .NET 11. |
| `decimal` (<xref:System.Decimal>) | Based on Win32 `DECIMAL`, with a 96-bit coefficient | Financial and other base-10 values that must be represented exactly. It isn't an IEEE 754 type and has no NaN or infinity. |

The decimal types represent base-10 fractions such as `0.1` exactly, but they still round. For example, `1m / 3m` is rounded to 28 decimal places. A decimal type doesn't make arithmetic exact; it changes which values are exact.

## Representation and rounding

For the binary and IEEE decimal formats below, express a finite value as:

(-1)<sup>*s*</sup> × *b*<sup>*e*</sup> × (*b*<sup>1 - *p*</sup> × *m*)

Here, *s* is the sign bit (`0` for positive, `1` for negative), *b* is the radix, *p* is the precision in radix-*b* digits, *m* is a nonnegative integer significand, and *e* is the exponent used in this form. These components don't necessarily correspond to independent stored fields. For example, a binary format stores only the *trailing significand*, and its stored exponent includes a bias.

### Decode binary fields

The binary layouts use one sign bit and the following exponent and significand fields. Here, *b* = 2, so precision counts bits:

| Type | Precision *p* | Stored trailing significand bits | Stored exponent bits | Exponent bias |
|---|---|---|---|---|
| `Half` | 11 | 10 | 5 | 15 |
| `BFloat16` | 8 | 7 | 8 | 127 |
| `float` | 24 | 23 | 8 | 127 |
| `double` | 53 | 52 | 11 | 1023 |

Let *E* be the stored unsigned exponent and *t* the stored unsigned trailing significand:

- **Normal values**: When *E* is neither all zeros nor all ones, *e* = *E* - *bias* and *m* = 2<sup>*p* - 1</sup> + *t*. The added term restores the implicit leading `1`; the parenthesized significand in the formula lies in the interval [1, 2).
- **Subnormal values and zero**: When *E* is zero, *e* = 1 - *bias* and *m* = *t*. There's no implicit leading `1`. A zero trailing significand encodes zero with sign *s*; a nonzero trailing significand encodes a subnormal value.
- **Infinity and NaN**: When *E* is all ones, a zero trailing significand encodes infinity, and a nonzero trailing significand encodes NaN. The finite-value formula doesn't apply.

For example, `-6.5f` has sign bit `1`, stored exponent `129`, and trailing significand `0x500000`. The bias is `127`, so *e* = 2. Restore the implicit bit to obtain *m* = `0xD00000`; multiplying by 2<sup>-23</sup> gives the scaled significand `1.625`. The value is therefore -1 × 2<sup>2</sup> × 1.625 = -6.5.

### Decode IEEE decimal formats

In .NET 11 and later, `Decimal32`, `Decimal64`, and `Decimal128` support the IEEE 754 decimal interchange formats. These formats use radix *b* = 10 and an integer *coefficient* *m*. A convenient equivalent form is:

(-1)<sup>*s*</sup> × *m* × 10<sup>*q*</sup>

The coefficient exponent *q* equals the decoded biased exponent minus the format's bias. To relate this form to the earlier formula, *e* = *q* + *p* - 1. Here, *p* counts decimal digits, not bits:

| Format | Precision *p* in decimal digits | Coefficient exponent *q* | Exponent bias |
|---|---|---|---|
| decimal32 | 7 | -101 to 90 | 101 |
| decimal64 | 16 | -398 to 369 | 398 |
| decimal128 | 34 | -6176 to 6111 | 6176 |

The coefficient ranges from zero through 10<sup>*p*</sup> - 1, without an implicit leading `1`. Don't confuse the coefficient exponent with a scientific-notation exponent. For example, the largest finite decimal32 value is 9,999,999 × 10<sup>90</sup>, or 9.999999 × 10<sup>96</sup>.

IEEE 754 defines two encodings for the same set of decimal values:

- **Binary integer decimal (BID)** encodes the coefficient as an unsigned binary integer. Leading *steering bits* select how to decode the exponent and coefficient fields. A binary-encoded coefficient still scales by a power of ten; BID isn't a binary floating-point format.
- **Densely packed decimal (DPD)** encodes groups of three decimal digits in 10-bit groups called *declets*, rather than four bits per digit. A 5-bit *combination field* combines the leading decimal digit with the top two exponent bits. The remaining exponent uses 6, 8, or 12 bits, and the remaining coefficient uses 20, 50, or 110 bits for decimal32, decimal64, or decimal128, respectively.

For example, decimal32 `123.45` with coefficient `12345` and exponent *q* = -2 encodes as `0x31803039` in BID or `0x223049C5` in DPD. The numeric value is the same; the bit patterns aren't interchangeable.

Both encodings reserve leading bit patterns for infinity and NaN. They also allow *noncanonical* encodings: a finite BID encoding whose decoded coefficient exceeds 10<sup>*p*</sup> - 1 represents zero, and DPD has redundant declet patterns for triples whose digits are all `8` or `9`. A finite value can also have different coefficient/exponent pairs: 1 × 10<sup>0</sup> and 10 × 10<sup>-1</sup> both represent `1`. Numeric equality doesn't imply identical encodings.

For interchange, select the encoding explicitly. For example, <xref:System.Numerics.Decimal32.EncodeBinary(System.Numerics.Decimal32)?displayProperty=nameWithType> and <xref:System.Numerics.Decimal32.DecodeBinary(System.UInt32)?displayProperty=nameWithType> use BID; <xref:System.Numerics.Decimal32.EncodeDecimal(System.Numerics.Decimal32)?displayProperty=nameWithType> and <xref:System.Numerics.Decimal32.DecodeDecimal(System.UInt32)?displayProperty=nameWithType> use DPD. `Decimal64` and `Decimal128` provide the same method names. Reinterpreting BID bits as DPD isn't an encoding conversion. Specify the byte order separately when you serialize the returned integer.

Don't assume the native in-memory encoding defines a file or network format. The types' native encoding follows the platform's application binary interface (ABI) and defaults to BID when the ABI doesn't specify an encoding.

### Decode `System.Decimal` scale

`System.Decimal` uses neither BID nor DPD. <xref:System.Decimal.GetBits*> exposes a sign, a 96-bit unsigned integer coefficient *m*, and a scale *k* from 0 through 28. Its value is (-1)<sup>*s*</sup> × *m* × 10<sup>-*k*</sup>. There's no implicit leading bit or IEEE exponent field.

Don't equate the stored scale with every API's exponent convention. Through [`IFloatingPoint<TSelf>`](xref:System.Numerics.IFloatingPoint`1), `System.Decimal` reports a significand bit length of `96` and an exponent of 95 - *k*. That convention pairs the integer coefficient with a factor of 10<sup>1 - 96</sup>, so 10<sup>95 - *k*</sup> × 10<sup>1 - 96</sup> = 10<sup>-*k*</sup>. For example, `1e-28m` has coefficient `1`, scale `28`, and reported exponent `67`. The `96` counts coefficient bits, not decimal digits of precision.

### Round to a representable value

Here, *binary floating-point* means radix-2 arithmetic, not just storage as bits. Every finite binary floating-point value is an integer multiple of a power of 2. Every finite decimal floating-point value is an integer multiple of a power of 10, including values encoded with BID.

Most decimal fractions, including `0.1`, `0.2`, and `0.3`, have no exact representation in a binary floating-point format. For example, no integer divided by a power of 2 equals 3/10. The compiler rounds such a literal to the nearest value that its destination format can represent.

For the binary formats and IEEE decimal formats, `Epsilon` is the smallest positive representable value and the distance from zero to the next positive value. Adjacent values remain `Epsilon` apart throughout the subnormal range. The same spacing continues from the smallest normal value up to, but not including, the next larger power of the radix. For example, `double.Epsilon` is 2<sup>-1074</sup>.

Farther from zero, the spacing stays constant between consecutive powers of the radix, then grows by a factor of *b* at the next power. For positive normal values, each doubling of magnitude in a binary format doubles the spacing; each tenfold increase in a decimal format multiplies the spacing by 10:

| Type | Positive value range | Spacing between adjacent values |
|---|---|---|
| `double` | `1` to less than `2` | 2<sup>-52</sup> |
| `double` | `2` to less than `4` | 2<sup>-51</sup> |
| `Decimal32` | `1` to less than `10` | 10<sup>-6</sup> |
| `Decimal32` | `10` to less than `100` | 10<sup>-5</sup> |

`System.Decimal` uses the coefficient and scale model described earlier, rather than a fixed precision in decimal digits. It has no `Epsilon` property; its smallest positive value is `1e-28m`.

For example, the C# literal `0.3` has type `double` and rounds to the exact value `0.299999999999999988897769753748434595763683319091796875`. Default formatting still displays `0.3` because that short string parses back to the same binary64 value, not because the stored value equals 3/10. By contrast, the decimal literal `0.3m` represents 3/10 exactly.

The following example shows how representation and rounding affect arithmetic and comparisons:

:::code language="csharp" source="snippets/floating-point/csharp/Examples.cs" id="Representation":::
:::code language="vb" source="snippets/floating-point/vb/Examples.vb" id="Representation":::

- `0.1 + 0.2` rounds to a value that differs from the value stored for `0.3`.
- Some large values are exact. `1e22` is exactly 10<sup>22</sup> as a `double`, while `1e23` isn't.
- Every integer with magnitude up to 2<sup>53</sup> is exact in `double`, and every integer up to 2<sup>24</sup> is exact in `float`. Beyond those limits, adjacent integers can round to the same value.

IEEE 754 requires correctly rounded results for operations such as addition, subtraction, multiplication, division, square root, and fused multiply-add. *Correctly rounded* means rounding the exact mathematical result once to the destination format under the specified rounding rule. The basic binary arithmetic discussed here uses round-to-nearest, ties-to-even. Those requirements don't imply that every .NET type or math function provides the same guarantee. Rounding at successive steps can change the result: `(a + b) + c` can differ from `a + (b + c)`.

## Special values

IEEE 754 defines values that aren't ordinary finite numbers:

- **NaN** ("not a number") is the result of an invalid operation, such as `0.0 / 0.0`, `double.Sqrt(-1)`, or `double.PositiveInfinity - double.PositiveInfinity`. Most operations that receive a NaN return NaN. Use <xref:System.Double.IsNaN*?displayProperty=nameWithType> to test for NaN; `x == double.NaN` is always `false`.
- **Infinity** is the result of overflow or of dividing a nonzero value by zero. Positive and negative infinity compare as greater and less than every finite value.
- **Signed zero**: `+0.0` and `-0.0` compare equal but aren't interchangeable. Dividing by them gives infinities of different signs, and some functions, such as <xref:System.Double.Atan2*?displayProperty=nameWithType>, return different results for them. Use <xref:System.Double.IsNegative*?displayProperty=nameWithType> to detect negative zero.
- **Subnormal** values fill the gap between zero and the smallest normal value, at reduced precision. <xref:System.Double.Epsilon?displayProperty=nameWithType> is the smallest positive subnormal `double`, not the machine epsilon.

:::code language="csharp" source="snippets/floating-point/csharp/Examples.cs" id="SpecialValues":::
:::code language="vb" source="snippets/floating-point/vb/Examples.vb" id="SpecialValues":::

Code that handles a special value incorrectly often works for typical inputs and then fails for NaN, infinity, negative zero, or values near the limits of the type. Include those inputs when you test floating-point code.

## Compare values

.NET provides several kinds of floating-point comparison. Choose the one that matches the contract you need:

| Comparison | NaN | `-0.0` and `+0.0` | Use it for |
|---|---|---|---|
| `==`, `<`, `>` operators | NaN is unordered: every comparison is `false`, and `!=` is `true`. | Equal | IEEE arithmetic comparisons. |
| <xref:System.Double.Equals*?displayProperty=nameWithType> and <xref:System.Double.GetHashCode*?displayProperty=nameWithType> | NaN equals NaN. | Equal, with the same hash code | Dictionary keys, sets, and other equality-based collections. |
| <xref:System.Double.CompareTo*?displayProperty=nameWithType> | NaN equals NaN and is less than every other value. | Equal | Sorting with the default comparer. |
| [`TotalOrderIeee754Comparer<T>`](xref:System.Numerics.TotalOrderIeee754Comparer`1) | Ordered by sign and payload: negative NaNs first, positive NaNs last. | `-0.0` is less than `+0.0`. | IEEE 754 `totalOrder`, not a guarantee of bitwise distinction between all encodings. |
| Bitwise, such as <xref:System.BitConverter.DoubleToInt64Bits*?displayProperty=nameWithType> | Each NaN encoding is distinct. | Different | Serialization checks and exact-encoding tests. |

:::code language="csharp" source="snippets/floating-point/csharp/Examples.cs" id="Comparisons":::
:::code language="vb" source="snippets/floating-point/vb/Examples.vb" id="Comparisons":::

Because `<` and `>` return `false` for NaN, a sort or binary search that uses the operators directly can produce an inconsistent order. Use `CompareTo` or a comparer instead.

## Minimum and maximum

The minimum and maximum APIs differ in how they treat NaN and signed zero:

- <xref:System.Double.Max*?displayProperty=nameWithType> and <xref:System.Double.Min*?displayProperty=nameWithType> return NaN if either input is NaN, and treat `-0.0` as less than `+0.0`. They implement the IEEE 754:2019 `maximum` and `minimum` operations.
- <xref:System.Double.MaxNumber*?displayProperty=nameWithType> and <xref:System.Double.MinNumber*?displayProperty=nameWithType> return the other input when one input is NaN. Use them to ignore missing values. There's no `Math.MaxNumber`; call the method on the type.
- <xref:System.Double.MaxMagnitude*?displayProperty=nameWithType> and <xref:System.Double.MinMagnitude*?displayProperty=nameWithType> compare absolute values and return the original input, including its sign.
- <xref:System.Double.MaxNative*?displayProperty=nameWithType> and <xref:System.Double.MinNative*?displayProperty=nameWithType> return whatever the platform's fastest instruction returns. Their results for NaN and signed zero can differ between platforms, so use them only when those inputs can't occur or don't matter.

:::code language="csharp" source="snippets/floating-point/csharp/Examples.cs" id="MinMax":::
:::code language="vb" source="snippets/floating-point/vb/Examples.vb" id="MinMax":::

## Fused multiply-add

<xref:System.Double.FusedMultiplyAdd*?displayProperty=nameWithType> computes `(a * b) + c` with a single rounding. The expression `a * b + c` can round twice: once after the multiplication and once after the addition. The two can produce different results.

To reproduce the annotated output, call the following helper as `FusedMultiplyAdd(0.1, 10.0, -1.0)`:

:::code language="csharp" source="snippets/floating-point/csharp/Examples.cs" id="FusedMultiplyAdd":::
:::code language="vb" source="snippets/floating-point/vb/Examples.vb" id="FusedMultiplyAdd":::

`FusedMultiplyAdd` always preserves the fused, single-rounding result, even when the hardware lacks a native fused multiply-add instruction. On that hardware, a software implementation can be much slower than separate multiplication and addition. The method doesn't relax its numerical contract to avoid that cost.

Call `FusedMultiplyAdd` when your algorithm requires that contract. In .NET 9 and later, <xref:System.Double.MultiplyAddEstimate*?displayProperty=nameWithType> permits efficient fused or unfused evaluation for the platform, rather than requiring software fusion when native support is absent. Choose `MultiplyAddEstimate` when either result is acceptable and performance matters. Its result can differ between platforms.

## Conversions

### Between floating-point types

Widening, such as `float` to `double`, is always exact. Narrowing rounds to the destination's precision. Overflow depends on the result after rounding, not simply on whether the source exceeds `MaxValue` or falls below `MinValue`.

For example, a `double` greater than `float.MaxValue` can still round to `float.MaxValue`. The largest finite binary32 value is 2<sup>128</sup> - 2<sup>104</sup>. If the exponent range were unbounded, the next value with the same significand precision would be 2<sup>128</sup>. The midpoint between those values is 2<sup>128</sup> - 2<sup>103</sup>, which you can calculate exactly as `(double)float.MaxValue + double.ScaleB(1.0, 103)`.

Values above `float.MaxValue` but below that midpoint round to `float.MaxValue`. At the exact midpoint, round-to-nearest, ties-to-even selects the hypothetical next value, so the conversion produces positive infinity. Larger positive values also convert to positive infinity. The same rule applies symmetrically to negative values and negative infinity.

Converting through an intermediate type can round twice and produce a different result than a direct conversion. The following example converts a `double` to `Half` directly and through `float`:

:::code language="csharp" source="snippets/floating-point/csharp/Examples.cs" id="DoubleRounding":::
:::code language="vb" source="snippets/floating-point/vb/Examples.vb" id="DoubleRounding":::

The value is slightly greater than the midpoint between two `Half` values. A direct conversion rounds up. Converting to `float` first discards the bits above the midpoint, and the second conversion then rounds the exact tie to even. Convert directly to the final type when one exists.

### To integers

In C#, an explicit cast from an in-range finite floating-point value to an integer truncates toward zero. For unchecked casts, don't assume that every runtime handles NaN, infinity, or out-of-range values identically.

In .NET 9 and later, CoreCLR's unchecked casts from `float` or `double` to `int`, `uint`, `long`, and `ulong` saturate: values outside the destination range become the minimum or maximum value, and NaN becomes zero. .NET 11 extends the same saturating behavior to `sbyte`, `byte`, `short`, `ushort`, and `char` on CoreCLR and Native AOT, but not Mono. These are runtime guarantees, not a universal C# language guarantee. For details, see [Floating point-to-integer conversions are saturating](../core/compatibility/jit/9.0/fp-to-integer.md) and [Floating-point conversions to small integral types are saturating](../core/compatibility/jit/11/fp-to-small-integer.md).

The <xref:System.Convert> methods behave differently. They round to the nearest integer, with ties to even, and throw <xref:System.OverflowException> for NaN and for values outside the destination range.

:::code language="csharp" source="snippets/floating-point/csharp/Examples.cs" id="IntegerConversions":::

In a `checked` context, a cast throws `OverflowException` instead of saturating. For bounded integer destinations, generic math provides explicit choices: `CreateChecked` throws, `CreateSaturating` clamps, and `CreateTruncating` from a floating-point source also clamps. For more information, see [Generic math](generics/math.md).

In .NET 9 and later, you can also select a named conversion contract. [`double.ConvertToInteger<int>`](xref:System.Double.ConvertToInteger``1(System.Double)) truncates toward zero, saturates on overflow, and converts NaN to zero. [`double.ConvertToIntegerNative<int>`](xref:System.Double.ConvertToIntegerNative``1(System.Double)) permits platform-native results for out-of-range inputs, NaN, and infinity. `float` provides corresponding methods.

The native variant can avoid work needed to enforce saturation on hardware with different conversion semantics. Use it when finite inputs are guaranteed to truncate to a representable integer, or when your algorithm explicitly accepts its platform-specific behavior for other inputs. Don't assume it reproduces an older runtime's results.

In Visual Basic, `CInt` and `CType` conversions to integers round to the nearest integer, with ties to even. To select truncation and saturation instead, use `Double.ConvertToInteger`:

:::code language="vb" source="snippets/floating-point/vb/Examples.vb" id="IntegerConversions":::

### Between `decimal` and floating-point types

In .NET 11 and later, conversions between `decimal` and `float` or `double` are correctly rounded. Earlier versions could truncate or keep only 7 or 15 significant digits. For more information, see [Decimal and BigInteger floating-point conversions are correctly rounded](../core/compatibility/core-libraries/11/decimal-biginteger-floating-point-conversions.md).

## Write generic floating-point code

In .NET 7 and later, generic math lets you express an algorithm in terms of numeric capabilities instead of a particular type. In C# 11 and later, constraints give access to static interface members such as `T.Zero`, `T.IsNaN(value)`, and `T.FusedMultiplyAdd(a, b, c)`. Choose the constraint that matches the operations your algorithm needs:

| Constraint | Use it when your algorithm needs |
|---|---|
| [`INumberBase<T>`](xref:System.Numerics.INumberBase`1) | Arithmetic, numeric conversions, and classification without a real-number ordering. Both real and complex types implement this interface. |
| [`INumber<T>`](xref:System.Numerics.INumber`1) | Real-number comparisons and operations such as `Min`, `Max`, and `Clamp`. Complex types don't implement this interface. |
| [`IFloatingPoint<T>`](xref:System.Numerics.IFloatingPoint`1) | Floating-point rounding and significand/exponent access. Includes `System.Decimal`, so don't assume NaN or infinity constants. |
| [`IFloatingPointIeee754<T>`](xref:System.Numerics.IFloatingPointIeee754`1) | IEEE 754-style special values and operations, such as `Epsilon`, `BitIncrement`, and `FusedMultiplyAdd`. Doesn't restrict the radix to 2. |
| [`IBinaryFloatingPointIeee754<T>`](xref:System.Numerics.IBinaryFloatingPointIeee754`1) | Binary floating-point operations and a radix of 2. |
| [`IDecimalFloatingPointIeee754<T>`](xref:System.Numerics.IDecimalFloatingPointIeee754`1) | IEEE decimal operations such as `Quantize` and `GetQuantum`. Available in .NET 11 and later. |
| [`IMinMaxValue<T>`](xref:System.Numerics.IMinMaxValue`1) | Finite endpoints `T.MinValue` and `T.MaxValue`. Add this constraint separately when you need those members. |

For example, `where T : IFloatingPointIeee754<T>` lets the same algorithm call `T.FusedMultiplyAdd(a, b, c)` for `float`, `double`, or `Decimal32`. The selected type still determines the radix, precision, range, and operation contracts. An interface constraint doesn't give every operation a universal accuracy or platform-independence guarantee.

Use `T.Radix` rather than assuming a binary format. Construct constants in the destination type, for example with `T.One` or `T.Parse("0.1", CultureInfo.InvariantCulture)`, instead of first rounding them to `double`. Likewise, avoid converting intermediate results to `double` just to call a math function; call the corresponding member on `T`.

`T.CreateChecked` isn't an exactness test. For example, `float.CreateChecked(16_777_217)` returns `16_777_216`, even though the source integer isn't exactly representable. Choose conversion and comparison policies explicitly, just as you would for a concrete type. For more information about the interfaces, see [Generic math](generics/math.md).

## Work with complex numbers

<xref:System.Numerics.Complex> stores real and imaginary components as `double`. In .NET 11 and later, [`Complex<T>`](xref:System.Numerics.Complex`1) lets you choose the component type, such as `float`, `Half`, or `Decimal32`. A generic method that uses `Complex<T>` must constrain its component type with `where T : IFloatingPointIeee754<T>, IMinMaxValue<T>`. `System.Decimal` doesn't meet those constraints.

The component constraints don't make a complex number an ordered real value. `Complex` and `Complex<T>` implement `INumberBase<TSelf>`, but not `INumber<TSelf>` or `IFloatingPointIeee754<TSelf>`. Use `INumberBase<TSelf>` for an arithmetic algorithm that should accept complex values. If you need to sort complex values, choose an explicit key, such as magnitude and then phase, rather than expecting a natural ordering.

In .NET 11 and later, `Complex` and `Complex<T>` follow C23 Annex G for special-value results, including the branch and classification examples below. Complex arithmetic is outside the scope of IEEE 754 itself. For the compatibility changes, see [System.Numerics.Complex special-value results now follow C23 Annex G](../core/compatibility/core-libraries/11/complex-annex-g-special-values.md).

Call complex functions on the complex type. For example, `Complex.Sqrt(new Complex(-1.0, 0.0))` returns a value with real component `0` and imaginary component `1`, while `double.Sqrt(-1.0)` returns NaN. Signed zero can select a branch: an imaginary component of `-0.0` instead produces an imaginary component of `-1`.

Use `Complex.Abs` or `Complex<T>.Abs` for magnitude instead of explicitly squaring and adding the components, which can overflow before the final magnitude would. Magnitude alone isn't an equality test: `3 + 4i` and `5 + 0i` both have magnitude `5`, but aren't equal. `==` and `Equals` compare components with their corresponding scalar policies, so their treatment of NaN differs. For approximate comparisons, choose a componentwise or norm-based tolerance that matches your algorithm, and test special values separately.

Use `Complex.IsFinite` or `Complex<T>.IsFinite` to require both components to be finite. Whole-value classification isn't always the same as checking each component for NaN. For example, a value with one infinite component and one NaN component classifies as infinity, not NaN. Inspect the components individually if your input policy rejects every NaN component.

## Math functions and platform differences

IEEE 754 also specifies recommended operations such as `sin` and `cos`. A conforming implementation of those operations must meet the standard's requirements, but the existence of a similarly named .NET API doesn't guarantee conformance. Methods such as <xref:System.Double.Sin*?displayProperty=nameWithType>, <xref:System.Double.Cos*?displayProperty=nameWithType>, <xref:System.Double.Exp*?displayProperty=nameWithType>, and <xref:System.Double.Pow*?displayProperty=nameWithType> call the underlying C runtime. Their exact results or valid input ranges can differ between operating systems, architectures, and runtime versions, and .NET doesn't guarantee correctly rounded results for them.

.NET also provides APIs with their own semantics, such as `Equals`, `CompareTo`, and the `Native` and `Estimate` variants. Don't infer their behavior or a universal error bound in units in the last place (ULPs) from IEEE 754. Check each API's reference for its accuracy and special-value guarantees.

`Native` and `Estimate` variants can avoid work needed to enforce a stricter numerical contract. For example, <xref:System.Double.ReciprocalEstimate*?displayProperty=nameWithType> permits an approximate reciprocal rather than requiring the correctly rounded division `1.0 / x`. Choose such a variant only when its permitted differences fit your algorithm. A more permissive contract doesn't guarantee a speedup on every target, so measure performance on the hardware you support.

Test documented special-value results independently from finite-result accuracy. For example, `double.Pow(x, 0.0)` returns `1.0` for every `x`, including NaN, and `double.Sqrt(-0.0)` returns `-0.0`. Permitted platform variation doesn't excuse a result that violates an API's documented NaN, infinity, or signed-zero behavior.

Reductions over many values can also vary. <xref:System.Numerics.Tensors.TensorPrimitives.Sum*?displayProperty=nameWithType> and similar vectorized methods can add elements in a different order than a simple loop, depending on the vector width that the hardware supports. Each order is valid, but the rounded result can differ. For more information about vectorization, see [Use SIMD and hardware intrinsics in .NET](simd.md).

## Test floating-point code

Choose an assertion that matches the guarantee of the operation under test:

- **Correctly rounded results**: For an API with that guarantee, assert equality with the correctly rounded reference result for the stored inputs and destination format. Test NaN with `IsNaN`; assert specific zero signs or NaN encodings only when the API's contract specifies them.
- **Approximate operations**: Transcendental functions, reductions, and algorithms that accumulate rounding need a tolerance. Combine a relative tolerance, which scales with the magnitude of the values, with an absolute tolerance, which handles results near zero.
- **Special values**: Test NaN, both infinities, both zeros, subnormal values, the largest finite value, and values near integer limits. Check NaN with `IsNaN` and negative zero with `IsNegative`, because `==` can't distinguish them.

Don't use <xref:System.Double.Epsilon?displayProperty=nameWithType> as a general-purpose tolerance. It's the smallest positive subnormal value, about 4.9 × 10<sup>-324</sup>, not a measure of relative precision. The machine epsilon, the distance from `1.0` to the next larger `double`, is 2<sup>-52</sup>.

:::code language="csharp" source="snippets/floating-point/csharp/Examples.cs" id="Tolerances":::
:::code language="vb" source="snippets/floating-point/vb/Examples.vb" id="Tolerances":::

The following method combines an absolute tolerance with a relative tolerance based on the larger magnitude. Both tolerances must be finite and nonnegative. It avoids overflow in the relative comparison, treats two NaNs as equal, requires matching infinities, and considers both zero signs equal. Change the NaN policy if your test requires a different result.

Choose tolerances based on the documented accuracy of the operation and the magnitude of the expected results.

:::code language="csharp" source="snippets/floating-point/csharp/Examples.cs" id="AreClose":::
:::code language="vb" source="snippets/floating-point/vb/Examples.vb" id="AreClose":::

## Format and parse values

In .NET Core 3.0 and later, `ToString()`, `ToString("G")`, and `ToString("R")` on a finite `float` or `double` use the fewest significant digits needed to round-trip to the same value in the same type, including the sign of zero. The choice between fixed-point and scientific notation follows the [general format rules](base-types/standard-numeric-format-strings.md#GFormatString), so the result doesn't necessarily have the fewest characters. For example, `10000000d.ToString("R", CultureInfo.InvariantCulture)` returns `10000000`, although `1E+7` parses to the same value.

The formatted result for a `float` can differ from the result for the same value widened to `double`:

:::code language="csharp" source="snippets/floating-point/csharp/Examples.cs" id="Formatting":::
:::code language="vb" source="snippets/floating-point/vb/Examples.vb" id="Formatting":::

Formatting and parsing use the current culture unless you pass a culture. Use <xref:System.Globalization.CultureInfo.InvariantCulture?displayProperty=nameWithType> for data that's stored, transmitted, or parsed by another program, because the decimal separator differs between cultures.

Text round-tripping isn't bitwise serialization. It doesn't preserve NaN payloads or every coefficient/exponent encoding of IEEE decimal values. Preserve the format's encoded bits when those distinctions matter.

### Choose a precision

Distinguish three digit counts:

- **Guaranteed decimal precision** counts significant decimal input digits that survive conversion to the type and back to the same number of decimal digits, provided the value stays within the normal range.
- **Round-trip digits** are sufficient to format any finite stored value and parse it back to the same numeric value in the same type. This bound applies when you start with a stored value, not when you truncate an arbitrary input string before parsing it.
- **Exact digits** count all significant decimal digits needed to describe the stored value without rounding. Exclude the sign, decimal point, exponent, leading zeros, and unnecessary trailing zeros.

These counts describe representation and text conversion, not the accuracy of an arbitrary computation.

| Type | Guaranteed decimal precision | Maximum round-trip digits | Maximum exact digits |
|---|---|---|---|
| `Half` | 3 | 5 | 21 |
| `BFloat16` | 2 | 4 | 96 |
| `float` | 6 | 9 | 112 |
| `double` | 15 | 17 | 767 |
| `Decimal32` | 7 | 7 | 7 |
| `Decimal64` | 16 | 16 | 16 |
| `Decimal128` | 34 | 34 | 34 |
| `decimal` | 28 | 29 | 29 |

Subnormal binary and IEEE decimal values have reduced precision. `System.Decimal` has 28 to 29 significant digits, subject to its scale and range limits, rather than an IEEE normal/subnormal distinction. For `NFloat`, use the `float` row on 32-bit platforms and the `double` row on 64-bit platforms.

The `G` precision specifier sets a maximum number of significant digits, not digits after the decimal point. For example, `G17` formats the `double` value `0.3` as `0.29999999999999999`, which already round-trips. `G99` exposes its full 54-digit exact value shown [earlier](#round-to-a-representable-value). Extra output digits describe the stored binary approximation; they don't recover the original decimal input or add computational precision.

`G99` isn't enough for every `float` or `double`. On current .NET, `G112` for `float` and `G767` for `double` suffice to expose every significant digit of any finite value. The exact-digit counts aren't output-length limits: signs, decimal points, exponents, and fixed-point leading zeros add characters. For example, `double.Epsilon` formats as `5E-324` with one significant digit, but its exact decimal significand has 751 digits.

For ordinary serialization, prefer a round-trippable representation with only the required significant digits rather than the much longer exact expansion.

### Understand format precision limits

The historic `G99` ceiling limits the standard format string, not the information in the floating-point value:

| Runtime version | Maximum standard precision specifier |
|---|---|
| .NET Framework, .NET Core, and .NET 5 | 99 |
| .NET 6 | 2,147,483,647 (`Int32.MaxValue`) |
| .NET 7 and later | 999,999,999 |

.NET Core 3.0 began honoring requested floating-point `G` precisions beyond the round-trip digit count. .NET 6 expanded the standard format syntax beyond 99, so formats such as `G112` and `G767` became available. Earlier versions interpret a format such as `G100` as a custom numeric format instead. .NET 7 introduced the current limit and rejects larger precision specifiers with a <xref:System.FormatException>.

Request only the output precision you need; a larger limit doesn't imply more numeric precision. For details, see [Standard numeric format strings](base-types/standard-numeric-format-strings.md), [Standard numeric format parsing precision (.NET 6)](../core/compatibility/core-libraries/6.0/numeric-format-parsing-handles-higher-precision.md), and [Maximum precision for numeric format strings (.NET 7)](../core/compatibility/core-libraries/7.0/max-precision-numeric-format-strings.md).

## See also

- [Numerics in .NET](numerics.md)
- [Floating-point numeric types (C# reference)](../csharp/language-reference/builtin-types/floating-point-numeric-types.md)
- [Generic math](generics/math.md)
- [Use SIMD and hardware intrinsics in .NET](simd.md)
- [Standard numeric format strings](base-types/standard-numeric-format-strings.md)
