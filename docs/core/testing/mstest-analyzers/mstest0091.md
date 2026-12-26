---
title: "MSTEST0091: Public test class suppressor"
description: "Learn about code suppressor MSTEST0091: Suppress CA1515 for public test classes."
ms.date: 12/26/2026
f1_keywords:
- MSTEST0091
- PublicTestClassSuppressor
helpviewer_keywords:
- PublicTestClassSuppressor
- MSTEST0091
author: evangelink
ms.author: amauryleve
ai-usage: ai-generated
---
# MSTEST0091: Public test class suppressor

| Property | Value |
|---|---|
| **Rule ID** | MSTEST0091 |
| **Title** | Suppress CA1515 for public test classes |
| **Category** | Suppressor |
| **Introduced in version** | 5.0.0 |

## Suppressor description

Suppress the [CA1515: Consider making public types internal](../../../fundamentals/code-analysis/quality-rules/ca1515.md) diagnostic for MSTest test classes. CA1515 recommends that you make public types in application projects internal. MSTest test classes should remain public so that MSTest can discover them, so the suggestion doesn't apply.

The suppressor applies to classes that are marked with `[TestClass]` or an attribute that derives from `TestClassAttribute`, including:

- Partial classes where another declaration of the class has the attribute.
- Nested test classes that have the attribute.

The suppressor applies whether or not the assembly uses `[DiscoverInternals]`. It doesn't suppress CA1515 for public types that don't have a test class attribute, such as helper classes, base classes, or types that only contain nested test classes.

## When to disable suppressor

If you want CA1515 to report public test classes, disable this suppressor. To disable it, add the suppression ID to the `NoWarn` property in your project file:

```xml
<PropertyGroup>
  <NoWarn>$(NoWarn);MSTEST0091</NoWarn>
</PropertyGroup>
```

## See also

- [MSTest code analysis](overview.md)
- [Suppression rules](suppression-rules.md)
