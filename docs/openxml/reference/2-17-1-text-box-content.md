# 2.17.1 — Text Box Content

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.17.1. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Decide whether this section changes visible layout, contributes a content container, or stores metadata/references. Preserve source context and avoid treating every XML node as a visible FlowElement.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.17.1](#s-2-17-1) | Text Box Content | topic |
| [2.17.1.1](#s-2-17-1-1) | txbxContent (Rich Text Box Content Container) | element |

<a id="s-2-17-1"></a>

## 2.17.1 — Text Box Content

Source: [Part 4 §2.17.1, printed p. 1615, PDF p. 2404](../../../OpenXmlSpec.pdf#page=2404).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

All VML-based drawing objects (except for connectors) support the addition of rich WordprocessingML content within their extents. When WordprocessingML contents have been added to a VML drawing object, the resulting text is contained within a text box. When WordprocessingML content is contained within a text box, it is allowed within the object by specifying the VML textbox element (§6.1.2.22), which contains within it a single txbxContent element that contains all of the desired WordprocessingML content.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-17-1-1"></a>

## 2.17.1.1 — txbxContent (Rich Text Box Content Container)

Source: [Part 4 §2.17.1.1, printed p. 1615, PDF p. 2404](../../../OpenXmlSpec.pdf#page=2404).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that its contents shall be any rich WordprocessingML content, and that this content is the rich contents of a drawing object defined using the Vector Markup Language (VML) syntax (§6.1). If this element contains within any of its contents any of the following content, then the document shall be considered non-conformant:  References to other WordprocessingML document stories (comments, footnotes, endnotes)  Additional txbxContent elements (as part of nested VML objects)

**XML:** `w:txbxContent`.

**SDK candidates:** `Wordprocessing.TextBoxContent`.

**Schema type declarations:** `CT_TxbxContent`.

**Parent contexts:** Parent Elements textbox (§6.1.2.22).

**Child element references:** `altChunk` (§2.17.3.1); `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.6); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `p` (§2.3.1.22); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `sdt` (§2.5.2.30); `tbl` (§2.4.36).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
