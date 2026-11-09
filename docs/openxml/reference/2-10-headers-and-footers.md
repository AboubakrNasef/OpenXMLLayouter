# 2.10 — Headers and Footers

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.10. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Introduce pages and section/story ownership first. Keep page-relative and document-relative coordinates distinct, then arrange the main story and dependent stories without overlap.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.10](#s-2-10) | Headers and Footers | topic |
| [2.10.1](#s-2-10-1) | evenAndOddHeaders (Different Even/Odd Page Headers and Footers) | element |
| [2.10.2](#s-2-10-2) | footerReference (Footer Reference) | element |
| [2.10.3](#s-2-10-3) | ftr (Footer) | element |
| [2.10.4](#s-2-10-4) | hdr (Header) | element |
| [2.10.5](#s-2-10-5) | headerReference (Header Reference) | element |
| [2.10.6](#s-2-10-6) | titlePg (Different First Page Headers and Footers) | element |

<a id="s-2-10"></a>

## 2.10 — Headers and Footers

Source: [Part 4 §2.10, printed p. 817, PDF p. 1606](../../../OpenXmlSpec.pdf#page=1606).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Headers and footers refer to text, graphics or data (such as page number, date, document title, and so on) that can appear at the top or bottom of each page in a WordprocessingML document. A header appears in the top margin (above the main document content on the page), while a footer appears in the bottom margin of a document page (below the main document content on the page). Since WordprocessingML is a flow-based format, headers and footers are applied by specifying the headers and footers for all pages in a particular section of a document. Within each section of …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-10-1"></a>

## 2.10.1 — evenAndOddHeaders (Different Even/Odd Page Headers and Footers)

Source: [Part 4 §2.10.1, printed p. 818, PDF p. 1607](../../../OpenXmlSpec.pdf#page=1607).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether sections in this document shall have different headers and footers for even and odd pages (an odd page header/footer and an even page header/footer). If the val attribute is set to true, then each section in the document shall use an odd page header for all odd numbered pages in the section, and an even page header for all even numbered pages in the section (counting each page in the section starting from one, regardless of the page numbering settings for the section). If the val attribute is set to false, then all pages in a …

**XML:** `w:evenAndOddHeaders`.

**SDK candidates:** `Wordprocessing.EvenAndOddHeaders`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-10-2"></a>

## 2.10.2 — footerReference (Footer Reference)

Source: [Part 4 §2.10.2, printed p. 819, PDF p. 1608](../../../OpenXmlSpec.pdf#page=1608).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a single footer which shall be associated with the current section in the document. This footer shall be referenced via the id attribute, which specifies an explicit relationship to the appropriate Footer part in the WordprocessingML package. If the relationship type of the relationship specified by this element is not http://schemas.openxmlformats.org/officeDocument/2006/footer, is not present, or does not have a TargetMode attribute value of Internal, then the document shall be considered non-conformant. Within each section of a document there may be up to three different types of footers:  First page footer  Odd page footer  Even …

**XML:** `w:footerReference`.

**SDK candidates:** `Wordprocessing.FooterReference`.

**Schema type declarations:** `CT_HdrFtrRef`.

**Referenced schema/base types:** `CT_Rel`, `ST_HdrFtr`.

**Parent contexts:** sectPr (§2.6.18); sectPr (§2.6.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `type` | `ST_HdrFtr` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-10-3"></a>

## 2.10.3 — ftr (Footer)

Source: [Part 4 §2.10.3, printed p. 822, PDF p. 1611](../../../OpenXmlSpec.pdf#page=1611).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the content for a single footer for use within one or more sections of a WordprocessingML document. Within the ftr element, the content of the element is similar to the content of the body (§2.2.2) element, and contains what is referred to as block-level markup - markup which can exist as a sibling element to paragraphs in a WordprocessingML document.

**XML:** `w:ftr`.

**SDK candidates:** `Wordprocessing.Footer`.

**Schema type declarations:** `CT_HdrFtr`.

**Parent contexts:** Root element of WordprocessingML Footer part.

**Child element references:** `altChunk` (§2.17.3.1); `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.6); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `p` (§2.3.1.22); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `sdt` (§2.5.2.30); `tbl` (§2.4.36).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-10-4"></a>

## 2.10.4 — hdr (Header)

Source: [Part 4 §2.10.4, printed p. 825, PDF p. 1614](../../../OpenXmlSpec.pdf#page=1614).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the content for a single header for use within one or more sections of a WordprocessingML document. Within the hdr element, the content of the element is similar to the content of the body (§2.2.2) element, and contains what is referred to as block-level markup - markup which can exist as a sibling element to paragraphs in a WordprocessingML document.

**XML:** `w:hdr`.

**SDK candidates:** `Wordprocessing.Header`.

**Schema type declarations:** `CT_HdrFtr`.

**Parent contexts:** Root element of WordprocessingML Header part.

**Child element references:** `altChunk` (§2.17.3.1); `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.6); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `p` (§2.3.1.22); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `sdt` (§2.5.2.30); `tbl` (§2.4.36).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-10-5"></a>

## 2.10.5 — headerReference (Header Reference)

Source: [Part 4 §2.10.5, printed p. 828, PDF p. 1617](../../../OpenXmlSpec.pdf#page=1617).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a single header which shall be associated with the current section in the document. This header shall be referenced via the id attribute, which specifies an explicit relationship to the appropriate Header part in the WordprocessingML package. If the relationship type of the relationship specified by this element is not http://schemas.openxmlformats.org/officeDocument/2006/header, is not present, or does not have a TargetMode attribute value of Internal, then the document shall be considered non-conformant. Within each section of a document there may be up to three different types of headers:  First page header  Odd page header  Even …

**XML:** `w:headerReference`.

**SDK candidates:** `Wordprocessing.HeaderReference`.

**Schema type declarations:** `CT_HdrFtrRef`.

**Referenced schema/base types:** `CT_Rel`, `ST_HdrFtr`.

**Parent contexts:** sectPr (§2.6.18); sectPr (§2.6.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `type` | `ST_HdrFtr` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-10-6"></a>

## 2.10.6 — titlePg (Different First Page Headers and Footers)

Source: [Part 4 §2.10.6, printed p. 832, PDF p. 1621](../../../OpenXmlSpec.pdf#page=1621).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether the parent section in this document shall have a different header and footer for its first page. If the val attribute is set to true, then the parent section in the document shall use a first page header for the first page in the section. If the val attribute is set to false, then the first page in the parent section shall use the odd page header. This setting does not affect the presence of even and odd page header on all sections, which is specified using the evenAndOddHeaders element (§2.10.1). If this element is set …

**XML:** `w:titlePg`.

**SDK candidates:** `Wordprocessing.TitlePage`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** sectPr (§2.6.17); sectPr (§2.6.18); sectPr (§2.6.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
