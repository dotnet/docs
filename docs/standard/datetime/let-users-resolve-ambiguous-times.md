---
description: "Learn more about: How to: Let users resolve ambiguous times"
title: "How to: Let users resolve ambiguous times"
ms.date: "04/10/2017"
helpviewer_keywords:
  - "time zones [.NET], ambiguous time"
  - "ambiguous time [.NET]"
ms.topic: how-to
---
# How to: Let users resolve ambiguous times

An ambiguous time is a time that maps to more than one Coordinated Universal Time (UTC). It occurs when the clock time is adjusted back in time, such as during the transition from a time zone's daylight saving time to its standard time. When handling an ambiguous time, you can do one of the following:

- If the ambiguous time is an item of data entered by the user, you can leave it to the user to resolve the ambiguity.

- Make an assumption about how the time maps to UTC. For example, you can assume that an ambiguous time is always expressed in the time zone's standard time.

This topic shows how to let a user resolve an ambiguous time.

### To let a user resolve an ambiguous time

1. Ask the user for a local date and time without a UTC offset. Check that the parsed <xref:System.DateTime> has a <xref:System.DateTime.Kind> of <xref:System.DateTimeKind.Unspecified?displayProperty=nameWithType>.

2. Use <xref:System.TimeZoneInfo.IsInvalidTime*> to reject times that the clock skipped when it moved forward. Then call <xref:System.TimeZoneInfo.IsAmbiguousTime*> to check whether the time occurs twice.

3. If the time is ambiguous, call the <xref:System.TimeZoneInfo.GetAmbiguousTimeOffsets*> method to retrieve an array of <xref:System.TimeSpan> objects. Each element in the array contains a UTC offset that the ambiguous time can map to.

4. Create a <xref:System.DateTimeOffset> for each offset and show the user the corresponding UTC time. Ask the user to select an occurrence.

5. Use the selected offset and the original clock time to create a <xref:System.DateTimeOffset>. Its <xref:System.DateTimeOffset.UtcDateTime> property gives you the UTC time.

## Example

The following example prompts the user to enter a date and time and, if it is ambiguous, lets the user select the UTC time that the ambiguous time maps to.

[!code-csharp[System.TimeZone2.Concepts#11](./snippets/timezone-concepts/TimeZone2Concepts.cs#11)]
[!code-vb[System.TimeZone2.Concepts#11](../../../samples/snippets/visualbasic/VS_Snippets_CLR_System/system.TimeZone2.Concepts/VB/TimeZone2Concepts.vb#11)]

For example, if the local time zone is U.S. Pacific time and the user enters November 3, 2024, at 1:30 AM, the two choices are `-07:00` (08:30 UTC) and `-08:00` (09:30 UTC). Displaying both UTC times avoids guessing which offset represents standard time based on <xref:System.TimeZoneInfo.BaseUtcOffset>, which can differ from the standard offset on the date the user entered.

In this example, all references to the local time zone are made through the <xref:System.TimeZoneInfo.Local?displayProperty=nameWithType> property; the local time zone is never assigned to an object variable. This is a recommended practice because a call to the <xref:System.TimeZoneInfo.ClearCachedData*?displayProperty=nameWithType> method invalidates any objects that the local time zone is assigned to.

## See also

- [Dates, times, and time zones](index.md)
- [How to: Resolve ambiguous times](resolve-ambiguous-times.md)
