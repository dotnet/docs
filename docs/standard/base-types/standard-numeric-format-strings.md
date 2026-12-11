---
title: Standard numeric format strings
description: In this article, learn to use standard numeric format strings to format common numeric types into text representations in .NET.
ms.date: 12/10/2026
ms.topic: reference
dev_langs:
  - "csharp"
  - "vb"
helpviewer_keywords:
  - "numeric format strings [.NET]"
  - "formatting [.NET], numbers"
  - "standard format strings, numeric"
  - "format strings"
  - "numbers [.NET], formatting"
  - "format specifiers, numeric"
  - "standard numeric format strings"
  - "formatting numbers [.NET]"
  - "format specifiers, standard numeric format strings"
---
# Standard numeric format strings

Standard numeric format strings are used to format common numeric types. A standard numeric format string takes the form *`[format specifier][precision specifier]`*, where:

- *Format specifier* is a single alphabetic character that specifies the type of number format, for example, currency or percent. Any numeric format string that contains more than one alphabetic character, including white space, is interpreted as a custom numeric format string. For more information, see [Custom numeric format strings](custom-numeric-format-strings.md).

- *Precision specifier* is an optional integer that affects the number of digits in the resulting string. In .NET 7 and later versions, the maximum precision value is 999,999,999.  In .NET 6, the maximum precision value is <xref:System.Int32.MaxValue?displayProperty=nameWithType>. In previous .NET versions, the precision can range from 0 to 99. The precision specifier controls the number of digits in the string representation of a number. It does not round the number itself. To perform a rounding operation, use the <xref:System.Math.Ceiling*?displayProperty=nameWithType>, <xref:System.Math.Floor*?displayProperty=nameWithType>, or <xref:System.Math.Round*?displayProperty=nameWithType> method.

  When *precision specifier* controls the number of fractional digits in the result string, the result string reflects a number that is rounded to a representable result nearest to the infinitely precise result. If there are two equally near representable results:
  - **On .NET Framework and .NET Core up to .NET Core 2.0**, the runtime selects the result with the greater least significant digit (that is, using <xref:System.MidpointRounding.AwayFromZero?displayProperty=nameWithType>).
  - **On .NET Core 2.1 and later**, the runtime selects the result with an even least significant digit (that is, using <xref:System.MidpointRounding.ToEven?displayProperty=nameWithType>).

  > [!NOTE]
  > The precision specifier determines the number of digits in the result string. To pad a result string with leading or trailing spaces, use the [composite formatting](composite-formatting.md) feature and define a *width component* in the format item.

Standard numeric format strings are supported by:

- Some overloads of the `ToString` method of all numeric types. For example, you can supply a numeric format string to the <xref:System.Int32.ToString%28System.String%29?displayProperty=nameWithType> and <xref:System.Int32.ToString%28System.String%2CSystem.IFormatProvider%29?displayProperty=nameWithType> methods.

- The `TryFormat` method of all numeric types, for example, <xref:System.Int32.TryFormat(System.Span{System.Char},System.Int32@,System.ReadOnlySpan{System.Char},System.IFormatProvider)?displayProperty=nameWithType> and <xref:System.Single.TryFormat(System.Span{System.Char},System.Int32@,System.ReadOnlySpan{System.Char},System.IFormatProvider)?displayProperty=nameWithType>.

- The .NET [composite formatting feature](composite-formatting.md), which is used by some `Write` and `WriteLine` methods of the <xref:System.Console> and <xref:System.IO.StreamWriter> classes, the <xref:System.String.Format*?displayProperty=nameWithType> method, and the <xref:System.Text.StringBuilder.AppendFormat*?displayProperty=nameWithType> method. The composite format feature allows you to include the string representation of multiple data items in a single string, to specify field width, and to align numbers in a field. For more information, see [Composite Formatting](composite-formatting.md).

- [Interpolated strings](../../csharp/language-reference/tokens/interpolated.md) in C# and Visual Basic, which provide a simplified syntax when compared to composite format strings.

> [!TIP]
> You can download the **Formatting Utility**, a .NET Core Windows Forms application that lets you apply format strings to either numeric or date and time values and displays the result string. Source code is available for [C#](/samples/dotnet/samples/windowsforms-formatting-utility-cs) and [Visual Basic](/samples/dotnet/samples/windowsforms-formatting-utility-vb).

## Standard format specifiers

The following table describes the standard numeric format specifiers and displays sample output produced by each format specifier. See the [Notes](#notes) section for additional information about using standard numeric format strings, and the [Code example](#code-example) section for a comprehensive illustration of their use.

> The result of a formatted string for a specific culture might differ from the following examples. Operating system settings, user settings, environment variables, and the .NET version you're using can all affect the format. For example, starting with .NET 5, .NET tries to unify cultural formats across platforms. For more information, see [.NET globalization and ICU](../../core/extensions/globalization-icu.md).

| Format specifier | Name | Description | Examples |
|------------------|------|-------------|----------|
| "B" or "b" | Binary | Result: A binary string.<br /><br /> Supported by: Integral types only (.NET 8+).<br /><br /> Precision specifier: Number of digits in the result string.<br /><br /> More information: [The Binary ("B") Format Specifier](#BFormatString). | 42 ("B")<br />-> 101010<br /><br /> 255 ("b16")<br />-> 0000000011111111 |
| "C" or "c" | Currency | Result: A currency value.<br /><br /> Supported by: All numeric types.<br /><br /> Precision specifier: Number of decimal digits.<br /><br /> Default precision specifier: Defined by <xref:System.Globalization.NumberFormatInfo.CurrencyDecimalDigits*?displayProperty=nameWithType>.<br /><br /> More information: [The Currency ("C") Format Specifier](#CFormatString). | 123.456 ("C", en-US)<br />-> \\$123.46<br /><br /> 123.456 ("C", fr-FR)<br />-> 123,46 &euro;<br /><br /> 123.456 ("C", ja-JP)<br />-> ¥123<br /><br /> -123.456 ("C3", en-US)<br />-> (\\$123.456)<br /><br /> -123.456 ("C3", fr-FR)<br />-> -123,456 &euro;<br /><br /> -123.456 ("C3", ja-JP)<br />-> -¥123.456 |
| "D" or "d" | Decimal | Result: Integer digits with optional negative sign.<br /><br /> Supported by: Integral types only.<br /><br /> Precision specifier: Minimum number of digits.<br /><br /> Default precision specifier: Minimum number of digits required.<br /><br /> More information: [The Decimal("D") Format Specifier](#DFormatString). | 1234 ("D")<br />-> 1234<br /><br /> -1234 ("D6")<br />-> -001234 |
| "E" or "e" | Exponential (scientific) | Result: Exponential notation.<br /><br /> Supported by: All numeric types.<br /><br /> Precision specifier: Number of decimal digits.<br /><br /> Default precision specifier: 6.<br /><br /> More information: [The Exponential ("E") Format Specifier](#EFormatString). | 1052.0329112756 ("E", en-US)<br />-> 1.052033E+003<br /><br /> 1052.0329112756 ("e", fr-FR)<br />-> 1,052033e+003<br /><br /> -1052.0329112756 ("e2", en-US)<br />-> -1.05e+003<br /><br /> -1052.0329112756 ("E2", fr-FR)<br />-> -1,05E+003 |
| "F" or "f" | Fixed-point | Result: Integral and decimal digits with optional negative sign.<br /><br /> Supported by: All numeric types.<br /><br /> Precision specifier: Number of decimal digits.<br /><br /> Default precision specifier: Defined by <xref:System.Globalization.NumberFormatInfo.NumberDecimalDigits*?displayProperty=nameWithType>.<br /><br /> More information: [The Fixed-Point ("F") Format Specifier](#FFormatString). | 1234.567 ("F", en-US)<br />-> 1234.57<br /><br /> 1234.567 ("F", de-DE)<br />-> 1234,57<br /><br /> 1234 ("F1", en-US)<br />-> 1234.0<br /><br /> 1234 ("F1", de-DE)<br />-> 1234,0<br /><br /> -1234.56 ("F4", en-US)<br />-> -1234.5600<br /><br /> -1234.56 ("F4", de-DE)<br />-> -1234,5600 |
| "G" or "g" | General | Result: Fixed-point or scientific notation.<br /><br /> Supported by: All numeric types.<br /><br /> Precision specifier: Number of significant digits.<br /><br /> Default precision specifier: Depends on numeric type.<br /><br /> More information: [The General ("G") Format Specifier](#GFormatString). | -123.456 ("G", en-US)<br />-> -123.456<br /><br /> -123.456 ("G", sv-SE)<br />-> -123,456<br /><br /> 123.4546 ("G4", en-US)<br />-> 123.5<br /><br /> 123.4546 ("G4", sv-SE)<br />-> 123,5<br /><br /> -1.234567890e-25 ("G", en-US)<br />-> -1.23456789E-25<br /><br /> -1.234567890e-25 ("G", sv-SE)<br />-> -1,23456789E-25 |
| "N" or "n" | Number | Result: Integral and decimal digits, group separators, and a decimal separator with optional negative sign.<br /><br /> Supported by: All numeric types.<br /><br /> Precision specifier: Desired number of decimal places.<br /><br /> Default precision specifier: Defined by <xref:System.Globalization.NumberFormatInfo.NumberDecimalDigits*?displayProperty=nameWithType>.<br /><br /> More information: [The Numeric ("N") Format Specifier](#NFormatString). | 1234.567 ("N", en-US)<br />-> 1,234.57<br /><br /> 1234.567 ("N", ru-RU)<br />-> 1 234,57<br /><br /> 1234 ("N1", en-US)<br />-> 1,234.0<br /><br /> 1234 ("N1", ru-RU)<br />-> 1 234,0<br /><br /> -1234.56 ("N3", en-US)<br />-> -1,234.560<br /><br /> -1234.56 ("N3", ru-RU)<br />-> -1 234,560 |
| "P" or "p" | Percent | Result: Number multiplied by 100 and displayed with a percent symbol.<br /><br /> Supported by: All numeric types.<br /><br /> Precision specifier: Desired number of decimal places.<br /><br /> Default precision specifier: Defined by  <xref:System.Globalization.NumberFormatInfo.PercentDecimalDigits*?displayProperty=nameWithType>.<br /><br /> More information: [The Percent ("P") Format Specifier](#PFormatString). | 1 ("P", en-US)<br />-> 100.00 %<br /><br /> 1 ("P", fr-FR)<br />-> 100,00 %<br /><br /> -0.39678 ("P1", en-US)<br />-> -39.7 %<br /><br /> -0.39678 ("P1", fr-FR)<br />-> -39,7 % |
| "R" or "r" | Round-trip | Result: A string that can round-trip to the same numeric value.<br /><br /> Supported by types including <xref:System.Half>, <xref:System.Single>, <xref:System.Double>, and <xref:System.Numerics.BigInteger>.<br /><br /> On .NET Core 3.0 and later, "R" uses the fewest significant digits needed to round-trip `float` and `double` values. On older runtimes, prefer "G17" for `double` and "G9" for `float`.<br /><br /> Precision specifier: Ignored for `Half`, `Single`, and `Double`; minimum number of digits for `BigInteger`.<br /><br /> More information: [The Round-trip ("R") Format Specifier](#RFormatString). | 123456789.12345678 ("R")<br />-> 123456789.12345678<br /><br /> -1234567890.12345678 ("R")<br />-> -1234567890.1234567 |
| "X" or "x" | Hexadecimal | Result: A hexadecimal string.<br /><br /> Supported by: Integral types only.<br /><br /> Precision specifier: Number of digits in the result string.<br /><br /> More information: [The Hexadecimal ("X") Format Specifier](#XFormatString). | 255 ("X")<br />-> FF<br /><br /> -1 ("x")<br />-> ff<br /><br /> 255 ("x4")<br />-> 00ff<br /><br /> -1 ("X4")<br />-> 00FF |
| Any other single character | Unknown specifier | Result: Throws a <xref:System.FormatException> at runtime. |  |

## Use standard numeric format strings

A standard numeric format string can be used to define the formatting of a numeric value in one of the following ways:

- It can be passed to the `TryFormat` method or an overload of the `ToString` method that has a `format` parameter. The following example formats a numeric value as a currency string in the current culture (in this case, the en-US culture).

  [!code-csharp[Formatting.Numeric.Standard#10](../../../samples/snippets/csharp/VS_Snippets_CLR/Formatting.Numeric.Standard/cs/standardusage1.cs#10)]
  [!code-vb[Formatting.Numeric.Standard#10](../../../samples/snippets/visualbasic/VS_Snippets_CLR/Formatting.Numeric.Standard/vb/standardusage1.vb#10)]

- It can be supplied as the `formatString` argument in a format item used with such methods as <xref:System.String.Format*?displayProperty=nameWithType>, <xref:System.Console.WriteLine*?displayProperty=nameWithType>, and <xref:System.Text.StringBuilder.AppendFormat*?displayProperty=nameWithType>. For more information, see [Composite Formatting](composite-formatting.md). The following example uses a format item to insert a currency value in a string.

  [!code-csharp[Formatting.Numeric.Standard#11](../../../samples/snippets/csharp/VS_Snippets_CLR/Formatting.Numeric.Standard/cs/standardusage1.cs#11)]
  [!code-vb[Formatting.Numeric.Standard#11](../../../samples/snippets/visualbasic/VS_Snippets_CLR/Formatting.Numeric.Standard/vb/standardusage1.vb#11)]

  Optionally, you can supply an `alignment` argument to specify the width of the numeric field and whether its value is right- or left-aligned. The following example left-aligns a currency value in a 28-character field, and it right-aligns a currency value in a 14-character field.

  [!code-csharp[Formatting.Numeric.Standard#12](../../../samples/snippets/csharp/VS_Snippets_CLR/Formatting.Numeric.Standard/cs/standardusage1.cs#12)]
  [!code-vb[Formatting.Numeric.Standard#12](../../../samples/snippets/visualbasic/VS_Snippets_CLR/Formatting.Numeric.Standard/vb/standardusage1.vb#12)]

- It can be supplied as the `formatString` argument in an interpolated expression item of an interpolated string. For more information, see the [String interpolation](../../csharp/language-reference/tokens/interpolated.md) article in the C# reference or the [Interpolated strings](../../visual-basic/programming-guide/language-features/strings/interpolated-strings.md) article in the Visual Basic reference.

The following sections provide detailed information about each of the standard numeric format strings.

<a name="BFormatString"></a>

## Binary format specifier (B)

The binary ("B") format specifier converts a number to a string of binary digits. This format is supported only for integral types and only on .NET 8+.

The precision specifier indicates the minimum number of digits desired in the resulting string. If required, the number is padded with zeros to its left to produce the number of digits given by the precision specifier.

For <xref:System.Numerics.BigInteger>, positive values always have a leading zero to distinguish them from negative values. This ensures the output round-trips to the original value when parsed. For instance, the number `3` converted with the format specifier `"B2"` is `"011"`. That's because the binary number `"11"` represents the negative value `-1`, as it is interpreted as a number with exactly `2` bits due to the `"B2"` format.

The result string is not affected by the formatting information of the current <xref:System.Globalization.NumberFormatInfo> object.

<a name="CFormatString"></a>

## Currency format specifier (C)

The "C" (or currency) format specifier converts a number to a string that represents a currency amount. The precision specifier indicates the desired number of decimal places in the result string. If the precision specifier is omitted, the default precision is defined by the <xref:System.Globalization.NumberFormatInfo.CurrencyDecimalDigits?displayProperty=nameWithType> property.

If the value to be formatted has more than the specified or default number of decimal places, the fractional value is rounded in the result string. If the value to the right of the number of specified decimal places is 5 or greater, the last digit in the result string is rounded away from zero.

The result string is affected by the formatting information of the current <xref:System.Globalization.NumberFormatInfo> object. The following table lists the <xref:System.Globalization.NumberFormatInfo> properties that control the formatting of the returned string.

|NumberFormatInfo property|Description|
|-------------------------------|-----------------|
|<xref:System.Globalization.NumberFormatInfo.CurrencyPositivePattern*>|Defines the placement of the currency symbol for positive values.|
|<xref:System.Globalization.NumberFormatInfo.CurrencyNegativePattern*>|Defines the placement of the currency symbol for negative values, and specifies whether the negative sign is represented by parentheses or the <xref:System.Globalization.NumberFormatInfo.NegativeSign> property.|
|<xref:System.Globalization.NumberFormatInfo.NegativeSign*>|Defines the negative sign used if <xref:System.Globalization.NumberFormatInfo.CurrencyNegativePattern*> indicates that parentheses are not used.|
|<xref:System.Globalization.NumberFormatInfo.CurrencySymbol*>|Defines the currency symbol.|
|<xref:System.Globalization.NumberFormatInfo.CurrencyDecimalDigits*>|Defines the default number of decimal digits in a currency value. This value can be overridden by using the precision specifier.|
|<xref:System.Globalization.NumberFormatInfo.CurrencyDecimalSeparator*>|Defines the string that separates integral and decimal digits.|
|<xref:System.Globalization.NumberFormatInfo.CurrencyGroupSeparator*>|Defines the string that separates groups of integral numbers.|
|<xref:System.Globalization.NumberFormatInfo.CurrencyGroupSizes*>|Defines the number of integer digits that appear in a group.|

The following example formats a <xref:System.Double> value with the currency format specifier:
[!code-csharp[Formatting.Numeric.Standard#1](../../../samples/snippets/csharp/VS_Snippets_CLR/Formatting.Numeric.Standard/cs/Standard.cs#1)]
[!code-vb[Formatting.Numeric.Standard#1](../../../samples/snippets/visualbasic/VS_Snippets_CLR/Formatting.Numeric.Standard/vb/Standard.vb#1)]

<a name="DFormatString"></a>

## Decimal format specifier (D)

The "D" (or decimal) format specifier converts a number to a string of decimal digits (0-9), prefixed by a minus sign if the number is negative. This format is supported only for integral types.

The precision specifier indicates the minimum number of digits desired in the resulting string. If required, the number is padded with zeros to its left to produce the number of digits given by the precision specifier. If no precision specifier is specified, the default is the minimum value required to represent the integer without leading zeros.

The result string is affected by the formatting information of the current <xref:System.Globalization.NumberFormatInfo> object. As the following table shows, a single property affects the formatting of the result string.

|NumberFormatInfo property|Description|
|-------------------------------|-----------------|
|<xref:System.Globalization.NumberFormatInfo.NegativeSign*>|Defines the string that indicates that a number is negative.|

The following example formats an <xref:System.Int32> value with the decimal format specifier.
[!code-csharp[Formatting.Numeric.Standard#2](../../../samples/snippets/csharp/VS_Snippets_CLR/Formatting.Numeric.Standard/cs/Standard.cs#2)]
[!code-vb[Formatting.Numeric.Standard#2](../../../samples/snippets/visualbasic/VS_Snippets_CLR/Formatting.Numeric.Standard/vb/Standard.vb#2)]

<a name="EFormatString"></a>

## Exponential format specifier (E)

The exponential ("E") format specifier converts a number to a string of the form "-d.ddd…E+ddd" or "-d.ddd…e+ddd", where each "d" indicates a digit (0-9). The string starts with a minus sign if the number is negative. Exactly one digit always precedes the decimal point.

The precision specifier indicates the desired number of digits after the decimal point. If the precision specifier is omitted, a default of six digits after the decimal point is used.

The case of the format specifier indicates whether to prefix the exponent with an "E" or an "e". The exponent always consists of a plus or minus sign and a minimum of three digits. The exponent is padded with zeros to meet this minimum, if required.

The result string is affected by the formatting information of the current <xref:System.Globalization.NumberFormatInfo> object. The following table lists the <xref:System.Globalization.NumberFormatInfo> properties that control the formatting of the returned string.

|NumberFormatInfo property|Description|
|-------------------------------|-----------------|
|<xref:System.Globalization.NumberFormatInfo.NegativeSign*>|Defines the string that indicates that a number is negative for both the coefficient and exponent.|
|<xref:System.Globalization.NumberFormatInfo.NumberDecimalSeparator*>|Defines the string that separates the integral digit from decimal digits in the coefficient.|
|<xref:System.Globalization.NumberFormatInfo.PositiveSign*>|Defines the string that indicates that an exponent is positive.|

The following example formats a <xref:System.Double> value with the exponential format specifier:
[!code-csharp[Formatting.Numeric.Standard#3](../../../samples/snippets/csharp/VS_Snippets_CLR/Formatting.Numeric.Standard/cs/Standard.cs#3)]
[!code-vb[Formatting.Numeric.Standard#3](../../../samples/snippets/visualbasic/VS_Snippets_CLR/Formatting.Numeric.Standard/vb/Standard.vb#3)]

<a name="FFormatString"></a>

## Fixed-point format specifier (F)

The fixed-point ("F") format specifier converts a number to a string of the form "-ddd.ddd…" where each "d" indicates a digit (0-9). The string starts with a minus sign if the number is negative.

The precision specifier indicates the desired number of decimal places. If the precision specifier is omitted, the current <xref:System.Globalization.NumberFormatInfo.NumberDecimalDigits?displayProperty=nameWithType> property supplies the numeric precision.

The result string is affected by the formatting information of the current <xref:System.Globalization.NumberFormatInfo> object. The following table lists the properties of the <xref:System.Globalization.NumberFormatInfo> object that control the formatting of the result string.

|NumberFormatInfo property|Description|
|-------------------------------|-----------------|
|<xref:System.Globalization.NumberFormatInfo.NegativeSign*>|Defines the string that indicates that a number is negative.|
|<xref:System.Globalization.NumberFormatInfo.NumberDecimalSeparator*>|Defines the string that separates integral digits from decimal digits.|
|<xref:System.Globalization.NumberFormatInfo.NumberDecimalDigits*>|Defines the default number of decimal digits. This value can be overridden by using the precision specifier.|

The following example formats a <xref:System.Double> and an <xref:System.Int32> value with the fixed-point format specifier:
[!code-csharp[Formatting.Numeric.Standard#4](../../../samples/snippets/csharp/VS_Snippets_CLR/Formatting.Numeric.Standard/cs/Standard.cs#4)]
[!code-vb[Formatting.Numeric.Standard#4](../../../samples/snippets/visualbasic/VS_Snippets_CLR/Formatting.Numeric.Standard/vb/Standard.vb#4)]

<a name="GFormatString"></a>

## General format specifier (G)

The general ("G") format specifier formats a number in fixed-point or scientific notation, depending on the type of the number and whether a precision specifier is present. The precision specifier defines the maximum number of significant digits that can appear in the result string. If the precision specifier is omitted or zero, the type of the number determines the default precision, as indicated in the following table.

|Numeric type                               | Default precision |
|-------------------------------------------|-------------------|
|<xref:System.Byte> or <xref:System.SByte>  |3 digits|
|<xref:System.Int16> or <xref:System.UInt16>|5 digits|
|<xref:System.Int32> or <xref:System.UInt32>|10 digits|
|<xref:System.Int64>                        |19 digits|
|<xref:System.UInt64>                       |20 digits|
|<xref:System.Numerics.BigInteger>          |Unlimited (same as ["R"](#RFormatString))|
|<xref:System.Half>                         |Smallest round-trippable number of digits to represent the number|
|<xref:System.Single>                       |Smallest round-trippable number of digits on .NET Core 3.0 and later; 7 digits on earlier runtimes|
|<xref:System.Double>                       |Smallest round-trippable number of digits on .NET Core 3.0 and later; 15 digits on earlier runtimes|
|<xref:System.Decimal>                      |Smallest round-trippable number of digits to represent the number|

Fixed-point notation is used if the exponent that would result from expressing the number in scientific notation is greater than -5 and less than the precision specifier; otherwise, scientific notation is used. The result contains a decimal point if required, and trailing zeros after the decimal point are omitted. If the precision specifier is present and the number of significant digits in the result exceeds the specified precision, the excess trailing digits are removed by rounding.

However, if the number is a <xref:System.Decimal> and the precision specifier is omitted, fixed-point notation is always used and trailing zeros are preserved.

If scientific notation is used, the exponent in the result is prefixed with "E" if the format specifier is "G", or "e" if the format specifier is "g". The exponent contains a minimum of two digits. This differs from the format for scientific notation that is produced by the exponential format specifier, which includes a minimum of three digits in the exponent.

For <xref:System.Double>, 17 significant decimal digits are sufficient to round-trip any finite `binary64` value, so "G17" preserves its numeric value when parsed back as a `Double`. For <xref:System.Single>, nine significant digits are sufficient, so "G9" preserves a finite `binary32` value. These counts describe text round-tripping, not the number of accurate decimal digits in a computation.

On .NET Framework and .NET Core versions earlier than 3.0, prefer "G17" and "G9" over ["R"](#RFormatString). On .NET Core 3.0 and later, default formatting, "G" without a precision specifier, and "R" use the fewest significant digits needed to round-trip a finite `Single` or `Double` value. For the distinction between numeric precision, round-trip digits, and exact decimal expansions, see [Choose a precision](../floating-point.md#choose-a-precision).

The result string is affected by the formatting information of the current <xref:System.Globalization.NumberFormatInfo> object. The following table lists the <xref:System.Globalization.NumberFormatInfo> properties that control the formatting of the result string.

|NumberFormatInfo property|Description|
|-------------------------------|-----------------|
|<xref:System.Globalization.NumberFormatInfo.NegativeSign*>|Defines the string that indicates that a number is negative.|
|<xref:System.Globalization.NumberFormatInfo.NumberDecimalSeparator*>|Defines the string that separates integral digits from decimal digits.|
|<xref:System.Globalization.NumberFormatInfo.PositiveSign*>|Defines the string that indicates that an exponent is positive.|

The following example formats assorted floating-point values with the general format specifier:
[!code-csharp[Formatting.Numeric.Standard#5](../../../samples/snippets/csharp/VS_Snippets_CLR/Formatting.Numeric.Standard/cs/Standard.cs#5)]
[!code-vb[Formatting.Numeric.Standard#5](../../../samples/snippets/visualbasic/VS_Snippets_CLR/Formatting.Numeric.Standard/vb/Standard.vb#5)]

<a name="NFormatString"></a>

## Numeric format specifier (N)

The numeric ("N") format specifier converts a number to a string of the form "-d,ddd,ddd.ddd…", where "-" indicates a negative number symbol if required, "d" indicates a digit (0-9), "," indicates a group separator, and "." indicates a decimal point symbol. The precision specifier indicates the desired number of digits after the decimal point. If the precision specifier is omitted, the number of decimal places is defined by the current <xref:System.Globalization.NumberFormatInfo.NumberDecimalDigits?displayProperty=nameWithType> property.

The result string is affected by the formatting information of the current <xref:System.Globalization.NumberFormatInfo> object. The following table lists the <xref:System.Globalization.NumberFormatInfo> properties that control the formatting of the result string.

|NumberFormatInfo property|Description|
|-------------------------------|-----------------|
|<xref:System.Globalization.NumberFormatInfo.NegativeSign*>|Defines the string that indicates that a number is negative.|
|<xref:System.Globalization.NumberFormatInfo.NumberNegativePattern*>|Defines the format of negative values, and specifies whether the negative sign is represented by parentheses or the <xref:System.Globalization.NumberFormatInfo.NegativeSign> property.|
|<xref:System.Globalization.NumberFormatInfo.NumberGroupSizes*>|Defines the number of integral digits that appear between group separators.|
|<xref:System.Globalization.NumberFormatInfo.NumberGroupSeparator*>|Defines the string that separates groups of integral numbers.|
|<xref:System.Globalization.NumberFormatInfo.NumberDecimalSeparator*>|Defines the string that separates integral and decimal digits.|
|<xref:System.Globalization.NumberFormatInfo.NumberDecimalDigits*>|Defines the default number of decimal digits. This value can be overridden by using a precision specifier.|

The following example formats assorted floating-point values with the number format specifier:
[!code-csharp[Formatting.Numeric.Standard#6](../../../samples/snippets/csharp/VS_Snippets_CLR/Formatting.Numeric.Standard/cs/Standard.cs#6)]
[!code-vb[Formatting.Numeric.Standard#6](../../../samples/snippets/visualbasic/VS_Snippets_CLR/Formatting.Numeric.Standard/vb/Standard.vb#6)]

<a name="PFormatString"></a>

## Percent format specifier (P)

The percent ("P") format specifier multiplies a number by 100 and converts it to a string that represents a percentage. The precision specifier indicates the desired number of decimal places. If the precision specifier is omitted, the default numeric precision supplied by the current <xref:System.Globalization.NumberFormatInfo.PercentDecimalDigits> property is used.

The following table lists the <xref:System.Globalization.NumberFormatInfo> properties that control the formatting of the returned string.

|NumberFormatInfo property|Description|
|-------------------------------|-----------------|
|<xref:System.Globalization.NumberFormatInfo.PercentPositivePattern*>|Defines the placement of the percent symbol for positive values.|
|<xref:System.Globalization.NumberFormatInfo.PercentNegativePattern*>|Defines the placement of the percent symbol and the negative symbol for negative values.|
|<xref:System.Globalization.NumberFormatInfo.NegativeSign*>|Defines the string that indicates that a number is negative.|
|<xref:System.Globalization.NumberFormatInfo.PercentSymbol*>|Defines the percent symbol.|
|<xref:System.Globalization.NumberFormatInfo.PercentDecimalDigits*>|Defines the default number of decimal digits in a percentage value. This value can be overridden by using the precision specifier.|
|<xref:System.Globalization.NumberFormatInfo.PercentDecimalSeparator*>|Defines the string that separates integral and decimal digits.|
|<xref:System.Globalization.NumberFormatInfo.PercentGroupSeparator*>|Defines the string that separates groups of integral numbers.|
|<xref:System.Globalization.NumberFormatInfo.PercentGroupSizes*>|Defines the number of integer digits that appear in a group.|

The following example formats floating-point values with the percent format specifier:
[!code-csharp[Formatting.Numeric.Standard#7](../../../samples/snippets/csharp/VS_Snippets_CLR/Formatting.Numeric.Standard/cs/Standard.cs#7)]
[!code-vb[Formatting.Numeric.Standard#7](../../../samples/snippets/visualbasic/VS_Snippets_CLR/Formatting.Numeric.Standard/vb/Standard.vb#7)]

<a name="RFormatString"></a>

## Round-trip format specifier (R)

The round-trip ("R") format specifier produces text intended to parse back to the same numeric value. Types that support this format include <xref:System.Half>, <xref:System.Single>, <xref:System.Double>, and <xref:System.Numerics.BigInteger>. Numeric round-tripping doesn't preserve NaN payload bits or every encoding of the same value.

On .NET Core 3.0 and later, default formatting, "G" without a precision specifier, and "R" use the fewest significant digits needed to round-trip a finite `Single` or `Double` value, including the sign of zero. Fixed-point or scientific notation follows the [general format rules](#GFormatString), so the result doesn't necessarily have the fewest characters.

On .NET Framework and .NET Core versions earlier than 3.0, "R" fails to round-trip some `Double` values and can cost more than an explicit precision. On those runtimes, prefer ["G17"](#GFormatString) for `Double` and ["G9"](#GFormatString) for `Single`.

When you format a <xref:System.Numerics.BigInteger> value with "R", the result contains all of its significant digits. The precision specifier sets the minimum number of digits, with leading zeros added if necessary. A smaller precision never truncates the value. For example, the `BigInteger` value `42` with `R5` formats as `00042`.

For `Half`, `Single`, and `Double`, the precision specifier is ignored.

The result string is affected by the formatting information of the current <xref:System.Globalization.NumberFormatInfo> object. The following table lists the <xref:System.Globalization.NumberFormatInfo> properties that control the formatting of the result string.

|NumberFormatInfo property|Description|
|-------------------------------|-----------------|
|<xref:System.Globalization.NumberFormatInfo.NegativeSign*>|Defines the string that indicates that a number is negative.|
|<xref:System.Globalization.NumberFormatInfo.NumberDecimalSeparator*>|Defines the string that separates integral digits from decimal digits.|
|<xref:System.Globalization.NumberFormatInfo.PositiveSign*>|Defines the string that indicates that an exponent is positive.|

The following example formats a <xref:System.Numerics.BigInteger> value with the round-trip format specifier.
[!code-csharp[R format specifier with a BigInteger](../../../samples/snippets/standard/base-types/format-strings/biginteger-r.cs)]
[!code-vb[R format specifier with a BigInteger](../../../samples/snippets/standard/base-types/format-strings/biginteger-r.vb)]

> [!IMPORTANT]
> On .NET Framework and .NET Core versions earlier than 3.0, some <xref:System.Double> values formatted with "R" don't round-trip when code is compiled with `/platform:x64` or `/platform:anycpu` and runs on a 64-bit system. This limitation doesn't apply to .NET Core 3.0 or later.

For the older-runtime workaround, use "G17". The following example illustrates the historical "R" failure and the "G17" workaround. On current .NET, both formats round-trip the original value:

[!code-csharp[System.Double.ToString#5](../../../samples/snippets/csharp/VS_Snippets_CLR_System/system.Double.ToString/cs/roundtripex1.cs#RoundTrip)]
[!code-vb[System.Double.ToString#5](../../../samples/snippets/visualbasic/VS_Snippets_CLR_System/system.Double.ToString/vb/roundtripex1.vb#5)]

<a name="XFormatString"></a>

## Hexadecimal format specifier (X)

The hexadecimal ("X") format specifier converts a number to a string of hexadecimal digits. The case of the format specifier indicates whether to use uppercase or lowercase characters for hexadecimal digits that are greater than 9. For example, use "X" to produce "ABCDEF", and "x" to produce "abcdef". This format is supported only for integral types.

The precision specifier indicates the minimum number of digits desired in the resulting string. If required, the number is padded with zeros to its left to produce the number of digits given by the precision specifier.

For <xref:System.Numerics.BigInteger>, positive values always have a leading zero to distinguish them from negative values. This ensures the output round-trips to the original value when parsed. For example, the number `F` converted with the format specifier `"X1"` is `0F` because the hexadecimal number `F` represents the negative value `-1`.

The result string is not affected by the formatting information of the current <xref:System.Globalization.NumberFormatInfo> object.

The following example formats <xref:System.Int32> values with the hexadecimal format specifier.
[!code-csharp[Formatting.Numeric.Standard#9](../../../samples/snippets/csharp/VS_Snippets_CLR/Formatting.Numeric.Standard/cs/Standard.cs#9)]
[!code-vb[Formatting.Numeric.Standard#9](../../../samples/snippets/visualbasic/VS_Snippets_CLR/Formatting.Numeric.Standard/vb/Standard.vb#9)]

## Notes

This section contains additional information about using standard numeric format strings.

### Control Panel settings

The settings in the **Regional and Language Options** item in Control Panel influence the result string produced by a formatting operation. Those settings are used to initialize the <xref:System.Globalization.NumberFormatInfo> object associated with the current culture, which provides values used to govern formatting. Computers that use different settings generate different result strings.

In addition, if the <xref:System.Globalization.CultureInfo.%23ctor%28System.String%29> constructor is used to instantiate a new <xref:System.Globalization.CultureInfo> object that represents the same culture as the current system culture, any customizations established by the **Regional and Language Options** item in Control Panel will be applied to the new <xref:System.Globalization.CultureInfo> object. You can use the <xref:System.Globalization.CultureInfo.%23ctor%28System.String%2CSystem.Boolean%29> constructor to create a <xref:System.Globalization.CultureInfo> object that does not reflect a system's customizations.

### NumberFormatInfo properties

Formatting is influenced by the properties of the current <xref:System.Globalization.NumberFormatInfo> object, which is provided implicitly by the current culture or explicitly by the <xref:System.IFormatProvider> parameter of the method that invokes formatting. Specify a <xref:System.Globalization.NumberFormatInfo> or <xref:System.Globalization.CultureInfo> object for that parameter.

> [!NOTE]
> For information about customizing the patterns or strings used in formatting numeric values, see the <xref:System.Globalization.NumberFormatInfo> class topic.

### Integral and floating-point numeric types

Some descriptions of standard numeric format specifiers refer to integral or floating-point numeric types. The integral numeric types are <xref:System.Byte>, <xref:System.SByte>, <xref:System.Int16>, <xref:System.Int32>, <xref:System.Int64>, <xref:System.UInt16>, <xref:System.UInt32>, <xref:System.UInt64>, and <xref:System.Numerics.BigInteger>. The floating-point numeric types are <xref:System.Decimal>, <xref:System.Half>, <xref:System.Single>, and <xref:System.Double>.

### Floating-point infinities and NaN

Regardless of the format string, if the value of a <xref:System.Half>, <xref:System.Single>, or <xref:System.Double> floating-point type is positive infinity, negative infinity, or not a number (NaN), the formatted string is the value of the respective <xref:System.Globalization.NumberFormatInfo.PositiveInfinitySymbol*>, <xref:System.Globalization.NumberFormatInfo.NegativeInfinitySymbol*>, or <xref:System.Globalization.NumberFormatInfo.NaNSymbol> property that is specified by the currently applicable <xref:System.Globalization.NumberFormatInfo> object.

## Code example

The following example formats an integral and a floating-point numeric value using the en-US culture and all the standard numeric format specifiers. This example uses two particular numeric types (<xref:System.Double> and <xref:System.Int32>), but would yield similar results for any of the other numeric base types (<xref:System.Byte>, <xref:System.SByte>, <xref:System.Int16>, <xref:System.Int32>, <xref:System.Int64>, <xref:System.UInt16>, <xref:System.UInt32>, <xref:System.UInt64>, <xref:System.Numerics.BigInteger>, <xref:System.Decimal>, <xref:System.Half>, and <xref:System.Single>).

[!code-csharp[system.x.tostring-and-culture#1](../../../samples/snippets/csharp/VS_Snippets_CLR_System/system.X.ToString-and-Culture/cs/xts.cs#FinalExample)]
[!code-vb[system.x.tostring-and-culture#1](../../../samples/snippets/visualbasic/VS_Snippets_CLR_System/system.X.ToString-and-Culture/vb/xts.vb#1)]

## See also

- <xref:System.Globalization.NumberFormatInfo>
- [Custom Numeric Format Strings](custom-numeric-format-strings.md)
- [Formatting Types](formatting-types.md)
- [How to: Pad a Number with Leading Zeros](how-to-pad-a-number-with-leading-zeros.md)
- [Composite Formatting](composite-formatting.md)
- [Sample: .NET Core WinForms Formatting Utility (C#)](/samples/dotnet/samples/windowsforms-formatting-utility-cs)
- [Sample: .NET Core WinForms Formatting Utility (Visual Basic)](/samples/dotnet/samples/windowsforms-formatting-utility-vb)
