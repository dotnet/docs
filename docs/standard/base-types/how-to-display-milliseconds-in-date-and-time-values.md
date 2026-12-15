---
title: "How to: Display Milliseconds in Date and Time Values"
description: In this article, learn how to include a date and time's millisecond component in formatted date and time strings in .NET.
ms.date: 12/03/2026
ms.custom: devdivchpfy22
dev_langs:
  - "csharp"
  - "vb"
helpviewer_keywords:
  - "DateTime.ToString method"
  - "displaying date and time data"
  - "time [.NET], milliseconds"
  - "dates [.NET], milliseconds"
  - "milliseconds [.NET]"
ms.assetid: ae1a0610-90b9-4877-8eb6-4e30bc5e00cf
---
# How to: Display milliseconds in date and time values

The default date and time formatting methods, such as <xref:System.DateTime.ToString?displayProperty=nameWithType>, include the hours, minutes, and seconds of a time value but exclude its milliseconds component. This article shows how to include a date and time's millisecond component in formatted date and time strings.

## To display the millisecond component of a DateTime value

1. If you're working with the string representation of a date, convert it to a <xref:System.DateTime> or a <xref:System.DateTimeOffset> value by using the static <xref:System.DateTime.Parse%28System.String%29?displayProperty=nameWithType> or <xref:System.DateTimeOffset.Parse%28System.String%29?displayProperty=nameWithType> method.

1. To extract the string representation of a time's millisecond component, call the date and time value's <xref:System.DateTime.ToString%28System.String%29?displayProperty=nameWithType> or <xref:System.DateTimeOffset.ToString*> method, and pass the `fff` or `FFF` custom format pattern alone or with other custom format specifiers as the `format` parameter.

> [!TIP]
> The <xref:System.Globalization.NumberFormatInfo.NumberDecimalSeparator?displayProperty=fullName> property specifies the millisecond separator.

## Example

The example displays the millisecond component of a <xref:System.DateTime> and a <xref:System.DateTimeOffset> value to the console, alone and included in a longer date and time string.

:::code language="csharp" source="snippets/how-to-display-milliseconds-in-date-and-time-values/csharp/Program.cs" id="Main":::
:::code language="vb" source="snippets/how-to-display-milliseconds-in-date-and-time-values/vb/Program.vb" id="Main":::

The `fff` format pattern includes any trailing zeros in the millisecond value. The `FFF` format pattern suppresses them. The following example illustrates the difference:

:::code language="csharp" source="snippets/how-to-display-milliseconds-in-date-and-time-values/csharp/Program.cs" id="TrailingZero":::
:::code language="vb" source="snippets/how-to-display-milliseconds-in-date-and-time-values/vb/Program.vb" id="TrailingZero":::

A problem with defining a complete custom format specifier that includes the millisecond component of a date and time is that it defines a hard-coded format that might not correspond to the arrangement of time elements in the application's current culture. A better alternative is to retrieve one of the date and time display patterns defined by the current culture's <xref:System.Globalization.DateTimeFormatInfo> object and modify it to include milliseconds. The example also illustrates this approach. It retrieves the current culture's full date and time pattern from the <xref:System.Globalization.DateTimeFormatInfo.FullDateTimePattern?displayProperty=nameWithType> property, escapes each character of the current culture's decimal separator so characters such as `'` or `\` remain valid literal characters, and inserts the decimal separator followed by `fff`. The example scans the pattern from left to right, copies quoted and backslash-escaped literal text unchanged, and appends milliseconds after each seconds specifier (`s` or `ss`). This approach works for cultures that use periods, spaces, or words rather than colons as time separators, and it doesn't treat a literal `s`, such as the `'s'` suffix in some French patterns, as a seconds specifier. For customized patterns, the helper leaves patterns without an unquoted `s` specifier or patterns that already include an unquoted `f` or `F` fractional-seconds specifier unchanged.

You can also use a custom format specifier to display a fractional part of seconds other than milliseconds. For example, the `f` or `F` custom format specifier displays tenths of a second, the `ff` or `FF` custom format specifier displays hundredths of a second, and the `ffff` or `FFFF` custom format specifier displays ten-thousandths of a second. Fractional parts of a millisecond are truncated instead of rounded in the returned string. These format specifiers are used in the following example:

:::code language="csharp" source="snippets/how-to-display-milliseconds-in-date-and-time-values/csharp/Program.cs" id="Fraction":::
:::code language="vb" source="snippets/how-to-display-milliseconds-in-date-and-time-values/vb/Program.vb" id="Fraction":::

> [!NOTE]
> It's possible to display very small fractional units of a second, such as ten-thousandths of a second or hundred-thousandths of a second. However, these values might not be meaningful. The precision of a date and time value depends on the resolution of the operating system clock. For more information, see the API your operating system uses:
>
> - Windows 7: [GetSystemTimeAsFileTime](/windows/win32/api/sysinfoapi/nf-sysinfoapi-GetSystemTimeAsFileTime)
> - Windows 8 and above: [GetSystemTimePreciseAsFileTime](/windows/win32/api/sysinfoapi/nf-sysinfoapi-getsystemtimepreciseasfiletime)
> - Linux and macOS: [clock_gettime](https://linux.die.net/man/3/clock_gettime)

## See also

- <xref:System.Globalization.DateTimeFormatInfo>
- [Custom date and time format strings](custom-date-and-time-format-strings.md)
