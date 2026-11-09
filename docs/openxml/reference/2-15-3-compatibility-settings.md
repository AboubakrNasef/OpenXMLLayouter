# 2.15.3 — Compatibility Settings

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.15.3. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Classify each setting as layout-affecting, document-behavior, security/preservation, or UI-only. Apply layout-affecting settings early; do not implement editing/printing UI behavior in the PDF renderer.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.15.3](#s-2-15-3) | Compatibility Settings | topic |
| [2.15.3.1](#s-2-15-3-1) | adjustLineHeightInTable (Add Document Grid Line Pitch To Lines in Table Cells) | element |
| [2.15.3.2](#s-2-15-3-2) | alignTablesRowByRow (Align Table Rows Independently) | element |
| [2.15.3.3](#s-2-15-3-3) | allowSpaceOfSameStyleInTable (Allow Contextual Spacing of Paragraphs in Tables) | element |
| [2.15.3.4](#s-2-15-3-4) | applyBreakingRules (Use Legacy Ethiopic and Amharic Line Breaking Rules) | element |
| [2.15.3.5](#s-2-15-3-5) | autofitToFirstFixedWidthCell (Allow Table Columns To Exceed Preferred Widths of Constituent  Cells) 1376 2.15.3.6 autoSpaceLikeWord95 (Emulate Word 95 Full-Width Character Spacing) | element |
| [2.15.3.6](#s-2-15-3-6) | autoSpaceLikeWord95 (Emulate Word 95 Full-Width Character Spacing) | element |
| [2.15.3.7](#s-2-15-3-7) | balanceSingleByteDoubleByteWidth (Balance Single Byte and Double Byte Characters) | element |
| [2.15.3.8](#s-2-15-3-8) | cachedColBalance (Use Cached Paragraph Information for Column Balancing) | element |
| [2.15.3.9](#s-2-15-3-9) | compat (Compatibility Settings) | element |
| [2.15.3.10](#s-2-15-3-10) | convMailMergeEsc (Treat Backslash Quotation Delimiter as Two Quotation Marks) | element |
| [2.15.3.11](#s-2-15-3-11) | displayHangulFixedWidth (Always Use Fixed Width for Hangul Characters) | element |
| [2.15.3.12](#s-2-15-3-12) | doNotAutofitConstrainedTables (Do Not AutoFit Tables To Fit Next To Wrapped Objects) | element |
| [2.15.3.13](#s-2-15-3-13) | doNotBreakConstrainedForcedTable (Don't Break Table Rows Around Floating Tables) | element |
| [2.15.3.14](#s-2-15-3-14) | doNotBreakWrappedTables (Do Not Allow Floating Tables To Break Across Pages) | element |
| [2.15.3.15](#s-2-15-3-15) | doNotExpandShiftReturn (Don't Justify Lines Ending in Soft Line Break) | element |
| [2.15.3.16](#s-2-15-3-16) | doNotLeaveBackslashAlone (Convert Backslash To Yen Sign When Entered) | element |
| [2.15.3.17](#s-2-15-3-17) | doNotSnapToGridInCell (Do Not Snap to Document Grid in Table Cells with Objects) | element |
| [2.15.3.18](#s-2-15-3-18) | doNotSuppressIndentation (Do Not Ignore Floating Objects When Calculating Paragraph  Indentation) | element |
| [2.15.3.19](#s-2-15-3-19) | doNotSuppressParagraphBorders (Do Not Suppress Paragraph Borders Next To Frames) | element |
| [2.15.3.20](#s-2-15-3-20) | doNotUseEastAsianBreakRules (Do Not Compress Compressible Characters When Using  Document Grid) | element |
| [2.15.3.21](#s-2-15-3-21) | doNotUseHTMLParagraphAutoSpacing (Use Fixed Paragraph Spacing for HTML Auto Setting)1406  2.15.3.22 doNotUseIndentAsNumberingTabStop (Ignore Hanging Indent When Creating Tab Stop After Numbering) | element |
| [2.15.3.22](#s-2-15-3-22) | doNotUseIndentAsNumberingTabStop (Ignore Hanging Indent When Creating Tab Stop After  Numbering) | element |
| [2.15.3.23](#s-2-15-3-23) | doNotVertAlignCellWithSp (Don't Vertically Align Cells Containing Floating Objects) | element |
| [2.15.3.24](#s-2-15-3-24) | doNotVertAlignInTxbx (Ignore Vertical Alignment in Textboxes) | element |
| [2.15.3.25](#s-2-15-3-25) | doNotWrapTextWithPunct (Do Not Allow Hanging Punctuation With Character Grid) | element |
| [2.15.3.26](#s-2-15-3-26) | footnoteLayoutLikeWW8 (Emulate Word 6.x/95/97 Footnote Placement) | element |
| [2.15.3.27](#s-2-15-3-27) | forgetLastTabAlignment (Ignore Width of Last Tab Stop When Aligning Paragraph If It Is Not Left  Aligned) 1418 2.15.3.28 growAutofit (Allow Tables to AutoFit Into Page Margins) | element |
| [2.15.3.28](#s-2-15-3-28) | growAutofit (Allow Tables to AutoFit Into Page Margins) | element |
| [2.15.3.29](#s-2-15-3-29) | layoutRawTableWidth (Ignore Space Before Table When Deciding If Table Should Wrap Floating  Object) 1422 2.15.3.30 layoutTableRowsApart (Allow Table Rows to Wrap Inline Objects Independently) | element |
| [2.15.3.30](#s-2-15-3-30) | layoutTableRowsApart (Allow Table Rows to Wrap Inline Objects Independently) | element |
| [2.15.3.31](#s-2-15-3-31) | lineWrapLikeWord6 (Emulate Word 6.0 Line Wrapping for East Asian Text) | element |
| [2.15.3.32](#s-2-15-3-32) | mwSmallCaps (Emulate Word 5.x for the Macintosh Small Caps Formatting) | element |
| [2.15.3.33](#s-2-15-3-33) | noColumnBalance (Do Not Balance Text Columns within a Section) | element |
| [2.15.3.34](#s-2-15-3-34) | noExtraLineSpacing (Do Not Center Content on Lines With Exact Line Height) | element |
| [2.15.3.35](#s-2-15-3-35) | noLeading (Do Not Add Leading Between Lines of Text) | element |
| [2.15.3.36](#s-2-15-3-36) | noSpaceRaiseLower (Do Not Increase Line Height for Raised/Lowered Text) | element |
| [2.15.3.37](#s-2-15-3-37) | noTabHangInd (Do Not Create Custom Tab Stop for Hanging Indent) | element |
| [2.15.3.38](#s-2-15-3-38) | printBodyTextBeforeHeader (Print Body Text before Header/Footer Contents) | element |
| [2.15.3.39](#s-2-15-3-39) | printColBlack (Print Colors as Black And White without Dithering) | element |
| [2.15.3.40](#s-2-15-3-40) | selectFldWithFirstOrLastChar (Select Field When First or Last Character Is Selected) | element |
| [2.15.3.41](#s-2-15-3-41) | shapeLayoutLikeWW8 (Emulate Word 97 Text Wrapping Around Floating Objects) | element |
| [2.15.3.42](#s-2-15-3-42) | showBreaksInFrames (Display Page/Column Breaks Present in Frames) | element |
| [2.15.3.43](#s-2-15-3-43) | spaceForUL (Add Additional Space Below Baseline For Underlined East Asian Text) | element |
| [2.15.3.44](#s-2-15-3-44) | spacingInWholePoints (Only Expand/Condense Text By Whole Points) | element |
| [2.15.3.45](#s-2-15-3-45) | splitPgBreakAndParaMark (Always Move Paragraph Mark to Page after a Page Break) | element |
| [2.15.3.46](#s-2-15-3-46) | subFontBySize (Increase Priority Of Font Size During Font Substitution) | element |
| [2.15.3.47](#s-2-15-3-47) | suppressBottomSpacing (Ignore Exact Line Height for Last Line on Page) | element |
| [2.15.3.48](#s-2-15-3-48) | suppressSpacingAtTopOfPage (Ignore Minimum Line Height for First Line on Page) | element |
| [2.15.3.49](#s-2-15-3-49) | suppressSpBfAfterPgBrk (Do Not Use Space Before On First Line After a Page Break) | element |
| [2.15.3.50](#s-2-15-3-50) | suppressTopSpacing (Ignore Minimum and Exact Line Height for First Line on Page) | element |
| [2.15.3.51](#s-2-15-3-51) | suppressTopSpacingWP (Emulate WordPerfect 5.x Line Spacing) | element |
| [2.15.3.52](#s-2-15-3-52) | swapBordersFacingPages (Swap Paragraph Borders on Odd Numbered Pages) | element |
| [2.15.3.53](#s-2-15-3-53) | truncateFontHeightsLikeWP6 (Emulate WordPerfect 6.x Font Height Calculation) | element |
| [2.15.3.54](#s-2-15-3-54) | uiCompat97To2003 (Disable Features Incompatible With Earlier Word Processing Formats) . 1469  2.15.3.55 ulTrailSpace (Underline All Trailing Spaces) | element |
| [2.15.3.55](#s-2-15-3-55) | ulTrailSpace (Underline All Trailing Spaces) | element |
| [2.15.3.56](#s-2-15-3-56) | underlineTabInNumList (Underline Following Character Following Numbering) | element |
| [2.15.3.57](#s-2-15-3-57) | useAltKinsokuLineBreakRules (Use Alternate Set of East Asian Line Breaking Rules) | element |
| [2.15.3.58](#s-2-15-3-58) | useAnsiKerningPairs (Use ANSI Kerning Pairs from Fonts) | element |
| [2.15.3.59](#s-2-15-3-59) | useFELayout (Do Not Bypass East Asian/Complex Script Layout Code) | element |
| [2.15.3.60](#s-2-15-3-60) | useNormalStyleForList (Do Not Automatically Apply List Paragraph Style To Bulleted/Numbered  Text) 1476 2.15.3.61 usePrinterMetrics (Use Printer Metrics To Display Documents) | element |
| [2.15.3.61](#s-2-15-3-61) | usePrinterMetrics (Use Printer Metrics To Display Documents) | element |
| [2.15.3.62](#s-2-15-3-62) | useSingleBorderforContiguousCells (Use Simplified Rules For Table Border Conflicts) | element |
| [2.15.3.63](#s-2-15-3-63) | useWord2002TableStyleRules (Emulate Word 2002 Table Style Rules) | element |
| [2.15.3.64](#s-2-15-3-64) | useWord97LineBreakRules (Emulate Word 97 East Asian Line Breaking) | element |
| [2.15.3.65](#s-2-15-3-65) | wpJustification (Emulate WordPerfect 6.x Paragraph Justification) | element |
| [2.15.3.66](#s-2-15-3-66) | wpSpaceWidth (Space width) | element |
| [2.15.3.67](#s-2-15-3-67) | wrapTrailSpaces (Line Wrap Trailing Spaces) | element |

<a id="s-2-15-3"></a>

## 2.15.3 — Compatibility Settings

Source: [Part 4 §2.15.3, printed p. 1368, PDF p. 2157](../../../OpenXmlSpec.pdf#page=2157).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

The last group of settings stored in WordprocessingML is compatibility settings. Compatibility Settings are optional settings used to preserve visual fidelity of documents created in earlier word processing applications. Some of these settings provide affordance for specific behaviors, described in detail below; and others simply instruct applications to mimic the behavior of an existing word processing application. If compatibility settings are needed, they are stored in the Document Settings part. It is important to note that all compatibility settings are optional in nature - applications may freely ignore all behaviors described within this section and these settings should not be …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-1"></a>

## 2.15.3.1 — adjustLineHeightInTable (Add Document Grid Line Pitch To Lines in Table Cells)

Source: [Part 4 §2.15.3.1, printed p. 1369, PDF p. 2158](../../../OpenXmlSpec.pdf#page=2158).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether a document grid defined using the docGrid element (§2.6.5) that specifies a line grid (manually adding additional pitch to each line in the section) shall also be applied to lines within table cells in this section. Typically, when additional line pitch is added to all lines in a section via the document grid, it is not applied to text in tables. This element, when present with a val attribute value of true (or equivalent), specifies that additional line pitch shall be added to lines in table cells.

**XML:** `w:adjustLineHeightInTable`.

**SDK candidates:** `Wordprocessing.AdjustLineHeightInTable`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-2"></a>

## 2.15.3.2 — alignTablesRowByRow (Align Table Rows Independently)

Source: [Part 4 §2.15.3.2, printed p. 1371, PDF p. 2160](../../../OpenXmlSpec.pdf#page=2160).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether applications shall align each row within a table independently based on the alignment setting of the jc element (§2.4.22) when displaying the contents of a table in a WordprocessingML document. When the justification of a table using the jc element is typically applied, that alignment is applied to the contents of the table (the table is centered, left justified, or right-aligned), and then individual rows are laid out based on the resulting table's position. This element, when present with a val attribute value of true (or equivalent), specifies that each table row shall be independently aligned …

**XML:** `w:alignTablesRowByRow`.

**SDK candidates:** `Wordprocessing.AlignTablesRowByRow`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-3"></a>

## 2.15.3.3 — allowSpaceOfSameStyleInTable (Allow Contextual Spacing of Paragraphs in Tables)

Source: [Part 4 §2.15.3.3, printed p. 1372, PDF p. 2161](../../../OpenXmlSpec.pdf#page=2161).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether the suppression of additional space (contextual spacing) defined using the contextualSpacing element (§2.3.1.9) shall be applied to paragraphs contained within tables. Typically, the rules for the removal of additional paragraph spacing via the contextualSpacing element are applied to all paragraphs in a WordprocessingML document. This element, when present with a val attribute value of true (or equivalent), specifies that this setting shall always be ignored for paragraphs in table cells (and additional spacing shall be allowed).

**XML:** `w:allowSpaceOfSameStyleInTable`.

**SDK candidates:** `Wordprocessing.AllowSpaceOfSameStyleInTable`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-4"></a>

## 2.15.3.4 — applyBreakingRules (Use Legacy Ethiopic and Amharic Line Breaking Rules)

Source: [Part 4 §2.15.3.4, printed p. 1375, PDF p. 2164](../../../OpenXmlSpec.pdf#page=2164).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether applications shall use a legacy set of line breaking rules when determining line breaks for text consisting of Ethiopic and/or Amharic characters. Typically, when line breaking this text, applications should allow line breaks to occur after a character between the UTF-16 (hexadecimal) values 0x1361 and 0x1368 when those characters appear in the document's content. This element, when present with a val attribute value of true (or equivalent), specifies that when a line break would occur after a character between the UTF-16 hexadecimal) values 0x1361 and 0x1368, the line break shall occur before all instances of these …

**XML:** `w:applyBreakingRules`.

**SDK candidates:** `Wordprocessing.ApplyBreakingRules`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-5"></a>

## 2.15.3.5 — autofitToFirstFixedWidthCell (Allow Table Columns To Exceed Preferred Widths of Constituent  Cells) 1376 2.15.3.6 autoSpaceLikeWord95 (Emulate Word 95 Full-Width Character Spacing)

Source: [Part 4 §2.15.3.5, printed p. 1378, PDF p. 2167](../../../OpenXmlSpec.pdf#page=2167).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Constituent Cells) This element specifies that when performing an AutoFit on a table in a WordprocessingML document in order to display it, applications shall alter that logic slightly in order to mimic the behavior of a previous word processing application. Normally, the AutoFit behavior of a table is as is described in the associated simple type. This element, when present with a val attribute value of true (or equivalent), specifies that this logic shall be changed as follows:  If the width of a grid column in a table has been set by a preferred table cell width, then that …

**XML:** `w:autofitToFirstFixedWidthCell`.

**SDK candidates:** `Wordprocessing.AutofitToFirstFixedWidthCell`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-6"></a>

## 2.15.3.6 — autoSpaceLikeWord95 (Emulate Word 95 Full-Width Character Spacing)

Source: [Part 4 §2.15.3.6, printed p. 1378, PDF p. 2167](../../../OpenXmlSpec.pdf#page=2167).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that applications shall emulate the behavior of a previously existing word processing application (Microsoft Word 95) when determining the spacing between full-width East Asian characters in a document's content. [Guidance: To faithfully replicate this behavior, applications must imitate the behavior of that application, which involves many possible behaviors and cannot be faithfully placed into narrative for this Office Open XML Standard. If applications wish to match this behavior, they must utilize and duplicate the output of those applications. It is recommended that applications not intentionally replicate this behavior as it was deprecated due to issues with its …

**XML:** `w:autoSpaceLikeWord95`.

**SDK candidates:** `Wordprocessing.AutoSpaceLikeWord95`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-7"></a>

## 2.15.3.7 — balanceSingleByteDoubleByteWidth (Balance Single Byte and Double Byte Characters)

Source: [Part 4 §2.15.3.7, printed p. 1379, PDF p. 2168](../../../OpenXmlSpec.pdf#page=2168).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Characters) This element specifies whether applications shall balance the width of Single Byte Character Set characters and Double Byte Character Set characters when rendering WordprocessingML documents. Specifically, this element specifies to adjust the fixed pitch fonts’ half-width space character and full-width space character to attain a 1 to 2 ratio.

**XML:** `w:balanceSingleByteDoubleByteWidth`.

**SDK candidates:** `Wordprocessing.BalanceSingleByteDoubleByteWidth`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** Parent Elements compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-8"></a>

## 2.15.3.8 — cachedColBalance (Use Cached Paragraph Information for Column Balancing)

Source: [Part 4 §2.15.3.8, printed p. 1381, PDF p. 2170](../../../OpenXmlSpec.pdf#page=2170).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether applications shall incorrectly calculate the height of a paragraph for the purposes of column balancing when rendering WordprocessingML documents. Specifically, this element specifies that when a paragraph's lines have differing heights, an application shall treat this paragraph as though it had only one line equaling the full paragraph height, regardless of the actual number of lines in the paragraph. [Guidance: It is recommended that applications not intentionally replicate this behavior as it was deprecated due to issues with its output, and is maintained only for compatibility with existing documents from a legacy application. end guidance] Typically, …

**XML:** `w:cachedColBalance`.

**SDK candidates:** `Wordprocessing.CachedColumnBalance`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-9"></a>

## 2.15.3.9 — compat (Compatibility Settings)

Source: [Part 4 §2.15.3.9, printed p. 1382, PDF p. 2171](../../../OpenXmlSpec.pdf#page=2171).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a set of optional compatibility options for the current document. All settings in this section are optional, but some are very commonly used by different languages, and those which are typically used are as follows: For Thai, Lao, Khmer, Tibetan, and Armenian:  The applyBreakingRules setting (§2.15.3.4) For East Asian languages:  The adjustLineHeightInTable setting (§2.15.3.1)  The balanceSingleByteDoubleByteWidth setting (§2.15.3.7)  The doNotExpandShiftReturn setting (§2.15.3.15)  The doNotLeaveBackslashAlone setting (§2.15.3.16)  The spaceForUL setting (§2.15.3.43)  The ulTrailSpace setting (§2.15.3.55)

**XML:** `w:compat`.

**SDK candidates:** `Wordprocessing.Compatibility`.

**Schema type declarations:** `CT_Compat`.

**Referenced schema/base types:** `CT_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

**Child element references:** `adjustLineHeightInTable` (§2.15.3.1); `alignTablesRowByRow` (§2.15.3.2); `allowSpaceOfSameStyleInTable` (§2.15.3.3); `applyBreakingRules` (§2.15.3.4); `autoSpaceLikeWord95` (§2.15.3.6); `balanceSingleByteDoubleByteWidth` (§2.15.3.7); `cachedColBalance` (§2.15.3.8); `convMailMergeEsc` (§2.15.3.10); `displayHangulFixedWidth` (§2.15.3.11); `doNotAutofitConstrainedTables` (§2.15.3.12); `doNotBreakConstrainedForcedTable` (§2.15.3.13); `doNotBreakWrappedTables` (§2.15.3.14); `doNotExpandShiftReturn` (§2.15.3.15); `doNotLeaveBackslashAlone` (§2.15.3.16); `doNotSnapToGridInCell` (§2.15.3.17); `doNotSuppressParagraphBorders` (§2.15.3.19); `doNotUseHTMLParagraphAutoSpacing` (§2.15.3.21); `doNotVertAlignCellWithSp` (§2.15.3.23); `doNotVertAlignInTxbx` (§2.15.3.24); `doNotWrapTextWithPunct` (§2.15.3.25); `footnoteLayoutLikeWW8` (§2.15.3.26); `growAutofit` (§2.15.3.28); `layoutTableRowsApart` (§2.15.3.30); `lineWrapLikeWord6` (§2.15.3.31); `mwSmallCaps` (§2.15.3.32); `noColumnBalance` (§2.15.3.33); `noExtraLineSpacing` (§2.15.3.34); `noLeading` (§2.15.3.35); `noSpaceRaiseLower` (§2.15.3.36); `noTabHangInd` (§2.15.3.37); `printBodyTextBeforeHeader` (§2.15.3.38); `printColBlack` (§2.15.3.39); `selectFldWithFirstOrLastChar` (§2.15.3.40); `shapeLayoutLikeWW8` (§2.15.3.41); `showBreaksInFrames` (§2.15.3.42); `spaceForUL` (§2.15.3.43); `spacingInWholePoints` (§2.15.3.44); `splitPgBreakAndParaMark` (§2.15.3.45); `subFontBySize` (§2.15.3.46); `suppressBottomSpacing` (§2.15.3.47); `suppressSpacingAtTopOfPage` (§2.15.3.48); `suppressSpBfAfterPgBrk` (§2.15.3.49); `suppressTopSpacing` (§2.15.3.50); `suppressTopSpacingWP` (§2.15.3.51); `swapBordersFacingPages` (§2.15.3.52); `truncateFontHeightsLikeWP6` (§2.15.3.53); `ulTrailSpace` (§2.15.3.55); `underlineTabInNumList` (§2.15.3.56); `useAltKinsokuLineBreakRules` (§2.15.3.57); `useAnsiKerningPairs` (§2.15.3.58); `useFELayout` (§2.15.3.59); `usePrinterMetrics` (§2.15.3.61); `useSingleBorderforContiguousCells` (§2.15.3.62); `useWord2002TableStyleRules` (§2.15.3.63); `useWord97LineBreakRules` (§2.15.3.64); `wpJustification` (§2.15.3.65); `wpSpaceWidth` (§2.15.3.66); `wrapTrailSpaces` (§2.15.3.67).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-10"></a>

## 2.15.3.10 — convMailMergeEsc (Treat Backslash Quotation Delimiter as Two Quotation Marks)

Source: [Part 4 §2.15.3.10, printed p. 1387, PDF p. 2176](../../../OpenXmlSpec.pdf#page=2176).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether applications should perform a conversion of the contents of a mail merge data source when reading those contents in order to perform a mail merge operation with their contents. Typically, the contents of a mail merge data source are read in exactly as specified when performing a mail merge with the contents of a data source. This element, when present with a val attribute value of true (or equivalent), specifies that applications shall interpret delimiters composed of a backslash and quotation mark (\") as two quotation marks (""), within external data sources to be connected to …

**XML:** `w:convMailMergeEsc`.

**SDK candidates:** `Wordprocessing.ConvertMailMergeEscape`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-11"></a>

## 2.15.3.11 — displayHangulFixedWidth (Always Use Fixed Width for Hangul Characters)

Source: [Part 4 §2.15.3.11, printed p. 1388, PDF p. 2177](../../../OpenXmlSpec.pdf#page=2177).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether applications should assume that all characters in the Hangul Syllables Unicode sub range (character values between 0xAC00 and 0xD7FF) are of a single fixed width or shall use the characters widths defined by the font in use (typical for a proportional width font). Typically, applications shall retrieve the character width for any character in a document from the associated font, allowing each character to be of its own width (a proportional width character). This element, when present with a val attribute value of true (or equivalent), specifies that applications shall instead assume a single fixed width …

**XML:** `w:displayHangulFixedWidth`.

**SDK candidates:** `Wordprocessing.DisplayHangulFixedWidth`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-12"></a>

## 2.15.3.12 — doNotAutofitConstrainedTables (Do Not AutoFit Tables To Fit Next To Wrapped Objects)

Source: [Part 4 §2.15.3.12, printed p. 1390, PDF p. 2179](../../../OpenXmlSpec.pdf#page=2179).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Objects) This element specifies whether applications shall allow tables to be resized to the remaining available line width when they are using the AutoFit algorithm and part of that line is filled by a shape with a wrapping type with a value of square or tight. Typically, a table which is AutoFit and has a preferred width shall have its width reduced in order to allow a floating shape to wrap around its contents within the document, as that shape simply reduces the width of the line and the AutoFit algorithm applies to the remaining line width. This element, when …

**XML:** `w:doNotAutofitConstrainedTables`.

**SDK candidates:** `Wordprocessing.DoNotAutofitConstrainedTables`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-13"></a>

## 2.15.3.13 — doNotBreakConstrainedForcedTable (Don't Break Table Rows Around Floating Tables)

Source: [Part 4 §2.15.3.13, printed p. 1392, PDF p. 2181](../../../OpenXmlSpec.pdf#page=2181).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Tables) This element specifies whether applications shall allow a table row to be split in two when its contents are displayed under the following circumstances:  The table row exceeds one page in height (it must be split into two pages)  The table row would need to be split in order to accommodate a floating table also on the page (tables which have been set to floating using the tblpPr element (§2.4.54)) Typically, assuming the cantSplit property (§2.4.6) is not set, a table row which cannot fit on one single page shall be split as needed around any floating …

**XML:** `w:doNotBreakConstrainedForcedTable`.

**SDK candidates:** `Wordprocessing.DoNotBreakConstrainedForcedTable`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-14"></a>

## 2.15.3.14 — doNotBreakWrappedTables (Do Not Allow Floating Tables To Break Across Pages)

Source: [Part 4 §2.15.3.14, printed p. 1394, PDF p. 2183](../../../OpenXmlSpec.pdf#page=2183).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether applications shall allow tables which have been set to floating using the tblpPr element (§2.4.54) shall be allowed to break across multiple pages when needed. Typically, a table whose contents cannot all be displayed on one page is broken as needed across multiple pages in order to preserve the location of the table (just as a paragraph of multiple lines is broken across pages as needed). This element, when present with a val attribute value of true (or equivalent), specifies that floating tables shall never be broken across pages, and shall instead be put on the …

**XML:** `w:doNotBreakWrappedTables`.

**SDK candidates:** `Wordprocessing.DoNotBreakWrappedTables`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-15"></a>

## 2.15.3.15 — doNotExpandShiftReturn (Don't Justify Lines Ending in Soft Line Break)

Source: [Part 4 §2.15.3.15, printed p. 1396, PDF p. 2185](../../../OpenXmlSpec.pdf#page=2185).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether applications should fully justify the contents of incomplete lines which end in a soft line break when the parent paragraph is fully justified using the jc element (§2.3.1.13). Typically, applications shall fully justify all lines in a paragraph when that setting is specified using the jc element except for the last line in the paragraph (the line ending with the paragraph mark). This element, when present with a val attribute value of true (or equivalent), specifies that any line which ends in a soft line break shall also not be fully justified when the paragraph specifies …

**XML:** `w:doNotExpandShiftReturn`.

**SDK candidates:** `Wordprocessing.DoNotExpandShiftReturn`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-16"></a>

## 2.15.3.16 — doNotLeaveBackslashAlone (Convert Backslash To Yen Sign When Entered)

Source: [Part 4 §2.15.3.16, printed p. 1397, PDF p. 2186](../../../OpenXmlSpec.pdf#page=2186).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether applications should automatically convert the backslash character into the yen character when it is added through user keyboard input. Typically, no automatic conversion of one character to another is done when characters are entered by the user. This element, when present with a val attribute value of true (or equivalent), specifies that all entries of the backslash (\) character shall automatically be converted to a yen symbol (¥) when the former is entered.

**XML:** `w:doNotLeaveBackslashAlone`.

**SDK candidates:** `Wordprocessing.DoNotLeaveBackslashAlone`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-17"></a>

## 2.15.3.17 — doNotSnapToGridInCell (Do Not Snap to Document Grid in Table Cells with Objects)

Source: [Part 4 §2.15.3.17, printed p. 1398, PDF p. 2187](../../../OpenXmlSpec.pdf#page=2187).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether a document grid defined using the docGrid element (§2.6.5) shall be applied to the contents of table cells in that section which also contain floating objects defined using the Vector Markup Language syntax. Note that the floating object must be part of the cell, and simply not displayed over the cell due to its anchoring relative to another part of the document. Typically, if a floating object is present in a table cell, then that setting shall have no impact on whether East Asian text in that cell is snapped to the document grid (as text …

**XML:** `w:doNotSnapToGridInCell`.

**SDK candidates:** `Wordprocessing.DoNotSnapToGridInCell`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-18"></a>

## 2.15.3.18 — doNotSuppressIndentation (Do Not Ignore Floating Objects When Calculating Paragraph  Indentation)

Source: [Part 4 §2.15.3.18, printed p. 1400, PDF p. 2189](../../../OpenXmlSpec.pdf#page=2189).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Paragraph Indentation) This element specifies whether applications should ignore the presence of floating objects when calculating the starting position of paragraphs which are wrapped around floating objects defined using the Vector Markup Language (VML) syntax. Typically, the presence of a floating object on the same line or lines as a paragraph shall only affect the text when the floating object occurs where that text would normally be presented.

**XML:** `w:doNotSuppressIndentation`.

**SDK candidates:** `Wordprocessing.DoNotSuppressIndentation`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-19"></a>

## 2.15.3.19 — doNotSuppressParagraphBorders (Do Not Suppress Paragraph Borders Next To Frames)

Source: [Part 4 §2.15.3.19, printed p. 1402, PDF p. 2191](../../../OpenXmlSpec.pdf#page=2191).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Frames) This element specifies whether applications should suppress paragraph borders defined using the pBdr element (§2.3.1.24) when those borders would be displayed next to the contents of paragraphs which have been defined as frames using the framePr element (§2.3.1.11). Typically, when a paragraph's borders appear next to a frame, those borders are suppressed to avoid having two borders in close proximity. This element, when present with a val attribute value of true (or equivalent), specifies that those borders shall not be suppressed.

**XML:** `w:doNotSuppressParagraphBorders`.

**SDK candidates:** `Wordprocessing.DoNotSuppressParagraphBorders`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-20"></a>

## 2.15.3.20 — doNotUseEastAsianBreakRules (Do Not Compress Compressible Characters When Using  Document Grid)

Source: [Part 4 §2.15.3.20, printed p. 1404, PDF p. 2193](../../../OpenXmlSpec.pdf#page=2193).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Using Document Grid) This element specifies whether applications should compress characters with identical compression rules when the document grid has been defined using the docGrid element (§2.6.5). Compression rules refer to the additional bearing on the left and/or right side of a typical character, which can be compressed as needed without modifying the actual width of the character (its breadth). Typically, punctuation characters with an identical set of compression rules are compressed when the contents of a document are displayed. This element, when present with a val attribute value of true (or equivalent), specifies that if a document grid is …

**XML:** `w:doNotUseEastAsianBreakRules`.

**SDK candidates:** `Wordprocessing.DoNotUseEastAsianBreakRules`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-21"></a>

## 2.15.3.21 — doNotUseHTMLParagraphAutoSpacing (Use Fixed Paragraph Spacing for HTML Auto Setting)1406  2.15.3.22 doNotUseIndentAsNumberingTabStop (Ignore Hanging Indent When Creating Tab Stop After Numbering)

Source: [Part 4 §2.15.3.21, printed p. 1408, PDF p. 2197](../../../OpenXmlSpec.pdf#page=2197).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Auto Setting) This element specifies whether applications should use a fixed definition when interpreting automatic paragraph spacing defined by a value of true (or equivalent) on the beforeAutospacing and/or afterAutospacing attributes on the spacing element (§2.3.1.33). Typically, applications shall interpret these settings to match the behavior of most HTML user agents, mimicking the default spacing above and below an HTML p element without additional spacing information. This element, when present with a val attribute value of true (or equivalent), specifies that those two attributes shall result in the following settings for each value:  beforeAutospacing = 5 points of spacing …

**XML:** `w:doNotUseHTMLParagraphAutoSpacing`.

**SDK candidates:** `Wordprocessing.DoNotUseHTMLParagraphAutoSpacing`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-22"></a>

## 2.15.3.22 — doNotUseIndentAsNumberingTabStop (Ignore Hanging Indent When Creating Tab Stop After  Numbering)

Source: [Part 4 §2.15.3.22, printed p. 1408, PDF p. 2197](../../../OpenXmlSpec.pdf#page=2197).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Stop After Numbering) This element specifies whether applications shall use the custom tab stop generated by the hanging indent (if any) when advancing the text after the numbering for a numbered paragraph. Typically, a hanging indent on a paragraph creates a virtual custom tab stop at that location, and therefore a tab added after the numbering on a numbered paragraph by the suff element (§2.9.30) shall advance to that tab stop, so that the text of the numbered paragraph begins at that location. This element, when present with a val attribute value of true (or equivalent), specifies that a tab …

**XML:** `w:doNotUseIndentAsNumberingTabStop`.

**SDK candidates:** `Wordprocessing.DoNotUseIndentAsNumberingTabStop`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-23"></a>

## 2.15.3.23 — doNotVertAlignCellWithSp (Don't Vertically Align Cells Containing Floating Objects)

Source: [Part 4 §2.15.3.23, printed p. 1410, PDF p. 2199](../../../OpenXmlSpec.pdf#page=2199).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Objects) This element specifies whether applications shall vertically align the contents of a table cell, even when the contents of that table cell include one or more floating objects defined using the Vector Markup Language syntax. Note that the floating object must be part of the cell, and simply not displayed over the cell due to its anchoring relative to another part of the document. Typically, if the alignment of a table cell in a WordprocessingML document is specified, then the entire contents of that cell are aligned as specified

**XML:** `w:doNotVertAlignCellWithSp`.

**SDK candidates:** `Wordprocessing.DoNotVerticallyAlignCellWithShape`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-24"></a>

## 2.15.3.24 — doNotVertAlignInTxbx (Ignore Vertical Alignment in Textboxes)

Source: [Part 4 §2.15.3.24, printed p. 1413, PDF p. 2202](../../../OpenXmlSpec.pdf#page=2202).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether applications shall allow text within text boxes to be vertically aligned when the v-text-anchor property is set within the parent VML shape. Typically, if when the v-text-anchor property is set within the parent VML shape, then based on the value of that property, the text is top, center, or bottom aligned appropriately. This element, when present with a val attribute value of true (or equivalent), specifies that the property shall be ignored, and instead the contents of the table shall always be top-aligned.

**XML:** `w:doNotVertAlignInTxbx`.

**SDK candidates:** `Wordprocessing.DoNotVerticallyAlignInTextBox`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-25"></a>

## 2.15.3.25 — doNotWrapTextWithPunct (Do Not Allow Hanging Punctuation With Character Grid)

Source: [Part 4 §2.15.3.25, printed p. 1415, PDF p. 2204](../../../OpenXmlSpec.pdf#page=2204).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Grid) This element specifies whether applications shall allowing hanging punctuation when:  The overflowPunct element (§2.3.1.21) is turned on for a paragraph  A document grid is defined using the docGrid element (§2.6.5) which defines the number of characters per line Typically, paragraphs which allow hanging punctuation shall allow the number of characters on a line as specified by the document grid to be exceeded by one in order to allow for hanging punctuation. This element, when present with a val attribute value of true (or equivalent), specifies that the document grid shall never be exceeded for hanging punctuation.

**XML:** `w:doNotWrapTextWithPunct`.

**SDK candidates:** `Wordprocessing.DoNotWrapTextWithPunctuation`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-26"></a>

## 2.15.3.26 — footnoteLayoutLikeWW8 (Emulate Word 6.x/95/97 Footnote Placement)

Source: [Part 4 §2.15.3.26, printed p. 1416, PDF p. 2205](../../../OpenXmlSpec.pdf#page=2205).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that applications shall emulate the behavior of a previously existing word processing application (Microsoft Word 6.x/95/97) when determining the placement of the contents of footnotes relative to the page on which the footnote reference occurs. This emulation typically involves some and/or all of the footnote being inappropriately placed on the page following the footnote reference. [Guidance: To faithfully replicate this behavior, applications must imitate the behavior of that application, which involves many possible behaviors and cannot be faithfully placed into narrative for this Office Open XML Standard. If applications wish to match this behavior, they must utilize …

**XML:** `w:footnoteLayoutLikeWW8`.

**SDK candidates:** `Wordprocessing.FootnoteLayoutLikeWord8`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-27"></a>

## 2.15.3.27 — forgetLastTabAlignment (Ignore Width of Last Tab Stop When Aligning Paragraph If It Is Not Left  Aligned) 1418 2.15.3.28 growAutofit (Allow Tables to AutoFit Into Page Margins)

Source: [Part 4 §2.15.3.27, printed p. 1420, PDF p. 2209](../../../OpenXmlSpec.pdf#page=2209).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

If It Is Not Left Aligned) This element specifies how applications should handle the final tab stop on a line when aligning the contents of a paragraph as specified by the jc element (§2.3.1.13) in the paragraph's properties. Typically, aligning the contents of a paragraph involves the following:  Determining the layout of that line before the alignment (including all tab stops)  Aligning the resulting contents of the line This is done to ensure that tab stops on a line do not change when the contents of the paragraph are aligned (i.e. the tab stops should not have to …

**XML:** `w:forgetLastTabAlignment`.

**SDK candidates:** `Wordprocessing.ForgetLastTabAlignment`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-28"></a>

## 2.15.3.28 — growAutofit (Allow Tables to AutoFit Into Page Margins)

Source: [Part 4 §2.15.3.28, printed p. 1420, PDF p. 2209](../../../OpenXmlSpec.pdf#page=2209).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether applications shall allow a table which is using the AutoFit table layout algorithm to extend beyond the margins of the page if the minimum width of each table cell would result in an overall table width which is wider than those page margins. Typically, if a table is using the AutoFit layout algorithm, then based on the definition of that logic, each column in the table shall be increased to the minimum width of its contents (e.g. the longest non-breaking run of text contained within it and/or the width of an inline image contained in one …

**XML:** `w:growAutofit`.

**SDK candidates:** `Wordprocessing.GrowAutofit`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-29"></a>

## 2.15.3.29 — layoutRawTableWidth (Ignore Space Before Table When Deciding If Table Should Wrap Floating  Object) 1422 2.15.3.30 layoutTableRowsApart (Allow Table Rows to Wrap Inline Objects Independently)

Source: [Part 4 §2.15.3.29, printed p. 1424, PDF p. 2213](../../../OpenXmlSpec.pdf#page=2213).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Wrap Floating Object) This element specifies how tables which have been indented from the margin using the tblInd element (§2.4.48) shall be wrapped around floating objects defined using the Vector Markup Language (VML) syntax. Typically, when a table is positioned next to a floating object, the table shall only remain next to the object if it can fit in the remaining space on the line when considering the full width needed for the table: the space before the table, plus the width of the table. This element, when present with a val attribute value of true (or equivalent), specifies that …

**XML:** `w:layoutRawTableWidth`.

**SDK candidates:** `Wordprocessing.LayoutRawTableWidth`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-30"></a>

## 2.15.3.30 — layoutTableRowsApart (Allow Table Rows to Wrap Inline Objects Independently)

Source: [Part 4 §2.15.3.30, printed p. 1424, PDF p. 2213](../../../OpenXmlSpec.pdf#page=2213).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether tables which are wrapping around floating objects defined using the Vector Markup Language (VML) syntax shall wrap around the object as a whole, or if each table row shall individually wrap the object as needed (causing a more stuttered, yet tighter, wrapping of the object). Typically, when a table wraps around a floating object, the table must wrap the object as a unit (i.e. the whole table square wraps the object). This element, when present with a val attribute value of true (or equivalent), specifies that wrapping is applied to each row in the table one …

**XML:** `w:layoutTableRowsApart`.

**SDK candidates:** `Wordprocessing.LayoutTableRowsApart`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-31"></a>

## 2.15.3.31 — lineWrapLikeWord6 (Emulate Word 6.0 Line Wrapping for East Asian Text)

Source: [Part 4 §2.15.3.31, printed p. 1426, PDF p. 2215](../../../OpenXmlSpec.pdf#page=2215).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that applications shall emulate the behavior of a previously existing word processing application (Microsoft Word 6.0) when determining the whitespace compression of the final character on each line in the document. This emulation typically results in characters ending a line that may be compressed on the right being compressed on the right irrespective to whether the compression will allow another character to be included on the given line or not. [Guidance: To faithfully replicate this behavior, applications must imitate the behavior of that application, which involves many possible behaviors and cannot be faithfully placed into narrative for …

**XML:** `w:lineWrapLikeWord6`.

**SDK candidates:** `Wordprocessing.LineWrapLikeWord6`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-32"></a>

## 2.15.3.32 — mwSmallCaps (Emulate Word 5.x for the Macintosh Small Caps Formatting)

Source: [Part 4 §2.15.3.32, printed p. 1427, PDF p. 2216](../../../OpenXmlSpec.pdf#page=2216).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that applications shall emulate the behavior of a previously existing word processing application (Microsoft Word 5.x for the Macintosh) when determining the resulting formatting when the smallCaps element (§2.3.2.31) is applied to runs of text within this WordprocessingML document. This emulation typically results in small caps which are smaller than typical small caps at most font sizes. [Guidance: To faithfully replicate this behavior, applications must imitate the behavior of that application, which involves many possible behaviors and cannot be faithfully placed into narrative for this Office Open XML Standard. If applications wish to match this behavior, they …

**XML:** `w:mwSmallCaps`.

**SDK candidates:** `Wordprocessing.MacWordSmallCaps`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-33"></a>

## 2.15.3.33 — noColumnBalance (Do Not Balance Text Columns within a Section)

Source: [Part 4 §2.15.3.33, printed p. 1429, PDF p. 2218](../../../OpenXmlSpec.pdf#page=2218).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether the contents of sections with multiple columns defined using the cols element (§2.6.4) should automatically be balanced. In terms of column layout, balancing is the act of attempting to ensure that the number of lines in each column is equivalent (rather than completely filling one column before populating the next). Typically, column balancing is automatically performed on the contents of sections with multiple columns. This element, when present with a val attribute value of true (or equivalent), specifies that column balancing shall not occur, and each column shall be filled individually until the end of the …

**XML:** `w:noColumnBalance`.

**SDK candidates:** `Wordprocessing.NoColumnBalance`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-34"></a>

## 2.15.3.34 — noExtraLineSpacing (Do Not Center Content on Lines With Exact Line Height)

Source: [Part 4 §2.15.3.34, printed p. 1432, PDF p. 2221](../../../OpenXmlSpec.pdf#page=2221).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether an exact line height using the spacing element (§2.3.1.33) in the paragraph’s properties, each line shall not be automatically centered within the given amount of line spacing. Typically, if the exact amount of spacing allotted to a line via the paragraph properties exceeds the amount of space required by that line, then the line of text shall be automatically centered when the text of the document is displayed. This element, when present with a val attribute value of true (or equivalent), specifies thatall additional spacing shall instead be placed below the normal layout of the line …

**XML:** `w:noExtraLineSpacing`.

**SDK candidates:** `Wordprocessing.NoExtraLineSpacing`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-35"></a>

## 2.15.3.35 — noLeading (Do Not Add Leading Between Lines of Text)

Source: [Part 4 §2.15.3.35, printed p. 1433, PDF p. 2222](../../../OpenXmlSpec.pdf#page=2222).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether the additional leading specified by the current font face shall be added between each line of text when that text is displayed. Leading refers to the additional spacing requested by a particular font in order to ensure that letters on subsequent lines do not display in a fashion where they are positioned too closely together. Typically, leading should be added as specified by the associated font. This element, when present with a val attribute value of true (or equivalent), specifies that the additional leading specified by the font shall never be output when the text is …

**XML:** `w:noLeading`.

**SDK candidates:** `Wordprocessing.NoLeading`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-36"></a>

## 2.15.3.36 — noSpaceRaiseLower (Do Not Increase Line Height for Raised/Lowered Text)

Source: [Part 4 §2.15.3.36, printed p. 1435, PDF p. 2224](../../../OpenXmlSpec.pdf#page=2224).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether the height which is allotted to any given line of text when the contents of this document are displayed shall include additional spacing in order to ensure that all raised and/or lowered text can be fully displayed. Typically, any extra space needed is added to the line to prevent raised and lowered text from being truncated or hidden. This element, when present with a val attribute value of true (or equivalent), specifies that the height of the line shall be determined solely by the spacing settings on the parent paragraph, and any raised/lowered text shall just …

**XML:** `w:noSpaceRaiseLower`.

**SDK candidates:** `Wordprocessing.NoSpaceRaiseLower`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-37"></a>

## 2.15.3.37 — noTabHangInd (Do Not Create Custom Tab Stop for Hanging Indent)

Source: [Part 4 §2.15.3.37, printed p. 1436, PDF p. 2225](../../../OpenXmlSpec.pdf#page=2225).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether applications should always create a hanging indent as a custom tab stop when handling tabs within the contents of a WordprocessingML paragraph. The dontUseIndentAsNumberingTabStop element (§2.15.3.22) specifies if this tab stop shall be used in the case of a tab added as the suffix to numbering in a numbered paragraph, while this element handles the same functionality in the generic case (i.e. this element, when set, renders that setting irrelevant as the tab stop is never used). Typically, the hanging indent on a paragraph shall be treated as a custom tab stop location within that paragraph, …

**XML:** `w:noTabHangInd`.

**SDK candidates:** `Wordprocessing.NoTabHangIndent`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-38"></a>

## 2.15.3.38 — printBodyTextBeforeHeader (Print Body Text before Header/Footer Contents)

Source: [Part 4 §2.15.3.38, printed p. 1439, PDF p. 2228](../../../OpenXmlSpec.pdf#page=2228).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the order in which the contents of the main document story and any headers and/or footers shall be sent to the printer. Typically, the contents of a document are sent to the printer as follows:  First, the contents of headers/footers are sent to the printer  Finally, the contents of the main document story are sent to the printer This element, when present with a val attribute value of true (or equivalent), specifies that this order shall be reversed, and that the body text shall be sent to the printer before any header/footer text. This reversal …

**XML:** `w:printBodyTextBeforeHeader`.

**SDK candidates:** `Wordprocessing.PrintBodyTextBeforeHeader`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-39"></a>

## 2.15.3.39 — printColBlack (Print Colors as Black And White without Dithering)

Source: [Part 4 §2.15.3.39, printed p. 1440, PDF p. 2229](../../../OpenXmlSpec.pdf#page=2229).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the way in which colored text and/or objects shall be handled when printed to a printer whose printer settings indicate that it can only handle black and white text. Typically, the contents of a colored document are sent to a black and white printer using grayscale (different shades of gray) to represent each of the possible colors. This element, when present with a val attribute value of true (or equivalent), specifies that colors will not be printed as mapped shades of grey, but rather exclusively in solid black and white. This setting prevents the fuzzy look that …

**XML:** `w:printColBlack`.

**SDK candidates:** `Wordprocessing.PrintColorBlackWhite`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-40"></a>

## 2.15.3.40 — selectFldWithFirstOrLastChar (Select Field When First or Last Character Is Selected)

Source: [Part 4 §2.15.3.40, printed p. 1441, PDF p. 2230](../../../OpenXmlSpec.pdf#page=2230).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Selected) This element specifies whether applications should automatically select the entire contents of a field in a WordprocessingML document when the first or last character is selected. Typically, users can select any character individually within the result of a field in the document. This element, when present with a val attribute value of true (or equivalent), specifies that selecting the first or last character of that field result shall automatically result in the selection of the entire field.

**XML:** `w:selectFldWithFirstOrLastChar`.

**SDK candidates:** `Wordprocessing.SelectFieldWithFirstOrLastChar`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-41"></a>

## 2.15.3.41 — shapeLayoutLikeWW8 (Emulate Word 97 Text Wrapping Around Floating Objects)

Source: [Part 4 §2.15.3.41, printed p. 1442, PDF p. 2231](../../../OpenXmlSpec.pdf#page=2231).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that applications shall emulate the behavior of a previously existing word processing application (Microsoft Word 97) when determining how to wrap text around floating objects using topAndBottom wrapping defined using the Vector Markup Language (VML) syntax. This emulation typically results in the wrapping above and below the object allowing the text to wrap more tightly around the object (text wraps more tightly around the object than it normally would). [Guidance: To faithfully replicate this behavior, applications must imitate the behavior of that application, which involves many possible behaviors and cannot be faithfully placed into narrative for this …

**XML:** `w:shapeLayoutLikeWW8`.

**SDK candidates:** `Wordprocessing.ShapeLayoutLikeWord8`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-42"></a>

## 2.15.3.42 — showBreaksInFrames (Display Page/Column Breaks Present in Frames)

Source: [Part 4 §2.15.3.42, printed p. 1443, PDF p. 2232](../../../OpenXmlSpec.pdf#page=2232).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether applications should honor the presence of page and/or column breaks which are present within the contents of paragraphs which have been defined as frames using the framePr element (§2.3.1.11). Typically, breaks within frames shall be ignored and shall have no effect on the display of the paragraph in which they are contained. This element, when present with a val attribute value of true (or equivalent), specifies that rather than completely ignoring these breaks, applications should display the break and move the remaining frame content, and all subsequent text, to the next page and/or column, as needed.

**XML:** `w:showBreaksInFrames`.

**SDK candidates:** `Wordprocessing.ShowBreaksInFrames`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-43"></a>

## 2.15.3.43 — spaceForUL (Add Additional Space Below Baseline For Underlined East Asian Text)

Source: [Part 4 §2.15.3.43, printed p. 1446, PDF p. 2235](../../../OpenXmlSpec.pdf#page=2235).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether East Asian content in a WordprocessingML document which has been underlined using the u element shall have additional descent added to the properties of the font in order to ensure that there is adequate spacing between the characters in the font and the underlining applied to the text. Typically, no adjustments are made to the contents of text runs containing East Asian text which have been underlined. This element, when present with a val attribute value of true (or equivalent), specifies that whenever the following conditions are met:  The text run contains East Asian characters …

**XML:** `w:spaceForUL`.

**SDK candidates:** `Wordprocessing.SpaceForUnderline`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-44"></a>

## 2.15.3.44 — spacingInWholePoints (Only Expand/Condense Text By Whole Points)

Source: [Part 4 §2.15.3.44, printed p. 1448, PDF p. 2237](../../../OpenXmlSpec.pdf#page=2237).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies how applications should apply text expansion/compression defined using the spacing element (§2.3.2.33) within a set of run properties. Typically, as defined in the spacing element, text within runs in a WordprocessingML document may be expanded or compressed in increments of twentieths of a point. This element, when present with a val attribute value of true (or equivalent), specifies that the expansion and compression of text shall only be performed in increments of points. Any value which is not equal to an expansion or compression of a whole point shall be rounded down to the nearest whole point …

**XML:** `w:spacingInWholePoints`.

**SDK candidates:** `Wordprocessing.SpacingInWholePoints`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-45"></a>

## 2.15.3.45 — splitPgBreakAndParaMark (Always Move Paragraph Mark to Page after a Page Break)

Source: [Part 4 §2.15.3.45, printed p. 1450, PDF p. 2239](../../../OpenXmlSpec.pdf#page=2239).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Break) This element specifies whether a page break shall automatically complete the line on which it appears, moving the end of the paragraph to a new line on the next page, or if it shall behave as true run-level content within its current paragraph. Typically, a page break defined using the br element (§2.3.3.1) is treated as run-level content, which means that although it delimits the end of the page, if there is no content after it within the current paragraph, that the paragraph shall also end on that page. This element, when present with a val attribute value of …

**XML:** `w:splitPgBreakAndParaMark`.

**SDK candidates:** `Wordprocessing.SplitPageBreakAndParagraphMark`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-46"></a>

## 2.15.3.46 — subFontBySize (Increase Priority Of Font Size During Font Substitution)

Source: [Part 4 §2.15.3.46, printed p. 1452, PDF p. 2241](../../../OpenXmlSpec.pdf#page=2241).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether applications shall increase the priority of font size when performing font substitution in a WordprocessingML document. Font substitution is the process by which an application determines which font to use in place of a font that is referenced by a document, but is not available to the application trying to display the document. Typically, applications may perform font substitution using any mechanism available. This element, when present with a val attribute value of true (or equivalent), specifies that finding a font with a similar font size shall have increased precedence when doing font substitution for this …

**XML:** `w:subFontBySize`.

**SDK candidates:** `Wordprocessing.SubFontBySize`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-47"></a>

## 2.15.3.47 — suppressBottomSpacing (Ignore Exact Line Height for Last Line on Page)

Source: [Part 4 §2.15.3.47, printed p. 1453, PDF p. 2242](../../../OpenXmlSpec.pdf#page=2242).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether an exact line height specified using the spacing element (§2.3.1.33) with a lineRule attribute value of exact shall be ignored for the last line on each page. Typically, if an exact line height has been specified using the spacing element, then all lines within that paragraph have the necessary line spacing added to them in order to meet this constraint. This element, when present with a val attribute value of true (or equivalent), specifies that no additional spacing shall be added below the last line on each page as a result of these line spacing requirements …

**XML:** `w:suppressBottomSpacing`.

**SDK candidates:** `Wordprocessing.SuppressBottomSpacing`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-48"></a>

## 2.15.3.48 — suppressSpacingAtTopOfPage (Ignore Minimum Line Height for First Line on Page)

Source: [Part 4 §2.15.3.48, printed p. 1456, PDF p. 2245](../../../OpenXmlSpec.pdf#page=2245).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether the minimum line height specified using the spacing element (§2.3.1.33) with a lineRule attribute value of atLeast shall be ignored for the first line on each page. Typically, if a minimum line height has been specified using the spacing element, then all lines within that paragraph have the necessary line spacing added to them in order to meet this constraint. This element, when present with a val attribute value of true (or equivalent), specifies that no additional spacing shall be added above the first line on each page as a result of this line spacing requirements …

**XML:** `w:suppressSpacingAtTopOfPage`.

**SDK candidates:** `Wordprocessing.SuppressSpacingAtTopOfPage`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-49"></a>

## 2.15.3.49 — suppressSpBfAfterPgBrk (Do Not Use Space Before On First Line After a Page Break)

Source: [Part 4 §2.15.3.49, printed p. 1458, PDF p. 2247](../../../OpenXmlSpec.pdf#page=2247).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Break) This element specifies that applications should not postpone any before paragraph spacing to the first line containing content after a page break. Typically, a page break defined using the br element (§2.3.3.1) is treated as run-level content, which means that although it delimits the end of the page, if there is no content after it within the current paragraph, that the paragraph shall also end on that page. However, in the case where there is additional run-level content within the same paragraph, that content, although part of the same paragraph as the page break, is displayed on the following …

**XML:** `w:suppressSpBfAfterPgBrk`.

**SDK candidates:** `Wordprocessing.SuppressSpacingBeforeAfterPageBreak`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-50"></a>

## 2.15.3.50 — suppressTopSpacing (Ignore Minimum and Exact Line Height for First Line on Page)

Source: [Part 4 §2.15.3.50, printed p. 1460, PDF p. 2249](../../../OpenXmlSpec.pdf#page=2249).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Page) This element specifies whether the minimum line height specified using the spacing element (§2.3.1.33) with a lineRule attribute value of atLeast or exact shall be ignored for the first line on each page. Typically, if a minimum or exact line height has been specified using the spacing element, then all lines within that paragraph have the necessary line spacing added to them in order to meet this constraint. This element, when present with a val attribute value of true (or equivalent), specifies that no additional spacing shall be added above the first line on each page as a result …

**XML:** `w:suppressTopSpacing`.

**SDK candidates:** `Wordprocessing.SuppressTopSpacing`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** Parent Elements compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-51"></a>

## 2.15.3.51 — suppressTopSpacingWP (Emulate WordPerfect 5.x Line Spacing)

Source: [Part 4 §2.15.3.51, printed p. 1462, PDF p. 2251](../../../OpenXmlSpec.pdf#page=2251).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that applications shall emulate the behavior of a previously existing word processing application (WordPerfect 5.x) when determining the resulting spacing between lines in a paragraph using the spacing element (§2.3.1.33). This emulation typically results in line spacing which is reduced from its normal size. [Guidance: To faithfully replicate this behavior, applications must imitate the behavior of that application, which involves many possible behaviors and cannot be faithfully placed into narrative for this Office Open XML Standard. If applications wish to match this behavior, they must utilize and duplicate the output of those applications. It is recommended that …

**XML:** `w:suppressTopSpacingWP`.

**SDK candidates:** `Wordprocessing.SuppressTopSpacingWordPerfect`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-52"></a>

## 2.15.3.52 — swapBordersFacingPages (Swap Paragraph Borders on Odd Numbered Pages)

Source: [Part 4 §2.15.3.52, printed p. 1464, PDF p. 2253](../../../OpenXmlSpec.pdf#page=2253).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether left and right paragraph borders defined under the pBdr element (§2.3.1.24) shall be swapped under conditions where it is possible that the those pages are intended to be used to create a book-like publication. Typically, no changes shall be made to the positions of paragraph borders defined under the pBdr element - a right border is always on the right, and a left border is always on the left. This element, when present with a val attribute value of true (or equivalent), specifies that under the two following conditions:  The margins in this document are …

**XML:** `w:swapBordersFacingPages`.

**SDK candidates:** `Wordprocessing.SwapBordersFacingPages`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-53"></a>

## 2.15.3.53 — truncateFontHeightsLikeWP6 (Emulate WordPerfect 6.x Font Height Calculation)

Source: [Part 4 §2.15.3.53, printed p. 1467, PDF p. 2256](../../../OpenXmlSpec.pdf#page=2256).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that applications shall emulate the behavior of a previously existing word processing application (WordPerfect 6.x) when determining the character height for characters in a font. This emulation typically results slightly truncated character heights. [Guidance: To faithfully replicate this behavior, applications must imitate the behavior of that application, which involves many possible behaviors and cannot be faithfully placed into narrative for this Office Open XML Standard. If applications wish to match this behavior, they must utilize and duplicate the output of those applications. It is recommended that applications not intentionally replicate this behavior as it was deprecated due …

**XML:** `w:truncateFontHeightsLikeWP6`.

**SDK candidates:** `Wordprocessing.TruncateFontHeightsLikeWordPerfect`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-54"></a>

## 2.15.3.54 — uiCompat97To2003 (Disable Features Incompatible With Earlier Word Processing Formats) . 1469  2.15.3.55 ulTrailSpace (Underline All Trailing Spaces)

Source: [Part 4 §2.15.3.54, printed p. 1469, PDF p. 2258](../../../OpenXmlSpec.pdf#page=2258).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Formats) Disable UI functionality that is not compatible with Word97-2003

**XML:** `w:uiCompat97To2003`.

**SDK candidates:** `Wordprocessing.UICompatibleWith97To2003`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-55"></a>

## 2.15.3.55 — ulTrailSpace (Underline All Trailing Spaces)

Source: [Part 4 §2.15.3.55, printed p. 1469, PDF p. 2258](../../../OpenXmlSpec.pdf#page=2258).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether applications shall display underlining beneath all trailing spaces in the contents of a line when those contents are underlined. Trailing spaces are all space characters which are not followed by non-space characters on the same line. Typically, applications do not display underlining on all trailing spaces which have the underline property applied to them. This element, when present with a val attribute value of true (or equivalent), specifies that all characters with underline applied, including trailing spaces, shall display underlining if it is applied to that content.

**XML:** `w:ulTrailSpace`.

**SDK candidates:** `Wordprocessing.UnderlineTrailingSpaces`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-56"></a>

## 2.15.3.56 — underlineTabInNumList (Underline Following Character Following Numbering)

Source: [Part 4 §2.15.3.56, printed p. 1471, PDF p. 2260](../../../OpenXmlSpec.pdf#page=2260).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether applications shall underline the character following the numbering defined using the suff element (§2.9.30) when both the numbering itself and the first letter of the corresponding numbered paragraph is underlined. Typically, the tab or space character generated between numbering and the corresponding paragraph of text is never formatted, since it is automatically generated by the suff element. This element, when present with a val attribute value of true (or equivalent), specifies that the tab or space shall tab or space shall be underlined the same way as the numbering symbol itself in the following conditions:  …

**XML:** `w:underlineTabInNumList`.

**SDK candidates:** `Wordprocessing.UnderlineTabInNumberingList`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-57"></a>

## 2.15.3.57 — useAltKinsokuLineBreakRules (Use Alternate Set of East Asian Line Breaking Rules)

Source: [Part 4 §2.15.3.57, printed p. 1472, PDF p. 2261](../../../OpenXmlSpec.pdf#page=2261).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Rules) This element specifies an alternate set of characters which may be used to determine which characters can begin and/or end a line when kinsoku line breaking rules are enabled using the kinsoku element (§2.3.1.16). Typically, the characters used to determine which characters shall not end a line are those listed by the kinsoku element in the paragraph properties subclause of this document. This element, when present with a val attribute value of true (or equivalent), specifies that the following settings shall be used instead (for brevity, only those settings which are different are listed below): Chinese (Simplified)  Cannot …

**XML:** `w:useAltKinsokuLineBreakRules`.

**SDK candidates:** `Wordprocessing.UseAltKinsokuLineBreakRules`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-58"></a>

## 2.15.3.58 — useAnsiKerningPairs (Use ANSI Kerning Pairs from Fonts)

Source: [Part 4 §2.15.3.58, printed p. 1474, PDF p. 2263](../../../OpenXmlSpec.pdf#page=2263).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether applications shall use the ANSI or Unicode kerning pair information from fonts stored in the document when displaying those characters within the document's contents. Typically, applications shall use the Unicode kerning pair information in order to determine all possible kerning pairs in the fonts in use. This element, when present with a val attribute value of true (or equivalent), specifies that the ANSI kerning information shall be used instead.

**XML:** `w:useAnsiKerningPairs`.

**SDK candidates:** `Wordprocessing.UseAnsiKerningPairs`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-59"></a>

## 2.15.3.59 — useFELayout (Do Not Bypass East Asian/Complex Script Layout Code)

Source: [Part 4 §2.15.3.59, printed p. 1475, PDF p. 2264](../../../OpenXmlSpec.pdf#page=2264).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that applications shall not bypass code relating to the layout of East Asian and/or Complex Script characters when presenting this document. [Guidance: Previous word processing applications relied on this flag to determine whether to perform functions which allow for the correct layout of East Asian and Complex Script text. Although current applications no longer rely on this flag (as they should correctly use the Unicode subranges and code pages of the text in use), this flag should be output in order to ensure that files with this content can be viewed correctly in previous word processors. end …

**XML:** `w:useFELayout`.

**SDK candidates:** `Wordprocessing.UseFarEastLayout`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-60"></a>

## 2.15.3.60 — useNormalStyleForList (Do Not Automatically Apply List Paragraph Style To Bulleted/Numbered  Text) 1476 2.15.3.61 usePrinterMetrics (Use Printer Metrics To Display Documents)

Source: [Part 4 §2.15.3.60, printed p. 1478, PDF p. 2267](../../../OpenXmlSpec.pdf#page=2267).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Bulleted/Numbered Text) This element specifies whether applications shall automatically apply the paragraph style with the styleId attribute ListParagraph when numbering is applied to a paragraph currently formatted using the default paragraph style. Typically, when a paragraph is formatted using the default paragraph style, and numbering is subsequently applied, the paragraph style with the styleId attribute ListParagraph when numbering is applied to ensure that paragraph properties are appropriate for a numbered paragraph. This element, when present with a val attribute value of true (or equivalent), specifies that no alternate paragraph style shall ever be applied

**XML:** `w:useNormalStyleForList`.

**SDK candidates:** `Wordprocessing.UseNormalStyleForList`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-61"></a>

## 2.15.3.61 — usePrinterMetrics (Use Printer Metrics To Display Documents)

Source: [Part 4 §2.15.3.61, printed p. 1478, PDF p. 2267](../../../OpenXmlSpec.pdf#page=2267).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether applications shall use the printer metrics of the currently active printer when determining how to display the contents of a WordprocessingML document. Printer metrics are printer-specific settings which can be queried to tell an application how and where text shall be displayed on a printed page. Typically, applications display the content of a document in a device independent manner - the application is therefore not changing the layout of a document based on the currently attached printer, and instead shall dictate to the printer where characters shall be presented on the page when printed. This element, …

**XML:** `w:usePrinterMetrics`.

**SDK candidates:** `Wordprocessing.UsePrinterMetrics`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-62"></a>

## 2.15.3.62 — useSingleBorderforContiguousCells (Use Simplified Rules For Table Border Conflicts)

Source: [Part 4 §2.15.3.62, printed p. 1479, PDF p. 2268](../../../OpenXmlSpec.pdf#page=2268).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Conflicts) This element specifies whether applications should use an alternate simplified algorithm when handling conflicts between adjacent table borders within a table. Typically, the conflicts between two adjacent table borders are handled using the conflict resolution algorithm defined in §2.4.38 of this Office Open XML Standard. This element, when present with a val attribute value of true (or equivalent), specifies that rather than using that algorithm to determine the outcome of the conflict to two adjacent borders, that the following logic shall be used instead:  Cell borders shall supersede table borders  Cell borders to the right shall supersede …

**XML:** `w:useSingleBorderforContiguousCells`.

**SDK candidates:** `Wordprocessing.UseSingleBorderForContiguousCells`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-63"></a>

## 2.15.3.63 — useWord2002TableStyleRules (Emulate Word 2002 Table Style Rules)

Source: [Part 4 §2.15.3.63, printed p. 1481, PDF p. 2270](../../../OpenXmlSpec.pdf#page=2270).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that applications shall emulate the behavior of a previously existing word processing application (Microsoft Word 2002) when determining the formatting resulting from table styles applied to tables within a WordprocessingML document. [Guidance: To faithfully replicate this behavior, applications must imitate the behavior of that application, which involves many possible behaviors and cannot be faithfully placed into narrative for this Office Open XML Standard. If applications wish to match this behavior, they must utilize and duplicate the output of those applications. It is recommended that applications not intentionally replicate this behavior as it was deprecated due to issues …

**XML:** `w:useWord2002TableStyleRules`.

**SDK candidates:** `Wordprocessing.UseWord2002TableStyleRules`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-64"></a>

## 2.15.3.64 — useWord97LineBreakRules (Emulate Word 97 East Asian Line Breaking)

Source: [Part 4 §2.15.3.64, printed p. 1482, PDF p. 2271](../../../OpenXmlSpec.pdf#page=2271).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that applications shall emulate the behavior of a previously existing word processing application (Microsoft Word 97) when determining the line breaking rules for East Asian text within a WordprocessingML document. [Guidance: To faithfully replicate this behavior, applications must imitate the behavior of that application, which involves many possible behaviors and cannot be faithfully placed into narrative for this Office Open XML Standard. If applications wish to match this behavior, they must utilize and duplicate the output of those applications. It is recommended that applications not intentionally replicate this behavior as it was deprecated due to issues with …

**XML:** `w:useWord97LineBreakRules`.

**SDK candidates:** `Wordprocessing.UseWord97LineBreakRules`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-65"></a>

## 2.15.3.65 — wpJustification (Emulate WordPerfect 6.x Paragraph Justification)

Source: [Part 4 §2.15.3.65, printed p. 1483, PDF p. 2272](../../../OpenXmlSpec.pdf#page=2272).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that applications shall emulate the behavior of a previously existing word processing application (WordPerfect 6.x) when performing full paragraph justification using a val attribute value of both on the jc element (§2.3.1.13). This alternate justification method involves biasing towards compressing rather than expanding spaces when needed to justify a line. [Guidance: To faithfully replicate this behavior, applications must imitate the behavior of that application, which involves many possible behaviors and cannot be faithfully placed into narrative for this Office Open XML Standard. If applications wish to match this behavior, they must utilize and duplicate the output of …

**XML:** `w:wpJustification`.

**SDK candidates:** `Wordprocessing.WordPerfectJustification`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-66"></a>

## 2.15.3.66 — wpSpaceWidth (Space width)

Source: [Part 4 §2.15.3.66, printed p. 1485, PDF p. 2274](../../../OpenXmlSpec.pdf#page=2274).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Set the width of a space like WordPerfect 5.x.

**XML:** `w:wpSpaceWidth`.

**SDK candidates:** `Wordprocessing.WordPerfectSpaceWidth`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-3-67"></a>

## 2.15.3.67 — wrapTrailSpaces (Line Wrap Trailing Spaces)

Source: [Part 4 §2.15.3.67, printed p. 1485, PDF p. 2274](../../../OpenXmlSpec.pdf#page=2274).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether applications shall perform line wrapping on trailing spaces in the contents of a line when displaying in it a paragraph. Trailing spaces are all space characters which are not followed by non- space characters on the same line. Typically, applications do not line wrap trailing spaces, instead allowing an unbounded number of trailing spaces on a line, with the next non-space character starting at the first character position on the next line. This element, when present with a val attribute value of true (or equivalent), specifies that all characters, including trailing spaces, shall be line wrapped …

**XML:** `w:wrapTrailSpaces`.

**SDK candidates:** `Wordprocessing.WrapTrailSpaces`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** compat (§2.15.3.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
