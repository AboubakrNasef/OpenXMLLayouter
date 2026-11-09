# 2.7 — Styles

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.7. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Resolve relationships and inherited definitions before layout. Preserve IDs and references; detect cycles and missing targets. These definitions normally affect formatting or generated content rather than becoming independent visible blocks.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Subfamilies

- [2.7.1 — Style Inheritance](2-7-1-style-inheritance.md)
- [2.7.2 — Style Hierarchy](2-7-2-style-hierarchy.md)
- [2.7.3 — General Style Properties](2-7-3-general-style-properties.md)
- [2.7.4 — Document Defaults](2-7-4-document-defaults.md)
- [2.7.5 — Table Styles](2-7-5-table-styles.md)
- [2.7.6 — Numbering Styles](2-7-6-numbering-styles.md)
- [2.7.7 — Paragraph Styles](2-7-7-paragraph-styles.md)

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.7](#s-2-7) | Styles | topic |
| [2.7.8](#s-2-7-8) | Run (Character) Styles | element |
| [2.7.8.1](#s-2-7-8-1) | rPr (Run Properties) | element |

<a id="s-2-7"></a>

## 2.7 — Styles

Source: [Part 4 §2.7, printed p. 659, PDF p. 1448](../../../OpenXmlSpec.pdf#page=1448).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Within a WordprocessingML file, styles are predefined sets of table, numbering, paragraph, and/or character properties which can be applied to text within the document. This allows the formatting properties to be stored and managed independently from the content, allowing the look of document content to be changed in a single location (e.g. the look of all first-level headings is changed by changing the style with styleId Heading1 rather than looking for and changing each paragraph in the document).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-8"></a>

## 2.7.8 — Run (Character) Styles

Source: [Part 4 §2.7.8, printed p. 733, PDF p. 1522](../../../OpenXmlSpec.pdf#page=1522).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Character styles are styles which apply to the contents of one or more runs of text within a document’s contents. This definition implies that the style can only define character properties (properties which apply to text within a paragraph) because it cannot be applied to paragraphs. Character styles can only be referenced by runs within a document, and they must be referenced by the rStyle element within a run’s run properties element. A character style has two defining type-specific characteristics:  The type attribute on the style has a value of character, which indicates that the following style definition is …

**XML:** `w:Run`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-8-1"></a>

## 2.7.8.1 — rPr (Run Properties)

Source: [Part 4 §2.7.8.1, printed p. 734, PDF p. 1523](../../../OpenXmlSpec.pdf#page=1523).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of run properties which shall be applied to the run.

**XML:** `w:rPr`.

**SDK candidates:** `Wordprocessing.NumberingSymbolRunProperties`, `Wordprocessing.ParagraphMarkRunProperties`, `Wordprocessing.PreviousParagraphMarkRunProperties`, `Wordprocessing.PreviousRunProperties`, `Wordprocessing.RunProperties`, `Wordprocessing.RunPropertiesBaseStyle`, `Wordprocessing.StyleRunProperties`.

**Schema type declarations:** `CT_RPr`.

**Parent contexts:** style (§2.7.3.17).

**Child element references:** `b` (§2.3.2.1); `bCs` (§2.3.2.2); `bdr` (§2.3.2.3); `caps` (§2.3.2.4); `color` (§2.3.2.5); `cs` (§2.3.2.6); `dstrike` (§2.3.2.7); `eastAsianLayout` (§2.3.2.8); `effect` (§2.3.2.9); `em` (§2.3.2.10); `emboss` (§2.3.2.11); `fitText` (§2.3.2.12); `highlight` (§2.3.2.13); `i` (§2.3.2.14); `iCs` (§2.3.2.15); `imprint` (§2.3.2.16); `kern` (§2.3.2.17); `lang` (§2.3.2.18); `noProof` (§2.3.2.19); `oMath` (§2.3.2.20); `outline` (§2.3.2.21); `position` (§2.3.2.22); `rFonts` (§2.3.2.24); `rPrChange` (§2.13.5.32); `rStyle` (§2.3.2.27); `rtl` (§2.3.2.28); `shadow` (§2.3.2.29); `shd` (§2.3.2.30); `smallCaps` (§2.3.2.31); `snapToGrid` (§2.3.2.32); `spacing` (§2.3.2.33); `specVanish` (§2.3.2.34); `strike` (§2.3.2.35); `sz` (§2.3.2.36); `szCs` (§2.3.2.37); `u` (§2.3.2.38); `vanish` (§2.3.2.39); `vertAlign` (§2.3.2.40); `w` (§2.3.2.41); `webHidden` (§2.3.2.42).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
