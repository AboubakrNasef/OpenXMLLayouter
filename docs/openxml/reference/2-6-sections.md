# 2.6 — Sections

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.6. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Introduce pages and section/story ownership first. Keep page-relative and document-relative coordinates distinct, then arrange the main story and dependent stories without overlap.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.6](#s-2-6) | Sections | topic |
| [2.6.1](#s-2-6-1) | bidi (Right to Left Section Layout) | element |
| [2.6.2](#s-2-6-2) | bottom (Bottom Border) | element |
| [2.6.3](#s-2-6-3) | col (Single Column Definition) | element |
| [2.6.4](#s-2-6-4) | cols (Column Definitions) | element |
| [2.6.5](#s-2-6-5) | docGrid (Document Grid) | element |
| [2.6.6](#s-2-6-6) | formProt (Only Allow Editing of Form Fields) | element |
| [2.6.7](#s-2-6-7) | left (Left Border) | element |
| [2.6.8](#s-2-6-8) | lnNumType (Line Numbering Settings) | element |
| [2.6.9](#s-2-6-9) | paperSrc (Paper Source Information) | element |
| [2.6.10](#s-2-6-10) | pgBorders (Page Borders) | element |
| [2.6.11](#s-2-6-11) | pgMar (Page Margins) | element |
| [2.6.12](#s-2-6-12) | pgNumType (Page Numbering Settings) | element |
| [2.6.13](#s-2-6-13) | pgSz (Page Size) | element |
| [2.6.14](#s-2-6-14) | printerSettings (Reference to Printer Settings Data) | element |
| [2.6.15](#s-2-6-15) | right (Right Border) | element |
| [2.6.16](#s-2-6-16) | rtlGutter (Gutter on Right Side of Page) | element |
| [2.6.17](#s-2-6-17) | sectPr (Previous Section Properties) | element |
| [2.6.18](#s-2-6-18) | sectPr (Document Final Section Properties) | element |
| [2.6.19](#s-2-6-19) | sectPr (Section Properties) | element |
| [2.6.20](#s-2-6-20) | textDirection (Text Flow Direction) | element |
| [2.6.21](#s-2-6-21) | top (Top Border) | element |
| [2.6.22](#s-2-6-22) | type (Section Type) | element |
| [2.6.23](#s-2-6-23) | vAlign (Vertical Text Alignment on Page) | element |

<a id="s-2-6"></a>

## 2.6 — Sections

Source: [Part 4 §2.6, printed p. 594, PDF p. 1383](../../../OpenXmlSpec.pdf#page=1383).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

WordprocessingML does not natively store the concept of pages, since it is based on paragraphs and runs (which are laid out on to pages by consumers of this content). However, although there is no concept of storing pages in the WordprocessingML format, it is often necessary to store information about a page or group of pages in a document, in order to store information that is to be used to format the pages on which a set of paragraphs will appear. In WordprocessingML, this information is stored via the use of sections. In WordprocessingML, sections are groupings of paragraphs that …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-6-1"></a>

## 2.6.1 — bidi (Right to Left Section Layout)

Source: [Part 4 §2.6.1, printed p. 595, PDF p. 1384](../../../OpenXmlSpec.pdf#page=1384).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that this section shall be presented using a right-to-left page direction. This property only affects section-level properties, and does not affect the layout of text within the contents of this section.

**XML:** `w:bidi`.

**SDK candidates:** `Wordprocessing.BiDi`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** sectPr (§2.6.17); sectPr (§2.6.18); sectPr (§2.6.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-6-2"></a>

## 2.6.2 — bottom (Bottom Border)

Source: [Part 4 §2.6.2, printed p. 596, PDF p. 1385](../../../OpenXmlSpec.pdf#page=1385).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presentation and display of the page border displayed at the bottom of each page in this section.

**XML:** `w:bottom`.

**SDK candidates:** `Wordprocessing.BottomBorder`, `Wordprocessing.BottomMargin`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** pgBorders (§2.6.10).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Border` | required | — |
| `color` | `ST_HexColor` | optional | — |
| `themeColor` | `ST_ThemeColor` | optional | — |
| `themeTint` | `ST_UcharHexNumber` | optional | — |
| `themeShade` | `ST_UcharHexNumber` | optional | — |
| `sz` | `ST_EighthPointMeasure` | optional | — |
| `space` | `ST_PointMeasure` | optional | — |
| `shadow` | `ST_OnOff` | optional | — |
| `frame` | `ST_OnOff` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-6-3"></a>

## 2.6.3 — col (Single Column Definition)

Source: [Part 4 §2.6.3, printed p. 603, PDF p. 1392](../../../OpenXmlSpec.pdf#page=1392).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the properties for a single column of text within this section.

**XML:** `w:col`.

**SDK candidates:** `Wordprocessing.Column`.

**Schema type declarations:** `CT_Column`.

**Referenced schema/base types:** `ST_TwipsMeasure`.

**Parent contexts:** cols (§2.6.4).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `w` | `ST_TwipsMeasure` | optional | — |
| `space` | `ST_TwipsMeasure` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-6-4"></a>

## 2.6.4 — cols (Column Definitions)

Source: [Part 4 §2.6.4, printed p. 604, PDF p. 1393](../../../OpenXmlSpec.pdf#page=1393).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of columns defined for this section in the document.

**XML:** `w:cols`.

**SDK candidates:** `Wordprocessing.Columns`.

**Schema type declarations:** `CT_Columns`.

**Referenced schema/base types:** `CT_Column`, `ST_DecimalNumber`, `ST_OnOff`, `ST_TwipsMeasure`.

**Parent contexts:** sectPr (§2.6.17); sectPr (§2.6.18); sectPr (§2.6.19).

**Child element references:** `col` (§2.6.3).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `equalWidth` | `ST_OnOff` | optional | — |
| `space` | `ST_TwipsMeasure` | optional | — |
| `num` | `ST_DecimalNumber` | optional | — |
| `sep` | `ST_OnOff` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-6-5"></a>

## 2.6.5 — docGrid (Document Grid)

Source: [Part 4 §2.6.5, printed p. 607, PDF p. 1396](../../../OpenXmlSpec.pdf#page=1396).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the settings for the document grid, which enables precise layout of full-width East Asian language characters within a document by specifying the desired number of characters per line and lines per page for all East Asian text content in this section.

**XML:** `w:docGrid`.

**SDK candidates:** `Wordprocessing.DocGrid`.

**Schema type declarations:** `CT_DocGrid`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_DocGrid`.

**Parent contexts:** sectPr (§2.6.17); sectPr (§2.6.18); sectPr (§2.6.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `type` | `ST_DocGrid` | not stated | — |
| `linePitch` | `ST_DecimalNumber` | not stated | — |
| `charSpace` | `ST_DecimalNumber` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-6-6"></a>

## 2.6.6 — formProt (Only Allow Editing of Form Fields)

Source: [Part 4 §2.6.6, printed p. 610, PDF p. 1399](../../../OpenXmlSpec.pdf#page=1399).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the contents of the current section shall be protected such that they cannot be edited by a user (if the consumer is displaying the document and allowing the user to make modification) except for the text contained in any form field or embedded control that is part of the current section.

**XML:** `w:formProt`.

**SDK candidates:** `Wordprocessing.FormProtection`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** sectPr (§2.6.17); sectPr (§2.6.18); sectPr (§2.6.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-6-7"></a>

## 2.6.7 — left (Left Border)

Source: [Part 4 §2.6.7, printed p. 611, PDF p. 1400](../../../OpenXmlSpec.pdf#page=1400).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presentation and display of the page border displayed at the left of each page in this section.

**XML:** `w:left`.

**SDK candidates:** `Wordprocessing.LeftBorder`, `Wordprocessing.LeftMargin`, `Wordprocessing.TableCellLeftMargin`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** Parent Elements pgBorders (§2.6.10).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Border` | required | — |
| `color` | `ST_HexColor` | optional | — |
| `themeColor` | `ST_ThemeColor` | optional | — |
| `themeTint` | `ST_UcharHexNumber` | optional | — |
| `themeShade` | `ST_UcharHexNumber` | optional | — |
| `sz` | `ST_EighthPointMeasure` | optional | — |
| `space` | `ST_PointMeasure` | optional | — |
| `shadow` | `ST_OnOff` | optional | — |
| `frame` | `ST_OnOff` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-6-8"></a>

## 2.6.8 — lnNumType (Line Numbering Settings)

Source: [Part 4 §2.6.8, printed p. 618, PDF p. 1407](../../../OpenXmlSpec.pdf#page=1407).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the settings for line numbering to be displayed before each column of text in this section in the document.

**XML:** `w:lnNumType`.

**SDK candidates:** `Wordprocessing.LineNumberType`.

**Schema type declarations:** `CT_LineNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_LineNumberRestart`, `ST_TwipsMeasure`.

**Parent contexts:** sectPr (§2.6.17); sectPr (§2.6.18); sectPr (§2.6.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `countBy` | `ST_DecimalNumber` | optional | — |
| `start` | `ST_DecimalNumber` | optional | — |
| `distance` | `ST_TwipsMeasure` | optional | — |
| `restart` | `ST_LineNumberRestart` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-6-9"></a>

## 2.6.9 — paperSrc (Paper Source Information)

Source: [Part 4 §2.6.9, printed p. 620, PDF p. 1409](../../../OpenXmlSpec.pdf#page=1409).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies printer-specific settings for the printer tray(s) that shall be used to print different pages in this section in the document.

**XML:** `w:paperSrc`.

**SDK candidates:** `Wordprocessing.PaperSource`.

**Schema type declarations:** `CT_PaperSource`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** sectPr (§2.6.17); sectPr (§2.6.18); sectPr (§2.6.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `first` | `ST_DecimalNumber` | not stated | — |
| `other` | `ST_DecimalNumber` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-6-10"></a>

## 2.6.10 — pgBorders (Page Borders)

Source: [Part 4 §2.6.10, printed p. 621, PDF p. 1410](../../../OpenXmlSpec.pdf#page=1410).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the page borders for each page in this section. Each child element of the pgBorders element specifies a specific of border (left, right, bottom, or top).

**XML:** `w:pgBorders`.

**SDK candidates:** `Wordprocessing.PageBorders`.

**Schema type declarations:** `CT_PageBorders`.

**Referenced schema/base types:** `CT_Border`, `ST_PageBorderDisplay`, `ST_PageBorderOffset`, `ST_PageBorderZOrder`.

**Parent contexts:** sectPr (§2.6.17); sectPr (§2.6.18); sectPr (§2.6.19).

**Child element references:** `bottom` (§2.6.2); `left` (§2.6.7); `right` (§2.6.15); `top` (§2.6.21).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `zOrder` | `ST_PageBorderZOrder` | optional | — |
| `display` | `ST_PageBorderDisplay` | optional | — |
| `offsetFrom` | `ST_PageBorderOffset` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-6-11"></a>

## 2.6.11 — pgMar (Page Margins)

Source: [Part 4 §2.6.11, printed p. 624, PDF p. 1413](../../../OpenXmlSpec.pdf#page=1413).

**Kind:** element. **Project status:** Partial (code inspection only): single-section continuous layout exists; real pages, bottom margins, and section transitions remain incomplete.

This element specifies the page margins for all pages in this section.

**XML:** `w:pgMar`.

**SDK candidates:** `Wordprocessing.PageMargin`.

**Schema type declarations:** `CT_PageMar`.

**Referenced schema/base types:** `ST_SignedTwipsMeasure`, `ST_TwipsMeasure`.

**Parent contexts:** sectPr (§2.6.17); sectPr (§2.6.18); sectPr (§2.6.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `top` | `ST_SignedTwipsMeasure` | required | — |
| `right` | `ST_TwipsMeasure` | required | — |
| `bottom` | `ST_SignedTwipsMeasure` | required | — |
| `left` | `ST_TwipsMeasure` | required | — |
| `header` | `ST_TwipsMeasure` | required | — |
| `footer` | `ST_TwipsMeasure` | required | — |
| `gutter` | `ST_TwipsMeasure` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-6-12"></a>

## 2.6.12 — pgNumType (Page Numbering Settings)

Source: [Part 4 §2.6.12, printed p. 629, PDF p. 1418](../../../OpenXmlSpec.pdf#page=1418).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the page numbering settings for all page numbers that appear in the contents of the current section.

**XML:** `w:pgNumType`.

**SDK candidates:** `Wordprocessing.PageNumberType`.

**Schema type declarations:** `CT_PageNumber`.

**Referenced schema/base types:** `ST_ChapterSep`, `ST_DecimalNumber`, `ST_NumberFormat`.

**Parent contexts:** sectPr (§2.6.17); sectPr (§2.6.18); sectPr (§2.6.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `fmt` | `ST_NumberFormat` | optional | — |
| `start` | `ST_DecimalNumber` | optional | — |
| `chapStyle` | `ST_DecimalNumber` | optional | — |
| `chapSep` | `ST_ChapterSep` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-6-13"></a>

## 2.6.13 — pgSz (Page Size)

Source: [Part 4 §2.6.13, printed p. 631, PDF p. 1420](../../../OpenXmlSpec.pdf#page=1420).

**Kind:** element. **Project status:** Partial (code inspection only): single-section continuous layout exists; real pages, bottom margins, and section transitions remain incomplete.

This element specifies the properties (size and orientation) for all pages in the current section.\

**XML:** `w:pgSz`.

**SDK candidates:** `Wordprocessing.PageSize`.

**Schema type declarations:** `CT_PageSz`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_PageOrientation`, `ST_TwipsMeasure`.

**Parent contexts:** sectPr (§2.6.17); sectPr (§2.6.18); sectPr (§2.6.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `w` | `ST_TwipsMeasure` | optional | — |
| `h` | `ST_TwipsMeasure` | optional | — |
| `orient` | `ST_PageOrientation` | optional | — |
| `code` | `ST_DecimalNumber` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-6-14"></a>

## 2.6.14 — printerSettings (Reference to Printer Settings Data)

Source: [Part 4 §2.6.14, printed p. 632, PDF p. 1421](../../../OpenXmlSpec.pdf#page=1421).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies an explicit relationship to a Printer Settings part containing information about the printer settings used for this section. If this element is omitted, than no additional settings are associated with this section.

**XML:** `w:printerSettings`.

**SDK candidates:** `Wordprocessing.PrinterSettingsReference`.

**Schema type declarations:** `CT_Rel`.

**Parent contexts:** sectPr (§2.6.17); sectPr (§2.6.18); sectPr (§2.6.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `r:id` | `reference/inline` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-6-15"></a>

## 2.6.15 — right (Right Border)

Source: [Part 4 §2.6.15, printed p. 634, PDF p. 1423](../../../OpenXmlSpec.pdf#page=1423).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presentation and display of the page border displayed at the right of each page in this section.

**XML:** `w:right`.

**SDK candidates:** `Wordprocessing.RightBorder`, `Wordprocessing.RightMargin`, `Wordprocessing.TableCellRightMargin`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** pgBorders (§2.6.10).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Border` | required | — |
| `color` | `ST_HexColor` | optional | — |
| `themeColor` | `ST_ThemeColor` | optional | — |
| `themeTint` | `ST_UcharHexNumber` | optional | — |
| `themeShade` | `ST_UcharHexNumber` | optional | — |
| `sz` | `ST_EighthPointMeasure` | optional | — |
| `space` | `ST_PointMeasure` | optional | — |
| `shadow` | `ST_OnOff` | optional | — |
| `frame` | `ST_OnOff` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-6-16"></a>

## 2.6.16 — rtlGutter (Gutter on Right Side of Page)

Source: [Part 4 §2.6.16, printed p. 640, PDF p. 1429](../../../OpenXmlSpec.pdf#page=1429).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the page gutter shall be placed on the right side of the page for this section only. The page gutter defines the amount of extra space added to the specified margin, above any existing margin values.

**XML:** `w:rtlGutter`.

**SDK candidates:** `Wordprocessing.GutterOnRight`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** sectPr (§2.6.17); sectPr (§2.6.18); sectPr (§2.6.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-6-17"></a>

## 2.6.17 — sectPr (Previous Section Properties)

Source: [Part 4 §2.6.17, printed p. 642, PDF p. 1431](../../../OpenXmlSpec.pdf#page=1431).

**Kind:** element. **Project status:** Partial (code inspection only): single-section continuous layout exists; real pages, bottom margins, and section transitions remain incomplete.

When specified as a child element of sectPrChange, the sectPr element specifies a set of section properties that were modified when the document was set to track all revisions.

**XML:** `w:sectPr`.

**SDK candidates:** `Wordprocessing.PreviousSectionProperties`, `Wordprocessing.SectionProperties`.

**Schema type declarations:** `CT_SectPrBase`.

**Parent contexts:** sectPrChange (§2.13.5.34).

**Child element references:** `bidi` (§2.6.1); `cols` (§2.6.4); `docGrid` (§2.6.5); `endnotePr` (§2.11.5); `footnotePr` (§2.11.12); `formProt` (§2.6.6); `lnNumType` (§2.6.8); `noEndnote` (§2.11.16); `paperSrc` (§2.6.9); `pgBorders` (§2.6.10); `pgMar` (§2.6.11); `pgNumType` (§2.6.12); `pgSz` (§2.6.13); `printerSettings` (§2.6.14); `rtlGutter` (§2.6.16); `textDirection` (§2.6.20); `titlePg` (§2.10.6); `type` (§2.6.22); `vAlign` (§2.6.23).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-6-18"></a>

## 2.6.18 — sectPr (Document Final Section Properties)

Source: [Part 4 §2.6.18, printed p. 644, PDF p. 1433](../../../OpenXmlSpec.pdf#page=1433).

**Kind:** element. **Project status:** Partial (code inspection only): single-section continuous layout exists; real pages, bottom margins, and section transitions remain incomplete.

This element defines the section properties for the final section of the document.

**XML:** `w:sectPr`.

**SDK candidates:** `Wordprocessing.PreviousSectionProperties`, `Wordprocessing.SectionProperties`.

**Schema type declarations:** `CT_SectPr`.

**Referenced schema/base types:** `CT_SectPrChange`.

**Parent contexts:** body (§2.2.2); docPartBody (§2.12.6).

**Child element references:** `bidi` (§2.6.1); `cols` (§2.6.4); `docGrid` (§2.6.5); `endnotePr` (§2.11.5); `footerReference` (§2.10.2); `footnotePr` (§2.11.12); `formProt` (§2.6.6); `headerReference` (§2.10.5); `lnNumType` (§2.6.8); `noEndnote` (§2.11.16); `paperSrc` (§2.6.9); `pgBorders` (§2.6.10); `pgMar` (§2.6.11); `pgNumType` (§2.6.12); `pgSz` (§2.6.13); `printerSettings` (§2.6.14); `rtlGutter` (§2.6.16); `sectPrChange` (§2.13.5.34); `textDirection` (§2.6.20); `titlePg` (§2.10.6); `type` (§2.6.22); `vAlign` (§2.6.23).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-6-19"></a>

## 2.6.19 — sectPr (Section Properties)

Source: [Part 4 §2.6.19, printed p. 647, PDF p. 1436](../../../OpenXmlSpec.pdf#page=1436).

**Kind:** element. **Project status:** Partial (code inspection only): single-section continuous layout exists; real pages, bottom margins, and section transitions remain incomplete.

This element defines the section properties for the a section of the document.

**XML:** `w:sectPr`.

**SDK candidates:** `Wordprocessing.PreviousSectionProperties`, `Wordprocessing.SectionProperties`.

**Schema type declarations:** `CT_SectPr`.

**Referenced schema/base types:** `CT_SectPrChange`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

**Child element references:** `bidi` (§2.6.1); `cols` (§2.6.4); `docGrid` (§2.6.5); `endnotePr` (§2.11.5); `footerReference` (§2.10.2); `footnotePr` (§2.11.12); `formProt` (§2.6.6); `headerReference` (§2.10.5); `lnNumType` (§2.6.8); `noEndnote` (§2.11.16); `paperSrc` (§2.6.9); `pgBorders` (§2.6.10); `pgMar` (§2.6.11); `pgNumType` (§2.6.12); `pgSz` (§2.6.13); `printerSettings` (§2.6.14); `rtlGutter` (§2.6.16); `sectPrChange` (§2.13.5.34); `textDirection` (§2.6.20); `titlePg` (§2.10.6); `type` (§2.6.22); `vAlign` (§2.6.23).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-6-20"></a>

## 2.6.20 — textDirection (Text Flow Direction)

Source: [Part 4 §2.6.20, printed p. 650, PDF p. 1439](../../../OpenXmlSpec.pdf#page=1439).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the direction of the text flow for this section.

**XML:** `w:textDirection`.

**SDK candidates:** `Wordprocessing.TextDirection`.

**Schema type declarations:** `CT_TextDirection`.

**Referenced schema/base types:** `ST_TextDirection`.

**Parent contexts:** sectPr (§2.6.17); sectPr (§2.6.18); sectPr (§2.6.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TextDirection` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-6-21"></a>

## 2.6.21 — top (Top Border)

Source: [Part 4 §2.6.21, printed p. 651, PDF p. 1440](../../../OpenXmlSpec.pdf#page=1440).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presentation and display of the page border displayed at the top of each page in this section.

**XML:** `w:top`.

**SDK candidates:** `Wordprocessing.TopBorder`, `Wordprocessing.TopMargin`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** pgBorders (§2.6.10).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Border` | required | — |
| `color` | `ST_HexColor` | optional | — |
| `themeColor` | `ST_ThemeColor` | optional | — |
| `themeTint` | `ST_UcharHexNumber` | optional | — |
| `themeShade` | `ST_UcharHexNumber` | optional | — |
| `sz` | `ST_EighthPointMeasure` | optional | — |
| `space` | `ST_PointMeasure` | optional | — |
| `shadow` | `ST_OnOff` | optional | — |
| `frame` | `ST_OnOff` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-6-22"></a>

## 2.6.22 — type (Section Type)

Source: [Part 4 §2.6.22, printed p. 657, PDF p. 1446](../../../OpenXmlSpec.pdf#page=1446).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the type of the current section. The section type specifies how the contents of the current section shall be placed relative to the previous section. WordprocessingML supports five distinct types of section breaks:  Next page section breaks (the default if type is not specified), which begin the new section on the following page.  Odd page section breaks, which begin the new section on the next odd-numbered page.  Even page section breaks, which begin the new section on the next even-numbered page.  Continuous section breaks, which begin the new section on the following paragraph. …

**XML:** `w:type`.

**SDK candidates:** `Wordprocessing.DocPartType`, `Wordprocessing.MailMergeFieldType`, `Wordprocessing.MailMergeSource`, `Wordprocessing.SectionType`, `Wordprocessing.TextBoxFormFieldType`.

**Schema type declarations:** `CT_SectType`.

**Referenced schema/base types:** `ST_SectionMark`.

**Parent contexts:** sectPr (§2.6.17); sectPr (§2.6.18); sectPr (§2.6.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_SectionMark` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-6-23"></a>

## 2.6.23 — vAlign (Vertical Text Alignment on Page)

Source: [Part 4 §2.6.23, printed p. 658, PDF p. 1447](../../../OpenXmlSpec.pdf#page=1447).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the vertical alignment for text on pages in the current section, relative to the top and bottom margins in the main document story on each page.

**XML:** `w:vAlign`.

**SDK candidates:** `Wordprocessing.TableCellVerticalAlignment`, `Wordprocessing.VerticalTextAlignmentOnPage`.

**Schema type declarations:** `CT_VerticalJc`.

**Referenced schema/base types:** `ST_VerticalJc`.

**Parent contexts:** sectPr (§2.6.17); sectPr (§2.6.18); sectPr (§2.6.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_VerticalJc` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
