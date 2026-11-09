# 2.17.3 — External Content Import

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.17.3. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Decide whether this section changes visible layout, contributes a content container, or stores metadata/references. Preserve source context and avoid treating every XML node as a visible FlowElement.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.17.3](#s-2-17-3) | External Content Import | topic |
| [2.17.3.1](#s-2-17-3-1) | altChunk (Anchor for Imported External Content) | element |
| [2.17.3.2](#s-2-17-3-2) | altChunkPr (External Content Import Properties) | element |
| [2.17.3.3](#s-2-17-3-3) | matchSrc (Keep Source Formatting on Import) | element |

<a id="s-2-17-3"></a>

## 2.17.3 — External Content Import

Source: [Part 4 §2.17.3, printed p. 1622, PDF p. 2411](../../../OpenXmlSpec.pdf#page=2411).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

When generating WordprocessingML documents, it is sometimes necessary to include existing document content (henceforth called external content) within the document. External content in a document is typically included because it was stored in a format other than the WordprocessingML format defined by this Office Open XML Standard. In order to facilitate the inclusion of such content without requiring its conversion as a prerequisite to its inclusion in a document, WordprocessingML includes the facility for applications to implement the import of external content in any format as part of a WordprocessingML document. This functionality, called external content import, allows the inclusion …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-17-3-1"></a>

## 2.17.3.1 — altChunk (Anchor for Imported External Content)

Source: [Part 4 §2.17.3.1, printed p. 1622, PDF p. 2411](../../../OpenXmlSpec.pdf#page=2411).

**Kind:** element. **Project status:** Explicitly rejected in the current layout path (code inspection only).

This element specifies a location within a document for the insertion of the contents of a specified file containing external content to be imported into the main WordprocessingML document. The specified file's contents should appear at the specified location within the document, and may henceforth be emitted as regular WordprocessingML without distinction to its origin. The location of the external content to be imported shall be specified by the relationship whose Id attribute matches the id attribute on this element. If the relationship type of the relationship specified by this element is not http://schemas.openxmlformats.org/officeDocument/2006/afChunk, is not present, or does not …

**XML:** `w:altChunk`.

**SDK candidates:** `Wordprocessing.AltChunk`.

**Schema type declarations:** `CT_AltChunk`.

**Referenced schema/base types:** `CT_AltChunkPr`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); docPartBody (§2.12.6); endnote (§2.11.2); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); tc (§2.4.62); txbxContent (§2.17.1.1).

**Child element references:** `altChunkPr` (§2.17.3.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `r:id` | `reference/inline` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-17-3-2"></a>

## 2.17.3.2 — altChunkPr (External Content Import Properties)

Source: [Part 4 §2.17.3.2, printed p. 1624, PDF p. 2413](../../../OpenXmlSpec.pdf#page=2413).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of properties which shall be applied to the import of the external content specified by the parent altChunk element. Within this Office Open XML Standard, only one property is specified.

**XML:** `w:altChunkPr`.

**SDK candidates:** `Wordprocessing.AltChunkProperties`.

**Schema type declarations:** `CT_AltChunkPr`.

**Referenced schema/base types:** `CT_OnOff`.

**Parent contexts:** altChunk (§2.17.3.1).

**Child element references:** `matchSrc` (§2.17.3.3).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-17-3-3"></a>

## 2.17.3.3 — matchSrc (Keep Source Formatting on Import)

Source: [Part 4 §2.17.3.3, printed p. 1625, PDF p. 2414](../../../OpenXmlSpec.pdf#page=2414).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies if any style definitions present in the imported content shall be overridden by identical styles present in the host WordprocessingML document. If this element's val attribute is true, then any style exists in both the imported content and main document shall be maintained on the imported content by redefining the style name and/or ID as needed. Conversely, if this element's val attribute is false, any style which exists in both the imported content and main document shall apply the style form the main document in place of the style in the imported content. If this element is …

**XML:** `w:matchSrc`.

**SDK candidates:** `Wordprocessing.MatchSource`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** altChunkPr (§2.17.3.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
