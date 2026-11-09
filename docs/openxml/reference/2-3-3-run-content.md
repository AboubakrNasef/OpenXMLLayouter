# 2.3.3 — Run Content

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.3.3. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Represent visible run content and control characters explicitly enough that line breaking can preserve source order. Do not send breaks, tabs, field instructions, or metadata to the PDF text renderer as ordinary glyphs.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.3.3](#s-2-3-3) | Run Content | topic |
| [2.3.3.1](#s-2-3-3-1) | br (Break) | element |
| [2.3.3.2](#s-2-3-3-2) | control (Floating Embedded Control) | element |
| [2.3.3.3](#s-2-3-3-3) | control (Inline Embedded Control) | element |
| [2.3.3.4](#s-2-3-3-4) | cr (Carriage Return) | element |
| [2.3.3.5](#s-2-3-3-5) | dayLong (Date Block - Long Day Format) | element |
| [2.3.3.6](#s-2-3-3-6) | dayShort (Date Block - Short Day Format) | element |
| [2.3.3.7](#s-2-3-3-7) | delText (Deleted Text) | element |
| [2.3.3.8](#s-2-3-3-8) | dirty (Invalidated Field Cache) | element |
| [2.3.3.9](#s-2-3-3-9) | drawing (DrawingML Object) | element |
| [2.3.3.10](#s-2-3-3-10) | hps (Phonetic Guide Text Font Size) | element |
| [2.3.3.11](#s-2-3-3-11) | hpsBaseText (Phonetic Guide Base Text Font Size) | element |
| [2.3.3.12](#s-2-3-3-12) | hpsRaise (Distance Between Phonetic Guide Text and Phonetic Guide Base Text) | element |
| [2.3.3.13](#s-2-3-3-13) | lastRenderedPageBreak (Position of Last Calculated Page Break) | element |
| [2.3.3.14](#s-2-3-3-14) | lid (Language ID for Phonetic Guide) | element |
| [2.3.3.15](#s-2-3-3-15) | monthLong (Date Block - Long Month Format) | element |
| [2.3.3.16](#s-2-3-3-16) | monthShort (Date Block - Short Month Format) | element |
| [2.3.3.17](#s-2-3-3-17) | movie (Embedded Video) | element |
| [2.3.3.18](#s-2-3-3-18) | noBreakHyphen (Non Breaking Hyphen Character) | element |
| [2.3.3.19](#s-2-3-3-19) | object (Inline Embedded Object) | element |
| [2.3.3.20](#s-2-3-3-20) | pgNum (Page Number Block) | element |
| [2.3.3.21](#s-2-3-3-21) | pict (VML Object) | element |
| [2.3.3.22](#s-2-3-3-22) | ptab (Absolute Position Tab Character) | element |
| [2.3.3.23](#s-2-3-3-23) | rt (Phonetic Guide Text) | element |
| [2.3.3.24](#s-2-3-3-24) | ruby (Phonetic Guide) | element |
| [2.3.3.25](#s-2-3-3-25) | rubyAlign (Phonetic Guide Text Alignment) | element |
| [2.3.3.26](#s-2-3-3-26) | rubyBase (Phonetic Guide Base Text) | element |
| [2.3.3.27](#s-2-3-3-27) | rubyPr (Phonetic Guide Properties) | element |
| [2.3.3.28](#s-2-3-3-28) | softHyphen (Optional Hyphen Character) | element |
| [2.3.3.29](#s-2-3-3-29) | sym (Symbol Character) | element |
| [2.3.3.30](#s-2-3-3-30) | t (Text) | element |
| [2.3.3.31](#s-2-3-3-31) | tab (Tab Character) | element |
| [2.3.3.32](#s-2-3-3-32) | yearLong (Date Block - Long Year Format) | element |
| [2.3.3.33](#s-2-3-3-33) | yearShort (Date Block - Short Year Format) | element |

<a id="s-2-3-3"></a>

## 2.3.3 — Run Content

Source: [Part 4 §2.3.3, printed p. 240, PDF p. 1029](../../../OpenXmlSpec.pdf#page=1029).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

The final level of the document hierarchy is run content, which is defined as the set of elements which can be contained as the contents of a particular run in a document.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-1"></a>

## 2.3.3.1 — br (Break)

Source: [Part 4 §2.3.3.1, printed p. 241, PDF p. 1030](../../../OpenXmlSpec.pdf#page=1030).

**Kind:** element. **Project status:** Partial (code inspection only): a basic path exists; check context, inheritance, units, and documented limitations before marking complete.

This element specifies that a break shall be placed at the current location in the run content. A break is a special character which is used to override the normal line breaking that would be performed based on the normal layout of the document’s contents. *Example: Normal breaking for English would occur only after a breaking space or optional hyphen character. end example] The behavior of this break character (the location where text shall be restarted after this break) shall be determined by its type and clear attribute values, described below.

**XML:** `w:br`.

**SDK candidates:** `Wordprocessing.Break`.

**Schema type declarations:** `CT_Br`.

**Referenced schema/base types:** `ST_BrClear`, `ST_BrType`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `type` | `ST_BrType` | optional | — |
| `clear` | `ST_BrClear` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-2"></a>

## 2.3.3.2 — control (Floating Embedded Control)

Source: [Part 4 §2.3.3.2, printed p. 243, PDF p. 1032](../../../OpenXmlSpec.pdf#page=1032).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent VML object is a representation of an embedded control at the current location in the document. This element shall be used to associate the VML data with the appropriate embedded control settings and properties when the document is displayed. If the embedded control is not present, cannot be loaded due to application settings, or is not supported, then the VML data shall be used to provide an image representation of the control at the appropriate location in the document.

**XML:** `w:control`.

**SDK candidates:** `Wordprocessing.Control`.

**Schema type declarations:** `CT_Control`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** pict (§2.3.3.21); pict (§2.9.23).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `name` | `ST_String` | optional | — |
| `shapeid` | `ST_String` | optional | — |
| `r:id` | `reference/inline` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-3"></a>

## 2.3.3.3 — control (Inline Embedded Control)

Source: [Part 4 §2.3.3.3, printed p. 245, PDF p. 1034](../../../OpenXmlSpec.pdf#page=1034).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent embedded object is a representation of an embedded control at the current location in the document. This element shall be used to associate the appropriate embedded control settings and properties when the document is displayed. If the embedded control is not present, cannot be loaded due to application settings, or is not supported, then a suitable placeholder image shall be used to provide a representation of the presence of an embedded control at the appropriate location in the document.

**XML:** `w:control`.

**SDK candidates:** `Wordprocessing.Control`.

**Schema type declarations:** `CT_Control`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** object (§2.3.3.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `name` | `ST_String` | optional | — |
| `shapeid` | `ST_String` | optional | — |
| `r:id` | `reference/inline` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-4"></a>

## 2.3.3.4 — cr (Carriage Return)

Source: [Part 4 §2.3.3.4, printed p. 247, PDF p. 1036](../../../OpenXmlSpec.pdf#page=1036).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that a carriage return shall be placed at the current location in the run content. A carriage return is the equivalent of Unicode character 000D, and is used to end the current line of text in WordprocessingML. The behavior of a carriage return in run content shall be identical to a break character with null type and clear attributes, which shall end the current line and find the next available line on which to continue.

**XML:** `w:cr`.

**SDK candidates:** `Wordprocessing.CarriageReturn`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-5"></a>

## 2.3.3.5 — dayLong (Date Block - Long Day Format)

Source: [Part 4 §2.3.3.5, printed p. 248, PDF p. 1037](../../../OpenXmlSpec.pdf#page=1037).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a date block at the current location in the run content. A date block is a non-editable region of text which shall display the current date filtered through the specified date picture (see following paragraphs) .

**XML:** `w:dayLong`.

**SDK candidates:** `Wordprocessing.DayLong`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-6"></a>

## 2.3.3.6 — dayShort (Date Block - Short Day Format)

Source: [Part 4 §2.3.3.6, printed p. 249, PDF p. 1038](../../../OpenXmlSpec.pdf#page=1038).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a date block at the current location in the run content. A date block is a non-editable region of text which shall display the current date filtered through the specified date picture (see following paragraphs) .

**XML:** `w:dayShort`.

**SDK candidates:** `Wordprocessing.DayShort`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-7"></a>

## 2.3.3.7 — delText (Deleted Text)

Source: [Part 4 §2.3.3.7, printed p. 250, PDF p. 1039](../../../OpenXmlSpec.pdf#page=1039).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that this run contains literal text which shall be displayed in the document. The delText element shall be used for all text runs which are part of a region of text that is contained in a deleted region using the del element (§2.13.5.12).

**XML:** `w:delText`.

**SDK candidates:** `Wordprocessing.DeletedText`.

**Schema type declarations:** `CT_Text`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `xml:space` | `reference/inline` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-8"></a>

## 2.3.3.8 — dirty (Invalidated Field Cache)

Source: [Part 4 §2.3.3.8, printed p. 251, PDF p. 1040](../../../OpenXmlSpec.pdf#page=1040).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the field has been changed and the results shall be updated on open in a conforming consumer.

**XML:** `w:dirty`.

**SDK candidates:** `Wordprocessing.Dirty`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** rubyPr (§2.3.3.27).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-9"></a>

## 2.3.3.9 — drawing (DrawingML Object)

Source: [Part 4 §2.3.3.9, printed p. 251, PDF p. 1040](../../../OpenXmlSpec.pdf#page=1040).

**Kind:** element. **Project status:** Explicitly rejected in the current layout path (code inspection only).

This element specifies that a DrawingML object is located at this position in the run’s contents. The layout properties of this DrawingML object are specified using the WordprocessingML Drawing syntax (§5.5).

**XML:** `w:drawing`.

**SDK candidates:** `Wordprocessing.Drawing`.

**Schema type declarations:** `CT_Drawing`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-10"></a>

## 2.3.3.10 — hps (Phonetic Guide Text Font Size)

Source: [Part 4 §2.3.3.10, printed p. 252, PDF p. 1041](../../../OpenXmlSpec.pdf#page=1041).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the font size which shall be applied to the phonetic guide text in the contents of this run when displayed. If this element disagrees with the run properties on the phonetic guide text rt element (§2.3.3.23), then those properties shall be ignored and this element shall determine the size of the phonetic guide text.

**XML:** `w:hps`.

**SDK candidates:** `Wordprocessing.PhoneticGuideTextFontSize`.

**Schema type declarations:** `CT_HpsMeasure`.

**Referenced schema/base types:** `ST_HpsMeasure`.

**Parent contexts:** rubyPr (§2.3.3.27).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_HpsMeasure` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-11"></a>

## 2.3.3.11 — hpsBaseText (Phonetic Guide Base Text Font Size)

Source: [Part 4 §2.3.3.11, printed p. 253, PDF p. 1042](../../../OpenXmlSpec.pdf#page=1042).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the font size which shall be applied to the base text of this phonetic guide text when displayed. If this element disagrees with the run properties on the phonetic guide base text rubyBase element (§2.3.3.26), then this property shall be ignored and the sz element (§2.3.2.36) in that run shall determine the size of the phonetic guide base text.

**XML:** `w:hpsBaseText`.

**SDK candidates:** `Wordprocessing.PhoneticGuideBaseTextSize`.

**Schema type declarations:** `CT_HpsMeasure`.

**Referenced schema/base types:** `ST_HpsMeasure`.

**Parent contexts:** rubyPr (§2.3.3.27).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_HpsMeasure` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-12"></a>

## 2.3.3.12 — hpsRaise (Distance Between Phonetic Guide Text and Phonetic Guide Base Text)

Source: [Part 4 §2.3.3.12, printed p. 255, PDF p. 1044](../../../OpenXmlSpec.pdf#page=1044).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the distance which shall be left between the phonetic guide base text and the phonetic guide text when this phonetic guide text is displayed.

**XML:** `w:hpsRaise`.

**SDK candidates:** `Wordprocessing.PhoneticGuideRaise`.

**Schema type declarations:** `CT_HpsMeasure`.

**Referenced schema/base types:** `ST_HpsMeasure`.

**Parent contexts:** rubyPr (§2.3.3.27).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_HpsMeasure` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-13"></a>

## 2.3.3.13 — lastRenderedPageBreak (Position of Last Calculated Page Break)

Source: [Part 4 §2.3.3.13, printed p. 256, PDF p. 1045](../../../OpenXmlSpec.pdf#page=1045).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that this position delimited the end of a page when this document was last saved by an application which paginates its content. [Guidance: This element shall be used by applications to specify the locations of page breaks within a document when it is saved as WordprocessingML, in order to allow other applications (e.g. assistive software) to utilize this information when reading the document. end guidance]

**XML:** `w:lastRenderedPageBreak`.

**SDK candidates:** `Wordprocessing.LastRenderedPageBreak`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-14"></a>

## 2.3.3.14 — lid (Language ID for Phonetic Guide)

Source: [Part 4 §2.3.3.14, printed p. 256, PDF p. 1045](../../../OpenXmlSpec.pdf#page=1045).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the language which shall be for this phonetic guide.

**XML:** `w:lid`.

**SDK candidates:** `Wordprocessing.LanguageId`.

**Schema type declarations:** `CT_Lang`.

**Referenced schema/base types:** `ST_Lang`.

**Parent contexts:** rubyPr (§2.3.3.27).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Lang` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-15"></a>

## 2.3.3.15 — monthLong (Date Block - Long Month Format)

Source: [Part 4 §2.3.3.15, printed p. 257, PDF p. 1046](../../../OpenXmlSpec.pdf#page=1046).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a date block at the current location in the run content. A date block is a non-editable region of text which shall display the current date filtered through the specified date picture (see following paragraphs) .

**XML:** `w:monthLong`.

**SDK candidates:** `Wordprocessing.MonthLong`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-16"></a>

## 2.3.3.16 — monthShort (Date Block - Short Month Format)

Source: [Part 4 §2.3.3.16, printed p. 258, PDF p. 1047](../../../OpenXmlSpec.pdf#page=1047).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a date block at the current location in the run content. A date block is a non-editable region of text which shall display the current date filtered through the specified date picture (see following paragraphs).

**XML:** `w:monthShort`.

**SDK candidates:** `Wordprocessing.MonthShort`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-17"></a>

## 2.3.3.17 — movie (Embedded Video)

Source: [Part 4 §2.3.3.17, printed p. 259, PDF p. 1048](../../../OpenXmlSpec.pdf#page=1048).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a location within a document where the specified parent image shall be treated as a static placeholder for an embedded movie. The specified movie file's contents should be displayed when requested at this location in the document. The location of the embedded movie to be displayed when supported shall be specified by the relationship whose Id attribute matches the id attribute on this element. If the relationship type of the relationship specified by this element is not http://schemas.openxmlformats.org/officeDocument/2006/movie, or is not present, then the document shall be considered non-conformant. If an application cannot process external content of …

**XML:** `w:movie`.

**SDK candidates:** `Wordprocessing.MovieReference`.

**Schema type declarations:** `CT_Rel`.

**Parent contexts:** pict (§2.3.3.21); pict (§2.9.23).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `r:id` | `reference/inline` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-18"></a>

## 2.3.3.18 — noBreakHyphen (Non Breaking Hyphen Character)

Source: [Part 4 §2.3.3.18, printed p. 260, PDF p. 1049](../../../OpenXmlSpec.pdf#page=1049).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that a non breaking hyphen character shall be placed at the current location in the run content. A non breaking hyphen is the equivalent of Unicode character 002D (the hyphen-minus), however it shall not be used as a valid line breaking character for the current line of text when displaying this WordprocessingML content. The behavior of a non breaking hyphen in run content shall be to display using the same glyph as the hyphen- minus character, however without being a valid line breaking position (unlike the hyphen-minus character).

**XML:** `w:noBreakHyphen`.

**SDK candidates:** `Wordprocessing.NoBreakHyphen`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-19"></a>

## 2.3.3.19 — object (Inline Embedded Object)

Source: [Part 4 §2.3.3.19, printed p. 261, PDF p. 1050](../../../OpenXmlSpec.pdf#page=1050).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that an embedded object is located at this position in the run’s contents. The layout properties of this embedded object are specified using the VML syntax (§6.1).

**XML:** `w:object`.

**SDK candidates:** `Wordprocessing.EmbeddedObject`.

**Schema type declarations:** `CT_Object`.

**Referenced schema/base types:** `CT_Control`, `CT_PictureBase`, `ST_TwipsMeasure`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

**Child element references:** `control` (§2.3.3.3).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `dxaOrig` | `ST_TwipsMeasure` | optional | — |
| `dyaOrig` | `ST_TwipsMeasure` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-20"></a>

## 2.3.3.20 — pgNum (Page Number Block)

Source: [Part 4 §2.3.3.20, printed p. 263, PDF p. 1052](../../../OpenXmlSpec.pdf#page=1052).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a page number block at the current location in the run content. A page number block is a non-editable region of text which shall display the current page using ascending decimal numbers.

**XML:** `w:pgNum`.

**SDK candidates:** `Wordprocessing.PageNumber`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-21"></a>

## 2.3.3.21 — pict (VML Object)

Source: [Part 4 §2.3.3.21, printed p. 264, PDF p. 1053](../../../OpenXmlSpec.pdf#page=1053).

**Kind:** element. **Project status:** Explicitly rejected in the current layout path (code inspection only).

This element specifies that an object is located at this position in the run’s contents. The layout properties of this object are specified using the VML syntax (§6.1).

**XML:** `w:pict`.

**SDK candidates:** `Wordprocessing.Picture`, `Wordprocessing.PictureBulletBase`.

**Schema type declarations:** `CT_Picture`.

**Referenced schema/base types:** `CT_Control`, `CT_PictureBase`, `CT_Rel`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

**Child element references:** `control` (§2.3.3.2); `movie` (§2.3.3.17).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-22"></a>

## 2.3.3.22 — ptab (Absolute Position Tab Character)

Source: [Part 4 §2.3.3.22, printed p. 265, PDF p. 1054](../../../OpenXmlSpec.pdf#page=1054).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that an absolute position tab character shall be placed at the current location in the run content. An absolute position tab is a character which is used to advance the position on the current line of text when displaying this WordprocessingML content, using the following logic: Regardless of any number of custom tab stops defined using the tabs element (§2.3.1.38) , the absolute position tab character shall advance to the position specified by its alignment and relativeTo attributes. The resulting end position of the tab character shall not be affected by the addition of any custom tab …

**XML:** `w:ptab`.

**SDK candidates:** `Wordprocessing.PositionalTab`.

**Schema type declarations:** `CT_PTab`.

**Referenced schema/base types:** `ST_PTabAlignment`, `ST_PTabLeader`, `ST_PTabRelativeTo`.

**Parent contexts:** Parent Elements r (§7.1.2.87); r (§2.3.2.23).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `alignment` | `ST_PTabAlignment` | required | — |
| `relativeTo` | `ST_PTabRelativeTo` | required | — |
| `leader` | `ST_PTabLeader` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-23"></a>

## 2.3.3.23 — rt (Phonetic Guide Text)

Source: [Part 4 §2.3.3.23, printed p. 267, PDF p. 1056](../../../OpenXmlSpec.pdf#page=1056).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of the guide text within a phonetic guide at the current location in the document. The contents of the guide text run are specified in the child r element (§2.3.2.23).

**XML:** `w:rt`.

**SDK candidates:** `Wordprocessing.RubyContent`.

**Schema type declarations:** `CT_RubyContent`.

**Parent contexts:** ruby (§2.3.3.24).

**Child element references:** `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `r` (§2.3.2.23).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-24"></a>

## 2.3.3.24 — ruby (Phonetic Guide)

Source: [Part 4 §2.3.3.24, printed p. 268, PDF p. 1057](../../../OpenXmlSpec.pdf#page=1057).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a phonetic guide at the current location in the document. A phonetic guide (often called ruby text) is a run of content with base text which appears at the normal baseline location for text in this run, with phonetic guide text displayed above it in the document. The resulting construct is called a phonetic guide as it is typically used to map words in one language to another phonetically. The base text is stored in the rubyBase element (§2.3.3.26) and the guide text is stored in the rt element (§2.3.3.23).

**XML:** `w:ruby`.

**SDK candidates:** `Wordprocessing.Ruby`.

**Schema type declarations:** `CT_Ruby`.

**Referenced schema/base types:** `CT_RubyContent`, `CT_RubyPr`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

**Child element references:** `rt` (§2.3.3.23); `rubyBase` (§2.3.3.26); `rubyPr` (§2.3.3.27).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-25"></a>

## 2.3.3.25 — rubyAlign (Phonetic Guide Text Alignment)

Source: [Part 4 §2.3.3.25, printed p. 270, PDF p. 1059](../../../OpenXmlSpec.pdf#page=1059).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the alignment setting which shall be used to determine the placement of phonetic guide text with respect to the base text when this phonetic guide is displayed.

**XML:** `w:rubyAlign`.

**SDK candidates:** `Wordprocessing.RubyAlign`.

**Schema type declarations:** `CT_RubyAlign`.

**Referenced schema/base types:** `ST_RubyAlign`.

**Parent contexts:** rubyPr (§2.3.3.27).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_RubyAlign` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-26"></a>

## 2.3.3.26 — rubyBase (Phonetic Guide Base Text)

Source: [Part 4 §2.3.3.26, printed p. 271, PDF p. 1060](../../../OpenXmlSpec.pdf#page=1060).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of the base text within a phonetic guide at the current location in the document. The contents of the base text run are specified in the child r element (§2.3.2.23).

**XML:** `w:rubyBase`.

**SDK candidates:** `Wordprocessing.RubyBase`.

**Schema type declarations:** `CT_RubyContent`.

**Parent contexts:** ruby (§2.3.3.24).

**Child element references:** `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `r` (§2.3.2.23).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-27"></a>

## 2.3.3.27 — rubyPr (Phonetic Guide Properties)

Source: [Part 4 §2.3.3.27, printed p. 272, PDF p. 1061](../../../OpenXmlSpec.pdf#page=1061).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a set of properties which determine the behavior and appearance of a phonetic guide within the document.

**XML:** `w:rubyPr`.

**SDK candidates:** `Wordprocessing.RubyProperties`.

**Schema type declarations:** `CT_RubyPr`.

**Referenced schema/base types:** `CT_HpsMeasure`, `CT_Lang`, `CT_OnOff`, `CT_RubyAlign`.

**Parent contexts:** ruby (§2.3.3.24).

**Child element references:** `dirty` (§2.3.3.8); `hps` (§2.3.3.10); `hpsBaseText` (§2.3.3.11); `hpsRaise` (§2.3.3.12); `lid` (§2.3.3.14); `rubyAlign` (§2.3.3.25).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-28"></a>

## 2.3.3.28 — softHyphen (Optional Hyphen Character)

Source: [Part 4 §2.3.3.28, printed p. 273, PDF p. 1062](../../../OpenXmlSpec.pdf#page=1062).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that an optional hyphen character shall be placed at the current location in the run content. An optional hyphen is a character which may be used as a valid line breaking character for the current line of text when displaying this WordprocessingML content, using the following logic:  When this character is not the character which is used to break the line, then it shall not change the normal display of text (it shall have zero width)  When this character is the character used to break the line, it shall display using the hyphen-minus character within …

**XML:** `w:softHyphen`.

**SDK candidates:** `Wordprocessing.SoftHyphen`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-29"></a>

## 2.3.3.29 — sym (Symbol Character)

Source: [Part 4 §2.3.3.29, printed p. 274, PDF p. 1063](../../../OpenXmlSpec.pdf#page=1063).

**Kind:** element. **Project status:** Explicitly rejected in the current layout path (code inspection only).

This element specifies the presence of a symbol character at the current location in the run’s content. A symbol character is a special character within a run’s content which does not use any of the run fonts specified in the rFonts element (§2.3.2.24) (or by the style hierarchy). Instead, this character shall be determined by pulling the character with the hexadecimal value specified in the char attribute from the font specified in the font attribute.

**XML:** `w:sym`.

**SDK candidates:** `Wordprocessing.SymbolChar`.

**Schema type declarations:** `CT_Sym`.

**Referenced schema/base types:** `ST_ShortHexNumber`, `ST_String`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `font` | `ST_String` | not stated | — |
| `char` | `ST_ShortHexNumber` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-30"></a>

## 2.3.3.30 — t (Text)

Source: [Part 4 §2.3.3.30, printed p. 276, PDF p. 1065](../../../OpenXmlSpec.pdf#page=1065).

**Kind:** element. **Project status:** Partial (code inspection only): a basic path exists; check context, inheritance, units, and documented limitations before marking complete.

This element specifies that this run contains literal text which shall be displayed in the document. The t element shall be used for all text runs which is not:  Part of a region of text that is contained in a deleted region using the del element (§2.13.5.12)  Part of a region of text that is contained within a field code

**XML:** `w:t`.

**SDK candidates:** `Wordprocessing.Text`.

**Schema type declarations:** `CT_Text`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `xml:space` | `reference/inline` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-31"></a>

## 2.3.3.31 — tab (Tab Character)

Source: [Part 4 §2.3.3.31, printed p. 277, PDF p. 1066](../../../OpenXmlSpec.pdf#page=1066).

**Kind:** element. **Project status:** Partial (code inspection only): a basic path exists; check context, inheritance, units, and documented limitations before marking complete.

This element specifies that a tab character shall be placed at the current location in the run content. An tab is a character which is used to advance the position on the current line of text when displaying this WordprocessingML content, using the following logic:  When there are one or more custom tab stops defined using the tabs element (§2.3.1.38) , then the tab character shall advance to the next custom tab stop location which is further along than the starting location of the tab  When there are no custom tab stops which are further than the current …

**XML:** `w:tab`.

**SDK candidates:** `Wordprocessing.TabChar`, `Wordprocessing.TabStop`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-32"></a>

## 2.3.3.32 — yearLong (Date Block - Long Year Format)

Source: [Part 4 §2.3.3.32, printed p. 278, PDF p. 1067](../../../OpenXmlSpec.pdf#page=1067).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a date block at the current location in the run content. A date block is a non-editable region of text which shall display the current date filtered through the specified date picture (see following paragraphs).

**XML:** `w:yearLong`.

**SDK candidates:** `Wordprocessing.YearLong`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-3-3-33"></a>

## 2.3.3.33 — yearShort (Date Block - Short Year Format)

Source: [Part 4 §2.3.3.33, printed p. 279, PDF p. 1068](../../../OpenXmlSpec.pdf#page=1068).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a date block at the current location in the run content. A date block is a non-editable region of text which shall display the current date filtered through the specified date picture (see following paragraphs).

**XML:** `w:yearShort`.

**SDK candidates:** `Wordprocessing.YearShort`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
