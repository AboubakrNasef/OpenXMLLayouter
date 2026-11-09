# 2.4 — Tables

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.4. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Add table/row/cell composites before placing their paragraphs. Determine a grid and widths, measure cell content, resolve merges, calculate row heights, then place and paginate the table.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.4](#s-2-4) | Tables | topic |
| [2.4.1](#s-2-4-1) | bidiVisual (Visually Right to Left Table) | element |
| [2.4.2](#s-2-4-2) | bottom (Table Cell Bottom Margin Exception) | element |
| [2.4.3](#s-2-4-3) | bottom (Table Cell Bottom Border) | element |
| [2.4.4](#s-2-4-4) | bottom (Table Bottom Border) | element |
| [2.4.5](#s-2-4-5) | bottom (Table Cell Bottom Margin Default) | element |
| [2.4.6](#s-2-4-6) | cantSplit (Table Row Cannot Break Across Pages) | element |
| [2.4.7](#s-2-4-7) | cnfStyle (Table Cell Conditional Formatting) | element |
| [2.4.8](#s-2-4-8) | cnfStyle (Table Row Conditional Formatting) | element |
| [2.4.9](#s-2-4-9) | divId (Associated HTML div ID) | element |
| [2.4.10](#s-2-4-10) | gridAfter (Grid Columns After Last Cell) | element |
| [2.4.11](#s-2-4-11) | gridBefore (Grid Columns Before First Cell) | element |
| [2.4.12](#s-2-4-12) | gridCol (Grid Column Definition) | element |
| [2.4.13](#s-2-4-13) | gridSpan (Grid Columns Spanned by Current Table Cell) | element |
| [2.4.14](#s-2-4-14) | hidden (Hidden Table Row Marker) | element |
| [2.4.15](#s-2-4-15) | hideMark (Ignore End Of Cell Marker In Row Height Calculation) | element |
| [2.4.16](#s-2-4-16) | hMerge (Horizontally Merged Cell) | element |
| [2.4.17](#s-2-4-17) | insideH (Table Inside Horizontal Edges Border) | element |
| [2.4.18](#s-2-4-18) | insideH (Table Cell Inside Horizontal Edges Border) | element |
| [2.4.19](#s-2-4-19) | insideV (Table Cell Inside Vertical Edges Border) | element |
| [2.4.20](#s-2-4-20) | insideV (Table Inside Vertical Edges Border) | element |
| [2.4.21](#s-2-4-21) | jc (Table Alignment Exception) | element |
| [2.4.22](#s-2-4-22) | jc (Table Row Alignment) | element |
| [2.4.23](#s-2-4-23) | jc (Table Alignment) | element |
| [2.4.24](#s-2-4-24) | left (Table Cell Left Border) | element |
| [2.4.25](#s-2-4-25) | left (Table Cell Left Margin Exception) | element |
| [2.4.26](#s-2-4-26) | left (Table Cell Left Margin Default) | element |
| [2.4.27](#s-2-4-27) | left (Table Left Border) | element |
| [2.4.28](#s-2-4-28) | noWrap (Don't Wrap Cell Content) | element |
| [2.4.29](#s-2-4-29) | right (Table Cell Right Margin Default) | element |
| [2.4.30](#s-2-4-30) | right (Table Cell Right Border) | element |
| [2.4.31](#s-2-4-31) | right (Table Cell Right Margin Exception) | element |
| [2.4.32](#s-2-4-32) | right (Table Right Border) | element |
| [2.4.33](#s-2-4-33) | shd (Table Cell Shading) | element |
| [2.4.34](#s-2-4-34) | shd (Table Shading Exception) | element |
| [2.4.35](#s-2-4-35) | shd (Table Shading) | element |
| [2.4.36](#s-2-4-36) | tbl (Table) | element |
| [2.4.37](#s-2-4-37) | tblBorders (Table Borders Exceptions) | element |
| [2.4.38](#s-2-4-38) | tblBorders (Table Borders) | element |
| [2.4.39](#s-2-4-39) | tblCellMar (Table Cell Margin Defaults) | element |
| [2.4.40](#s-2-4-40) | tblCellMar (Table Cell Margin Exceptions) | element |
| [2.4.41](#s-2-4-41) | tblCellSpacing (Table Cell Spacing Exception) | element |
| [2.4.42](#s-2-4-42) | tblCellSpacing (Table Row Cell Spacing) | element |
| [2.4.43](#s-2-4-43) | tblCellSpacing (Table Cell Spacing Default) | element |
| [2.4.44](#s-2-4-44) | tblGrid (Table Grid) | element |
| [2.4.45](#s-2-4-45) | tblGrid (Previous Table Grid) | element |
| [2.4.46](#s-2-4-46) | tblHeader (Repeat Table Row on Every New Page) | element |
| [2.4.47](#s-2-4-47) | tblInd (Table Indent from Leading Margin Exception) | element |
| [2.4.48](#s-2-4-48) | tblInd (Table Indent from Leading Margin) | element |
| [2.4.49](#s-2-4-49) | tblLayout (Table Layout) | element |
| [2.4.50](#s-2-4-50) | tblLayout (Table Layout Exception) | element |
| [2.4.51](#s-2-4-51) | tblLook (Table Style Conditional Formatting Settings) | element |
| [2.4.52](#s-2-4-52) | tblLook (Table Style Conditional Formatting Settings Exception) | element |
| [2.4.53](#s-2-4-53) | tblOverlap (Floating Table Allows Other Tables to Overlap) | element |
| [2.4.54](#s-2-4-54) | tblpPr (Floating Table Positioning) | element |
| [2.4.55](#s-2-4-55) | tblPr (Table Properties) | element |
| [2.4.56](#s-2-4-56) | tblPr (Previous Table Properties) | element |
| [2.4.57](#s-2-4-57) | tblPrEx (Table-Level Property Exceptions) | element |
| [2.4.58](#s-2-4-58) | tblPrEx (Previous Table-Level Property Exceptions) | element |
| [2.4.59](#s-2-4-59) | tblStyle (Referenced Table Style) | element |
| [2.4.60](#s-2-4-60) | tblW (Preferred Table Width Exception) | element |
| [2.4.61](#s-2-4-61) | tblW (Preferred Table Width) | element |
| [2.4.62](#s-2-4-62) | tc (Table Cell) | element |
| [2.4.63](#s-2-4-63) | tcBorders (Table Cell Borders) | element |
| [2.4.64](#s-2-4-64) | tcFitText (Fit Text Within Cell) | element |
| [2.4.65](#s-2-4-65) | tcMar (Single Table Cell Margins) | element |
| [2.4.66](#s-2-4-66) | tcPr (Previous Table Cell Properties) | element |
| [2.4.67](#s-2-4-67) | tcPr (Table Cell Properties) | element |
| [2.4.68](#s-2-4-68) | tcW (Preferred Table Cell Width) | element |
| [2.4.69](#s-2-4-69) | textDirection (Table Cell Text Flow Direction) | element |
| [2.4.70](#s-2-4-70) | tl2br (Table Cell Top Left to Bottom Right Diagonal Border) | element |
| [2.4.71](#s-2-4-71) | top (Table Top Border) | element |
| [2.4.72](#s-2-4-72) | top (Table Cell Top Margin Default) | element |
| [2.4.73](#s-2-4-73) | top (Table Cell Top Margin Exception) | element |
| [2.4.74](#s-2-4-74) | top (Table Cell Top Border) | element |
| [2.4.75](#s-2-4-75) | tr (Table Row) | element |
| [2.4.76](#s-2-4-76) | tr2bl (Table Cell Top Right to Bottom Left Diagonal Border) | element |
| [2.4.77](#s-2-4-77) | trHeight (Table Row Height) | element |
| [2.4.78](#s-2-4-78) | trPr (Table Row Properties) | element |
| [2.4.79](#s-2-4-79) | trPr (Previous Table Row Properties) | element |
| [2.4.80](#s-2-4-80) | vAlign (Table Cell Vertical Alignment) | element |
| [2.4.81](#s-2-4-81) | vMerge (Vertically Merged Cell) | element |
| [2.4.82](#s-2-4-82) | wAfter (Preferred Width After Table Row) | element |
| [2.4.83](#s-2-4-83) | wBefore (Preferred Width Before Table Row) | element |

<a id="s-2-4"></a>

## 2.4 — Tables

Source: [Part 4 §2.4, printed p. 279, PDF p. 1068](../../../OpenXmlSpec.pdf#page=1068).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Another type of block-level content in WordprocessingML, a table is a set of paragraphs (and other block-level content) arranged in rows and columns. Tables in WordprocessingML are defined via the tbl element, which is analogous to the HTML <table> tag. The table element specifies the location of a table present in the document. A tbl element (§2.4.36) has two elements that define its properties:  tblPr (§2.4.55), which defines the set of table-wide properties (such as style and width)  tblGrid (§2.4.44), which defines the grid layout of the table. A tbl element can also contain an arbitrary non-zero number …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-1"></a>

## 2.4.1 — bidiVisual (Visually Right to Left Table)

Source: [Part 4 §2.4.1, printed p. 281, PDF p. 1070](../../../OpenXmlSpec.pdf#page=1070).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the cells with this table shall be visually represented in a right to left direction. This element also affects the application of all table-level properties. When this property is specified, then the ordering of all cells (and table-level properties) in this table shall be applied to the table assuming that the table is a normal left to right table, but the table cells shall be displayed in a right to left direction.

**XML:** `w:bidiVisual`.

**SDK candidates:** `Wordprocessing.BiDiVisual`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** tblPr (§2.7.5.3); tblPr (§2.7.5.4); tblPr (§2.4.55); tblPr (§2.4.56).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-2"></a>

## 2.4.2 — bottom (Table Cell Bottom Margin Exception)

Source: [Part 4 §2.4.2, printed p. 283, PDF p. 1072](../../../OpenXmlSpec.pdf#page=1072).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the amount of space which shall be left between the bottom extent of the cell contents and the border of a specific table cell within a table. This setting shall override the table cell bottom margin definition specified by the bottom element contained within the table properties (§2.4.5). This value is specified in the units applied via its type attribute. Any width value of type pct or auto for this element shall be ignored. If omitted, then this table cell shall use the bottom cell margins defined in the bottom element contained within the table properties (§2.4.5).

**XML:** `w:bottom`.

**SDK candidates:** `Wordprocessing.BottomBorder`, `Wordprocessing.BottomMargin`.

**Schema type declarations:** `CT_TblWidth`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_TblWidth`.

**Parent contexts:** tcMar (§2.4.65).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `w` | `ST_DecimalNumber` | not stated | — |
| `type` | `ST_TblWidth` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-3"></a>

## 2.4.3 — bottom (Table Cell Bottom Border)

Source: [Part 4 §2.4.3, printed p. 284, PDF p. 1073](../../../OpenXmlSpec.pdf#page=1073).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which shall be displayed at the bottom of the current table cell. The appearance of this table cell border in the document shall be determined by the following settings:  If the net tblCellSpacing element value (§2.4.41;§2.4.42;§2.4.43) applied to the cell is non-zero, then the cell border shall always be displayed  Otherwise, the display of the border is subject to the conflict resolution algorithm defined by the tcBorders element (§2.4.63) and the tblBorders element (§2.4.37;§2.4.38) If this element is omitted, then the bottom of this table cell shall not have a cell border, and …

**XML:** `w:bottom`.

**SDK candidates:** `Wordprocessing.BottomBorder`, `Wordprocessing.BottomMargin`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** tcBorders (§2.4.63).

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

<a id="s-2-4-4"></a>

## 2.4.4 — bottom (Table Bottom Border)

Source: [Part 4 §2.4.4, printed p. 291, PDF p. 1080](../../../OpenXmlSpec.pdf#page=1080).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which shall be displayed at the bottom of the current table. The appearance of this table border in the document shall be determined by the following settings:  The display of the border is subject to the conflict resolution algorithm defined by the tcBorders element (§2.4.63) and the tblBorders element (§2.4.37;§2.4.38) If this element is omitted, then the bottom of this table shall have the border specified by the associated table style. If no bottom border is specified in the style hierarchy, then this table shall not have a bottom border.

**XML:** `w:bottom`.

**SDK candidates:** `Wordprocessing.BottomBorder`, `Wordprocessing.BottomMargin`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** Parent Elements tblBorders (§2.4.37); tblBorders (§2.4.38).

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

<a id="s-2-4-5"></a>

## 2.4.5 — bottom (Table Cell Bottom Margin Default)

Source: [Part 4 §2.4.5, printed p. 297, PDF p. 1086](../../../OpenXmlSpec.pdf#page=1086).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the amount of space which shall be left between the bottom extent of the cell contents and the border of all table cells within the parent table (or table row). This setting may be overridden by the table cell bottom margin definition specified by the bottom element contained within the table cell's properties (§2.4.2). This value is specified in the units applied via its type attribute. Any width value of type pct or auto for this element shall be ignored. If this element is omitted, then it shall inherit the table cell margin from the associated table …

**XML:** `w:bottom`.

**SDK candidates:** `Wordprocessing.BottomBorder`, `Wordprocessing.BottomMargin`.

**Schema type declarations:** `CT_TblWidth`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_TblWidth`.

**Parent contexts:** tblCellMar (§2.4.39); tblCellMar (§2.4.40).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `w` | `ST_DecimalNumber` | not stated | — |
| `type` | `ST_TblWidth` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-6"></a>

## 2.4.6 — cantSplit (Table Row Cannot Break Across Pages)

Source: [Part 4 §2.4.6, printed p. 299, PDF p. 1088](../../../OpenXmlSpec.pdf#page=1088).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether the contents within the current cell shall be rendered on a single page. When displaying the contents of a table cell (such as the table cells in this specification), it is possible that a page break would fall within the contents of a table cell, causing the contents of that cell to be displayed across two different pages. If this property is set, then all contents of a table row shall be rendered on the same page by moving the start of the current row to the start of a new page if necessary. If the …

**XML:** `w:cantSplit`.

**SDK candidates:** `Wordprocessing.CantSplit`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** trPr (§2.7.5.10); trPr (§2.7.5.11); trPr (§2.4.78); trPr (§2.4.79).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-7"></a>

## 2.4.7 — cnfStyle (Table Cell Conditional Formatting)

Source: [Part 4 §2.4.7, printed p. 302, PDF p. 1091](../../../OpenXmlSpec.pdf#page=1091).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of conditional table style formatting properties which have been applied to this table cell.

**XML:** `w:cnfStyle`.

**SDK candidates:** `Wordprocessing.ConditionalFormatStyle`.

**Schema type declarations:** `CT_Cnf`.

**Referenced schema/base types:** `ST_Cnf`.

**Parent contexts:** tcPr (§2.7.5.8); tcPr (§2.4.66); tcPr (§2.7.5.9); tcPr (§2.4.67).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Cnf` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-8"></a>

## 2.4.8 — cnfStyle (Table Row Conditional Formatting)

Source: [Part 4 §2.4.8, printed p. 303, PDF p. 1092](../../../OpenXmlSpec.pdf#page=1092).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of conditional table style formatting properties which have been applied to this table row.

**XML:** `w:cnfStyle`.

**SDK candidates:** `Wordprocessing.ConditionalFormatStyle`.

**Schema type declarations:** `CT_Cnf`.

**Referenced schema/base types:** `ST_Cnf`.

**Parent contexts:** trPr (§2.7.5.10); trPr (§2.7.5.11); trPr (§2.4.78); trPr (§2.4.79).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Cnf` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-9"></a>

## 2.4.9 — divId (Associated HTML div ID)

Source: [Part 4 §2.4.9, printed p. 305, PDF p. 1094](../../../OpenXmlSpec.pdf#page=1094).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the HTML div information which is associated with the current table row. This information, stored in the Web Settings part, is used to associate one or more table rows with a particular HTML div element.

**XML:** `w:divId`.

**SDK candidates:** `Wordprocessing.DivId`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** trPr (§2.7.5.10); trPr (§2.7.5.11); trPr (§2.4.78); trPr (§2.4.79).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-10"></a>

## 2.4.10 — gridAfter (Grid Columns After Last Cell)

Source: [Part 4 §2.4.10, printed p. 307, PDF p. 1096](../../../OpenXmlSpec.pdf#page=1096).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the number of grid columns in the parent table's table grid (§2.4.44; §2.4.45) which shall be left after the last cell in the table row. If this element conflicts with the remaining size of the document grid after all table cells in this row have been added to the grid, then it shall be ignored. If this element is not specified, then its value shall be assumed to be zero grid units.

**XML:** `w:gridAfter`.

**SDK candidates:** `Wordprocessing.GridAfter`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** trPr (§2.7.5.10); trPr (§2.7.5.11); trPr (§2.4.78); trPr (§2.4.79).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-11"></a>

## 2.4.11 — gridBefore (Grid Columns Before First Cell)

Source: [Part 4 §2.4.11, printed p. 308, PDF p. 1097](../../../OpenXmlSpec.pdf#page=1097).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the number of grid columns in the parent table's table grid (§2.4.44; §2.4.45) which shall be skipped before the contents of this table row (its table cells) are added to the parent table.

**XML:** `w:gridBefore`.

**SDK candidates:** `Wordprocessing.GridBefore`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** trPr (§2.7.5.10); trPr (§2.7.5.11); trPr (§2.4.78); trPr (§2.4.79).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-12"></a>

## 2.4.12 — gridCol (Grid Column Definition)

Source: [Part 4 §2.4.12, printed p. 309, PDF p. 1098](../../../OpenXmlSpec.pdf#page=1098).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence and details about a single grid column within a table grid. A grid column is a logical column in a table used to specify the presence of a shared vertical edge in the table. When table cells are then added to this table, these shared edges (or grid columns, looking at the column between those shared edges) determine how table cells are placed into the table grid.

**XML:** `w:gridCol`.

**SDK candidates:** `Wordprocessing.GridColumn`.

**Schema type declarations:** `CT_TblGridCol`.

**Referenced schema/base types:** `ST_TwipsMeasure`.

**Parent contexts:** tblGrid (§2.4.44); tblGrid (§2.4.45).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `w` | `ST_TwipsMeasure` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-13"></a>

## 2.4.13 — gridSpan (Grid Columns Spanned by Current Table Cell)

Source: [Part 4 §2.4.13, printed p. 311, PDF p. 1100](../../../OpenXmlSpec.pdf#page=1100).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the number of grid columns in the parent table's table grid which shall be spanned by the current cell. This property allows cells to have the appearance of being merged, as they span vertical boundaries of other cells in the table. If this element is omitted, then the number of grid units spanned by this cell shall be assumed to be one. If the number of grid units specified by the val attribute exceeds the size of the table grid, then the table grid shall be augmented as needed to create the number of grid columns required.

**XML:** `w:gridSpan`.

**SDK candidates:** `Wordprocessing.GridSpan`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** tcPr (§2.7.5.8); tcPr (§2.4.66); tcPr (§2.7.5.9); tcPr (§2.4.67).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-14"></a>

## 2.4.14 — hidden (Hidden Table Row Marker)

Source: [Part 4 §2.4.14, printed p. 313, PDF p. 1102](../../../OpenXmlSpec.pdf#page=1102).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the glyph representing the end character of current table row shall not be displayed in the current document.

**XML:** `w:hidden`.

**SDK candidates:** `Wordprocessing.Hidden`, `Wordprocessing.StyleHidden`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** trPr (§2.7.5.10); trPr (§2.7.5.11); trPr (§2.4.78); trPr (§2.4.79).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-15"></a>

## 2.4.15 — hideMark (Ignore End Of Cell Marker In Row Height Calculation)

Source: [Part 4 §2.4.15, printed p. 314, PDF p. 1103](../../../OpenXmlSpec.pdf#page=1103).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether the end of cell glyph shall influence the height of the given table row in the table. If it is specified, then only printing characters in this cell shall be used to determine the row height. [Rationale: Typically, the height of a table row is determined by the height of all glyphs in all cells in that row, including the non-printing end of cell glyph characters. However, if these characters are not formatted, they are always created with the document default style properties. This means that the height of a table row cannot ever be reduced …

**XML:** `w:hideMark`.

**SDK candidates:** `Wordprocessing.HideMark`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** tcPr (§2.7.5.8); tcPr (§2.4.66); tcPr (§2.7.5.9); tcPr (§2.4.67).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-16"></a>

## 2.4.16 — hMerge (Horizontally Merged Cell)

Source: [Part 4 §2.4.16, printed p. 316, PDF p. 1105](../../../OpenXmlSpec.pdf#page=1105).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that this cell is part of a horizontally merged set of cells in a table. The val attribute on this element determines how this cell is defined with respect to the previous cell in the table (i.e. does this cell continue the horizontal merge or start a new merged group of cells).

**XML:** `w:hMerge`.

**SDK candidates:** `Wordprocessing.HorizontalMerge`.

**Schema type declarations:** `CT_HMerge`.

**Referenced schema/base types:** `ST_Merge`.

**Parent contexts:** tcPr (§2.7.5.8); tcPr (§2.4.66); tcPr (§2.7.5.9); tcPr (§2.4.67).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Merge` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-17"></a>

## 2.4.17 — insideH (Table Inside Horizontal Edges Border)

Source: [Part 4 §2.4.17, printed p. 317, PDF p. 1106](../../../OpenXmlSpec.pdf#page=1106).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which shall be displayed on all horizontal table cell borders which are not on an outmost edge of the parent table (all horizontal borders which are not the topmost or bottommost border). The appearance of this table cell border in the document shall be determined by the following settings:  The display of the border on interior edges is subject to the conflict resolution algorithm defined by the tcBorders element (§2.4.63) and the tblBorders element (§2.4.37;§2.4.38) If this element is omitted, then the inside horizontal borders of this table shall have the border specified by …

**XML:** `w:insideH`.

**SDK candidates:** `Wordprocessing.InsideHorizontalBorder`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** tblBorders (§2.4.37); tblBorders (§2.4.38).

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

<a id="s-2-4-18"></a>

## 2.4.18 — insideH (Table Cell Inside Horizontal Edges Border)

Source: [Part 4 §2.4.18, printed p. 324, PDF p. 1113](../../../OpenXmlSpec.pdf#page=1113).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which shall be displayed on all interior horizontal edges of the current group of table cells.

**XML:** `w:insideH`.

**SDK candidates:** `Wordprocessing.InsideHorizontalBorder`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** tcBorders (§2.4.63).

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

<a id="s-2-4-19"></a>

## 2.4.19 — insideV (Table Cell Inside Vertical Edges Border)

Source: [Part 4 §2.4.19, printed p. 330, PDF p. 1119](../../../OpenXmlSpec.pdf#page=1119).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which shall be displayed on all interior vertical edges of the current group of table cells.

**XML:** `w:insideV`.

**SDK candidates:** `Wordprocessing.InsideVerticalBorder`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** tcBorders (§2.4.63).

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

<a id="s-2-4-20"></a>

## 2.4.20 — insideV (Table Inside Vertical Edges Border)

Source: [Part 4 §2.4.20, printed p. 336, PDF p. 1125](../../../OpenXmlSpec.pdf#page=1125).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which shall be displayed on all vertical table cell borders which are not on an outmost edge of the parent table (all horizontal borders which are not the leftmost or rightmost border). The appearance of this table cell border in the document shall be determined by the following settings:  The display of the border on interior edges is subject to the conflict resolution algorithm defined by the tcBorders element (§2.4.63) and the tblBorders element (§2.4.37;§2.4.38) If this element is omitted, then the inside vertical borders of this table shall have the border specified by …

**XML:** `w:insideV`.

**SDK candidates:** `Wordprocessing.InsideVerticalBorder`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** tblBorders (§2.4.37); tblBorders (§2.4.38).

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

<a id="s-2-4-21"></a>

## 2.4.21 — jc (Table Alignment Exception)

Source: [Part 4 §2.4.21, printed p. 343, PDF p. 1132](../../../OpenXmlSpec.pdf#page=1132).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the alignment of the set of rows which are part of the current table properties exception list with respect to the text margins in the current section. When a table is placed in a WordprocessingML document that does not have the same width as the margins, this property is used to determine how the table is positioned with respect to those margins. The interpretation of property is reversed if the parent table is right to left using the bidiVisual element (§2.4.1). If this property is omitted on a table, then the justification shall be determined by the …

**XML:** `w:jc`.

**SDK candidates:** `Wordprocessing.Justification`, `Wordprocessing.TableJustification`.

**Schema type declarations:** `CT_Jc`.

**Referenced schema/base types:** `ST_Jc`.

**Parent contexts:** tblPrEx (§2.4.57); tblPrEx (§2.4.58).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Jc` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-22"></a>

## 2.4.22 — jc (Table Row Alignment)

Source: [Part 4 §2.4.22, printed p. 344, PDF p. 1133](../../../OpenXmlSpec.pdf#page=1133).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the alignment of a single row in the parent table with respect to the text margins in the current section. When a table is placed in a WordprocessingML document that does not have the same width as the margins, this property is used to determine how a specific row in that table is positioned with respect to those margins. The interpretation of property is reversed if the parent table is right to left using the bidiVisual element (§2.4.1). If this property is omitted on a table, then the justification shall be determined by the default set of …

**XML:** `w:jc`.

**SDK candidates:** `Wordprocessing.Justification`, `Wordprocessing.TableJustification`.

**Schema type declarations:** `CT_Jc`.

**Referenced schema/base types:** `ST_Jc`.

**Parent contexts:** trPr (§2.7.5.10); trPr (§2.7.5.11); trPr (§2.4.78); trPr (§2.4.79).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Jc` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-23"></a>

## 2.4.23 — jc (Table Alignment)

Source: [Part 4 §2.4.23, printed p. 345, PDF p. 1134](../../../OpenXmlSpec.pdf#page=1134).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the alignment of the current table with respect to the text margins in the current section. When a table is placed in a WordprocessingML document that does not have the same width as the margins, this property is used to determine how the table is positioned with respect to those margins. The interpretation of property is reversed if the parent table is right to left using the bidiVisual element (§2.4.1). If this property is omitted on a table, then the justification shall be determined by the associated table style. If this property is not specified in the …

**XML:** `w:jc`.

**SDK candidates:** `Wordprocessing.Justification`, `Wordprocessing.TableJustification`.

**Schema type declarations:** `CT_Jc`.

**Referenced schema/base types:** `ST_Jc`.

**Parent contexts:** tblPr (§2.7.5.3); tblPr (§2.7.5.4); tblPr (§2.4.55); tblPr (§2.4.56).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Jc` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-24"></a>

## 2.4.24 — left (Table Cell Left Border)

Source: [Part 4 §2.4.24, printed p. 347, PDF p. 1136](../../../OpenXmlSpec.pdf#page=1136).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which shall be displayed on the left side of the current table cell. The appearance of this table cell border in the document shall be determined by the following settings:  If the net tblCellSpacing element value (§2.4.41;§2.4.42;§2.4.43) applied to the cell is non-zero, then the cell border shall always be displayed  Otherwise, the display of the border is subject to the conflict resolution algorithm defined by the tcBorders element (§2.4.63) and the tblBorders element (§2.4.37;§2.4.38) If this element is omitted, then the left side of this table cell shall not have a cell …

**XML:** `w:left`.

**SDK candidates:** `Wordprocessing.LeftBorder`, `Wordprocessing.LeftMargin`, `Wordprocessing.TableCellLeftMargin`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** tcBorders (§2.4.63).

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

<a id="s-2-4-25"></a>

## 2.4.25 — left (Table Cell Left Margin Exception)

Source: [Part 4 §2.4.25, printed p. 353, PDF p. 1142](../../../OpenXmlSpec.pdf#page=1142).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the amount of space which shall be left between the left extent of the current cell contents and the left border of a specific individual table cell within a table. This setting shall override the table cell bottom margin definition specified by the left element contained within the table properties (§2.4.26). This value is specified in the units applied via its type attribute. Any width value of type pct or auto for this element shall be ignored. If omitted, then this table cell shall use the bottom cell margins defined in the left element contained within the …

**XML:** `w:left`.

**SDK candidates:** `Wordprocessing.LeftBorder`, `Wordprocessing.LeftMargin`, `Wordprocessing.TableCellLeftMargin`.

**Schema type declarations:** `CT_TblWidth`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_TblWidth`.

**Parent contexts:** tcMar (§2.4.65).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `w` | `ST_DecimalNumber` | not stated | — |
| `type` | `ST_TblWidth` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-26"></a>

## 2.4.26 — left (Table Cell Left Margin Default)

Source: [Part 4 §2.4.26, printed p. 355, PDF p. 1144](../../../OpenXmlSpec.pdf#page=1144).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the amount of space which shall be left between the left extent of the cell contents and the left border of all table cells within the parent table (or table row). This setting may be overridden by the table cell bottom margin definition specified by the left element contained within the table cell's properties (§2.4.26). This value is specified in the units applied via its type attribute. Any width value of type pct or auto for this element shall be ignored. If this element is omitted, then it shall inherit the table cell margin from the associated …

**XML:** `w:left`.

**SDK candidates:** `Wordprocessing.LeftBorder`, `Wordprocessing.LeftMargin`, `Wordprocessing.TableCellLeftMargin`.

**Schema type declarations:** `CT_TblWidth`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_TblWidth`.

**Parent contexts:** tblCellMar (§2.4.39); tblCellMar (§2.4.40).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `w` | `ST_DecimalNumber` | not stated | — |
| `type` | `ST_TblWidth` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-27"></a>

## 2.4.27 — left (Table Left Border)

Source: [Part 4 §2.4.27, printed p. 357, PDF p. 1146](../../../OpenXmlSpec.pdf#page=1146).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which shall be displayed at the left edge of the current table. The appearance of this table border in the document shall be determined by the following settings:  The display of the border is subject to the conflict resolution algorithm defined by the tcBorders element (§2.4.63) and the tblBorders element (§2.4.37;§2.4.38) If this element is omitted, then the left edge of this table shall have the border specified by the associated table style. If no left border is specified in the style hierarchy, then this table shall not have a left border.

**XML:** `w:left`.

**SDK candidates:** `Wordprocessing.LeftBorder`, `Wordprocessing.LeftMargin`, `Wordprocessing.TableCellLeftMargin`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** tblBorders (§2.4.37); tblBorders (§2.4.38).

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

<a id="s-2-4-28"></a>

## 2.4.28 — noWrap (Don't Wrap Cell Content)

Source: [Part 4 §2.4.28, printed p. 363, PDF p. 1152](../../../OpenXmlSpec.pdf#page=1152).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies how this table cell shall be laid out when the parent table is displayed in a document. This setting only affects the behavior of the cell when the tblLayout for this row (§2.4.49; §2.4.50) is set to use the auto algorithm. This setting shall be interpreted in the context of the tcW element (§2.4.68) as follows:  If the table cell width has a type attribute value of fixed, then this element specifies that that this table cell shall never be smaller than that fixed value when other cells on the line are not at their absolute …

**XML:** `w:noWrap`.

**SDK candidates:** `Wordprocessing.NoWrap`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** tcPr (§2.7.5.8); tcPr (§2.4.66); tcPr (§2.7.5.9); tcPr (§2.4.67).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-29"></a>

## 2.4.29 — right (Table Cell Right Margin Default)

Source: [Part 4 §2.4.29, printed p. 365, PDF p. 1154](../../../OpenXmlSpec.pdf#page=1154).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the amount of space which shall be present between the right extent of the cell contents and the right border of all table cells within the parent table (or table row). This setting may be overridden by the table cell bottom margin definition specified by the right element contained within the table cell's properties (§2.4.31). This value is specified in the units applied via its type attribute. Any width value of type pct or auto for this element shall be ignored. If this element is omitted, then it shall inherit the table cell margin from the associated …

**XML:** `w:right`.

**SDK candidates:** `Wordprocessing.RightBorder`, `Wordprocessing.RightMargin`, `Wordprocessing.TableCellRightMargin`.

**Schema type declarations:** `CT_TblWidth`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_TblWidth`.

**Parent contexts:** tblCellMar (§2.4.39); tblCellMar (§2.4.40).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `w` | `ST_DecimalNumber` | not stated | — |
| `type` | `ST_TblWidth` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-30"></a>

## 2.4.30 — right (Table Cell Right Border)

Source: [Part 4 §2.4.30, printed p. 366, PDF p. 1155](../../../OpenXmlSpec.pdf#page=1155).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which shall be displayed on the right side of the current table cell. The appearance of this table cell border in the document shall be determined by the following settings:  If the net tblCellSpacing element value (§2.4.41;§2.4.42;§2.4.43) applied to the cell is non-zero, then the cell border shall always be displayed  Otherwise, the display of the border is subject to the conflict resolution algorithm defined by the tcBorders element (§2.4.63) and the tblBorders element (§2.4.37;§2.4.38) If this element is omitted, then the right side of this table cell shall not have a cell …

**XML:** `w:right`.

**SDK candidates:** `Wordprocessing.RightBorder`, `Wordprocessing.RightMargin`, `Wordprocessing.TableCellRightMargin`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** tcBorders (§2.4.63).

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

<a id="s-2-4-31"></a>

## 2.4.31 — right (Table Cell Right Margin Exception)

Source: [Part 4 §2.4.31, printed p. 373, PDF p. 1162](../../../OpenXmlSpec.pdf#page=1162).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the amount of space which shall be present between the right extent of the current cell's text contents and the right border of a specific individual table cell within a table. This setting shall override the table cell bottom margin definition specified by the right element contained within the table properties (§2.4.29). This value is specified in the units applied via its type attribute. Any width value of type pct or auto for this element shall be ignored. If omitted, then this table cell shall use the bottom cell margins defined in the right element contained within …

**XML:** `w:right`.

**SDK candidates:** `Wordprocessing.RightBorder`, `Wordprocessing.RightMargin`, `Wordprocessing.TableCellRightMargin`.

**Schema type declarations:** `CT_TblWidth`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_TblWidth`.

**Parent contexts:** tcMar (§2.4.65).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `w` | `ST_DecimalNumber` | not stated | — |
| `type` | `ST_TblWidth` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-32"></a>

## 2.4.32 — right (Table Right Border)

Source: [Part 4 §2.4.32, printed p. 375, PDF p. 1164](../../../OpenXmlSpec.pdf#page=1164).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which shall be displayed at the right edge of the current table. The appearance of this table border in the document shall be determined by the following settings:  The display of the border is subject to the conflict resolution algorithm defined by the tcBorders element (§2.4.63) and the tblBorders element (§2.4.37;§2.4.38) If this element is omitted, then the right edge of this table shall have the border specified by the associated table style. If no right border is specified in the style hierarchy, then this table shall not have a right border.

**XML:** `w:right`.

**SDK candidates:** `Wordprocessing.RightBorder`, `Wordprocessing.RightMargin`, `Wordprocessing.TableCellRightMargin`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** tblBorders (§2.4.37); tblBorders (§2.4.38).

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

<a id="s-2-4-33"></a>

## 2.4.33 — shd (Table Cell Shading)

Source: [Part 4 §2.4.33, printed p. 381, PDF p. 1170](../../../OpenXmlSpec.pdf#page=1170).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the shading which shall be applied to the extents of the current table cell. Similarly to paragraph shading, this shading shall be applied to the contents of the cell up to the cell borders, regardless of the presence of text. This shading consists of three components:  Background Color  (optional) Pattern  (optional) Pattern Color The resulting shading is applied by setting the background color behind the paragraph, then applying the pattern color using the mask supplied by the pattern over that background. If this element is omitted, then the cell shading shall be determined by …

**XML:** `w:shd`.

**SDK candidates:** `Wordprocessing.Shading`.

**Schema type declarations:** `CT_Shd`.

**Referenced schema/base types:** `ST_HexColor`, `ST_Shd`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** tcPr (§2.7.5.8); tcPr (§2.4.66); tcPr (§2.7.5.9); tcPr (§2.4.67).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Shd` | required | — |
| `color` | `ST_HexColor` | optional | — |
| `themeColor` | `ST_ThemeColor` | optional | — |
| `themeTint` | `ST_UcharHexNumber` | optional | — |
| `themeShade` | `ST_UcharHexNumber` | optional | — |
| `fill` | `ST_HexColor` | optional | — |
| `themeFill` | `ST_ThemeColor` | optional | — |
| `themeFillTint` | `ST_UcharHexNumber` | optional | — |
| `themeFillShade` | `ST_UcharHexNumber` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-34"></a>

## 2.4.34 — shd (Table Shading Exception)

Source: [Part 4 §2.4.34, printed p. 389, PDF p. 1178](../../../OpenXmlSpec.pdf#page=1178).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the shading which shall be applied to all cells in the current row as part of a set of table- level property exceptions. Similarly to paragraph shading, this shading shall be applied to the contents of the tab up to the table borders, regardless of the presence of text - unlike cell shading, table shading shall include any cell padding. This property shall be superseded by any cell-level shading on any cell in this row (§2.4.33). This shading consists of three components:  Background Color  (optional) Pattern  (optional) Pattern Color The resulting shading is applied …

**XML:** `w:shd`.

**SDK candidates:** `Wordprocessing.Shading`.

**Schema type declarations:** `CT_Shd`.

**Referenced schema/base types:** `ST_HexColor`, `ST_Shd`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** tblPrEx (§2.4.57); tblPrEx (§2.4.58).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Shd` | required | — |
| `color` | `ST_HexColor` | optional | — |
| `themeColor` | `ST_ThemeColor` | optional | — |
| `themeTint` | `ST_UcharHexNumber` | optional | — |
| `themeShade` | `ST_UcharHexNumber` | optional | — |
| `fill` | `ST_HexColor` | optional | — |
| `themeFill` | `ST_ThemeColor` | optional | — |
| `themeFillTint` | `ST_UcharHexNumber` | optional | — |
| `themeFillShade` | `ST_UcharHexNumber` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-35"></a>

## 2.4.35 — shd (Table Shading)

Source: [Part 4 §2.4.35, printed p. 396, PDF p. 1185](../../../OpenXmlSpec.pdf#page=1185).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the shading which shall be applied to the extents the current table. Similarly to paragraph shading, this shading shall be applied to the contents of the tab up to the table borders, regardless of the presence of text - unlike cell shading, table shading shall include any cell padding. This property shall be superseded by any cell-level shading via any table-level property exceptions (§2.4.34); or on any cell in this row (§2.4.33). This shading consists of three components:  Background Color  (optional) Pattern  (optional) Pattern Color The resulting shading is applied by setting the background …

**XML:** `w:shd`.

**SDK candidates:** `Wordprocessing.Shading`.

**Schema type declarations:** `CT_Shd`.

**Referenced schema/base types:** `ST_HexColor`, `ST_Shd`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** tblPr (§2.7.5.3); tblPr (§2.7.5.4); tblPr (§2.4.55); tblPr (§2.4.56).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Shd` | required | — |
| `color` | `ST_HexColor` | optional | — |
| `themeColor` | `ST_ThemeColor` | optional | — |
| `themeTint` | `ST_UcharHexNumber` | optional | — |
| `themeShade` | `ST_UcharHexNumber` | optional | — |
| `fill` | `ST_HexColor` | optional | — |
| `themeFill` | `ST_ThemeColor` | optional | — |
| `themeFillTint` | `ST_UcharHexNumber` | optional | — |
| `themeFillShade` | `ST_UcharHexNumber` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-36"></a>

## 2.4.36 — tbl (Table)

Source: [Part 4 §2.4.36, printed p. 404, PDF p. 1193](../../../OpenXmlSpec.pdf#page=1193).

**Kind:** element. **Project status:** Explicitly rejected in the current layout path (code inspection only).

This element specifies the contents of a table present in the document. A table is a set of paragraphs (and other block-level content) arranged in rows and columns. Tables in WordprocessingML are defined via the tbl element, which is analogous to the HTML table tag.

**XML:** `w:tbl`.

**SDK candidates:** `Wordprocessing.Table`.

**Schema type declarations:** `CT_Tbl`.

**Referenced schema/base types:** `CT_TblGrid`, `CT_TblPr`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.6); docPartBody (§2.12.6); endnote (§2.11.2); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); sdtContent (§2.5.2.32); tc (§2.4.62); txbxContent (§2.17.1.1).

**Child element references:** `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.4); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `sdt` (§2.5.2.31); `tblGrid` (§2.4.44); `tblPr` (§2.4.55); `tr` (§2.4.75).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-37"></a>

## 2.4.37 — tblBorders (Table Borders Exceptions)

Source: [Part 4 §2.4.37, printed p. 406, PDF p. 1195](../../../OpenXmlSpec.pdf#page=1195).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of borders for the edges of the parent table row via a set of table-level property exceptions, using the six border types defined by its child elements. If the cell spacing for any row is non-zero as specified using the tblCellSpacing element (§2.4.41; §2.4.42; §2.4.43), then there is no border conflict and the table-level exception border shall be displayed. If the cell spacing is zero, then there is a conflict

**XML:** `w:tblBorders`.

**SDK candidates:** `Wordprocessing.TableBorders`.

**Schema type declarations:** `CT_TblBorders`.

**Referenced schema/base types:** `CT_Border`.

**Parent contexts:** tblPrEx (§2.4.57); tblPrEx (§2.4.58).

**Child element references:** `bottom` (§2.4.4); `insideH` (§2.4.17); `insideV` (§2.4.20); `left` (§2.4.27); `right` (§2.4.32); `top` (§2.4.71).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-38"></a>

## 2.4.38 — tblBorders (Table Borders)

Source: [Part 4 §2.4.38, printed p. 408, PDF p. 1197](../../../OpenXmlSpec.pdf#page=1197).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of borders for the edges of the current table, using the six border types defined by its child elements. If the cell spacing for any row is non-zero as specified using the tblCellSpacing element (§2.4.41; §2.4.42; §2.4.43), then there is no border conflict and the table border (or table-level exception border, if one is specified) shall be displayed. If the cell spacing is zero, then there is a conflict

**XML:** `w:tblBorders`.

**SDK candidates:** `Wordprocessing.TableBorders`.

**Schema type declarations:** `CT_TblBorders`.

**Referenced schema/base types:** `CT_Border`.

**Parent contexts:** tblPr (§2.7.5.3); tblPr (§2.7.5.4); tblPr (§2.4.55); tblPr (§2.4.56).

**Child element references:** `bottom` (§2.4.4); `insideH` (§2.4.17); `insideV` (§2.4.20); `left` (§2.4.27); `right` (§2.4.32); `top` (§2.4.71).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-39"></a>

## 2.4.39 — tblCellMar (Table Cell Margin Defaults)

Source: [Part 4 §2.4.39, printed p. 410, PDF p. 1199](../../../OpenXmlSpec.pdf#page=1199).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the default cell margin settings for all cells in the current table. These setting may be overridden by the table cell margin definition specified by the tcMar element contained within the table cell's properties (§2.4.65) or by a set of table-level property exceptions (§2.4.40). If this element is omitted, then it shall inherit the table cell margins from the associated table style. If table margins are never specified in the style hierarchy, then each margin shall use its default margin size (see child element definitions).

**XML:** `w:tblCellMar`.

**SDK candidates:** `Wordprocessing.TableCellMarginDefault`.

**Schema type declarations:** `CT_TblCellMar`.

**Referenced schema/base types:** `CT_TblWidth`.

**Parent contexts:** tblPr (§2.7.5.3); tblPr (§2.7.5.4); tblPr (§2.4.55); tblPr (§2.4.56).

**Child element references:** `bottom` (§2.4.5); `left` (§2.4.26); `right` (§2.4.29); `top` (§2.4.72).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-40"></a>

## 2.4.40 — tblCellMar (Table Cell Margin Exceptions)

Source: [Part 4 §2.4.40, printed p. 411, PDF p. 1200](../../../OpenXmlSpec.pdf#page=1200).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a set of cell margins for all cells in the parent table row via a set of table-level property exceptions. These settings may be overridden by the table cell margin definition specified by the tcMar element contained within the table cell's properties (§2.4.40). If this element is omitted, then it shall inherit the table cell margins from the table-level cell margins (§2.4.39).

**XML:** `w:tblCellMar`.

**SDK candidates:** `Wordprocessing.TableCellMarginDefault`.

**Schema type declarations:** `CT_TblCellMar`.

**Referenced schema/base types:** `CT_TblWidth`.

**Parent contexts:** tblPrEx (§2.4.57); tblPrEx (§2.4.58).

**Child element references:** `bottom` (§2.4.5); `left` (§2.4.26); `right` (§2.4.29); `top` (§2.4.72).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-41"></a>

## 2.4.41 — tblCellSpacing (Table Cell Spacing Exception)

Source: [Part 4 §2.4.41, printed p. 413, PDF p. 1202](../../../OpenXmlSpec.pdf#page=1202).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a table cell spacing exception for all cells in the parent table row as part of a set of table- level property exceptions. If specified, this element specifies the minimum amount of space which shall be left between all cells in the parent row after including the width of the table borders in the calculation. This setting shall be superseded by the row cell spacing value (§2.4.42). It is important to note that table-level cell spacing shall be added outside of the text margins, which shall be aligned with the innermost starting edge of the text extents …

**XML:** `w:tblCellSpacing`.

**SDK candidates:** `Wordprocessing.TableCellSpacing`.

**Schema type declarations:** `CT_TblWidth`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_TblWidth`.

**Parent contexts:** tblPrEx (§2.4.57); tblPrEx (§2.4.58).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `w` | `ST_DecimalNumber` | not stated | — |
| `type` | `ST_TblWidth` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-42"></a>

## 2.4.42 — tblCellSpacing (Table Row Cell Spacing)

Source: [Part 4 §2.4.42, printed p. 415, PDF p. 1204](../../../OpenXmlSpec.pdf#page=1204).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the default table cell spacing (the spacing between adjacent cells and the edges of the table) for all cells in the parent row. If specified, this element specifies the minimum amount of space which shall be left between all cells in the table including the width of the table borders in the calculation. It is important to note that row-level cell spacing shall be added inside of the text margins, which shall be aligned with the innermost starting edge of the text extents in a cell without row-level indentation or cell spacing. Row- level cell spacing shall …

**XML:** `w:tblCellSpacing`.

**SDK candidates:** `Wordprocessing.TableCellSpacing`.

**Schema type declarations:** `CT_TblWidth`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_TblWidth`.

**Parent contexts:** trPr (§2.7.5.10); trPr (§2.7.5.11); trPr (§2.4.78); trPr (§2.4.79).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `w` | `ST_DecimalNumber` | not stated | — |
| `type` | `ST_TblWidth` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-43"></a>

## 2.4.43 — tblCellSpacing (Table Cell Spacing Default)

Source: [Part 4 §2.4.43, printed p. 417, PDF p. 1206](../../../OpenXmlSpec.pdf#page=1206).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the default table cell spacing (the spacing between adjacent cells and the edges of the table) for all cells in the parent table. If specified, this element specifies the minimum amount of space which shall be left between all cells in the table including the width of the table borders in the calculation. This setting shall be superseded by a table-level exception (§2.4.41) or the row cell spacing value (§2.4.42) in that order. It is important to note that table-level cell spacing shall be added outside of the text margins, which shall be aligned with the innermost …

**XML:** `w:tblCellSpacing`.

**SDK candidates:** `Wordprocessing.TableCellSpacing`.

**Schema type declarations:** `CT_TblWidth`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_TblWidth`.

**Parent contexts:** tblPr (§2.7.5.3); tblPr (§2.7.5.4); tblPr (§2.4.55); tblPr (§2.4.56).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `w` | `ST_DecimalNumber` | not stated | — |
| `type` | `ST_TblWidth` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-44"></a>

## 2.4.44 — tblGrid (Table Grid)

Source: [Part 4 §2.4.44, printed p. 419, PDF p. 1208](../../../OpenXmlSpec.pdf#page=1208).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the table grid for the current table. The table grid is a definition of the set of grid columns which define all of the shared vertical edges of the table, as well as default widths for each of these grid columns. These grid column widths are then used to determine the size of the table based on the table layout algorithm used (§2.4.49;§2.4.50). If the table grid is omitted, then a new grid shall be constructed from the actual contents of the table assuming that all grid columns have a width of 0.

**XML:** `w:tblGrid`.

**SDK candidates:** `Wordprocessing.PreviousTableGrid`, `Wordprocessing.TableGrid`.

**Schema type declarations:** `CT_TblGrid`.

**Referenced schema/base types:** `CT_TblGridBase`, `CT_TblGridChange`.

**Parent contexts:** tbl (§2.4.36).

**Child element references:** `gridCol` (§2.4.12); `tblGridChange` (§2.13.5.35).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-45"></a>

## 2.4.45 — tblGrid (Previous Table Grid)

Source: [Part 4 §2.4.45, printed p. 420, PDF p. 1209](../../../OpenXmlSpec.pdf#page=1209).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a previous table grid state, the modifications to which shall be attributed to a revision by a particular author and at a particular time. This element contains the table grid settings which were previously in place before a specific set of revisions by one author. The table grid is a definition of the set of grid columns which define all of the shared vertical edges of the table, as well as default widths for each of these grid columns. These grid column widths are then used to determine the size of the table based on the table …

**XML:** `w:tblGrid`.

**SDK candidates:** `Wordprocessing.PreviousTableGrid`, `Wordprocessing.TableGrid`.

**Schema type declarations:** `CT_TblGridBase`.

**Referenced schema/base types:** `CT_TblGridCol`.

**Parent contexts:** tblGridChange (§2.13.5.35).

**Child element references:** `gridCol` (§2.4.12).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-46"></a>

## 2.4.46 — tblHeader (Repeat Table Row on Every New Page)

Source: [Part 4 §2.4.46, printed p. 421, PDF p. 1210](../../../OpenXmlSpec.pdf#page=1210).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the current table row shall be repeated at the top of each new page on which part of this table is displayed. This gives this table row the behavior of a 'header' row on each of these pages. If this element is omitted, then the table shall inherit the table cell spacing from the associated table style. If table cell spacing is never specified in the style hierarchy, then this table row shall not be repeated on each new page on which the table is displayed. As well, if this row is not contiguously connected with …

**XML:** `w:tblHeader`.

**SDK candidates:** `Wordprocessing.TableHeader`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** trPr (§2.7.5.10); trPr (§2.7.5.11); trPr (§2.4.78); trPr (§2.4.79).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-47"></a>

## 2.4.47 — tblInd (Table Indent from Leading Margin Exception)

Source: [Part 4 §2.4.47, printed p. 423, PDF p. 1212](../../../OpenXmlSpec.pdf#page=1212).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the indentation which shall be added before the leading edge of the set of parent table rows which have this set of table-level property exceptions applied. This indentation should shift the table into the text margin by the specified amount in the document (the left edge in a left-to-right table, and the right edge in a right-to-left table). This value is specified in the units applied via its type attribute. Any width value of type pct or auto for this element shall be ignored. If this element is omitted, then the table shall inherit the table indentation …

**XML:** `w:tblInd`.

**SDK candidates:** `Wordprocessing.TableIndentation`.

**Schema type declarations:** `CT_TblWidth`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_TblWidth`.

**Parent contexts:** tblPrEx (§2.4.57); tblPrEx (§2.4.58).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `w` | `ST_DecimalNumber` | not stated | — |
| `type` | `ST_TblWidth` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-48"></a>

## 2.4.48 — tblInd (Table Indent from Leading Margin)

Source: [Part 4 §2.4.48, printed p. 425, PDF p. 1214](../../../OpenXmlSpec.pdf#page=1214).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the indentation which shall be added before the leading edge of the current table in the document (the left edge in a left-to-right table, and the right edge in a right-to-left table). This indentation should shift the table into the text margin by the specified amount. This value is specified in the units applied via its type attribute. Any width value of type pct or auto for this element shall be ignored. If this element is omitted, then the table shall inherit the table indentation from the associated table style. If table indentation is never specified in …

**XML:** `w:tblInd`.

**SDK candidates:** `Wordprocessing.TableIndentation`.

**Schema type declarations:** `CT_TblWidth`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_TblWidth`.

**Parent contexts:** tblPr (§2.7.5.3); tblPr (§2.7.5.4); tblPr (§2.4.55); tblPr (§2.4.56).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `w` | `ST_DecimalNumber` | not stated | — |
| `type` | `ST_TblWidth` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-49"></a>

## 2.4.49 — tblLayout (Table Layout)

Source: [Part 4 §2.4.49, printed p. 426, PDF p. 1215](../../../OpenXmlSpec.pdf#page=1215).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the algorithm which shall be used to lay out the contents of this table within the document. When a table is displayed in a document, it can either be displayed using a fixed width or autofit layout algorithm (each discussed in the simple type referenced by the val attribute). If this element is omitted, then the value of this element shall be assumed to be auto.

**XML:** `w:tblLayout`.

**SDK candidates:** `Wordprocessing.TableLayout`.

**Schema type declarations:** `CT_TblLayoutType`.

**Referenced schema/base types:** `ST_TblLayoutType`.

**Parent contexts:** tblPr (§2.7.5.3); tblPr (§2.7.5.4); tblPr (§2.4.55); tblPr (§2.4.56).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `type` | `ST_TblLayoutType` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-50"></a>

## 2.4.50 — tblLayout (Table Layout Exception)

Source: [Part 4 §2.4.50, printed p. 427, PDF p. 1216](../../../OpenXmlSpec.pdf#page=1216).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the algorithm which shall be used to lay out the contents of all rows with this table within the table which have the set of table-level property exceptions specified by the parent element. When a table is displayed in a document, it can either be displayed using a fixed width or autofit layout algorithm (each discussed in the simple type referenced by the val attribute). If this element is omitted, then the value of this element shall be assumed to be auto.

**XML:** `w:tblLayout`.

**SDK candidates:** `Wordprocessing.TableLayout`.

**Schema type declarations:** `CT_TblLayoutType`.

**Referenced schema/base types:** `ST_TblLayoutType`.

**Parent contexts:** tblPrEx (§2.4.57); tblPrEx (§2.4.58).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `type` | `ST_TblLayoutType` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-51"></a>

## 2.4.51 — tblLook (Table Style Conditional Formatting Settings)

Source: [Part 4 §2.4.51, printed p. 428, PDF p. 1217](../../../OpenXmlSpec.pdf#page=1217).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the components of the conditional formatting of the referenced table style (if one exists) which shall be applied to the current table. A table style can specify up to six different optional conditional formats

**XML:** `w:tblLook`.

**SDK candidates:** `Wordprocessing.TableLook`.

**Schema type declarations:** `CT_ShortHexNumber`.

**Referenced schema/base types:** `ST_ShortHexNumber`.

**Parent contexts:** tblPr (§2.7.5.3); tblPr (§2.7.5.4); tblPr (§2.4.55); tblPr (§2.4.56).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_ShortHexNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-52"></a>

## 2.4.52 — tblLook (Table Style Conditional Formatting Settings Exception)

Source: [Part 4 §2.4.52, printed p. 430, PDF p. 1219](../../../OpenXmlSpec.pdf#page=1219).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the components of the conditional formatting of the referenced table style (if one exists) which shall be applied to the set of table rows with the current table-level property exceptions. A table style can specify up to six different optional conditional formats

**XML:** `w:tblLook`.

**SDK candidates:** `Wordprocessing.TableLook`.

**Schema type declarations:** `CT_ShortHexNumber`.

**Referenced schema/base types:** `ST_ShortHexNumber`.

**Parent contexts:** tblPrEx (§2.4.57); tblPrEx (§2.4.58).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_ShortHexNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-53"></a>

## 2.4.53 — tblOverlap (Floating Table Allows Other Tables to Overlap)

Source: [Part 4 §2.4.53, printed p. 431, PDF p. 1220](../../../OpenXmlSpec.pdf#page=1220).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether the current table shall allow other floating tables to overlap its extents when the tables are displayed in a document. If specified, then no adjustment shall be made to prevent tables whose properties would normally cause them to overlap from overlapping when displayed. If turned off, then the tables shall be adjusted as needed to prevent them from overlapping when displayed by adjusting the floating table properties as needed. If this element is omitted on a given table, then this table shall allow other tables to overlap when displayed. If the parent table is not floating …

**XML:** `w:tblOverlap`.

**SDK candidates:** `Wordprocessing.TableOverlap`.

**Schema type declarations:** `CT_TblOverlap`.

**Referenced schema/base types:** `ST_TblOverlap`.

**Parent contexts:** tblPr (§2.7.5.3); tblPr (§2.7.5.4); tblPr (§2.4.55); tblPr (§2.4.56).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TblOverlap` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-54"></a>

## 2.4.54 — tblpPr (Floating Table Positioning)

Source: [Part 4 §2.4.54, printed p. 433, PDF p. 1222](../../../OpenXmlSpec.pdf#page=1222).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies information about the current table with regard to floating tables. Floating tables are tables in a document which are not part of the main text flow in the document, and are instead absolutely positioned with a specific size and position relative to non-frame content in the current document. The first piece of information specified by the tblpPr element is that the current table is actually a floating table. This information is specified simply by the presence of the tblpPr element in table's properties. If the tblpPr element is omitted, the table shall not floating in the document. …

**XML:** `w:tblpPr`.

**SDK candidates:** `Wordprocessing.TablePositionProperties`.

**Schema type declarations:** `CT_TblPPr`.

**Referenced schema/base types:** `ST_HAnchor`, `ST_SignedTwipsMeasure`, `ST_TwipsMeasure`, `ST_VAnchor`, `ST_XAlign`, `ST_YAlign`.

**Parent contexts:** tblPr (§2.7.5.3); tblPr (§2.7.5.4); tblPr (§2.4.55); tblPr (§2.4.56).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `leftFromText` | `ST_TwipsMeasure` | not stated | — |
| `rightFromText` | `ST_TwipsMeasure` | not stated | — |
| `topFromText` | `ST_TwipsMeasure` | not stated | — |
| `bottomFromText` | `ST_TwipsMeasure` | not stated | — |
| `vertAnchor` | `ST_VAnchor` | not stated | — |
| `horzAnchor` | `ST_HAnchor` | not stated | — |
| `tblpXSpec` | `ST_XAlign` | not stated | — |
| `tblpX` | `ST_SignedTwipsMeasure` | not stated | — |
| `tblpYSpec` | `ST_YAlign` | not stated | — |
| `tblpY` | `ST_SignedTwipsMeasure` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-55"></a>

## 2.4.55 — tblPr (Table Properties)

Source: [Part 4 §2.4.55, printed p. 440, PDF p. 1229](../../../OpenXmlSpec.pdf#page=1229).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of table-wide properties applied to the current table. These properties affect the appearance of all rows and cells within the parent table, but may be overridden by individual table-level exception, row, and cell level properties as defined by each property.

**XML:** `w:tblPr`.

**SDK candidates:** `Wordprocessing.PreviousTableProperties`, `Wordprocessing.StyleTableProperties`, `Wordprocessing.TableProperties`, `Wordprocessing.TableStyleConditionalFormattingTableProperties`.

**Schema type declarations:** `CT_TblPr`.

**Referenced schema/base types:** `CT_TblPrBase`, `CT_TblPrChange`.

**Parent contexts:** tbl (§2.4.36).

**Child element references:** `bidiVisual` (§2.4.1); `jc` (§2.4.23); `shd` (§2.4.35); `tblBorders` (§2.4.38); `tblCellMar` (§2.4.39); `tblCellSpacing` (§2.4.43); `tblInd` (§2.4.48); `tblLayout` (§2.4.49); `tblLook` (§2.4.51); `tblOverlap` (§2.4.53); `tblpPr` (§2.4.54); `tblPrChange` (§2.13.5.36); `tblStyle` (§2.4.59); `tblStyleColBandSize` (§2.7.5.5); `tblStyleRowBandSize` (§2.7.5.7); `tblW` (§2.4.61).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-56"></a>

## 2.4.56 — tblPr (Previous Table Properties)

Source: [Part 4 §2.4.56, printed p. 441, PDF p. 1230](../../../OpenXmlSpec.pdf#page=1230).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a previous set of table properties, the modifications to which shall be attributed to a revision by a particular author and at a particular time. This element contains the table property settings which were previously in place before a specific set of revisions by one author. These properties affect the appearance of all rows and cells within the parent table, but may be overridden by individual table-level exception, row, and cell level properties, as defined by each property.

**XML:** `w:tblPr`.

**SDK candidates:** `Wordprocessing.PreviousTableProperties`, `Wordprocessing.StyleTableProperties`, `Wordprocessing.TableProperties`, `Wordprocessing.TableStyleConditionalFormattingTableProperties`.

**Schema type declarations:** `CT_TblPrBase`.

**Referenced schema/base types:** `CT_DecimalNumber`, `CT_Jc`, `CT_OnOff`, `CT_Shd`, `CT_ShortHexNumber`, `CT_String`, `CT_TblBorders`, `CT_TblCellMar`, `CT_TblLayoutType`, `CT_TblOverlap`, `CT_TblPPr`, `CT_TblWidth`.

**Parent contexts:** tblPrChange (§2.13.5.36).

**Child element references:** `bidiVisual` (§2.4.1); `jc` (§2.4.23); `shd` (§2.4.35); `tblBorders` (§2.4.38); `tblCellMar` (§2.4.39); `tblCellSpacing` (§2.4.43); `tblInd` (§2.4.48); `tblLayout` (§2.4.49); `tblLook` (§2.4.51); `tblOverlap` (§2.4.53); `tblpPr` (§2.4.54); `tblStyle` (§2.4.59); `tblStyleColBandSize` (§2.7.5.5); `tblStyleRowBandSize` (§2.7.5.7); `tblW` (§2.4.61).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-57"></a>

## 2.4.57 — tblPrEx (Table-Level Property Exceptions)

Source: [Part 4 §2.4.57, printed p. 443, PDF p. 1232](../../../OpenXmlSpec.pdf#page=1232).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a set of table properties which shall be applied to the contents of this row in place of the table properties specified in the tblPr element.

**XML:** `w:tblPrEx`.

**SDK candidates:** `Wordprocessing.PreviousTablePropertyExceptions`, `Wordprocessing.TablePropertyExceptions`.

**Schema type declarations:** `CT_TblPrEx`.

**Referenced schema/base types:** `CT_TblPrExBase`, `CT_TblPrExChange`.

**Parent contexts:** tr (§2.4.75).

**Child element references:** `jc` (§2.4.21); `shd` (§2.4.34); `tblBorders` (§2.4.37); `tblCellMar` (§2.4.40); `tblCellSpacing` (§2.4.41); `tblInd` (§2.4.47); `tblLayout` (§2.4.50); `tblLook` (§2.4.52); `tblPrExChange` (§2.13.5.37); `tblW` (§2.4.60).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-58"></a>

## 2.4.58 — tblPrEx (Previous Table-Level Property Exceptions)

Source: [Part 4 §2.4.58, printed p. 445, PDF p. 1234](../../../OpenXmlSpec.pdf#page=1234).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a previous set of table-level property exceptions, the modifications to which shall be attributed to a revision by a particular author and at a particular time. This element contains the table-level property exceptions which were previously in place before a specific set of revisions by one author.

**XML:** `w:tblPrEx`.

**SDK candidates:** `Wordprocessing.PreviousTablePropertyExceptions`, `Wordprocessing.TablePropertyExceptions`.

**Schema type declarations:** `CT_TblPrExBase`.

**Referenced schema/base types:** `CT_Jc`, `CT_Shd`, `CT_ShortHexNumber`, `CT_TblBorders`, `CT_TblCellMar`, `CT_TblLayoutType`, `CT_TblWidth`.

**Parent contexts:** tblPrExChange (§2.13.5.37).

**Child element references:** `jc` (§2.4.21); `shd` (§2.4.34); `tblBorders` (§2.4.37); `tblCellMar` (§2.4.40); `tblCellSpacing` (§2.4.41); `tblInd` (§2.4.47); `tblLayout` (§2.4.50); `tblLook` (§2.4.52); `tblW` (§2.4.60).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-59"></a>

## 2.4.59 — tblStyle (Referenced Table Style)

Source: [Part 4 §2.4.59, printed p. 448, PDF p. 1237](../../../OpenXmlSpec.pdf#page=1237).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the style ID of the table style which shall be used to format the contents of this table. This formatting is applied at the following location in the style hierarchy:  Document defaults  Table styles (this element)  Numbering styles  Paragraph styles  Character styles  Direct Formatting This means that all properties specified in the style element (§2.7.3.17) with a styleId which corresponds to the value in this element's val attribute are applied to the table at the appropriate level in the hierarchy. If this element is omitted, or it references a style which …

**XML:** `w:tblStyle`.

**SDK candidates:** `Wordprocessing.TableStyle`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** tblPr (§2.7.5.3); tblPr (§2.7.5.4); tblPr (§2.4.55); tblPr (§2.4.56).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-60"></a>

## 2.4.60 — tblW (Preferred Table Width Exception)

Source: [Part 4 §2.4.60, printed p. 450, PDF p. 1239](../../../OpenXmlSpec.pdf#page=1239).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the preferred width for the parent table row via a set of table-level property exceptions. This preferred width is used as part of the table layout algorithm specified by the tblLayout element (§2.4.49n; §2.4.50) - full description of the algorithm in the ST_TblLayout simple type (§2.18.94). All widths in a table are considered preferred because:  The table must satisfy the shared columns as specified by the tblGrid element (§2.4.44)  Two or more widths may have conflicting values for the width of the same grid column  The table layout algorithm (§2.18.94) may require a preference …

**XML:** `w:tblW`.

**SDK candidates:** `Wordprocessing.TableWidth`.

**Schema type declarations:** `CT_TblWidth`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_TblWidth`.

**Parent contexts:** tblPrEx (§2.4.57); tblPrEx (§2.4.58).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `w` | `ST_DecimalNumber` | not stated | — |
| `type` | `ST_TblWidth` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-61"></a>

## 2.4.61 — tblW (Preferred Table Width)

Source: [Part 4 §2.4.61, printed p. 452, PDF p. 1241](../../../OpenXmlSpec.pdf#page=1241).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the preferred width for this table. This preferred width is used as part of the table layout algorithm specified by the tblLayout element (§2.4.49; §2.4.50) - full description of the algorithm in the ST_TblLayout simple type (§2.18.94). All widths in a table are considered preferred because:  The table must satisfy the shared columns as specified by the tblGrid element (§2.4.44)  Two or more widths may have conflicting values for the width of the same grid column  The table layout algorithm (§2.18.94) may require a preference to be overridden This value is specified in the …

**XML:** `w:tblW`.

**SDK candidates:** `Wordprocessing.TableWidth`.

**Schema type declarations:** `CT_TblWidth`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_TblWidth`.

**Parent contexts:** tblPr (§2.7.5.3); tblPr (§2.7.5.4); tblPr (§2.4.55); tblPr (§2.4.56).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `w` | `ST_DecimalNumber` | not stated | — |
| `type` | `ST_TblWidth` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-62"></a>

## 2.4.62 — tc (Table Cell)

Source: [Part 4 §2.4.62, printed p. 454, PDF p. 1243](../../../OpenXmlSpec.pdf#page=1243).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a single cell in a table row, which contains the table’s content. Table cells in WordprocessingML are analogous to HTML td elements. A tc element has one formatting child element, tcPr (§2.4.67), which defines the properties for the cell. Each unique property on the table cell is specified by a child element of this element. As well, a table cell can contain any valid block-level content, which allows for the nesting of paragraphs and tables within table cells. If a table cell does not include at least one block-level element, then this document shall be considered corrupt.

**XML:** `w:tc`.

**SDK candidates:** `Wordprocessing.TableCell`.

**Schema type declarations:** `CT_Tc`.

**Referenced schema/base types:** `CT_TcPr`.

**Parent contexts:** customXml (§2.5.1.3); sdtContent (§2.5.2.33); tr (§2.4.75).

**Child element references:** `altChunk` (§2.17.3.1); `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.6); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `p` (§2.3.1.22); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `sdt` (§2.5.2.30); `tbl` (§2.4.36); `tcPr` (§2.4.67).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-63"></a>

## 2.4.63 — tcBorders (Table Cell Borders)

Source: [Part 4 §2.4.63, printed p. 456, PDF p. 1245](../../../OpenXmlSpec.pdf#page=1245).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of borders for the edges of the current table cell, using the eight border types defined by its child elements. If the cell spacing for any row is non-zero as specified using the tblCellSpacing element (§2.4.41; §2.4.42; §2.4.43), then there is never a border conflict (as the non-zero cell spacing is applied above and beyond each individual cell border's width) and all table, table-level exception, and table cell borders shall be displayed. If the cell spacing is zero, then there may be a conflict between two adjacent cell borders

**XML:** `w:tcBorders`.

**SDK candidates:** `Wordprocessing.TableCellBorders`.

**Schema type declarations:** `CT_TcBorders`.

**Referenced schema/base types:** `CT_Border`.

**Parent contexts:** tcPr (§2.7.5.8); tcPr (§2.4.66); tcPr (§2.7.5.9); tcPr (§2.4.67).

**Child element references:** `bottom` (§2.4.3); `insideH` (§2.4.18); `insideV` (§2.4.19); `left` (§2.4.24); `right` (§2.4.30); `tl2br` (§2.4.70); `top` (§2.4.74); `tr2bl` (§2.4.76).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-64"></a>

## 2.4.64 — tcFitText (Fit Text Within Cell)

Source: [Part 4 §2.4.64, printed p. 460, PDF p. 1249](../../../OpenXmlSpec.pdf#page=1249).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the contents of the current cell shall have their inter-character spacing increased or reduced as necessary to fit the width of the text extents of the current cell. This setting shall behave identically to placing the contents of this paragraph in a run and using the fitText element (§2.3.2.12), if the width provided on that element matched the width of the current cell. If this element is omitted, then the text in this cell shall not be fit to the current cell extents.

**XML:** `w:tcFitText`.

**SDK candidates:** `Wordprocessing.TableCellFitText`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** tcPr (§2.7.5.8); tcPr (§2.4.66); tcPr (§2.7.5.9); tcPr (§2.4.67).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-65"></a>

## 2.4.65 — tcMar (Single Table Cell Margins)

Source: [Part 4 §2.4.65, printed p. 461, PDF p. 1250](../../../OpenXmlSpec.pdf#page=1250).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a set of cell margins for a single table cell in the parent table. This setting, if present, shall override the table cell margins from the table-level cell margins (§2.4.39).

**XML:** `w:tcMar`.

**SDK candidates:** `Wordprocessing.TableCellMargin`.

**Schema type declarations:** `CT_TcMar`.

**Referenced schema/base types:** `CT_TblWidth`.

**Parent contexts:** tcPr (§2.7.5.8); tcPr (§2.4.66); tcPr (§2.7.5.9); tcPr (§2.4.67).

**Child element references:** `bottom` (§2.4.2); `left` (§2.4.25); `right` (§2.4.31); `top` (§2.4.73).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-66"></a>

## 2.4.66 — tcPr (Previous Table Cell Properties)

Source: [Part 4 §2.4.66, printed p. 462, PDF p. 1251](../../../OpenXmlSpec.pdf#page=1251).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a previous set of table cell properties, the modifications to which shall be attributed to a revision by a particular author and at a particular time. This element contains the table cell property settings which were previously in place before a specific set of revisions by one author. Each unique property is specified by a child element of this element. In any instance where there is a conflict between the table level, table-level exception, or row level properties with a corresponding table cell property, these properties shall overwrite the table or row wide properties.

**XML:** `w:tcPr`.

**SDK candidates:** `Wordprocessing.PreviousTableCellProperties`, `Wordprocessing.StyleTableCellProperties`, `Wordprocessing.TableCellProperties`, `Wordprocessing.TableStyleConditionalFormattingTableCellProperties`.

**Schema type declarations:** `CT_TcPrInner`.

**Referenced schema/base types:** `CT_TcPrBase`.

**Parent contexts:** tcPrChange (§2.13.5.38).

**Child element references:** `cellDel` (§2.13.5.1); `cellIns` (§2.13.5.2); `cellMerge` (§2.13.5.3); `cnfStyle` (§2.4.7); `gridSpan` (§2.4.13); `hideMark` (§2.4.15); `hMerge` (§2.4.16); `noWrap` (§2.4.28); `shd` (§2.4.33); `tcBorders` (§2.4.63); `tcFitText` (§2.4.64); `tcMar` (§2.4.65); `tcW` (§2.4.68); `textDirection` (§2.4.69); `vAlign` (§2.4.80); `vMerge` (§2.4.81).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-67"></a>

## 2.4.67 — tcPr (Table Cell Properties)

Source: [Part 4 §2.4.67, printed p. 464, PDF p. 1253](../../../OpenXmlSpec.pdf#page=1253).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of properties which shall be applied a specific table cell. Each unique property is specified by a child element of this element. In any instance where there is a conflict between the table level, table-level exception, or row level properties with a corresponding table cell property, these properties shall overwrite the table or row wide properties.

**XML:** `w:tcPr`.

**SDK candidates:** `Wordprocessing.PreviousTableCellProperties`, `Wordprocessing.StyleTableCellProperties`, `Wordprocessing.TableCellProperties`, `Wordprocessing.TableStyleConditionalFormattingTableCellProperties`.

**Schema type declarations:** `CT_TcPr`.

**Referenced schema/base types:** `CT_TcPrChange`, `CT_TcPrInner`.

**Parent contexts:** tc (§2.4.62).

**Child element references:** `cellDel` (§2.13.5.1); `cellIns` (§2.13.5.2); `cellMerge` (§2.13.5.3); `cnfStyle` (§2.4.7); `gridSpan` (§2.4.13); `hideMark` (§2.4.15); `hMerge` (§2.4.16); `noWrap` (§2.4.28); `shd` (§2.4.33); `tcBorders` (§2.4.63); `tcFitText` (§2.4.64); `tcMar` (§2.4.65); `tcPrChange` (§2.13.5.38); `tcW` (§2.4.68); `textDirection` (§2.4.69); `vAlign` (§2.4.80); `vMerge` (§2.4.81).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-68"></a>

## 2.4.68 — tcW (Preferred Table Cell Width)

Source: [Part 4 §2.4.68, printed p. 465, PDF p. 1254](../../../OpenXmlSpec.pdf#page=1254).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the preferred width for this table cell. This preferred width is used as part of the table layout algorithm specified by the tblLayout element (§2.4.49; §2.4.50) - full description of the algorithm in the ST_TblLayout simple type (§2.18.94). All widths in a table are considered preferred because:  The table must satisfy the shared columns as specified by the tblGrid element (§2.4.44)  Two or more widths may have conflicting values for the width of the same grid column  The table layout algorithm (§2.18.94) may require a preference to be overridden This value is specified in …

**XML:** `w:tcW`.

**SDK candidates:** `Wordprocessing.TableCellWidth`.

**Schema type declarations:** `CT_TblWidth`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_TblWidth`.

**Parent contexts:** tcPr (§2.7.5.8); tcPr (§2.4.66); tcPr (§2.7.5.9); tcPr (§2.4.67).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `w` | `ST_DecimalNumber` | not stated | — |
| `type` | `ST_TblWidth` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-69"></a>

## 2.4.69 — textDirection (Table Cell Text Flow Direction)

Source: [Part 4 §2.4.69, printed p. 468, PDF p. 1257](../../../OpenXmlSpec.pdf#page=1257).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the direction of the text flow for this table cell. If this element is omitted on a given table cell, its value is determined by the setting previously set at any level of the style hierarchy (i.e. that previous setting remains unchanged). If this setting is never specified in the style hierarchy, then the table cell shall inherit the text flow settings from the parent section.

**XML:** `w:textDirection`.

**SDK candidates:** `Wordprocessing.TextDirection`.

**Schema type declarations:** `CT_TextDirection`.

**Referenced schema/base types:** `ST_TextDirection`.

**Parent contexts:** tcPr (§2.7.5.8); tcPr (§2.4.66); tcPr (§2.7.5.9); tcPr (§2.4.67).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TextDirection` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-70"></a>

## 2.4.70 — tl2br (Table Cell Top Left to Bottom Right Diagonal Border)

Source: [Part 4 §2.4.70, printed p. 469, PDF p. 1258](../../../OpenXmlSpec.pdf#page=1258).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which shall be displayed on the top left side to bottom right diagonal within the current table cell. If this element is omitted, then the top left to bottom right diagonal of this table cell shall not have a cell border, and its border may use the table's border settings as appropriate.

**XML:** `w:tl2br`.

**SDK candidates:** `Wordprocessing.TopLeftToBottomRightCellBorder`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** tcBorders (§2.4.63).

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

<a id="s-2-4-71"></a>

## 2.4.71 — top (Table Top Border)

Source: [Part 4 §2.4.71, printed p. 475, PDF p. 1264](../../../OpenXmlSpec.pdf#page=1264).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which shall be displayed at the top of the current table. The appearance of this table border in the document shall be determined by the following settings:  The display of the border is subject to the conflict resolution algorithm defined by the tcBorders element (§2.4.63) and the tblBorders element (§2.4.37;§2.4.38) If this element is omitted, then the top of this table shall have the border specified by the associated table style. If no top border is specified in the style hierarchy, then this table shall not have a top border.

**XML:** `w:top`.

**SDK candidates:** `Wordprocessing.TopBorder`, `Wordprocessing.TopMargin`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** tblBorders (§2.4.37); tblBorders (§2.4.38).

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

<a id="s-2-4-72"></a>

## 2.4.72 — top (Table Cell Top Margin Default)

Source: [Part 4 §2.4.72, printed p. 481, PDF p. 1270](../../../OpenXmlSpec.pdf#page=1270).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the amount of space which shall be left between the top extent of the cell contents and the top border of all table cells within the parent table. This setting may be overridden by the table cell top margin definition specified by the top element contained within the table cell's properties (§2.4.73). This value is specified in the units applied via its type attribute. Any width value of type pct or auto for this element shall be ignored. If this element is omitted, then it shall inherit the table cell margin from the associated table style. If …

**XML:** `w:top`.

**SDK candidates:** `Wordprocessing.TopBorder`, `Wordprocessing.TopMargin`.

**Schema type declarations:** `CT_TblWidth`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_TblWidth`.

**Parent contexts:** tblCellMar (§2.4.39); tblCellMar (§2.4.40).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `w` | `ST_DecimalNumber` | not stated | — |
| `type` | `ST_TblWidth` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-73"></a>

## 2.4.73 — top (Table Cell Top Margin Exception)

Source: [Part 4 §2.4.73, printed p. 483, PDF p. 1272](../../../OpenXmlSpec.pdf#page=1272).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the amount of space which shall be left between the top extent of the cell contents and the top border of a specific table cell within a table. This setting shall override the table cell top margin definition specified by the top element contained within the table properties (§2.4.72). This value is specified in the units applied via its type attribute. Any width value of type pct or auto for this element shall be ignored. If omitted, then this table cell shall use the bottom cell margins defined in the top element contained within the table properties …

**XML:** `w:top`.

**SDK candidates:** `Wordprocessing.TopBorder`, `Wordprocessing.TopMargin`.

**Schema type declarations:** `CT_TblWidth`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_TblWidth`.

**Parent contexts:** tcMar (§2.4.65).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `w` | `ST_DecimalNumber` | not stated | — |
| `type` | `ST_TblWidth` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-74"></a>

## 2.4.74 — top (Table Cell Top Border)

Source: [Part 4 §2.4.74, printed p. 485, PDF p. 1274](../../../OpenXmlSpec.pdf#page=1274).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which shall be displayed at the top of the current table cell. The appearance of this table cell border in the document shall be determined by the following settings:  If the net tblCellSpacing element value (§2.4.41;§2.4.42;§2.4.43) applied to the cell is non-zero, then the cell border shall always be displayed  Otherwise, the display of the border is subject to the conflict resolution algorithm defined by the tcBorders element (§2.4.63) and the tblBorders element (§2.4.37;§2.4.38) If this element is omitted, then the top of this table cell shall not have a cell border, and …

**XML:** `w:top`.

**SDK candidates:** `Wordprocessing.TopBorder`, `Wordprocessing.TopMargin`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** tcBorders (§2.4.63).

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

<a id="s-2-4-75"></a>

## 2.4.75 — tr (Table Row)

Source: [Part 4 §2.4.75, printed p. 491, PDF p. 1280](../../../OpenXmlSpec.pdf#page=1280).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a single table row, which contains the table’s cells. Table rows in WordprocessingML are analogous to HTML tr elements. A tr element has one formatting child element, trPr (§2.4.78), which defines the properties for the row. Each unique property on the table row is specified by a child element of this element. As well, a table row can contain any valid row-level content, which allows for the use of table cells. If a table cell does not include at least one child element other than the row properties, then this document shall be considered corrupt.

**XML:** `w:tr`.

**SDK candidates:** `Wordprocessing.TableRow`.

**Schema type declarations:** `CT_Row`.

**Referenced schema/base types:** `CT_TblPrEx`, `CT_TrPr`, `ST_LongHexNumber`.

**Parent contexts:** customXml (§2.5.1.4); sdtContent (§2.5.2.34); tbl (§2.4.36).

**Child element references:** `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.3); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `sdt` (§2.5.2.28); `tblPrEx` (§2.4.57); `tc` (§2.4.62); `trPr` (§2.4.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `rsidRPr` | `ST_LongHexNumber` | not stated | — |
| `rsidR` | `ST_LongHexNumber` | not stated | — |
| `rsidDel` | `ST_LongHexNumber` | not stated | — |
| `rsidTr` | `ST_LongHexNumber` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-76"></a>

## 2.4.76 — tr2bl (Table Cell Top Right to Bottom Left Diagonal Border)

Source: [Part 4 §2.4.76, printed p. 494, PDF p. 1283](../../../OpenXmlSpec.pdf#page=1283).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which shall be displayed on the top right to bottom left diagonal within the current table cell. If this element is omitted, then the top right to bottom left diagonal of this table cell shall not have a cell border, and its border may use the table's border settings as appropriate.

**XML:** `w:tr2bl`.

**SDK candidates:** `Wordprocessing.TopRightToBottomLeftCellBorder`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** tcBorders (§2.4.63).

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

<a id="s-2-4-77"></a>

## 2.4.77 — trHeight (Table Row Height)

Source: [Part 4 §2.4.77, printed p. 501, PDF p. 1290](../../../OpenXmlSpec.pdf#page=1290).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the height of the current table row within the current table. This height shall be used to determine the resulting height of the table row, which may be absolute or relative (depending on its attribute values). If omitted, then the table row shall automatically resize its height to the height required by its contents (the equivalent of an hRule value of auto).

**XML:** `w:trHeight`.

**SDK candidates:** `Wordprocessing.TableRowHeight`.

**Schema type declarations:** `CT_Height`.

**Referenced schema/base types:** `ST_HeightRule`, `ST_TwipsMeasure`.

**Parent contexts:** trPr (§2.7.5.10); trPr (§2.7.5.11); trPr (§2.4.78); trPr (§2.4.79).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TwipsMeasure` | not stated | — |
| `hRule` | `ST_HeightRule` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-78"></a>

## 2.4.78 — trPr (Table Row Properties)

Source: [Part 4 §2.4.78, printed p. 503, PDF p. 1292](../../../OpenXmlSpec.pdf#page=1292).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of row-level properties applied to the current table row. Each unique property is specified by a child element of this element. These properties affect the appearance of all cells in the current row within the parent table, but may be overridden by individual cell-level properties, as defined by each property.

**XML:** `w:trPr`.

**SDK candidates:** `Wordprocessing.PreviousTableRowProperties`, `Wordprocessing.TableRowProperties`, `Wordprocessing.TableStyleConditionalFormattingTableRowProperties`.

**Schema type declarations:** `CT_TrPr`.

**Referenced schema/base types:** `CT_TrPrBase`, `CT_TrPrChange`, `CT_TrackChange`.

**Parent contexts:** tr (§2.4.75).

**Child element references:** `cantSplit` (§2.4.6); `cnfStyle` (§2.4.8); `del` (§2.13.5.14); `divId` (§2.4.9); `gridAfter` (§2.4.10); `gridBefore` (§2.4.11); `hidden` (§2.4.14); `ins` (§2.13.5.16); `jc` (§2.4.22); `tblCellSpacing` (§2.4.42); `tblHeader` (§2.4.46); `trHeight` (§2.4.77); `trPrChange` (§2.13.5.39); `wAfter` (§2.4.82); `wBefore` (§2.4.83).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-79"></a>

## 2.4.79 — trPr (Previous Table Row Properties)

Source: [Part 4 §2.4.79, printed p. 504, PDF p. 1293](../../../OpenXmlSpec.pdf#page=1293).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a previous set of table cell properties, the modifications to which shall be attributed to a revision by a particular author and at a particular time. This element contains the table cell property settings which were previously in place before a specific set of revisions by one author. Each unique property is specified by a child element of this element. These properties affect the appearance of all cells in the current row within the parent table, but may be overridden by individual cell-level properties, as defined by each property.

**XML:** `w:trPr`.

**SDK candidates:** `Wordprocessing.PreviousTableRowProperties`, `Wordprocessing.TableRowProperties`, `Wordprocessing.TableStyleConditionalFormattingTableRowProperties`.

**Schema type declarations:** `CT_TrPrBase`.

**Referenced schema/base types:** `CT_Cnf`, `CT_DecimalNumber`, `CT_Height`, `CT_Jc`, `CT_OnOff`, `CT_TblWidth`.

**Parent contexts:** trPrChange (§2.13.5.39).

**Child element references:** `cantSplit` (§2.4.6); `cnfStyle` (§2.4.8); `divId` (§2.4.9); `gridAfter` (§2.4.10); `gridBefore` (§2.4.11); `hidden` (§2.4.14); `jc` (§2.4.22); `tblCellSpacing` (§2.4.42); `tblHeader` (§2.4.46); `trHeight` (§2.4.77); `wAfter` (§2.4.82); `wBefore` (§2.4.83).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-80"></a>

## 2.4.80 — vAlign (Table Cell Vertical Alignment)

Source: [Part 4 §2.4.80, printed p. 506, PDF p. 1295](../../../OpenXmlSpec.pdf#page=1295).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the vertical alignment for text within the current table cell. The vertical alignment of this text is determined by the value of the val attribute.

**XML:** `w:vAlign`.

**SDK candidates:** `Wordprocessing.TableCellVerticalAlignment`, `Wordprocessing.VerticalTextAlignmentOnPage`.

**Schema type declarations:** `CT_VerticalJc`.

**Referenced schema/base types:** `ST_VerticalJc`.

**Parent contexts:** tcPr (§2.7.5.8); tcPr (§2.4.66); tcPr (§2.7.5.9); tcPr (§2.4.67).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_VerticalJc` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-81"></a>

## 2.4.81 — vMerge (Vertically Merged Cell)

Source: [Part 4 §2.4.81, printed p. 507, PDF p. 1296](../../../OpenXmlSpec.pdf#page=1296).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that this cell is part of a vertically merged set of cells in a table. The val attribute on this element determines how this cell is defined with respect to the previous cell in the table (i.e. does this cell continue the vertical merge or start a new merged group of cells). If this element is omitted, then this cell shall not be part of any vertically merged grouping of cells, and any vertically merged group of preceding cells shall be closed. If a vertically merged group of cells do not span the same set of grid …

**XML:** `w:vMerge`.

**SDK candidates:** `Wordprocessing.VerticalMerge`.

**Schema type declarations:** `CT_VMerge`.

**Referenced schema/base types:** `ST_Merge`.

**Parent contexts:** tcPr (§2.7.5.8); tcPr (§2.4.66); tcPr (§2.7.5.9); tcPr (§2.4.67).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Merge` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-82"></a>

## 2.4.82 — wAfter (Preferred Width After Table Row)

Source: [Part 4 §2.4.82, printed p. 510, PDF p. 1299](../../../OpenXmlSpec.pdf#page=1299).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the preferred width for the total number of grid columns after this table row as specified in the gridAfter element (§2.4.10). This preferred width is used as part of the table layout algorithm specified by the tblLayout element (§2.4.49; §2.4.50) - full description of the algorithm in the ST_TblLayout simple type (§2.18.94). All widths in a table are considered preferred because:  The table must satisfy the shared columns as specified by the tblGrid element (§2.4.44)  Two or more widths may have conflicting values for the width of the same grid column  The table layout …

**XML:** `w:wAfter`.

**SDK candidates:** `Wordprocessing.WidthAfterTableRow`.

**Schema type declarations:** `CT_TblWidth`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_TblWidth`.

**Parent contexts:** trPr (§2.7.5.10); trPr (§2.7.5.11); trPr (§2.4.78); trPr (§2.4.79).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `w` | `ST_DecimalNumber` | not stated | — |
| `type` | `ST_TblWidth` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-4-83"></a>

## 2.4.83 — wBefore (Preferred Width Before Table Row)

Source: [Part 4 §2.4.83, printed p. 512, PDF p. 1301](../../../OpenXmlSpec.pdf#page=1301).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the preferred width for the total number of grid columns before this table row as specified in the gridAfter element (§2.4.10). This preferred width is used as part of the table layout algorithm specified by the tblLayout element (§2.4.49; §2.4.50) - full description of the algorithm in the ST_TblLayout simple type (§2.18.94). All widths in a table are considered preferred because:  The table must satisfy the shared columns as specified by the tblGrid element (§2.4.44)  Two or more widths may have conflicting values for the width of the same grid column  The table layout …

**XML:** `w:wBefore`.

**SDK candidates:** `Wordprocessing.WidthBeforeTableRow`.

**Schema type declarations:** `CT_TblWidth`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_TblWidth`.

**Parent contexts:** trPr (§2.7.5.10); trPr (§2.7.5.11); trPr (§2.4.78); trPr (§2.4.79).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `w` | `ST_DecimalNumber` | not stated | — |
| `type` | `ST_TblWidth` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
