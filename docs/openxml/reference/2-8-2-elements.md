# 2.8.2 — Elements

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.8.2. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Resolve relationships and inherited definitions before layout. Preserve IDs and references; detect cycles and missing targets. These definitions normally affect formatting or generated content rather than becoming independent visible blocks.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.8.2](#s-2-8-2) | Elements | topic |
| [2.8.2.1](#s-2-8-2-1) | altName (Alternate Names for Font) | element |
| [2.8.2.2](#s-2-8-2-2) | charset (Character Set Supported By Font) | element |
| [2.8.2.3](#s-2-8-2-3) | embedBold (Bold Style Font Style Embedding) | element |
| [2.8.2.4](#s-2-8-2-4) | embedBoldItalic (Bold Italic Font Style Embedding) | element |
| [2.8.2.5](#s-2-8-2-5) | embedItalic (Italic Font Style Embedding) | element |
| [2.8.2.6](#s-2-8-2-6) | embedRegular (Regular Font Style Embedding) | element |
| [2.8.2.7](#s-2-8-2-7) | embedSystemFonts (Embed Common System Fonts) | element |
| [2.8.2.8](#s-2-8-2-8) | embedTrueTypeFonts (Embed TrueType Fonts) | element |
| [2.8.2.9](#s-2-8-2-9) | family (Font Family) | element |
| [2.8.2.10](#s-2-8-2-10) | font (Properties for a Single Font) | element |
| [2.8.2.11](#s-2-8-2-11) | fonts (Font Table Root Element) | element |
| [2.8.2.12](#s-2-8-2-12) | notTrueType (Raster or Vector Font) | element |
| [2.8.2.13](#s-2-8-2-13) | panose1 (Pansose-1 Typeface Classification Number) | element |
| [2.8.2.14](#s-2-8-2-14) | pitch (Font Pitch) | element |
| [2.8.2.15](#s-2-8-2-15) | saveSubsetFonts (Subset Fonts When Embedding) | element |
| [2.8.2.16](#s-2-8-2-16) | sig (Supported Unicode Subranges and Code Pages) | element |

<a id="s-2-8-2"></a>

## 2.8.2 — Elements

Source: [Part 4 §2.8.2, printed p. 738, PDF p. 1527](../../../OpenXmlSpec.pdf#page=1527).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

The following elements comprise the content of the font table:

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-8-2-1"></a>

## 2.8.2.1 — altName (Alternate Names for Font)

Source: [Part 4 §2.8.2.1, printed p. 738, PDF p. 1527](../../../OpenXmlSpec.pdf#page=1527).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a set of alternative names which may be used to locate the font specified by the parent element. This set of alternative names is stored in a comma-delimited list, with all adjacent commas ignored (i.e. a value of Name A, Name B is equivalent to Name A,,,,,,,,, Name B). When an application cannot locate a font using the primary name stored on the font attribute of the font element (§2.8.2.10), it should use each alternate name in term to attempt to locate the font, and use the first font for which is locates a match. If this …

**XML:** `w:altName`.

**SDK candidates:** `Wordprocessing.AltName`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** font (§2.8.2.10).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-8-2-2"></a>

## 2.8.2.2 — charset (Character Set Supported By Font)

Source: [Part 4 §2.8.2.2, printed p. 739, PDF p. 1528](../../../OpenXmlSpec.pdf#page=1528).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the character set which is supported by the parent font. This information may be used as defined in font substitution logic to locate an appropriate substitute font when this font is not available. This information is determined by querying the font when present and shall not be modified when the font is not available. The value of this element shall be interpreted as follows: Value Description 0x00 Specifies the ANSI character set. 0x01 Specifies the default character set. 0x02 Specifies the Symbol character set. 0x4D Specifies a Macintosh (Standard Roman) character set. 0x80 Specifies the JIS character …

**XML:** `w:charset`.

**SDK candidates:** `Wordprocessing.FontCharSet`.

**Schema type declarations:** `CT_UcharHexNumber`.

**Referenced schema/base types:** `ST_UcharHexNumber`.

**Parent contexts:** font (§2.8.2.10).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_UcharHexNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-8-2-3"></a>

## 2.8.2.3 — embedBold (Bold Style Font Style Embedding)

Source: [Part 4 §2.8.2.3, printed p. 741, PDF p. 1530](../../../OpenXmlSpec.pdf#page=1530).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies information about the embedded font storage for the bold form of a font, when it is embedded. This form is used when bold is applied to a text run. If this element is omitted, then no bold form of the font is stored in the document. The relationship targeted by the id attribute must be of the embedded font type, or the document shall be considered to be invalid.

**XML:** `w:embedBold`.

**SDK candidates:** `Wordprocessing.EmbedBoldFont`.

**Schema type declarations:** `CT_FontRel`.

**Referenced schema/base types:** `CT_Rel`, `ST_Guid`, `ST_OnOff`.

**Parent contexts:** font (§2.8.2.10).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `fontKey` | `ST_Guid` | not stated | — |
| `subsetted` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-8-2-4"></a>

## 2.8.2.4 — embedBoldItalic (Bold Italic Font Style Embedding)

Source: [Part 4 §2.8.2.4, printed p. 743, PDF p. 1532](../../../OpenXmlSpec.pdf#page=1532).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies information about the embedded font storage for the bold italic form of a font, when it is embedded. This form is used when bold and italics are applied to a text run. If this element is omitted, then no bold italic form of the font is stored in the document.

**XML:** `w:embedBoldItalic`.

**SDK candidates:** `Wordprocessing.EmbedBoldItalicFont`.

**Schema type declarations:** `CT_FontRel`.

**Referenced schema/base types:** `CT_Rel`, `ST_Guid`, `ST_OnOff`.

**Parent contexts:** font (§2.8.2.10).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `fontKey` | `ST_Guid` | not stated | — |
| `subsetted` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-8-2-5"></a>

## 2.8.2.5 — embedItalic (Italic Font Style Embedding)

Source: [Part 4 §2.8.2.5, printed p. 745, PDF p. 1534](../../../OpenXmlSpec.pdf#page=1534).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies information about the embedded font storage for the italic form of a font, when it is embedded. This form is used when italics are applied to a text run. If this element is omitted, then no italic form of the font is stored in the document.

**XML:** `w:embedItalic`.

**SDK candidates:** `Wordprocessing.EmbedItalicFont`.

**Schema type declarations:** `CT_FontRel`.

**Referenced schema/base types:** `CT_Rel`, `ST_Guid`, `ST_OnOff`.

**Parent contexts:** font (§2.8.2.10).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `fontKey` | `ST_Guid` | not stated | — |
| `subsetted` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-8-2-6"></a>

## 2.8.2.6 — embedRegular (Regular Font Style Embedding)

Source: [Part 4 §2.8.2.6, printed p. 747, PDF p. 1536](../../../OpenXmlSpec.pdf#page=1536).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies information about the embedded font storage for the regular form of a font, when it is embedded. This form is used when neither bold nor italics is applied to a text run. If this element is omitted, then no regular form of the font is stored in the document.

**XML:** `w:embedRegular`.

**SDK candidates:** `Wordprocessing.EmbedRegularFont`.

**Schema type declarations:** `CT_FontRel`.

**Referenced schema/base types:** `CT_Rel`, `ST_Guid`, `ST_OnOff`.

**Parent contexts:** font (§2.8.2.10).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `fontKey` | `ST_Guid` | not stated | — |
| `subsetted` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-8-2-7"></a>

## 2.8.2.7 — embedSystemFonts (Embed Common System Fonts)

Source: [Part 4 §2.8.2.7, printed p. 749, PDF p. 1538](../../../OpenXmlSpec.pdf#page=1538).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that applications shall embed common system fonts when they are in use and font embedding is enabled for this document using the embedTrueTypeFonts element (§2.8.2.8). Common system fonts refer to a set of fonts which are typically always present on a machine, and are not defined by this Office Open XML Standard. If this element is omitted, then the set of fonts defined as common system fonts should not be embedded in the current document when font embedded is turned on. If the embedTrueTypeFonts element is omitted or false, then this setting has no effect.

**XML:** `w:embedSystemFonts`.

**SDK candidates:** `Wordprocessing.EmbedSystemFonts`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-8-2-8"></a>

## 2.8.2.8 — embedTrueTypeFonts (Embed TrueType Fonts)

Source: [Part 4 §2.8.2.8, printed p. 750, PDF p. 1539](../../../OpenXmlSpec.pdf#page=1539).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that applications shall embed the fonts in use in this document when it is saved. These fonts shall be embedded subject to the algorithm specified in §2.8.1. If this element is omitted, then fonts in use should not be embedded in the current document.

**XML:** `w:embedTrueTypeFonts`.

**SDK candidates:** `Wordprocessing.EmbedTrueTypeFonts`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-8-2-9"></a>

## 2.8.2.9 — family (Font Family)

Source: [Part 4 §2.8.2.9, printed p. 751, PDF p. 1540](../../../OpenXmlSpec.pdf#page=1540).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the font family of the current font. This information may be used as defined in font substitution logic to locate an appropriate substitute font when this font is not available. This information is determined by querying the font when present and shall not be modified when the font is not available. If this element is omitted, then its value shall be assumed to be auto.

**XML:** `w:family`.

**SDK candidates:** `Wordprocessing.FontFamily`.

**Schema type declarations:** `CT_FontFamily`.

**Referenced schema/base types:** `ST_FontFamily`.

**Parent contexts:** font (§2.8.2.10).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_FontFamily` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-8-2-10"></a>

## 2.8.2.10 — font (Properties for a Single Font)

Source: [Part 4 §2.8.2.10, printed p. 752, PDF p. 1541](../../../OpenXmlSpec.pdf#page=1541).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the properties for one of the fonts used in this document. A font element shall be written out for each font face used in the document, and includes:  The name of the font as used in the document's stories  (optionally) Font metrics allowing other applications to locate appropriate substitute fonts as needed  (optionally) Embedded forms of the font

**XML:** `w:font`.

**SDK candidates:** `Wordprocessing.Font`.

**Schema type declarations:** `CT_Font`.

**Referenced schema/base types:** `CT_FontFamily`, `CT_FontRel`, `CT_FontSig`, `CT_OnOff`, `CT_Panose`, `CT_Pitch`, `CT_String`, `CT_UcharHexNumber`, `ST_String`.

**Parent contexts:** fonts (§2.8.2.11).

**Child element references:** `altName` (§2.8.2.1); `charset` (§2.8.2.2); `embedBold` (§2.8.2.3); `embedBoldItalic` (§2.8.2.4); `embedItalic` (§2.8.2.5); `embedRegular` (§2.8.2.6); `family` (§2.8.2.9); `notTrueType` (§2.8.2.12); `panose1` (§2.8.2.13); `pitch` (§2.8.2.14); `sig` (§2.8.2.16).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `name` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-8-2-11"></a>

## 2.8.2.11 — fonts (Font Table Root Element)

Source: [Part 4 §2.8.2.11, printed p. 754, PDF p. 1543](../../../OpenXmlSpec.pdf#page=1543).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the root element for a font table part within a WordprocessingML document, and specifies information about the fonts used in this document, each contained within a child font element.

**XML:** `w:fonts`.

**SDK candidates:** `Wordprocessing.Fonts`.

**Schema type declarations:** `CT_FontsList`.

**Referenced schema/base types:** `CT_Font`.

**Parent contexts:** Root element of WordprocessingML Font Table part.

**Child element references:** `font` (§2.8.2.10).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-8-2-12"></a>

## 2.8.2.12 — notTrueType (Raster or Vector Font)

Source: [Part 4 §2.8.2.12, printed p. 755, PDF p. 1544](../../../OpenXmlSpec.pdf#page=1544).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that this font is not a TrueType or OpenType font, but is rather a raster or vector font. This information may be used as defined in font substitution logic to locate an appropriate substitute font when this font is not available. This information is determined by querying the font when present and shall not be modified when the font is not available. If this element is omitted, then the font shall be assumed to be a TrueType or OpenType font.

**XML:** `w:notTrueType`.

**SDK candidates:** `Wordprocessing.NotTrueType`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** font (§2.8.2.10).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-8-2-13"></a>

## 2.8.2.13 — panose1 (Pansose-1 Typeface Classification Number)

Source: [Part 4 §2.8.2.13, printed p. 756, PDF p. 1545](../../../OpenXmlSpec.pdf#page=1545).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the Panose-1 classification number for the current font using the PANOSE Classification Guide, Version 1.2. This information may be used as defined in font substitution logic to locate an appropriate substitute font when this font is not available. This information is determined by querying the font when present and shall not be modified when the font is not available. If this element is omitted, then no Panose-1 information is available.

**XML:** `w:panose1`.

**SDK candidates:** `Wordprocessing.Panose1Number`.

**Schema type declarations:** `CT_Panose`.

**Referenced schema/base types:** `ST_Panose`.

**Parent contexts:** font (§2.8.2.10).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Panose` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-8-2-14"></a>

## 2.8.2.14 — pitch (Font Pitch)

Source: [Part 4 §2.8.2.14, printed p. 757, PDF p. 1546](../../../OpenXmlSpec.pdf#page=1546).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the font pitch of the current font. This information may be used as defined in font substitution logic to locate an appropriate substitute font when this font is not available. This information is determined by querying the font when present and shall not be modified when the font is not available. If this element is omitted, then its value shall be assumed to be default.

**XML:** `w:pitch`.

**SDK candidates:** `Wordprocessing.Pitch`.

**Schema type declarations:** `CT_Pitch`.

**Referenced schema/base types:** `ST_Pitch`.

**Parent contexts:** font (§2.8.2.10).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Pitch` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-8-2-15"></a>

## 2.8.2.15 — saveSubsetFonts (Subset Fonts When Embedding)

Source: [Part 4 §2.8.2.15, printed p. 757, PDF p. 1546](../../../OpenXmlSpec.pdf#page=1546).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that applications shall subset fonts when font embedding is enabled for this document using the embedTrueTypeFonts element (§2.8.2.8). Subsetting is a mechanism by which only the glyphs used in the contents of this WordprocessingML document are stored in an embedded font, in order to prevent the file from becoming unnecessarily large from the use of a small number of glyphs from a large embedded font. If this element is omitted, then the set of fonts should not be subsetted in the current document when font embedded is turned on. If the embedTrueTypeFonts element is omitted or false, …

**XML:** `w:saveSubsetFonts`.

**SDK candidates:** `Wordprocessing.SaveSubsetFonts`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-8-2-16"></a>

## 2.8.2.16 — sig (Supported Unicode Subranges and Code Pages)

Source: [Part 4 §2.8.2.16, printed p. 758, PDF p. 1547](../../../OpenXmlSpec.pdf#page=1547).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies information identifying the code pages and Unicode subranges for which the parent font provides glyphs. This information may be used as defined in font substitution logic to locate an appropriate substitute font when this font is not available. This information is determined by querying the font when present and shall not be modified when the font is not available. When storing Unicode subrange information, the appropriate bit in the bitfield shall only be set if the entire subrange is supported by that font. If this element is omitted, then no supported code page/Unicode subrange information is available.

**XML:** `w:sig`.

**SDK candidates:** `Wordprocessing.FontSignature`.

**Schema type declarations:** `CT_FontSig`.

**Referenced schema/base types:** `ST_LongHexNumber`.

**Parent contexts:** font (§2.8.2.10).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `usb0` | `ST_LongHexNumber` | required | — |
| `usb1` | `ST_LongHexNumber` | required | — |
| `usb2` | `ST_LongHexNumber` | required | — |
| `usb3` | `ST_LongHexNumber` | required | — |
| `csb0` | `ST_LongHexNumber` | required | — |
| `csb1` | `ST_LongHexNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
