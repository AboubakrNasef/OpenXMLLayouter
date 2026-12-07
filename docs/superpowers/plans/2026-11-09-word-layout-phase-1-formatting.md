# Phase 1: Formatting Resolution Implementation Plan

> **For agentic workers:** Use `superpowers:executing-plans` to implement this phase task by task after approval. Use `superpowers:subagent-driven-development` only if the user chooses delegation. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Make existing paragraphs/text use effective document, paragraph-style, character-style, theme-font, and direct formatting before layout, without changing the public document-to-FlowDoc call.

**Architecture:** A document-scoped `StyleResolver` owns style lookup and effective-format resolution. `LayoutVisitor` reads its results into the existing models; `FlowLayout` and the PDF visitor continue consuming those resolved values. Package entry callbacks provide style/theme context without traversing the styles part as visible body content.

**Tech Stack:** Existing .NET 10/OpenXML SDK/SkiaSharp/PDFsharp packages. A small console checks project uses assertions/exceptions and adds no test-framework package.

**Spec:** [Master delivery plan](2026-11-09-word-layout-delivery-plan.md), [style hierarchy](../../openxml/reference/2-7-2-style-hierarchy.md), [style inheritance](../../openxml/reference/2-7-1-style-inheritance.md), [document defaults](../../openxml/reference/2-7-4-document-defaults.md), [fonts](../../openxml/reference/2-8-fonts.md).

## Global constraints

- Use ordinary `net10.0`; retain explicit visitors and Linux-compatible font/PDF packages.
- Keep point-based coordinates and the current `document.Accept(new LayoutVisitor())` usage pattern, with the visitor retained by the caller to retrieve `FlowDoc`.
- Limit this phase to the formatting values already consumed by layout: font family/size/bold/italic, basic indents, before/after spacing, supported automatic line spacing, and custom left tabs.
- Add Latin major/minor theme-font resolution because a style's font name can otherwise be unresolved. Defer script-specific fonts, colors, linked-style UI behavior, table/numbering contributions, embedded fonts, and new visible decorations to their owning phases.
- Missing/invalid metadata must not create infinite inheritance traversal or leak state between documents.
- **No run, restore, build, test execution, or commit is authorized by this plan.** Write checks as planned; defer all run/commit steps until the user authorizes them. An unexecuted check is not a completed verification gate.
- `Tester/Program.cs` is a user-maintained DOCX→PDF demo. Do not replace it with a test runner or alter its `Hello.docx`/`Hello.pdf` behavior during this phase.

## Review focus

1. Absent property vs explicit false/zero: Task 3 and Task 4 pin these separately.
2. Cyclic, missing, duplicate, or wrong-type style references: Task 2 defines outcomes and checks termination.
3. Empty paragraphs and paragraph-mark formatting: Task 6 verifies metrics without leaking mark properties into ordinary run text.
4. Missing theme/font data on Linux: Task 5 pins deterministic resolution; Task 8 verifies font-data/export compatibility when runs are authorized.
5. A second document with no styles/defaults: Task 7 proves resolver state is replaced, including when the same visitor instance is reused.

## File and interface map

| File | Responsibility |
|---|---|
| Create `OpenXMLLayouter/Formatting/StyleResolver.cs` | Style index, default selection, basedOn traversal, malformed-reference policy. |
| Create `OpenXMLLayouter/Formatting/StyleResolver.Paragraph.cs` | Effective supported paragraph properties and merged/cleared tab stops. |
| Create `OpenXMLLayouter/Formatting/StyleResolver.Run.cs` | Effective supported run properties, toggle semantics, Latin theme-font lookup. |
| Create `OpenXMLLayouter/Formatting/ResolvedFormatting.cs` | Two internal immutable result records, carrying only values current models consume. |
| Modify `OpenXML-Tools/OpenXML_Extensions.cs`, `Visitors/IOpenXmlVisitor.cs` | Package enter/leave callbacks that provide context without special-casing LayoutVisitor. |
| Modify `OpenXML-Tools/Visitors/LayoutVisitor/*.cs` | Load/reset the resolver; apply each effective property once; retain text/control-character order. |
| Modify `Models/Elements/ParagraphElement.cs` only if needed | Store resolved empty-line font metrics inputs without adding dummy visible source text. |
| Create `OpenXMLLayouter/Properties/AssemblyInfo.cs` | Grant internal access to the checks assembly; do not make resolver internals public solely for checks. |
| Create `OpenXMLLayouter.Checks/OpenXMLLayouter.Checks.csproj`, `Program.cs` | Dependency-free console check entry point with named groups and `all`. |
| Create `OpenXMLLayouter.Checks/DocumentFixture.cs`, `FormattingChecks.cs`, `PdfChecks.cs` | In-memory DOCX fixtures, formatting assertions, and PDF integration checks. |
| Modify both solution files and reference/support docs | Include checks and record the supported subset and verification state. |

Paths shortened above beginning with `OpenXML-Tools` or `Models` are under `OpenXMLLayouter/`.

### Exact internal contracts

```csharp
// Namespace: OpenXMLLayouter.Formatting
internal sealed partial class StyleResolver
{
    internal StyleResolver(Styles? styles, DocumentFormat.OpenXml.Drawing.Theme? theme);
    internal IReadOnlyList<Style> GetStyleChain(string? styleId, StyleValues expectedType);
    internal void SetRunDefaults(RunPropertiesBaseStyle? defaults);
    internal void SetParagraphDefaults(ParagraphPropertiesBaseStyle? defaults);
    internal ResolvedParagraphStyle ResolveParagraph(Paragraph paragraph);
    internal ResolvedRunStyle ResolveRun(Paragraph paragraph, Run? run);
}

internal sealed record ResolvedRunStyle(
    string FontFamily, double FontSize, bool Bold, bool Italic);

internal sealed record ResolvedParagraphStyle(
    double LeftIndent, double RightIndent, double FirstLineIndent,
    double SpaceBefore, double SpaceAfter, double LineSpacing,
    IReadOnlyList<double> TabStops);
```

The method declarations above specify contracts, not code to paste as class bodies. Results contain effective values; intermediate property absence must remain distinct during resolution. `ResolveRun(paragraph, null)` resolves the paragraph mark/empty line, including its direct mark properties; an actual run must not inherit those direct mark properties.

Package callbacks to add to `IOpenXmlVisitor` with default no-op bodies:

```csharp
void Visit(WordprocessingDocument document) { }
void Leave(WordprocessingDocument document) { }
```

These are package-context callbacks, not additions to the element type switch. Validate the main part/body as today, enter the package, visit defaults/settings/body in source-defined order, and leave the package after successful traversal. Do not change the existing exception/unwinding contract as unrelated work.

## Task 1 — Establish an independent regression entry point

**Files:** create the checks project/runner/fixture helper listed above; modify `OpenXMLLayouter.sln` and `OpenXMLLayouter.slnx`.

**Consumes:** current public document visitor/model/PDF APIs.
**Produces:** `DocumentFixture.Open(Body body, Styles? styles = null, Settings? settings = null, DocumentFormat.OpenXml.Drawing.Theme? theme = null)` returns an `IDisposable` fixture owning its stream and `WordprocessingDocument`; `fixture.Document` exposes the open document. The runner accepts `baseline`, `styles`, `paragraph`, `run`, `theme`, `empty`, `integration`, `pdf`, or `all`, returns nonzero on failure, and never writes over user files.

- [ ] Create checks for a document without styles; direct 24-half-point size becomes 12 points; a one-inch margin yields `(72,72)`; two runs advance; two paragraphs advance; default/left tabs retain their measured gaps.
- [ ] Add a single `Check(bool condition, string message)` assertion helper and in-memory fixture construction; no mocks or new packages.
- [ ] Planned baseline command: `dotnet run --project OpenXMLLayouter.Checks -- baseline`. Expected: all baseline checks pass, or failures are recorded/fixed before style changes. **Deferred under the no-run instruction.**
- [ ] Add the project to both solutions without changing Tester's entry point.
- [ ] Record baseline evidence and make a focused commit only if execution/commits are later authorized.

## Task 2 — Index styles and traverse inheritance safely

**Files:** `StyleResolver.cs`, `Properties/AssemblyInfo.cs`, `FormattingChecks.cs`.

**Consumes:** SDK `Styles`, `Style`, and `BasedOn` data.
**Produces:** the constructor and `GetStyleChain(...)` contract above; root-to-leaf styles of the requested type.

- [ ] Write `StyleChain_IsRootToLeaf`: A←B←C resolves `[A,B,C]` without mutating the source styles.
- [ ] Write `StyleChain_MissingReferenceUsesAvailableChain`: a missing requested ID returns an empty explicit chain; a missing parent stops traversal at the last available style. Default-style fallback is applied by resolution, not fabricated as an explicit ID match.
- [ ] Write `StyleChain_CycleAndDuplicateIdsFail`: A→B→A and duplicate nonempty IDs raise `InvalidDataException`; termination is mandatory.
- [ ] Write `StyleChain_WrongTypeParentIgnored`: a character style cannot contribute as a paragraph-style parent.
- [ ] Planned RED: `dotnet run --project OpenXMLLayouter.Checks -- styles`. Expected: the new behavior is absent before implementation. **Deferred.**
- [ ] Implement document-scoped style lookup, default paragraph/character-style selection, and visited-ID cycle detection. Ignore entries without usable IDs for lookup; do not introduce global style caches.
- [ ] Planned GREEN: run `styles`, then `all`; expect all checks pass. **Deferred.**

## Task 3 — Resolve supported paragraph properties

**Files:** `StyleResolver.Paragraph.cs`, `ResolvedFormatting.cs`, `FormattingChecks.cs`.

**Consumes:** Task 2's chain lookup/default selection and document paragraph defaults.
**Produces:** `SetParagraphDefaults(...)` and `ResolveParagraph(Paragraph)` returning `ResolvedParagraphStyle`.

- [ ] Write `ParagraphStyle_DirectOverridesInherited`: defaults left=720, base style first-line=360, child style before=120, direct left=1440 produce left=72, first-line=18, before=6 points.
- [ ] Write `ParagraphStyle_AbsentAndZeroDiffer`: direct after=`0` overrides inherited after=`240`; an absent direct value retains 12 points.
- [ ] Write `ParagraphStyle_DefaultAndExplicitSelection`: missing `pStyle` uses the selected default paragraph style; a recognized explicit style uses its own chain. Pin the missing-style fallback to the source's default behavior.
- [ ] Write `ParagraphStyle_TabsMergeAndClear`: inherited stops at 1440/2160 twips, direct clear at 1440 and add at 2880 yield `[108,144]` points.
- [ ] Planned RED: `dotnet run --project OpenXMLLayouter.Checks -- paragraph`. **Deferred.**
- [ ] Resolve document defaults → selected paragraph chain → direct paragraph properties for the supported subset. Process each attribute independently; merge tabs by position; apply hanging/first-line exclusivity according to the source rather than retaining incompatible inherited values.
- [ ] Validate/convert effective values using invariant culture. Do not reject an overridden unsupported line-spacing setting before the final effective value is known. Retain the current supported automatic-spacing restriction after resolution.
- [ ] Planned GREEN: run `paragraph`, then `all`. Expected: literal point values and sorted stops match. **Deferred.**

## Task 4 — Resolve run formatting with correct toggles

**Files:** `StyleResolver.Run.cs`, `ResolvedFormatting.cs`, `FormattingChecks.cs`.

**Consumes:** Task 2's style chains, paragraph selection, and run defaults.
**Produces:** `SetRunDefaults(...)` and the non-theme portion of `ResolveRun(Paragraph, Run?)`.

- [ ] Write `RunStyle_Hierarchy`: defaults size=20, paragraph-style size=24, character-style size=28, direct size=32 resolve to 16 points; omitting each later layer exposes 14, then 12, then 10.
- [ ] Write `RunStyle_FontAttributesMergeIndividually`: a direct size change retains an inherited family and italic property.
- [ ] Write `RunStyle_DirectFalseDisablesBold`: inherited bold=true plus direct `<w:b w:val="false"/>` resolves false.
- [ ] Write `RunStyle_TogglesAreNotLastWriterWins`: a base style with bold on and derived style with bold on toggle to false; a derived style with bold false leaves the inherited state unchanged. Verify against the source toggle rules before coding the overlay.
- [ ] Write `RunStyle_EmptyPropertiesDoNotEraseDefaults`: empty `rPr` retains the resolved family/size/style.
- [ ] Planned RED: `dotnet run --project OpenXMLLayouter.Checks -- run`. **Deferred.**
- [ ] Apply the supported document/paragraph-style/character-style/direct hierarchy; process style toggles separately from absolute direct assignments. Preserve font-size validation and half-point conversion. Use Calibri/11 only as the current documented fallback after applicable values are exhausted.
- [ ] Planned GREEN: run `run`, then `all`. **Deferred.**

## Task 5 — Resolve Latin theme fonts

**Files:** `StyleResolver.Run.cs`, `FormattingChecks.cs`.

**Consumes:** the constructor's DrawingML `Theme` and effective `RunFonts` attributes.
**Produces:** complete `ResolvedRunStyle.FontFamily` for Latin text.

- [ ] Write `ThemeFont_MajorAndMinor`: theme major Latin=`DejaVu Serif`, minor Latin=`DejaVu Sans`; `majorAscii` resolves Serif and `minorAscii` resolves Sans.
- [ ] Write `ThemeFont_OverridesItsPairedLiteral`: an effective theme attribute is honored over its paired literal attribute according to the source `rFonts` rules; do not treat theme names as font-family strings.
- [ ] Write `ThemeFont_MissingThemeUsesDocumentedFallback`: absent theme/font entries produce a deterministic literal/default fallback, not a null family or Windows-only lookup.
- [ ] Planned RED: `dotnet run --project OpenXMLLayouter.Checks -- theme`. **Deferred.**
- [ ] Resolve effective ASCII/high-ANSI theme references through the major/minor Latin font entries. Retain the current font engine for actual family availability/fallback. Document script-specific theme references as outside this phase.
- [ ] Planned GREEN: run `theme`, then `all`. **Deferred.**

## Task 6 — Resolve paragraph marks and empty-line metrics

**Files:** `StyleResolver.Run.cs`, paragraph/model/layout files only where needed, `FormattingChecks.cs`.

**Consumes:** Tasks 3–5 and `ResolveRun(paragraph, null)`.
**Produces:** correct effective font inputs for empty paragraph line metrics.

- [ ] Write `EmptyParagraph_UsesParagraphMark`: paragraph-style size=24 plus direct paragraph-mark size=40 resolves an empty line's font to 20 points.
- [ ] Write `ParagraphMark_DoesNotOverrideRealRun`: the same paragraph with ordinary unformatted text retains the paragraph-style size of 12 points for that run.
- [ ] Write `EmptyParagraph_DoesNotInventSourceCharacters`: its arranged line has positive height, while source content remains empty.
- [ ] Planned RED: `dotnet run --project OpenXMLLayouter.Checks -- empty`. **Deferred.**
- [ ] Resolve mark properties only for mark/empty-line measurement. Reuse existing empty-line handling where possible; if the current synthetic empty text node is retained, it must stay empty and clearly represent the mark rather than source text.
- [ ] Planned GREEN: run `empty`, then `all`. **Deferred.**

## Task 7 — Wire document-scoped resolution into the existing visitor

**Files:** `IOpenXmlVisitor.cs`, `OpenXML_Extensions.cs`, `LayoutVisitor_Properties.cs`, `_DocumentDefaults.cs`, `_Paragraph.cs`, `_Run.cs`, `_Styling.cs`, `_TopElements.cs`, and `FormattingChecks.cs`.

**Consumes:** all resolver methods above.
**Produces:** the unchanged public document→FlowDoc pipeline with effective formatting values in current model properties.

- [ ] Write `DocumentAccept_UsesStylesWithoutCallerChanges`: the existing parameterless visitor call yields a styled heading with the expected family/size/indent.
- [ ] Write `DocumentAccept_DoesNotTreatStylesAsContent`: style definitions cannot create document paragraphs/text or apply control characters as body content.
- [ ] Write `VisitorReuse_ResetsStylesThemeAndDefaults`: visit one styled document and then an unrelated document without styles/defaults using the same visitor; second output uses only its own/default values.
- [ ] Write `BodyAccept_StillSupportsDirectFormatting`: visiting a standalone body retains the current no-package baseline behavior.
- [ ] Write `ExistingGenericVisitor_StillReceivesCallbacks`: default package callbacks do not force unrelated visitor implementations to add methods.
- [ ] Planned RED: `dotnet run --project OpenXMLLayouter.Checks -- integration`. **Deferred.**
- [ ] Add the package callbacks and load a fresh resolver at package entry from `MainDocumentPart.StyleDefinitionsPart?.Styles` and `ThemePart?.Theme`. Initialize an empty resolver for standalone-body traversal.
- [ ] Route the existing document-default callbacks into `SetRunDefaults`/`SetParagraphDefaults`; retain their existing public traversal behavior.
- [ ] Resolve a paragraph before its child traversal and a run before its text callbacks. Retain source paragraph/run context only while needed by the visitor.
- [ ] Copy effective values into existing model fields. Remove duplicate property application from visitor callbacks; defaults/style/direct settings must not be applied again while traversing property child elements.
- [ ] Preserve break/tab generation, unsupported-content checks, and `Leave(Body)` arrangement.
- [ ] Planned GREEN: run `integration`, then `all`. **Deferred.**

## Task 8 — Verify layout/PDF/Linux integration and document the subset

**Files:** `OpenXMLLayouter.Checks/PdfChecks.cs`, checks runner/project, `README.md`, `docs/openxml/CURRENT-SUPPORT.md`, and relevant style catalog statuses. Change layout/PDF/font code only if the checks expose a real integration issue.

**Consumes:** the public pipeline from Task 7 and existing `PdfExporter.Create(FlowDoc)`.
**Produces:** integration evidence for the phase and updated support documentation.

- [ ] Write `StyledText_ChangesMeasuredGeometry`: changing a style's effective size changes measured width/height while retaining the original text.
- [ ] Write `StyledText_ProducesPdfText`: create the PDF in memory, reopen it with PDFsharp, assert expected page dimensions and real text drawing operations. Verify the effective model family/size/bold/italic independently of PDF serialization details.
- [ ] Write `LinuxFontFallback_MeasureAndExportAgree`: resolve an intentionally unavailable family via SkiaSharp and the PDF font resolver and assert matching selected font identity/data suitability; then serialize a styled fixture without Windows APIs.
- [ ] Planned RED/GREEN integration command: `dotnet run --project OpenXMLLayouter.Checks -- pdf`, followed by `dotnet run --project OpenXMLLayouter.Checks -- all`. Expected: all named checks pass; failures identify the actual unsupported assumption. **Deferred.**
- [ ] Planned compile command: `dotnet build OpenXMLLayouter.sln`; planned Linux command in the intended runtime image: `dotnet run --project OpenXMLLayouter.Checks -- all`. **Deferred.** Do not add Docker/CI scaffolding solely for this plan.
- [ ] Independently inspect one styled PDF before claiming visual fidelity. Text operators alone do not prove correct appearance.
- [ ] Update documentation with the exact supported style/font/property subset, known omissions, and which verification commands actually ran.
- [ ] Review the phase diff and all affected callers. Commit only if authorized and after verification; do not include unrelated user edits or fixtures.

## Phase exit and next plan

P1 exits when the named checks have actually passed on the intended platform,
the style-aware public pipeline retains baseline behavior, and documentation
distinguishes supported formatting from deferred features. If runs remain
disabled, implementation may be written at the user's request but must be
reported as **unverified**, not as a passed phase.

Then write the task-level P2 plan against the resulting model. Table/numbering
formatting contributions and script-specific fonts must be inserted according
to the full style hierarchy when their phases arrive; this partial resolver
must not be described as the complete Word style system.
