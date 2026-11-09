# 2.12 — Glossary Document

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.12. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Decide whether this section changes visible layout, contributes a content container, or stores metadata/references. Preserve source context and avoid treating every XML node as a visible FlowElement.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.12](#s-2-12) | Glossary Document | topic |
| [2.12.1](#s-2-12-1) | behavior (Entry Insertion Behavior) | element |
| [2.12.2](#s-2-12-2) | behaviors (Entry Insertion Behaviors) | element |
| [2.12.3](#s-2-12-3) | category (Entry Categorization) | element |
| [2.12.4](#s-2-12-4) | description (Description for Entry) | element |
| [2.12.5](#s-2-12-5) | docPart (Glossary Document Entry) | element |
| [2.12.6](#s-2-12-6) | docPartBody (Contents of Glossary Document Entry) | element |
| [2.12.7](#s-2-12-7) | docPartPr (Glossary Document Entry Properties) | element |
| [2.12.8](#s-2-12-8) | docParts (List of Glossary Document Entries) | element |
| [2.12.9](#s-2-12-9) | gallery (Gallery Associated With Entry) | element |
| [2.12.10](#s-2-12-10) | glossaryDocument (Glossary Document Root Element) | element |
| [2.12.11](#s-2-12-11) | guid (Entry ID) | element |
| [2.12.12](#s-2-12-12) | name (Category Associated With Entry) | element |
| [2.12.13](#s-2-12-13) | name (Entry Name) | element |
| [2.12.14](#s-2-12-14) | style (Associated Paragraph Style Name) | element |
| [2.12.15](#s-2-12-15) | type (Entry Type) | element |
| [2.12.16](#s-2-12-16) | types (Entry Types) | element |

<a id="s-2-12"></a>

## 2.12 — Glossary Document

Source: [Part 4 §2.12, printed p. 872, PDF p. 1661](../../../OpenXmlSpec.pdf#page=1661).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Within a WordprocessingML file, the glossary document is a supplemental storage location for additional document content which shall travel with the document, but which shall not be displayed for printed as part of the main document until it is explicitly added to that document by deliberate action. The glossary document shall also be afforded a separate instance of all of the relationships which are provided on the main document part - this means that the glossary document shall have its own style definitions, numbering definitions, comments, headers, footers, etc. within the WordprocessingML document.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-12-1"></a>

## 2.12.1 — behavior (Entry Insertion Behavior)

Source: [Part 4 §2.12.1, printed p. 873, PDF p. 1662](../../../OpenXmlSpec.pdf#page=1662).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a single behavior which shall be applied to the contents of the parent glossary document entry (§2.12.5) when it is added to the main document story of a WordprocessingML document. These behaviors shall be used to format the surrounding WordprocessingML around insertion, and do not require the presence of a user interface (i.e. applications without a user interface shall also utilize these settings).

**XML:** `w:behavior`.

**SDK candidates:** `Wordprocessing.Behavior`.

**Schema type declarations:** `CT_DocPartBehavior`.

**Referenced schema/base types:** `ST_DocPartBehavior`.

**Parent contexts:** behaviors (§2.12.2).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DocPartBehavior` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-12-2"></a>

## 2.12.2 — behaviors (Entry Insertion Behaviors)

Source: [Part 4 §2.12.2, printed p. 876, PDF p. 1665](../../../OpenXmlSpec.pdf#page=1665).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of behaviors which shall be applied to the contents of the parent glossary document entry (§2.12.5) when it is added to the main document story of a WordprocessingML document. Since multiple behaviors can be specified for a single part, the sum total of all behaviors shall be used to insert the parent entry into the contents of the WordprocessingML document.

**XML:** `w:behaviors`.

**SDK candidates:** `Wordprocessing.Behaviors`.

**Schema type declarations:** `CT_DocPartBehaviors`.

**Referenced schema/base types:** `CT_DocPartBehavior`.

**Parent contexts:** docPartPr (§2.12.7).

**Child element references:** `behavior` (§2.12.1).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-12-3"></a>

## 2.12.3 — category (Entry Categorization)

Source: [Part 4 §2.12.3, printed p. 877, PDF p. 1666](../../../OpenXmlSpec.pdf#page=1666).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the categorization for the parent glossary document entry. This categorization shall not imply any behaviors around the entry, and is only used to organize the set of glossary document entries within an application or user interface (i.e. to disambiguate between two entries with the same entry name (§2.12.13)).

**XML:** `w:category`.

**SDK candidates:** `Wordprocessing.Category`.

**Schema type declarations:** `CT_DocPartCategory`.

**Referenced schema/base types:** `CT_DocPartGallery`, `CT_String`.

**Parent contexts:** docPartPr (§2.12.7).

**Child element references:** `gallery` (§2.12.9); `name` (§2.12.12).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-12-4"></a>

## 2.12.4 — description (Description for Entry)

Source: [Part 4 §2.12.4, printed p. 878, PDF p. 1667](../../../OpenXmlSpec.pdf#page=1667).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a description for the contents of this glossary document entry. This description may contain any string content, and allows the entry to have additional information contained within the definition for this glossary document entry.

**XML:** `w:description`.

**SDK candidates:** `Wordprocessing.Description`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** docPartPr (§2.12.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-12-5"></a>

## 2.12.5 — docPart (Glossary Document Entry)

Source: [Part 4 §2.12.5, printed p. 879, PDF p. 1668](../../../OpenXmlSpec.pdf#page=1668).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the details for a single glossary document entry contained in the document. This glossary document entry may consist of one or both of the following:  The glossary document entry's properties, which define its name, categorization, and behaviors  The glossary document entry's contents, which consists of one or more block-level elements of WordprocessingML content Each of these two components is specified by one of the child elements of this element, as seen in the child elements table below.

**XML:** `w:docPart`.

**SDK candidates:** `Wordprocessing.DocPart`, `Wordprocessing.DocPartReference`.

**Schema type declarations:** `CT_DocPart`.

**Referenced schema/base types:** `CT_Body`, `CT_DocPartPr`.

**Parent contexts:** docParts (§2.12.8).

**Child element references:** `docPartBody` (§2.12.6); `docPartPr` (§2.12.7).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-12-6"></a>

## 2.12.6 — docPartBody (Contents of Glossary Document Entry)

Source: [Part 4 §2.12.6, printed p. 880, PDF p. 1669](../../../OpenXmlSpec.pdf#page=1669).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the contents of the parent glossary document entry (§2.12.5). These contents shall consist of one or more block-level elements, analogous to the body element (§2.2.2) of the main document story for the current document.

**XML:** `w:docPartBody`.

**SDK candidates:** `Wordprocessing.DocPartBody`.

**Schema type declarations:** `CT_Body`.

**Referenced schema/base types:** `CT_SectPr`.

**Parent contexts:** docPart (§2.12.5).

**Child element references:** `altChunk` (§2.17.3.1); `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.6); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `p` (§2.3.1.22); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `sdt` (§2.5.2.30); `sectPr` (§2.6.18); `tbl` (§2.4.36).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-12-7"></a>

## 2.12.7 — docPartPr (Glossary Document Entry Properties)

Source: [Part 4 §2.12.7, printed p. 883, PDF p. 1672](../../../OpenXmlSpec.pdf#page=1672).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of properties which shall be applied to the parent glossary document entry. These properties define its name, categorization, and behaviors.

**XML:** `w:docPartPr`.

**SDK candidates:** `Wordprocessing.DocPartProperties`.

**Schema type declarations:** `CT_DocPartPr`.

**Referenced schema/base types:** `CT_DocPartBehaviors`, `CT_DocPartCategory`, `CT_DocPartName`, `CT_DocPartTypes`, `CT_Guid`, `CT_String`.

**Parent contexts:** Parent Elements docPart (§2.12.5).

**Child element references:** `behaviors` (§2.12.2); `category` (§2.12.3); `description` (§2.12.4); `guid` (§2.12.11); `name` (§2.12.13); `style` (§2.12.14); `types` (§2.12.16).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-12-8"></a>

## 2.12.8 — docParts (List of Glossary Document Entries)

Source: [Part 4 §2.12.8, printed p. 884, PDF p. 1673](../../../OpenXmlSpec.pdf#page=1673).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the collection of glossary document entries which are stored in the current Glossary Document part.

**XML:** `w:docParts`.

**SDK candidates:** `Wordprocessing.DocParts`.

**Schema type declarations:** `CT_DocParts`.

**Referenced schema/base types:** `CT_DocPart`.

**Parent contexts:** glossaryDocument (§2.12.10).

**Child element references:** `docPart` (§2.12.5).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-12-9"></a>

## 2.12.9 — gallery (Gallery Associated With Entry)

Source: [Part 4 §2.12.9, printed p. 885, PDF p. 1674](../../../OpenXmlSpec.pdf#page=1674).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the predefined gallery into which the current glossary document part shall be classified. This classification, although its enumeration values may be interpreted to imply semantics around the contents of the parent glossary document entry, shall only be used to classify and sort this entry (via an application or a user interface).

**XML:** `w:gallery`.

**SDK candidates:** `Wordprocessing.Gallery`.

**Schema type declarations:** `CT_DocPartGallery`.

**Referenced schema/base types:** `ST_DocPartGallery`.

**Parent contexts:** category (§2.12.3).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DocPartGallery` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-12-10"></a>

## 2.12.10 — glossaryDocument (Glossary Document Root Element)

Source: [Part 4 §2.12.10, printed p. 886, PDF p. 1675](../../../OpenXmlSpec.pdf#page=1675).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the root element for a glossary document part within a WordprocessingML document. A glossary document is an supplementary document story in a WordprocessingML that shall be afforded all of the relationships of the Main Document part, such as:  Style definitions  Numbering definitions  Comments  Headers/footers  Etc. The entries stored in this part shall have all of its implicit relationships target these parts, rather than their analogues stored off of the main document part.

**XML:** `w:glossaryDocument`.

**SDK candidates:** `Wordprocessing.GlossaryDocument`.

**Schema type declarations:** `CT_GlossaryDocument`.

**Referenced schema/base types:** `CT_DocParts`, `CT_DocumentBase`.

**Parent contexts:** Root element of WordprocessingML Glossary Document part.

**Child element references:** `background` (§2.2.1); `docParts` (§2.12.8).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-12-11"></a>

## 2.12.11 — guid (Entry ID)

Source: [Part 4 §2.12.11, printed p. 887, PDF p. 1676](../../../OpenXmlSpec.pdf#page=1676).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a unique identifier (specified using a 128-bit GUID stored on the val attribute) that uniquely identifies this document building block.

**XML:** `w:guid`.

**SDK candidates:** `Wordprocessing.DocPartId`.

**Schema type declarations:** `CT_Guid`.

**Referenced schema/base types:** `ST_Guid`.

**Parent contexts:** docPartPr (§2.12.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Guid` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-12-12"></a>

## 2.12.12 — name (Category Associated With Entry)

Source: [Part 4 §2.12.12, printed p. 888, PDF p. 1677](../../../OpenXmlSpec.pdf#page=1677).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the category into which the current glossary document part shall be classified. This classification may consist of any string value as determined by its contents, and shall only be used to classify and sort this entry (via an application or a user interface).

**XML:** `w:name`.

**SDK candidates:** `Wordprocessing.AbstractNumDefinitionName`, `Wordprocessing.DocPartName`, `Wordprocessing.FormFieldName`, `Wordprocessing.FrameName`, `Wordprocessing.Name`, `Wordprocessing.StyleName`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** category (§2.12.3).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-12-13"></a>

## 2.12.13 — name (Entry Name)

Source: [Part 4 §2.12.13, printed p. 889, PDF p. 1678](../../../OpenXmlSpec.pdf#page=1678).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a name for the contents of this glossary document entry. This name may contain any string content, and allows the entry to have a friendly identifier contained within the definition for this glossary document entry.

**XML:** `w:name`.

**SDK candidates:** `Wordprocessing.AbstractNumDefinitionName`, `Wordprocessing.DocPartName`, `Wordprocessing.FormFieldName`, `Wordprocessing.FrameName`, `Wordprocessing.Name`, `Wordprocessing.StyleName`.

**Schema type declarations:** `CT_DocPartName`.

**Referenced schema/base types:** `ST_OnOff`, `ST_String`.

**Parent contexts:** docPartPr (§2.12.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |
| `decorated` | `ST_OnOff` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-12-14"></a>

## 2.12.14 — style (Associated Paragraph Style Name)

Source: [Part 4 §2.12.14, printed p. 891, PDF p. 1680](../../../OpenXmlSpec.pdf#page=1680).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the style ID for a paragraph style which shall be associated with the current glossary document entry. This paragraph style associated shall not imply anything about the formatting or content of the glossary document entry, and shall only be used to filter and/or sort this entry (via an application or a user interface).

**XML:** `w:style`.

**SDK candidates:** `Wordprocessing.Style`, `Wordprocessing.StyleId`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** docPartPr (§2.12.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-12-15"></a>

## 2.12.15 — type (Entry Type)

Source: [Part 4 §2.12.15, printed p. 892, PDF p. 1681](../../../OpenXmlSpec.pdf#page=1681).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a single type which shall be applied to the properties of the parent glossary document entry (§2.12.5). Each of these types may, based on their values, influence the visibility and behavior of the parent glossary document entry as defined by the associated simple type information.

**XML:** `w:type`.

**SDK candidates:** `Wordprocessing.DocPartType`, `Wordprocessing.MailMergeFieldType`, `Wordprocessing.MailMergeSource`, `Wordprocessing.SectionType`, `Wordprocessing.TextBoxFormFieldType`.

**Schema type declarations:** `CT_DocPartType`.

**Referenced schema/base types:** `ST_DocPartType`.

**Parent contexts:** types (§2.12.16).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DocPartType` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-12-16"></a>

## 2.12.16 — types (Entry Types)

Source: [Part 4 §2.12.16, printed p. 893, PDF p. 1682](../../../OpenXmlSpec.pdf#page=1682).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of types which shall be applied to the properties of the parent glossary document entry (§2.12.5). Each of these types may, based on their values, influence the visibility and behavior of the parent glossary document entry.

**XML:** `w:types`.

**SDK candidates:** `Wordprocessing.DocPartTypes`.

**Schema type declarations:** `CT_DocPartTypes`.

**Referenced schema/base types:** `CT_DocPartType`, `ST_OnOff`.

**Parent contexts:** docPartPr (§2.12.7).

**Child element references:** `type` (§2.12.15).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `all` | `ST_OnOff` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
