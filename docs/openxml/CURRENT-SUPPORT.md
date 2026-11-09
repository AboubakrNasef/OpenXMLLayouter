# Current implementation: inspection baseline

[Reference home](README.md) · [Roadmap](IMPLEMENTATION-ROADMAP.md)

This file records source inspection during reference preparation. **No builds,
application runs, document rendering, or tests were executed for this task.**
“Partial” means a code path exists, not that the feature conforms to the source.

| Area | Observed path | Remaining work |
|---|---|---|
| XML traversal | Explicit `Visit`/`Leave` type dispatch and generic fallback | Add semantic handlers deliberately; fallback alone is not support. |
| Package entry | Main part/body plus document defaults and default tab interval | Other story parts, full relationship resolution, compatibility processing. |
| Composite model | Document → paragraphs → text → positioned fragments | Pages, sections, lines, tables/cells, drawings, and separate stories. |
| Text positioning | SkiaSharp measurement, basic wrapping and shared line baselines | Shaping, bidi ordering, words spanning runs, typographic line breaking. |
| Fonts | Family/size/bold/italic with a Skia-backed PDF font resolver | Style/theme/script resolution, embedded fonts, font-collection support. |
| Paragraphs | Basic indents, before/after spacing, automatic spacing multiples ≥1 | Exact/at-least spacing, alignment/justification, spacing interaction, borders/shading. |
| Tabs | Tab characters, default/custom left stops, interval settings, gap fragments | Center/right/decimal/leader and absolute-position tabs. |
| Page geometry | Single-section page width and top/left/right margins | Page height, bottom margin, pagination, orientation/transitions, multiple columns. |
| Breaks | Manual text line breaks | Explicit page/column breaks and paragraph pagination constraints. |
| Styles | Document defaults and some direct properties | Named styles, hierarchy, toggle-property semantics, contextual/table/list style resolution. |
| Numbering | No label-generation path identified | Definitions, counters, levels, restart, labels, and suffix/tab placement. |
| Tables | Layout visitor rejects a table | Table/row/cell composites, grids/merges, widths/heights, borders, pagination. |
| Images/drawings | Visible drawing/picture content is rejected | Relationships/assets, inline size, anchors, wrapping, textboxes. |
| Other stories | No complete page/story collection pipeline | Headers/footers, footnotes/endnotes, comments, glossary policy. |
| Fields/annotations | No complete semantic pipeline identified | Cached results, field boundaries, update policy, links/destinations, revision selection. |
| PDF output | Visitor draws positioned text onto one continuous page | True page traversal, nontext drawing, annotations, complex-script output. |

## Code to consult while implementing

- [XML traversal](../../OpenXMLLayouter/OpenXML-Tools/OpenXML_Extensions.cs)
- [XML visitor contract](../../OpenXMLLayouter/OpenXML-Tools/Visitors/IOpenXmlVisitor.cs)
- [Current layout visitor](../../OpenXMLLayouter/OpenXML-Tools/Visitors/LayoutVisitor/LayoutVisitor_Properties.cs)
- [Paragraph property handling](../../OpenXMLLayouter/OpenXML-Tools/Visitors/LayoutVisitor/LayoutVisitor_Paragraph.cs)
- [Layout/measurement pass](../../OpenXMLLayouter/Layout/FlowLayout.cs)
- [Document model](../../OpenXMLLayouter/Models/FlowDoc.cs)
- [Model visitor contract](../../OpenXMLLayouter/Visitors/IVisitor.cs)
- [PDF visitor](../../OpenXMLLayouter.Pdf/Visitors/PdfExportVisitor.cs)
- [Font resolver](../../OpenXMLLayouter.Pdf/Fonts/SkiaFontResolver.cs)

The current PDF model is a continuous canvas. Do not work around missing page
layout by silently changing text placement in the PDF visitor; add page/story
ownership to the shared arranged model first.

Update this baseline when behavior changes. Establish the actual test entry point
and available fixtures before running checks; a documented command alone is not
proof that a particular check is wired up.
