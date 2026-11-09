# 2.13.5 — Revisions

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.13.5. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Choose a display policy for revisions/comments/annotations. Preserve range IDs and crossing boundaries; many range markers are not a nested tree and should not create visible glyphs.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.13.5](#s-2-13-5) | Revisions | topic |
| [2.13.5.1](#s-2-13-5-1) | cellDel (Table Cell Deletion) | element |
| [2.13.5.2](#s-2-13-5-2) | cellIns (Table Cell Insertion) | element |
| [2.13.5.3](#s-2-13-5-3) | cellMerge (Vertically Merged/Split Table Cells) | element |
| [2.13.5.4](#s-2-13-5-4) | customXmlDelRangeEnd (Custom XML Markup Deletion End) | element |
| [2.13.5.5](#s-2-13-5-5) | customXmlDelRangeStart (Custom XML Markup Deletion Start) | element |
| [2.13.5.6](#s-2-13-5-6) | customXmlInsRangeEnd (Custom XML Markup Insertion End) | element |
| [2.13.5.7](#s-2-13-5-7) | customXmlInsRangeStart (Custom XML Markup Insertion Start) | element |
| [2.13.5.8](#s-2-13-5-8) | customXmlMoveFromRangeEnd (Custom XML Markup Move Source End) | element |
| [2.13.5.9](#s-2-13-5-9) | customXmlMoveFromRangeStart (Custom XML Markup Move Source Start) | element |
| [2.13.5.10](#s-2-13-5-10) | customXmlMoveToRangeEnd (Custom XML Markup Move Destination Location End) | element |
| [2.13.5.11](#s-2-13-5-11) | customXmlMoveToRangeStart (Custom XML Markup Move Destination Location Start) | element |
| [2.13.5.12](#s-2-13-5-12) | del (Deleted Run Content) | element |
| [2.13.5.13](#s-2-13-5-13) | del (Deleted Paragraph) | element |
| [2.13.5.14](#s-2-13-5-14) | del (Deleted Table Row) | element |
| [2.13.5.15](#s-2-13-5-15) | del (Deleted Math Control Character) | element |
| [2.13.5.16](#s-2-13-5-16) | ins (Inserted Table Row) | element |
| [2.13.5.17](#s-2-13-5-17) | ins (Inserted Math Control Character) | element |
| [2.13.5.18](#s-2-13-5-18) | ins (Inserted Paragraph) | element |
| [2.13.5.19](#s-2-13-5-19) | ins (Inserted Numbering Properties) | element |
| [2.13.5.20](#s-2-13-5-20) | ins (Inserted Run Content) | element |
| [2.13.5.21](#s-2-13-5-21) | moveFrom (Move Source Run Content) | element |
| [2.13.5.22](#s-2-13-5-22) | moveFrom (Move Source Paragraph) | element |
| [2.13.5.23](#s-2-13-5-23) | moveFromRangeEnd (Move Source Location Container - End) | element |
| [2.13.5.24](#s-2-13-5-24) | moveFromRangeStart (Move Source Location Container - Start) | element |
| [2.13.5.25](#s-2-13-5-25) | moveTo (Move Destination Paragraph) | element |
| [2.13.5.26](#s-2-13-5-26) | moveTo (Move Destination Run Content) | element |
| [2.13.5.27](#s-2-13-5-27) | moveToRangeEnd (Move Destination Location Container - End) | element |
| [2.13.5.28](#s-2-13-5-28) | moveToRangeStart (Move Destination Location Container - Start) | element |
| [2.13.5.29](#s-2-13-5-29) | numberingChange (Previous Numbering Field Properties) | element |
| [2.13.5.30](#s-2-13-5-30) | numberingChange (Previous Paragraph Numbering Properties) | element |
| [2.13.5.31](#s-2-13-5-31) | pPrChange (Revision Information for Paragraph Properties) | element |
| [2.13.5.32](#s-2-13-5-32) | rPrChange (Revision Information for Run Properties) | element |
| [2.13.5.33](#s-2-13-5-33) | rPrChange (Revision Information for Run Properties on the Paragraph Mark) | element |
| [2.13.5.34](#s-2-13-5-34) | sectPrChange (Revision Information for Section Properties) | element |
| [2.13.5.35](#s-2-13-5-35) | tblGridChange (Revision Information for Table Grid Column Definitions) | element |
| [2.13.5.36](#s-2-13-5-36) | tblPrChange (Revision Information for Table Properties) | element |
| [2.13.5.37](#s-2-13-5-37) | tblPrExChange (Revision Information for Table-Level Property Exceptions) | element |
| [2.13.5.38](#s-2-13-5-38) | tcPrChange (Revision Information for Table Cell Properties) | element |
| [2.13.5.39](#s-2-13-5-39) | trPrChange (Revision Information for Table Row Properties) | element |

<a id="s-2-13-5"></a>

## 2.13.5 — Revisions

Source: [Part 4 §2.13.5, printed p. 911, PDF p. 1700](../../../OpenXmlSpec.pdf#page=1700).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Revisions in WordprocessingML provide a mechanism for storing information about the evolution of the document (i.e. the set of modifications made to a document by one of more authors). When an application adds revisions to the content of a WordprocessingML document, they are specifying this by storing either (depending on the revision type):  The current state of the document (a deletion stores the current state of the text as deleted, and implies that its original state was the content used to exist)  The initial state of the document (a run's initial properties are explicitly stored in a previous …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-1"></a>

## 2.13.5.1 — cellDel (Table Cell Deletion)

Source: [Part 4 §2.13.5.1, printed p. 912, PDF p. 1701](../../../OpenXmlSpec.pdf#page=1701).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent table cell shall be treated as though it was deleted from the document while revisions were being recorded. This means that although the table cell element exists in the structure of the table, the table cell technically no longer exists in the document.

**XML:** `w:cellDel`.

**SDK candidates:** `Wordprocessing.CellDeletion`.

**Schema type declarations:** `CT_TrackChange`.

**Referenced schema/base types:** `CT_Markup`, `ST_DateTime`, `ST_String`.

**Parent contexts:** tcPr (§2.7.5.8); tcPr (§2.4.66); tcPr (§2.7.5.9); tcPr (§2.4.67).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `author` | `ST_String` | required | — |
| `date` | `ST_DateTime` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-2"></a>

## 2.13.5.2 — cellIns (Table Cell Insertion)

Source: [Part 4 §2.13.5.2, printed p. 915, PDF p. 1704](../../../OpenXmlSpec.pdf#page=1704).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent table cell shall be treated as though it was inserted into the document while revisions were being recorded.

**XML:** `w:cellIns`.

**SDK candidates:** `Wordprocessing.CellInsertion`.

**Schema type declarations:** `CT_TrackChange`.

**Referenced schema/base types:** `CT_Markup`, `ST_DateTime`, `ST_String`.

**Parent contexts:** tcPr (§2.7.5.8); tcPr (§2.4.66); tcPr (§2.7.5.9); tcPr (§2.4.67).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `author` | `ST_String` | required | — |
| `date` | `ST_DateTime` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-3"></a>

## 2.13.5.3 — cellMerge (Vertically Merged/Split Table Cells)

Source: [Part 4 §2.13.5.3, printed p. 918, PDF p. 1707](../../../OpenXmlSpec.pdf#page=1707).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the vertical merge state of the parent table cell has been modified while revisions were being tracked for the document. The vmerge and vmergeOrig attributes on this element specify the original and revised vertical merge states of the table cell.

**XML:** `w:cellMerge`.

**SDK candidates:** `Wordprocessing.CellMerge`.

**Schema type declarations:** `CT_CellMergeTrackChange`.

**Referenced schema/base types:** `CT_TrackChange`, `ST_AnnotationVMerge`.

**Parent contexts:** tcPr (§2.7.5.8); tcPr (§2.4.66); tcPr (§2.7.5.9); tcPr (§2.4.67).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `vMerge` | `ST_AnnotationVMerge` | optional | — |
| `vMergeOrig` | `ST_AnnotationVMerge` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-4"></a>

## 2.13.5.4 — customXmlDelRangeEnd (Custom XML Markup Deletion End)

Source: [Part 4 §2.13.5.4, printed p. 922, PDF p. 1711](../../../OpenXmlSpec.pdf#page=1711).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the end of a region in which custom XML markup has been deleted and tracked as a revision. The id attribute on this element shall be used to link this element with the corresponding custom XML markup deletion start marker in the document. Providing a physical representation of custom XML markup results in regions which can be inserted and deleted, but cannot be encapsulated by a single revision element, since their representation in WordprocessingML is the start or end XML tag for the custom XML markup which it represents. Therefore, the start/end "cross structure" annotation format surrounds …

**XML:** `w:customXmlDelRangeEnd`.

**SDK candidates:** `Wordprocessing.CustomXmlDelRangeEnd`.

**Schema type declarations:** `CT_Markup`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.3); customXml (§2.5.1.4); customXml (§2.5.1.5); customXml (§2.5.1.6); deg (§7.1.2.26); del (§2.13.5.12); den (§7.1.2.28); docPartBody (§2.12.6); e (§7.1.2.32); Parent Elements endnote (§2.11.2); fldSimple (§2.16.21); fName (§7.1.2.37); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); hyperlink (§2.16.24); ins (§2.13.5.20); lim (§7.1.2.52); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); num (§7.1.2.75); oMath (§7.1.2.77); p (§2.3.1.22); rt (§2.3.3.23); rubyBase (§2.3.3.26); sdtContent (§2.5.2.32); sdtContent (§2.5.2.33); sdtContent (§2.5.2.34); sdtContent (§2.5.2.35); smartTag (§2.5.1.9); sub (§7.1.2.112); sup (§7.1.2.114); tbl (§2.4.36); tc (§2.4.62); tr (§2.4.75); txbxContent (§2.17.1.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `id` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-5"></a>

## 2.13.5.5 — customXmlDelRangeStart (Custom XML Markup Deletion Start)

Source: [Part 4 §2.13.5.5, printed p. 924, PDF p. 1713](../../../OpenXmlSpec.pdf#page=1713).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the beginning of a region in which all custom XML markup has been deleted and tracked as a revision. The id attribute on this element shall be used to link this element with the corresponding custom XML markup deletion end marker in the document. Providing a physical representation of custom XML markup results in regions which can be inserted and deleted, but cannot be encapsulated by a single revision element, since their representation in WordprocessingML is the start or end XML tag for the custom XML markup which it represents. Therefore, the start/end "cross structure" annotation format …

**XML:** `w:customXmlDelRangeStart`.

**SDK candidates:** `Wordprocessing.CustomXmlDelRangeStart`.

**Schema type declarations:** `CT_TrackChange`.

**Referenced schema/base types:** `CT_Markup`, `ST_DateTime`, `ST_String`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.3); customXml (§2.5.1.4); customXml (§2.5.1.5); customXml (§2.5.1.6); deg (§7.1.2.26); del (§2.13.5.12); den (§7.1.2.28); docPartBody (§2.12.6); e (§7.1.2.32); endnote (§2.11.2); fldSimple (§2.16.21); fName (§7.1.2.37); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); hyperlink (§2.16.24); ins (§2.13.5.20); lim (§7.1.2.52); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); num (§7.1.2.75); oMath (§7.1.2.77); p (§2.3.1.22); rt (§2.3.3.23); rubyBase (§2.3.3.26); sdtContent (§2.5.2.32); sdtContent (§2.5.2.33); sdtContent (§2.5.2.34); sdtContent (§2.5.2.35); smartTag (§2.5.1.9); sub (§7.1.2.112); sup (§7.1.2.114); tbl (§2.4.36); tc (§2.4.62); tr (§2.4.75); txbxContent (§2.17.1.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `author` | `ST_String` | required | — |
| `date` | `ST_DateTime` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-6"></a>

## 2.13.5.6 — customXmlInsRangeEnd (Custom XML Markup Insertion End)

Source: [Part 4 §2.13.5.6, printed p. 928, PDF p. 1717](../../../OpenXmlSpec.pdf#page=1717).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the end of a region within which all custom XML markup has been inserted and tracked as a revision. The id attribute on this element shall be used to link this element with the corresponding custom XML markup insertion start marker in the document. Providing a physical representation of the start and end tags of custom XML markup results in regions which can be inserted and deleted independently, but cannot be encapsulated by a single revision element, since their representation in WordprocessingML is the start or end XML tag for the custom XML markup which it represents. …

**XML:** `w:customXmlInsRangeEnd`.

**SDK candidates:** `Wordprocessing.CustomXmlInsRangeEnd`.

**Schema type declarations:** `CT_Markup`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.3); customXml (§2.5.1.4); customXml (§2.5.1.5); customXml (§2.5.1.6); deg (§7.1.2.26); del (§2.13.5.12); den (§7.1.2.28); docPartBody (§2.12.6); e (§7.1.2.32); endnote (§2.11.2); fldSimple (§2.16.21); fName (§7.1.2.37); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); hyperlink (§2.16.24); ins (§2.13.5.20); lim (§7.1.2.52); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); num (§7.1.2.75); oMath (§7.1.2.77); p (§2.3.1.22); rt (§2.3.3.23); rubyBase (§2.3.3.26); sdtContent (§2.5.2.32); sdtContent (§2.5.2.33); sdtContent (§2.5.2.34); sdtContent (§2.5.2.35); smartTag (§2.5.1.9); sub (§7.1.2.112); sup (§7.1.2.114); tbl (§2.4.36); tc (§2.4.62); tr (§2.4.75); txbxContent (§2.17.1.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `id` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-7"></a>

## 2.13.5.7 — customXmlInsRangeStart (Custom XML Markup Insertion Start)

Source: [Part 4 §2.13.5.7, printed p. 930, PDF p. 1719](../../../OpenXmlSpec.pdf#page=1719).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the beginning of a region in which all custom XML markup has been inserted and tracked as a revision. The id attribute on this element shall be used to link this element with the corresponding custom XML markup insertion end marker in the document. Providing a physical representation of custom XML markup start and end tags results in regions which can be inserted and deleted independently, but cannot be encapsulated by a single revision element, since their representation in WordprocessingML is the start or end XML tag for the custom XML markup which it represents. Therefore, the …

**XML:** `w:customXmlInsRangeStart`.

**SDK candidates:** `Wordprocessing.CustomXmlInsRangeStart`.

**Schema type declarations:** `CT_TrackChange`.

**Referenced schema/base types:** `CT_Markup`, `ST_DateTime`, `ST_String`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.3); customXml (§2.5.1.4); customXml (§2.5.1.5); customXml (§2.5.1.6); deg (§7.1.2.26); del (§2.13.5.12); den (§7.1.2.28); docPartBody (§2.12.6); e (§7.1.2.32); endnote (§2.11.2); fldSimple (§2.16.21); fName (§7.1.2.37); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); hyperlink (§2.16.24); ins (§2.13.5.20); lim (§7.1.2.52); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); num (§7.1.2.75); oMath (§7.1.2.77); p (§2.3.1.22); rt (§2.3.3.23); rubyBase (§2.3.3.26); sdtContent (§2.5.2.32); sdtContent (§2.5.2.33); sdtContent (§2.5.2.34); sdtContent (§2.5.2.35); smartTag (§2.5.1.9); sub (§7.1.2.112); sup (§7.1.2.114); tbl (§2.4.36); tc (§2.4.62); tr (§2.4.75); txbxContent (§2.17.1.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `author` | `ST_String` | required | — |
| `date` | `ST_DateTime` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-8"></a>

## 2.13.5.8 — customXmlMoveFromRangeEnd (Custom XML Markup Move Source End)

Source: [Part 4 §2.13.5.8, printed p. 934, PDF p. 1723](../../../OpenXmlSpec.pdf#page=1723).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the end of a region within which all custom XML markup was moved to another location in the document and this move was tracked as a revision. The id attribute on this element shall be used to link this element with the corresponding custom XML move source start marker in the document. Providing a physical representation of the start and end tags of custom XML markup results in regions which can be inserted and deleted independently, but cannot be encapsulated by a single revision element, since their representation in WordprocessingML is the start or end XML tag …

**XML:** `w:customXmlMoveFromRangeEnd`.

**SDK candidates:** `Wordprocessing.CustomXmlMoveFromRangeEnd`.

**Schema type declarations:** `CT_Markup`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.3); customXml (§2.5.1.4); customXml (§2.5.1.5); customXml (§2.5.1.6); deg (§7.1.2.26); del (§2.13.5.12); den (§7.1.2.28); docPartBody (§2.12.6); e (§7.1.2.32); endnote (§2.11.2); fldSimple (§2.16.21); fName (§7.1.2.37); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); hyperlink (§2.16.24); ins (§2.13.5.20); lim (§7.1.2.52); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); num (§7.1.2.75); oMath (§7.1.2.77); p (§2.3.1.22); rt (§2.3.3.23); rubyBase (§2.3.3.26); sdtContent (§2.5.2.32); sdtContent (§2.5.2.33); sdtContent (§2.5.2.34); sdtContent (§2.5.2.35); smartTag (§2.5.1.9); sub (§7.1.2.112); sup (§7.1.2.114); tbl (§2.4.36); tc (§2.4.62); tr (§2.4.75); txbxContent (§2.17.1.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `id` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-9"></a>

## 2.13.5.9 — customXmlMoveFromRangeStart (Custom XML Markup Move Source Start)

Source: [Part 4 §2.13.5.9, printed p. 936, PDF p. 1725](../../../OpenXmlSpec.pdf#page=1725).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the start of a region within which all custom XML markup was moved to another location in the document and this move was tracked as a revision. The id attribute on this element shall be used to link this element with the corresponding custom XML move source end marker in the document. Providing a physical representation of the start and end tags of custom XML markup results in regions which can be inserted and deleted independently, but cannot be encapsulated by a single revision element, since their representation in WordprocessingML is the start or end XML tag …

**XML:** `w:customXmlMoveFromRangeStart`.

**SDK candidates:** `Wordprocessing.CustomXmlMoveFromRangeStart`.

**Schema type declarations:** `CT_TrackChange`.

**Referenced schema/base types:** `CT_Markup`, `ST_DateTime`, `ST_String`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.3); customXml (§2.5.1.4); customXml (§2.5.1.5); customXml (§2.5.1.6); deg (§7.1.2.26); del (§2.13.5.12); den (§7.1.2.28); docPartBody (§2.12.6); e (§7.1.2.32); endnote (§2.11.2); fldSimple (§2.16.21); fName (§7.1.2.37); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); hyperlink (§2.16.24); ins (§2.13.5.20); lim (§7.1.2.52); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); num (§7.1.2.75); oMath (§7.1.2.77); p (§2.3.1.22); rt (§2.3.3.23); rubyBase (§2.3.3.26); sdtContent (§2.5.2.32); sdtContent (§2.5.2.33); sdtContent (§2.5.2.34); sdtContent (§2.5.2.35); smartTag (§2.5.1.9); sub (§7.1.2.112); sup (§7.1.2.114); tbl (§2.4.36); tc (§2.4.62); tr (§2.4.75); txbxContent (§2.17.1.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `author` | `ST_String` | required | — |
| `date` | `ST_DateTime` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-10"></a>

## 2.13.5.10 — customXmlMoveToRangeEnd (Custom XML Markup Move Destination Location End)

Source: [Part 4 §2.13.5.10, printed p. 939, PDF p. 1728](../../../OpenXmlSpec.pdf#page=1728).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

End) This element specifies the end of a region within which all custom XML markup was moved to this location in the document and this move was tracked as a revision. The id attribute on this element shall be used to link this element with the corresponding custom XML move destination start marker in the document. Providing a physical representation of the start and end tags of custom XML markup results in regions which can be inserted and deleted independently, but cannot be encapsulated by a single revision element, since their representation in WordprocessingML is the start or end XML …

**XML:** `w:customXmlMoveToRangeEnd`.

**SDK candidates:** `Wordprocessing.CustomXmlMoveToRangeEnd`.

**Schema type declarations:** `CT_Markup`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.3); customXml (§2.5.1.4); customXml (§2.5.1.5); customXml (§2.5.1.6); deg (§7.1.2.26); del (§2.13.5.12); den (§7.1.2.28); docPartBody (§2.12.6); e (§7.1.2.32); endnote (§2.11.2); fldSimple (§2.16.21); fName (§7.1.2.37); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); hyperlink (§2.16.24); ins (§2.13.5.20); lim (§7.1.2.52); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); num (§7.1.2.75); oMath (§7.1.2.77); p (§2.3.1.22); rt (§2.3.3.23); rubyBase (§2.3.3.26); sdtContent (§2.5.2.32); sdtContent (§2.5.2.33); sdtContent (§2.5.2.34); sdtContent (§2.5.2.35); smartTag (§2.5.1.9); sub (§7.1.2.112); sup (§7.1.2.114); tbl (§2.4.36); tc (§2.4.62); tr (§2.4.75); txbxContent (§2.17.1.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `id` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-11"></a>

## 2.13.5.11 — customXmlMoveToRangeStart (Custom XML Markup Move Destination Location Start)

Source: [Part 4 §2.13.5.11, printed p. 941, PDF p. 1730](../../../OpenXmlSpec.pdf#page=1730).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Start) This element specifies the start of a region within which all custom XML markup was moved to this location in the document and this move was tracked as a revision. The id attribute on this element shall be used to link this element with the corresponding custom XML move destination end marker in the document. Providing a physical representation of the start and end tags of custom XML markup results in regions which can be inserted and deleted independently, but cannot be encapsulated by a single revision element, since their representation in WordprocessingML is the start or end XML …

**XML:** `w:customXmlMoveToRangeStart`.

**SDK candidates:** `Wordprocessing.CustomXmlMoveToRangeStart`.

**Schema type declarations:** `CT_TrackChange`.

**Referenced schema/base types:** `CT_Markup`, `ST_DateTime`, `ST_String`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.3); customXml (§2.5.1.4); customXml (§2.5.1.5); customXml (§2.5.1.6); deg (§7.1.2.26); del (§2.13.5.12); den (§7.1.2.28); docPartBody (§2.12.6); e (§7.1.2.32); endnote (§2.11.2); fldSimple (§2.16.21); fName (§7.1.2.37); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); hyperlink (§2.16.24); ins (§2.13.5.20); lim (§7.1.2.52); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); num (§7.1.2.75); oMath (§7.1.2.77); p (§2.3.1.22); rt (§2.3.3.23); rubyBase (§2.3.3.26); sdtContent (§2.5.2.32); sdtContent (§2.5.2.33); sdtContent (§2.5.2.34); sdtContent (§2.5.2.35); smartTag (§2.5.1.9); sub (§7.1.2.112); sup (§7.1.2.114); tbl (§2.4.36); tc (§2.4.62); tr (§2.4.75); txbxContent (§2.17.1.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `author` | `ST_String` | required | — |
| `date` | `ST_DateTime` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-12"></a>

## 2.13.5.12 — del (Deleted Run Content)

Source: [Part 4 §2.13.5.12, printed p. 944, PDF p. 1733](../../../OpenXmlSpec.pdf#page=1733).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the inline-level content contained within it shall be treated as deleted content which has been tracked as a revision.

**XML:** `w:del`.

**SDK candidates:** `Wordprocessing.Deleted`, `Wordprocessing.DeletedMathControl`, `Wordprocessing.DeletedRun`.

**Schema type declarations:** `CT_RunTrackChange`.

**Referenced schema/base types:** `CT_TrackChange`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.3); customXml (§2.5.1.4); customXml (§2.5.1.5); customXml (§2.5.1.6); deg (§7.1.2.26); del (§2.13.5.12); den (§7.1.2.28); docPartBody (§2.12.6); e (§7.1.2.32); endnote (§2.11.2); fldSimple (§2.16.21); fName (§7.1.2.37); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); hyperlink (§2.16.24); ins (§2.13.5.20); lim (§7.1.2.52); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); num (§7.1.2.75); oMath (§7.1.2.77); p (§2.3.1.22); rt (§2.3.3.23); rubyBase (§2.3.3.26); sdtContent (§2.5.2.32); sdtContent (§2.5.2.33); sdtContent (§2.5.2.34); sdtContent (§2.5.2.35); smartTag (§2.5.1.9); sub (§7.1.2.112); sup (§7.1.2.114); tbl (§2.4.36); tc (§2.4.62); tr (§2.4.75); txbxContent (§2.17.1.1).

**Child element references:** `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.5); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `r` (§2.3.2.23); `sdt` (§2.5.2.29); `smartTag` (§2.5.1.9).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-13"></a>

## 2.13.5.13 — del (Deleted Paragraph)

Source: [Part 4 §2.13.5.13, printed p. 948, PDF p. 1737](../../../OpenXmlSpec.pdf#page=1737).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the paragraph mark delimiting the end of a paragraph within a WordprocessingML document shall be treated as deleted (i.e. the contents of this paragraph are no longer delimited by this paragraph mark, and are combined with the following paragraph - but those contents shall not automatically be marked as deleted) as part of a tracked revision.

**XML:** `w:del`.

**SDK candidates:** `Wordprocessing.Deleted`, `Wordprocessing.DeletedMathControl`, `Wordprocessing.DeletedRun`.

**Schema type declarations:** `CT_TrackChange`.

**Referenced schema/base types:** `CT_Markup`, `ST_DateTime`, `ST_String`.

**Parent contexts:** rPr (§2.3.1.29); rPr (§2.3.1.30).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `author` | `ST_String` | required | — |
| `date` | `ST_DateTime` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-14"></a>

## 2.13.5.14 — del (Deleted Table Row)

Source: [Part 4 §2.13.5.14, printed p. 950, PDF p. 1739](../../../OpenXmlSpec.pdf#page=1739).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent table row shall be treated as a deleted row whose deletion has been tracked as a revision. This setting shall not imply any revision state about the table cells in this row or their contents (which must be revision marked independently), and shall only affect the table row itself.

**XML:** `w:del`.

**SDK candidates:** `Wordprocessing.Deleted`, `Wordprocessing.DeletedMathControl`, `Wordprocessing.DeletedRun`.

**Schema type declarations:** `CT_TrackChange`.

**Referenced schema/base types:** `CT_Markup`, `ST_DateTime`, `ST_String`.

**Parent contexts:** trPr (§2.7.5.10); trPr (§2.7.5.11); trPr (§2.4.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `author` | `ST_String` | required | — |
| `date` | `ST_DateTime` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-15"></a>

## 2.13.5.15 — del (Deleted Math Control Character)

Source: [Part 4 §2.13.5.15, printed p. 953, PDF p. 1742](../../../OpenXmlSpec.pdf#page=1742).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the Office Open XML Math control character which contains this element was deleted and tracked as a revision.

**XML:** `w:del`.

**SDK candidates:** `Wordprocessing.Deleted`, `Wordprocessing.DeletedMathControl`, `Wordprocessing.DeletedRun`.

**Schema type declarations:** `CT_RPrChange`.

**Referenced schema/base types:** `CT_RPrOriginal`, `CT_TrackChange`.

**Parent contexts:** ctrlPr (§7.1.2.23).

**Child element references:** `rPr` (§2.3.2.26).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-16"></a>

## 2.13.5.16 — ins (Inserted Table Row)

Source: [Part 4 §2.13.5.16, printed p. 955, PDF p. 1744](../../../OpenXmlSpec.pdf#page=1744).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent table row shall be treated as an inserted row whose insertion has been tracked as a revision. This setting shall not imply any revision state about the table cells in this row or their contents (which must be revision marked independently), and shall only affect the table row itself.

**XML:** `w:ins`.

**SDK candidates:** `Wordprocessing.Inserted`, `Wordprocessing.InsertedMathControl`, `Wordprocessing.InsertedRun`.

**Schema type declarations:** `CT_TrackChange`.

**Referenced schema/base types:** `CT_Markup`, `ST_DateTime`, `ST_String`.

**Parent contexts:** trPr (§2.7.5.10); trPr (§2.7.5.11); trPr (§2.4.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `author` | `ST_String` | required | — |
| `date` | `ST_DateTime` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-17"></a>

## 2.13.5.17 — ins (Inserted Math Control Character)

Source: [Part 4 §2.13.5.17, printed p. 958, PDF p. 1747](../../../OpenXmlSpec.pdf#page=1747).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the Office Open XML Math control character which contains this element was inserted and tracked as a revision.

**XML:** `w:ins`.

**SDK candidates:** `Wordprocessing.Inserted`, `Wordprocessing.InsertedMathControl`, `Wordprocessing.InsertedRun`.

**Schema type declarations:** `CT_RPrChange`.

**Referenced schema/base types:** `CT_RPrOriginal`, `CT_TrackChange`.

**Parent contexts:** ctrlPr (§7.1.2.23).

**Child element references:** `rPr` (§2.3.2.26).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-18"></a>

## 2.13.5.18 — ins (Inserted Paragraph)

Source: [Part 4 §2.13.5.18, printed p. 960, PDF p. 1749](../../../OpenXmlSpec.pdf#page=1749).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the paragraph mark delimiting the end of a paragraph within a WordprocessingML document shall be treated as deleted (i.e. the contents of this paragraph are no longer delimited by this paragraph mark, and are combined with the following paragraph) as part of a tracked revision.

**XML:** `w:ins`.

**SDK candidates:** `Wordprocessing.Inserted`, `Wordprocessing.InsertedMathControl`, `Wordprocessing.InsertedRun`.

**Schema type declarations:** `CT_TrackChange`.

**Referenced schema/base types:** `CT_Markup`, `ST_DateTime`, `ST_String`.

**Parent contexts:** rPr (§2.3.1.29); rPr (§2.3.1.30).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `author` | `ST_String` | required | — |
| `date` | `ST_DateTime` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-19"></a>

## 2.13.5.19 — ins (Inserted Numbering Properties)

Source: [Part 4 §2.13.5.19, printed p. 962, PDF p. 1751](../../../OpenXmlSpec.pdf#page=1751).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the numbering information defined by the parent element shall be treated as numbering information which was recorded as an insertion using revisions.

**XML:** `w:ins`.

**SDK candidates:** `Wordprocessing.Inserted`, `Wordprocessing.InsertedMathControl`, `Wordprocessing.InsertedRun`.

**Schema type declarations:** `CT_TrackChange`.

**Referenced schema/base types:** `CT_Markup`, `ST_DateTime`, `ST_String`.

**Parent contexts:** numPr (§2.3.1.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `author` | `ST_String` | required | — |
| `date` | `ST_DateTime` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-20"></a>

## 2.13.5.20 — ins (Inserted Run Content)

Source: [Part 4 §2.13.5.20, printed p. 965, PDF p. 1754](../../../OpenXmlSpec.pdf#page=1754).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the inline-level content contained within it shall be treated as inserted content which has been tracked as a revision.

**XML:** `w:ins`.

**SDK candidates:** `Wordprocessing.Inserted`, `Wordprocessing.InsertedMathControl`, `Wordprocessing.InsertedRun`.

**Schema type declarations:** `CT_RunTrackChange`.

**Referenced schema/base types:** `CT_TrackChange`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.3); customXml (§2.5.1.4); customXml (§2.5.1.5); customXml (§2.5.1.6); deg (§7.1.2.26); del (§2.13.5.12); den (§7.1.2.28); docPartBody (§2.12.6); e (§7.1.2.32); endnote (§2.11.2); fldSimple (§2.16.21); fName (§7.1.2.37); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); hyperlink (§2.16.24); ins (§2.13.5.20); lim (§7.1.2.52); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); num (§7.1.2.75); oMath (§7.1.2.77); p (§2.3.1.22); rt (§2.3.3.23); rubyBase (§2.3.3.26); sdtContent (§2.5.2.32); sdtContent (§2.5.2.33); sdtContent (§2.5.2.34); sdtContent (§2.5.2.35); smartTag (§2.5.1.9); sub (§7.1.2.112); sup (§7.1.2.114); tbl (§2.4.36); tc (§2.4.62); tr (§2.4.75); txbxContent (§2.17.1.1).

**Child element references:** `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.5); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `r` (§2.3.2.23); `sdt` (§2.5.2.29); `smartTag` (§2.5.1.9).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-21"></a>

## 2.13.5.21 — moveFrom (Move Source Run Content)

Source: [Part 4 §2.13.5.21, printed p. 968, PDF p. 1757](../../../OpenXmlSpec.pdf#page=1757).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the inline-level content contained within it shall be treated as content which has been moved away from this location and tracked as a revision. The following restrictions shall be applied to this content:  If this element occurs outside of a valid move source container (§2.13.5.24; §2.13.5.23) for which a matching move destination container (§2.13.5.28; §2.13.5.27) exists in the document, then content in this region shall be treated as deleted, rather than moved.

**XML:** `w:moveFrom`.

**SDK candidates:** `Wordprocessing.MoveFrom`, `Wordprocessing.MoveFromMathControl`, `Wordprocessing.MoveFromRun`.

**Schema type declarations:** `CT_RunTrackChange`.

**Referenced schema/base types:** `CT_TrackChange`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.3); customXml (§2.5.1.4); customXml (§2.5.1.5); customXml (§2.5.1.6); deg (§7.1.2.26); del (§2.13.5.12); den (§7.1.2.28); docPartBody (§2.12.6); e (§7.1.2.32); Parent Elements endnote (§2.11.2); fldSimple (§2.16.21); fName (§7.1.2.37); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); hyperlink (§2.16.24); ins (§2.13.5.20); lim (§7.1.2.52); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); num (§7.1.2.75); oMath (§7.1.2.77); p (§2.3.1.22); rt (§2.3.3.23); rubyBase (§2.3.3.26); sdtContent (§2.5.2.32); sdtContent (§2.5.2.33); sdtContent (§2.5.2.34); sdtContent (§2.5.2.35); smartTag (§2.5.1.9); sub (§7.1.2.112); sup (§7.1.2.114); tbl (§2.4.36); tc (§2.4.62); tr (§2.4.75); txbxContent (§2.17.1.1).

**Child element references:** `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.5); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `r` (§2.3.2.23); `sdt` (§2.5.2.29); `smartTag` (§2.5.1.9).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-22"></a>

## 2.13.5.22 — moveFrom (Move Source Paragraph)

Source: [Part 4 §2.13.5.22, printed p. 973, PDF p. 1762](../../../OpenXmlSpec.pdf#page=1762).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent paragraph has been moved away from this location and tracked as a revision. This does not imply anything about the revision state of the contents of the paragraph, and applies only to the existence of the paragraph as its own unique paragraph. The following restrictions shall be applied to this content:  If this element occurs outside of a valid move source container (§2.13.5.24; §2.13.5.23) for which a matching move destination container (§2.13.5.28; §2.13.5.27) exists in the document, then content in this region shall be treated as deleted, rather than moved.

**XML:** `w:moveFrom`.

**SDK candidates:** `Wordprocessing.MoveFrom`, `Wordprocessing.MoveFromMathControl`, `Wordprocessing.MoveFromRun`.

**Schema type declarations:** `CT_TrackChange`.

**Referenced schema/base types:** `CT_Markup`, `ST_DateTime`, `ST_String`.

**Parent contexts:** rPr (§2.3.1.29); rPr (§2.3.1.30).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `author` | `ST_String` | required | — |
| `date` | `ST_DateTime` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-23"></a>

## 2.13.5.23 — moveFromRangeEnd (Move Source Location Container - End)

Source: [Part 4 §2.13.5.23, printed p. 975, PDF p. 1764](../../../OpenXmlSpec.pdf#page=1764).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the end of a region whose move source contents are part of a single named move. When a move source is stored as a revision in a WordprocessingML document, two pieces of information must be stored about that move source:  A set of pieces of content which were moved - both inline-level content (§2.13.5.21) and paragraphs (§2.13.5.22)  A move source container (or "bookmark") which specifies that all content within it which marked as a move source is part of a single named move. The name attribute on the move container links a group of move …

**XML:** `w:moveFromRangeEnd`.

**SDK candidates:** `Wordprocessing.MoveFromRangeEnd`.

**Schema type declarations:** `CT_MarkupRange`.

**Referenced schema/base types:** `CT_Markup`, `ST_DisplacedByCustomXml`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.3); customXml (§2.5.1.4); customXml (§2.5.1.5); customXml (§2.5.1.6); deg (§7.1.2.26); del (§2.13.5.12); den (§7.1.2.28); docPartBody (§2.12.6); e (§7.1.2.32); endnote (§2.11.2); fldSimple (§2.16.21); fName (§7.1.2.37); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); hyperlink (§2.16.24); ins (§2.13.5.20); lim (§7.1.2.52); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); num (§7.1.2.75); oMath (§7.1.2.77); p (§2.3.1.22); rt (§2.3.3.23); rubyBase (§2.3.3.26); sdtContent (§2.5.2.32); sdtContent (§2.5.2.33); sdtContent (§2.5.2.34); sdtContent (§2.5.2.35); smartTag (§2.5.1.9); sub (§7.1.2.112); sup (§7.1.2.114); tbl (§2.4.36); tc (§2.4.62); tr (§2.4.75); txbxContent (§2.17.1.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `displacedByCustomXml` | `ST_DisplacedByCustomXml` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-24"></a>

## 2.13.5.24 — moveFromRangeStart (Move Source Location Container - Start)

Source: [Part 4 §2.13.5.24, printed p. 978, PDF p. 1767](../../../OpenXmlSpec.pdf#page=1767).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the start of a region whose move source contents are part of a single named move. When a move source is stored as a revision in a WordprocessingML document, two pieces of information must be stored about that move source:  A set of pieces of content which were moved - both inline-level content (§2.13.5.21) and paragraphs (§2.13.5.22)  A move source container (or "bookmark") which specifies that all content within it which marked as a move source is part of a single named move. The name attribute on the move container links a group of move …

**XML:** `w:moveFromRangeStart`.

**SDK candidates:** `Wordprocessing.MoveFromRangeStart`.

**Schema type declarations:** `CT_MoveBookmark`.

**Referenced schema/base types:** `CT_Bookmark`, `ST_DateTime`, `ST_String`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.3); customXml (§2.5.1.4); customXml (§2.5.1.5); customXml (§2.5.1.6); deg (§7.1.2.26); del (§2.13.5.12); den (§7.1.2.28); docPartBody (§2.12.6); e (§7.1.2.32); Parent Elements endnote (§2.11.2); fldSimple (§2.16.21); fName (§7.1.2.37); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); hyperlink (§2.16.24); ins (§2.13.5.20); lim (§7.1.2.52); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); num (§7.1.2.75); oMath (§7.1.2.77); p (§2.3.1.22); rt (§2.3.3.23); rubyBase (§2.3.3.26); sdtContent (§2.5.2.32); sdtContent (§2.5.2.33); sdtContent (§2.5.2.34); sdtContent (§2.5.2.35); smartTag (§2.5.1.9); sub (§7.1.2.112); sup (§7.1.2.114); tbl (§2.4.36); tc (§2.4.62); tr (§2.4.75); txbxContent (§2.17.1.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `author` | `ST_String` | required | — |
| `date` | `ST_DateTime` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-25"></a>

## 2.13.5.25 — moveTo (Move Destination Paragraph)

Source: [Part 4 §2.13.5.25, printed p. 986, PDF p. 1775](../../../OpenXmlSpec.pdf#page=1775).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent paragraph has been moved to this location and tracked as a revision. This does not imply anything about the revision state of the contents of the paragraph, and applies only to the existence of the paragraph as its own unique paragraph. The following restrictions shall be applied to this content:  If this element occurs outside of a valid move destination container (§2.13.5.28; §2.13.5.27) for which a matching move source container (§2.13.5.24; §2.13.5.23) exists in the document, then content in this region shall be treated as inserted, rather than moved.

**XML:** `w:moveTo`.

**SDK candidates:** `Wordprocessing.MoveTo`, `Wordprocessing.MoveToMathControl`, `Wordprocessing.MoveToRun`.

**Schema type declarations:** `CT_TrackChange`.

**Referenced schema/base types:** `CT_Markup`, `ST_DateTime`, `ST_String`.

**Parent contexts:** rPr (§2.3.1.29); rPr (§2.3.1.30).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `author` | `ST_String` | required | — |
| `date` | `ST_DateTime` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-26"></a>

## 2.13.5.26 — moveTo (Move Destination Run Content)

Source: [Part 4 §2.13.5.26, printed p. 988, PDF p. 1777](../../../OpenXmlSpec.pdf#page=1777).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the inline-level content contained within it shall be treated as content which has been moved to this location and tracked as a revision. The following restrictions shall be applied to this content:  If this element occurs outside of a valid move destination container (§2.13.5.28; §2.13.5.27) for which a matching move source container (§2.13.5.24; §2.13.5.23) exists in the document, then content in this region shall be treated as inserted, rather than moved.

**XML:** `w:moveTo`.

**SDK candidates:** `Wordprocessing.MoveTo`, `Wordprocessing.MoveToMathControl`, `Wordprocessing.MoveToRun`.

**Schema type declarations:** `CT_RunTrackChange`.

**Referenced schema/base types:** `CT_TrackChange`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.3); customXml (§2.5.1.4); customXml (§2.5.1.5); customXml (§2.5.1.6); deg (§7.1.2.26); del (§2.13.5.12); den (§7.1.2.28); docPartBody (§2.12.6); e (§7.1.2.32); endnote (§2.11.2); fldSimple (§2.16.21); fName (§7.1.2.37); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); hyperlink (§2.16.24); ins (§2.13.5.20); lim (§7.1.2.52); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); num (§7.1.2.75); oMath (§7.1.2.77); p (§2.3.1.22); rt (§2.3.3.23); rubyBase (§2.3.3.26); sdtContent (§2.5.2.32); sdtContent (§2.5.2.33); sdtContent (§2.5.2.34); sdtContent (§2.5.2.35); smartTag (§2.5.1.9); sub (§7.1.2.112); sup (§7.1.2.114); tbl (§2.4.36); tc (§2.4.62); tr (§2.4.75); txbxContent (§2.17.1.1).

**Child element references:** `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.5); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `r` (§2.3.2.23); `sdt` (§2.5.2.29); `smartTag` (§2.5.1.9).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-27"></a>

## 2.13.5.27 — moveToRangeEnd (Move Destination Location Container - End)

Source: [Part 4 §2.13.5.27, printed p. 992, PDF p. 1781](../../../OpenXmlSpec.pdf#page=1781).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the end of a region whose move destination contents are part of a single named move. When a move source is stored as a revision in a WordprocessingML document, two pieces of information must be stored about that move destination:  A set of pieces of content which were moved - both inline-level content (§2.13.5.26) and paragraphs (§2.13.5.25)  A move destination container (or "bookmark") which specifies that all content within it which marked as a move destination is part of a single named move. The name attribute on the move container links a group of move …

**XML:** `w:moveToRangeEnd`.

**SDK candidates:** `Wordprocessing.MoveToRangeEnd`.

**Schema type declarations:** `CT_MarkupRange`.

**Referenced schema/base types:** `CT_Markup`, `ST_DisplacedByCustomXml`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.3); customXml (§2.5.1.4); customXml (§2.5.1.5); customXml (§2.5.1.6); deg (§7.1.2.26); del (§2.13.5.12); den (§7.1.2.28); docPartBody (§2.12.6); e (§7.1.2.32); endnote (§2.11.2); fldSimple (§2.16.21); fName (§7.1.2.37); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); hyperlink (§2.16.24); ins (§2.13.5.20); lim (§7.1.2.52); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); num (§7.1.2.75); oMath (§7.1.2.77); p (§2.3.1.22); rt (§2.3.3.23); rubyBase (§2.3.3.26); sdtContent (§2.5.2.32); sdtContent (§2.5.2.33); sdtContent (§2.5.2.34); sdtContent (§2.5.2.35); smartTag (§2.5.1.9); sub (§7.1.2.112); sup (§7.1.2.114); tbl (§2.4.36); tc (§2.4.62); tr (§2.4.75); txbxContent (§2.17.1.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `displacedByCustomXml` | `ST_DisplacedByCustomXml` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-28"></a>

## 2.13.5.28 — moveToRangeStart (Move Destination Location Container - Start)

Source: [Part 4 §2.13.5.28, printed p. 995, PDF p. 1784](../../../OpenXmlSpec.pdf#page=1784).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the start of the region whose move destination contents are part of a single named move. When a move destination is stored as a revision in a WordprocessingML document, two pieces of information must be stored about that move destination:  A set of pieces of content which were moved - both inline-level content (§2.13.5.26) and paragraphs (§2.13.5.25)  A move destination container (or "bookmark") which specifies that all content within it which marked as a move destination is part of a single named move. The name attribute on the move container links a group of move …

**XML:** `w:moveToRangeStart`.

**SDK candidates:** `Wordprocessing.MoveToRangeStart`.

**Schema type declarations:** `CT_MoveBookmark`.

**Referenced schema/base types:** `CT_Bookmark`, `ST_DateTime`, `ST_String`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.3); customXml (§2.5.1.4); customXml (§2.5.1.5); customXml (§2.5.1.6); deg (§7.1.2.26); del (§2.13.5.12); den (§7.1.2.28); docPartBody (§2.12.6); e (§7.1.2.32); endnote (§2.11.2); fldSimple (§2.16.21); fName (§7.1.2.37); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); hyperlink (§2.16.24); ins (§2.13.5.20); lim (§7.1.2.52); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); num (§7.1.2.75); oMath (§7.1.2.77); p (§2.3.1.22); rt (§2.3.3.23); rubyBase (§2.3.3.26); sdtContent (§2.5.2.32); sdtContent (§2.5.2.33); sdtContent (§2.5.2.34); sdtContent (§2.5.2.35); smartTag (§2.5.1.9); sub (§7.1.2.112); sup (§7.1.2.114); tbl (§2.4.36); tc (§2.4.62); tr (§2.4.75); txbxContent (§2.17.1.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `author` | `ST_String` | required | — |
| `date` | `ST_DateTime` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-29"></a>

## 2.13.5.29 — numberingChange (Previous Numbering Field Properties)

Source: [Part 4 §2.13.5.29, printed p. 1003, PDF p. 1792](../../../OpenXmlSpec.pdf#page=1792).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the previous state of the numbering displayed by a LISTNUM field (§2.16.5.40) within a WordprocessingML document when additional LISTNUM fields are added and revisions are being tracked. [Rationale: The legacy numbering mechanism provided by the LISTNUM field relies on the presence of fields in the run content of the document, rather than being a paragraph property (as numbering typically is represented). For this reason, these fields must store their previous state as a unique revision type on the field character of the numbering field. end rationale] If this element is supplied for a field which is not …

**XML:** `w:numberingChange`.

**SDK candidates:** `Wordprocessing.NumberingChange`.

**Schema type declarations:** `CT_TrackChangeNumbering`.

**Referenced schema/base types:** `CT_TrackChange`, `ST_String`.

**Parent contexts:** fldChar (§2.16.18).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `original` | `ST_String` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-30"></a>

## 2.13.5.30 — numberingChange (Previous Paragraph Numbering Properties)

Source: [Part 4 §2.13.5.30, printed p. 1007, PDF p. 1796](../../../OpenXmlSpec.pdf#page=1796).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the previous state of the numbering on a paragraph when revisions are being tracked. [Rationale: This mechanism is simply used to provide storage for revisions to numbering produced by legacy word processing applications, and applications are encouraged to use the pPrChange element to store these changes as changes to the paragraph properties instead. end rationale]

**XML:** `w:numberingChange`.

**SDK candidates:** `Wordprocessing.NumberingChange`.

**Schema type declarations:** `CT_TrackChangeNumbering`.

**Referenced schema/base types:** `CT_TrackChange`, `ST_String`.

**Parent contexts:** numPr (§2.3.1.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `original` | `ST_String` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-31"></a>

## 2.13.5.31 — pPrChange (Revision Information for Paragraph Properties)

Source: [Part 4 §2.13.5.31, printed p. 1013, PDF p. 1802](../../../OpenXmlSpec.pdf#page=1802).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the details about a single revision to a set of paragraph properties in a WordprocessingML document. This element stores this revision as follows:  The child element of this element contains the complete set of paragraph properties which were applied to this paragraph before this revision  The attributes of this element contain information about when this revision took place (i.e. when these properties became a 'former' set of paragraph properties).

**XML:** `w:pPrChange`.

**SDK candidates:** `Wordprocessing.ParagraphPropertiesChange`.

**Schema type declarations:** `CT_PPrChange`.

**Referenced schema/base types:** `CT_PPrBase`, `CT_TrackChange`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

**Child element references:** `pPr` (§2.3.1.25).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-32"></a>

## 2.13.5.32 — rPrChange (Revision Information for Run Properties)

Source: [Part 4 §2.13.5.32, printed p. 1015, PDF p. 1804](../../../OpenXmlSpec.pdf#page=1804).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the details about a single revision to a set of run properties in a WordprocessingML document. This element stores this revision as follows:  The child element of this element contains the complete set of run properties which were applied to this run before this revision  The attributes of this element contain information about when this revision took place (i.e. when these properties became a 'former' set of run properties).

**XML:** `w:rPrChange`.

**SDK candidates:** `Wordprocessing.ParagraphMarkRunPropertiesChange`, `Wordprocessing.RunPropertiesChange`.

**Schema type declarations:** `CT_RPrChange`.

**Referenced schema/base types:** `CT_RPrOriginal`, `CT_TrackChange`.

**Parent contexts:** rPr (§2.7.8.1); rPr (§2.5.2.26); rPr (§2.3.2.25); rPr (§2.7.4.4); rPr (§2.9.26); rPr (§2.5.2.27); rPr (§2.7.5.2).

**Child element references:** `rPr` (§2.3.2.26).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-33"></a>

## 2.13.5.33 — rPrChange (Revision Information for Run Properties on the Paragraph Mark)

Source: [Part 4 §2.13.5.33, printed p. 1017, PDF p. 1806](../../../OpenXmlSpec.pdf#page=1806).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the details about a single revision to a set of run properties applied to a paragraph mark within a WordprocessingML document. This element stores this revision as follows:  The child element of this element contains the complete set of run properties which were applied to this paragraph mark before this revision  The attributes of this element contain information about when this revision took place (i.e. when these properties became a 'former' set of run properties).

**XML:** `w:rPrChange`.

**SDK candidates:** `Wordprocessing.ParagraphMarkRunPropertiesChange`, `Wordprocessing.RunPropertiesChange`.

**Schema type declarations:** `CT_ParaRPrChange`.

**Referenced schema/base types:** `CT_ParaRPrOriginal`, `CT_TrackChange`.

**Parent contexts:** rPr (§2.3.1.29).

**Child element references:** `rPr` (§2.3.1.30).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-34"></a>

## 2.13.5.34 — sectPrChange (Revision Information for Section Properties)

Source: [Part 4 §2.13.5.34, printed p. 1019, PDF p. 1808](../../../OpenXmlSpec.pdf#page=1808).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the details about a single revision to a set of section properties in a WordprocessingML document. This element stores this revision as follows:  The child element of this element contains the complete set of section properties which were applied to the parent section before this revision  The attributes of this element contain information about when this revision took place (i.e. when these properties became a 'former' set of section properties).

**XML:** `w:sectPrChange`.

**SDK candidates:** `Wordprocessing.SectionPropertiesChange`.

**Schema type declarations:** `CT_SectPrChange`.

**Referenced schema/base types:** `CT_SectPrBase`, `CT_TrackChange`.

**Parent contexts:** sectPr (§2.6.18); sectPr (§2.6.19).

**Child element references:** `sectPr` (§2.6.17).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-35"></a>

## 2.13.5.35 — tblGridChange (Revision Information for Table Grid Column Definitions)

Source: [Part 4 §2.13.5.35, printed p. 1021, PDF p. 1810](../../../OpenXmlSpec.pdf#page=1810).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the details about a single revision to a table's grid column definitions within a WordprocessingML document. This element stores this revision as follows:  The child element of this element contains the definition of the table grid which was applied to the parent table before this revision

**XML:** `w:tblGridChange`.

**SDK candidates:** `Wordprocessing.TableGridChange`.

**Schema type declarations:** `CT_TblGridChange`.

**Referenced schema/base types:** `CT_Markup`, `CT_TblGridBase`.

**Parent contexts:** tblGrid (§2.4.44).

**Child element references:** `tblGrid` (§2.4.45).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-36"></a>

## 2.13.5.36 — tblPrChange (Revision Information for Table Properties)

Source: [Part 4 §2.13.5.36, printed p. 1023, PDF p. 1812](../../../OpenXmlSpec.pdf#page=1812).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the details about a single revision to a set of table properties in a WordprocessingML document. This element stores this revision as follows:  The child element of this element contains the complete set of table properties which were applied to the parent table before this revision  The attributes of this element contain information about when this revision took place (i.e. when these properties became a 'former' set of table properties).

**XML:** `w:tblPrChange`.

**SDK candidates:** `Wordprocessing.TablePropertiesChange`.

**Schema type declarations:** `CT_TblPrChange`.

**Referenced schema/base types:** `CT_TblPrBase`, `CT_TrackChange`.

**Parent contexts:** Parent Elements tblPr (§2.4.55).

**Child element references:** `tblPr` (§2.4.56).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-37"></a>

## 2.13.5.37 — tblPrExChange (Revision Information for Table-Level Property Exceptions)

Source: [Part 4 §2.13.5.37, printed p. 1025, PDF p. 1814](../../../OpenXmlSpec.pdf#page=1814).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the details about a single revision to a set of table-level property exceptions in a WordprocessingML document. This element stores this revision as follows:  The child element of this element contains the complete set of table-level property exceptions which were applied to the parent table row before this revision  The attributes of this element contain information about when this revision took place (i.e. when these properties became a 'former' set of table-level exception properties).

**XML:** `w:tblPrExChange`.

**SDK candidates:** `Wordprocessing.TablePropertyExceptionsChange`.

**Schema type declarations:** `CT_TblPrExChange`.

**Referenced schema/base types:** `CT_TblPrExBase`, `CT_TrackChange`.

**Parent contexts:** tblPrEx (§2.4.57).

**Child element references:** `tblPrEx` (§2.4.58).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-38"></a>

## 2.13.5.38 — tcPrChange (Revision Information for Table Cell Properties)

Source: [Part 4 §2.13.5.38, printed p. 1027, PDF p. 1816](../../../OpenXmlSpec.pdf#page=1816).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the details about a single revision to a set of table cell properties in a WordprocessingML document. This element stores this revision as follows:  The child element of this element contains the complete set of table cell properties which were applied to the parent table before this revision  The attributes of this element contain information about when this revision took place (i.e. when these properties became a 'former' set of table cell properties).

**XML:** `w:tcPrChange`.

**SDK candidates:** `Wordprocessing.TableCellPropertiesChange`.

**Schema type declarations:** `CT_TcPrChange`.

**Referenced schema/base types:** `CT_TcPrInner`, `CT_TrackChange`.

**Parent contexts:** tcPr (§2.7.5.8); tcPr (§2.7.5.9); tcPr (§2.4.67).

**Child element references:** `tcPr` (§2.4.66).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-5-39"></a>

## 2.13.5.39 — trPrChange (Revision Information for Table Row Properties)

Source: [Part 4 §2.13.5.39, printed p. 1030, PDF p. 1819](../../../OpenXmlSpec.pdf#page=1819).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the details about a single revision to a set of table row properties in a WordprocessingML document. This element stores this revision as follows:  The child element of this element contains the complete set of table row properties which were applied to the parent table row before this revision  The attributes of this element contain information about when this revision took place (i.e. when these properties became a 'former' set of table row properties).

**XML:** `w:trPrChange`.

**SDK candidates:** `Wordprocessing.TableRowPropertiesChange`.

**Schema type declarations:** `CT_TrPrChange`.

**Referenced schema/base types:** `CT_TrPrBase`, `CT_TrackChange`.

**Parent contexts:** trPr (§2.7.5.10); trPr (§2.7.5.11); trPr (§2.4.78).

**Child element references:** `trPr` (§2.4.79).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
