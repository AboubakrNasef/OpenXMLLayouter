# 2.14 — Mail Merge

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.14. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Decide whether this section changes visible layout, contributes a content container, or stores metadata/references. Preserve source context and avoid treating every XML node as a visible FlowElement.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.14](#s-2-14) | Mail Merge | topic |
| [2.14.1](#s-2-14-1) | active (Record Is Included in Mail Merge) | element |
| [2.14.2](#s-2-14-2) | activeRecord (Record Currently Displayed In Merged Document) | element |
| [2.14.3](#s-2-14-3) | addressFieldName (Column Containing E-mail Address) | element |
| [2.14.4](#s-2-14-4) | checkErrors (Mail Merge Error Reporting Setting) | element |
| [2.14.5](#s-2-14-5) | colDelim (Column Delimiter for Data Source) | element |
| [2.14.6](#s-2-14-6) | column (Index of Column Containing Unique Values for Record) | element |
| [2.14.7](#s-2-14-7) | column (Index of Column Being Mapped) | element |
| [2.14.8](#s-2-14-8) | connectString (Data Source Connection String) | element |
| [2.14.9](#s-2-14-9) | dataSource (Data Source File Path) | element |
| [2.14.10](#s-2-14-10) | dataType (Data Source Type) | element |
| [2.14.11](#s-2-14-11) | destination (Merged Document Destination) | element |
| [2.14.12](#s-2-14-12) | doNotSuppressBlankLines (Remove Blank Lines from Merged Documents) | element |
| [2.14.13](#s-2-14-13) | dynamicAddress (Use Country-Based Address Field Ordering) | element |
| [2.14.14](#s-2-14-14) | fHdr (First Row of Data Source Contains Column Names) | element |
| [2.14.15](#s-2-14-15) | fieldMapData (External Data Source to Merge Field Mapping) | element |
| [2.14.16](#s-2-14-16) | headerSource (Header Definition File Path) | element |
| [2.14.17](#s-2-14-17) | lid (Merge Field Name Language ID) | element |
| [2.14.18](#s-2-14-18) | linkToQuery (Query Contains Link to External Query File) | element |
| [2.14.19](#s-2-14-19) | mailAsAttachment (Merged Document To E-Mail Attachment) | element |
| [2.14.20](#s-2-14-20) | mailMerge (Mail Merge Settings) | element |
| [2.14.21](#s-2-14-21) | mailSubject (Merged E-mail or Fax Subject Line) | element |
| [2.14.22](#s-2-14-22) | mainDocumentType (Source Document Type) | element |
| [2.14.23](#s-2-14-23) | mappedName (Predefined Merge Field Name) | element |
| [2.14.24](#s-2-14-24) | name (Data Source Name for Column) | element |
| [2.14.25](#s-2-14-25) | odso (Office Data Source Object Settings) | element |
| [2.14.26](#s-2-14-26) | query (Query For Data Source Records To Merge) | element |
| [2.14.27](#s-2-14-27) | recipientData (Reference to Inclusion/Exclusion Data for Data Source) | element |
| [2.14.28](#s-2-14-28) | recipientData (Data About Single Data Source Record) | element |
| [2.14.29](#s-2-14-29) | recipients (Inclusion/Exclusion Data for Data Source) | element |
| [2.14.30](#s-2-14-30) | src (ODSO Data Source File Path) | element |
| [2.14.31](#s-2-14-31) | table (Data Source Table Name) | element |
| [2.14.32](#s-2-14-32) | type (Merge Field Mapping) | element |
| [2.14.33](#s-2-14-33) | type (ODSO Data Source Type) | element |
| [2.14.34](#s-2-14-34) | udl (UDL Connection String) | element |
| [2.14.35](#s-2-14-35) | uniqueTag (Unique Value for Record) | element |
| [2.14.36](#s-2-14-36) | viewMergedData (View Merged Data Within Document) | element |

<a id="s-2-14"></a>

## 2.14 — Mail Merge

Source: [Part 4 §2.14, printed p. 1055, PDF p. 1844](../../../OpenXmlSpec.pdf#page=1844).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Mail merge refers to an operation by which WordprocessingML documents may work in conjunction with data from an external data source, importing this data into a document according to a set of codes contained in WordprocessingML known as fields. A WordprocessingML document that contains the mailMerge element (§2.14.20) and is therefore connected to an external data source, is known as a source document. In addition to being connected to an external data source and containing fields, a source document may contain any regular WordprocessingML constructs such as:  Text runs  Paragraphs  Images  Tables  Numbering  Etc. …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-1"></a>

## 2.14.1 — active (Record Is Included in Mail Merge)

Source: [Part 4 §2.14.1, printed p. 1057, PDF p. 1846](../../../OpenXmlSpec.pdf#page=1846).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether a specific record from the specified external data source shall be imported into a merged WordprocessingML document when the mail merge defined for a source document is performed. If this element's val attribute is false, then the record specified by the parent element shall not used to create a merged document. If this element is omitted for a given record, the data record associated with it shall be imported into a merged WordprocessingML document when the mail merge is performed.

**XML:** `w:active`.

**SDK candidates:** `Wordprocessing.Active`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** recipientData (§2.14.28).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-2"></a>

## 2.14.2 — activeRecord (Record Currently Displayed In Merged Document)

Source: [Part 4 §2.14.2, printed p. 1058, PDF p. 1847](../../../OpenXmlSpec.pdf#page=1847).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the hosting application shall display the given record from the specified external data source in place of the MERGEFIELD fields (§2.16.5.42) its data is mapped to via the fieldMapData element (§2.14.15) in a merged document. When this element is present, the val attribute shall specify the one-based index of the record from that data source which shall be used to populate this document. If the activeRecord element is omitted with the viewMergedData element's val attribute equal to true, the hosting application shall behave as if the activeRecord element's val attribute was equal to 1. If the …

**XML:** `w:activeRecord`.

**SDK candidates:** `Wordprocessing.ActiveRecord`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** mailMerge (§2.14.20).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-3"></a>

## 2.14.3 — addressFieldName (Column Containing E-mail Address)

Source: [Part 4 §2.14.3, printed p. 1060, PDF p. 1849](../../../OpenXmlSpec.pdf#page=1849).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the column within a given external data source that contains e-mail addresses. This element is specified independently of the field mappings specified for a given merged document via the fieldMapData element (§2.14.15). If this element is omitted, or no column exists in the data source with this column name, then the source document specifies that no e-mail address data shall be associated with this mail merge.

**XML:** `w:addressFieldName`.

**SDK candidates:** `Wordprocessing.AddressFieldName`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** mailMerge (§2.14.20).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-4"></a>

## 2.14.4 — checkErrors (Mail Merge Error Reporting Setting)

Source: [Part 4 §2.14.4, printed p. 1061, PDF p. 1850](../../../OpenXmlSpec.pdf#page=1850).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the type of error reporting which shall be conducted by an application when performing a mail merge against the specified source data. The type of error reporting implied by this element shall be defined as follows:  Simulate the population of fields with mapped external data and report errors in a new document if the val attribute is equal to 1.  While populating fields with mapped external data, pausing to report each error as it occurs if the val attribute is equal to 2.  Populate fields with mapped external data and report errors in a …

**XML:** `w:checkErrors`.

**SDK candidates:** `Wordprocessing.CheckErrors`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** mailMerge (§2.14.20).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-5"></a>

## 2.14.5 — colDelim (Column Delimiter for Data Source)

Source: [Part 4 §2.14.5, printed p. 1062, PDF p. 1851](../../../OpenXmlSpec.pdf#page=1851).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the character which shall be interpreted as the column delimiter used to separate columns within external data sources. The character representing the specific delimiter used for the external data source referenced by a source or merged WordprocessingML document is specified via a decimal number representing the decimal number for the Unicode character representation within this element's val attribute. If this element is omitted, then no column delimiter shall be specified for the data source in this mail merge.

**XML:** `w:colDelim`.

**SDK candidates:** `Wordprocessing.ColumnDelimiter`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** odso (§2.14.25).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-6"></a>

## 2.14.6 — column (Index of Column Containing Unique Values for Record)

Source: [Part 4 §2.14.6, printed p. 1063, PDF p. 1852](../../../OpenXmlSpec.pdf#page=1852).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the column within the specified external data source that contains unique data for the current record within that data source. This element shall be used in conjunction with the uniqueTag element (§2.14.35) to maintain a relationship between a specific record within an external data source and a given source or merged document. The val attribute on this element shall be interpreted as a zero-based index into the columns specified by the data source, specifying the resulting column as the column in which the uniqueTag element shall be looked up. If this element specifies a column number which …

**XML:** `w:column`.

**SDK candidates:** `Wordprocessing.ColumnIndex`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** recipientData (§2.14.28).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-7"></a>

## 2.14.7 — column (Index of Column Being Mapped)

Source: [Part 4 §2.14.7, printed p. 1065, PDF p. 1854](../../../OpenXmlSpec.pdf#page=1854).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the zero-based index of the column within a given external data source which shall be mapped to the local name of a specific MERGEFIELD field (§2.16.5.42) specified by the parent field mapping data. The val attribute specifies this index value, which is used to look up the appropriate column in the data source. If this element is omitted, or its value exceeds the number of columns in the associated data source, then the index of the referenced column shall be assumed to be 0.

**XML:** `w:column`.

**SDK candidates:** `Wordprocessing.ColumnIndex`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** fieldMapData (§2.14.15).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-8"></a>

## 2.14.8 — connectString (Data Source Connection String)

Source: [Part 4 §2.14.8, printed p. 1066, PDF p. 1855](../../../OpenXmlSpec.pdf#page=1855).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the connection string used to reconnect to an external data source. The string within this element's val attribute shall contain the connection string that the hosting application shall pass to a external data source access application to enable the WordprocessingML document to be reconnected to the specified external data source.

**XML:** `w:connectString`.

**SDK candidates:** `Wordprocessing.ConnectString`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** mailMerge (§2.14.20).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-9"></a>

## 2.14.9 — dataSource (Data Source File Path)

Source: [Part 4 §2.14.9, printed p. 1067, PDF p. 1856](../../../OpenXmlSpec.pdf#page=1856).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the relationship whose target is the location of the external data source to be connected to a given WordprocessingML document to perform the mail merge (for a source document) or to find the associated field data (for a merged document). If this element is omitted, then no file location is specified for the data source for the current mail merge. If no relationship exists with the given relationship ID, or this relationship is not of type http://schemas.openxmlformat.org/officeDocument/2006/relationships/mailMergeSource then this document shall be considered non-conformant. The data source location may also be ignored under the following conditions:  …

**XML:** `w:dataSource`.

**SDK candidates:** `Wordprocessing.DataSourceReference`.

**Schema type declarations:** `CT_Rel`.

**Parent contexts:** mailMerge (§2.14.20).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `r:id` | `reference/inline` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-10"></a>

## 2.14.10 — dataType (Data Source Type)

Source: [Part 4 §2.14.10, printed p. 1069, PDF p. 1858](../../../OpenXmlSpec.pdf#page=1858).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the type of external data source to be connected to via the Dynamic Data Exchange (DDE) system (such as a spreadsheet or database), or the alternative method of data access if the Dynamic Data Exchange system is not used. This setting is purely a suggestion of the data source access mechanism which shall be used, and may be ignored in favor of an alternative mechanism if one is present.

**XML:** `w:dataType`.

**SDK candidates:** `Wordprocessing.DataType`.

**Schema type declarations:** `CT_MailMergeDataType`.

**Referenced schema/base types:** `ST_MailMergeDataType`.

**Parent contexts:** mailMerge (§2.14.20).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_MailMergeDataType` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-11"></a>

## 2.14.11 — destination (Merged Document Destination)

Source: [Part 4 §2.14.11, printed p. 1070, PDF p. 1859](../../../OpenXmlSpec.pdf#page=1859).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies what the result which shall be generated when a mail merge is carried out on a given WordprocessingML source document. In other words, this element is used to specify what is to be done with the merged documents that result from populating the fields within a given merged WordprocessingML document with data from the specified external data source. If this element is omitted, then the default destination of merged documents shall be assumed to be of type newDocument.

**XML:** `w:destination`.

**SDK candidates:** `Wordprocessing.Destination`.

**Schema type declarations:** `CT_MailMergeDest`.

**Referenced schema/base types:** `ST_MailMergeDest`.

**Parent contexts:** mailMerge (§2.14.20).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_MailMergeDest` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-12"></a>

## 2.14.12 — doNotSuppressBlankLines (Remove Blank Lines from Merged Documents)

Source: [Part 4 §2.14.12, printed p. 1071, PDF p. 1860](../../../OpenXmlSpec.pdf#page=1860).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Documents) This element specifies how an application performing the mail merge shall handle blank lines in the merged documents resulting from the mail merge. Typically, when a mail merge is performed, any blank lines which result from lines whose sole contents are merge fields with no content are removed from the merged document in order to prevent extraneous blank lines from appearing in the merged documents. When this element is present, the merged documents which are generated from the mail merge shall not have any blank lines removed before they are sent to their destination format. If this element is …

**XML:** `w:doNotSuppressBlankLines`.

**SDK candidates:** `Wordprocessing.DoNotSuppressBlankLines`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** mailMerge (§2.14.20).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-13"></a>

## 2.14.13 — dynamicAddress (Use Country-Based Address Field Ordering)

Source: [Part 4 §2.14.13, printed p. 1072, PDF p. 1861](../../../OpenXmlSpec.pdf#page=1861).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the contents of the AddressBlock MERGEFIELD field shall be dynamically ordered based on the country associated with the current record or if the country-invariant version of the address field shall be used in its place. [Rationale: When a source document is combined with the contents of a data source in order to produce multiple merged documents, it is often necessary to use an address form specific to the destination country for each particular record in the data source, rather than one static address form for all records. end rationale] If this element is set to true, …

**XML:** `w:dynamicAddress`.

**SDK candidates:** `Wordprocessing.DynamicAddress`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** fieldMapData (§2.14.15).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-14"></a>

## 2.14.14 — fHdr (First Row of Data Source Contains Column Names)

Source: [Part 4 §2.14.14, printed p. 1074, PDF p. 1863](../../../OpenXmlSpec.pdf#page=1863).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that a hosting application shall treat the first row of data in the specified external data source as a header row containing the names of each column in the data source, rather than data to populate mapped fields in a merged document. When present, this information shall not change the indices specified in the recipientData elements (§2.14.28), but shall indicate that the first row is not part of the mail merge when it is performed. If this element is omitted, then the first row of the data source shall not be considered a header row when a …

**XML:** `w:fHdr`.

**SDK candidates:** `Wordprocessing.FirstRowHeader`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** odso (§2.14.25).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-15"></a>

## 2.14.15 — fieldMapData (External Data Source to Merge Field Mapping)

Source: [Part 4 §2.14.15, printed p. 1075, PDF p. 1864](../../../OpenXmlSpec.pdf#page=1864).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies how a column specified in the external data source that has been connected to a WordprocessingML document shall be mapped to the pre-defined MERGEFIELD fields (§2.16.5.42) within the given merged document's contents. Each instance of a fieldMapData element contains the information needed to map one column in the external data source to a single type of pre-defined MERGEFIELD field for the purposes of the mail merge in the current document.

**XML:** `w:fieldMapData`.

**SDK candidates:** `Wordprocessing.FieldMapData`.

**Schema type declarations:** `CT_OdsoFieldMapData`.

**Referenced schema/base types:** `CT_DecimalNumber`, `CT_Lang`, `CT_MailMergeOdsoFMDFieldType`, `CT_OnOff`, `CT_String`.

**Parent contexts:** odso (§2.14.25).

**Child element references:** `column` (§2.14.7); `dynamicAddress` (§2.14.13); `lid` (§2.14.17); `mappedName` (§2.14.23); `name` (§2.14.24); `type` (§2.14.32).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-16"></a>

## 2.14.16 — headerSource (Header Definition File Path)

Source: [Part 4 §2.14.16, printed p. 1076, PDF p. 1865](../../../OpenXmlSpec.pdf#page=1865).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the location of a file that contains the column header information which shall be used when connecting to an external data source that does not have column header data specified. Specifically, this element specifies a file that corresponds with the aforementioned external data source.

**XML:** `w:headerSource`.

**SDK candidates:** `Wordprocessing.HeaderSource`.

**Schema type declarations:** `CT_Rel`.

**Parent contexts:** mailMerge (§2.14.20).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `r:id` | `reference/inline` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-17"></a>

## 2.14.17 — lid (Merge Field Name Language ID)

Source: [Part 4 §2.14.17, printed p. 1077, PDF p. 1866](../../../OpenXmlSpec.pdf#page=1866).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the language ID for the language which was used to generate the merge field name which was associated with a given column in the data source, as specified by the fieldMapData element (§2.14.15). This element specifies that when this field mapping is processed by an application, it shall interpret the merge field name as the name for the specified language. If this element is omitted, then the mapped field names specified in the current document may be interpreted using any method desired by the consuming application (i.e. no language data is included with the field mapping information).

**XML:** `w:lid`.

**SDK candidates:** `Wordprocessing.LanguageId`.

**Schema type declarations:** `CT_Lang`.

**Referenced schema/base types:** `ST_Lang`.

**Parent contexts:** fieldMapData (§2.14.15).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Lang` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-18"></a>

## 2.14.18 — linkToQuery (Query Contains Link to External Query File)

Source: [Part 4 §2.14.18, printed p. 1078, PDF p. 1867](../../../OpenXmlSpec.pdf#page=1867).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the current WordprocessingML document's query string, stored in the query element (§2.14.26) and used to specify the data to be imported from the external data source, actually contains a reference to an external query file which contains the actual query data to be used against the specified external data source for the mail merge. This query shall mimic a SQL query and be of the following form: SELECT * FROM <query file path>. If this element is omitted, then the query specified for the data source attached to the current document shall be assumed to not …

**XML:** `w:linkToQuery`.

**SDK candidates:** `Wordprocessing.LinkToQuery`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** mailMerge (§2.14.20).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-19"></a>

## 2.14.19 — mailAsAttachment (Merged Document To E-Mail Attachment)

Source: [Part 4 §2.14.19, printed p. 1079, PDF p. 1868](../../../OpenXmlSpec.pdf#page=1868).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that, after importing external data into fields to generate a series of destination WordprocessingML documents as e-mails, the resulting documents should be emailed as an attachment rather than the body of the actual e-mail. If this element is omitted, then its value shall be assumed to be false (i.e. the destination source is not an e- mail attachment). If the destination element (§2.14.11) specifies that the merged document destination is not email, then this element shall be ignored.

**XML:** `w:mailAsAttachment`.

**SDK candidates:** `Wordprocessing.MailAsAttachment`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** mailMerge (§2.14.20).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-20"></a>

## 2.14.20 — mailMerge (Mail Merge Settings)

Source: [Part 4 §2.14.20, printed p. 1080, PDF p. 1869](../../../OpenXmlSpec.pdf#page=1869).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies all of the mail merge information for a document that has been connected to an external data source as part of a mail merge operation. The document which contains this mail merge data may be of one of two types:  A source document, the document which contains all of the information for the mail merge, and is used in conjunction with an application to connect to an external data source and create one document for each record in that data source.  A merged document, a document which contains all of the information for the mail …

**XML:** `w:mailMerge`.

**SDK candidates:** `Wordprocessing.MailMerge`.

**Schema type declarations:** `CT_MailMerge`.

**Referenced schema/base types:** `CT_DecimalNumber`, `CT_MailMergeDataType`, `CT_MailMergeDest`, `CT_MailMergeDocType`, `CT_Odso`, `CT_OnOff`, `CT_Rel`, `CT_String`.

**Parent contexts:** settings (§2.15.1.78).

**Child element references:** `activeRecord` (§2.14.2); `addressFieldName` (§2.14.3); `checkErrors` (§2.14.4); `connectString` (§2.14.8); `dataSource` (§2.14.9); `dataType` (§2.14.10); `destination` (§2.14.11); `doNotSuppressBlankLines` (§2.14.12); `headerSource` (§2.14.16); `linkToQuery` (§2.14.18); `mailAsAttachment` (§2.14.19); `mailSubject` (§2.14.21); `mainDocumentType` (§2.14.22); `odso` (§2.14.25); `query` (§2.14.26); `viewMergedData` (§2.14.36).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-21"></a>

## 2.14.21 — mailSubject (Merged E-mail or Fax Subject Line)

Source: [Part 4 §2.14.21, printed p. 1082, PDF p. 1871](../../../OpenXmlSpec.pdf#page=1871).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the text which shall appear in the subject line of the e-mails or faxes that result after the actions of a mail merge have imported external data into fields within a merged WordprocessingML document whose destination, as specified in the destination element (§2.14.21), is email or fax. If this element is omitted, then no subject line text shall be associated with each merged document produced via a mail merge using the specified mail merge data. If the destination element (§2.14.11) specifies that the merged document destination is not email or fax, this element shall be ignored.

**XML:** `w:mailSubject`.

**SDK candidates:** `Wordprocessing.MailSubject`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** mailMerge (§2.14.20).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-22"></a>

## 2.14.22 — mainDocumentType (Source Document Type)

Source: [Part 4 §2.14.22, printed p. 1084, PDF p. 1873](../../../OpenXmlSpec.pdf#page=1873).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the type of a given WordprocessingML source document. If this element is omitted, then its value shall be assumed to be formLetters.

**XML:** `w:mainDocumentType`.

**SDK candidates:** `Wordprocessing.MainDocumentType`.

**Schema type declarations:** `CT_MailMergeDocType`.

**Referenced schema/base types:** `ST_MailMergeDocType`.

**Parent contexts:** mailMerge (§2.14.20).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_MailMergeDocType` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-23"></a>

## 2.14.23 — mappedName (Predefined Merge Field Name)

Source: [Part 4 §2.14.23, printed p. 1085, PDF p. 1874](../../../OpenXmlSpec.pdf#page=1874).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the predefined WordprocessingML MERGEFIELD field name which shall be mapped to the column number specified by the column element (§2.14.7) within this field mapping. [Guidance: This element allows the current column from the specified data source to be mapped to a predefined field name, allowing applications to have one standard set of field names to use regardless of the data source column names, for example, to create the address formats to place into an ADDRESSBLOCK field. end guidance] If this element is omitted, then the current data source column mapping shall not have a predefined merge field …

**XML:** `w:mappedName`.

**SDK candidates:** `Wordprocessing.MappedName`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** fieldMapData (§2.14.15).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-24"></a>

## 2.14.24 — name (Data Source Name for Column)

Source: [Part 4 §2.14.24, printed p. 1086, PDF p. 1875](../../../OpenXmlSpec.pdf#page=1875).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the column name within a given external data source for the column whose index is specified via the column element (§2.14.7). This data source name provides a column name which shall be used to map a specific MERGEFIELD field in the document, as specified by the parent field mapping data. The val attribute specifies the name of this column in the data source when the connection is initially established, which is then used permanently to link columns in the database to MERGEFIELD fields in the document. If this element is omitted, no data source name is provided …

**XML:** `w:name`.

**SDK candidates:** `Wordprocessing.AbstractNumDefinitionName`, `Wordprocessing.DocPartName`, `Wordprocessing.FormFieldName`, `Wordprocessing.FrameName`, `Wordprocessing.Name`, `Wordprocessing.StyleName`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** fieldMapData (§2.14.15).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-25"></a>

## 2.14.25 — odso (Office Data Source Object Settings)

Source: [Part 4 §2.14.25, printed p. 1088, PDF p. 1877](../../../OpenXmlSpec.pdf#page=1877).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a group of additional settings for the mail merge information which comprise an extension to the standard settings stored with a mail merge which performs two functions:  First, it provides additional information about the mail merge data source, specifically: information about how to map the columns in the data source to MERGEFIELD fields and information about records which shall be included and excluded when creating merged documents, and column delimiters used in text data sources. This information may be used regardless of the value of the dataType element (§2.14.10) when it is present.  Second, it …

**XML:** `w:odso`.

**SDK candidates:** `Wordprocessing.DataSourceObject`.

**Schema type declarations:** `CT_Odso`.

**Referenced schema/base types:** `CT_DecimalNumber`, `CT_MailMergeSourceType`, `CT_OdsoFieldMapData`, `CT_OnOff`, `CT_Rel`, `CT_String`.

**Parent contexts:** mailMerge (§2.14.20).

**Child element references:** `colDelim` (§2.14.5); `fHdr` (§2.14.14); `fieldMapData` (§2.14.15); `recipientData` (§2.14.27); `src` (§2.14.30); `table` (§2.14.31); `type` (§2.14.33); `udl` (§2.14.34).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-26"></a>

## 2.14.26 — query (Query For Data Source Records To Merge)

Source: [Part 4 §2.14.26, printed p. 1090, PDF p. 1879](../../../OpenXmlSpec.pdf#page=1879).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element contains the Structured Query Language string that shall be run against the specified external data source to return the set of records from the external data which shall be imported into merged WordprocessingML documents when the mail merge operation is performed. If this element is omitted, then no query shall be associated with the current data source.

**XML:** `w:query`.

**SDK candidates:** `Wordprocessing.Query`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** mailMerge (§2.14.20).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-27"></a>

## 2.14.27 — recipientData (Reference to Inclusion/Exclusion Data for Data Source)

Source: [Part 4 §2.14.27, printed p. 1091, PDF p. 1880](../../../OpenXmlSpec.pdf#page=1880).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element shall specify a reference to the part which contains data about whether the set of records in the associated data source have been explicitly included or excluded from the specified mail merge. Only those records which shall not be used to generate merged WordprocessingML documents must be stored within the referenced part, as all records shall be merged by default as part of the mail merge operation. [Guidance: Applications may choose to store only those records which are excluded for efficiency, or a list of all records in order to determine which set of records were added/removed between …

**XML:** `w:recipientData`.

**SDK candidates:** `Wordprocessing.RecipientData`, `Wordprocessing.RecipientDataReference`.

**Schema type declarations:** `CT_Rel`.

**Parent contexts:** odso (§2.14.25).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `r:id` | `reference/inline` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-28"></a>

## 2.14.28 — recipientData (Data About Single Data Source Record)

Source: [Part 4 §2.14.28, printed p. 1093, PDF p. 1882](../../../OpenXmlSpec.pdf#page=1882).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies information about a single record within an external data source. If a record shall be merged into a merged document, then no information is needed about that record within this part. However, if a given record shall not be merged into a merged document, then the value of the unique key for that record shall be stored within the uniqueTag element as a child of this element (along with the active element) to indicate this exclusion.

**XML:** `w:recipientData`.

**SDK candidates:** `Wordprocessing.RecipientData`, `Wordprocessing.RecipientDataReference`.

**Schema type declarations:** `CT_RecipientData`.

**Referenced schema/base types:** `CT_DecimalNumber`, `CT_OnOff`, `xsd:base64Binary`.

**Parent contexts:** Root element of WordprocessingML Mail Merge Recipient Data partrecipients (§2.14.29).

**Child element references:** `active` (§2.14.1); `column` (§2.14.6); `uniqueTag` (§2.14.35).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-29"></a>

## 2.14.29 — recipients (Inclusion/Exclusion Data for Data Source)

Source: [Part 4 §2.14.29, printed p. 1095, PDF p. 1884](../../../OpenXmlSpec.pdf#page=1884).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies all of the inclusion/exclusion data for the contents of the specified mail merge data source. It is the root element for the Mail Merge Recipient Data part.

**XML:** `w:recipients`.

**Schema type declarations:** `CT_Recipients`.

**Referenced schema/base types:** `CT_RecipientData`.

**Child element references:** `recipientData` (§2.14.28).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-30"></a>

## 2.14.30 — src (ODSO Data Source File Path)

Source: [Part 4 §2.14.30, printed p. 1096, PDF p. 1885](../../../OpenXmlSpec.pdf#page=1885).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the relationship whose target is the location of the external data source to be connected to a given WordprocessingML document to perform the mail merge (for a source document) or to find the associated field data (for a merged document) when the merge type, specified using the dataType element (§2.14.10), is set to native. If this element is omitted, then no file location is specified for the data source for the current mail merge. If no relationship exists with the given relationship ID, or this relationship is not of the Mail Merge Data Source relationship type, then …

**XML:** `w:src`.

**SDK candidates:** `Wordprocessing.SourceReference`.

**Schema type declarations:** `CT_Rel`.

**Parent contexts:** odso (§2.14.25).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `r:id` | `reference/inline` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-31"></a>

## 2.14.31 — table (Data Source Table Name)

Source: [Part 4 §2.14.31, printed p. 1097, PDF p. 1886](../../../OpenXmlSpec.pdf#page=1886).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the particular set of data that a source or merged WordprocessingML document shall be connected to within an external data source containing multiple data sets. In other words, when connecting to a WordprocessingML document to an external data source that may have more than one repository of data within it, such as a database with multiple tables or a spreadsheet with multiple worksheets, this element is used to distinguish the specific table or spreadsheet from which data will be imported from within the external data source.

**XML:** `w:table`.

**SDK candidates:** `Wordprocessing.DataSourceTableName`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** odso (§2.14.25).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-32"></a>

## 2.14.32 — type (Merge Field Mapping)

Source: [Part 4 §2.14.32, printed p. 1099, PDF p. 1888](../../../OpenXmlSpec.pdf#page=1888).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies if a given mail merge field has been mapped to a column in the given external data source or not. If this element is omitted, then the field mapping shall be considered to be of type null (i.e. not mapped).

**XML:** `w:type`.

**SDK candidates:** `Wordprocessing.DocPartType`, `Wordprocessing.MailMergeFieldType`, `Wordprocessing.MailMergeSource`, `Wordprocessing.SectionType`, `Wordprocessing.TextBoxFormFieldType`.

**Schema type declarations:** `CT_MailMergeOdsoFMDFieldType`.

**Referenced schema/base types:** `ST_MailMergeOdsoFMDFieldType`.

**Parent contexts:** fieldMapData (§2.14.15).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_MailMergeOdsoFMDFieldType` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-33"></a>

## 2.14.33 — type (ODSO Data Source Type)

Source: [Part 4 §2.14.33, printed p. 1100, PDF p. 1889](../../../OpenXmlSpec.pdf#page=1889).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the type of external data source to be connected to via as part of the ODSO connection information for this mail merge. This setting is purely a suggestion of the data source type which is being used for this mail merge, and may be ignored in favor of an alternative mechanism if one is present.

**XML:** `w:type`.

**SDK candidates:** `Wordprocessing.DocPartType`, `Wordprocessing.MailMergeFieldType`, `Wordprocessing.MailMergeSource`, `Wordprocessing.SectionType`, `Wordprocessing.TextBoxFormFieldType`.

**Schema type declarations:** `CT_MailMergeSourceType`.

**Referenced schema/base types:** `ST_MailMergeSourceType`.

**Parent contexts:** odso (§2.14.25).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_MailMergeSourceType` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-34"></a>

## 2.14.34 — udl (UDL Connection String)

Source: [Part 4 §2.14.34, printed p. 1100, PDF p. 1889](../../../OpenXmlSpec.pdf#page=1889).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the Universal Data Link (UDL) connection string used to reconnect to an external data source. The string within this element's val attribute shall contain the connection string that the hosting application shall pass to a external data source access application to enable the WordprocessingML document to be reconnected to the specified external data source. If this string is omitted, then no UDL connection string shall be associated with the ODSO data for this mail merge. This connection string is only used under the following conditions:  The dataType element (§2.14.10) is set to native  The current …

**XML:** `w:udl`.

**SDK candidates:** `Wordprocessing.UdlConnectionString`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** odso (§2.14.25).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-35"></a>

## 2.14.35 — uniqueTag (Unique Value for Record)

Source: [Part 4 §2.14.35, printed p. 1102, PDF p. 1891](../../../OpenXmlSpec.pdf#page=1891).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the contents of a given record within the specified external data source, in the column containing unique data for every record within the external data source. given external data source. This element is used in conjunction with the column (§2.14.7) element to maintain a relationship between the records within an external data source and a given merged WordprocessingML document. The contents of this attribute shall be the base64-encoded value of the unique tag value as specified by the data source.

**XML:** `w:uniqueTag`.

**SDK candidates:** `Wordprocessing.UniqueTag`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-14-36"></a>

## 2.14.36 — viewMergedData (View Merged Data Within Document)

Source: [Part 4 §2.14.36, printed p. 1103, PDF p. 1892](../../../OpenXmlSpec.pdf#page=1892).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that a specific merged document shall display the data from the specified external data source where merge fields have been inserted. The activeRecord element (§2.14.2) is used to specify which record within the external data source is to have its applicable data displayed where applicable within the WordprocessingML merged document. If the activeRecord element is not present in the WordprocessingML for the document with the viewMergedData's val attribute equal to on, the hosting application may behave as if the acitveRecord element's val attribute was equal to 1. This element is ignored if the viewMergedData (§2.14.36) element is …

**XML:** `w:viewMergedData`.

**SDK candidates:** `Wordprocessing.ViewMergedData`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** mailMerge (§2.14.20).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
