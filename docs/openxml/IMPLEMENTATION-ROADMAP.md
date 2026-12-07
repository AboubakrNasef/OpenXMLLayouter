# Implementation roadmap

[Reference home](README.md) · [Current support](CURRENT-SUPPORT.md)

For deliverables, dependencies, file changes, and acceptance checks, use the
[delivery plan](../superpowers/plans/2026-11-09-word-layout-delivery-plan.md) and
[detailed Phase 1 plan](../superpowers/plans/2026-11-09-word-layout-phase-1-formatting.md).

This order is a proposal for this renderer, not the order required by ECMA-376.
Complete each stage with a small DOCX fixture before building on it. The catalogs
cover the supplied 2006 specification; supporting that specification is a much
larger goal than displaying common Word documents accurately.

## Completion rule for an individual feature

- [ ] Identify the XML namespace, local name, parent context, part, and relationship targets.
- [ ] Read the linked specification entry, including absent-value and inheritance rules.
- [ ] Parse into the existing composite or resolved formatting; avoid one visible node per property.
- [ ] Measure and place the feature using points and a documented coordinate system.
- [ ] Render it through a model visitor, without redoing layout in the PDF visitor.
- [ ] Add a fixture with direct formatting, inherited formatting, and a relevant edge case.
- [ ] Verify expected text, positions, and PDF appearance; record any deliberate limitation.

## 1. Define the model and preservation boundaries

Read [foundations](FOUNDATIONS.md), [main document story](reference/2-2-main-document-story.md),
and [custom markup](reference/2-5-custom-markup.md).

- [ ] Distinguish source nodes, resolved formatting, measured fragments, lines, pages, and stories.
- [ ] Specify which source IDs and relationships must survive parsing.
- [ ] Define a visible-content policy for unknown markup, alternate content, and revision content.
- [ ] Diagnose unsupported visible content rather than silently giving it misleading coordinates.
- [ ] Keep metadata and formatting definitions out of the visible flow tree unless they produce content.

Touch: `Models`, `OpenXML_Extensions`, and the OpenXML visitor.
Fixture: paragraphs wrapped in hyperlinks/content controls, with a bookmark and an unknown extension.

## 2. Resolve formatting and styles before measurement

Read [styles](reference/2-7-styles.md),
[style hierarchy](reference/2-7-2-style-hierarchy.md),
[document defaults](reference/2-7-4-document-defaults.md), and
[fonts](reference/2-8-fonts.md).

- [ ] Resolve document defaults, referenced paragraph styles, character styles, and direct properties in the specified order.
- [ ] Follow `basedOn` references with cycle and missing-target handling.
- [ ] Implement toggle properties using the style-specific rules; presence is not always equivalent to assignment.
- [ ] Resolve theme font/color references and script-specific font choices.
- [ ] Preserve property absence separately from explicit false/zero values.
- [ ] Account for paragraph-mark formatting when determining empty-line metrics.

Touch: parsing/property resolution, `ParagraphElement`, `TextElement`, and font selection.
Fixture: an inherited style with a direct override, an explicit disabled property, and an empty styled paragraph.

## 3. Finish ordinary paragraph and run formatting

Read [paragraphs](reference/2-3-1-paragraphs.md),
[run properties](reference/2-3-2-run.md), and [run content](reference/2-3-3-run-content.md).

- [ ] Complete indentation rules, including character-based and bidi forms where supported.
- [ ] Support exact/at-least line spacing as well as automatic spacing.
- [ ] Implement paragraph spacing interaction and contextual spacing.
- [ ] Add horizontal alignment, justification, text color, underline, strike, highlight, and shading.
- [ ] Support vertical alignment, superscript/subscript, character spacing, and text scaling.
- [ ] Make visibility decisions for hidden text explicit.

Touch: resolved formatting, `FlowLayout`, `TextFragment`, and PDF drawing.
Fixture: mixed font sizes/styles, a justified paragraph, and two paragraphs with interacting spacing.

## 4. Make line breaking and tabs reliable

Read the `tab`, `tabs`, `br`, `t`, `softHyphen`, and `noBreakHyphen` entries in the
[paragraph](reference/2-3-1-paragraphs.md) and [run-content](reference/2-3-3-run-content.md) catalogs.

- [ ] Measure and break a word coherently even when its formatting splits it across runs.
- [ ] Preserve whitespace, nonbreaking spaces, nonbreaking hyphens, and soft-hyphen behavior.
- [ ] Handle ordinary, manual, and optional breaks separately.
- [ ] Validate existing left/default tabs and their behavior near line ends.
- [ ] Add center/right/decimal tabs by measuring the following tab-aligned segment, including across runs.
- [ ] Add tab leaders and absolute-position tabs with their own alignment rules.
- [ ] Introduce shaping and bidirectional ordering before claiming Arabic/complex-script fidelity.

Touch: `FlowLayout`, measured line representation, font/shaping integration, and PDF fragments.
Fixture: one word split across differently formatted runs, tabbed columns, and mixed-direction text.

## 5. Add real pages and sections

Read [sections](reference/2-6-sections.md), plus `pageBreakBefore`, `keepNext`,
`keepLines`, and `widowControl` in [paragraphs](reference/2-3-1-paragraphs.md).

- [ ] Retain page height and bottom margin, orientation, gutter, and section break type.
- [ ] Introduce page ownership and page-relative coordinates in the flow model.
- [ ] Split lines and paragraphs across page boundaries without duplicating or losing text.
- [ ] Support explicit page breaks and section transitions before continuous/multicolumn sections.
- [ ] Apply keep-with-next, keep-lines, and widow/orphan constraints.
- [ ] Preserve page-numbering metadata independently from physical PDF page indexes.

Touch: `FlowDoc`, page/section representation, `FlowLayout`, and `PdfExportVisitor`.
Fixture: text spanning two pages, a forced break, a keep-with-next heading, and a landscape section.

## 6. Lay out headers and footers as separate stories

Read [headers and footers](reference/2-10-headers-and-footers.md).

- [ ] Resolve header/footer references through the owning part's relationships.
- [ ] Select default/first/even stories according to section settings.
- [ ] Reserve and place header/footer areas on each page.
- [ ] Reuse applicable stories across pages without reparenting a single mutable layout object.
- [ ] Handle page-number fields using the field-update policy from stage 10.

Touch: part collection, page arrangement, reusable story layout, and PDF page traversal.
Fixture: different first-page and even-page headers, then a section with different references.

## 7. Add list numbering

Read [numbering](reference/2-9-numbering.md) and [numbering styles](reference/2-7-6-numbering-styles.md).

- [ ] Resolve numbering instances, abstract definitions, levels, and overrides.
- [ ] Generate labels using number format, level text, start/restart, and suffix rules.
- [ ] Place labels and list tabs using effective paragraph/level indentation.
- [ ] Keep counters consistent across intervening paragraphs and section/page boundaries.

Touch: numbering-definition resolution, paragraph formatting, generated inline content, and layout.
Fixture: bullets, a three-level list, a restarted list, and mixed list/non-list paragraphs.

## 8. Introduce tables from the grid outward

Read [tables](reference/2-4-tables.md) and [table styles](reference/2-7-5-table-styles.md).

- [ ] Add table/row/cell composites; keep cell paragraphs under their actual parent.
- [ ] Resolve the table grid, preferred widths, indentation, cell margins, and spacing.
- [ ] Implement fixed layout before the more demanding autofit algorithm.
- [ ] Handle grid spans, vertical merges, cell alignment, borders, and shading.
- [ ] Measure cell content before determining row heights.
- [ ] Add nested tables, repeating header rows, and pagination/row-splitting behavior.
- [ ] Resolve conditional table-style formatting in its proper hierarchy.

Touch: model composites, OpenXML visitors, width/height measurement, pagination, and PDF drawing.
Fixture: a basic table, merged cells, unequal-width cells, a nested table, and a multipage table.

## 9. Add drawings and positioned content

Read [shared dependencies](SHARED-DEPENDENCIES.md), especially the Word DrawingML inventory,
plus `drawing`, `pict`, and `txbxContent` in the Word catalogs.

- [ ] Resolve image relationships and media from the part containing the drawing.
- [ ] Implement inline image size/crop/transform before floating shapes.
- [ ] Add anchors, offsets, stacking, overlap, and each supported wrap mode.
- [ ] Lay out text boxes as their own content regions with coordinate transforms.
- [ ] Decide a legacy VML conversion/preservation policy.
- [ ] Add charts/diagrams only after deciding whether to render their source or use an explicit cached-image policy.

Touch: asset resolution, new visible composites, placement/exclusion areas, and PDF drawing.
Fixture: an inline image, a floating wrapped image, and a textbox anchored to a paragraph.

## 10. Add hyperlinks and a deliberate field policy

Read [fields and hyperlinks](reference/2-16-fields-hyperlinks.md),
[field definitions](reference/2-16-5-field-definitions.md), and [bookmarks](reference/2-13-6-bookmarks.md).

- [ ] Pair complex field boundaries; distinguish instructions from cached result content.
- [ ] Render cached results first, documenting which fields are recalculated.
- [ ] Recalculate pagination-dependent fields after layout and define how stabilization is detected.
- [ ] Add PDF hyperlinks and internal destinations without executing field instructions.
- [ ] Preserve unknown fields; do not automatically fetch remote content, run macros, or perform mail merge.

Touch: source parsing, field state/result representation, layout iteration where needed, and PDF annotations.
Fixture: a hyperlink, an internal bookmark link, PAGE/NUMPAGES, a stale field result, and an unknown field.

## 11. Add footnotes, endnotes, and comments

Read [footnotes/endnotes](reference/2-11-footnotes-and-endnotes.md) and
[comments](reference/2-13-4-comments.md).

- [ ] Resolve references into their story parts, preserving note/comment IDs.
- [ ] Place note markers and reserve page space for footnotes.
- [ ] Reflow page content when adding a footnote changes the available height.
- [ ] Define endnote placement, numbering, separators, and continuation behavior.
- [ ] Choose whether comments become PDF annotations, an appendix, or preserved nonvisible metadata.

Touch: story collection, numbering, page layout iteration, and PDF notes/annotations.
Fixture: a footnote near a page boundary, repeated note references, and a comment spanning runs.

## 12. Handle revisions and other crossing annotations

Read [annotations](reference/2-13-annotations.md),
[revisions](reference/2-13-5-revisions.md), and [range permissions](reference/2-13-7-range-permissions.md).

- [ ] Define final/original/markup display modes as a product decision.
- [ ] Pair range markers even when their boundaries cross paragraph or table boundaries.
- [ ] Apply inserted/deleted text and property-change history according to the chosen mode.
- [ ] Preserve bookmarks, proofing markers, and permissions without rendering accidental glyphs.

Fixture: crossed bookmark/comment ranges, tracked text changes, and tracked paragraph properties.

## 13. Add structured content and specialist stories

Read [content controls](reference/2-5-2-structured-document-tags.md),
[custom XML](reference/2-5-1-custom-xml-and-smart-tags.md),
[glossary](reference/2-12-glossary-document.md), and [mail merge](reference/2-14-mail-merge.md).

- [ ] Preserve wrapper semantics while laying out their visible content.
- [ ] Define behavior for placeholders, bound content, building blocks, and alternate import content.
- [ ] Keep editing/data-binding/mail-merge operations distinct from rendering the supplied document.
- [ ] Decide which specialist stories are visible and which are preserved only.

Fixture: a placeholder content control, a data-bound control, and unsupported imported content.

## 14. Add mathematical layout and remaining shared vocabularies

Use [the Math inventory](shared/math.md) and [shared dependency overview](SHARED-DEPENDENCIES.md).

- [ ] Model equation structures before rendering them: fractions, radicals, scripts, matrices, and delimiters.
- [ ] Measure mathematical baselines and stretching operators using appropriate fonts.
- [ ] Integrate inline and display equations with line/page layout.
- [ ] Resolve bibliography/custom-property references only where they affect displayed content.

Fixture: an inline fraction, a display equation, nested scripts, and a matrix.

## 15. Work through remaining settings and conformance gaps

Read [document settings](reference/2-15-1-document-settings.md),
[compatibility settings](reference/2-15-3-compatibility-settings.md),
[web settings](reference/2-15-2-web-page-settings.md), and
[simple types](reference/2-18-simple-types.md).

- [ ] Classify every remaining setting and element: implemented, preserved, intentionally ignored, or explicitly rejected.
- [ ] Check boundary values, absent values, malformed references, unsupported namespaces, and resource limits.
- [ ] Establish document-based regression cases for the supported subset.
- [ ] Validate output against the supported semantics; a recognized SDK class alone does not establish conformance.
- [ ] Add modern ISO/Office references separately before claiming coverage beyond this 2006 edition.

## Recommended next change in this repository

Start with **stage 2: formatting/style resolution**. Existing coordinates depend
on measured fonts and paragraph formatting; ignoring style references can make
every later layout stage wrong. Then complete line metrics and introduce real
pages before adding tables or floating drawings.
