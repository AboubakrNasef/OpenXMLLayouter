# 2.7.5 — Table Styles

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.7.5. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Resolve relationships and inherited definitions before layout. Preserve IDs and references; detect cycles and missing targets. These definitions normally affect formatting or generated content rather than becoming independent visible blocks.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.7.5](#s-2-7-5) | Table Styles | topic |
| [2.7.5.1](#s-2-7-5-1) | pPr (Table Style Conditional Formatting Paragraph Properties) | element |
| [2.7.5.2](#s-2-7-5-2) | rPr (Table Style Conditional Formatting Run Properties) | element |
| [2.7.5.3](#s-2-7-5-3) | tblPr (Table Style Conditional Formatting Table Properties) | element |
| [2.7.5.4](#s-2-7-5-4) | tblPr (Style Table Properties) | element |
| [2.7.5.5](#s-2-7-5-5) | tblStyleColBandSize (Number of Columns in Column Band) | element |
| [2.7.5.6](#s-2-7-5-6) | tblStylePr (Style Conditional Table Formatting Properties) | element |
| [2.7.5.7](#s-2-7-5-7) | tblStyleRowBandSize (Number of Rows in Row Band) | element |
| [2.7.5.8](#s-2-7-5-8) | tcPr (Style Table Cell Properties) | element |
| [2.7.5.9](#s-2-7-5-9) | tcPr (Table Style Conditional Formatting Table Cell Properties) | element |
| [2.7.5.10](#s-2-7-5-10) | trPr (Table Style Conditional Formatting Table Row Properties) | element |
| [2.7.5.11](#s-2-7-5-11) | trPr (Style Table Row Properties) | element |

<a id="s-2-7-5"></a>

## 2.7.5 — Table Styles

Source: [Part 4 §2.7.5, printed p. 707, PDF p. 1496](../../../OpenXmlSpec.pdf#page=1496).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Table styles are style definitions which apply to the contents of zero or more tables within a document. This definition may imply that the style can only define table properties (properties which apply to the table and its constituent rows and cells), however a table style can also define paragraph properties (properties which apply to the positioning and appearance of paragraphs) as well as character properties (properties which apply to runs) for all of the paragraphs and runs within the specified table in the document. Table styles can only be referenced by tables within a document, and they must be …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-5-1"></a>

## 2.7.5.1 — pPr (Table Style Conditional Formatting Paragraph Properties)

Source: [Part 4 §2.7.5.1, printed p. 710, PDF p. 1499](../../../OpenXmlSpec.pdf#page=1499).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of paragraph properties which shall be applied to all paragraphs within a table which match the conditional formatting type specified on the parent tblStylePr element. These properties are applied in the order specified via the style hierarchy.

**XML:** `w:pPr`.

**SDK candidates:** `Wordprocessing.ParagraphProperties`, `Wordprocessing.ParagraphPropertiesBaseStyle`, `Wordprocessing.ParagraphPropertiesExtended`, `Wordprocessing.PreviousParagraphProperties`, `Wordprocessing.StyleParagraphProperties`.

**Schema type declarations:** `CT_PPr`.

**Referenced schema/base types:** `CT_PPrBase`, `CT_PPrChange`, `CT_ParaRPr`, `CT_SectPr`.

**Parent contexts:** tblStylePr (§2.7.5.6).

**Child element references:** `adjustRightInd` (§2.3.1.1); `autoSpaceDE` (§2.3.1.2); `autoSpaceDN` (§2.3.1.3); `bidi` (§2.3.1.6); `cnfStyle` (§2.3.1.8); `contextualSpacing` (§2.3.1.9); `divId` (§2.3.1.10); `framePr` (§2.3.1.11); `ind` (§2.3.1.12); `jc` (§2.3.1.13); `keepLines` (§2.3.1.14); `keepNext` (§2.3.1.15); `kinsoku` (§2.3.1.16); `mirrorIndents` (§2.3.1.18); `numPr` (§2.3.1.19); `outlineLvl` (§2.3.1.20); `overflowPunct` (§2.3.1.21); `pageBreakBefore` (§2.3.1.23); `pBdr` (§2.3.1.24); `pPrChange` (§2.13.5.31); `pStyle` (§2.3.1.27); `rPr` (§2.3.1.29); `sectPr` (§2.6.19); `shd` (§2.3.1.31); `snapToGrid` (§2.3.1.32); `spacing` (§2.3.1.33); `suppressAutoHyphens` (§2.3.1.34); `suppressLineNumbers` (§2.3.1.35); `suppressOverlap` (§2.3.1.36); `tabs` (§2.3.1.38); `textAlignment` (§2.3.1.39); `textboxTightWrap` (§2.3.1.40); `textDirection` (§2.3.1.41); `topLinePunct` (§2.3.1.43); `widowControl` (§2.3.1.44); `wordWrap` (§2.3.1.45).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-5-2"></a>

## 2.7.5.2 — rPr (Table Style Conditional Formatting Run Properties)

Source: [Part 4 §2.7.5.2, printed p. 712, PDF p. 1501](../../../OpenXmlSpec.pdf#page=1501).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of run properties which shall be applied to all runs within a table which match the conditional formatting type specified on the parent tblStylePr element. These properties are applied in the order specified via the style hierarchy.

**XML:** `w:rPr`.

**SDK candidates:** `Wordprocessing.NumberingSymbolRunProperties`, `Wordprocessing.ParagraphMarkRunProperties`, `Wordprocessing.PreviousParagraphMarkRunProperties`, `Wordprocessing.PreviousRunProperties`, `Wordprocessing.RunProperties`, `Wordprocessing.RunPropertiesBaseStyle`, `Wordprocessing.StyleRunProperties`.

**Schema type declarations:** `CT_RPr`.

**Parent contexts:** tblStylePr (§2.7.5.6).

**Child element references:** `b` (§2.3.2.1); `bCs` (§2.3.2.2); `bdr` (§2.3.2.3); `caps` (§2.3.2.4); `color` (§2.3.2.5); `cs` (§2.3.2.6); `dstrike` (§2.3.2.7); `eastAsianLayout` (§2.3.2.8); `effect` (§2.3.2.9); `em` (§2.3.2.10); `emboss` (§2.3.2.11); `fitText` (§2.3.2.12); `highlight` (§2.3.2.13); `i` (§2.3.2.14); `iCs` (§2.3.2.15); `imprint` (§2.3.2.16); `kern` (§2.3.2.17); `lang` (§2.3.2.18); `noProof` (§2.3.2.19); `oMath` (§2.3.2.20); `outline` (§2.3.2.21); `position` (§2.3.2.22); `rFonts` (§2.3.2.24); `rPrChange` (§2.13.5.32); `rStyle` (§2.3.2.27); `rtl` (§2.3.2.28); `shadow` (§2.3.2.29); `shd` (§2.3.2.30); `smallCaps` (§2.3.2.31); `snapToGrid` (§2.3.2.32); `spacing` (§2.3.2.33); `specVanish` (§2.3.2.34); `strike` (§2.3.2.35); `sz` (§2.3.2.36); `szCs` (§2.3.2.37); `u` (§2.3.2.38); `vanish` (§2.3.2.39); `vertAlign` (§2.3.2.40); `w` (§2.3.2.41); `webHidden` (§2.3.2.42).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-5-3"></a>

## 2.7.5.3 — tblPr (Table Style Conditional Formatting Table Properties)

Source: [Part 4 §2.7.5.3, printed p. 714, PDF p. 1503](../../../OpenXmlSpec.pdf#page=1503).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of table properties which shall be applied to all regions within a table which match the conditional formatting type specified on the parent tblStylePr element. These properties are applied in the order specified via the style hierarchy. If the current conditional formatting type does not consist of one or more full table rows, then table properties which cannot be applied to a single cell or column

**XML:** `w:tblPr`.

**SDK candidates:** `Wordprocessing.PreviousTableProperties`, `Wordprocessing.StyleTableProperties`, `Wordprocessing.TableProperties`, `Wordprocessing.TableStyleConditionalFormattingTableProperties`.

**Schema type declarations:** `CT_TblPrBase`.

**Referenced schema/base types:** `CT_DecimalNumber`, `CT_Jc`, `CT_OnOff`, `CT_Shd`, `CT_ShortHexNumber`, `CT_String`, `CT_TblBorders`, `CT_TblCellMar`, `CT_TblLayoutType`, `CT_TblOverlap`, `CT_TblPPr`, `CT_TblWidth`.

**Parent contexts:** tblStylePr (§2.7.5.6).

**Child element references:** `bidiVisual` (§2.4.1); `jc` (§2.4.23); `shd` (§2.4.35); `tblBorders` (§2.4.38); `tblCellMar` (§2.4.39); `tblCellSpacing` (§2.4.43); `tblInd` (§2.4.48); `tblLayout` (§2.4.49); `tblLook` (§2.4.51); `tblOverlap` (§2.4.53); `tblpPr` (§2.4.54); `tblStyle` (§2.4.59); `tblStyleColBandSize` (§2.7.5.5); `tblStyleRowBandSize` (§2.7.5.7); `tblW` (§2.4.61).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-5-4"></a>

## 2.7.5.4 — tblPr (Style Table Properties)

Source: [Part 4 §2.7.5.4, printed p. 716, PDF p. 1505](../../../OpenXmlSpec.pdf#page=1505).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of table properties which shall be applied to the table. These properties are not conditional and shall always be applied (although they are applied before all conditional formatting properties).

**XML:** `w:tblPr`.

**SDK candidates:** `Wordprocessing.PreviousTableProperties`, `Wordprocessing.StyleTableProperties`, `Wordprocessing.TableProperties`, `Wordprocessing.TableStyleConditionalFormattingTableProperties`.

**Schema type declarations:** `CT_TblPrBase`.

**Referenced schema/base types:** `CT_DecimalNumber`, `CT_Jc`, `CT_OnOff`, `CT_Shd`, `CT_ShortHexNumber`, `CT_String`, `CT_TblBorders`, `CT_TblCellMar`, `CT_TblLayoutType`, `CT_TblOverlap`, `CT_TblPPr`, `CT_TblWidth`.

**Parent contexts:** style (§2.7.3.17).

**Child element references:** `bidiVisual` (§2.4.1); `jc` (§2.4.23); `shd` (§2.4.35); `tblBorders` (§2.4.38); `tblCellMar` (§2.4.39); `tblCellSpacing` (§2.4.43); `tblInd` (§2.4.48); `tblLayout` (§2.4.49); `tblLook` (§2.4.51); `tblOverlap` (§2.4.53); `tblpPr` (§2.4.54); `tblStyle` (§2.4.59); `tblStyleColBandSize` (§2.7.5.5); `tblStyleRowBandSize` (§2.7.5.7); `tblW` (§2.4.61).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-5-5"></a>

## 2.7.5.5 — tblStyleColBandSize (Number of Columns in Column Band)

Source: [Part 4 §2.7.5.5, printed p. 717, PDF p. 1506](../../../OpenXmlSpec.pdf#page=1506).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the number of columns which shall comprise each a table style column band for this table style. This element determines how many columns constitute each of the column bands for the current table, allowing column band formatting to be applied to groups of columns (rather than just single alternating columns) when the table is formatted. If this element is omitted, then the default number of columns in a single column band shall be assumed to be 1.

**XML:** `w:tblStyleColBandSize`.

**SDK candidates:** `Wordprocessing.TableStyleColumnBandSize`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** tblPr (§2.7.5.3); tblPr (§2.7.5.4); tblPr (§2.4.55); tblPr (§2.4.56).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-5-6"></a>

## 2.7.5.6 — tblStylePr (Style Conditional Table Formatting Properties)

Source: [Part 4 §2.7.5.6, printed p. 718, PDF p. 1507](../../../OpenXmlSpec.pdf#page=1507).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a set of formatting properties which shall be conditionally applied to the parts of a table which match the requirement specified on the type attribute. These table conditional formats are applied to different regions of the table as follows: All rows in the table can also have conditional formatting on an alternating row/column basis as well as follows: When specified, these conditional formats shall be applied in the following order (therefore subsequent formats override properties on previous formats):  Whole table  Banded columns, even column banding  Banded rows, even row banding  First row, last …

**XML:** `w:tblStylePr`.

**SDK candidates:** `Wordprocessing.TableStyleProperties`.

**Schema type declarations:** `CT_TblStylePr`.

**Referenced schema/base types:** `CT_PPr`, `CT_RPr`, `CT_TblPrBase`, `CT_TcPr`, `CT_TrPr`, `ST_TblStyleOverrideType`.

**Parent contexts:** style (§2.7.3.17).

**Child element references:** `pPr` (§2.7.5.1); `rPr` (§2.7.5.2); `tblPr` (§2.7.5.3); `tcPr` (§2.7.5.9); `trPr` (§2.7.5.10).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `type` | `ST_TblStyleOverrideType` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-5-7"></a>

## 2.7.5.7 — tblStyleRowBandSize (Number of Rows in Row Band)

Source: [Part 4 §2.7.5.7, printed p. 721, PDF p. 1510](../../../OpenXmlSpec.pdf#page=1510).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the number of rows which shall comprise each a table style row band for this table style. This element determines how many rows constitute each of the row bands for the current table, allowing row band formatting to be applied to groups of rows (rather than just single alternating rows) when the table is formatted. If this element is omitted, then the default number of rows in a single row band shall be assumed to be 1.

**XML:** `w:tblStyleRowBandSize`.

**SDK candidates:** `Wordprocessing.TableStyleRowBandSize`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** tblPr (§2.7.5.3); tblPr (§2.7.5.4); tblPr (§2.4.55); tblPr (§2.4.56).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-5-8"></a>

## 2.7.5.8 — tcPr (Style Table Cell Properties)

Source: [Part 4 §2.7.5.8, printed p. 722, PDF p. 1511](../../../OpenXmlSpec.pdf#page=1511).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of table cell properties which shall be applied to the table. These properties are not conditional and shall always be applied (although they are applied before all conditional formatting properties).

**XML:** `w:tcPr`.

**SDK candidates:** `Wordprocessing.PreviousTableCellProperties`, `Wordprocessing.StyleTableCellProperties`, `Wordprocessing.TableCellProperties`, `Wordprocessing.TableStyleConditionalFormattingTableCellProperties`.

**Schema type declarations:** `CT_TcPr`.

**Referenced schema/base types:** `CT_TcPrChange`, `CT_TcPrInner`.

**Parent contexts:** style (§2.7.3.17).

**Child element references:** `cellDel` (§2.13.5.1); `cellIns` (§2.13.5.2); `cellMerge` (§2.13.5.3); `cnfStyle` (§2.4.7); `gridSpan` (§2.4.13); `hideMark` (§2.4.15); `hMerge` (§2.4.16); `noWrap` (§2.4.28); `shd` (§2.4.33); `tcBorders` (§2.4.63); `tcFitText` (§2.4.64); `tcMar` (§2.4.65); `tcPrChange` (§2.13.5.38); `tcW` (§2.4.68); `textDirection` (§2.4.69); `vAlign` (§2.4.80); `vMerge` (§2.4.81).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-5-9"></a>

## 2.7.5.9 — tcPr (Table Style Conditional Formatting Table Cell Properties)

Source: [Part 4 §2.7.5.9, printed p. 723, PDF p. 1512](../../../OpenXmlSpec.pdf#page=1512).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of table cell properties which shall be applied to all regions within a table which match the conditional formatting type specified on the parent tblStylePr element. These properties are applied in the order specified via the style hierarchy.

**XML:** `w:tcPr`.

**SDK candidates:** `Wordprocessing.PreviousTableCellProperties`, `Wordprocessing.StyleTableCellProperties`, `Wordprocessing.TableCellProperties`, `Wordprocessing.TableStyleConditionalFormattingTableCellProperties`.

**Schema type declarations:** `CT_TcPr`.

**Referenced schema/base types:** `CT_TcPrChange`, `CT_TcPrInner`.

**Parent contexts:** tblStylePr (§2.7.5.6).

**Child element references:** `cellDel` (§2.13.5.1); `cellIns` (§2.13.5.2); `cellMerge` (§2.13.5.3); `cnfStyle` (§2.4.7); `gridSpan` (§2.4.13); `hideMark` (§2.4.15); `hMerge` (§2.4.16); `noWrap` (§2.4.28); `shd` (§2.4.33); `tcBorders` (§2.4.63); `tcFitText` (§2.4.64); `tcMar` (§2.4.65); `tcPrChange` (§2.13.5.38); `tcW` (§2.4.68); `textDirection` (§2.4.69); `vAlign` (§2.4.80); `vMerge` (§2.4.81).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-5-10"></a>

## 2.7.5.10 — trPr (Table Style Conditional Formatting Table Row Properties)

Source: [Part 4 §2.7.5.10, printed p. 725, PDF p. 1514](../../../OpenXmlSpec.pdf#page=1514).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of table row properties which shall be applied to all rows within a table which match the conditional formatting type specified on the parent tblStylePr element. These properties are applied in the order specified via the style hierarchy.

**XML:** `w:trPr`.

**SDK candidates:** `Wordprocessing.PreviousTableRowProperties`, `Wordprocessing.TableRowProperties`, `Wordprocessing.TableStyleConditionalFormattingTableRowProperties`.

**Schema type declarations:** `CT_TrPr`.

**Referenced schema/base types:** `CT_TrPrBase`, `CT_TrPrChange`, `CT_TrackChange`.

**Parent contexts:** tblStylePr (§2.7.5.6).

**Child element references:** `cantSplit` (§2.4.6); `cnfStyle` (§2.4.8); `del` (§2.13.5.14); `divId` (§2.4.9); `gridAfter` (§2.4.10); `gridBefore` (§2.4.11); `hidden` (§2.4.14); `ins` (§2.13.5.16); `jc` (§2.4.22); `tblCellSpacing` (§2.4.42); `tblHeader` (§2.4.46); `trHeight` (§2.4.77); `trPrChange` (§2.13.5.39); `wAfter` (§2.4.82); `wBefore` (§2.4.83).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-5-11"></a>

## 2.7.5.11 — trPr (Style Table Row Properties)

Source: [Part 4 §2.7.5.11, printed p. 726, PDF p. 1515](../../../OpenXmlSpec.pdf#page=1515).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of table row properties which shall be applied to the table. These properties are not conditional and shall always be applied (although they are applied before all conditional formatting properties).

**XML:** `w:trPr`.

**SDK candidates:** `Wordprocessing.PreviousTableRowProperties`, `Wordprocessing.TableRowProperties`, `Wordprocessing.TableStyleConditionalFormattingTableRowProperties`.

**Schema type declarations:** `CT_TrPr`.

**Referenced schema/base types:** `CT_TrPrBase`, `CT_TrPrChange`, `CT_TrackChange`.

**Parent contexts:** style (§2.7.3.17).

**Child element references:** `cantSplit` (§2.4.6); `cnfStyle` (§2.4.8); `del` (§2.13.5.14); `divId` (§2.4.9); `gridAfter` (§2.4.10); `gridBefore` (§2.4.11); `hidden` (§2.4.14); `ins` (§2.13.5.16); `jc` (§2.4.22); `tblCellSpacing` (§2.4.42); `tblHeader` (§2.4.46); `trHeight` (§2.4.77); `trPrChange` (§2.13.5.39); `wAfter` (§2.4.82); `wBefore` (§2.4.83).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
