---
description: "Learn more about: Numerics in .NET"
title: "Numerics in .NET"
titleSuffix: ""
ms.date: 11/12/2026
ai-usage: ai-assisted
helpviewer_keywords:
  - "SIMD"
  - "System.Numerics.Vectors"
  - "vectors"
  - "scientific computing"
  - "Complex"
  - "numerics"
  - "BigInteger"
ms.assetid: dfebc18e-acde-4510-9fa7-9a0f4aa3bd11
---
# Numerics in .NET

.NET provides a range of numeric integer and floating-point primitives, as well as:

- <xref:System.Half?displayProperty=nameWithType>, which represents a half-precision floating-point number.
- <xref:System.Decimal?displayProperty=nameWithType>, which represents a decimal floating-point number.
- <xref:System.Numerics.BigInteger?displayProperty=nameWithType>, which is an integral type with no theoretical upper or lower bound.
- <xref:System.Numerics.Complex?displayProperty=nameWithType>, which represents complex numbers.
- A set of SIMD-enabled types in the <xref:System.Numerics> namespace.

## Integer types

.NET supports both signed and unsigned 8-bit, 16-bit, 32-bit, 64-bit, and 128-bit integer types, which are listed in the following tables.

**Signed integer types**

|Type|Size (in bytes)|Minimum value|Maximum value|
|----------|--------------------|-------------------|-------------------|
|<xref:System.Int16?displayProperty=nameWithType>|2|-32,768|32,767|
|<xref:System.Int32?displayProperty=nameWithType>|4|-2,147,483,648|2,147,483,647|
|<xref:System.Int64?displayProperty=nameWithType>|8|-9,223,372,036,854,775,808|9,223,372,036,854,775,807|
|<xref:System.Int128?displayProperty=nameWithType>|16|−170,141,183,460,469,231,731,687,303,715,884,105,728|170,141,183,460,469,231,731,687,303,715,884,105,727|
|<xref:System.SByte?displayProperty=nameWithType>|1|-128|127|
|<xref:System.IntPtr?displayProperty=nameWithType> (in 32-bit process)|4|-2,147,483,648|2,147,483,647|
|<xref:System.IntPtr?displayProperty=nameWithType> (in 64-bit process)|8|-9,223,372,036,854,775,808|9,223,372,036,854,775,807|

**Unsigned integer types**

|Type|Size (in bytes)|Minimum value|Maximum value|
|----------|--------------------|-------------------|-------------------|
|<xref:System.Byte?displayProperty=nameWithType>|1|0|255|
|<xref:System.UInt16?displayProperty=nameWithType>|2|0|65,535|
|<xref:System.UInt32?displayProperty=nameWithType>|4|0|4,294,967,295|
|<xref:System.UInt64?displayProperty=nameWithType>|8|0|18,446,744,073,709,551,615|
|<xref:System.UInt128?displayProperty=nameWithType>|16|0|340,282,366,920,938,463,463,374,607,431,768,211,455|
|<xref:System.UIntPtr?displayProperty=nameWithType> (in 32-bit process)|4|0|4,294,967,295|
|<xref:System.UIntPtr?displayProperty=nameWithType> (in 64-bit process)|8|0|18,446,744,073,709,551,615|

Each integer type supports a set of standard arithmetic operators. In .NET 7 and later, prefer static members on the integer type, such as `int.Abs` and `int.Clamp`, for additional operations.

You can also work with the individual bits in an integer value by using the <xref:System.BitConverter?displayProperty=nameWithType> class.

> [!NOTE]
> The unsigned integer types are not CLS-compliant. For more information, see [Language independence and language-independent components](language-independence.md).

## BigInteger

The <xref:System.Numerics.BigInteger?displayProperty=nameWithType> structure is an immutable type that represents an arbitrarily large integer whose value in theory has no upper or lower bounds. The methods of the <xref:System.Numerics.BigInteger> type closely parallel those of the other integral types.

## Floating-point types

.NET includes the following floating-point types:

| Type                                               | Size (in bytes) | Approximate range         | Primitive? | Notes                |
|----------------------------------------------------|-----------------|---------------------------|------------|----------------------|
| <xref:System.Half?displayProperty=nameWithType>    | 2               | ±65504                    | No         | Introduced in .NET 5 |
| <xref:System.Numerics.BFloat16?displayProperty=nameWithType> | 2     | ±3.39 x 10<sup>38</sup>   | No         | Introduced in .NET 11 |
| <xref:System.Single?displayProperty=nameWithType>  | 4               | ±3.4 x 10<sup>38</sup>    | Yes        |                      |
| <xref:System.Double?displayProperty=nameWithType>  | 8               | ±1.7 × 10<sup>308</sup>   | Yes        |                      |
| <xref:System.Runtime.InteropServices.NFloat?displayProperty=nameWithType> | 4 or 8 | Same as `Single` or `Double` | No | Platform-sized. Introduced in .NET 6 |
| <xref:System.Numerics.Decimal32?displayProperty=nameWithType> | 4    | ±1.0 x 10<sup>97</sup>    | No         | IEEE 754 decimal. Introduced in .NET 11 |
| <xref:System.Numerics.Decimal64?displayProperty=nameWithType> | 8    | ±1.0 x 10<sup>385</sup>   | No         | IEEE 754 decimal. Introduced in .NET 11 |
| <xref:System.Numerics.Decimal128?displayProperty=nameWithType> | 16  | ±1.0 x 10<sup>6145</sup>  | No         | IEEE 754 decimal. Introduced in .NET 11 |
| <xref:System.Decimal?displayProperty=nameWithType> | 16              | ±7.9228 x 10<sup>28</sup> | No         | Not an IEEE 754 type |

The <xref:System.Half>, <xref:System.Numerics.BFloat16>, <xref:System.Single>, <xref:System.Double>, and <xref:System.Runtime.InteropServices.NFloat> types, and the IEEE 754 decimal types, support special values that represent not-a-number and infinity. For example, the <xref:System.Double> type provides the following values: <xref:System.Double.NaN?displayProperty=nameWithType>, <xref:System.Double.NegativeInfinity?displayProperty=nameWithType>, and <xref:System.Double.PositiveInfinity?displayProperty=nameWithType>. You use the <xref:System.Double.IsNaN*?displayProperty=nameWithType>, <xref:System.Double.IsInfinity*?displayProperty=nameWithType>, <xref:System.Double.IsPositiveInfinity*?displayProperty=nameWithType>, and <xref:System.Double.IsNegativeInfinity*?displayProperty=nameWithType> methods to test for these special values.

Each floating-point type supports a set of standard arithmetic operators. In .NET 7 and later, prefer mathematical functions on the relevant type, such as <xref:System.Double.Sqrt*?displayProperty=nameWithType> and <xref:System.Single.Sin*?displayProperty=nameWithType>. New math APIs are exposed on the numeric types, while the legacy <xref:System.Math> and <xref:System.MathF> classes remain available for compatibility.

You can also work with the individual bits in <xref:System.Double>, <xref:System.Single>, and <xref:System.Half> values by using the <xref:System.BitConverter?displayProperty=nameWithType> class. The <xref:System.Decimal?displayProperty=nameWithType> structure has its own methods, <xref:System.Decimal.GetBits*?displayProperty=nameWithType> and <xref:System.Decimal.%23ctor%28System.Int32%5B%5D%29>, for working with a decimal value's individual bits, as well as its own set of methods for performing some additional mathematical operations.

Binary floating-point types such as <xref:System.Double>, <xref:System.Single>, and <xref:System.Half> can't represent most decimal fractions, such as 0.1, exactly. Use them for measured or computed quantities, such as physical, scientific, and graphics values, where a correctly rounded binary result is appropriate. Use the <xref:System.Decimal?displayProperty=nameWithType> type for values that must be represented exactly in base 10, such as currency amounts.

> [!NOTE]
> The <xref:System.Decimal> type doesn't eliminate the need for rounding. It represents base-10 fractions exactly, but results such as `1m / 3m` are still rounded.

For information about rounding, special values, comparison, conversion, and testing, see [Work with IEEE 754 floating-point in .NET](floating-point.md).

## Complex

The <xref:System.Numerics.Complex?displayProperty=nameWithType> structure represents a complex number, that is, a number with a real number part and an imaginary number part. It supports a standard set of arithmetic, equality, explicit and implicit conversion operators, as well as mathematical, algebraic, and trigonometric methods. Complex numbers have no natural ordering, so `Complex` doesn't provide comparison operators.

Starting with .NET 11, the generic [`Complex<T>`](xref:System.Numerics.Complex`1) structure supports component types that implement both [`IFloatingPointIeee754<T>`](xref:System.Numerics.IFloatingPointIeee754`1) and [`IMinMaxValue<T>`](xref:System.Numerics.IMinMaxValue`1), such as `float` or `Half`. For guidance about component precision, generic constraints, and comparisons, see [Work with complex numbers](floating-point.md#work-with-complex-numbers).

In .NET 11 and later, both complex types follow C23 Annex G for results involving infinities, NaNs, and signed zeros. For more information, see [System.Numerics.Complex special-value results now follow C23 Annex G](../core/compatibility/core-libraries/11/complex-annex-g-special-values.md).

## SIMD-enabled types

The <xref:System.Numerics> namespace includes a set of .NET SIMD-enabled types. SIMD (Single Instruction Multiple Data) operations can be parallelized at the hardware level. That increases the throughput of the vectorized computations, which are common in mathematical, scientific, and graphics apps.

The .NET SIMD-enabled types include the following:

- The <xref:System.Numerics.Vector2>, <xref:System.Numerics.Vector3>, and <xref:System.Numerics.Vector4> types, which represent vectors with 2, 3, and 4 <xref:System.Single> values.

- Two matrix types, <xref:System.Numerics.Matrix3x2>, which represents a 3x2 matrix, and <xref:System.Numerics.Matrix4x4>, which represents a 4x4 matrix.

- The <xref:System.Numerics.Plane> type, which represents a plane in three-dimensional space.

- The <xref:System.Numerics.Quaternion> type, which represents a vector that is used to encode three-dimensional physical rotations.

- The <xref:System.Numerics.Vector`1> type, which represents a vector of a specified numeric type and provides a broad set of operators that benefit from SIMD support. The count of a <xref:System.Numerics.Vector`1> instance is fixed, but its value <xref:System.Numerics.Vector`1.Count*?displayProperty=nameWithType> depends on the CPU of the machine, on which code is executed.

  > [!NOTE]
  > The <xref:System.Numerics.Vector`1> type is included with .NET Core and .NET 5+, but not .NET Framework. If you're using .NET Framework, install the [System.Numerics.Vectors](https://www.nuget.org/packages/System.Numerics.Vectors) NuGet package to get access to this type.

The SIMD-enabled types are implemented in such a way that they can be used with non-SIMD-enabled hardware or JIT compilers. To take advantage of SIMD instructions, your 64-bit apps must be run by the runtime that uses the RyuJIT compiler, which is included in .NET Core and in .NET Framework 4.6 and later versions. It adds SIMD support when targeting 64-bit processors.

For more information, see [Use SIMD-accelerated numeric types](simd.md).

## Tensors

The [System.Numerics.Tensors](https://www.nuget.org/packages/System.Numerics.Tensors) package provides multidimensional tensor types and operations over spans. For shape and stride conventions, supported overlapping operations, and differences from NumPy, see [Tensor shapes, storage, and NumPy differences](tensor-shapes-and-storage.md).

## See also

- [Standard numeric format strings](base-types/standard-numeric-format-strings.md)
- [Floating-point numeric types in C#](../csharp/language-reference/builtin-types/floating-point-numeric-types.md)
