> 🗺️ Part of the [Everyday C# Project Map](project-map.md).

## Feature Coverage Decisions

The following categorization is based on the [Roslyn Feature Status](https://github.com/dotnet/roslyn/blob/main/docs/Language%20Feature%20Status.md) and the
[C# version history](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-version-history). Features are ordered newest-first to emphasize that newer features need the most original content (older features have extensive existing coverage elsewhere).

### Include and explain

These features are "Everyday C#" and receive full treatment in Fundamentals with explanations, examples, and guidance.

> **IA and status note:** Most locations below remain a future implementation inventory.
> [Decision 14](decisions.md#decision-14-building-software-purpose-and-initial-structure) supersedes
> the retired Functional techniques grouping and the requirement to assign separate Part 1 homes
> before its practical guides proceed. Building software coverage marked **shipped in #56333**
> merged 2026-10-19, under the H1/TOC label **Build software**. The combined-techniques tutorial
> shipped in #56528 on 2026-10-29; [Phase F](plan/phase-f-patterns-functional.md) is complete.
> [Decision 16](decisions.md#decision-16-adopt-language-foundations-and-applied-guidance-as-the-governing-plan)
> adopts the broader organization and [expanded roadmap](plan/README.md#plan-index--prs-by-phase),
> including explicit construct phases and [Building software harvesting tasks](plan/phase-r-building-software.md).
> These are approved task owners, not shipped destinations, a phase start, or delivery commitments.
> Detailed source splits and final paths remain phase work; concrete OOP redistribution follows
> the Phase G namespace checkpoint. [Decision 17](decisions.md#decision-17-foundations-first-execution-and-source-harvesting)
> sequences G-P before new applied growth in R; feature rows indicate ownership, not permission
> to bypass that order. Shipped Phase E/F coverage is not reopened.

**Namespace status, reconciled 2026-11-16:** [#56771](https://github.com/dotnet/docs/pull/56771)
shipped 2026-11-12. Program structure retains recognition-level guidance; canonical declaration,
alias, and import depth is now **Organize types with namespaces**
(`fundamentals/namespaces/overview.md`). G is complete.

**Classes framework, reconciled 2026-11-25:** [#56923](https://github.com/dotnet/docs/pull/56923)
shipped PR 25's class members, accessibility, and fields/constants foundation plus revised
class/object/record introductions. H follow-ons, I-P, and applied R remain open. The
[Phase H receipt](plan/phase-h-classes.md) distinguishes shipped beginner coverage from
reference pointers and retained sources; no complete Classes-section delivery is implied.

**Properties, in review 2026-12-18:** [#57019](https://github.com/dotnet/docs/pull/57019),
opened 2026-11-25 and not merged, proposes **Declare and initialize properties** for PR 26.
Rows marked 🔄 record proposed coverage only. They become shipped when the PR merges and is
re-verified. Backing-field attributes aren't in the proposal.

| Feature | Version | Planned or shipped location (see status) |
|---|---|---|
| `field` keyword (field-backed properties) | C# 14 | Classes > Properties (PR 26); 🔄 proposed in #57019 (in review, not merged) with a field-backed property and `value`; API choices in BS03 |
| Extensions (new syntax) | C# 14 | Classes > Extensions (PR 46); extension/wrapper choices in BS10 |
| `params` collections | C# 13 | Classes > Methods (PR 28) |
| Collection expressions | C# 12 | Type system > Generics |
| Primary constructors | C# 12 | Classes > Constructors (PR 27); initialization choices in BS02 |
| Raw string literals | C# 11 | Strings > Raw string literals |
| List patterns | C# 11 | Pattern matching > List and slice patterns; shipped in #56113 |
| File-local types | C# 11 | Program structure (in context of top-level statements) |
| Required members | C# 11 | #56923 explains `required` on the retained records example; full property/initialization mechanics remain PR 26-27 (🔄 PR 26 proposes `required`, CS9035, `SetsRequiredMembers`, and required-vs-validation in #57019, in review), with initialization choices in BS02 |
| Auto-default structs | C# 11 | Structs (PR 39); retained Type system introduction URL |
| Record structs | C# 10 | Structs (PR 39): differences from record classes in retained `types/records.md` |
| Global using directives | C# 10 | Namespaces > Organize types with namespaces; project-wide versus regular file/namespace-body imports and SDK implicit usings, shipped in #56771 |
| File-scoped namespaces | C# 10 | Namespaces > Organize types with namespaces; preferred common layout, equivalent block form and repeated declarations across files, shipped in #56771; short Program structure introduction retained |
| Parameterless struct constructors | C# 10 | Structs (PR 39) |
| Records and `with` expressions | C# 9 | Record-class depth shipped in #56923 at retained `fundamentals/types/records.md`: reference assignment, value equality, shallow `with` copies, and shared array state. Compact class/struct comparison retained; deeper comparison remains PR 39. |
| Init-only setters | C# 9 | #56923 explains positional record-class defaults and why init-only access doesn't imply deep immutability; full property mechanics remain PR 26 (🔄 `init` versus get-only plus constructor proposed in #57019, in review) |
| Top-level statements | C# 9 | Program structure |
| Pattern matching (relational, combinator, parenthesized, type) | C# 9 | Pattern matching; type patterns shipped in #55966, relational/logical/parenthesized in #56113 |
| Native sized integers (`nint`) | C# 9 | Type system > Built-in types (mention) |
| Target-typed `new` expressions | C# 9 | Type system > Built-in types |
| Static anonymous functions | C# 9 | Building software > Lambda expressions: prevent capture and communicate independence; shipped in #56333 |
| Covariant return types | C# 9 | Classes > Inheritance (PR 29) |
| Nullable reference types | C# 8 | Null safety |
| Recursive patterns (positional, property, switch expressions) | C# 8 | Pattern matching; switch expressions in #55966, property/positional patterns in #56113 |
| Ranges and indexes | C# 8 | Arrays, indexes, and ranges (§17-18), PR 30/40; existing collections introduction retained |
| Static local functions | C# 8 | Building software > Local functions: explicit inputs vs. captured context; shipped in #56333 |
| Readonly members | C# 8 | Structs (PR 39) |
| Tuple comparison `==` and `!=` | C# 7.3 | Type system > Tuples |
| Attributes on backing fields | C# 7.3 | Remaining property/attribute coverage (PR 26/35); not taught by #56923's fields/constants foundation, and not taught by in-review #57019 either |
| Non-trailing named arguments | C# 7.2 | Classes > Methods (PR 28) |
| `private protected` accessibility | C# 7.2 | Class accessibility shipped in #56923 at `fundamentals/classes/access-modifiers.md`; combined modifiers are reference pointers, not a full worked lesson |
| Digit separator after base specifier | C# 7.2 | Type system > Built-in types |
| Async Main | C# 7.1 | Program structure > Main |
| `default` expressions | C# 7.1 | Type system > Built-in types |
| Inferred tuple element names | C# 7.1 | Type system > Tuples |
| Pattern matching with generics | C# 7.1 | Pattern matching > Type patterns; shipped in #55966 |
| Pattern matching | C# 7 | Pattern matching overview and basic patterns; shipped in #55966 |
| Tuples | C# 7 | Type system > Tuples |
| Deconstruction | C# 7 | Pattern matching > Deconstruct tuples and other types; shipped in #56286 |
| Discards | C# 7 | Pattern matching > Discards and the discard pattern; moved/reworked in #55966 |
| Local functions | C# 7 | Building software > Local functions: member-local helpers, parameters/capture, recursion, comparison with lambdas and type-level methods; shipped in #56333 |
| Expression-bodied members (more) | C# 7 | Classes > Methods/properties (PR 26/28); in-review #57019 shows only an expression-bodied computed property |
| Auto-property initializers | C# 6 | Classes > Properties (PR 26); 🔄 proposed in #57019 (in review) |
| Getter-only property defaults | C# 6 | Classes > Properties (PR 26); 🔄 proposed in #57019 (in review) |
| Expression-bodied members | C# 6 | Classes > Methods/properties (PR 26/28); in-review #57019 shows only an expression-bodied computed property |
| Null propagator `?.` and `?[` | C# 6 | Null safety > Null operators |
| String interpolation | C# 6 | Strings > Interpolation |
| `nameof` operator | C# 6 | Strings > nameof |
| Dictionary initializer | C# 6 | Type system > Generics |
| Exception filters | C# 6 | Exceptions |
| Dynamic binding | C# 4 | Type system > Built-in types |
| Named and optional arguments | C# 4 | Classes > Methods (PR 28) |
| Co-/contra-variance for generic delegates and interfaces | C# 4 | Type system > Generics |
| Implicitly typed local variables (`var`) | C# 3 | Type system > Built-in types |
| Object and collection initializers | C# 3 | Classes > Constructors (PR 27) / collections; choices in BS02/BS06 |
| Auto-implemented properties | C# 3 | Classes > Properties (PR 26); 🔄 proposed in #57019 (in review) |
| Lambda expressions | C# 3 | Delegates introduction (PR 43), existing URL retained; Building software > Lambda expressions adds parameter/body forms, capture, and inline vs. named behavior; shipped in #56333 |
| LINQ query expressions | C# 3 | Statements > LINQ |
| Generics | C# 2 | Type system > Generics |
| Iterators (`yield`) | C# 2 | Building software > Iterators: synchronous `yield return`/`yield break`, `foreach`, deferred production, iterator vs. completed collection or ordinary loop; shipped in #56333 |
| Nullable value types | C# 2 | Null safety > Nullable value types |
| Getter/setter separate accessibility | C# 2 | Classes > Properties (PR 26); 🔄 `private set` proposed in #57019 (in review), with the full accessor-accessibility rules moved to the `set` keyword reference |
| Static classes | C# 2 | Shipped in #56923 at `fundamentals/classes/index.md#static-classes`; short class introduction URL retained, specialized legacy static-class guide retained with pointer |
| Covariance and contravariance | C# 2 | Type system > Generics |
| Classes, Structs, Enums, Interfaces | C# 1 | Explicit phases H/I/K/L; retain current introduction URLs and early type-system links |
| Events | C# 1 | Delegates > Events (PR 44); notification choices in BS04 |
| Properties, Indexers | C# 1 | Classes > Properties (PR 26; 🔄 in review in #57019); Arrays/indexes/ranges > Indexers (PR 30) |
| Reference parameters (`ref`/`out`) | C# 1 | Classes > Methods (PR 28) |
| `params` arrays | C# 1 | Classes > Methods (PR 28) |
| Expressions | C# 1 | Expressions and operators |
| Operators (arithmetic, relational, equality, logical, conditional, assignment) | C# 1 | Expressions and operators |
| Selection statements (`if`/`else`, `switch`) | C# 1 | Statements |
| Iteration statements (`for`, `foreach`, `while`, `do`-`while`) | C# 1 | Statements |
| `using` statement | C# 1 | Exception/statement mechanics; Building software > Resource lifetime (BS07 / PR 32) |
| `goto` in `switch` | C# 1 | Mentioned in pattern matching context only |
| Preprocessor directives | C# 1 | Program structure > Preprocessor directives |
| Attributes | C# 1 | Attributes |
| Literals | C# 1 | Type system > Built-in types |
| Verbatim identifier | C# 1 | Type system > Built-in types |
| Unsigned integer types | C# 1 | Type system > Built-in types |
| Boxing and unboxing | C# 1 | Type system > Conversions |

**Building software coverage boundary:** The four-article PR also authors an overview that compares
algorithmic choices through design intent: names, scope, dependencies, and timing. Its practical
guides link to complete syntax/restrictions in reference material; they aren't exhaustive reference
replacements. The latest editorial commit changes only prose in those four articles, not snippets.
Don't infer completion of the proposed breadth tutorial, deeper OOP callback/event guidance,
or every older inventory item (such as local-function attributes) from this PR.

**Expanded phase ownership:** class/member constructs now route to [Phase H](plan/phase-h-classes.md), interfaces to
[Phase K](plan/phase-k-interfaces.md), and applied design to [Phase R](plan/phase-r-building-software.md).
The existing Type system class/struct/interface/enum/delegate introductions remain canonical;
Phases H-M review and deepen them rather than create competing definitions. Classes also owns
record-class coverage in the retained records article. Structs and Interfaces explain differences
from the shared class baseline; Structs owns the record-class/record-struct comparison.
Arrays, structs,
interfaces, enums, delegates, exceptions, attributes, and Documentation comments all have explicit
phase owners. Unsafe code and other appendixes aren't added.

Dictionary expressions aren't a released C# 14 feature and aren't part of this Fundamentals
expansion; retain ordinary dictionary/collection initializer coverage instead.

### Use in sample code without detailed explanation

These features appear naturally in code samples. They're intuitive enough that readers understand them from context, or they extend concepts explained elsewhere.

| Feature | Version | Notes |
|---|---|---|
| Unbound generic types in `nameof` | C# 14 | Only interesting if you know the limitation |
| Simple lambda parameters with modifiers | C# 14 | Only interesting if you know the limitation |
| Null-conditional assignment | C# 14 | Once `?.` is understood, `?.` as assignment target is obvious |
| ESC escape sequence | C# 13 | Not a significant regular use case |
| Implicit indexer access in object initializers | C# 13 | "It just works" |
| `nameof` accessing instance members | C# 12 | No need to mention this was added later |
| Lambda optional parameters | C# 12 | Consistent with "lambdas are like methods" |
| UTF-8 string literals | C# 11 | Mostly needed for web scenarios |
| Pattern match `Span<char>` on string | C# 11 | Obvious from examples |
| Newlines in interpolations | C# 11 | Mention in passing on string interpolation |
| Unsigned right-shift operator | C# 11 | Mention in passing if shift operators covered |
| Extended `nameof` scope in attributes | C# 11 | Just another place to use `nameof` |
| `with` expression on structs and anonymous types | C# 10 | Cover as part of `with` in general |
| Improved definite assignment | C# 10 | Use but don't explain |
| Constant interpolated strings | C# 10 | Use but don't explain |
| Extended property patterns | C# 10 | Use in pattern matching examples |
| Mixed deconstructions | C# 10 | Use but don't explain |
| Lambda improvements (attributes, return types, natural type) | C# 10 | Use but don't explain |
| Target-typed conditional expressions | C# 9 | Extends familiar concepts |
| Lambda discard parameters | C# 9 | Ensure discards show an example |
| Attributes on local functions | C# 9 | Mention briefly |
| Enhanced `using` (statement form, dispose ref structs) | C# 8 | Use the statement form in examples |
| Null-coalescing assignment `??=` | C# 8 | Cover in passing with null operators |
| `t is null` on unconstrained type parameter | C# 8 | Use in examples |
| `System.Enum`, `System.Delegate`, `unmanaged` constraints | C# 7.3 | Mention in generics briefly |
| Expression variables in initializers and queries | C# 7.3 | Not called out |
| Out variables | C# 7 | Worth mentioning but not in detail |
| Binary literals | C# 7 | Brief mention |
| Digit separators | C# 7 | Brief mention |
| Throw expressions | C# 7 | Note that `throw` can be an expression |
| `static using` | C# 6 | Brief use |
| `await` in catch/finally | C# 5 | Not a detailed explanation |
| Extension methods (legacy `this` syntax) | C# 3 | Subsumed by new extensions syntax |
| Dispose in `foreach` | C# 1.2 | Implied |
| `foreach` over string specialization | C# 1.2 | Show in iteration samples |

### Include a subset

These features appear in Fundamentals but with limited coverage, linking to deeper treatment in Focus or Advanced sections.

| Feature | Version | Subset Scope |
|---|---|---|
| Partial events and constructors | C# 14 | Brief in context of source generators |
| Partial properties | C# 13 | Only to the extent partial types are covered |
| Using aliases for any type | C# 12 | Subset of use cases |
| Partial methods with returned values | C# 9 | Context for source generators |
| Async streams | C# 8 | Brief mention with `await foreach` |
| Asynchronous methods (`async`/`await`) | C# 5 | Core consuming scenarios only |
| LINQ | C# 3 | Subset — LINQ has its own Focus section |
| Expression trees | C# 3 | Mention in LINQ context for EF providers only |
| Method group conversions (delegates) | C# 2 | Basic named-method vs. lambda comparison shipped in #56333; advanced conversion/overload rules remain reference material |
| Partial methods | C# 3 | Subset for tooling context |
| Partial types | C# 2 | Subset — mainly for source generators and templates |
| Type and namespace aliases | C# 2 | Common type/namespace and tuple-alias scenarios in Namespaces > Organize types with namespaces, shipped in #56771; `global::` brief explanation, `extern alias` pointer only |

### Exclude from Fundamentals

These features are advanced, niche, or targeted at library authors. They belong in Focus sections, Advanced topics, or Language Reference.

| Feature | Version | Reason |
|---|---|---|
| First-class span types | C# 14 | Library author scenario |
| String literals in data section (UTF8) | C# 14 | Advanced, preview |
| Ignored directives | C# 14 | Special purpose |
| User-defined compound assignment operators | C# 14 | Special purpose |
| Method group natural type improvements | C# 13 | "Just works" |
| `ref`/`unsafe` in iterators/async | C# 13 | Advanced |
| `ref struct` interfaces | C# 13 | Advanced |
| Overload resolution priority | C# 13 | Library authors |
| Better conversion from collection expression element | C# 13 | "Just works" |
| Inline arrays | C# 12 | Advanced performance |
| `ref readonly` parameters | C# 12 | Advanced |
| Ref fields | C# 11 | Advanced |
| Static abstract members in interfaces | C# 11 | Advanced |
| `checked` user-defined operators | C# 11 | Advanced |
| Relaxing shift operator requirements | C# 11 | Advanced |
| Numeric `IntPtr` (`nint`/`nuint`) | C# 11 | Advanced high-performance |
| Incremental source generators | C# 10 | Advanced |
| Method-level `AsyncMethodBuilder` | C# 10 | Advanced |
| `#line` span directive | C# 10 | Advanced |
| Interpolated string handlers | C# 10 | Advanced |
| Function pointers | C# 9 | Advanced |
| Suppress `localsinit` flag | C# 9 | Advanced |
| Module initializers | C# 9 | Advanced |
| Extension `GetEnumerator` | C# 9 | Library authors |
| Source generators | C# 9 | Advanced |
| Default interface members | C# 8 | Advanced |
| Unmanaged generic structs | C# 8 | Advanced |
| `stackalloc` in nested contexts | C# 8 | Near bug-fix |
| Alternative interpolated verbatim strings | C# 8 | Near bug-fix |
| `[Obsolete]` on property accessors | C# 8 | Niche |
| `ref` local re-assignment | C# 7.3 | Advanced |
| `stackalloc` initializers | C# 7.3 | Advanced |
| Indexing movable fixed buffers | C# 7.3 | Advanced |
| Custom `fixed` statement | C# 7.3 | Advanced |
| Improved overload candidates | C# 7.3 | Niche |
| Span and ref-like types | C# 7.2 | Advanced |
| `in` parameters and readonly references | C# 7.2 | Advanced |
| Ref conditional | C# 7.2 | Advanced (mention that both args must be variables) |
| Reference assemblies | C# 7.1 | Tooling detail |
| Ref returns and locals | C# 7 | Advanced |
| Generalized async return types | C# 7 | Advanced |
| Caller info attributes | C# 5 | Not necessary |
| `foreach` loop variable per iteration | C# 5 | Historical detail |
| Embedded interop types (NoPIA) | C# 4 | Niche |
| Anonymous types | C# 3 | Prefer tuples |
| Anonymous methods | C# 2 | Subsumed by lambdas |
| Delegate inference | C# 2 | Covered under lambdas |
| Operator overloading | C# 1 | Advanced |
| User-defined conversion operators | C# 1 | Advanced |
| Delegates (explicit declaration) | C# 1 | Prefer lambdas with `Func<>`/`Action<>` |
| Unsafe code and pointers | C# 1 | Advanced |
