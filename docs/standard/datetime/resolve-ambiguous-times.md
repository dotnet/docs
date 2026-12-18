---
description: "Learn more about: How to: Resolve ambiguous times"
title: "How to: Resolve ambiguous times"
ms.date: "04/10/2017"
dev_langs:
  - "csharp"
  - "vb"
helpviewer_keywords:
  - "time zones [.NET], ambiguous time"
  - "ambiguous time [.NET]"
ms.topic: how-to
---
# How to: Resolve ambiguous times

An ambiguous time is a time that maps to more than one Coordinated Universal Time (UTC). It occurs when the clock time is adjusted back in time, such as during the transition from a time zone's daylight saving time to its standard time. When handling an ambiguous time, you can do one of the following:

- Make an assumption about how the time maps to UTC. For example, you can assume that an ambiguous time is always expressed in the time zone's standard time.

- If the ambiguous time is an item of data entered by the user, you can leave it to the user to resolve the ambiguity.

This topic shows how to resolve an ambiguous time by assuming that it represents the time zone's standard time.

### To map an ambiguous time to a time zone's standard time

1. Use a <xref:System.DateTime> whose <xref:System.DateTime.Kind> is <xref:System.DateTimeKind.Unspecified?displayProperty=nameWithType> to represent the clock time in the source time zone.

2. Call <xref:System.TimeZoneInfo.IsAmbiguousTime*> on the source time zone to check whether the clock time occurs twice.

3. Pass the clock time and the source time zone to <xref:System.TimeZoneInfo.ConvertTimeToUtc*>. For an ambiguous time, this method assumes standard time and applies the adjustment rule for that date. Subtracting <xref:System.TimeZoneInfo.BaseUtcOffset> directly can give the wrong result if the zone's standard offset has changed.

## Example

On November 3, 2024, clocks in the U.S. Pacific time zone moved back from 2:00 AM to 1:00 AM. The first 1:30 AM occurred during daylight saving time (08:30 UTC). The second occurred during standard time (09:30 UTC).

[!code-csharp[System.TimeZone2.Concepts#10](./snippets/timezone-concepts/TimeZone2Concepts.cs#10)]
[!code-vb[System.TimeZone2.Concepts#10](../../../samples/snippets/visualbasic/VS_Snippets_CLR_System/system.TimeZone2.Concepts/VB/TimeZone2Concepts.vb#10)]

If you always want to assume standard time, you can call <xref:System.TimeZoneInfo.ConvertTimeToUtc*> without checking for ambiguity first. If the clock skips over the input time when it moves forward, the method throws an <xref:System.ArgumentException>. Use <xref:System.TimeZoneInfo.IsInvalidTime*> to check for that case before converting user input.

## See also

- [Dates, times, and time zones](index.md)
- [How to: Let users resolve ambiguous times](let-users-resolve-ambiguous-times.md)
