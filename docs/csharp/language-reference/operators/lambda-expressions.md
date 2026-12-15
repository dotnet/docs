---
title: "Lambda expressions - Lambda expressions and anonymous functions"
description: C# lambda expressions that are used to create anonymous functions and expression bodied members.
ms.date: 11/01/2026
helpviewer_keywords:
  - "lambda expressions [C#]"
  - "outer variables [C#]"
  - "statement lambda [C#]"
  - "expression lambda [C#]"
  - "expressions [C#], lambda"
---
# Lambda expressions and anonymous functions

Use a *lambda expression* to create an anonymous function. Use the [lambda declaration operator `=>`](lambda-operator.md) to separate the lambda's parameter list from its body.

[!INCLUDE[csharp-version-note](../includes/initial-version.md)]

A lambda expression can be any of the following two forms:

- [Expression lambda](#expression-lambdas) that has an expression as its body:

  ```csharp
  (input-parameters) => expression
  ```

- [Statement lambda](#statement-lambdas) that has a statement block as its body:

  ```csharp
  (input-parameters) => { <sequence-of-statements> }
  ```

To create a lambda expression, specify input parameters (if any) on the left side of the lambda operator and an expression or a statement block on the other side.

You can convert any lambda expression to a [delegate](../builtin-types/reference-types.md#the-delegate-type) type. The types of its parameters and return value define the delegate type to which a lambda expression can be converted. If a lambda expression doesn't return a value, convert it to one of the `Action` delegate types. If it returns a value, convert it to one of the `Func` delegate types. For example, convert a lambda expression that has two parameters and returns no value to an <xref:System.Action`2> delegate. Convert a lambda expression that has one parameter and returns a value to a <xref:System.Func`2> delegate. In the following example, the lambda expression `x => x * x`, which specifies a parameter named `x` and returns the value of `x` squared, is assigned to a variable of a delegate type:

:::code language="csharp" source="snippets/lambda-expressions/Introduction.cs" id="SnippetDelegate":::

You can also convert expression lambdas to the [expression tree](../../advanced-topics/expression-trees/index.md) types, as the following example shows:

:::code language="csharp" source="snippets/lambda-expressions/Introduction.cs" id="SnippetExpressionTree":::

Use lambda expressions in any code that requires instances of delegate types or expression trees. One example is the argument to the <xref:System.Threading.Tasks.Task.Run(System.Action)?displayProperty=nameWithType> method to pass the code that should be executed in the background. You can also use lambda expressions when you write [LINQ in C#](../../linq/index.md), as the following example shows:

:::code language="csharp" source="snippets/lambda-expressions/Introduction.cs" id="SnippetArgument":::

When you use method-based syntax to call the <xref:System.Linq.Enumerable.Select*?displayProperty=nameWithType> method in the <xref:System.Linq.Enumerable?displayProperty=nameWithType> class, for example in LINQ to Objects and LINQ to XML, the parameter is a delegate type <xref:System.Func`2?displayProperty=nameWithType>. When you call the <xref:System.Linq.Queryable.Select*?displayProperty=nameWithType> method in the <xref:System.Linq.Queryable?displayProperty=nameWithType> class, for example in LINQ to SQL, the parameter type is an expression tree type [`Expression<Func<TSource,TResult>>`](<xref:System.Linq.Expressions.Expression`1>). In both cases, you can use the same lambda expression to specify the parameter value. That makes the two `Select` calls to look similar although in fact the type of objects created from the lambdas is different.

## Expression lambdas

A lambda expression with an expression on the right side of the `=>` operator is called an *expression lambda*. An expression lambda returns the result of the expression and takes the following basic form:

```csharp
(input-parameters) => expression
```

The body of an expression lambda can consist of a method call. However, when you create [expression trees](../../advanced-topics/expression-trees/index.md) that a query provider evaluates, limit method calls to those methods that the query provider translates to its format. Different query providers have varying capabilities. For example, many SQL-based providers can translate methods like <xref:System.String.StartsWith*?displayProperty=nameWithType> into appropriate SQL expressions such as `LIKE`. If a query provider doesn't recognize a method call, it can't translate or execute the expression.

## Statement lambdas

A statement lambda resembles an expression lambda except that its statements are enclosed in braces:

```csharp
(input-parameters) => { <sequence-of-statements> }
```

The body of a statement lambda can consist of any number of statements. However, in practice, typically there are no more than two or three.

:::code language="csharp" source="snippets/lambda-expressions/GeneralExamples.cs" id="SnippetStatementLambda":::

You can't use statement lambdas to create expression trees.

## Input parameters of a lambda expression

Enclose input parameters of a lambda expression in parentheses. Specify zero input parameters by using empty parentheses:

:::code language="csharp" source="snippets/lambda-expressions/GeneralExamples.cs" id="SnippetZeroParameters":::

If a lambda expression has only one input parameter, you can omit the parentheses:

:::code language="csharp" source="snippets/lambda-expressions/GeneralExamples.cs" id="SnippetOneParameter":::

Separate two or more input parameters with commas:

:::code language="csharp" source="snippets/lambda-expressions/GeneralExamples.cs" id="SnippetTwoParameters":::

The compiler typically infers the types for parameters to lambda expressions, which is called an *implicitly typed parameter list*. You can specify the types explicitly, which is called an *explicitly typed parameter list*. The following example shows an explicitly typed parameter list:

:::code language="csharp" source="snippets/lambda-expressions/GeneralExamples.cs" id="SnippetExplicitlyTypedParameters":::

Input parameter types must be all explicit or all implicit. Otherwise, a [CS0748](../compiler-messages/lambda-expression-errors.md#lambda-expression-parameters-and-returns) compiler error occurs. Before C# 14, you must include the explicit type on a parameter if it has any modifiers, such as `ref` or `out`. In C# 14, that restriction is removed. However, you must still declare the type if you use the `params` modifier.

Use [discards](../../fundamentals/patterns/discards.md) to specify two or more input parameters of a lambda expression that aren't used in the expression:

:::code language="csharp" source="snippets/lambda-expressions/GeneralExamples.cs" id="SnippetDiscards":::

Lambda discard parameters can be useful when you use a lambda expression to [provide an event handler](../../programming-guide/events/how-to-subscribe-to-and-unsubscribe-from-events.md).

> [!NOTE]
> For backwards compatibility, if only a single input parameter is named `_`, the compiler treats `_` as the name of that parameter  within that lambda expression.

You can provide *default values* for explicitly typed parameter lists. The syntax and the restrictions on default parameter values are the same as for methods and local functions. The following example declares a lambda expression with a default parameter, then calls it once by using the default and once with two explicit parameters:

:::code language="csharp" source="snippets/lambda-expressions/GeneralExamples.cs" id="SnippetDefaultParameters":::

You can also declare lambda expressions with `params` arrays or collections as the last parameter in an explicitly typed parameter list:

:::code language="csharp" source="snippets/lambda-expressions/GeneralExamples.cs" id="SnippetParamsArray":::

As part of these updates, when a method group that has a default parameter is assigned to a lambda expression, that lambda expression also has the same default parameter. A method group with a `params` collection parameter can also be assigned to a lambda expression.

Lambda expressions with default parameters or `params` collections as parameters don't have natural types that correspond to `Func<>` or `Action<>` types. However, you can define delegate types that include default parameter values:

:::code language="csharp" source="snippets/lambda-expressions/GeneralExamples.cs" id="DelegateDeclarations":::

Or, you can use implicitly typed variables with `var` declarations to define the delegate type. The compiler synthesizes the correct delegate type.

For more information about default parameters on lambda expressions, see the [default parameters on lambda expressions](https://github.com/dotnet/csharplang/blob/main/proposals/csharp-12.0/lambda-method-group-defaults.md) feature specification.

## Async lambdas

By using the [async](../keywords/async.md) and [await](await.md) keywords, you can easily create lambda expressions and statements that incorporate asynchronous processing. For example, the following Windows Forms example contains an event handler that calls and awaits an async method, `ExampleMethodAsync`.

```csharp
public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        button1.Click += button1_Click;
    }

    private async void button1_Click(object sender, EventArgs e)
    {
        await ExampleMethodAsync();
        textBox1.Text += "\r\nControl returned to Click event handler.\n";
    }

    private async Task ExampleMethodAsync()
    {
        // The following line simulates a task-returning asynchronous process.
        await Task.Delay(1000);
    }
}
```

You can add the same event handler by using an async lambda. To add this handler, add an `async` modifier before the lambda parameter list, as the following example shows:

```csharp
public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        button1.Click += async (sender, e) =>
        {
            await ExampleMethodAsync();
            textBox1.Text += "\r\nControl returned to Click event handler.\n";
        };
    }

    private async Task ExampleMethodAsync()
    {
        // The following line simulates a task-returning asynchronous process.
        await Task.Delay(1000);
    }
}
```

For more information about how to create and use async methods, see [Asynchronous Programming with async and await](../../asynchronous-programming/index.md).

## Lambda expressions and tuples

The C# language provides built-in support for [tuples](../builtin-types/value-tuples.md). You can provide a tuple as an argument to a lambda expression, and your lambda expression can also return a tuple. In some cases, the C# compiler uses type inference to determine the types of tuple elements.

You define a tuple by enclosing a comma-delimited list of its components in parentheses. The following example uses tuple with three components to pass a sequence of numbers to a lambda expression, which doubles each value and returns a tuple with three components that contains the result of the multiplications.

:::code language="csharp" source="snippets/lambda-expressions/LambdasAndTuples.cs" id="SnippetWithoutComponentName":::

Ordinarily, the fields of a tuple are named `Item1`, `Item2`, and so on. You can, however, define a tuple with named components, as the following example does.

:::code language="csharp" source="snippets/lambda-expressions/LambdasAndTuples.cs" id="SnippetWithComponentName":::

For more information about C# tuples, see [Tuple types](../../language-reference/builtin-types/value-tuples.md).

## Lambdas with the standard query operators

LINQ to Objects, among other implementations, uses an input parameter whose type is one of the <xref:System.Func`1> family of generic delegates. These delegates use type parameters to define the number and type of input parameters, and the return type of the delegate. `Func` delegates are useful for encapsulating user-defined expressions that are applied to each element in a set of source data. For example, consider the <xref:System.Func`2> delegate type:

```csharp
public delegate TResult Func<in T, out TResult>(T arg)
```

You instantiate the delegate as a `Func<int, bool>` instance where `int` is an input parameter and `bool` is the return value. The return value is always specified in the last type parameter. For example, `Func<int, string, bool>` defines a delegate with two input parameters, `int` and `string`, and a return type of `bool`. The following `Func` delegate, when invoked, returns a Boolean value that indicates whether the input parameter is equal to five:

:::code language="csharp" source="snippets/lambda-expressions/LambdasWithQueryMethods.cs" id="SnippetFunc":::

You can also supply a lambda expression when the argument type is an <xref:System.Linq.Expressions.Expression`1>, for example in the standard query operators that the <xref:System.Linq.Queryable> type defines. When you specify an <xref:System.Linq.Expressions.Expression`1> argument, the lambda is compiled to an expression tree.

The following example uses the <xref:System.Linq.Enumerable.Count*> standard query operator:

:::code language="csharp" source="snippets/lambda-expressions/LambdasWithQueryMethods.cs" id="SnippetCount":::

The compiler can infer the type of the input parameter, or you can specify it explicitly. This particular lambda expression counts those integers (`n`) which when divided by two have a remainder of 1.

The following example produces a sequence that contains all elements in the `numbers` array that precede the 9, because that's the first number in the sequence that doesn't meet the condition:

:::code language="csharp" source="snippets/lambda-expressions/LambdasWithQueryMethods.cs" id="SnippetTakeWhile":::

The following example specifies multiple input parameters by enclosing them in parentheses. The method returns all the elements in the `numbers` array until it finds a number whose value is less than its ordinal position in the array:

:::code language="csharp" source="snippets/lambda-expressions/LambdasWithQueryMethods.cs" id="SnippetTakeWhileWithIndex":::

You don't use lambda expressions directly in [query expressions](../keywords/query-keywords.md), but you can use them in method calls within query expressions, as the following example shows:

:::code language="csharp" source="snippets/lambda-expressions/LambdasWithQueryMethods.cs" id="Query":::

## Type inference in lambda expressions

When you write lambdas, you often don't need to specify a type for the input parameters. The compiler infers the type based on the lambda body, the parameter types, and other factors described in the C# language specification. For most of the standard query operators, the first input is the type of the elements in the source sequence. If you're querying an `IEnumerable<Customer>`, the input variable is inferred to be a `Customer` object, which means you can access its methods and properties:

```csharp
customers.Where(c => c.City == "London");
```

The general rules for type inference for lambdas are:

- The lambda must contain the same number of parameters as the delegate type.
- Each input parameter in the lambda must be implicitly convertible to its corresponding delegate parameter.
- The return value of the lambda (if any) must be implicitly convertible to the delegate's return type.

## Natural type of a lambda expression

A lambda expression doesn't have a type because the common type system has no intrinsic concept of "lambda expression." However, it's sometimes convenient to speak informally of the "type" of a lambda expression. That informal "type" refers to the delegate type or <xref:System.Linq.Expressions.Expression> type to which the lambda expression is converted.

A lambda expression can have a *natural type*. Instead of requiring you to declare a delegate type, such as `Func<...>` or `Action<...>` for a lambda expression, the compiler infers the delegate type from the lambda expression. For example, consider the following declaration:

```csharp
var parse = (string s) => int.Parse(s);
```

The compiler infers `parse` to be a `Func<string, int>`. The compiler chooses an available `Func` or `Action` delegate, if a suitable one exists. Otherwise, it synthesizes a delegate type. For example, the delegate type is synthesized if the lambda expression has `ref` parameters. When a lambda expression has a natural type, you can assign it to a less explicit type, such as <xref:System.Object?displayProperty=nameWithType> or <xref:System.Delegate?displayProperty=nameWithType>:

```csharp
object parse = (string s) => int.Parse(s);   // Func<string, int>
Delegate parse = (string s) => int.Parse(s); // Func<string, int>
```

Method groups (that is, method names without parameter lists) with exactly one overload have a natural type:

```csharp
var read = Console.Read; // Just one overload; Func<int> inferred
var write = Console.Write; // ERROR: Multiple overloads, can't choose
```

If you assign a lambda expression to <xref:System.Linq.Expressions.LambdaExpression?displayProperty=nameWithType>, or <xref:System.Linq.Expressions.Expression?displayProperty=nameWithType>, and the lambda has a natural delegate type, the expression has a natural type of <xref:System.Linq.Expressions.Expression`1?displayProperty=nameWithType>, with the natural delegate type used as the argument for the type parameter:

```csharp
LambdaExpression parseExpr = (string s) => int.Parse(s); // Expression<Func<string, int>>
Expression parseExpr = (string s) => int.Parse(s);       // Expression<Func<string, int>>
```

Not all lambda expressions have a natural type. Consider the following declaration:

```csharp
var parse = s => int.Parse(s); // ERROR: Not enough type info in the lambda
```

The compiler can't infer a parameter type for `s`. When the compiler can't infer a natural type, you must declare the type:

```csharp
Func<string, int> parse = s => int.Parse(s);
```

## Explicit return type

Typically, the return type of a lambda expression is obvious and inferred. For some expressions, that inference doesn't work:

```csharp
var choose = (bool b) => b ? 1 : "two"; // ERROR: Can't infer return type
```

You can specify the return type of a lambda expression before the input parameters. When you specify an explicit return type, you must parenthesize the input parameters:

```csharp
var choose = object (bool b) => b ? 1 : "two"; // Func<bool, object>
```

## Attributes

You can add attributes to a lambda expression and its parameters. The following example shows how to add attributes to a lambda expression:

```csharp
Func<string?, int?> parse = [ProvidesNullCheck] (s) => (s is not null) ? int.Parse(s) : null;
```

You can also add attributes to the input parameters or return value, as the following example shows:

```csharp
var concat = ([DisallowNull] string a, [DisallowNull] string b) => a + b;
var inc = [return: NotNullIfNotNull(nameof(s))] (int? s) => s.HasValue ? s++ : null;
```

As the preceding examples show, you must parenthesize the input parameters when you add attributes to a lambda expression or its parameters.

> [!IMPORTANT]
> You invoke lambda expressions through the underlying delegate type. This invocation is different from methods and local functions. The delegate's `Invoke` method doesn't check attributes on the lambda expression. Attributes don't have any effect when the lambda expression is invoked. Attributes on lambda expressions are useful for code analysis, and can be discovered via reflection. One consequence of this decision is that the <xref:System.Diagnostics.ConditionalAttribute?displayProperty=nameWithType> can't be applied to a lambda expression.

## Capture of outer variables and variable scope in lambda expressions

Lambdas can refer to *outer variables*. These *outer variables* are the variables that are in scope in the method that defines the lambda expression, or in scope in the type that contains the lambda expression. If you capture variables in this way, the lambda expression stores them for use even if the variables go out of scope and would normally be garbage collected. You must definitely assign an outer variable before consuming it in a lambda expression. The following example demonstrates these rules:

:::code language="csharp" source="snippets/lambda-expressions/VariableScopeWithLambdas.cs" id="SnippetVariableScope":::

The following rules apply to variable scope in lambda expressions:

- A variable that you capture isn't garbage collected until the delegate that references it becomes eligible for garbage collection.
- Variables you introduce within a lambda expression aren't visible in the enclosing method.
- A lambda expression can't directly capture an [in](../keywords/method-parameters.md#in-parameter-modifier), [ref](../keywords/ref.md), or [out](../keywords/method-parameters.md#out-parameter-modifier) parameter from the enclosing method.
- A [return](../statements/jump-statements.md#the-return-statement) statement in a lambda expression doesn't cause the enclosing method to return.
- A lambda expression can't contain a [goto](../statements/jump-statements.md#the-goto-statement), [break](../statements/jump-statements.md#the-break-statement), or [continue](../statements/jump-statements.md#the-continue-statement) statement if the target of that jump statement is outside the lambda expression block. It's also an error to have a jump statement outside the lambda expression block if the target is inside the block.

### Static anonymous functions

Starting in C# 9, you can apply the `static` modifier to a lambda expression or [anonymous method](delegate-operator.md) to prevent the unintentional capture of local variables or instance state (`this`, or fields of `this` instance):

:::code language="csharp" source="snippets/lambda-expressions/GeneralExamples.cs" id="SnippetStatic":::

You can also apply the `static` modifier to anonymous methods defined with the `delegate` operator:

:::code language="csharp" source="snippets/lambda-expressions/GeneralExamples.cs" id="SnippetStaticAnonymousMethod":::

A static anonymous function:

- Cannot capture local variables, parameters, or `this` from enclosing scopes. If a static lambda attempts to reference an outer variable, the compiler reports error [CS8820](../compiler-messages/lambda-expression-errors.md#syntax-limitations-in-lambda-expressions) (*A static anonymous function cannot contain a reference to '`variable`'*) or [CS8821](../compiler-messages/lambda-expression-errors.md#syntax-limitations-in-lambda-expressions) (*A static anonymous function cannot contain a reference to 'this' or 'base'*).
- Can reference `static` members from the enclosing class, constant definitions (`const`), and `nameof` expressions.

The following example demonstrates a static lambda that accesses constants and static members without creating a closure allocation:

:::code language="csharp" source="snippets/lambda-expressions/GeneralExamples.cs" id="SnippetStaticWithConstantsAndMembers":::

Using static anonymous functions helps eliminate unintended heap allocations in performance-critical code paths, because the runtime avoids allocating a closure object.

## C# language specification

For more information, see the [Anonymous function expressions](~/_csharpstandard/standard/expressions.md#1222-anonymous-function-expressions) section of the [C# language specification](~/_csharpstandard/standard/README.md).

## See also

- [Use local function instead of lambda (style rule IDE0039)](../../../fundamentals/code-analysis/style-rules/ide0039.md)
- [C# operators and expressions](index.md)
- [LINQ (Language-Integrated Query)](../../linq/index.md)
- [Expression trees](../../advanced-topics/expression-trees/index.md)
- [Choose a local function or lambda expression](../../fundamentals/building-software/local-functions.md#choose-a-local-function-or-lambda-expression)
- [LINQ sample queries](https://github.com/microsoftarchive/msdn-code-gallery-microsoft/tree/master/Visual%20Studio%20Product%20Team/Official%20Visual%20Studio%202008%20C%23%20Samples/%5BC%23%5D-Official%20Visual%20Studio%202008%20C%23%20Samples/LINQ%20-%20Sample%20Queries/C%23)
- [XQuery sample](https://github.com/microsoftarchive/msdn-code-gallery-microsoft/tree/master/Visual%20Studio%20Product%20Team/Official%20Visual%20Studio%202008%20C%23%20Samples/%5BC%23%5D-Official%20Visual%20Studio%202008%20C%23%20Samples/XQuery/C%23)
