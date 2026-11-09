# 2.7.7 — Paragraph Styles

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.7.7. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Resolve relationships and inherited definitions before layout. Preserve IDs and references; detect cycles and missing targets. These definitions normally affect formatting or generated content rather than becoming independent visible blocks.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.7.7](#s-2-7-7) | Paragraph Styles | topic |
| [2.7.7.1](#s-2-7-7-1) | Numbering in Paragraph Styles | topic |
| [2.7.7.2](#s-2-7-7-2) | pPr (Style Paragraph Properties) | element |

<a id="s-2-7-7"></a>

## 2.7.7 — Paragraph Styles

Source: [Part 4 §2.7.7, printed p. 728, PDF p. 1517](../../../OpenXmlSpec.pdf#page=1517).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Paragraph styles are styles which apply to the contents of an entire paragraph as well as the paragraph mark. This definition implies that the style can define both character properties (properties which apply to text within the document) as well as paragraph properties (properties which apply to the positioning and appearance of the paragraph). Paragraph styles cannot be referenced by runs within a document; they must be referenced by the pStyle element (§2.3.1.27) within a paragraph’s paragraph properties element. A paragraph style has three defining type-specific characteristics:  The type attribute on the style has a value of paragraph, which …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-7-1"></a>

## 2.7.7.1 — Numbering in Paragraph Styles

Source: [Part 4 §2.7.7.1, printed p. 730, PDF p. 1519](../../../OpenXmlSpec.pdf#page=1519).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

When a paragraph style references a numbering definition and level which shall also be applied, that reference shall be done in a way slightly different from the typical numbering reference as follows:  When a numbering reference is created as direct formatting, that reference consists of a reference to the numbering definition instance + a numbering level

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-7-2"></a>

## 2.7.7.2 — pPr (Style Paragraph Properties)

Source: [Part 4 §2.7.7.2, printed p. 731, PDF p. 1520](../../../OpenXmlSpec.pdf#page=1520).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of paragraph properties which shall be applied to the paragraph.

**XML:** `w:pPr`.

**SDK candidates:** `Wordprocessing.ParagraphProperties`, `Wordprocessing.ParagraphPropertiesBaseStyle`, `Wordprocessing.ParagraphPropertiesExtended`, `Wordprocessing.PreviousParagraphProperties`, `Wordprocessing.StyleParagraphProperties`.

**Schema type declarations:** `CT_PPr`.

**Referenced schema/base types:** `CT_PPrBase`, `CT_PPrChange`, `CT_ParaRPr`, `CT_SectPr`.

**Parent contexts:** style (§2.7.3.17).

**Child element references:** `adjustRightInd` (§2.3.1.1); `autoSpaceDE` (§2.3.1.2); `autoSpaceDN` (§2.3.1.3); `bidi` (§2.3.1.6); `cnfStyle` (§2.3.1.8); `contextualSpacing` (§2.3.1.9); `divId` (§2.3.1.10); `framePr` (§2.3.1.11); `ind` (§2.3.1.12); `jc` (§2.3.1.13); `keepLines` (§2.3.1.14); `keepNext` (§2.3.1.15); `kinsoku` (§2.3.1.16); `mirrorIndents` (§2.3.1.18); `numPr` (§2.3.1.19); `outlineLvl` (§2.3.1.20); `overflowPunct` (§2.3.1.21); `pageBreakBefore` (§2.3.1.23); `pBdr` (§2.3.1.24); `pPrChange` (§2.13.5.31); `pStyle` (§2.3.1.27); `rPr` (§2.3.1.29); `sectPr` (§2.6.19); `shd` (§2.3.1.31); `snapToGrid` (§2.3.1.32); `spacing` (§2.3.1.33); `suppressAutoHyphens` (§2.3.1.34); `suppressLineNumbers` (§2.3.1.35); `suppressOverlap` (§2.3.1.36); `tabs` (§2.3.1.38); `textAlignment` (§2.3.1.39); `textboxTightWrap` (§2.3.1.40); `textDirection` (§2.3.1.41); `topLinePunct` (§2.3.1.43); `widowControl` (§2.3.1.44); `wordWrap` (§2.3.1.45).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
