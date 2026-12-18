> 📋 Part of the [Everyday C# Fundamentals restructuring plan](README.md). See also the [Project Map](../project-map.md).

## Verification

- After each PR: verify redirect JSON entries resolve correctly
- After each "pull" PR: confirm the old URL redirects to the new location
- Spot-check 2–3 code samples per PR against the feature checklist (Goals 4 & 8)
- After all PRs: full link-check pass across the Fundamentals section and cross-referencing sections

### Expanded roadmap review contract

- Phase F is complete as of 2026-10-29: [all five merged PRs](phase-f-patterns-functional.md) are accounted for. The former October target [#55930](https://github.com/dotnet/docs/issues/55930) shipped in #56528 after prerequisite #56333 merged. Expressions/statements are also completed prerequisites; the intended PR 18 inbound links are present, so no tail-work is invented.
- Phase G / PR 24 is complete in [#56771](https://github.com/dotnet/docs/pull/56771), merged
  2026-11-12 at `678c15c744ffe9f18ad6d721a9553635f755db41`, reconciled 2026-11-16.
  [Phase G evidence](phase-g-namespaces-oop.md) records final articles, shared snippet selection,
  live navigation, five retargeted redirects, retained sources, and the inaccessible gist.
  That namespace PR implies no later delivery or source retirement.
- PR 25's framework shipped in [#56923](https://github.com/dotnet/docs/pull/56923), merged
  2026-11-25 at `35f6dec804ff3931bf200a4d9d0a9c36e049cf34`, fixes #56748.
  [Phase H](phase-h-classes.md) records the three new foundation articles, retained/revised
  introductions, class and records snippet homes, exact live navigation, and two retirements.
  The five legacy access/fields/constants/static/nested guides remain with foundation pointers;
  BS12 holds aren't released. H follow-ons and I-P/R remain open. #56749 is 🔄 in review as
  [#57019](https://github.com/dotnet/docs/pull/57019) (opened 2026-11-25, not merged). Don't infer complete Classes delivery from this framework.
- When #57019 merges, re-verify the final diff against the
  [Phase H in-review record](phase-h-classes.md#as-proposed-in-57019-in-review-not-shipped)
  before marking anything shipped. Check the merge SHA and date, and the eight deletions and
  redirects. The lightweight-class redirect should target `#choose-when-callers-can-assign-a-value`
  (the fix was prepared locally on 2026-12-18). Also check the orphan `RequiredMembers.cs`. Held sources are
  settled by [Decision 18](../decisions.md#decision-18-accept-pr-26-property-source-retirement-and-harvest-from-pinned-history):
  confirm that the pinned SHA `80dc3e6a5a3a8dc9b4e3a4f2ed04ad1f65afef65` still predates the deletions.
- Phases H-P explicitly account for Classes (§15), Structs (§16), Arrays (§17), extended indexing and slicing (§18), Interfaces (§19), Enums (§20), Delegates (§21), Exceptions (§22), Attributes (§23), and Documentation comments (Annex D). Unsafe code and all other appendixes are excluded.
- We adopted the language-foundations/applied-guidance architecture and expanded task coverage on 2026-10-29 in [Decision 16](../decisions.md#decision-16-adopt-language-foundations-and-applied-guidance-as-the-governing-plan). Resolve detailed article splits, final paths, and redirect targets during assigned work; plan approval doesn't start implementation. Phase G remains namespace consolidation and the checkpoint before concrete OOP redistribution. PR #56333's shipped Building software placement isn't reopened.
- Validate all relative planning-file links/anchors, new numeric task-ID uniqueness, legacy task routing, and the Programming Guide source ledger. Its 82-article count is the 2026-10-16 snapshot, not a current-file count after #56333 and #56923 each retired two Programming Guide sources. Preserve those shipped rows as provenance; recheck remaining sources before future migrations.
- Existing canonical introductions and already-shipped material aren't new article commitments. Conditional outputs remain conditional until their gap review; don't claim the old rough article estimate as a current total.
- Classes establishes shared rules and covers record classes; Structs and Interfaces teach their differences from that baseline. Verify that links replace repeated rules and the retained records article has coordinated PR 25/39 ownership. Paired record-class/record-struct samples must demonstrate assignment, shallow `with` copies, equality, and positional-property mutability without implying deep immutability.
- On later migration PRs, name every extract and retained section's owner before deleting a mixed source. BS12 coordinates shared-source retirement; preserve useful examples, complete syntax, advanced material, redirects, TOC entries, inbound links, and snippet references.
- This planning edit changes no live content, snippets, redirect JSON, or `docs/csharp/toc.yml`; no new issues, commits, or pushes are authorized.
- [Decision 17](../decisions.md#decision-17-foundations-first-execution-and-source-harvesting) governs execution: G → H → I → J → K → L → M → N → O → P, then R1-R5. Internal source/snippet dependencies don't restore blanket cross-phase parallelism. Q is optional supporting work except for examples with genuine async prerequisites.
- Each remaining foundation task states its outcome, canonical source/owner, review slices, snippet evidence, exclusions, source holds, and navigation/redirect exit. Confirm paired record semantics and enum named-value validation explicitly; don't substitute a full spec-rule transcription.
- Each applied task identifies exact source paths, useful extracted concepts, mechanics owners, contextual comparison examples, prerequisites, and retirement actions. Verify the BS12 hold ledger before deleting any shared source; unresolved advanced targets or BS11/array/XML article splits must stay visible.
- Plan-only validation checks relative links/anchors, source existence (expanding source-path shorthand), task/batch/phase references, unchanged branch/HEAD/index, and no edits outside existing planning files. Compare this pass with the captured dirty baseline rather than overwrite prior edits. `docfx.json` builds publishing content under `docs` and other named roots, not this `.github/projects/` plan; no publishing build is required.
- Repository Markdownlint excludes `.github/` in `.markdownlint-cli2.jsonc`, so these tracking
  files have no applicable Markdownlint run. For plan-only edits, run `git diff --check` and
  check changed planning links/anchors and factual receipts against the merged PR; don't build
  snippets or publishing content that this pass doesn't modify.

## Decisions

- *~10 total files per PR* including toc.yml, redirects, and snippets; tutorial-only PRs may be smaller (~4 files)
- *Move + revise in same PR* rather than two-step
- *Incremental TOC updates* — each PR makes its section live immediately
- *Polymorphism → reconcile with canonical Inheritance* (PR 29 / Phase H); verify which legacy sources still exist before scheduling their retirement.
- *Pattern matching split into 3 PRs* (PRs 19–21) per project map decision: overview + basics | structural patterns | deconstruct + tutorial. **Relocated to `fundamentals/patterns/`** (Decision 12, Option A) so §11 stands as its own section before Expressions/Statements.
- *Namespaces (§14), PR 24 — ✅ Shipped #56771, reconciled 2026-11-16 (Decision 12b):*
  `fundamentals/namespaces/overview.md` is **Organize types with namespaces**; PR 1's
  **Namespaces and using directives** remains a complete short introduction at its unchanged URL.
  Both share the program-structure snippet project. Two keyword references and five existing
  legacy redirects now target depth; no source files were deleted. Later class/OOP/reflection
  work and BS12 holds remain pending, not namespace delivery.
- *Using .NET analyzers retains PR 37*, now in Phase Q; PR 36 is documentation comments in Phase P, with its former coding-style/console scope routed to PR 45 and Building software.
- *Execution order now follows Decision 17:* remaining foundations G-P precede new applied growth R. Within each phase follow the task review order and actual dependencies; phase letters/PR IDs remain stable. This supersedes the former blanket cross-phase parallelism, not historical Phase F delivery.
- *Two-criteria fit test applied per section* — universality and beginner accessibility (Goal 11). Sections that fail universality are relocated (text moved, not deleted) to Language Reference, Deep dives, or Advanced; sections that fail only accessibility are rewritten in place.
- *Out-of-scope full articles stay where they are.* Documented as explicit "leave in place" line items in the relevant PR; revisited when that area is restructured. The nullable-reference-type migration article is the canonical example.
- *PR file budgets are advisory when redistribution is required.* A PR may exceed ~10 files when relocating text to other sections is the right call.
- *Oversized PRs are split along natural seams into separate, consecutively numbered PRs* so each stays small enough for focused human review. (The old letter-suffix convention is retired now that upcoming PRs use plain integers; only the in-flight **PR 14a** / **PR 14b** keep their suffixes.) Current split work: Statements collections + LINQ (PR 14a) and Type-system equality (PR 14b); the Expressions section — overview + precedence (PR 15) and operators + assignment (PR 16) — plus its deferred `?:` cleanup (PR 17) and cross-link wiring (PR 18); OOP properties (PR 26) and constructors (PR 27); OOP events + partial types (PR 31) and object lifetime (PR 32); Async basics (PR 34) and Attributes (PR 35).
- *Expressions and operators (§12) gets a dedicated section* (Decision 12, Option A) via PRs 15/16 — `fundamentals/expressions/index.md` (overview + operator precedence/associativity) and `fundamentals/expressions/operators.md` (arithmetic, unary, `++`/`--`, relational, equality survey, `&&`/`||`, `?:`, simple + compound assignment). Kept as **two articles** (refinement of Q5): the Q6 exclusions keep `operators.md` a single coherent article, so it is not split across PRs. **Excluded from Fundamentals** (stay in Language Reference, cross-linked): shift (`<< >> >>>`), integer/bitwise logical (`& | ^ ~`), and `checked`/`unchecked`.
- *The two-part Fundamentals model is the governing plan* (Decision 16), adopting the historical Decision 13 hypothesis and expanded phase coverage. Decision 14 resolves the former Functional techniques inventory as four direct guides, shipped in [#56333](https://github.com/dotnet/docs/pull/56333) on 2026-10-19 under **Build software**. Phases H-R own the remaining construct/design work; they aren't a second implementation of those four guides.
- *PR [#55966](https://github.com/dotnet/docs/pull/55966) and PR [#56113](https://github.com/dotnet/docs/pull/56113) are shipped, evidence-only.* They merged (2026-09-17 and 2026-09-25) for Pattern matching overview/basic patterns and structural patterns, respectively; being merged doesn't expand their scope or count as approval of the surrounding technique taxonomy.
- *Implementation gates:* Decision 14 supersedes the former PR 22 label/placement gate; separate Part 1 homes aren't required for its practical guides. PR 23's post-#56333 gate is satisfied by the merged #56528 tutorial. Decision 16 approves the expanded backlog, not a phase start. After the Phase G checkpoint, settle each OOP source's detailed split, final canonical paths, preservation owners, and redirects during its assigned work before redistribution.
- *Durable overviews and contextual comparisons* (Decision 15): introduce the section's long-term purpose, explain valid alternatives with context and small examples, and describe how names, scope, dependencies, and timing communicate design intent to developers and coding agents. Introduce and summarize the decision process rather than rely on unexplained rules.
- *Deferred cleanup is its own PR (PR 17).* Trimming the `?:` (ternary conditional) mention in the merged Selection-statements article (PR 13) to a cross-reference — now that `?:` is taught in PR 16 — is a **later-cleanup item, sequenced after 16, not part of the initial reorder batch**.
- *Cross-link wiring into the Expressions section is PR 18*, sequenced after 15/16: it adds inbound links from the already-shipped Built-in types and Null safety articles once both Expressions articles are live. Relational-patterns→relational-operators and Expressions-overview→switch-expression links are owned by PRs 20 and 19 respectively (they land with the patterns-side content).
