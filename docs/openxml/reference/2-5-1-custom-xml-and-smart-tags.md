# 2.5.1 — Custom XML and Smart Tags

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.5.1. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Decide whether this section changes visible layout, contributes a content container, or stores metadata/references. Preserve source context and avoid treating every XML node as a visible FlowElement.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.5.1](#s-2-5-1) | Custom XML and Smart Tags | topic |
| [2.5.1.1](#s-2-5-1-1) | attr (Custom XML Attribute) | element |
| [2.5.1.2](#s-2-5-1-2) | attr (Smart Tag Property) | element |
| [2.5.1.3](#s-2-5-1-3) | customXml (Cell-Level Custom XML Element) | element |
| [2.5.1.4](#s-2-5-1-4) | customXml (Row-Level Custom XML Element) | element |
| [2.5.1.5](#s-2-5-1-5) | customXml (Inline-Level Custom XML Element) | element |
| [2.5.1.6](#s-2-5-1-6) | customXml (Block-Level Custom XML Element) | element |
| [2.5.1.7](#s-2-5-1-7) | customXmlPr (Custom XML Element Properties) | element |
| [2.5.1.8](#s-2-5-1-8) | placeholder (Custom XML Element Placeholder Text) | element |
| [2.5.1.9](#s-2-5-1-9) | smartTag (Inline-Level Smart Tag) | element |
| [2.5.1.10](#s-2-5-1-10) | smartTagPr (Smart Tag Properties) | element |

<a id="s-2-5-1"></a>

## 2.5.1 — Custom XML and Smart Tags

Source: [Part 4 §2.5.1, printed p. 514, PDF p. 1303](../../../OpenXmlSpec.pdf#page=1303).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

The final type of customer-defined semantics which can be embedded in a WordprocessingML document are structured document tags (SDTs). As shown above, smart tags and custom XML markup each provide a facility for embedding customer-defined semantics into the document: smart tags, via the ability to provide a basic namespace/name for a run or set of runs within a documents; and custom XML markup, via the ability to tag the document with XML elements and attributes specified by any valid XML Schema file. However, each of these techniques, while they each provide a way to add the desired semantic information, does …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-1-1"></a>

## 2.5.1.1 — attr (Custom XML Attribute)

Source: [Part 4 §2.5.1.1, printed p. 515, PDF p. 1304](../../../OpenXmlSpec.pdf#page=1304).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a custom XML attribute which shall be located on the parent custom XML element specified via the customXml element (§2.5.1.3;§2.5.1.4;§2.5.1.5; §2.5.1.6). The attributes on this element shall be used to specify the contents of the custom XML attribute.

**XML:** `w:attr`.

**SDK candidates:** `Wordprocessing.CustomXmlAttribute`.

**Schema type declarations:** `CT_Attr`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** customXmlPr (§2.5.1.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `uri` | `ST_String` | not stated | — |
| `name` | `ST_String` | required | — |
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-1-2"></a>

## 2.5.1.2 — attr (Smart Tag Property)

Source: [Part 4 §2.5.1.2, printed p. 517, PDF p. 1306](../../../OpenXmlSpec.pdf#page=1306).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a single smart tag property which shall be located on the parent smart tag, specified via the smartTag element (§2.5.1.9). The attributes on this element shall be used to specify the contents of smart tag property.

**XML:** `w:attr`.

**SDK candidates:** `Wordprocessing.CustomXmlAttribute`.

**Schema type declarations:** `CT_Attr`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** smartTagPr (§2.5.1.10).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `uri` | `ST_String` | not stated | — |
| `name` | `ST_String` | required | — |
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-1-3"></a>

## 2.5.1.3 — customXml (Cell-Level Custom XML Element)

Source: [Part 4 §2.5.1.3, printed p. 519, PDF p. 1308](../../../OpenXmlSpec.pdf#page=1308).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a custom XML element around a single table cell. The attributes on this element shall be used to specify the name and namespace URI of the current custom XML element.

**XML:** `w:customXml`.

**SDK candidates:** `Wordprocessing.CustomXmlBlock`, `Wordprocessing.CustomXmlCell`, `Wordprocessing.CustomXmlRow`, `Wordprocessing.CustomXmlRuby`, `Wordprocessing.CustomXmlRun`.

**Schema type declarations:** `CT_CustomXmlCell`.

**Referenced schema/base types:** `CT_CustomXmlPr`, `ST_String`.

**Parent contexts:** customXml (§2.5.1.3); sdtContent (§2.5.2.33); tr (§2.4.75).

**Child element references:** `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.3); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `customXmlPr` (§2.5.1.7); `del` (§2.13.5.12); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `sdt` (§2.5.2.28); `tc` (§2.4.62).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `uri` | `ST_String` | not stated | — |
| `element` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-1-4"></a>

## 2.5.1.4 — customXml (Row-Level Custom XML Element)

Source: [Part 4 §2.5.1.4, printed p. 521, PDF p. 1310](../../../OpenXmlSpec.pdf#page=1310).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a custom XML element around a single table row. The attributes on this element shall be used to specify the name and namespace URI of the current custom XML element.

**XML:** `w:customXml`.

**SDK candidates:** `Wordprocessing.CustomXmlBlock`, `Wordprocessing.CustomXmlCell`, `Wordprocessing.CustomXmlRow`, `Wordprocessing.CustomXmlRuby`, `Wordprocessing.CustomXmlRun`.

**Schema type declarations:** `CT_CustomXmlRow`.

**Referenced schema/base types:** `CT_CustomXmlPr`, `ST_String`.

**Parent contexts:** customXml (§2.5.1.4); sdtContent (§2.5.2.34); tbl (§2.4.36).

**Child element references:** `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.4); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `customXmlPr` (§2.5.1.7); `del` (§2.13.5.12); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `sdt` (§2.5.2.31); `tr` (§2.4.75).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `uri` | `ST_String` | not stated | — |
| `element` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-1-5"></a>

## 2.5.1.5 — customXml (Inline-Level Custom XML Element)

Source: [Part 4 §2.5.1.5, printed p. 523, PDF p. 1312](../../../OpenXmlSpec.pdf#page=1312).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a custom XML element around one or more inline level structures (runs, images, fields, etc.) within a paragraph. The attributes on this element shall be used to specify the name and namespace URI of the current custom XML element.

**XML:** `w:customXml`.

**SDK candidates:** `Wordprocessing.CustomXmlBlock`, `Wordprocessing.CustomXmlCell`, `Wordprocessing.CustomXmlRow`, `Wordprocessing.CustomXmlRuby`, `Wordprocessing.CustomXmlRun`.

**Schema type declarations:** `CT_CustomXmlRun`.

**Referenced schema/base types:** `CT_CustomXmlPr`, `ST_String`.

**Parent contexts:** customXml (§2.5.1.5); del (§2.13.5.12); fldSimple (§2.16.21); hyperlink (§2.16.24); ins (§2.13.5.20); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); p (§2.3.1.22); sdtContent (§2.5.2.35); smartTag (§2.5.1.9).

**Child element references:** `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.5); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `customXmlPr` (§2.5.1.7); `del` (§2.13.5.12); `fldSimple` (§2.16.21); `hyperlink` (§2.16.24); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `r` (§2.3.2.23); `sdt` (§2.5.2.29); `smartTag` (§2.5.1.9); `subDoc` (§2.17.2.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `uri` | `ST_String` | not stated | — |
| `element` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-1-6"></a>

## 2.5.1.6 — customXml (Block-Level Custom XML Element)

Source: [Part 4 §2.5.1.6, printed p. 526, PDF p. 1315](../../../OpenXmlSpec.pdf#page=1315).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a custom XML element around one or more block level structures (paragraphs, tables, etc.). The attributes on this element shall be used to specify the name and namespace URI of the current custom XML element.

**XML:** `w:customXml`.

**SDK candidates:** `Wordprocessing.CustomXmlBlock`, `Wordprocessing.CustomXmlCell`, `Wordprocessing.CustomXmlRow`, `Wordprocessing.CustomXmlRuby`, `Wordprocessing.CustomXmlRun`.

**Schema type declarations:** `CT_CustomXmlBlock`.

**Referenced schema/base types:** `CT_CustomXmlPr`, `ST_String`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.6); docPartBody (§2.12.6); endnote (§2.11.2); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); sdtContent (§2.5.2.32); tc (§2.4.62); txbxContent (§2.17.1.1).

**Child element references:** `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.6); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `customXmlPr` (§2.5.1.7); `del` (§2.13.5.12); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `p` (§2.3.1.22); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `sdt` (§2.5.2.30); `tbl` (§2.4.36).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `uri` | `ST_String` | not stated | — |
| `element` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-1-7"></a>

## 2.5.1.7 — customXmlPr (Custom XML Element Properties)

Source: [Part 4 §2.5.1.7, printed p. 528, PDF p. 1317](../../../OpenXmlSpec.pdf#page=1317).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of properties which shall be applied to the parent custom XML element.

**XML:** `w:customXmlPr`.

**SDK candidates:** `Wordprocessing.CustomXmlProperties`.

**Schema type declarations:** `CT_CustomXmlPr`.

**Referenced schema/base types:** `CT_Attr`, `CT_String`.

**Parent contexts:** customXml (§2.5.1.3); customXml (§2.5.1.6); customXml (§2.5.1.5); customXml (§2.5.1.4).

**Child element references:** `attr` (§2.5.1.1); `placeholder` (§2.5.1.8).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-1-8"></a>

## 2.5.1.8 — placeholder (Custom XML Element Placeholder Text)

Source: [Part 4 §2.5.1.8, printed p. 529, PDF p. 1318](../../../OpenXmlSpec.pdf#page=1318).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the placeholder text which shall be displayed in place of this custom XML element when the contents of this custom XML markup are empty (i.e. there are no runs of text within the current custom XML element). If this custom XML element does contain run content, then this text shall not be displayed. The val attribute stores the string of text which shall be displayed as the placeholder text. This string may be displayed in any font face/size desired by the hosting application.

**XML:** `w:placeholder`.

**SDK candidates:** `Wordprocessing.CustomXmlPlaceholder`, `Wordprocessing.SdtPlaceholder`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** customXmlPr (§2.5.1.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-1-9"></a>

## 2.5.1.9 — smartTag (Inline-Level Smart Tag)

Source: [Part 4 §2.5.1.9, printed p. 531, PDF p. 1320](../../../OpenXmlSpec.pdf#page=1320).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a smart tag around one or more inline structures (runs, images, fields, etc.) within a paragraph. The attributes on this element shall be used to specify the name and namespace URI of the current smart tag.

**XML:** `w:smartTag`.

**Schema type declarations:** `CT_SmartTagRun`.

**Referenced schema/base types:** `CT_SmartTagPr`, `ST_String`.

**Parent contexts:** customXml (§2.5.1.5); del (§2.13.5.12); fldSimple (§2.16.21); hyperlink (§2.16.24); ins (§2.13.5.20); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); p (§2.3.1.22); sdtContent (§2.5.2.35); smartTag (§2.5.1.9).

**Child element references:** `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.5); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `fldSimple` (§2.16.21); `hyperlink` (§2.16.24); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `r` (§2.3.2.23); `sdt` (§2.5.2.29); `smartTag` (§2.5.1.9); `smartTagPr` (§2.5.1.10); `subDoc` (§2.17.2.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `uri` | `ST_String` | not stated | — |
| `element` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-1-10"></a>

## 2.5.1.10 — smartTagPr (Smart Tag Properties)

Source: [Part 4 §2.5.1.10, printed p. 533, PDF p. 1322](../../../OpenXmlSpec.pdf#page=1322).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of properties which shall be applied to the parent smart tag.

**XML:** `w:smartTagPr`.

**Schema type declarations:** `CT_SmartTagPr`.

**Referenced schema/base types:** `CT_Attr`.

**Parent contexts:** smartTag (§2.5.1.9).

**Child element references:** `attr` (§2.5.1.2).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
