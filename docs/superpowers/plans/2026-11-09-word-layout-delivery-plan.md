# Word Layout and PDF Implementation Plan

> **For agentic workers:** Use `superpowers:executing-plans` to implement an approved phase task by task. Use `superpowers:subagent-driven-development` only if the user chooses delegation. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Extend the existing composite/visitor implementation into a Linux-compatible Word layout and PDF renderer through independently verifiable phases.

**Architecture:** Keep package parsing and formatting resolution ahead of measurement and placement. Store final geometry in the shared flow model; model visitors render that geometry through PDFsharp. Extend the existing composites only when a new content/layout structure requires it.

**Tech Stack:** .NET 10, OpenXML SDK 3.0.2, SkiaSharp 2.88.8 with Linux native assets, cross-platform PDFsharp 6.2.4. These are the versions currently declared in the project files, not upgrade recommendations.

**Spec:** [Implementation roadmap](../../openxml/IMPLEMENTATION-ROADMAP.md), [source catalog](../../openxml/README.md), [foundations](../../openxml/FOUNDATIONS.md), and [inspection baseline](../../openxml/CURRENT-SUPPORT.md).

## Global constraints

- Target ordinary `net10.0`, with Linux execution; do not introduce Windows targets, GDI, or System.Drawing dependencies.
- Keep explicit OpenXML dispatch; do not reintroduce `dynamic`.
- Reuse `FlowDoc`, `FlowElement`, the visitor contracts, `FlowLayout`, and the existing PDF project.
- Coordinates and dimensions remain points; do not mix source twips, half-points, EMUs, or percentages into geometry.
- Preserve the current `new LayoutVisitor(); document.Accept(visitor); visitor.FlowDoc` entry point.
- PDF export consumes arranged geometry; it must not make its own wrapping or pagination decisions.
- Add no general-purpose rendering framework or new dependency merely to organize this work.
- The reference source is ECMA-376 first edition, December 2006. Modern extensions are separate scope.
- The user's instruction not to run the application/builds/tests remains active. Commands in these plans are future verification instructions, **not permission to execute them**. Checks written without execution remain unverified.
- This request authorizes planning only. Do not implement, install packages, commit, or start subsequent phases as a side effect of writing this plan.

## Review focus

| Failure condition | Expected behavior | Owning phase |
|---|---|---|
| A basedOn cycle or missing style ID | Terminate predictably; reject cycles and apply the documented missing-reference policy | P1, detailed Tasks 2–4 |
| Style toggles or explicit false values | Respect style-specific toggle rules and direct-format overrides | P1, Task 4 |
| A font is absent on Linux | Measurement and PDF use the same fallback, without requiring Windows fonts | P1, Task 8 |
| A line/row/note is larger than available page space | Produce a deliberate overflow/splitting decision; never loop or silently discard content | P3, P5, P8 |
| An AlternateContent branch, field instruction, or tracked deletion contains text | Display only the selected semantic content, without duplicate text or executing instructions | P2, P7, P9 |

## How this plan is divided

The reference catalog has 993 WordprocessingML entries. Those are not 993 independent visible element implementations. Many entries are formatting properties, metadata, enum values, or context variants of the same schema type.

Implement behavior by phase and update the relevant catalog entries as fixtures prove it. The exact first-phase file/interface/test plan is in [P1: formatting resolution](2026-11-09-word-layout-phase-1-formatting.md). Later phases below are delivery boundaries and acceptance contracts; expand each into a task-level plan immediately before implementing it, using the model that then exists. Their future class names and method signatures are deliberately not frozen now.

| Phase | Deliverable | Depends on | Roadmap stages |
|---|---|---|---|
| P1 | Reliable defaults, paragraph/character styles, and Latin font resolution | Existing model | 1–2 |
| P2 | Accurate supported paragraph formatting, lines, tabs, and content selection | P1 | 3–4; compatibility foundation |
| P3 | Real pages, section geometry, pagination, and multipage PDF | P2 | 5 |
| P4 | Headers/footers and numbered lists | P3 | 6–7 |
| P5 | Table/row/cell model, grid layout, merging, and table pagination | P3; numbering/styles from P4 where used | 8 |
| P6 | Inline images, anchored drawings, textboxes, and wrapping | P3; P5 for table-contained content | 9 |
| P7 | Hyperlinks, bookmarks, and cached field-result handling | P3 | 10 |
| P8 | Footnotes/endnotes and a deliberate comment presentation | P3, P7 | 11 |
| P9 | Revision display, crossing ranges, controls, and specialist stories | P2, P7; relevant story/model phases | 12–13 |
| P10 | Mathematical content, remaining settings, and conformance ledger | Relevant earlier phases | 14–15 |

P1 is the recommended next implementation. Deliver it completely before adding new document content types.

## P1 — Formatting resolution

**Files/interfaces/tests:** see [the detailed phase plan](2026-11-09-word-layout-phase-1-formatting.md).

- [ ] Resolve the supported default/paragraph/character/direct formatting hierarchy before measurement.
- [ ] Detect inheritance cycles and distinguish absent properties from explicit false/zero.
- [ ] Resolve Latin theme fonts and retain a consistent Linux fallback path.
- [ ] Keep paragraph-mark formatting specific to the paragraph mark/empty line.
- [ ] Preserve existing tabs, explicit text breaks, defaults, and visitor reuse behavior.

**Acceptance:** a styled heading with no direct formatting has the effective font and paragraph properties from its styles; direct formatting wins; a second document cannot inherit state from the first.

## P2 — Paragraphs, lines, tabs, and visible-content selection

**Primary files:** `Layout/FlowLayout.cs`, `Models/Elements/ParagraphElement.cs`, `TextElement.cs`, `TextFragment.cs`, OpenXML visitor partials, `OpenXML_Extensions.cs`, and `PdfExportVisitor.cs`. Add a line representation only when needed to place aligned text coherently; retain the public text/fragment access path.

- [ ] Extend resolved formatting with exact/at-least line spacing, contextual paragraph spacing, alignment, color, underline/strike, shading, character spacing/scaling, and vertical run alignment.
- [ ] Measure words coherently across runs; keep source-to-fragment ownership when a word has multiple styles.
- [ ] Support nonbreaking characters, soft hyphens, and manual breaks without losing source text.
- [ ] Implement center/right/decimal tab alignment by measuring the following segment, not by replacing a tab with spaces.
- [ ] Add tab leaders and absolute-position tabs after their alignment works.
- [ ] Process compatibility choices once and select visible content before measurement. Unknown required visible features must be diagnosed, not silently flattened.
- [ ] Plan bidirectional ordering/shaping as an explicit subtask before claiming complex-script accuracy; assess the existing SkiaSharp APIs before proposing a dependency.

**Acceptance fixtures:** a single word split across two differently formatted runs wraps as one word; exact and at-least line spacing differ correctly; a tab-aligned numeric column stays aligned across runs; AlternateContent produces one selected text result; an unsupported required branch produces a clear diagnostic.

**Boundary:** recognition of bidi/shaping markup does not count as complex-script rendering support.

## P3 — Pages and sections

**Primary files:** `Models/FlowDoc.cs`, new page/section layout model files, `FlowLayout.cs`, section/paragraph visitors, `Visitors/IVisitor.cs`, and `PdfExportVisitor.cs`.

- [ ] Retain height, bottom margin, orientation, gutter, break type, and section identity during parsing.
- [ ] Add page ownership and documented page-relative coordinates without breaking text/fragment ownership.
- [ ] Arrange line boxes into page content areas; split paragraphs across pages.
- [ ] Handle explicit page/column breaks, then section transitions and multiple columns.
- [ ] Apply keep-with-next, keep-lines, widow/orphan rules, and page-numbering metadata.
- [ ] Define the oversized-content policy before paginating; every loop must make progress or return a diagnostic.
- [ ] Change PDF traversal to create one PDF page per arranged page; retire the continuous-page export shortcut only when this passes its fixtures.

**Acceptance fixtures:** two pages with preserved text order and no missing/duplicated fragments; a line ending exactly at the bottom boundary; a forced page break; a keep-with-next heading; portrait-to-landscape transition; an oversized line that cannot cause an endless layout retry.

**Compatibility:** explicitly decide how clients enumerate all text after pages exist. Do not silently move `FlowDoc.Children` from paragraphs to pages and leave its callers unchanged.

## P4 — Repeated stories and list labels

These are distinct tasks within one phase and may be released independently after their own checks.

- [ ] Collect header/footer parts through their owning relationships and select default/first/even variants per section.
- [ ] Measure/place repeated stories in page areas without reparenting one mutable fragment tree onto multiple pages.
- [ ] Resolve numbering definitions, abstract levels, instance overrides, labels, suffixes, and restarts.
- [ ] Insert generated labels into layout with the effective numbering/paragraph indentation.
- [ ] Add numbering and conditional-style contributions into the resolver in the source-specified precedence order.

**Acceptance fixtures:** distinct first/even/default headers across a section change; a three-level list with intervening ordinary paragraphs; a restart override; a bullet font different from body text.

**PDF expectation:** repeated story text appears on the appropriate pages; generated labels align with their paragraph text and remain searchable text where supported.

## P5 — Tables

**Primary files:** new table/row/cell composites and their visitor overloads, the table OpenXML visitor, shared formatting resolution, measurement/placement, and PDF table drawing.

- [ ] Introduce table → row → cell → block ownership; do not flatten cell paragraphs into the document body.
- [ ] Implement fixed grid/width calculation before autofit, retaining preferred widths and the distinction between percentages and lengths.
- [ ] Resolve cell margins/spacing, row height rules, horizontal alignment, and table indentation.
- [ ] Implement horizontal spans and vertical merges before measuring merged content.
- [ ] Resolve borders/shading and conditional table formatting.
- [ ] Add nested tables, row splitting, repeated headers, and page breaks with a deliberate oversized-row policy.
- [ ] Add autofit as a separate task with content measurement fixtures.

**Acceptance fixtures:** a fixed-width table; a cell spanning columns; a vertical merge; nested content; an exact/at-least row height; a table across two pages with repeated header; an overheight row that terminates without content loss.

## P6 — Images and drawings

- [ ] Resolve image relationships from the containing part, including drawings inside headers and cells.
- [ ] Add inline picture composites, EMU sizes, crop, transforms, and PDF image drawing.
- [ ] Extend placement for anchors, offsets, wrap exclusion regions, stacking, and overlap.
- [ ] Lay out textbox content in a local coordinate space, then transform it into page coordinates.
- [ ] Define legacy VML and unsupported chart/diagram behavior before adding those handlers; do not imply native chart support from displaying a cached image.

**Acceptance fixtures:** inline image sized from EMUs; image in a header whose relationship ID also exists in the main part; anchored image with wrapped text; rotated/cropped picture; textbox inside an anchored shape; an oversized drawing with a documented outcome.

**Scope expansion:** native chart and diagram layout each need a separate design/task plan; they are not small additions to image support.

## P7 — Hyperlinks, bookmarks, and fields

- [ ] Preserve bookmarks and range identities independently from the nested composite tree.
- [ ] Pair complex field boundaries across runs and preserve cached display results.
- [ ] Define the initial field policy as cached-result rendering; add explicit recalculation only for individually supported fields.
- [ ] Implement external/internal PDF links and named destinations.
- [ ] Add page-count-dependent fields only with a bounded stabilization strategy after pagination.
- [ ] Preserve or reject unknown instructions explicitly; do not execute macros, commands, external data access, or mail merge during rendering.

**Acceptance fixtures:** a cached complex field split over several runs; PAGE/NUMPAGES if explicitly enabled; internal bookmark link; external hyperlink; an instruction containing command-like text that never becomes visible or executable.

## P8 — Notes and comments

- [ ] Collect footnote/endnote/comment parts and resolve IDs into story content.
- [ ] Generate markers and numbering, including separators and continuation behavior.
- [ ] Reserve footnote space and reflow page content when a note changes the available area.
- [ ] Define oversized-note and continuation rules to prevent circular page retries.
- [ ] Choose comments as annotations, appendix content, or preserved metadata before implementing their PDF output.

**Acceptance fixtures:** a note referenced at a page boundary; a note continuing across pages; an oversized note; section-dependent note numbering; comment ranges spanning runs/paragraphs.

## P9 — Revisions, controls, and specialist stories

- [ ] Choose final/original/markup presentation before interpreting tracked insertions/deletions and property history.
- [ ] Pair crossing ranges without forcing them into false parent/child ownership.
- [ ] Preserve controls/custom-XML wrappers and render their selected visible content once.
- [ ] Define placeholder/data-binding, glossary, alternate import, and mail-merge policies individually.
- [ ] Preserve permissions/proofing/metadata without generating accidental visible glyphs.

**Acceptance fixtures:** final vs original revision text; crossing bookmarks/comments; deleted field instructions; content-control placeholder; unknown external import with a deliberate diagnostic rather than accidental partial layout.

## P10 — Equations, settings, and coverage closure

- [ ] Design equation structure/measurement separately, then integrate inline/display equations into ordinary line/page placement.
- [ ] Cover fractions, radicals, scripts, delimiters, matrices, and operator stretching through mathematical fixtures.
- [ ] Classify remaining document/web/compatibility settings as layout-affecting, preserved, intentionally ignored, or rejected.
- [ ] Update all catalog entries with evidence-backed support status and explicit limits.
- [ ] Add modern ISO/Office namespace references only as separate, named coverage work.

**Acceptance fixtures:** nested scripts, inline/display fractions, a matrix spanning available width, mixed text/math baselines, settings boundary values, and unknown namespace requirements.

**Completion claim:** a defined, tested rendering subset and an honest coverage ledger. Full ECMA/ISO fidelity must not be inferred from parsing every element name.

## Verification and release discipline

Commands below are planned only and remain deferred under the current no-run instruction.

1. Write a focused failing check/fixture for each nontrivial change.
2. When execution is authorized, demonstrate its failure before the implementation and success afterward.
3. Run the complete checks project, not only a selected group, after integration changes.
4. Verify PDF text/page structure and independently inspect representative rendered pages when rendering behavior changes.
5. Verify the same fixture and installed-font assumptions on the intended Linux environment.
6. Review all callers of changed model/visitor APIs, update examples, and make one focused commit per independently verified task if commits are authorized.

There are no reliable effort estimates yet: execution has been disabled and the current implementation has no runnable regression baseline in the tree. Establish P1's checks before estimating the later layout work.
