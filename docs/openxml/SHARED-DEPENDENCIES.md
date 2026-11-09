# Shared dependencies used by Word documents

[Reference home](README.md) · [Roadmap](IMPLEMENTATION-ROADMAP.md)

The WordprocessingML `w:*` chapter is not the whole content of a Word package. A complete renderer must also process selected shared vocabularies and package relationships. The following focused inventories were extracted from the supplied PDF; they are separate from the 993 WordprocessingML chapter entries.

| Source family | Inventory | Sections cataloged |
|---|---|---|
| WordprocessingML DrawingML | [drawing-word](shared/drawing-word.md) | 29 |
| Legacy Word VML integration | [vml-word](shared/vml-word.md) | 14 |
| Office Math | [math](shared/math.md) | 145 |
| Bibliography | [bibliography](shared/bibliography.md) | 80 |
| Office document relationship IDs | [relationships](shared/relationships.md) | 2 |
| Custom XML schema references | [schema-references](shared/schema-references.md) | 3 |

## Wider dependency chapters to consult

These chapters are referenced, not exhaustively converted into the Word-focused inventories above. Their vocabularies also serve spreadsheets and presentations.

| Feature | Source in this PDF | Implementation decision |
|---|---|---|
| Drawing shapes, transforms, text, themes | [Part 4 §5.1, PDF p. 4000](../../OpenXmlSpec.pdf#page=4000) | Resolve the subset used by Word drawings; theme font/color resolution is relevant before shape rendering. |
| Pictures | [Part 4 §5.2, PDF p. 4674](../../OpenXmlSpec.pdf#page=4674) | Resolve image relationship, transforms, crop, fill, and effects. |
| Charts | [Part 4 §5.7, PDF p. 4772](../../OpenXmlSpec.pdf#page=4772) | Choose native chart layout or an explicit cached-image/preservation policy. |
| Diagrams | [Part 4 §5.9, PDF p. 4982](../../OpenXmlSpec.pdf#page=4982) | Resolve diagram data/layout/style relationships or document a deliberate limitation. |
| Legacy VML | [Part 4 §6.1, PDF p. 5132](../../OpenXmlSpec.pdf#page=5132) | Word-specific VML wrappers depend on these shapes, fills, paths, and textboxes. |
| Office VML extensions | [Part 4 §6.2, PDF p. 5542](../../OpenXmlSpec.pdf#page=5542) | Preserve/interpret extra legacy drawing and object information. |
| Extended/custom properties and variants | [Part 4 §§7.2–7.4, PDF p. 5892](../../OpenXmlSpec.pdf#page=5892) | Mostly metadata; can supply values to displayed fields. |
| Custom XML data properties | [Part 4 §7.5, PDF p. 5928](../../OpenXmlSpec.pdf#page=5928) | Resolve storage identity/schema metadata for data-bound content. |
| Images, font parts, embedded objects, and packages | [Part 1 §15, PDF p. 148](../../OpenXmlSpec.pdf#page=148) | Resolve media safely through package relationships; not all payloads are XML. |
| Markup compatibility | [Part 5, PDF p. 6007](../../OpenXmlSpec.pdf#page=6007) | Select supported choices/fallback once; do not render every branch. |

## Suggested order

1. Relationship resolution and themes/fonts, alongside ordinary paragraph formatting.
2. Inline pictures, then anchors/wrap modes and textboxes after pagination exists.
3. Equations as structured inline/display content.
4. Legacy VML and specialist chart/diagram rendering according to the supported-document scope.
5. Metadata/bibliography/custom XML only where needed for visible results or preservation.

A namespace being recognized by the SDK does not mean every feature in that namespace must be implemented immediately. Record the supported subset explicitly.
