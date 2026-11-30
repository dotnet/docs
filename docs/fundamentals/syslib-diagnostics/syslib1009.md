---
title: SYSLIB1009 warning
description: Learn about the diagnostic that generates compile-time warning SYSLIB1009.
ms.date: 11/30/2026
f1_keywords:
  - syslib1009
---

# SYSLIB1009: Logging methods must be static

The compile-time diagnostic SYSLIB1009 is emitted when a method annotated with <xref:Microsoft.Extensions.Logging.LoggerMessageAttribute> is an instance (non-`static`) method that also has an `ILogger` parameter.

## Cause

The logging source generator gets the logger in one of two ways:

- A `static` logging method takes the `ILogger` instance as a parameter.
- An instance logging method doesn't take an `ILogger` parameter. Instead, the generated code uses an `ILogger` field of the containing type. Starting in .NET 9, it can also use an `ILogger` primary constructor parameter of the containing type.

If a logging method is an instance method and also has an `ILogger` parameter, the generator reports SYSLIB1009. An instance logging method without an `ILogger` parameter reports a different diagnostic when the generator can't find a logger field ([SYSLIB1019](syslib1019.md)) or finds more than one ([SYSLIB1020](syslib1020.md)).

## Workarounds

To resolve SYSLIB1009:

- Declare the logging method as `static partial` and include an `ILogger` instance as one of the method parameters:

  ```csharp
  [LoggerMessage(EventId = 1, Level = LogLevel.Information, Message = "Processing item {Name}")]
  public static partial void LogProcessingItem(ILogger logger, string name);
  ```

- Alternatively, remove the `ILogger` parameter and keep the method as an instance `partial` method on a `partial` class that has a single `ILogger` field:

  ```csharp
  public partial class MyService
  {
      private readonly ILogger<MyService> _logger;

      public MyService(ILogger<MyService> logger)
      {
          _logger = logger;
      }

      [LoggerMessage(EventId = 1, Level = LogLevel.Information, Message = "Processing item {Name}")]
      public partial void LogProcessingItem(string name);
  }
  ```

  Starting in .NET 9, the generated code can instead get the logger from an `ILogger` primary constructor parameter of the containing class. If the class has both an `ILogger` field and an `ILogger` primary constructor parameter, the generated code uses the field.

[!INCLUDE [suppress-syslib-warning](includes/suppress-source-generator-diagnostics.md)]

## See also

- [Compile-time logging source generation](../../core/extensions/logging/source-generation.md)
