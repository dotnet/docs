# C# Fundamentals Section: Restructuring Plan

This document captures the decisions, rationale, and approved plan for restructuring the C# Fundamentals section. It's the result of planning discussions informed by the [GitHub project board](https://github.com/orgs/dotnet/projects/225/views/1), the [C# standard](https://github.com/dotnet/csharpstandard), and
the [feature inclusion notes](feature-coverage.md#feature-coverage-decisions).

## Goals

1. **Fundamentals lives in a four-tier content structure.** The C# documentation follows a progressive organization: *Get started* for beginners new to programming or C#, *Fundamentals* for developers learning everyday C#, *Deep dives* (Focus/Advanced sections) for specialized or advanced topics, and *Reference* for complete language syntax and API details. Every article should include a tip near the top that identifies where the article sits in this progression and who it's written for. The tip should describe the types of readers who would benefit most, identify readers who might need to start with *Get started* content first (for example, developers new to programming, or developers unfamiliar with object-oriented concepts), and identify readers with relevant experience who can skip ahead (for example, experienced C# developers or other experienced developers in a similar language, like Java or C++, who can jump directly to *Deep dives* or *Reference*). Because Fundamentals readers don't yet carry C# vocabulary across articles, define every C# term at first use within the article — including terms the author considers obvious (for example, *dereference*, *type parameter* vs. *type argument*) — and link to the deeper reference. When a familiar term from another ecosystem helps orient the reader, use it once as a bridge to the C# term, then use the C# term consistently.
1. **Make Fundamentals complete.** A developer learning C# should be able to read the Fundamentals section and understand "Everyday C#" — the features and patterns used in the vast majority of production code. Fundamentals documents only *released* language features. Preview features (for example, C# 15 `closed` hierarchies) stay in the Language Reference until they ship; a feature isn't "everyday" before developers can use it in released code.
1. **Pull content toward the goal.** Rather than focusing on migrating content *out* of legacy sections (Tutorials, C# concepts, How-to, Programming guide), we focus on building a great Fundamentals section and pull content in as it fits.
1. **Teach through examples.** Most engineers learn software languages by reading and writing example code, not by reading *about* the language. Every article in the Fundamentals section should be example-heavy: short prose introduces a concept, then one or more code samples demonstrate it in context. Favor showing over telling. Keep each sample as small and focused as possible—demonstrate one concept per example. Don't introduce additional concepts, patterns, or API calls that aren't directly relevant to the point being made. If a reader has to understand something unrelated to follow the sample, the sample is doing too much. Samples must be readable on first pass: for any construct the sample isn't teaching, use the most familiar form (`while` or `foreach` before `for`; a regular method before a static factory). Add a brief intent comment on any line whose purpose isn't immediately obvious, including syntax a new C# developer might not recognize yet, such as spread elements in collection expressions. When the sample illustrates a decision, show *both* branches and include the result as a trailing comment (`// => …`) so readers correlate code to output without running it. When two syntaxes are equivalent, make the sample outputs identical so the equivalence is visible without extra explanation.
1. **Combine language foundations with practical design guidance.** We adopted this organization as the governing plan on 2026-10-29: a [C# standard](https://github.com/dotnet/csharpstandard/blob/main/standard/README.md)-ordered sequence of compact syntax and semantics articles, with applied guidance on how to combine constructs. **Building software** is the cross-cutting section: compare valid algorithmic approaches that can produce the same results but communicate different design intent to developers and coding agents. Its first four guides shipped in [#56333](https://github.com/dotnet/docs/pull/56333) on 2026-10-19, with the H1/TOC label **Build software**. They live directly under `fundamentals/building-software/`, without the retired Functional techniques grouping. The follow-on badge-label tutorial shipped in [#56528](https://github.com/dotnet/docs/pull/56528). Preserve those placements and URLs; no new language-foundations homes are required for lambdas, local functions, or iterators. Mixed OOP articles are reviewed for construct/design splits in their assigned phases, after the Phase G namespace checkpoint. See [Decision 16](decisions.md#decision-16-adopt-language-foundations-and-applied-guidance-as-the-governing-plan) and the shipped structure in [Decision 14](decisions.md#decision-14-building-software-purpose-and-initial-structure).
1. **Emphasize everday C#.** Everyday C# features get fuller explanations. Older features that readers (including AI agents and Copilots) already have extensive information about receive lighter treatment. All sample code uses the latest released syntax and idioms.
1. **Target audience.** Developers who know at least one other programming language and are learning C#, or C# developers updating their knowledge of the latest features and idioms. Not absolute beginners in programming.
1. **Samples showcase Everday C# feature sets.** All sample code across the Fundamentals section should incorporate the language features listed in [Include and explain](feature-coverage.md#include-and-explain), [Use in sample code without detailed explanation](feature-coverage.md#use-in-sample-code-without-detailed-explanation), and the relevant subsets from [Include a subset](feature-coverage.md#include-a-subset). This means even an article about, for example, exception handling should use collection expressions, file-scoped namespaces, nullable reference types, raw string literals, and other everyday C# features in its samples — not just the feature under discussion. Readers absorb these idioms organically by seeing them used consistently.
1. **Gently opinionated.** Guide new readers toward the recommended way to accomplish tasks in modern C#. When context supports a default, present it with a justification (for example, improved readability, better tooling support, stronger type safety, or reduced boilerplate). When valid alternatives communicate different designs, name the alternatives and explain the context and expectations each creates rather than prescribe a universal preference. Building software comparisons use short explanatory paragraphs and small examples, not unexplained rules. Section overviews introduce their long-term purpose, not the current PR's feature inventory. See [Decision 15](decisions.md#decision-15-durable-overviews-and-contextual-comparisons). Never describe older features as obsolete or deprecated, or suggest developers must update existing working code.
1. **Default to the current-project frame, and teach how to verify settings.** Most Fundamentals readers are either starting a new project or following along in a freshly created one, so the default frame for any setup or configuration statement is a current project from a recent template. That keeps the prose concrete and the samples runnable without setup detours. *Lead with the current-project assumption* — for example, "New projects from recent templates set `<Nullable>enable</Nullable>` in the project file" — and don't open with hedges. *Immediately follow* such statements with a one- or two-sentence pointer that shows existing-project readers where to verify the setting in their own `.csproj` and how to enable it if it's missing. *Reserve full migration guidance for the migration articles*: when the existing-project path is more than a setting check (for example, planning a phased rollout), link out rather than inlining the strategy. When a feature is recommended as the fix for a diagnostic, run the code and confirm the diagnostic actually clears in the scenario being recommended.
1. **Apply a two-criteria fit test to every article and every section.** Every article — and every distinct *section* within an article being pulled into Fundamentals — must pass both filters before it lands in the section. *Filter A — universality:* the content is used by almost all C# developers almost all of the time. Niche scenarios, library-author concerns, large-codebase migration strategies, and runtime-internal details fail this filter. *Filter B — accessibility:* a developer with less than one month of .NET and C# experience can follow the content given the prerequisites already covered in Fundamentals. Apply the filters as follows. *When a section fails Filter A,* relocate the *text* — don't delete it — to the most appropriate existing home (Language Reference, a Deep dives section, or an Advanced section). Create a new file in that destination only when no clear home exists. *When an entire article fails Filter A,* leave it where it currently lives until that area is restructured; don't pull it into Fundamentals at all. The canonical illustration is the nullable-reference-type migration article: it targets existing large codebases that pre-date C# 8 and isn't fundamental, so the migration article stays in place — at `advanced-topics/update-applications/nullable-migration-strategies.md`, the "Update existing apps" area — and the Fundamentals NRT article only links out to it. Treat `advanced-topics/update-applications/` as the standing home for migration content that passes nowhere else: when a section's text addresses updating existing code rather than writing new code, relocate it there. *When content fails Filter B but passes Filter A,* rewrite rather than relocate: define vocabulary at first use, replace the example with one a beginner can read line-by-line, and lead with motivation. Failing Filter B is an editing problem, not a scoping problem.

## Include major topic types

The following table lists each topic type. Every section should include an *Overview*, any number of *Concepts* articles, pertinent *Tutorials*. Where necessary, *troubleshooting* and *how to* articles can be added. All *Reference* articles are in the *language reference section*.

**All content types should be example-heavy.** Short prose introduces or connects concepts; code samples do the teaching. Samples in every article should restrict features to the set of C# features in Goals 6 and 7, and [Decision 10](decisions.md#decision-10-example-heavy-articles-with-everyday-c-feature-saturation)).

Each content type has an associated `ms.topic` metadata value. Set this value in the article's YAML front matter so that audience engagement data can be tracked per content type. For more information, see the [ms.topic taxonomy](https://taxonomy.learn.microsoft.com/TaxonomyServiceAdminPage/#/taxonomy/detail/2022-03-24T09:00:00.4446095Z!adfc651d-18a3-4f76-9685-da59537f7431/ms.topic).

When creating or revising an article, first focus on making the content accurate, relevant, and example-heavy. Once the content is solid, apply the template for the article's content type to verify that the structure, required metadata, and sections align with the expected format.

For rule-heavy features — nullable analysis, raw string literals, pattern precedence, complexity claims, and similar — enumerate the rules as a structured list (a short lead sentence, then bullets or a labeled example) and verify each rule against the language spec or reference *before* review. Put Big-O and other complexity details in a `> [!TIP]` note rather than inline prose, and state them precisely. These features draw the most reviewer corrections when the rules are paraphrased loosely or stated from memory.

| Content type | `ms.topic` value | Template | What is it | When to use it |
| --- | --- | --- | --- | --- |
| Overview | `overview` | [template-overview.md](../templates/template-overview.md) | An article explaining the feature from a technical point of view. And/or an article comparing features across related features. Leads with a motivating example before diving into details. | For new customers. To explain the feature or technology from a technical point of view. It isn't intended to define benefits or value prop; that would be in marketing content. |
| Tutorials | `tutorial` | [template-tutorial.md](../templates/template-tutorial.md) | Scenario-based procedures for top tasks using the feature. The focus is on showing the customer how to do the task, not on helping them set up their own environment. Code-first from the opening paragraph. | To show the single best procedure for completing a customer task. |
| Concepts | `concept` | [template-concept.md](../templates/template-concept.md) | In-depth explanation of functionality related to the feature that are fundamental to understanding and use. Each concept is illustrated with at least one focused code sample. | To explain what something is and define its critical functions, describe how something works, or provide guidelines for completing a task in varied situations. |
| How-to guides | `how-to` | [template-how-to-guide.md](../templates/template-how-to-guide.md) | Procedural articles that show the reader how to complete a task. Each step includes the code to accomplish it. | To provide the steps for completing a task. How-to guides differ from tutorials in that they can include optional information, explanations, and information to help inform decisions. |
| Troubleshooting articles | `troubleshooting` | [general-troubleshoot.md](../templates/general-troubleshoot.md) | Articles that help users solve a common issue. Include before-and-after code showing the problem and the fix. | To help resolve a specific error or problem that customers commonly run into, and would search on. |
| Reference | `reference` | *(no template)* | Documentation for language-based syntax and semantics. | To provide descriptions of things like settings, values, keywords, and configurations. These articles are where readers go to look up a specific value. |

> [!NOTE]
> F1 and helpviewer keywords belong only in the *Reference* section. Don't add them to Fundamentals articles (overviews, concepts, tutorials, how-to guides, or troubleshooting articles). Remove them if pulling content from other sources.

## Project Map index

The project map is split into focused parts:

| Part | Contents |
|---|---|
| [Decisions](decisions.md) | Key Decisions 1–17, including approved architecture, foundation-first execution, Building software structure, and editorial expectations |
| [Feature coverage](feature-coverage.md) | Include and explain / use without explanation / include a subset / exclude |
| [TOC and articles](toc-and-articles.md) | Planned Fundamentals TOC, article status summary, and the target TOC skeleton (not the live TOC) |
| [Content sources](content-sources.md) | Pull sources, sections that shrink, and open items |
| [Restructuring plan](plan/README.md) | The PR-by-PR execution plan, split by phase |

## Active roadmap: October 2026 expansion approved 2026-10-29

The former remaining October completion target,
[dotnet/docs#55930](https://github.com/dotnet/docs/issues/55930), shipped in #56528 on 2026-10-29,
after #56333 merged on 2026-10-19. Phase F is complete. Planning the remaining roadmap doesn't
start implementation. The team has now sequenced the remaining scope: language foundations
first, then substantial applied growth, as recorded in [Decision 17](decisions.md#decision-17-foundations-first-execution-and-source-harvesting).

The [expanded phase index](plan/README.md#plan-index--prs-by-phase) now gives Classes (§15),
Structs (§16), Arrays/extended indexing and slicing (§17-18), Interfaces (§19), Enums (§20),
Delegates (§21), Exceptions (§22), Attributes (§23), and Documentation comments (Annex D)
explicit coverage after Namespaces. Existing type introductions stay canonical, with deeper
construct work linked rather than duplicated. Unsafe code and all other appendixes are excluded.

Following the standard's teaching strategy, Classes supplies the common rules, including record
classes; Structs and Interfaces focus on their differences from classes. Structs explicitly compares
`record class` with `record struct`. Reuse the existing canonical records article across those phases,
with one teaching owner per portion rather than two competing introductions.

[Phase R](plan/phase-r-building-software.md) defines twelve scoped harvesting/retirement tasks
for Building software, backed by a [complete 82-article Programming Guide source ledger](plan/programming-guide-inventory.md).
Mixed sources are split between construct mechanics, applied decisions, and retained advanced
material. The Programming Guide is a source to retire incrementally, not a new canonical home.

The construct/design organization and expanded task coverage are **the approved active plan**.
Exact per-article split boundaries, final paths, and redirect targets are resolved during assigned
phase work; conditional outputs still require their gap reviews. Phase G's namespace checkpoint
shipped in #56771; H's first class/record framework shipped in #56923, and PR 26's properties
article is in review in #57019 (not merged). Further OOP redistribution
remains assigned phase work. The
[execution sequence](plan/README.md#execution-sequence), after completed G Namespaces, is H Classes → I Structs →
J Arrays/indexes/ranges → K Interfaces → L Enums → M Delegates/events → N Exceptions →
O Attributes → P Documentation comments, then R's five applied harvesting batches.
Expressions/statements and patterns are completed prerequisites, not a new writing wave.
Q's async/style/analyzer/console work is placed by genuine dependencies, not promoted to a new
priority or blanket gate. BS12 tracks shared-source holds during foundations and all later batches.
Plan approval doesn't supersede #56333's
shipped placement, turn open work into shipped content, start a phase, or authorize content moves,
new issues, commits, or pushes.

## Current reconciliation: F/G complete; H framework shipped; PR 26 in review

**Classes framework reconciliation, 2026-11-25:**
[#56923](https://github.com/dotnet/docs/pull/56923), merged 2026-11-25 at
`35f6dec804ff3931bf200a4d9d0a9c36e049cf34`, fixes #56748 and ships PR 25's framework.
New `fundamentals/classes/{index,access-modifiers,fields-constants}.md` articles cover members
and instances, class accessibility, and fields/constants. Existing class, object, and record
introductions retain their URLs with revised teaching; one new `classes/snippets/index/`
project supplies class examples, while record snippets remain under `types/snippets/records/`.
Only `members.md` and `how-to-define-constants.md` retired with redirects; the five deeper
access/fields/constants/static/nested guides remain with foundation pointers and BS12 holds.

The live Classes node sits between Namespaces and the retained OOP node, with only the three
new articles. This isn't full Phase H completion or the target TOC's complete regrouping.
[Phase H](plan/phase-h-classes.md) and [source reconciliation](content-sources.md#classes-and-records-source-reconciliation)
record exact shipped titles, paths, and boundaries. Properties (PR 26 / #56749), constructors,
methods, inheritance, partial types, extensions, and the deeper Structs comparison remain.

**Properties in review, 2026-12-18:** PR 26 is open as
[#57019](https://github.com/dotnet/docs/pull/57019) (opened 2026-11-25 from `property-decl-init`,
fixes #56749, head `c786d061f969`; checks pass, review still required). **It isn't merged; nothing
here is recorded as shipped.** It proposes **Declare and initialize properties** at
`fundamentals/classes/properties.md` with its own snippet project, a Classes TOC entry after
Fields and constants, new property sections in five keyword references, and deletion/redirect of
eight Programming Guide property sources. Some of those sources were held for BS02/BS03/BS05/BS09
and PR 41. On 2026-12-18 the team accepted the deletions, with later extracts read from pinned
commit `80dc3e6a5a3a8dc9b4e3a4f2ed04ad1f65afef65`
([Decision 18](decisions.md#decision-18-accept-pr-26-property-source-retirement-and-harvest-from-pinned-history);
see also [Phase H](plan/phase-h-classes.md#as-proposed-in-57019-in-review-not-shipped)).
The next planned work is PR 27 / [#56754](https://github.com/dotnet/docs/issues/56754), constructors
and object-initialization mechanics.

**Namespace reconciliation, 2026-11-16:** [#56771](https://github.com/dotnet/docs/pull/56771),
merged 2026-11-12 at `678c15c744ffe9f18ad6d721a9553635f755db41`, closes #56747 and completes
Phase G / PR 24. **Organize types with namespaces** ships at
`fundamentals/namespaces/overview.md`, complementing the retained short
`fundamentals/program-structure/namespaces.md`. The live Namespaces node sits after Build software
and before Object-oriented programming. Both articles use the existing program-structure
namespace snippet project; five legacy redirects and two reference links now target depth.

The final teaching arc motivates organization as programs grow, introduces the global namespace
early, prefers file-scoped declarations, defines simple names/qualification, and chooses imports
by project/file scope. References are a short note, not a second tutorial.
[Decision 12b](decisions.md#decision-12b-consolidate-namespaces-14-to-one-canonical-article) and
[Phase G](plan/phase-g-namespaces-oop.md) record as-shipped scope, exact sources, and review lessons
(including the unavailable gist caveat). That namespace PR retired no retained Programming
Guide, class/OOP, or reflection source. The later #56923 framework is recorded above;
remaining H follow-ons, I-P, and R aren't completed by either reconciliation.

As of 2026-10-29, all five [Phase F PRs](plan/phase-f-patterns-functional.md) are merged and
present on this rebased planning branch: #55966 (overview, basic patterns, discards), #56113
(structural patterns), #56286 (deconstruction and pattern tutorials), #56333 (four Build software
guides), and #56528 (the badge-label tutorial). The reconciliation corrects PR 21's tutorial
destinations, closes its inbound-link follow-up, and supersedes the former open-PR/October-target
status. See [TOC and articles](toc-and-articles.md#building-software) for shipped locations.

The [canonical authoring conventions](plan/README.md) now capture lessons
from the merged pattern articles and tutorial: explain contextual choices, define and link
concepts consistently, and let readers observe execution in a small incremental sample.
The approved roadmap's remaining work follows Decision 16; this F/G/H-framework reconciliation
doesn't audit unrelated phase delivery status.
