# 2.11 — Footnotes and Endnotes

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.11. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Introduce pages and section/story ownership first. Keep page-relative and document-relative coordinates distinct, then arrange the main story and dependent stories without overlap.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.11](#s-2-11) | Footnotes and Endnotes | topic |
| [2.11.1](#s-2-11-1) | continuationSeparator (Continuation Separator Mark) | element |
| [2.11.2](#s-2-11-2) | endnote (Endnote Content) | element |
| [2.11.3](#s-2-11-3) | endnote (Special Endnote List) | element |
| [2.11.4](#s-2-11-4) | endnotePr (Document-Wide Endnote Properties) | element |
| [2.11.5](#s-2-11-5) | endnotePr (Section-Wide Endnote Properties) | element |
| [2.11.6](#s-2-11-6) | endnoteRef (Endnote Reference Mark) | element |
| [2.11.7](#s-2-11-7) | endnoteReference (Endnote Reference) | element |
| [2.11.8](#s-2-11-8) | endnotes (Document Endnotes) | element |
| [2.11.9](#s-2-11-9) | footnote (Special Footnote List) | element |
| [2.11.10](#s-2-11-10) | footnote (Footnote Content) | element |
| [2.11.11](#s-2-11-11) | footnotePr (Document-Wide Footnote Properties) | element |
| [2.11.12](#s-2-11-12) | footnotePr (Section-Wide Footnote Properties) | element |
| [2.11.13](#s-2-11-13) | footnoteRef (Footnote Reference Mark) | element |
| [2.11.14](#s-2-11-14) | footnoteReference (Footnote Reference) | element |
| [2.11.15](#s-2-11-15) | footnotes (Document Footnotes) | element |
| [2.11.16](#s-2-11-16) | noEndnote (Suppress Endnotes In Document) | element |
| [2.11.17](#s-2-11-17) | numFmt (Footnote Numbering Format) | element |
| [2.11.18](#s-2-11-18) | numFmt (Endnote Numbering Format) | element |
| [2.11.19](#s-2-11-19) | numRestart (Footnote and Endnote Numbering Restart Location) | element |
| [2.11.20](#s-2-11-20) | numStart (Footnote and Endnote Numbering Starting Value) | element |
| [2.11.21](#s-2-11-21) | pos (Footnote Placement) | element |
| [2.11.22](#s-2-11-22) | pos (Endnote Placement) | element |
| [2.11.23](#s-2-11-23) | separator (Footnote/Endnote Separator Mark) | element |

<a id="s-2-11"></a>

## 2.11 — Footnotes and Endnotes

Source: [Part 4 §2.11, printed p. 833, PDF p. 1622](../../../OpenXmlSpec.pdf#page=1622).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Footnotes and endnotes are separate text storied used in documents and books to show the source of borrowed material or to enter explanatory or supplementary information which does not interrupt the normal reading flow of the document. Footnotes are typically located at the bottom of a page or beneath text being referenced, and endnotes are typically placed at the end of a document or at the end of a section. If document has been divided up into one or more sections, each section of a document may contain endnotes. Both footnotes and endnotes consist of two parts:  A note …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-11-1"></a>

## 2.11.1 — continuationSeparator (Continuation Separator Mark)

Source: [Part 4 §2.11.1, printed p. 834, PDF p. 1623](../../../OpenXmlSpec.pdf#page=1623).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a continuation separator mark within the current run. A continuation separator mark is a horizontal line which spans the width of the main story's text extents.

**XML:** `w:continuationSeparator`.

**SDK candidates:** `Wordprocessing.ContinuationSeparatorMark`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-11-2"></a>

## 2.11.2 — endnote (Endnote Content)

Source: [Part 4 §2.11.2, printed p. 835, PDF p. 1624](../../../OpenXmlSpec.pdf#page=1624).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the content of a single endnote within a WordprocessingML document. Each endnote shall be represented by a single endnote element, which may contain any valid block-level content.

**XML:** `w:endnote`.

**SDK candidates:** `Wordprocessing.Endnote`, `Wordprocessing.EndnoteSpecialReference`.

**Schema type declarations:** `CT_FtnEdn`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_FtnEdn`.

**Parent contexts:** endnotes (§2.11.8).

**Child element references:** `altChunk` (§2.17.3.1); `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.6); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `p` (§2.3.1.22); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `sdt` (§2.5.2.30); `tbl` (§2.4.36).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `type` | `ST_FtnEdn` | optional | — |
| `id` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-11-3"></a>

## 2.11.3 — endnote (Special Endnote List)

Source: [Part 4 §2.11.3, printed p. 839, PDF p. 1628](../../../OpenXmlSpec.pdf#page=1628).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the ID for all endnotes which are located in the current document that are not of type normal. Each other type of endnote shall be referenced in this list, or it shall not be loaded. If an endnote is not listed beneath this element, and it is required by the document content, then the document shall be considered non-conformant.

**XML:** `w:endnote`.

**SDK candidates:** `Wordprocessing.Endnote`, `Wordprocessing.EndnoteSpecialReference`.

**Schema type declarations:** `CT_FtnEdnSepRef`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** endnotePr (§2.11.4).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `id` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-11-4"></a>

## 2.11.4 — endnotePr (Document-Wide Endnote Properties)

Source: [Part 4 §2.11.4, printed p. 840, PDF p. 1629](../../../OpenXmlSpec.pdf#page=1629).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the endnote properties for the current document. Each of these properties are stored as a child element within the endnotePr element. These properties may be overridden for a specific section via the section-wide endnotePr element (§2.11.5).

**XML:** `w:endnotePr`.

**SDK candidates:** `Wordprocessing.EndnoteDocumentWideProperties`, `Wordprocessing.EndnoteProperties`.

**Schema type declarations:** `CT_EdnDocProps`.

**Referenced schema/base types:** `CT_EdnProps`, `CT_FtnEdnSepRef`.

**Parent contexts:** settings (§2.15.1.78).

**Child element references:** `endnote` (§2.11.3); `numFmt` (§2.11.18); `numRestart` (§2.11.19); `numStart` (§2.11.20); `pos` (§2.11.22).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-11-5"></a>

## 2.11.5 — endnotePr (Section-Wide Endnote Properties)

Source: [Part 4 §2.11.5, printed p. 842, PDF p. 1631](../../../OpenXmlSpec.pdf#page=1631).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the endnote properties for the current section. Each of these properties are an override of the document-wide endnote properties (§2.11.4) and are stored as a child element within the endnotePr element. If this element is omitted for a given section, then that section shall use the endnote properties defined at the document-wide level.

**XML:** `w:endnotePr`.

**SDK candidates:** `Wordprocessing.EndnoteDocumentWideProperties`, `Wordprocessing.EndnoteProperties`.

**Schema type declarations:** `CT_EdnProps`.

**Referenced schema/base types:** `CT_EdnPos`, `CT_NumFmt`.

**Parent contexts:** sectPr (§2.6.17); sectPr (§2.6.18); sectPr (§2.6.19).

**Child element references:** `numFmt` (§2.11.18); `numRestart` (§2.11.19); `numStart` (§2.11.20); `pos` (§2.11.22).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-11-6"></a>

## 2.11.6 — endnoteRef (Endnote Reference Mark)

Source: [Part 4 §2.11.6, printed p. 843, PDF p. 1632](../../../OpenXmlSpec.pdf#page=1632).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of an endnote reference mark. An endnote reference mark is a run of automatically numbered text which follows the numbering format set forth via the numFmt element (§2.11.18). If an endnote reference mark is specified within a run which is not part of an endnote, then that endnote reference mark may be ignored.

**XML:** `w:endnoteRef`.

**SDK candidates:** `Wordprocessing.EndnoteReferenceMark`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-11-7"></a>

## 2.11.7 — endnoteReference (Endnote Reference)

Source: [Part 4 §2.11.7, printed p. 845, PDF p. 1634](../../../OpenXmlSpec.pdf#page=1634).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of an endnote reference. An endnote reference is a run of automatically numbered text which references a particular endnote within the parent document, and inherits the endnote reference mark's numbering. If an endnote reference is specified within a footnote or endnote, then the document shall be considered non- conformant.

**XML:** `w:endnoteReference`.

**SDK candidates:** `Wordprocessing.EndnoteReference`.

**Schema type declarations:** `CT_FtnEdnRef`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_OnOff`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `customMarkFollows` | `ST_OnOff` | optional | — |
| `id` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-11-8"></a>

## 2.11.8 — endnotes (Document Endnotes)

Source: [Part 4 §2.11.8, printed p. 848, PDF p. 1637](../../../OpenXmlSpec.pdf#page=1637).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of all endnotes in the document, including endnote separators and continuation notices. This element is the root node for the Endnotes part.

**XML:** `w:endnotes`.

**SDK candidates:** `Wordprocessing.Endnotes`.

**Schema type declarations:** `CT_Endnotes`.

**Referenced schema/base types:** `CT_FtnEdn`.

**Parent contexts:** Root element of WordprocessingML Endnotes part.

**Child element references:** `endnote` (§2.11.2).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-11-9"></a>

## 2.11.9 — footnote (Special Footnote List)

Source: [Part 4 §2.11.9, printed p. 849, PDF p. 1638](../../../OpenXmlSpec.pdf#page=1638).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the ID for all footnotes which are located in the current document that are not of type normal. Each other type of footnote shall be referenced in this list, or it shall not be loaded. This means that if a special footnote is not listed beneath this element, and it is required by the document content, then the document shall be considered non-conformant.

**XML:** `w:footnote`.

**SDK candidates:** `Wordprocessing.Footnote`, `Wordprocessing.FootnoteSpecialReference`.

**Schema type declarations:** `CT_FtnEdnSepRef`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** footnotePr (§2.11.11).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `id` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-11-10"></a>

## 2.11.10 — footnote (Footnote Content)

Source: [Part 4 §2.11.10, printed p. 851, PDF p. 1640](../../../OpenXmlSpec.pdf#page=1640).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the content of a single footnote within a WordprocessingML document. Each footnote shall be represented by a single footnote element, which may contain any valid block-level content.

**XML:** `w:footnote`.

**SDK candidates:** `Wordprocessing.Footnote`, `Wordprocessing.FootnoteSpecialReference`.

**Schema type declarations:** `CT_FtnEdn`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_FtnEdn`.

**Parent contexts:** footnotes (§2.11.15).

**Child element references:** `altChunk` (§2.17.3.1); `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.6); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `p` (§2.3.1.22); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `sdt` (§2.5.2.30); `tbl` (§2.4.36).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `type` | `ST_FtnEdn` | optional | — |
| `id` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-11-11"></a>

## 2.11.11 — footnotePr (Document-Wide Footnote Properties)

Source: [Part 4 §2.11.11, printed p. 854, PDF p. 1643](../../../OpenXmlSpec.pdf#page=1643).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the footnote properties for this document. Each property is stored as a unique element within the footnotePr element. These properties may be overridden for a specific section via the section-wide footnotePr element (§2.11.12).

**XML:** `w:footnotePr`.

**SDK candidates:** `Wordprocessing.FootnoteDocumentWideProperties`, `Wordprocessing.FootnoteProperties`.

**Schema type declarations:** `CT_FtnDocProps`.

**Referenced schema/base types:** `CT_FtnEdnSepRef`, `CT_FtnProps`.

**Parent contexts:** settings (§2.15.1.78).

**Child element references:** `footnote` (§2.11.9); `numFmt` (§2.11.17); `numRestart` (§2.11.19); `numStart` (§2.11.20); `pos` (§2.11.21).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-11-12"></a>

## 2.11.12 — footnotePr (Section-Wide Footnote Properties)

Source: [Part 4 §2.11.12, printed p. 855, PDF p. 1644](../../../OpenXmlSpec.pdf#page=1644).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the footnote properties for the current section. Each of these properties are an override of the document-wide footnote properties (§2.11.11) and are stored as a child element within the footnotePr element. If this element is omitted for a given section, then that section shall use the footnote properties defined at the document-wide level.

**XML:** `w:footnotePr`.

**SDK candidates:** `Wordprocessing.FootnoteDocumentWideProperties`, `Wordprocessing.FootnoteProperties`.

**Schema type declarations:** `CT_FtnProps`.

**Referenced schema/base types:** `CT_FtnPos`, `CT_NumFmt`.

**Parent contexts:** sectPr (§2.6.17); sectPr (§2.6.18); sectPr (§2.6.19).

**Child element references:** `numFmt` (§2.11.17); `numRestart` (§2.11.19); `numStart` (§2.11.20); `pos` (§2.11.21).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-11-13"></a>

## 2.11.13 — footnoteRef (Footnote Reference Mark)

Source: [Part 4 §2.11.13, printed p. 857, PDF p. 1646](../../../OpenXmlSpec.pdf#page=1646).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a footnote reference mark. A footnote reference mark is a run of automatically numbered text which follows the numbering format set forth via the footnote numFmt element (§2.11.17). If a footnote reference mark is specified within a run which is not part of a footnote, then that footnote reference mark may be ignored.

**XML:** `w:footnoteRef`.

**SDK candidates:** `Wordprocessing.FootnoteReferenceMark`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-11-14"></a>

## 2.11.14 — footnoteReference (Footnote Reference)

Source: [Part 4 §2.11.14, printed p. 858, PDF p. 1647](../../../OpenXmlSpec.pdf#page=1647).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a footnote reference. A footnote reference is a run of automatically numbered text which references a particular footnote within the parent document, and inherits the footnote reference mark's numbering. If an footnote reference is specified within a footnote or endnote, then the document shall be considered non- conformant.

**XML:** `w:footnoteReference`.

**SDK candidates:** `Wordprocessing.FootnoteReference`.

**Schema type declarations:** `CT_FtnEdnRef`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_OnOff`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `customMarkFollows` | `ST_OnOff` | optional | — |
| `id` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-11-15"></a>

## 2.11.15 — footnotes (Document Footnotes)

Source: [Part 4 §2.11.15, printed p. 861, PDF p. 1650](../../../OpenXmlSpec.pdf#page=1650).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of all footnotes in the document, including footnote separators and continuation notices. This element is the root node for the Footnotes part.

**XML:** `w:footnotes`.

**SDK candidates:** `Wordprocessing.Footnotes`.

**Schema type declarations:** `CT_Footnotes`.

**Referenced schema/base types:** `CT_FtnEdn`.

**Parent contexts:** Root element of WordprocessingML Footnotes part.

**Child element references:** `footnote` (§2.11.10).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-11-16"></a>

## 2.11.16 — noEndnote (Suppress Endnotes In Document)

Source: [Part 4 §2.11.16, printed p. 861, PDF p. 1650](../../../OpenXmlSpec.pdf#page=1650).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that all endnotes in this document shall not be displayed or printed. If this element is placed on any section break other than the first section break in the document, it shall be ignored. If this element is omitted, endnotes shall not be suppressed in the current document.

**XML:** `w:noEndnote`.

**SDK candidates:** `Wordprocessing.NoEndnote`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** sectPr (§2.6.17); sectPr (§2.6.18); sectPr (§2.6.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-11-17"></a>

## 2.11.17 — numFmt (Footnote Numbering Format)

Source: [Part 4 §2.11.17, printed p. 862, PDF p. 1651](../../../OpenXmlSpec.pdf#page=1651).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the numbering format which shall be used to determine the footnote or endnote reference mark value for all automatically numbered footnote and endnote reference marks (those without the suppressRef attribute set). If this element is omitted, then the numbering format shall be assume to be decimal.

**XML:** `w:numFmt`.

**SDK candidates:** `Wordprocessing.NumberingFormat`.

**Schema type declarations:** `CT_NumFmt`.

**Referenced schema/base types:** `ST_NumberFormat`.

**Parent contexts:** footnotePr (§2.11.11); footnotePr (§2.11.12).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_NumberFormat` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-11-18"></a>

## 2.11.18 — numFmt (Endnote Numbering Format)

Source: [Part 4 §2.11.18, printed p. 863, PDF p. 1652](../../../OpenXmlSpec.pdf#page=1652).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the numbering format which shall be used to determine the footnote or endnote reference mark value for all automatically numbered footnote and endnote reference marks (those without the suppressRef attribute set). If this element is omitted, then the numbering format shall be assume to be decimal.

**XML:** `w:numFmt`.

**SDK candidates:** `Wordprocessing.NumberingFormat`.

**Schema type declarations:** `CT_NumFmt`.

**Referenced schema/base types:** `ST_NumberFormat`.

**Parent contexts:** endnotePr (§2.11.4); endnotePr (§2.11.5).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_NumberFormat` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-11-19"></a>

## 2.11.19 — numRestart (Footnote and Endnote Numbering Restart Location)

Source: [Part 4 §2.11.19, printed p. 865, PDF p. 1654](../../../OpenXmlSpec.pdf#page=1654).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies when all automatic numbering for the footnote or endnote reference marks shall be restarted. When restarted, the next automatically numbered footnote or endnote in the document (each type is handled independently) shall restart to the specified numStart value (§2.11.20). If this element is omitted, then automatic numbering shall not be restarted between each page or section (a vlaue of continuous).

**XML:** `w:numRestart`.

**SDK candidates:** `Wordprocessing.NumberingRestart`.

**Schema type declarations:** `CT_NumRestart`.

**Referenced schema/base types:** `ST_RestartNumber`.

**Parent contexts:** endnotePr (§2.11.4); endnotePr (§2.11.5); footnotePr (§2.11.11); footnotePr (§2.11.12).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_RestartNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-11-20"></a>

## 2.11.20 — numStart (Footnote and Endnote Numbering Starting Value)

Source: [Part 4 §2.11.20, printed p. 866, PDF p. 1655](../../../OpenXmlSpec.pdf#page=1655).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the starting number or character for the first automatically numbered footnotes or endnote in the document, as well as the first automatically numbered footnotes after each restart point specified by the numRestart element (§2.11.19). This value shall be specified in decimal number units, then translated accordingly to the appropriate numbering format. If this element is omitted, then the starting value shall be 1.

**XML:** `w:numStart`.

**SDK candidates:** `Wordprocessing.NumberingStart`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** endnotePr (§2.11.4); endnotePr (§2.11.5); footnotePr (§2.11.11); footnotePr (§2.11.12).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-11-21"></a>

## 2.11.21 — pos (Footnote Placement)

Source: [Part 4 §2.11.21, printed p. 867, PDF p. 1656](../../../OpenXmlSpec.pdf#page=1656).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies where footnotes shall be placed on the page when they are referenced by text in the current document. If this element is present at the section level, then it shall be ignored. If this element is omitted at the document level, then footnotes shall be located at the bottom of the current page.

**XML:** `w:pos`.

**SDK candidates:** `Wordprocessing.EndnotePosition`, `Wordprocessing.FootnotePosition`.

**Schema type declarations:** `CT_FtnPos`.

**Referenced schema/base types:** `ST_FtnPos`.

**Parent contexts:** footnotePr (§2.11.11); footnotePr (§2.11.12).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_FtnPos` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-11-22"></a>

## 2.11.22 — pos (Endnote Placement)

Source: [Part 4 §2.11.22, printed p. 869, PDF p. 1658](../../../OpenXmlSpec.pdf#page=1658).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies where endnotes shall be placed on the page when they are referenced by text in the current document. If this element is present at the section level, then it shall be ignored. If this element is omitted at the document level, then endnotes shall be located at the end of the document.

**XML:** `w:pos`.

**SDK candidates:** `Wordprocessing.EndnotePosition`, `Wordprocessing.FootnotePosition`.

**Schema type declarations:** `CT_EdnPos`.

**Referenced schema/base types:** `ST_EdnPos`.

**Parent contexts:** endnotePr (§2.11.4); endnotePr (§2.11.5).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_EdnPos` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-11-23"></a>

## 2.11.23 — separator (Footnote/Endnote Separator Mark)

Source: [Part 4 §2.11.23, printed p. 871, PDF p. 1660](../../../OpenXmlSpec.pdf#page=1660).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a separator mark within the current run. A separator mark is a horizontal line which spans part of the width text extents.

**XML:** `w:separator`.

**SDK candidates:** `Wordprocessing.SeparatorMark`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
