# 2.2 — Main Document Story

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.2. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Decide whether this section changes visible layout, contributes a content container, or stores metadata/references. Preserve source context and avoid treating every XML node as a visible FlowElement.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.2](#s-2-2) | Main Document Story | topic |
| [2.2.1](#s-2-2-1) | background (Document Background) | element |
| [2.2.2](#s-2-2-2) | body (Document Body) | element |
| [2.2.3](#s-2-2-3) | document (Document) | element |

<a id="s-2-2"></a>

## 2.2 — Main Document Story

Source: [Part 4 §2.2, printed p. 26, PDF p. 815](../../../OpenXmlSpec.pdf#page=815).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

A WordprocessingML document consists of a compilation of two types of information:  Properties

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-2-1"></a>

## 2.2.1 — background (Document Background)

Source: [Part 4 §2.2.1, printed p. 27, PDF p. 816](../../../OpenXmlSpec.pdf#page=816).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the background information for this document. This background shall be displayed on all pages of the document, behind all other document content. The child elements of the background element are in the Vector Markup Language (VML) namespace, which allows any valid VML effect to be applied to the document's background. For solid color fill backgrounds, however, the attributes on this element allow for the specification of use of any valid RGB or theme color value (the latter a reference to the document's themes part).

**XML:** `w:background`.

**SDK candidates:** `Wordprocessing.DocumentBackground`.

**Schema type declarations:** `CT_Background`.

**Referenced schema/base types:** `CT_PictureBase`, `ST_HexColor`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** document (§2.2.3); glossaryDocument (§2.12.10).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `color` | `ST_HexColor` | optional | — |
| `themeColor` | `ST_ThemeColor` | optional | — |
| `themeTint` | `ST_UcharHexNumber` | optional | — |
| `themeShade` | `ST_UcharHexNumber` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-2-2"></a>

## 2.2.2 — body (Document Body)

Source: [Part 4 §2.2.2, printed p. 31, PDF p. 820](../../../OpenXmlSpec.pdf#page=820).

**Kind:** element. **Project status:** Partial (code inspection only): Main body traversal exists; other stories are not collected.

This element specifies the contents of the body of the document - the main document editing surface. The document body contains what is referred to as block-level markup - markup which can exist as a sibling element to paragraphs in a WordprocessingML document.

**XML:** `w:body`.

**SDK candidates:** `Wordprocessing.Body`.

**Schema type declarations:** `CT_Body`.

**Referenced schema/base types:** `CT_SectPr`.

**Parent contexts:** document (§2.2.3).

**Child element references:** `altChunk` (§2.17.3.1); `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.6); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `p` (§2.3.1.22); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `sdt` (§2.5.2.30); `sectPr` (§2.6.18); `tbl` (§2.4.36).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-2-3"></a>

## 2.2.3 — document (Document)

Source: [Part 4 §2.2.3, printed p. 33, PDF p. 822](../../../OpenXmlSpec.pdf#page=822).

**Kind:** element. **Project status:** Partial (code inspection only): Main part is opened; background and full story relationships are not resolved.

This element specifies the contents of a main document part in a WordprocessingML document.

**XML:** `w:document`.

**SDK candidates:** `Wordprocessing.Document`.

**Schema type declarations:** `CT_Document`.

**Referenced schema/base types:** `CT_Body`, `CT_DocumentBase`.

**Parent contexts:** Root element of WordprocessingML Main Document part.

**Child element references:** `background` (§2.2.1); `body` (§2.2.2).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
