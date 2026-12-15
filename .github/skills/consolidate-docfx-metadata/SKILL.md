---
name: consolidate-docfx-metadata
description: Moves uniform article metadata into DocFX folder rules and promotes identical child rules to their common parent without changing effective metadata. Use to deduplicate frontmatter or simplify fileMetadata in any DocFX repository. Never move or modify ms.date.
argument-hint: 'Provide the DocFX configuration, scope or PR, optional metadata keys, and whether to preview or apply'
---

# Consolidate DocFX metadata

Replace repeated article metadata with the narrowest sufficient shared configuration, then promote uniform subtrees to their highest safe parent. Preserve the effective metadata of every existing build input, not just the articles with edits.

The workflow is repository-neutral. Discover paths, metadata keys, values, content mappings, and build tooling from the current repository. Don't hard-code a product, directory structure, release, or metadata value. **Always exclude `ms.date`**, even when every date matches. Leave existing date defaults and article dates unchanged.

## Establish scope

- Read applicable instructions, inspect workspace changes, and locate the owning `docfx.json`. Don't assume that the repository root contains the only docset.
- Accept optional keys and a directory or PR scope. With a PR scope, use its changed metadata keys and article directories as seeds; inspect unchanged neighboring articles before any folder promotion. Don't consolidate unrelated keys across the repository.
- If no keys are specified for a directory-wide request, examine all metadata keys except `ms.date`. Evaluate each key independently.
- Establish the highest directory and docset the user authorized. Don't cross that boundary or consolidate into another configuration.
- Default to a proposal when the user requests analysis. When the user explicitly requests application, proceed within that scope without another approval gate. Ask only about ambiguous scope or changes to effective values.
- Keep all work on the user's existing branch. Don't stage, commit, push, or reply to a PR without the corresponding authorization.

## Determine actual inheritance

Read `build.content`, `build.globalMetadata`, `build.fileMetadata`, referenced metadata files, and other metadata sources supported by the repository's publishing system. Account for nested configurations and content mappings with `src`, `dest`, exclusions, or external dependencies.

Resolve source paths relative to the owning configuration, not published URLs or output destinations. Use the publishing system's glob semantics, including zero-depth matches, exclusions, case behavior, and overlapping rule precedence. PowerShell wildcards and ad hoc regular expressions are not substitutes for a DocFX glob implementation.

For conceptual articles, frontmatter normally overrides file metadata, which overrides global metadata. **Verify the repository's actual builder and merge rules** before you rely on that hierarchy. Overlapping globs aren't necessarily resolved by the longest path. Before you alphabetize rules, verify that their new order preserves effective metadata. YAML pages and TOCs can use different metadata structures and precedence from conceptual Markdown.

Read the current engine's documentation, use repository tooling, or run a minimal fixture with the actual publishing engine to resolve uncertainty. Don't substitute a different DocFX version for the repository's publisher and claim equivalence. If an affected value or precedence rule remains unknown, leave that candidate untouched and report the blocker.

References:

- [DocFX configuration](https://dotnet.github.io/docfx/reference/docfx-json-reference.html).
- [Metadata configuration and precedence](https://github.com/dotnet/docfx/blob/main/docs/docs/config.md).
- [Microsoft Learn metadata](https://learn.microsoft.com/contribute/content/metadata).

## Inventory effective values

Create a before-state inventory in the session artifacts directory, outside the repository. Record:

- Every affected source path and content type, including unchanged siblings and parent-level articles.
- Each candidate key's presence, typed effective value, explicit value, inherited value, and originating rule.
- The exact match set of each proposed rule, including any affected nonarticle inputs.
- Article and configuration hashes, article bodies, dates, and metadata not selected for consolidation.
- Unknown inputs, exclusions, nested docsets, and unavailable external content.

Use a YAML parser for semantic comparisons. Keep a separate source representation for precise edits; don't round-trip whole articles through a serializer. Distinguish an absent key from an explicit null, an empty string, `false`, zero, and an empty collection. Compare strings case-sensitively, preserve array order and element types, and compare objects structurally rather than by their serialized property order. Follow engine-specific merge semantics for collection values.

Don't infer equality from matching text lines or count only files that explicitly declare the key. An article without frontmatter can inherit a value; an article with neither an explicit value nor a default blocks promotion of a present value. A folder with no eligible articles supplies no evidence of uniformity.

If a value can't be parsed or safely represented in DocFX JSON, report it instead of flattening it into a string. Stop on duplicate or ambiguous keys. Relative paths, links, expressions, and document-identity metadata also require proof that a change of declaration location preserves their meaning.

## Consolidate bottom-up

Repeat these steps independently for each key other than `ms.date`.

### Remove metadata already supplied by inheritance

For each article in scope, simulate removal of its explicit key. If the inherited result is exactly equal to its original typed effective value, remove the redundant article field without adding a rule. The inherited value must remain equal after the rest of the proposed consolidation.

Keep genuine overrides. Don't change an exception's value merely to make a folder uniform.

### Move common article values to a folder

1. Evaluate all articles directly in the folder, not only changed articles or search hits.
1. If every direct article has the same present effective value, propose a nonrecursive folder rule for the relevant article type.
1. Use a recursive rule only if every affected descendant article and other matched input also has that value. A child folder that lacks the key or has a different value prevents a recursive rule.
1. If an ancestor already supplies the exact value, reuse it rather than add another rule.
1. Simulate the resulting inheritance and remove only the article fields and narrower rules that become redundant.

For example, `content/guide/*.md` covers direct Markdown children, while `content/guide/**/*.md` can cover the entire subtree. These are illustrative DocFX patterns, not repository paths or a substitute for engine-specific match verification. Use forward slashes inside JSON glob strings even on Windows. Use normal platform paths for filesystem operations.

Don't widen an article-only rule to all extensions. Include YAML content only after its effective metadata has been inspected, and don't impose article defaults on TOCs, includes, snippets, or resources by accident.

### Promote common child rules to their parent

1. Examine every child subtree and all articles directly in the parent folder.
1. Require one identical present effective value for every input the proposed parent rule matches. Matching child rules alone aren't enough: a sibling without a rule might inherit a different value or no value.
1. If all affected inputs agree, replace the equivalent child rules with one parent rule. Remove redundant direct-article declarations too.
1. Repeat at the next parent until a mismatch, unknown input, docset boundary, or authorized scope boundary prevents promotion.

A parent with no direct articles can qualify through its nonempty child subtrees. Empty directories don't establish a value. Don't manufacture article overrides to conceal a broader rule that changes the default for a mixed subtree.

### Consider a global value

Use `build.globalMetadata` only when the entire authorized docset, including other content mappings and affected non-Markdown inputs, supports the same value without new exceptions or changed effective metadata. A uniform `docs` subtree doesn't establish that external API or specification content agrees.

Otherwise, stop at the highest safe folder. Don't overwrite a different global value just because one subtree agrees.

## Apply precise edits

Present or record the proposed rules, covered article counts, redundant fields or rules to remove, and blocked promotions. If execution was authorized, apply the proposal as one coherent scoped change.

- Add or update entries under `build.fileMetadata[key]`, or reuse an identical existing rule. Preserve JSON value types, indentation, unrelated properties, and meaningful rule order.
- Place new or changed folder rules in alphabetical order by their glob path within `build.fileMetadata[key]`; don't append them to the end. Use ordinal comparison of the complete path, not the metadata value. Leave unrelated metadata keys and existing out-of-order rules untouched. Before writes, verify the final ordered rules against the before-state inventory, including overlapping globs. If alphabetical placement would change effective metadata or precedence remains unknown, leave that candidate untouched and report the blocker rather than silently retain an unsorted rule or change a value.
- Remove a child rule only after the remaining rules reproduce its effective value for its complete match set. Narrower rules can affect unchanged files outside the original candidate list.
- Remove only the complete approved frontmatter field and its value. Handle multiline values, mappings, and indented or indentless sequences as complete YAML nodes. Don't leave orphaned list items or delete neighboring metadata.
- If the available editor can't safely remove a structured value, leave it and report it. The `article-metadata-update` companion script sets single-line values; it doesn't remove fields or edit DocFX rules. Don't misuse it for this task.
- Preserve article bodies, comments with independent meaning, encoding, BOMs, newline conventions, `ms.date`, and all other effective metadata. Don't add or change `ai-usage` for a metadata-only relocation.
- Before writes, recheck content hashes, rule match sets, and the folder inventory. Reassess externally changed files or newly added siblings instead of applying a stale proposal.

## Verify the result

Use the smallest available repository checks that establish the following invariants:

- The configuration parses, has no duplicate keys or patterns for a key, and uses the existing schema.
- Every existing build input affected by old or new rules retains the exact presence and typed effective value of each consolidated key.
- No input outside the intended match sets gains or loses metadata, and unrelated keys, dates, and article bodies remain unchanged.
- Removed article declarations and child rules are genuinely redundant after all promotions; no safe in-scope promotion remains.
- New or changed folder rules occupy their alphabetical positions within each affected key, with unchanged effective metadata after the reorder.
- A second analysis proposes no further changes. Don't create broader rules on each run or repeatedly reorder configuration.

Validate with the actual publishing engine or a resolver whose relevant semantics have been verified against it. Test direct and nested articles, parent articles, missing values, mixed siblings, existing inherited defaults, overlapping rules, typed values, structured frontmatter, and excluded inputs. Verify dates never move. A parse check or equal count of removed lines alone doesn't establish metadata equivalence.

If a full publishing build isn't available, report that limitation and distinguish verified cases from unresolved ones. Don't claim a clean publishing build based on a different local tool.

Summarize the highest folder or global rules retained, article fields and child rules removed, exceptions left in place, and any blocked promotions. Leave changes local and uncommitted unless the user requested otherwise.
