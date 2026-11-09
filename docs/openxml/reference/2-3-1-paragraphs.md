# 2.3.1 — Paragraphs

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.3.1. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Resolve paragraph properties before layout. Paragraph-wide geometry belongs on the paragraph; inherited formatting should be resolved before measuring or breaking lines.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.3.1](#s-2-3-1) | Paragraphs | topic |
| [2.3.1.1](#s-2-3-1-1) | adjustRightInd (Automatically Adjust Right Indent When Using Document Grid) | element |
| [2.3.1.2](#s-2-3-1-2) | autoSpaceDE (Automatically Adjust Spacing of Latin and East Asian Text) | element |
| [2.3.1.3](#s-2-3-1-3) | autoSpaceDN (Automatically Adjust Spacing of East Asian Text and Numbers) | element |
| [2.3.1.4](#s-2-3-1-4) | bar (Paragraph Border Between Facing Pages) | element |
| [2.3.1.5](#s-2-3-1-5) | between (Paragraph Border Between Identical Paragraphs) | element |
| [2.3.1.6](#s-2-3-1-6) | bidi (Right to Left Paragraph Layout) | element |
| [2.3.1.7](#s-2-3-1-7) | bottom (Paragraph Border Between Identical Paragraphs) | element |
| [2.3.1.8](#s-2-3-1-8) | cnfStyle (Paragraph Conditional Formatting) | element |
| [2.3.1.9](#s-2-3-1-9) | contextualSpacing (Ignore Spacing Above and Below When Using Identical Styles) | element |
| [2.3.1.10](#s-2-3-1-10) | divId (Associated HTML div ID) | element |
| [2.3.1.11](#s-2-3-1-11) | framePr (Text Frame Properties) | element |
| [2.3.1.12](#s-2-3-1-12) | ind (Paragraph Indentation) | element |
| [2.3.1.13](#s-2-3-1-13) | jc (Paragraph Alignment) | element |
| [2.3.1.14](#s-2-3-1-14) | keepLines (Keep All Lines On One Page) | element |
| [2.3.1.15](#s-2-3-1-15) | keepNext (Keep Paragraph With Next Paragraph) | element |
| [2.3.1.16](#s-2-3-1-16) | kinsoku (Use East Asian Typography Rules for First and Last Character per Line) | element |
| [2.3.1.17](#s-2-3-1-17) | left (Left Paragraph Border) | element |
| [2.3.1.18](#s-2-3-1-18) | mirrorIndents (Use Left/Right Indents as Inside/Outside Indents) | element |
| [2.3.1.19](#s-2-3-1-19) | numPr (Numbering Definition Instance Reference) | element |
| [2.3.1.20](#s-2-3-1-20) | outlineLvl (Associated Outline Level) | element |
| [2.3.1.21](#s-2-3-1-21) | overflowPunct (Allow Punctuation to Extent Past Text Extents) | element |
| [2.3.1.22](#s-2-3-1-22) | p (Paragraph) | element |
| [2.3.1.23](#s-2-3-1-23) | pageBreakBefore (Start Paragraph on Next Page) | element |
| [2.3.1.24](#s-2-3-1-24) | pBdr (Paragraph Borders) | element |
| [2.3.1.25](#s-2-3-1-25) | pPr (Previous Paragraph Properties) | element |
| [2.3.1.26](#s-2-3-1-26) | pPr (Paragraph Properties) | element |
| [2.3.1.27](#s-2-3-1-27) | pStyle (Referenced Paragraph Style) | element |
| [2.3.1.28](#s-2-3-1-28) | right (Right Paragraph Border) | element |
| [2.3.1.29](#s-2-3-1-29) | rPr (Run Properties for the Paragraph Mark) | element |
| [2.3.1.30](#s-2-3-1-30) | rPr (Previous Run Properties for the Paragraph Mark) | element |
| [2.3.1.31](#s-2-3-1-31) | shd (Paragraph Shading) | element |
| [2.3.1.32](#s-2-3-1-32) | snapToGrid (Use Document Grid Settings for Inter-Line Paragraph Spacing) | element |
| [2.3.1.33](#s-2-3-1-33) | spacing (Spacing Between Lines and Above/Below Paragraph) | element |
| [2.3.1.34](#s-2-3-1-34) | suppressAutoHyphens (Suppress Hyphenation for Paragraph) | element |
| [2.3.1.35](#s-2-3-1-35) | suppressLineNumbers (Suppress Line Numbers for Paragraph) | element |
| [2.3.1.36](#s-2-3-1-36) | suppressOverlap (Prevent Text Frames From Overlapping) | element |
| [2.3.1.37](#s-2-3-1-37) | tab (Custom Tab Stop) | element |
| [2.3.1.38](#s-2-3-1-38) | tabs (Set of Custom Tab Stops) | element |
| [2.3.1.39](#s-2-3-1-39) | textAlignment (Vertical Character Alignment on Line) | element |
| [2.3.1.40](#s-2-3-1-40) | textboxTightWrap (Allow Surrounding Paragraphs to Tight Wrap to Text Box Contents) | element |
| [2.3.1.41](#s-2-3-1-41) | textDirection (Paragraph Text Flow Direction) | element |
| [2.3.1.42](#s-2-3-1-42) | top (Paragraph Border Above Identical Paragraphs) | element |
| [2.3.1.43](#s-2-3-1-43) | topLinePunct (Compress Punctuation at Start of a Line) | element |
| [2.3.1.44](#s-2-3-1-44) | widowControl (Allow First/Last Line to Display on a Separate Page) | element |
| [2.3.1.45](#s-2-3-1-45) | wordWrap (Allow Line Breaking At Character Level) | element |

<a id="s-2-3-1"></a>

## 2.3.1 — Paragraphs

Source: [Part 4 §2.3.1, printed p. 34, PDF p. 823](../../../OpenXmlSpec.pdf#page=823).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

The most basic unit of block-level content within a WordprocessingML document, paragraphs are stored using the p element (§2.3.1.22). A paragraph defines a distinct division of content with a WordprocessingML document which begins on a new line.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-1"></a>

## 2.3.1.1 — adjustRightInd (Automatically Adjust Right Indent When Using Document Grid)

Source: [Part 4 §2.3.1.1, printed p. 34, PDF p. 823](../../../OpenXmlSpec.pdf#page=823).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether the right indent shall be automatically adjusted for the given paragraph when a document grid has been defined for the current section using the docGrid element (§2.6.5), modifying of the current right indent used on this paragraph.

**XML:** `w:adjustRightInd`.

**SDK candidates:** `Wordprocessing.AdjustRightIndent`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-2"></a>

## 2.3.1.2 — autoSpaceDE (Automatically Adjust Spacing of Latin and East Asian Text)

Source: [Part 4 §2.3.1.2, printed p. 36, PDF p. 825](../../../OpenXmlSpec.pdf#page=825).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether inter-character spacing shall automatically be adjusted between regions of Latin text and regions of East Asian text in the current paragraph. These regions shall be determined by the Unicode character values of the text content within the paragraph.

**XML:** `w:autoSpaceDE`.

**SDK candidates:** `Wordprocessing.AutoSpaceDE`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-3"></a>

## 2.3.1.3 — autoSpaceDN (Automatically Adjust Spacing of East Asian Text and Numbers)

Source: [Part 4 §2.3.1.3, printed p. 37, PDF p. 826](../../../OpenXmlSpec.pdf#page=826).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether inter-character spacing shall automatically be adjusted between regions of numbers and regions of East Asian text in the current paragraph. These regions shall be determined by the Unicode character values of the text content within the paragraph.

**XML:** `w:autoSpaceDN`.

**SDK candidates:** `Wordprocessing.AutoSpaceDN`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-4"></a>

## 2.3.1.4 — bar (Paragraph Border Between Facing Pages)

Source: [Part 4 §2.3.1.4, printed p. 38, PDF p. 827](../../../OpenXmlSpec.pdf#page=827).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which may be displayed on the inside edge of the paragraph when the parent's section settings specify that the section shall be printed using mirrored margins using the mirrorMargins element (§2.15.1.57).

**XML:** `w:bar`.

**SDK candidates:** `Wordprocessing.BarBorder`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** pBdr (§2.3.1.24).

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

<a id="s-2-3-1-5"></a>

## 2.3.1.5 — between (Paragraph Border Between Identical Paragraphs)

Source: [Part 4 §2.3.1.5, printed p. 44, PDF p. 833](../../../OpenXmlSpec.pdf#page=833).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which shall be displayed between each paragraph in a set of paragraphs which have the same set of paragraph border settings. To determine if any two adjoining paragraphs should have a between border or an individual top and bottom border, the set of borders on the two adjoining paragraphs are compared. If the border information on those two paragraphs is identical for all possible paragraphs borders, then the between border is displayed. Otherwise, each paragraph shall use its bottom and top border, respectively. If this border specifies a space attribute, that value is ignored - …

**XML:** `w:between`.

**SDK candidates:** `Wordprocessing.BetweenBorder`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** pBdr (§2.3.1.24).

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

<a id="s-2-3-1-6"></a>

## 2.3.1.6 — bidi (Right to Left Paragraph Layout)

Source: [Part 4 §2.3.1.6, printed p. 51, PDF p. 840](../../../OpenXmlSpec.pdf#page=840).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that this paragraph shall be presented using a right to left direction. This property only affects the set of paragraph-level properties, and shall not affect the layout of text within the contents of this paragraph.

**XML:** `w:bidi`.

**SDK candidates:** `Wordprocessing.BiDi`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-7"></a>

## 2.3.1.7 — bottom (Paragraph Border Between Identical Paragraphs)

Source: [Part 4 §2.3.1.7, printed p. 52, PDF p. 841](../../../OpenXmlSpec.pdf#page=841).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which shall be displayed below a set of paragraphs which have the same set of paragraph border settings. To determine if any two adjoining paragraphs shall have an individual top and bottom border or a between border, the set of borders on the two adjoining paragraphs are compared. If the border information on those two paragraphs is identical for all possible paragraphs borders, then the between border is displayed. Otherwise, the final paragraph shall use its bottom border and the following paragraph shall use its top border, respectively. If this border specifies a space attribute, …

**XML:** `w:bottom`.

**SDK candidates:** `Wordprocessing.BottomBorder`, `Wordprocessing.BottomMargin`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** pBdr (§2.3.1.24).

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

<a id="s-2-3-1-8"></a>

## 2.3.1.8 — cnfStyle (Paragraph Conditional Formatting)

Source: [Part 4 §2.3.1.8, printed p. 59, PDF p. 848](../../../OpenXmlSpec.pdf#page=848).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of conditional table style formatting properties which have been applied to this paragraph, if this paragraph is contained within a table cell.

**XML:** `w:cnfStyle`.

**SDK candidates:** `Wordprocessing.ConditionalFormatStyle`.

**Schema type declarations:** `CT_Cnf`.

**Referenced schema/base types:** `ST_Cnf`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Cnf` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-9"></a>

## 2.3.1.9 — contextualSpacing (Ignore Spacing Above and Below When Using Identical Styles)

Source: [Part 4 §2.3.1.9, printed p. 61, PDF p. 850](../../../OpenXmlSpec.pdf#page=850).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that any space specified before or after this paragraph, specified using the spacing element (§2.3.1.33), should not be applied when the preceding and following paragraphs are of the same paragraph style, affecting the top and bottom spacing respectively.

**XML:** `w:contextualSpacing`.

**SDK candidates:** `Wordprocessing.ContextualSpacing`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-10"></a>

## 2.3.1.10 — divId (Associated HTML div ID)

Source: [Part 4 §2.3.1.10, printed p. 63, PDF p. 852](../../../OpenXmlSpec.pdf#page=852).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that this paragraph should be located within the specified HTML div tag when this document is saved in HTML format. This ID is then used to look up the associated div stored in the divs (§2.15.2.8) element.

**XML:** `w:divId`.

**SDK candidates:** `Wordprocessing.DivId`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-11"></a>

## 2.3.1.11 — framePr (Text Frame Properties)

Source: [Part 4 §2.3.1.11, printed p. 64, PDF p. 853](../../../OpenXmlSpec.pdf#page=853).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies information about the current paragraph with regard to text frames. Text frames are paragraphs of text in a document which are positioned in a separate region or frame in the document, and can be positioned with a specific size and position relative to non-frame paragraphs in the current document. The first piece of information specified by the framePr element is that the current paragraph is actually part of a text frame in the document. This information is specified simply by the presence of the framePr element in paragraph's properties. If the framePr element is omitted, the paragraph …

**XML:** `w:framePr`.

**SDK candidates:** `Wordprocessing.FrameProperties`.

**Schema type declarations:** `CT_FramePr`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_DropCap`, `ST_HAnchor`, `ST_HeightRule`, `ST_OnOff`, `ST_SignedTwipsMeasure`, `ST_TwipsMeasure`, `ST_VAnchor`, `ST_Wrap`, `ST_XAlign`, `ST_YAlign`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `dropCap` | `ST_DropCap` | optional | — |
| `lines` | `ST_DecimalNumber` | optional | — |
| `w` | `ST_TwipsMeasure` | optional | — |
| `h` | `ST_TwipsMeasure` | optional | — |
| `vSpace` | `ST_TwipsMeasure` | optional | — |
| `hSpace` | `ST_TwipsMeasure` | optional | — |
| `wrap` | `ST_Wrap` | optional | — |
| `hAnchor` | `ST_HAnchor` | optional | — |
| `vAnchor` | `ST_VAnchor` | optional | — |
| `x` | `ST_SignedTwipsMeasure` | optional | — |
| `xAlign` | `ST_XAlign` | optional | — |
| `y` | `ST_SignedTwipsMeasure` | optional | — |
| `yAlign` | `ST_YAlign` | optional | — |
| `hRule` | `ST_HeightRule` | optional | — |
| `anchorLock` | `ST_OnOff` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-12"></a>

## 2.3.1.12 — ind (Paragraph Indentation)

Source: [Part 4 §2.3.1.12, printed p. 75, PDF p. 864](../../../OpenXmlSpec.pdf#page=864).

**Kind:** element. **Project status:** Partial (code inspection only): Basic left/right/first-line/hanging twip indents exist; character indents and bidi rules are incomplete.

This element specifies the set of indentation properties applied to the current paragraph. Indentation settings are overriden on an individual basis - if any single attribute on this element is omitted on a given paragraph, its value is determined by the setting previously set at any level of the style hierarchy (i.e. that previous setting remains unchanged). If any single attribute on this element is never specified in the style hierarchy, then no indentation of that type is applied to the paragraph.

**XML:** `w:ind`.

**SDK candidates:** `Wordprocessing.Indentation`.

**Schema type declarations:** `CT_Ind`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_SignedTwipsMeasure`, `ST_TwipsMeasure`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `left` | `ST_SignedTwipsMeasure` | optional | — |
| `leftChars` | `ST_DecimalNumber` | optional | — |
| `right` | `ST_SignedTwipsMeasure` | optional | — |
| `rightChars` | `ST_DecimalNumber` | optional | — |
| `hanging` | `ST_TwipsMeasure` | optional | — |
| `hangingChars` | `ST_DecimalNumber` | optional | — |
| `firstLine` | `ST_TwipsMeasure` | optional | — |
| `firstLineChars` | `ST_DecimalNumber` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-13"></a>

## 2.3.1.13 — jc (Paragraph Alignment)

Source: [Part 4 §2.3.1.13, printed p. 81, PDF p. 870](../../../OpenXmlSpec.pdf#page=870).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the paragraph alignment which shall be applied to text in this paragraph. If this element is omitted on a given paragraph, its value is determined by the setting previously set at any level of the style hierarchy (i.e. that previous setting remains unchanged). If this setting is never specified in the style hierarchy, then no alignment is applied to the paragraph.

**XML:** `w:jc`.

**SDK candidates:** `Wordprocessing.Justification`, `Wordprocessing.TableJustification`.

**Schema type declarations:** `CT_Jc`.

**Referenced schema/base types:** `ST_Jc`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Jc` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-14"></a>

## 2.3.1.14 — keepLines (Keep All Lines On One Page)

Source: [Part 4 §2.3.1.14, printed p. 82, PDF p. 871](../../../OpenXmlSpec.pdf#page=871).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that when rendering this document in a page view, all lines for this page are maintained on a single page whenever possible. This means that if the contents of the current paragraph would normally span across two pages due to the placement of the paragraph's text, all lines in this paragraph shall be moved onto the next page to ensure they are displayed together. If this is not possible because all lines in the paragraph would exceed a single page in any case, then lines in this paragraph shall start on a new page, with page breaks …

**XML:** `w:keepLines`.

**SDK candidates:** `Wordprocessing.KeepLines`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-15"></a>

## 2.3.1.15 — keepNext (Keep Paragraph With Next Paragraph)

Source: [Part 4 §2.3.1.15, printed p. 83, PDF p. 872](../../../OpenXmlSpec.pdf#page=872).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that when rendering this document in a paginated view, the contents of this paragraph are at least partly rendered on the same page as the following paragraph whenever possible. This means that if the contents of the current paragraph would normally be completely rendered on a different page than the following paragraph (because only one of the two paragraphs would fit on the remaining space on the first page), then both paragraphs shall be rendered on a single page. This property can be chained between multiple paragraphs to ensure that all paragraphs are rendered on a single …

**XML:** `w:keepNext`.

**SDK candidates:** `Wordprocessing.KeepNext`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-16"></a>

## 2.3.1.16 — kinsoku (Use East Asian Typography Rules for First and Last Character per Line)

Source: [Part 4 §2.3.1.16, printed p. 85, PDF p. 874](../../../OpenXmlSpec.pdf#page=874).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether East Asian typography and line-breaking rules shall be applied to text in this paragraph to determine which characters may begin and end each line. This property only applies to Chinese PRC, Chinese Taiwan, and Japanese text in this paragraph. If this element is omitted on a given paragraph, its value is determined by the setting previously set at any level of the style hierarchy (i.e. that previous setting remains unchanged). If this setting is never specified in the style hierarchy, then this property shall be applied to Chinese PRC, Chinese Taiwan, and Japanese text in this …

**XML:** `w:kinsoku`.

**SDK candidates:** `Wordprocessing.Kinsoku`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-17"></a>

## 2.3.1.17 — left (Left Paragraph Border)

Source: [Part 4 §2.3.1.17, printed p. 87, PDF p. 876](../../../OpenXmlSpec.pdf#page=876).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which shall be displayed on the left side of the page around the specified paragraph. To determine if any two adjoining paragraphs should have a left border which spans the full line height or not, the left border shall be drawn between the top border or between border at the top (whichever would be rendered for the current paragraph), and the bottom border or between border at the bottom (whichever would be rendered for the current paragraph). If this element is omitted on a given paragraph, its value is determined by the setting previously set …

**XML:** `w:left`.

**SDK candidates:** `Wordprocessing.LeftBorder`, `Wordprocessing.LeftMargin`, `Wordprocessing.TableCellLeftMargin`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** pBdr (§2.3.1.24).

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

<a id="s-2-3-1-18"></a>

## 2.3.1.18 — mirrorIndents (Use Left/Right Indents as Inside/Outside Indents)

Source: [Part 4 §2.3.1.18, printed p. 94, PDF p. 883](../../../OpenXmlSpec.pdf#page=883).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether the paragraph indents should be interpreted as mirrored indents. When this element is present, the left indent shall become the inside indent and the right indent shall become the outside indent. If the mirrorIndents property is specified for this paragraph, then the inside page edge is the right page edge for odd numbered pages and the left page edge for even numbered pages. Conversely, the outside page edge is the left page edge for odd numbered pages and the right page edge for even numbered pages. If this element is omitted on a given paragraph, its …

**XML:** `w:mirrorIndents`.

**SDK candidates:** `Wordprocessing.MirrorIndents`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-19"></a>

## 2.3.1.19 — numPr (Numbering Definition Instance Reference)

Source: [Part 4 §2.3.1.19, printed p. 95, PDF p. 884](../../../OpenXmlSpec.pdf#page=884).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the current paragraph references a numbering definition instance in the current document. The presence of this element specifies that the paragraph will inherit the properties specified by the numbering definition in the num element (§2.9.16) at the level specified by the level specified in the lvl element (§2.9.7) and shall have an associated number positioned before the beginning of the text flow in this paragraph. When this element appears as part of the paragraph formatting for a paragraph style, then any numbering level defined using the ilvl element shall be ignored, and the pStyle element (§2.9.25) …

**XML:** `w:numPr`.

**SDK candidates:** `Wordprocessing.NumberingProperties`.

**Schema type declarations:** `CT_NumPr`.

**Referenced schema/base types:** `CT_DecimalNumber`, `CT_TrackChange`, `CT_TrackChangeNumbering`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

**Child element references:** `ilvl` (§2.9.3); `ins` (§2.13.5.19); `numberingChange` (§2.13.5.30); `numId` (§2.9.19).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-20"></a>

## 2.3.1.20 — outlineLvl (Associated Outline Level)

Source: [Part 4 §2.3.1.20, printed p. 96, PDF p. 885](../../../OpenXmlSpec.pdf#page=885).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the outline level which shall be associated with the current paragraph in the document. The outline level specifies an integer which defines the level of the associated text. This level shall not affect the appearance of the text in the document, but shall be used to calculate the TOC field (§2.16.5.75) if the appropriate field switches have been set, and may be used by consumers to provide additional application behavior. The outline level of text in the document (specified using the val attribute) may be from 0 to 9, where 9 specifically indicates that there is no …

**XML:** `w:outlineLvl`.

**SDK candidates:** `Wordprocessing.OutlineLevel`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-21"></a>

## 2.3.1.21 — overflowPunct (Allow Punctuation to Extent Past Text Extents)

Source: [Part 4 §2.3.1.21, printed p. 97, PDF p. 886](../../../OpenXmlSpec.pdf#page=886).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that punctuation characters which appear at the end of text in any line in this paragraph shall be allowed to extend one character past the text extents (indents/margins) as needed in order to ensure that they are not displayed as hanging punctuation. Hanging punctuation is defined as punctuation which appears on a different line than the text which it logically would appear with. Omitting this element sets its value to true.

**XML:** `w:overflowPunct`.

**SDK candidates:** `Wordprocessing.OverflowPunctuation`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-22"></a>

## 2.3.1.22 — p (Paragraph)

Source: [Part 4 §2.3.1.22, printed p. 99, PDF p. 888](../../../OpenXmlSpec.pdf#page=888).

**Kind:** element. **Project status:** Partial (code inspection only): Paragraph composite and vertical advancement exist; full paragraph formatting and pagination are incomplete.

This element specifies a paragraph of content in the document. The contents of a paragraph in a WordprocessingML document shall consist of any combination of the following four types of content:  Paragraph properties  Annotations (bookmarks, comments, revisions)  Custom markup  Run level content (fields, hyperlinks, runs)

**XML:** `w:p`.

**SDK candidates:** `Wordprocessing.Paragraph`.

**Schema type declarations:** `CT_P`.

**Referenced schema/base types:** `CT_PPr`, `ST_LongHexNumber`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.6); docPartBody (§2.12.6); endnote (§2.11.2); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); sdtContent (§2.5.2.32); tc (§2.4.62); txbxContent (§2.17.1.1).

**Child element references:** `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.5); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `fldSimple` (§2.16.21); `hyperlink` (§2.16.24); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `pPr` (§2.3.1.26); `proofErr` (§2.13.8.1); `r` (§2.3.2.23); `sdt` (§2.5.2.29); `smartTag` (§2.5.1.9); `subDoc` (§2.17.2.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `rsidRPr` | `ST_LongHexNumber` | not stated | — |
| `rsidR` | `ST_LongHexNumber` | not stated | — |
| `rsidDel` | `ST_LongHexNumber` | not stated | — |
| `rsidP` | `ST_LongHexNumber` | not stated | — |
| `rsidRDefault` | `ST_LongHexNumber` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-23"></a>

## 2.3.1.23 — pageBreakBefore (Start Paragraph on Next Page)

Source: [Part 4 §2.3.1.23, printed p. 102, PDF p. 891](../../../OpenXmlSpec.pdf#page=891).

**Kind:** element. **Project status:** Explicitly rejected in the current layout path (code inspection only).

This element specifies that when rendering this document in a paginated view, the contents of this paragraph are rendered on the start of a new page in the document. This means that if the contents of the current paragraph would normally be rendered on the middle of a page in the host document, then the paragraph shall be rendered on a new page as if the paragraph was preceded by a page break in the WordprocessingML contents of the document. This property supersedes any use of the keepNext property, so that if any paragraph wishes to be on the same …

**XML:** `w:pageBreakBefore`.

**SDK candidates:** `Wordprocessing.PageBreakBefore`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-24"></a>

## 2.3.1.24 — pBdr (Paragraph Borders)

Source: [Part 4 §2.3.1.24, printed p. 104, PDF p. 893](../../../OpenXmlSpec.pdf#page=893).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the borders for the parent paragraph. Each child element shall specify a specific type of border (left, right, bottom, top, and between). If this element is omitted on a given paragraph, its value is determined by the setting previously set at any level of the style hierarchy (i.e. that previous setting remains unchanged). If this setting is never specified in the style hierarchy, then no paragraph borders shall be applied.

**XML:** `w:pBdr`.

**SDK candidates:** `Wordprocessing.ParagraphBorders`.

**Schema type declarations:** `CT_PBdr`.

**Referenced schema/base types:** `CT_Border`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

**Child element references:** `bar` (§2.3.1.4); `between` (§2.3.1.5); `bottom` (§2.3.1.7); `left` (§2.3.1.17); `right` (§2.3.1.28); `top` (§2.3.1.42).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-25"></a>

## 2.3.1.25 — pPr (Previous Paragraph Properties)

Source: [Part 4 §2.3.1.25, printed p. 105, PDF p. 894](../../../OpenXmlSpec.pdf#page=894).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a set of paragraph properties which shall be attributed to a revision by a particular author and at a particular time. This element contains the set of properties which have been tracked as a specific set of revisions by one author.

**XML:** `w:pPr`.

**SDK candidates:** `Wordprocessing.ParagraphProperties`, `Wordprocessing.ParagraphPropertiesBaseStyle`, `Wordprocessing.ParagraphPropertiesExtended`, `Wordprocessing.PreviousParagraphProperties`, `Wordprocessing.StyleParagraphProperties`.

**Schema type declarations:** `CT_PPrBase`.

**Referenced schema/base types:** `CT_Cnf`, `CT_DecimalNumber`, `CT_FramePr`, `CT_Ind`, `CT_Jc`, `CT_NumPr`, `CT_OnOff`, `CT_PBdr`, `CT_Shd`, `CT_Spacing`, `CT_String`, `CT_Tabs`, `CT_TextAlignment`, `CT_TextDirection`, `CT_TextboxTightWrap`.

**Parent contexts:** pPrChange (§2.13.5.31).

**Child element references:** `adjustRightInd` (§2.3.1.1); `autoSpaceDE` (§2.3.1.2); `autoSpaceDN` (§2.3.1.3); `bidi` (§2.3.1.6); `cnfStyle` (§2.3.1.8); `contextualSpacing` (§2.3.1.9); `divId` (§2.3.1.10); `framePr` (§2.3.1.11); `ind` (§2.3.1.12); `jc` (§2.3.1.13); `keepLines` (§2.3.1.14); `keepNext` (§2.3.1.15); `kinsoku` (§2.3.1.16); `mirrorIndents` (§2.3.1.18); `numPr` (§2.3.1.19); `outlineLvl` (§2.3.1.20); `overflowPunct` (§2.3.1.21); `pageBreakBefore` (§2.3.1.23); `pBdr` (§2.3.1.24); `pStyle` (§2.3.1.27); `shd` (§2.3.1.31); `snapToGrid` (§2.3.1.32); `spacing` (§2.3.1.33); `suppressAutoHyphens` (§2.3.1.34); `suppressLineNumbers` (§2.3.1.35); `suppressOverlap` (§2.3.1.36); `tabs` (§2.3.1.38); `textAlignment` (§2.3.1.39); `textboxTightWrap` (§2.3.1.40); `textDirection` (§2.3.1.41); `topLinePunct` (§2.3.1.43); `widowControl` (§2.3.1.44); `wordWrap` (§2.3.1.45).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-26"></a>

## 2.3.1.26 — pPr (Paragraph Properties)

Source: [Part 4 §2.3.1.26, printed p. 108, PDF p. 897](../../../OpenXmlSpec.pdf#page=897).

**Kind:** element. **Project status:** Partial (code inspection only): Some direct/default properties are read; style cascade remains incomplete.

This element specifies a set of paragraph properties which shall be applied to the contents of the parent paragraph after all style/numbering/table properties have been applied to the text. These properties are defined as direct formatting, since they are directly applied to the paragraph and supersede any formatting from styles.

**XML:** `w:pPr`.

**SDK candidates:** `Wordprocessing.ParagraphProperties`, `Wordprocessing.ParagraphPropertiesBaseStyle`, `Wordprocessing.ParagraphPropertiesExtended`, `Wordprocessing.PreviousParagraphProperties`, `Wordprocessing.StyleParagraphProperties`.

**Schema type declarations:** `CT_PPr`.

**Referenced schema/base types:** `CT_PPrBase`, `CT_PPrChange`, `CT_ParaRPr`, `CT_SectPr`.

**Parent contexts:** p (§2.3.1.22).

**Child element references:** `adjustRightInd` (§2.3.1.1); `autoSpaceDE` (§2.3.1.2); `autoSpaceDN` (§2.3.1.3); `bidi` (§2.3.1.6); `cnfStyle` (§2.3.1.8); `contextualSpacing` (§2.3.1.9); `divId` (§2.3.1.10); `framePr` (§2.3.1.11); `ind` (§2.3.1.12); `jc` (§2.3.1.13); `keepLines` (§2.3.1.14); `keepNext` (§2.3.1.15); `kinsoku` (§2.3.1.16); `mirrorIndents` (§2.3.1.18); `numPr` (§2.3.1.19); `outlineLvl` (§2.3.1.20); `overflowPunct` (§2.3.1.21); `pageBreakBefore` (§2.3.1.23); `pBdr` (§2.3.1.24); `pPrChange` (§2.13.5.31); `pStyle` (§2.3.1.27); `rPr` (§2.3.1.29); `sectPr` (§2.6.19); `shd` (§2.3.1.31); `snapToGrid` (§2.3.1.32); `spacing` (§2.3.1.33); `suppressAutoHyphens` (§2.3.1.34); `suppressLineNumbers` (§2.3.1.35); `suppressOverlap` (§2.3.1.36); `tabs` (§2.3.1.38); `textAlignment` (§2.3.1.39); `textboxTightWrap` (§2.3.1.40); `textDirection` (§2.3.1.41); `topLinePunct` (§2.3.1.43); `widowControl` (§2.3.1.44); `wordWrap` (§2.3.1.45).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-27"></a>

## 2.3.1.27 — pStyle (Referenced Paragraph Style)

Source: [Part 4 §2.3.1.27, printed p. 110, PDF p. 899](../../../OpenXmlSpec.pdf#page=899).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the style ID of the paragraph style which shall be used to format the contents of this paragraph. This formatting is applied at the following location in the style hierarchy:  Document defaults  Table styles  Numbering styles  Paragraph styles (this element)  Character styles  Direct Formatting This means that all properties specified in the style element (§2.7.3.17) with a styleId which corresponds to the value in this element's val attribute are applied to the paragraph at the appropriate level in the hierarchy. If this element is omitted, or it references a style which …

**XML:** `w:pStyle`.

**SDK candidates:** `Wordprocessing.ParagraphStyleId`, `Wordprocessing.ParagraphStyleIdInLevel`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-28"></a>

## 2.3.1.28 — right (Right Paragraph Border)

Source: [Part 4 §2.3.1.28, printed p. 112, PDF p. 901](../../../OpenXmlSpec.pdf#page=901).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which shall be displayed on the right side of the page around the specified paragraph. To determine if any two adjoining paragraphs should have a right border which spans the full line height or not, the right border shall be drawn between the top border or between border at the top (whichever would be rendered for the current paragraph), and the bottom border or between border at the bottom (whichever would be rendered for the current paragraph). If this element is omitted on a given paragraph, its value is determined by the setting previously set …

**XML:** `w:right`.

**SDK candidates:** `Wordprocessing.RightBorder`, `Wordprocessing.RightMargin`, `Wordprocessing.TableCellRightMargin`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** pBdr (§2.3.1.24).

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

<a id="s-2-3-1-29"></a>

## 2.3.1.29 — rPr (Run Properties for the Paragraph Mark)

Source: [Part 4 §2.3.1.29, printed p. 119, PDF p. 908](../../../OpenXmlSpec.pdf#page=908).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of run properties applied to the glyph used to represent the physical location of the paragraph mark for this paragraph. This paragraph mark, being a physical character in the document, can be formatted, and therefore must be capable of representing this formatting like any other character in the document. If this element is not present, the paragraph mark is unformatted, as with any other run of text.

**XML:** `w:rPr`.

**SDK candidates:** `Wordprocessing.NumberingSymbolRunProperties`, `Wordprocessing.ParagraphMarkRunProperties`, `Wordprocessing.PreviousParagraphMarkRunProperties`, `Wordprocessing.PreviousRunProperties`, `Wordprocessing.RunProperties`, `Wordprocessing.RunPropertiesBaseStyle`, `Wordprocessing.StyleRunProperties`.

**Schema type declarations:** `CT_ParaRPr`.

**Referenced schema/base types:** `CT_ParaRPrChange`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

**Child element references:** `b` (§2.3.2.1); `bCs` (§2.3.2.2); `bdr` (§2.3.2.3); `caps` (§2.3.2.4); `color` (§2.3.2.5); `cs` (§2.3.2.6); `del` (§2.13.5.13); `dstrike` (§2.3.2.7); `eastAsianLayout` (§2.3.2.8); `effect` (§2.3.2.9); `em` (§2.3.2.10); `emboss` (§2.3.2.11); `fitText` (§2.3.2.12); `highlight` (§2.3.2.13); `i` (§2.3.2.14); `iCs` (§2.3.2.15); `imprint` (§2.3.2.16); `ins` (§2.13.5.18); `kern` (§2.3.2.17); `lang` (§2.3.2.18); `moveFrom` (§2.13.5.22); `moveTo` (§2.13.5.25); `noProof` (§2.3.2.19); `oMath` (§2.3.2.20); `outline` (§2.3.2.21); `position` (§2.3.2.22); `rFonts` (§2.3.2.24); `rPrChange` (§2.13.5.33); `rStyle` (§2.3.2.27); `rtl` (§2.3.2.28); `shadow` (§2.3.2.29); `shd` (§2.3.2.30); `smallCaps` (§2.3.2.31); `snapToGrid` (§2.3.2.32); `spacing` (§2.3.2.33); `specVanish` (§2.3.2.34); `strike` (§2.3.2.35); `sz` (§2.3.2.36); `szCs` (§2.3.2.37); `u` (§2.3.2.38); `vanish` (§2.3.2.39); `vertAlign` (§2.3.2.40); `w` (§2.3.2.41); `webHidden` (§2.3.2.42).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-30"></a>

## 2.3.1.30 — rPr (Previous Run Properties for the Paragraph Mark)

Source: [Part 4 §2.3.1.30, printed p. 121, PDF p. 910](../../../OpenXmlSpec.pdf#page=910).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a set of run properties applied to the glyph used to represent the physical location of the paragraph mark for this paragraph which shall be attributed to a revision by a particular author and at a particular time. This element contains the set of properties which have been tracked as a specific set of revisions by one author.

**XML:** `w:rPr`.

**SDK candidates:** `Wordprocessing.NumberingSymbolRunProperties`, `Wordprocessing.ParagraphMarkRunProperties`, `Wordprocessing.PreviousParagraphMarkRunProperties`, `Wordprocessing.PreviousRunProperties`, `Wordprocessing.RunProperties`, `Wordprocessing.RunPropertiesBaseStyle`, `Wordprocessing.StyleRunProperties`.

**Schema type declarations:** `CT_ParaRPrOriginal`.

**Parent contexts:** rPrChange (§2.13.5.33).

**Child element references:** `b` (§2.3.2.1); `bCs` (§2.3.2.2); `bdr` (§2.3.2.3); `caps` (§2.3.2.4); `color` (§2.3.2.5); `cs` (§2.3.2.6); `del` (§2.13.5.13); `dstrike` (§2.3.2.7); `eastAsianLayout` (§2.3.2.8); `effect` (§2.3.2.9); `em` (§2.3.2.10); `emboss` (§2.3.2.11); `fitText` (§2.3.2.12); `highlight` (§2.3.2.13); `i` (§2.3.2.14); `iCs` (§2.3.2.15); `imprint` (§2.3.2.16); `ins` (§2.13.5.18); `kern` (§2.3.2.17); `lang` (§2.3.2.18); `moveFrom` (§2.13.5.22); `moveTo` (§2.13.5.25); `noProof` (§2.3.2.19); `oMath` (§2.3.2.20); `outline` (§2.3.2.21); `position` (§2.3.2.22); `rFonts` (§2.3.2.24); `rStyle` (§2.3.2.27); `rtl` (§2.3.2.28); `shadow` (§2.3.2.29); `shd` (§2.3.2.30); `smallCaps` (§2.3.2.31); `snapToGrid` (§2.3.2.32); `spacing` (§2.3.2.33); `specVanish` (§2.3.2.34); `strike` (§2.3.2.35); `sz` (§2.3.2.36); `szCs` (§2.3.2.37); `u` (§2.3.2.38); `vanish` (§2.3.2.39); `vertAlign` (§2.3.2.40); `w` (§2.3.2.41); `webHidden` (§2.3.2.42).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-31"></a>

## 2.3.1.31 — shd (Paragraph Shading)

Source: [Part 4 §2.3.1.31, printed p. 123, PDF p. 912](../../../OpenXmlSpec.pdf#page=912).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the shading applied to the contents of the paragraph. This shading consists of three components:  Background Color  (optional) Pattern  (optional) Pattern Color The resulting shading is applied by setting the background color behind the paragraph, then applying the pattern color using the mask supplied by the pattern over that background. If this element is omitted on a given paragraph, its value is determined by the setting previously set at any level of the style hierarchy (i.e. that previous setting remains unchanged). If this setting is never specified in the style hierarchy, then no paragraph …

**XML:** `w:shd`.

**SDK candidates:** `Wordprocessing.Shading`.

**Schema type declarations:** `CT_Shd`.

**Referenced schema/base types:** `ST_HexColor`, `ST_Shd`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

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

<a id="s-2-3-1-32"></a>

## 2.3.1.32 — snapToGrid (Use Document Grid Settings for Inter-Line Paragraph Spacing)

Source: [Part 4 §2.3.1.32, printed p. 131, PDF p. 920](../../../OpenXmlSpec.pdf#page=920).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether the current paragraph should use the document grid lines per page settings defined in the docGrid element (§2.6.5) when laying out the contents in the paragraph. This setting determines whether the additional line pitch specified in the document grid shall be added to each line in this paragraph as specified by the document grid. If this element is omitted on a given paragraph, its value is determined by the setting previously set at any level of the style hierarchy (i.e. that previous setting remains unchanged). If this setting is never specified in the style hierarchy, then …

**XML:** `w:snapToGrid`.

**SDK candidates:** `Wordprocessing.SnapToGrid`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-33"></a>

## 2.3.1.33 — spacing (Spacing Between Lines and Above/Below Paragraph)

Source: [Part 4 §2.3.1.33, printed p. 132, PDF p. 921](../../../OpenXmlSpec.pdf#page=921).

**Kind:** element. **Project status:** Partial (code inspection only): a basic path exists; check context, inheritance, units, and documented limitations before marking complete.

This element specifies the inter-line and inter-paragraph spacing which shall be applied to the contents of this paragraph when it is displayed by a consumer. If this element is omitted on a given paragraph, each of its values is determined by the setting previously set at any level of the style hierarchy (i.e. that previous setting remains unchanged). If this setting is never specified in the style hierarchy, then the paragraph shall have no spacing applied to its lines, or above and below its contents.

**XML:** `w:spacing`.

**SDK candidates:** `Wordprocessing.Spacing`, `Wordprocessing.SpacingBetweenLines`.

**Schema type declarations:** `CT_Spacing`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_LineSpacingRule`, `ST_OnOff`, `ST_SignedTwipsMeasure`, `ST_TwipsMeasure`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `before` | `ST_TwipsMeasure` | optional | — |
| `beforeLines` | `ST_DecimalNumber` | optional | — |
| `beforeAutospacing` | `ST_OnOff` | optional | — |
| `after` | `ST_TwipsMeasure` | optional | — |
| `afterLines` | `ST_DecimalNumber` | optional | — |
| `afterAutospacing` | `ST_OnOff` | optional | — |
| `line` | `ST_SignedTwipsMeasure` | optional | — |
| `lineRule` | `ST_LineSpacingRule` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-34"></a>

## 2.3.1.34 — suppressAutoHyphens (Suppress Hyphenation for Paragraph)

Source: [Part 4 §2.3.1.34, printed p. 138, PDF p. 927](../../../OpenXmlSpec.pdf#page=927).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether any hyphenation shall be performed on this paragraph by the consumer when requested using the autoHyphenation element (§2.15.1.10) in the document's settings. This element specifies whether the current paragraph should be exempted from any hyphenation which is applied by the consumer on this document. If this element is omitted on a given paragraph, its value is determined by the setting previously set at any level of the style hierarchy (i.e. that previous setting remains unchanged). If this setting is never specified in the style hierarchy, then the default hyphenation settings for the document, as specified in …

**XML:** `w:suppressAutoHyphens`.

**SDK candidates:** `Wordprocessing.SuppressAutoHyphens`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-35"></a>

## 2.3.1.35 — suppressLineNumbers (Suppress Line Numbers for Paragraph)

Source: [Part 4 §2.3.1.35, printed p. 139, PDF p. 928](../../../OpenXmlSpec.pdf#page=928).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether line numbers shall be calculated for lines in this paragraph by the consumer when line numbering is requested using the lnNumType element (§2.6.8) in the paragraph's parent section settings. This element specifies whether the current paragraph's lines should be exempted from line numbering which is applied by the consumer on this document, not just suppressing the display of the numbering, but removing these lines from the line numbering calculation. If this element is omitted on a given paragraph, its value is determined by the setting previously set at any level of the style hierarchy (i.e. that …

**XML:** `w:suppressLineNumbers`.

**SDK candidates:** `Wordprocessing.SuppressLineNumbers`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-36"></a>

## 2.3.1.36 — suppressOverlap (Prevent Text Frames From Overlapping)

Source: [Part 4 §2.3.1.36, printed p. 140, PDF p. 929](../../../OpenXmlSpec.pdf#page=929).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether a text frame which intersects another text frame at display time shall be allowed to overlap the contents of the other text frame. If a text frame cannot overlap other text frames, it shall be repositioned when displayed to prevent this overlap as needed. If this element is omitted on a given paragraph, its value is determined by the setting previously set at any level of the style hierarchy (i.e. that previous setting remains unchanged). If this setting is never specified in the style hierarchy, then overlap shall be allowed between a text frame which intersects …

**XML:** `w:suppressOverlap`.

**SDK candidates:** `Wordprocessing.SuppressOverlap`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-37"></a>

## 2.3.1.37 — tab (Custom Tab Stop)

Source: [Part 4 §2.3.1.37, printed p. 141, PDF p. 930](../../../OpenXmlSpec.pdf#page=930).

**Kind:** element. **Project status:** Partial (code inspection only): a basic path exists; check context, inheritance, units, and documented limitations before marking complete.

This element specifies a single custom tab stop within a set of custom tab stops applied as part of a set of customized paragraph properties in a document.

**XML:** `w:tab`.

**SDK candidates:** `Wordprocessing.TabChar`, `Wordprocessing.TabStop`.

**Schema type declarations:** `CT_TabStop`.

**Referenced schema/base types:** `ST_SignedTwipsMeasure`, `ST_TabJc`, `ST_TabTlc`.

**Parent contexts:** tabs (§2.3.1.38).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TabJc` | required | — |
| `leader` | `ST_TabTlc` | optional | — |
| `pos` | `ST_SignedTwipsMeasure` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-38"></a>

## 2.3.1.38 — tabs (Set of Custom Tab Stops)

Source: [Part 4 §2.3.1.38, printed p. 143, PDF p. 932](../../../OpenXmlSpec.pdf#page=932).

**Kind:** element. **Project status:** Partial (code inspection only): a basic path exists; check context, inheritance, units, and documented limitations before marking complete.

This element specifies a sequence of custom tab stops which shall be used for any tab characters in the current paragraph. If this element is omitted on a given paragraph, its value is determined by the setting previously set at any level of the style hierarchy (i.e. that previous setting remains unchanged). If this setting is never specified in the style hierarchy, then no custom tab stops shall be used for this paragraph. As well, this property is additive - tab stops at each level in the style hierarchy are added to each other to determine the full set of …

**XML:** `w:tabs`.

**SDK candidates:** `Wordprocessing.Tabs`.

**Schema type declarations:** `CT_Tabs`.

**Referenced schema/base types:** `CT_TabStop`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

**Child element references:** `tab` (§2.3.1.37).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-39"></a>

## 2.3.1.39 — textAlignment (Vertical Character Alignment on Line)

Source: [Part 4 §2.3.1.39, printed p. 144, PDF p. 933](../../../OpenXmlSpec.pdf#page=933).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the vertical alignment of all text on each line displayed within a paragraph. If the line height (before any added spacing) is larger than one or more characters on the line, all characters will be aligned to each other as specified by this element. If this element is omitted on a given paragraph, its value is determined by the setting previously set at any level of the style hierarchy (i.e. that previous setting remains unchanged). If this setting is never specified in the style hierarchy, then the vertical alignment of all characters on the line shall be …

**XML:** `w:textAlignment`.

**SDK candidates:** `Wordprocessing.TextAlignment`.

**Schema type declarations:** `CT_TextAlignment`.

**Referenced schema/base types:** `ST_TextAlignment`.

**Parent contexts:** Parent Elements pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TextAlignment` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-40"></a>

## 2.3.1.40 — textboxTightWrap (Allow Surrounding Paragraphs to Tight Wrap to Text Box Contents)

Source: [Part 4 §2.3.1.40, printed p. 145, PDF p. 934](../../../OpenXmlSpec.pdf#page=934).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Contents) This element specifies whether, for paragraphs in a text box, the surrounding text shall be allowed to overlap with the empty text box boundaries and tight wrap to the extents of the text within the text box. This element shall only be read for paragraphs which are contained within a text box (have a txbxContent ancestor), ignored otherwise. If the parent text box does not meet the following three criteria, then this property has no effect:  The text box wrapping must be set to tight  The text box border must not be set  The text box …

**XML:** `w:textboxTightWrap`.

**SDK candidates:** `Wordprocessing.TextBoxTightWrap`.

**Schema type declarations:** `CT_TextboxTightWrap`.

**Referenced schema/base types:** `ST_TextboxTightWrap`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TextboxTightWrap` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-41"></a>

## 2.3.1.41 — textDirection (Paragraph Text Flow Direction)

Source: [Part 4 §2.3.1.41, printed p. 147, PDF p. 936](../../../OpenXmlSpec.pdf#page=936).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the direction of the text flow for this paragraph. If this element is omitted on a given paragraph, its value is determined by the setting previously set at any level of the style hierarchy (i.e. that previous setting remains unchanged). If this setting is never specified in the style hierarchy, then the paragraph shall inherit the text flow settings from the parent section.

**XML:** `w:textDirection`.

**SDK candidates:** `Wordprocessing.TextDirection`.

**Schema type declarations:** `CT_TextDirection`.

**Referenced schema/base types:** `ST_TextDirection`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TextDirection` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-42"></a>

## 2.3.1.42 — top (Paragraph Border Above Identical Paragraphs)

Source: [Part 4 §2.3.1.42, printed p. 148, PDF p. 937](../../../OpenXmlSpec.pdf#page=937).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which shall be displayed above a set of paragraphs which have the same set of paragraph border settings. To determine if any two adjoining paragraphs shall have an individual top and bottom border or a between border, the set of borders on the two adjoining paragraphs are compared. If the border information on those two paragraphs is identical for all possible paragraphs borders, then the between border is displayed. Otherwise, the final paragraph shall use its bottom border and the following paragraph shall use its top border, respectively. If this border specifies a space attribute, …

**XML:** `w:top`.

**SDK candidates:** `Wordprocessing.TopBorder`, `Wordprocessing.TopMargin`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** pBdr (§2.3.1.24).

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

<a id="s-2-3-1-43"></a>

## 2.3.1.43 — topLinePunct (Compress Punctuation at Start of a Line)

Source: [Part 4 §2.3.1.43, printed p. 155, PDF p. 944](../../../OpenXmlSpec.pdf#page=944).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether punctuation shall be compressed when it appears as the first character in a line, allowing subsequent characters on the line to be move in accordingly. If this element is omitted on a given paragraph, its value is determined by the setting previously set at any level of the style hierarchy (i.e. that previous setting remains unchanged). If this setting is never specified in the style hierarchy, then punctuation shall not be compressed in this paragraph, even when it appears at the start of a line.

**XML:** `w:topLinePunct`.

**SDK candidates:** `Wordprocessing.TopLinePunctuation`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-44"></a>

## 2.3.1.44 — widowControl (Allow First/Last Line to Display on a Separate Page)

Source: [Part 4 §2.3.1.44, printed p. 156, PDF p. 945](../../../OpenXmlSpec.pdf#page=945).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether a consumer shall prevent a single line of this paragraph from being displayed on a separate page from the remaining content at display time by moving the line onto the following page. When displaying a paragraph in a page, it is sometimes the case that the first line of that paragraph would display as the last line on one page, and all subsequent lines would display on the following page. This property ensures that a consumer shall move the single line to the following page as well to prevent having one line on its own page. …

**XML:** `w:widowControl`.

**SDK candidates:** `Wordprocessing.WidowControl`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-1-45"></a>

## 2.3.1.45 — wordWrap (Allow Line Breaking At Character Level)

Source: [Part 4 §2.3.1.45, printed p. 158, PDF p. 947](../../../OpenXmlSpec.pdf#page=947).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether a consumer shall break Latin text which exceeds the text extents of a line by breaking the word across two lines (breaking on the character level) or by moving the word to the following line (breaking on the word level). If this element is omitted on a given paragraph, its value is determined by the setting previously set at any level of the style hierarchy (i.e. that previous setting remains unchanged). If this setting is never specified in the style hierarchy, then this paragraph shall break Latin words at the word level, not the character level …

**XML:** `w:wordWrap`.

**SDK candidates:** `Wordprocessing.WordWrap`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** pPr (§2.7.4.2); pPr (§2.9.24); pPr (§2.3.1.25); pPr (§2.7.5.1); pPr (§2.3.1.26); pPr (§2.7.7.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
