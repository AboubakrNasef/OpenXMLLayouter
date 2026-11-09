# 2.7.4 — Document Defaults

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.7.4. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Resolve relationships and inherited definitions before layout. Preserve IDs and references; detect cycles and missing targets. These definitions normally affect formatting or generated content rather than becoming independent visible blocks.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.7.4](#s-2-7-4) | Document Defaults | topic |
| [2.7.4.1](#s-2-7-4-1) | docDefaults (Document Default Paragraph and Run Properties) | element |
| [2.7.4.2](#s-2-7-4-2) | pPr (Paragraph Properties) | element |
| [2.7.4.3](#s-2-7-4-3) | pPrDefault (Default Paragraph Properties) | element |
| [2.7.4.4](#s-2-7-4-4) | rPr (Run Properties) | element |
| [2.7.4.5](#s-2-7-4-5) | rPrDefault (Default Run Properties) | element |

<a id="s-2-7-4"></a>

## 2.7.4 — Document Defaults

Source: [Part 4 §2.7.4, printed p. 699, PDF p. 1488](../../../OpenXmlSpec.pdf#page=1488).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

The first formatting information which is applied to all regions of text in a WordprocessingML document when that document is displayed is the document defaults. The document defaults specify the default set of properties which shall be inherited by every paragraph and run of text within all stories of the current WordprocessingML document. If no other formatting information was referenced by that text, these properties would solely define the formatting of the resulting text.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-4-1"></a>

## 2.7.4.1 — docDefaults (Document Default Paragraph and Run Properties)

Source: [Part 4 §2.7.4.1, printed p. 700, PDF p. 1489](../../../OpenXmlSpec.pdf#page=1489).

**Kind:** element. **Project status:** Partial (code inspection only): defaults are read in the current visitor; full conformance is not verified.

This element specifies the set of default paragraph and run properties which shall be applied to every paragraph and run in the current WordprocessingML document. These properties are applied first in the style hierarchy; therefore they are superseded by any further conflicting formatting, but apply if no further formatting is present. If this element is omitted, then the document defaults shall be application-defined by the hosting application.

**XML:** `w:docDefaults`.

**SDK candidates:** `Wordprocessing.DocDefaults`.

**Schema type declarations:** `CT_DocDefaults`.

**Referenced schema/base types:** `CT_PPrDefault`, `CT_RPrDefault`.

**Parent contexts:** styles (§2.7.3.18).

**Child element references:** `pPrDefault` (§2.7.4.3); `rPrDefault` (§2.7.4.5).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-4-2"></a>

## 2.7.4.2 — pPr (Paragraph Properties)

Source: [Part 4 §2.7.4.2, printed p. 701, PDF p. 1490](../../../OpenXmlSpec.pdf#page=1490).

**Kind:** element. **Project status:** Partial (code inspection only): defaults are read in the current visitor; full conformance is not verified.

This element specifies the set of paragraph properties which comprise the default paragraph properties for the current WordprocessingML document. [Rationale: The reason that a pPr element is present within the pPrDefault element is to allow for easy repurposing of any set of paragraph properties within a WordprocessingML document - since the paragraph properties are always child elements of a single pPr element, that element can simply be relocated in its entirety to the desired new location without additional modifications. end rationale] If this element is omitted, then the default paragraph properties for the current document are non-existent (i.e. there are …

**XML:** `w:pPr`.

**SDK candidates:** `Wordprocessing.ParagraphProperties`, `Wordprocessing.ParagraphPropertiesBaseStyle`, `Wordprocessing.ParagraphPropertiesExtended`, `Wordprocessing.PreviousParagraphProperties`, `Wordprocessing.StyleParagraphProperties`.

**Schema type declarations:** `CT_PPr`.

**Referenced schema/base types:** `CT_PPrBase`, `CT_PPrChange`, `CT_ParaRPr`, `CT_SectPr`.

**Parent contexts:** pPrDefault (§2.7.4.3).

**Child element references:** `adjustRightInd` (§2.3.1.1); `autoSpaceDE` (§2.3.1.2); `autoSpaceDN` (§2.3.1.3); `bidi` (§2.3.1.6); `cnfStyle` (§2.3.1.8); `contextualSpacing` (§2.3.1.9); `divId` (§2.3.1.10); `framePr` (§2.3.1.11); `ind` (§2.3.1.12); `jc` (§2.3.1.13); `keepLines` (§2.3.1.14); `keepNext` (§2.3.1.15); `kinsoku` (§2.3.1.16); `mirrorIndents` (§2.3.1.18); `numPr` (§2.3.1.19); `outlineLvl` (§2.3.1.20); `overflowPunct` (§2.3.1.21); `pageBreakBefore` (§2.3.1.23); `pBdr` (§2.3.1.24); `pPrChange` (§2.13.5.31); `pStyle` (§2.3.1.27); `rPr` (§2.3.1.29); `sectPr` (§2.6.19); `shd` (§2.3.1.31); `snapToGrid` (§2.3.1.32); `spacing` (§2.3.1.33); `suppressAutoHyphens` (§2.3.1.34); `suppressLineNumbers` (§2.3.1.35); `suppressOverlap` (§2.3.1.36); `tabs` (§2.3.1.38); `textAlignment` (§2.3.1.39); `textboxTightWrap` (§2.3.1.40); `textDirection` (§2.3.1.41); `topLinePunct` (§2.3.1.43); `widowControl` (§2.3.1.44); `wordWrap` (§2.3.1.45).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-4-3"></a>

## 2.7.4.3 — pPrDefault (Default Paragraph Properties)

Source: [Part 4 §2.7.4.3, printed p. 703, PDF p. 1492](../../../OpenXmlSpec.pdf#page=1492).

**Kind:** element. **Project status:** Partial (code inspection only): defaults are read in the current visitor; full conformance is not verified.

This element specifies the presence of a set of default paragraph properties for the current document. The actual paragraph properties are stored within the pPr child element of the current element. If this element is omitted, then the default paragraph properties for the current document are non-existent (i.e. there are no default paragraph properties in the document, and the defaults are therefore application-defined).

**XML:** `w:pPrDefault`.

**SDK candidates:** `Wordprocessing.ParagraphPropertiesDefault`.

**Schema type declarations:** `CT_PPrDefault`.

**Referenced schema/base types:** `CT_PPr`.

**Parent contexts:** docDefaults (§2.7.4.1).

**Child element references:** `pPr` (§2.7.4.2).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-4-4"></a>

## 2.7.4.4 — rPr (Run Properties)

Source: [Part 4 §2.7.4.4, printed p. 704, PDF p. 1493](../../../OpenXmlSpec.pdf#page=1493).

**Kind:** element. **Project status:** Partial (code inspection only): defaults are read in the current visitor; full conformance is not verified.

This element specifies the set of run properties which comprise the default run properties for the current WordprocessingML document. [Rationale: The reason that an rPr element is present within the rPrDefault element is to allow for easy repurposing of any set of run properties within a WordprocessingML document - since the run properties are always child elements of a single rPr element, that element can simply be relocated in its entirety to the desired new location without additional modifications. end rationale] If this element is omitted, then the default run properties for the current document are non-existent (i.e. there are …

**XML:** `w:rPr`.

**SDK candidates:** `Wordprocessing.NumberingSymbolRunProperties`, `Wordprocessing.ParagraphMarkRunProperties`, `Wordprocessing.PreviousParagraphMarkRunProperties`, `Wordprocessing.PreviousRunProperties`, `Wordprocessing.RunProperties`, `Wordprocessing.RunPropertiesBaseStyle`, `Wordprocessing.StyleRunProperties`.

**Schema type declarations:** `CT_RPr`.

**Parent contexts:** rPrDefault (§2.7.4.5).

**Child element references:** `b` (§2.3.2.1); `bCs` (§2.3.2.2); `bdr` (§2.3.2.3); `caps` (§2.3.2.4); `color` (§2.3.2.5); `cs` (§2.3.2.6); `dstrike` (§2.3.2.7); `eastAsianLayout` (§2.3.2.8); `effect` (§2.3.2.9); `em` (§2.3.2.10); `emboss` (§2.3.2.11); `fitText` (§2.3.2.12); `highlight` (§2.3.2.13); `i` (§2.3.2.14); `iCs` (§2.3.2.15); `imprint` (§2.3.2.16); `kern` (§2.3.2.17); `lang` (§2.3.2.18); `noProof` (§2.3.2.19); `oMath` (§2.3.2.20); `outline` (§2.3.2.21); `position` (§2.3.2.22); `rFonts` (§2.3.2.24); `rPrChange` (§2.13.5.32); `rStyle` (§2.3.2.27); `rtl` (§2.3.2.28); `shadow` (§2.3.2.29); `shd` (§2.3.2.30); `smallCaps` (§2.3.2.31); `snapToGrid` (§2.3.2.32); `spacing` (§2.3.2.33); `specVanish` (§2.3.2.34); `strike` (§2.3.2.35); `sz` (§2.3.2.36); `szCs` (§2.3.2.37); `u` (§2.3.2.38); `vanish` (§2.3.2.39); `vertAlign` (§2.3.2.40); `w` (§2.3.2.41); `webHidden` (§2.3.2.42).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-4-5"></a>

## 2.7.4.5 — rPrDefault (Default Run Properties)

Source: [Part 4 §2.7.4.5, printed p. 706, PDF p. 1495](../../../OpenXmlSpec.pdf#page=1495).

**Kind:** element. **Project status:** Partial (code inspection only): defaults are read in the current visitor; full conformance is not verified.

This element specifies the presence of a set of default run properties for the current document. The actual run properties are stored within the rPr child element of the current element. If this element is omitted, then the default run properties for the current document are non-existent (i.e. there are no default run properties in the document, and the defaults are therefore application-defined).

**XML:** `w:rPrDefault`.

**SDK candidates:** `Wordprocessing.RunPropertiesDefault`.

**Schema type declarations:** `CT_RPrDefault`.

**Referenced schema/base types:** `CT_RPr`.

**Parent contexts:** docDefaults (§2.7.4.1).

**Child element references:** `rPr` (§2.7.4.4).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
