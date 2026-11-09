# 2.5.2 — Structured Document Tags

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.5.2. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Decide whether this section changes visible layout, contributes a content container, or stores metadata/references. Preserve source context and avoid treating every XML node as a visible FlowElement.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.5.2](#s-2-5-2) | Structured Document Tags | topic |
| [2.5.2.1](#s-2-5-2-1) | alias (Friendly Name) | element |
| [2.5.2.2](#s-2-5-2-2) | bibliography (Bibliography Structured Document Tag) | element |
| [2.5.2.3](#s-2-5-2-3) | calendar (Date Picker Calendar Type) | element |
| [2.5.2.4](#s-2-5-2-4) | citation (Citation Structured Document Tag) | element |
| [2.5.2.5](#s-2-5-2-5) | comboBox (Combo Box Structured Document Tag) | element |
| [2.5.2.6](#s-2-5-2-6) | dataBinding (XML Mapping) | element |
| [2.5.2.7](#s-2-5-2-7) | date (Date Structured Document Tag) | element |
| [2.5.2.8](#s-2-5-2-8) | dateFormat (Date Display Mask) | element |
| [2.5.2.9](#s-2-5-2-9) | docPart (Document Part Reference) | element |
| [2.5.2.10](#s-2-5-2-10) | docPartCategory (Document Part Category Filter) | element |
| [2.5.2.11](#s-2-5-2-11) | docPartGallery (Document Part Gallery Filter) | element |
| [2.5.2.12](#s-2-5-2-12) | docPartList (Document Part Gallery Structured Document Tag) | element |
| [2.5.2.13](#s-2-5-2-13) | docPartObj (Built-In Document Part Structured Document Tag) | element |
| [2.5.2.14](#s-2-5-2-14) | docPartUnique (Built-In Document Part) | element |
| [2.5.2.15](#s-2-5-2-15) | dropDownList (Drop-Down List Structured Document Tag) | element |
| [2.5.2.16](#s-2-5-2-16) | equation (Equation Structured Document Tag) | element |
| [2.5.2.17](#s-2-5-2-17) | group (Group Structured Document Tag) | element |
| [2.5.2.18](#s-2-5-2-18) | id (Unique ID) | element |
| [2.5.2.19](#s-2-5-2-19) | lid (Date Picker Language ID) | element |
| [2.5.2.20](#s-2-5-2-20) | listItem (Combo Box List Item) | element |
| [2.5.2.21](#s-2-5-2-21) | listItem (Drop-Down List Item) | element |
| [2.5.2.22](#s-2-5-2-22) | lock (Locking Setting) | element |
| [2.5.2.23](#s-2-5-2-23) | picture (Picture Structured Document Tag) | element |
| [2.5.2.24](#s-2-5-2-24) | placeholder (Structured Document Tag Placeholder Text) | element |
| [2.5.2.25](#s-2-5-2-25) | richText (Rich Text Structured Document Tag) | element |
| [2.5.2.26](#s-2-5-2-26) | rPr (Run Properties For Structured Document Tag Contents) | element |
| [2.5.2.27](#s-2-5-2-27) | rPr (Structured Document Tag End Character Run Properties) | element |
| [2.5.2.28](#s-2-5-2-28) | sdt (Cell-Level Structured Document Tag) | element |
| [2.5.2.29](#s-2-5-2-29) | sdt (Inline-Level Structured Document Tag) | element |
| [2.5.2.30](#s-2-5-2-30) | sdt (Block-Level Structured Document Tag) | element |
| [2.5.2.31](#s-2-5-2-31) | sdt (Row-Level Structured Document Tag) | element |
| [2.5.2.32](#s-2-5-2-32) | sdtContent (Block-Level Structured Document Tag Content) | element |
| [2.5.2.33](#s-2-5-2-33) | sdtContent (Cell-Level Structured Document Tag Content) | element |
| [2.5.2.34](#s-2-5-2-34) | sdtContent (Row-Level Structured Document Tag Content) | element |
| [2.5.2.35](#s-2-5-2-35) | sdtContent (Inline-Level Structured Document Tag Content) | element |
| [2.5.2.36](#s-2-5-2-36) | sdtEndPr (Structured Document Tag End Character Properties) | element |
| [2.5.2.37](#s-2-5-2-37) | sdtPr (Structured Document Tag Properties) | element |
| [2.5.2.38](#s-2-5-2-38) | showingPlcHdr (Current Contents Are Placeholder Text) | element |
| [2.5.2.39](#s-2-5-2-39) | storeMappedDataAs (Custom XML Data Date Storage Format) | element |
| [2.5.2.40](#s-2-5-2-40) | tag (Programmatic Tag) | element |
| [2.5.2.41](#s-2-5-2-41) | temporary (Remove Structured Document Tag When Contents Are Edited) | element |
| [2.5.2.42](#s-2-5-2-42) | text (Plain Text Structured Document Tag) | element |

<a id="s-2-5-2"></a>

## 2.5.2 — Structured Document Tags

Source: [Part 4 §2.5.2, printed p. 534, PDF p. 1323](../../../OpenXmlSpec.pdf#page=1323).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

The final type of customer-defined semantics which can be embedded in a WordprocessingML document are structured document tags (SDTs). As shown above, smart tags and custom XML markup each provide a facility for embedding customer-defined semantics into the document: smart tags, via the ability to provide a basic namespace/name for a run or set of runs within a documents; and custom XML markup, via the ability to tag the document with XML elements and attributes specified by any valid XML Schema file. However, each of these techniques, while they each provide a way to add the desired semantic information, does …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-1"></a>

## 2.5.2.1 — alias (Friendly Name)

Source: [Part 4 §2.5.2.1, printed p. 535, PDF p. 1324](../../../OpenXmlSpec.pdf#page=1324).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the friendly name associated with the current structured document tag. The string representing the friendly name shall be stored on this element's val attribute. If this element is omitted, then no friendly name shall be associated with the given structured document tag.

**XML:** `w:alias`.

**SDK candidates:** `Wordprocessing.SdtAlias`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** sdtPr (§2.5.2.37).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-2"></a>

## 2.5.2.2 — bibliography (Bibliography Structured Document Tag)

Source: [Part 4 §2.5.2.2, printed p. 537, PDF p. 1326](../../../OpenXmlSpec.pdf#page=1326).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent structured document tag shall be of type bibliography. This type setting does not require or imply that the contents of the structured document tag shall contain only a field of type BIBLIOGRAPHY, it shall only be used to specify that the structured document tag is of this type, which may be used by an application as desired.

**XML:** `w:bibliography`.

**SDK candidates:** `Wordprocessing.SdtContentBibliography`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** sdtPr (§2.5.2.37).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-3"></a>

## 2.5.2.3 — calendar (Date Picker Calendar Type)

Source: [Part 4 §2.5.2.3, printed p. 537, PDF p. 1326](../../../OpenXmlSpec.pdf#page=1326).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the type of calendar which shall be displayed for the current date picker structured document tag, if a user interface is present for the structured document tag. The calendar type is stored on this element's val attribute. If this element is omitted, then the calendar type shall be gregorian.

**XML:** `w:calendar`.

**SDK candidates:** `Wordprocessing.Calendar`.

**Schema type declarations:** `CT_CalendarType`.

**Referenced schema/base types:** `ST_CalendarType`.

**Parent contexts:** Parent Elements date (§2.5.2.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_CalendarType` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-4"></a>

## 2.5.2.4 — citation (Citation Structured Document Tag)

Source: [Part 4 §2.5.2.4, printed p. 538, PDF p. 1327](../../../OpenXmlSpec.pdf#page=1327).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent structured document tag shall be of type citation. This type setting does not require or imply that the contents of the structured document tag shall contain only a field of type CITATION, it shall only be used to specify that the structured document tag is of this type, which may be used by an application as desired.

**XML:** `w:citation`.

**SDK candidates:** `Wordprocessing.SdtContentCitation`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** sdtPr (§2.5.2.37).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-5"></a>

## 2.5.2.5 — comboBox (Combo Box Structured Document Tag)

Source: [Part 4 §2.5.2.5, printed p. 539, PDF p. 1328](../../../OpenXmlSpec.pdf#page=1328).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent structured document tag shall be a combo box when displayed in the document. This setting specifies that the behavior for this structured document tag shall be as follows:  The child elements of this element specify choices which shall be displayed in a standard drop-down list format  Formatting applied to any part of this structured document tag's contents shall apply to its entire contents As well, the structured document tag must satisfy the following restraints or the document shall be considered invalid:  The contents shall only be contain a single run (one …

**XML:** `w:comboBox`.

**SDK candidates:** `Wordprocessing.SdtContentComboBox`.

**Schema type declarations:** `CT_SdtComboBox`.

**Referenced schema/base types:** `CT_SdtListItem`, `ST_String`.

**Parent contexts:** sdtPr (§2.5.2.37).

**Child element references:** `listItem` (§2.5.2.20).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `lastValue` | `ST_String` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-6"></a>

## 2.5.2.6 — dataBinding (XML Mapping)

Source: [Part 4 §2.5.2.6, printed p. 541, PDF p. 1330](../../../OpenXmlSpec.pdf#page=1330).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the information which shall be used to establish a mapping between the parent structured document tag and an XML element stored within a Custom XML Data part in the current WordprocessingML document. If this element is omitted, then no XML mapping shall be associated with the current structured document tag. If the parent structured document tag is of type rich text or document part gallery, then this property shall be ignored. If this element is present and the parent structured document tag is not of a rich text type, then the current value of the structured document …

**XML:** `w:dataBinding`.

**SDK candidates:** `Wordprocessing.DataBinding`.

**Schema type declarations:** `CT_DataBinding`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** Parent Elements sdtPr (§2.5.2.37).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `prefixMappings` | `ST_String` | not stated | — |
| `xpath` | `ST_String` | required | — |
| `storeItemID` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-7"></a>

## 2.5.2.7 — date (Date Structured Document Tag)

Source: [Part 4 §2.5.2.7, printed p. 544, PDF p. 1333](../../../OpenXmlSpec.pdf#page=1333).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent structured document tag shall be a date picker when displayed in the document. This setting specifies that the behavior for this structured document tag shall be as follows:  The child elements of this element specify how the dates in this structured document tag shall be stored in any mapped custom XML data and displayed in the document  Formatting applied to any part of this structured document tag's contents shall apply to its entire contents As well, the structured document tag must satisfy the following restraints or the document shall be considered invalid: …

**XML:** `w:date`.

**SDK candidates:** `Wordprocessing.SdtContentDate`.

**Schema type declarations:** `CT_SdtDate`.

**Referenced schema/base types:** `CT_CalendarType`, `CT_Lang`, `CT_SdtDateMappingType`, `CT_String`, `ST_DateTime`.

**Parent contexts:** sdtPr (§2.5.2.37).

**Child element references:** `calendar` (§2.5.2.3); `dateFormat` (§2.5.2.8); `lid` (§2.5.2.19); `storeMappedDataAs` (§2.5.2.39).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `fullDate` | `ST_DateTime` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-8"></a>

## 2.5.2.8 — dateFormat (Date Display Mask)

Source: [Part 4 §2.5.2.8, printed p. 545, PDF p. 1334](../../../OpenXmlSpec.pdf#page=1334).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

The element specifies the display format which shall be used to format any date entered into the parent structured document tag in full DateTime format

**XML:** `w:dateFormat`.

**SDK candidates:** `Wordprocessing.DateFormat`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** date (§2.5.2.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-9"></a>

## 2.5.2.9 — docPart (Document Part Reference)

Source: [Part 4 §2.5.2.9, printed p. 547, PDF p. 1336](../../../OpenXmlSpec.pdf#page=1336).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the name of the document part which shall be displayed in the parent structured document tag when its run contents are empty. If this element is specified, then a document part whose name element (§2.12.12) specifies a name matching the value of this element, and which belongs to the bbPlcHdr type shall be located to be used as the placeholder text for the parent structured document tag. If no document part is located matching the criteria specified by this element, then five non-breaking spaces shall be used as the default placeholder text.

**XML:** `w:docPart`.

**SDK candidates:** `Wordprocessing.DocPart`, `Wordprocessing.DocPartReference`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** placeholder (§2.5.2.24).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-10"></a>

## 2.5.2.10 — docPartCategory (Document Part Category Filter)

Source: [Part 4 §2.5.2.10, printed p. 548, PDF p. 1337](../../../OpenXmlSpec.pdf#page=1337).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the category of document parts which shall be used as the filter when determining the possible choices of document parts which are displayed for insertion into the parent structured document tag. A document part category is a sub-classification within a given document part gallery which may be used to further categorize the parts in a given gallery.

**XML:** `w:docPartCategory`.

**SDK candidates:** `Wordprocessing.DocPartCategory`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** docPartList (§2.5.2.12); docPartObj (§2.5.2.13).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-11"></a>

## 2.5.2.11 — docPartGallery (Document Part Gallery Filter)

Source: [Part 4 §2.5.2.11, printed p. 550, PDF p. 1339](../../../OpenXmlSpec.pdf#page=1339).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the gallery of document parts which shall be used as the filter when determining the possible choices of document parts which are displayed for insertion into the parent structured document tag. A document part gallery is a classification of document parts, which may then be subdivided into categories.

**XML:** `w:docPartGallery`.

**SDK candidates:** `Wordprocessing.DocPartGallery`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** docPartList (§2.5.2.12); docPartObj (§2.5.2.13).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-12"></a>

## 2.5.2.12 — docPartList (Document Part Gallery Structured Document Tag)

Source: [Part 4 §2.5.2.12, printed p. 551, PDF p. 1340](../../../OpenXmlSpec.pdf#page=1340).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent structured document tag shall be of a document part gallery type. This type setting does not require or imply that the contents of the structured document tag shall contain only the exact contents of a document part of the specified gallery and category which is present on the current machine, it shall only be used to specify that the structured document tag is of this type, which shall be used by an application to present the possible list of choices for insertion into the parent structured document tag.

**XML:** `w:docPartList`.

**SDK candidates:** `Wordprocessing.SdtContentDocPartList`.

**Schema type declarations:** `CT_SdtDocPart`.

**Referenced schema/base types:** `CT_OnOff`, `CT_String`.

**Parent contexts:** Parent Elements sdtPr (§2.5.2.37).

**Child element references:** `docPartCategory` (§2.5.2.10); `docPartGallery` (§2.5.2.11); `docPartUnique` (§2.5.2.14).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-13"></a>

## 2.5.2.13 — docPartObj (Built-In Document Part Structured Document Tag)

Source: [Part 4 §2.5.2.13, printed p. 552, PDF p. 1341](../../../OpenXmlSpec.pdf#page=1341).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent structured document tag shall be of a document part type. This type setting does not require or imply that the contents of the structured document tag shall contain only the exact contents of a document part of the specified gallery and category which is present on the current machine, it shall only be used to specify that the structured document tag is of this type, which shall be used by an application to present the possible list of choices for insertion into the parent structured document tag. This element differs from the docPartList element …

**XML:** `w:docPartObj`.

**SDK candidates:** `Wordprocessing.SdtContentDocPartObject`.

**Schema type declarations:** `CT_SdtDocPart`.

**Referenced schema/base types:** `CT_OnOff`, `CT_String`.

**Parent contexts:** sdtPr (§2.5.2.37).

**Child element references:** `docPartCategory` (§2.5.2.10); `docPartGallery` (§2.5.2.11); `docPartUnique` (§2.5.2.14).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-14"></a>

## 2.5.2.14 — docPartUnique (Built-In Document Part)

Source: [Part 4 §2.5.2.14, printed p. 553, PDF p. 1342](../../../OpenXmlSpec.pdf#page=1342).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that this structured document tag is being used to encapsulate a built-in document part (i.e. this element appears as a child element of the docPartObj element).

**XML:** `w:docPartUnique`.

**SDK candidates:** `Wordprocessing.DocPartUnique`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** docPartList (§2.5.2.12); docPartObj (§2.5.2.13).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-15"></a>

## 2.5.2.15 — dropDownList (Drop-Down List Structured Document Tag)

Source: [Part 4 §2.5.2.15, printed p. 554, PDF p. 1343](../../../OpenXmlSpec.pdf#page=1343).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent structured document tag shall be a drop-down list when displayed in the document. This setting specifies that the behavior for this structured document tag shall be as follows:  The contents shall not be editable when displayed by a hosting application regardless of the locking settings  The child elements of this element specify choices which shall be displayed in a standard drop-down list format As well, the structured document tag must satisfy the following restraints or the document shall be considered invalid:  The contents shall only be contain a single run (one …

**XML:** `w:dropDownList`.

**SDK candidates:** `Wordprocessing.SdtContentDropDownList`.

**Schema type declarations:** `CT_SdtDropDownList`.

**Referenced schema/base types:** `CT_SdtListItem`, `ST_String`.

**Parent contexts:** sdtPr (§2.5.2.37).

**Child element references:** `listItem` (§2.5.2.21).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `lastValue` | `ST_String` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-16"></a>

## 2.5.2.16 — equation (Equation Structured Document Tag)

Source: [Part 4 §2.5.2.16, printed p. 556, PDF p. 1345](../../../OpenXmlSpec.pdf#page=1345).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent structured document tag shall be of type equation. This type setting does not require or imply that the contents of the structured document tag shall contain only an equation or associated placeholder text, it shall only be used to specify that the structured document tag is of this type, which may be used by an application as desired.

**XML:** `w:equation`.

**SDK candidates:** `Wordprocessing.SdtContentEquation`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** sdtPr (§2.5.2.37).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-17"></a>

## 2.5.2.17 — group (Group Structured Document Tag)

Source: [Part 4 §2.5.2.17, printed p. 557, PDF p. 1346](../../../OpenXmlSpec.pdf#page=1346).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent structured document tag shall be a restricted grouping when displayed in the document. This setting specifies that the behavior for this structured document tag shall be as follows:  The contents of this structured document tag shall not be editable when displayed by a hosting application regardless of the locking settings. This restriction may be superseded by any structured document tag contained within the group, as each structured document tag specifies the locking properties for its own content.

**XML:** `w:group`.

**SDK candidates:** `Wordprocessing.SdtContentGroup`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** sdtPr (§2.5.2.37).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-18"></a>

## 2.5.2.18 — id (Unique ID)

Source: [Part 4 §2.5.2.18, printed p. 557, PDF p. 1346](../../../OpenXmlSpec.pdf#page=1346).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a unique numerical ID for the parent structured document tag. This ID shall be persisted through multiple sessions (i.e. shall not be changed once specified). If multiple structured document tags specify the same decimal number value for the id attribute, then the first structured document tag in the document shall maintain this original ID, and all subsequent structured document tags shall have new identifiers assigned to them when the document is opened. If this element is omitted, then the parent structured document tag shall have a new unique identifier assigned to it when the document is opened.

**XML:** `w:id`.

**SDK candidates:** `Wordprocessing.SdtId`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** sdtPr (§2.5.2.37).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-19"></a>

## 2.5.2.19 — lid (Date Picker Language ID)

Source: [Part 4 §2.5.2.19, printed p. 558, PDF p. 1347](../../../OpenXmlSpec.pdf#page=1347).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the language ID which shall be used for displaying a calendar for the current date picker structured document tag, if a user interface is present for the structured document tag. If this element is omitted, then the language ID shall be the language ID of the run contents of the parent structured document tag.

**XML:** `w:lid`.

**SDK candidates:** `Wordprocessing.LanguageId`.

**Schema type declarations:** `CT_Lang`.

**Referenced schema/base types:** `ST_Lang`.

**Parent contexts:** date (§2.5.2.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Lang` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-20"></a>

## 2.5.2.20 — listItem (Combo Box List Item)

Source: [Part 4 §2.5.2.20, printed p. 559, PDF p. 1348](../../../OpenXmlSpec.pdf#page=1348).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a single list item within the parent combo box structured document tag. Each list item shall be displayed in the list displayed for the parent structured document tag (if a user interface is present).

**XML:** `w:listItem`.

**SDK candidates:** `Wordprocessing.ListItem`.

**Schema type declarations:** `CT_SdtListItem`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** comboBox (§2.5.2.5).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `displayText` | `ST_String` | not stated | — |
| `value` | `ST_String` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-21"></a>

## 2.5.2.21 — listItem (Drop-Down List Item)

Source: [Part 4 §2.5.2.21, printed p. 561, PDF p. 1350](../../../OpenXmlSpec.pdf#page=1350).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a single list item within the parent drop-down list structured document tag. Each list item shall be displayed in the list displayed for the parent structured document tag (if a user interface is present).

**XML:** `w:listItem`.

**SDK candidates:** `Wordprocessing.ListItem`.

**Schema type declarations:** `CT_SdtListItem`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** dropDownList (§2.5.2.15).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `displayText` | `ST_String` | not stated | — |
| `value` | `ST_String` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-22"></a>

## 2.5.2.22 — lock (Locking Setting)

Source: [Part 4 §2.5.2.22, printed p. 563, PDF p. 1352](../../../OpenXmlSpec.pdf#page=1352).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of behaviors which shall be applied to the contents of the parent structured document tag when the contents of this documents are edited by an application (whether through a user interface or directly). The type of locking applied to the structured document tag is specified via the value of the associated val attribute. If this element is omitted, then the locking settings implied for the structured document tag shall be as follows:  If the structured document tag specifies that it is a group via the group element (§2.5.2.17), then the contents of the structured …

**XML:** `w:lock`.

**SDK candidates:** `Wordprocessing.Lock`.

**Schema type declarations:** `CT_Lock`.

**Referenced schema/base types:** `ST_Lock`.

**Parent contexts:** sdtPr (§2.5.2.37).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Lock` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-23"></a>

## 2.5.2.23 — picture (Picture Structured Document Tag)

Source: [Part 4 §2.5.2.23, printed p. 565, PDF p. 1354](../../../OpenXmlSpec.pdf#page=1354).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent structured document tag shall be a picture when displayed in the document. This setting specifies that the behavior for this structured document tag shall be as follows:  The contents shall always be restricted to a single picture using either the DrawingML (§5.1) or VML (§6.1) syntax As well, the structured document tag must satisfy the following restraints or the document shall be considered invalid:  The contents shall only be a single picture using either the DrawingML (§5.1) or VML (§6.1) syntax  The contents shall not contain more than a single paragraph …

**XML:** `w:picture`.

**SDK candidates:** `Wordprocessing.SdtContentPicture`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** sdtPr (§2.5.2.37).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-24"></a>

## 2.5.2.24 — placeholder (Structured Document Tag Placeholder Text)

Source: [Part 4 §2.5.2.24, printed p. 566, PDF p. 1355](../../../OpenXmlSpec.pdf#page=1355).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the placeholder text which should be displayed when this structured document tag's run contents are empty, the associated mapped XML element is empty as specified via the dataBinding element (§2.5.2.6) or the showingPlcHdr element (§2.5.2.38) is set in the structured document tag's properties. The placeholder text which shall be shown is itself specified via the child element docPart. If this element is omitted, then five non-breaking spaces shall be used as the default placeholder text for this structured document tag.

**XML:** `w:placeholder`.

**SDK candidates:** `Wordprocessing.CustomXmlPlaceholder`, `Wordprocessing.SdtPlaceholder`.

**Schema type declarations:** `CT_Placeholder`.

**Referenced schema/base types:** `CT_String`.

**Parent contexts:** sdtPr (§2.5.2.37).

**Child element references:** `docPart` (§2.5.2.9).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-25"></a>

## 2.5.2.25 — richText (Rich Text Structured Document Tag)

Source: [Part 4 §2.5.2.25, printed p. 566, PDF p. 1355](../../../OpenXmlSpec.pdf#page=1355).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent structured document tag shall be a rich text box when displayed in the document. If no type element (the xsd:choice block in the XML Schema fragment for the parent sdtPr element) is specified, then the parent structured document tag shall be of type richText.

**XML:** `w:richText`.

**SDK candidates:** `Wordprocessing.SdtContentRichText`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** sdtPr (§2.5.2.37).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-26"></a>

## 2.5.2.26 — rPr (Run Properties For Structured Document Tag Contents)

Source: [Part 4 §2.5.2.26, printed p. 567, PDF p. 1356](../../../OpenXmlSpec.pdf#page=1356).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of run properties which shall be applied to the text entered into the parent structured document tag in replacement of placeholder text. When placeholder text is present in a structured document tag, its formatting is often different than the desired underlying formatting, and this element specifies the formatting which shall be used for non-placeholder text contents when they are initially added to the control. If this element is not present, the inserted is unformatted, as with any other run of text - it shall not inherit the properties of the placeholder text.

**XML:** `w:rPr`.

**SDK candidates:** `Wordprocessing.NumberingSymbolRunProperties`, `Wordprocessing.ParagraphMarkRunProperties`, `Wordprocessing.PreviousParagraphMarkRunProperties`, `Wordprocessing.PreviousRunProperties`, `Wordprocessing.RunProperties`, `Wordprocessing.RunPropertiesBaseStyle`, `Wordprocessing.StyleRunProperties`.

**Schema type declarations:** `CT_RPr`.

**Parent contexts:** sdtPr (§2.5.2.37).

**Child element references:** `b` (§2.3.2.1); `bCs` (§2.3.2.2); `bdr` (§2.3.2.3); `caps` (§2.3.2.4); `color` (§2.3.2.5); `cs` (§2.3.2.6); `dstrike` (§2.3.2.7); `eastAsianLayout` (§2.3.2.8); `effect` (§2.3.2.9); `em` (§2.3.2.10); `emboss` (§2.3.2.11); `fitText` (§2.3.2.12); `highlight` (§2.3.2.13); `i` (§2.3.2.14); `iCs` (§2.3.2.15); `imprint` (§2.3.2.16); `kern` (§2.3.2.17); `lang` (§2.3.2.18); `noProof` (§2.3.2.19); `oMath` (§2.3.2.20); `outline` (§2.3.2.21); `position` (§2.3.2.22); `rFonts` (§2.3.2.24); `rPrChange` (§2.13.5.32); `rStyle` (§2.3.2.27); `rtl` (§2.3.2.28); `shadow` (§2.3.2.29); `shd` (§2.3.2.30); `smallCaps` (§2.3.2.31); `snapToGrid` (§2.3.2.32); `spacing` (§2.3.2.33); `specVanish` (§2.3.2.34); `strike` (§2.3.2.35); `sz` (§2.3.2.36); `szCs` (§2.3.2.37); `u` (§2.3.2.38); `vanish` (§2.3.2.39); `vertAlign` (§2.3.2.40); `w` (§2.3.2.41); `webHidden` (§2.3.2.42).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-27"></a>

## 2.5.2.27 — rPr (Structured Document Tag End Character Run Properties)

Source: [Part 4 §2.5.2.27, printed p. 570, PDF p. 1359](../../../OpenXmlSpec.pdf#page=1359).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of run properties which shall be applied to the character present to delimit the end of the structured document tag's contents. When these properties are applied, they shall be applied in addition to the run properties specified for the entire structured document tag via the rPr element (§2.5.2.26) stored in the tag's main property container. If this element is not present, the inserted closing tag shall be formatting identically to the start tag.

**XML:** `w:rPr`.

**SDK candidates:** `Wordprocessing.NumberingSymbolRunProperties`, `Wordprocessing.ParagraphMarkRunProperties`, `Wordprocessing.PreviousParagraphMarkRunProperties`, `Wordprocessing.PreviousRunProperties`, `Wordprocessing.RunProperties`, `Wordprocessing.RunPropertiesBaseStyle`, `Wordprocessing.StyleRunProperties`.

**Schema type declarations:** `CT_RPr`.

**Parent contexts:** sdtEndPr (§2.5.2.36).

**Child element references:** `b` (§2.3.2.1); `bCs` (§2.3.2.2); `bdr` (§2.3.2.3); `caps` (§2.3.2.4); `color` (§2.3.2.5); `cs` (§2.3.2.6); `dstrike` (§2.3.2.7); `eastAsianLayout` (§2.3.2.8); `effect` (§2.3.2.9); `em` (§2.3.2.10); `emboss` (§2.3.2.11); `fitText` (§2.3.2.12); `highlight` (§2.3.2.13); `i` (§2.3.2.14); `iCs` (§2.3.2.15); `imprint` (§2.3.2.16); `kern` (§2.3.2.17); `lang` (§2.3.2.18); `noProof` (§2.3.2.19); `oMath` (§2.3.2.20); `outline` (§2.3.2.21); `position` (§2.3.2.22); `rFonts` (§2.3.2.24); `rPrChange` (§2.13.5.32); `rStyle` (§2.3.2.27); `rtl` (§2.3.2.28); `shadow` (§2.3.2.29); `shd` (§2.3.2.30); `smallCaps` (§2.3.2.31); `snapToGrid` (§2.3.2.32); `spacing` (§2.3.2.33); `specVanish` (§2.3.2.34); `strike` (§2.3.2.35); `sz` (§2.3.2.36); `szCs` (§2.3.2.37); `u` (§2.3.2.38); `vanish` (§2.3.2.39); `vertAlign` (§2.3.2.40); `w` (§2.3.2.41); `webHidden` (§2.3.2.42).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-28"></a>

## 2.5.2.28 — sdt (Cell-Level Structured Document Tag)

Source: [Part 4 §2.5.2.28, printed p. 572, PDF p. 1361](../../../OpenXmlSpec.pdf#page=1361).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a structured document tag around a single table cell. The two child elements of this element shall be used to specify the properties and content of the current structured document tag via the sdtPr and sdtContent elements, respectively.

**XML:** `w:sdt`.

**SDK candidates:** `Wordprocessing.SdtBlock`, `Wordprocessing.SdtCell`, `Wordprocessing.SdtRow`, `Wordprocessing.SdtRun`, `Wordprocessing.SdtRunRuby`.

**Schema type declarations:** `CT_SdtCell`.

**Referenced schema/base types:** `CT_SdtContentCell`, `CT_SdtEndPr`, `CT_SdtPr`.

**Parent contexts:** customXml (§2.5.1.3); sdtContent (§2.5.2.33); tr (§2.4.75).

**Child element references:** `sdtContent` (§2.5.2.33); `sdtEndPr` (§2.5.2.36); `sdtPr` (§2.5.2.37).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-29"></a>

## 2.5.2.29 — sdt (Inline-Level Structured Document Tag)

Source: [Part 4 §2.5.2.29, printed p. 573, PDF p. 1362](../../../OpenXmlSpec.pdf#page=1362).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a structured document tag around one or more inline-level structures (runs, DrawingML objects, fields, etc.) in the current paragraph. The two child elements of this element shall be used to specify the properties and content of the current structured document tag via the sdtPr and sdtContent elements, respectively.

**XML:** `w:sdt`.

**SDK candidates:** `Wordprocessing.SdtBlock`, `Wordprocessing.SdtCell`, `Wordprocessing.SdtRow`, `Wordprocessing.SdtRun`, `Wordprocessing.SdtRunRuby`.

**Schema type declarations:** `CT_SdtRun`.

**Referenced schema/base types:** `CT_SdtContentRun`, `CT_SdtEndPr`, `CT_SdtPr`.

**Parent contexts:** customXml (§2.5.1.5); del (§2.13.5.12); fldSimple (§2.16.21); hyperlink (§2.16.24); ins (§2.13.5.20); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); p (§2.3.1.22); sdtContent (§2.5.2.35); smartTag (§2.5.1.9).

**Child element references:** `sdtContent` (§2.5.2.35); `sdtEndPr` (§2.5.2.36); `sdtPr` (§2.5.2.37).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-30"></a>

## 2.5.2.30 — sdt (Block-Level Structured Document Tag)

Source: [Part 4 §2.5.2.30, printed p. 574, PDF p. 1363](../../../OpenXmlSpec.pdf#page=1363).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a structured document tag around one or more block-level structures (paragraphs, tables, etc.). The two child elements of this element shall be used to specify the properties and content of the current structured document tag via the sdtPr and sdtContent elements, respectively.

**XML:** `w:sdt`.

**SDK candidates:** `Wordprocessing.SdtBlock`, `Wordprocessing.SdtCell`, `Wordprocessing.SdtRow`, `Wordprocessing.SdtRun`, `Wordprocessing.SdtRunRuby`.

**Schema type declarations:** `CT_SdtBlock`.

**Referenced schema/base types:** `CT_SdtContentBlock`, `CT_SdtEndPr`, `CT_SdtPr`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.6); docPartBody (§2.12.6); endnote (§2.11.2); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); sdtContent (§2.5.2.32); tc (§2.4.62); txbxContent (§2.17.1.1).

**Child element references:** `sdtContent` (§2.5.2.32); `sdtEndPr` (§2.5.2.36); `sdtPr` (§2.5.2.37).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-31"></a>

## 2.5.2.31 — sdt (Row-Level Structured Document Tag)

Source: [Part 4 §2.5.2.31, printed p. 575, PDF p. 1364](../../../OpenXmlSpec.pdf#page=1364).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a structured document tag around a single table row. The two child elements of this element shall be used to specify the properties and content of the current structured document tag via the sdtPr and sdtContent elements, respectively.

**XML:** `w:sdt`.

**SDK candidates:** `Wordprocessing.SdtBlock`, `Wordprocessing.SdtCell`, `Wordprocessing.SdtRow`, `Wordprocessing.SdtRun`, `Wordprocessing.SdtRunRuby`.

**Schema type declarations:** `CT_SdtRow`.

**Referenced schema/base types:** `CT_SdtContentRow`, `CT_SdtEndPr`, `CT_SdtPr`.

**Parent contexts:** customXml (§2.5.1.4); sdtContent (§2.5.2.34); tbl (§2.4.36).

**Child element references:** `sdtContent` (§2.5.2.34); `sdtEndPr` (§2.5.2.36); `sdtPr` (§2.5.2.37).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-32"></a>

## 2.5.2.32 — sdtContent (Block-Level Structured Document Tag Content)

Source: [Part 4 §2.5.2.32, printed p. 576, PDF p. 1365](../../../OpenXmlSpec.pdf#page=1365).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the last known contents of a structured document tag around one or more block-level structures (paragraphs, tables, etc.). This element's contents shall be treated as a cache of the contents to be displayed in the structured document tag for the following reasons:  If the structured document tag specifies an XML mapping via the dataBinding element (§2.5.2.6), changes to the custom XML data part shall be reflected in the structured document tag as needed  If the contents of the structured document tag are placeholder text via the showingPlcHdr element (§2.5.2.38), then this content may be updated …

**XML:** `w:sdtContent`.

**SDK candidates:** `Wordprocessing.SdtContentBlock`, `Wordprocessing.SdtContentCell`, `Wordprocessing.SdtContentRow`, `Wordprocessing.SdtContentRun`, `Wordprocessing.SdtContentRunRuby`.

**Schema type declarations:** `CT_SdtContentBlock`.

**Parent contexts:** sdt (§2.5.2.30).

**Child element references:** `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.6); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `p` (§2.3.1.22); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `sdt` (§2.5.2.30); `tbl` (§2.4.36).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-33"></a>

## 2.5.2.33 — sdtContent (Cell-Level Structured Document Tag Content)

Source: [Part 4 §2.5.2.33, printed p. 578, PDF p. 1367](../../../OpenXmlSpec.pdf#page=1367).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the last known contents of a structured document tag around a single table cell. This element's contents shall be treated as a cache of the contents to be displayed in the structured document tag for the following reasons:  If the structured document tag specifies an XML mapping via the dataBinding element (§2.5.2.6), changes to the custom XML data part shall be reflected in the structured document tag as needed  If the contents of the structured document tag are placeholder text via the showingPlcHdr element (§2.5.2.38), then this content may be updated with the placeholder text …

**XML:** `w:sdtContent`.

**SDK candidates:** `Wordprocessing.SdtContentBlock`, `Wordprocessing.SdtContentCell`, `Wordprocessing.SdtContentRow`, `Wordprocessing.SdtContentRun`, `Wordprocessing.SdtContentRunRuby`.

**Schema type declarations:** `CT_SdtContentCell`.

**Parent contexts:** sdt (§2.5.2.28).

**Child element references:** `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.3); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `sdt` (§2.5.2.28); `tc` (§2.4.62).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-34"></a>

## 2.5.2.34 — sdtContent (Row-Level Structured Document Tag Content)

Source: [Part 4 §2.5.2.34, printed p. 580, PDF p. 1369](../../../OpenXmlSpec.pdf#page=1369).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the last known contents of a structured document tag around a single table row.

**XML:** `w:sdtContent`.

**SDK candidates:** `Wordprocessing.SdtContentBlock`, `Wordprocessing.SdtContentCell`, `Wordprocessing.SdtContentRow`, `Wordprocessing.SdtContentRun`, `Wordprocessing.SdtContentRunRuby`.

**Schema type declarations:** `CT_SdtContentRow`.

**Parent contexts:** sdt (§2.5.2.31).

**Child element references:** `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.4); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `sdt` (§2.5.2.31); `tr` (§2.4.75).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-35"></a>

## 2.5.2.35 — sdtContent (Inline-Level Structured Document Tag Content)

Source: [Part 4 §2.5.2.35, printed p. 582, PDF p. 1371](../../../OpenXmlSpec.pdf#page=1371).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the last known contents of a structured document tag around one or more inline-level structures (runs, DrawingML objects, fields, etc.). This element's contents shall be treated as a cache of the contents to be displayed in the structured document tag for the following reasons:  If the structured document tag specifies an XML mapping via the dataBinding element (§2.5.2.6), changes to the custom XML data part shall be reflected in the structured document tag as needed  If the contents of the structured document tag are placeholder text via the showingPlcHdr element (§2.5.2.38), then this content may …

**XML:** `w:sdtContent`.

**SDK candidates:** `Wordprocessing.SdtContentBlock`, `Wordprocessing.SdtContentCell`, `Wordprocessing.SdtContentRow`, `Wordprocessing.SdtContentRun`, `Wordprocessing.SdtContentRunRuby`.

**Schema type declarations:** `CT_SdtContentRun`.

**Parent contexts:** sdt (§2.5.2.29).

**Child element references:** `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.5); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `fldSimple` (§2.16.21); `hyperlink` (§2.16.24); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `r` (§2.3.2.23); `sdt` (§2.5.2.29); `smartTag` (§2.5.1.9); `subDoc` (§2.17.2.1).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-36"></a>

## 2.5.2.36 — sdtEndPr (Structured Document Tag End Character Properties)

Source: [Part 4 §2.5.2.36, printed p. 584, PDF p. 1373](../../../OpenXmlSpec.pdf#page=1373).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the properties which shall be applied to the physical character which delimits the end of a structured document tag.

**XML:** `w:sdtEndPr`.

**SDK candidates:** `Wordprocessing.SdtEndCharProperties`.

**Schema type declarations:** `CT_SdtEndPr`.

**Referenced schema/base types:** `CT_RPr`.

**Parent contexts:** Parent Elements sdt (§2.5.2.30); sdt (§2.5.2.28); sdt (§2.5.2.29); sdt (§2.5.2.31).

**Child element references:** `rPr` (§2.5.2.27).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-37"></a>

## 2.5.2.37 — sdtPr (Structured Document Tag Properties)

Source: [Part 4 §2.5.2.37, printed p. 585, PDF p. 1374](../../../OpenXmlSpec.pdf#page=1374).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of properties which shall be applied to the parent structured document tag.

**XML:** `w:sdtPr`.

**SDK candidates:** `Wordprocessing.SdtProperties`.

**Schema type declarations:** `CT_SdtPr`.

**Referenced schema/base types:** `CT_DataBinding`, `CT_DecimalNumber`, `CT_Empty`, `CT_Lock`, `CT_OnOff`, `CT_Placeholder`, `CT_RPr`, `CT_SdtComboBox`, `CT_SdtDate`, `CT_SdtDocPart`, `CT_SdtDropDownList`, `CT_SdtText`, `CT_String`.

**Parent contexts:** sdt (§2.5.2.29); sdt (§2.5.2.30); sdt (§2.5.2.28); sdt (§2.5.2.31).

**Child element references:** `alias` (§2.5.2.1); `bibliography` (§2.5.2.2); `citation` (§2.5.2.4); `comboBox` (§2.5.2.5); `dataBinding` (§2.5.2.6); `date` (§2.5.2.7); `docPartList` (§2.5.2.12); `docPartObj` (§2.5.2.13); `dropDownList` (§2.5.2.15); `equation` (§2.5.2.16); `group` (§2.5.2.17); `id` (§2.5.2.18); `lock` (§2.5.2.22); `picture` (§2.5.2.23); `placeholder` (§2.5.2.24); `richText` (§2.5.2.25); `rPr` (§2.5.2.26); `showingPlcHdr` (§2.5.2.38); `tag` (§2.5.2.40); `temporary` (§2.5.2.41); `text` (§2.5.2.42).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-38"></a>

## 2.5.2.38 — showingPlcHdr (Current Contents Are Placeholder Text)

Source: [Part 4 §2.5.2.38, printed p. 587, PDF p. 1376](../../../OpenXmlSpec.pdf#page=1376).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether the content of the sdtContent element (§2.5.2.32; §2.5.2.33; §2.5.2.34; §2.5.2.35) for the parent structured document tag shall be interpreted to contain placeholder text for this structured document tag (as opposed to regular text contents within the structured document tag). If this element is present and set to true, this state shall be resumed (showing placeholder text) upon opening this document. If this element is omitted, then the structured document tag shall not be interpreted to be showing placeholder text when the document is displayed.

**XML:** `w:showingPlcHdr`.

**SDK candidates:** `Wordprocessing.ShowingPlaceholder`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** sdtPr (§2.5.2.37).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-39"></a>

## 2.5.2.39 — storeMappedDataAs (Custom XML Data Date Storage Format)

Source: [Part 4 §2.5.2.39, printed p. 589, PDF p. 1378](../../../OpenXmlSpec.pdf#page=1378).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the translation which shall be performed on the displayed date in a date picker structured document tag when the current contents are saved into the associated custom XML data via the dataBinding element (§2.5.2.6). If this element is omitted, then the value of the associated custom XML element shall be placed into the custom XML data part with no translation.

**XML:** `w:storeMappedDataAs`.

**SDK candidates:** `Wordprocessing.SdtDateMappingType`.

**Schema type declarations:** `CT_SdtDateMappingType`.

**Referenced schema/base types:** `ST_SdtDateMappingType`.

**Parent contexts:** date (§2.5.2.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_SdtDateMappingType` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-40"></a>

## 2.5.2.40 — tag (Programmatic Tag)

Source: [Part 4 §2.5.2.40, printed p. 590, PDF p. 1379](../../../OpenXmlSpec.pdf#page=1379).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a programmatic tag associated with the current structured document tag. A programmatic tag is an arbitrary string which applications may associate with a structured document tag in order to identify it without providing a visible friendly name. The string representing the programmatic tag shall be stored on this element's val attribute. If this element is omitted, then no programmatic tag shall be associated with the given structured document tag.

**XML:** `w:tag`.

**SDK candidates:** `Wordprocessing.Tag`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** sdtPr (§2.5.2.37).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-41"></a>

## 2.5.2.41 — temporary (Remove Structured Document Tag When Contents Are Edited)

Source: [Part 4 §2.5.2.41, printed p. 591, PDF p. 1380](../../../OpenXmlSpec.pdf#page=1380).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether the parent structured document tag shall be removed from the WordprocessingML document when the its contents are modified.

**XML:** `w:temporary`.

**SDK candidates:** `Wordprocessing.TemporarySdt`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** sdtPr (§2.5.2.37).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-5-2-42"></a>

## 2.5.2.42 — text (Plain Text Structured Document Tag)

Source: [Part 4 §2.5.2.42, printed p. 592, PDF p. 1381](../../../OpenXmlSpec.pdf#page=1381).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent structured document tag shall be a plain text box when displayed in the document. This setting specifies that the behavior for this structured document tag shall be as follows:  Formatting applied to any part of this structured document tag's contents shall apply to its entire contents As well, the structured document tag must satisfy the following restraints or the document shall be considered invalid:  The contents shall only be contain a single run (one set of formatting properties) with exceptions for soft carriage returns via the multiLine attribute on this element  …

**XML:** `w:text`.

**SDK candidates:** `Wordprocessing.SdtContentText`.

**Schema type declarations:** `CT_SdtText`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** sdtPr (§2.5.2.37).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `multiLine` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
