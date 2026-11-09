# 2.16.5 — Field definitions

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.16.5. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Distinguish field instructions from cached display results. Define an explicit field-update policy; do not execute commands or fetch external data merely because a document contains a field.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.16.5](#s-2-16-5) | Field definitions | topic |
| [2.16.5.1](#s-2-16-5-1) | ADDRESSBLOCK | field/topic |
| [2.16.5.2](#s-2-16-5-2) | ADVANCE | field/topic |
| [2.16.5.3](#s-2-16-5-3) | ASK | field/topic |
| [2.16.5.4](#s-2-16-5-4) | AUTHOR | field/topic |
| [2.16.5.5](#s-2-16-5-5) | AUTONUM | field/topic |
| [2.16.5.6](#s-2-16-5-6) | AUTONUMLGL | field/topic |
| [2.16.5.7](#s-2-16-5-7) | AUTONUMOUT | field/topic |
| [2.16.5.8](#s-2-16-5-8) | AUTOTEXT | field/topic |
| [2.16.5.9](#s-2-16-5-9) | AUTOTEXTLIST | field/topic |
| [2.16.5.10](#s-2-16-5-10) | BARCODE | field/topic |
| [2.16.5.11](#s-2-16-5-11) | BIBLIOGRAPHY | field/topic |
| [2.16.5.12](#s-2-16-5-12) | BIDIOUTLINE | field/topic |
| [2.16.5.13](#s-2-16-5-13) | CITATION | field/topic |
| [2.16.5.14](#s-2-16-5-14) | COMMENTS | field/topic |
| [2.16.5.15](#s-2-16-5-15) | COMPARE | field/topic |
| [2.16.5.16](#s-2-16-5-16) | CREATEDATE | field/topic |
| [2.16.5.17](#s-2-16-5-17) | DATABASE | field/topic |
| [2.16.5.18](#s-2-16-5-18) | DATE | field/topic |
| [2.16.5.19](#s-2-16-5-19) | DOCPROPERTY | field/topic |
| [2.16.5.20](#s-2-16-5-20) | DOCVARIABLE | field/topic |
| [2.16.5.21](#s-2-16-5-21) | EDITTIME | field/topic |
| [2.16.5.22](#s-2-16-5-22) | EQ | field/topic |
| [2.16.5.23](#s-2-16-5-23) | FILENAME | field/topic |
| [2.16.5.24](#s-2-16-5-24) | FILESIZE | field/topic |
| [2.16.5.25](#s-2-16-5-25) | FILLIN | field/topic |
| [2.16.5.26](#s-2-16-5-26) | FORMCHECKBOX | field/topic |
| [2.16.5.27](#s-2-16-5-27) | FORMDROPDOWN | field/topic |
| [2.16.5.28](#s-2-16-5-28) | FORMTEXT | field/topic |
| [2.16.5.29](#s-2-16-5-29) | GOTOBUTTON | field/topic |
| [2.16.5.30](#s-2-16-5-30) | GREETINGLINE | field/topic |
| [2.16.5.31](#s-2-16-5-31) | HYPERLINK | field/topic |
| [2.16.5.32](#s-2-16-5-32) | IF | field/topic |
| [2.16.5.33](#s-2-16-5-33) | INCLUDEPICTURE | field/topic |
| [2.16.5.34](#s-2-16-5-34) | INCLUDETEXT | field/topic |
| [2.16.5.35](#s-2-16-5-35) | INDEX | field/topic |
| [2.16.5.36](#s-2-16-5-36) | INFO | field/topic |
| [2.16.5.37](#s-2-16-5-37) | KEYWORDS | field/topic |
| [2.16.5.38](#s-2-16-5-38) | LASTSAVEDBY | field/topic |
| [2.16.5.39](#s-2-16-5-39) | LINK | field/topic |
| [2.16.5.40](#s-2-16-5-40) | LISTNUM | field/topic |
| [2.16.5.41](#s-2-16-5-41) | MACROBUTTON | field/topic |
| [2.16.5.42](#s-2-16-5-42) | MERGEFIELD | field/topic |
| [2.16.5.43](#s-2-16-5-43) | MERGEREC | field/topic |
| [2.16.5.44](#s-2-16-5-44) | MERGESEQ | field/topic |
| [2.16.5.45](#s-2-16-5-45) | NEXT | field/topic |
| [2.16.5.46](#s-2-16-5-46) | NEXTIF | field/topic |
| [2.16.5.47](#s-2-16-5-47) | NOTEREF | field/topic |
| [2.16.5.48](#s-2-16-5-48) | NUMCHARS | field/topic |
| [2.16.5.49](#s-2-16-5-49) | NUMPAGES | field/topic |
| [2.16.5.50](#s-2-16-5-50) | NUMWORDS | field/topic |
| [2.16.5.51](#s-2-16-5-51) | PAGE | field/topic |
| [2.16.5.52](#s-2-16-5-52) | PAGEREF | field/topic |
| [2.16.5.53](#s-2-16-5-53) | PRINT | field/topic |
| [2.16.5.54](#s-2-16-5-54) | PRINTDATE | field/topic |
| [2.16.5.55](#s-2-16-5-55) | PRIVATE | field/topic |
| [2.16.5.56](#s-2-16-5-56) | QUOTE | field/topic |
| [2.16.5.57](#s-2-16-5-57) | RD | field/topic |
| [2.16.5.58](#s-2-16-5-58) | REF | field/topic |
| [2.16.5.59](#s-2-16-5-59) | REVNUM | field/topic |
| [2.16.5.60](#s-2-16-5-60) | SAVEDATE | field/topic |
| [2.16.5.61](#s-2-16-5-61) | SECTION | field/topic |
| [2.16.5.62](#s-2-16-5-62) | SECTIONPAGES | field/topic |
| [2.16.5.63](#s-2-16-5-63) | SEQ | field/topic |
| [2.16.5.64](#s-2-16-5-64) | SET | field/topic |
| [2.16.5.65](#s-2-16-5-65) | SKIPIF | field/topic |
| [2.16.5.66](#s-2-16-5-66) | STYLEREF | field/topic |
| [2.16.5.67](#s-2-16-5-67) | SUBJECT | field/topic |
| [2.16.5.68](#s-2-16-5-68) | SYMBOL | field/topic |
| [2.16.5.69](#s-2-16-5-69) | TA | field/topic |
| [2.16.5.70](#s-2-16-5-70) | TC | field/topic |
| [2.16.5.71](#s-2-16-5-71) | TEMPLATE | field/topic |
| [2.16.5.72](#s-2-16-5-72) | TIME | field/topic |
| [2.16.5.73](#s-2-16-5-73) | TITLE | field/topic |
| [2.16.5.74](#s-2-16-5-74) | TOA | field/topic |
| [2.16.5.75](#s-2-16-5-75) | TOC | field/topic |
| [2.16.5.76](#s-2-16-5-76) | USERADDRESS | field/topic |
| [2.16.5.77](#s-2-16-5-77) | USERINITIALS | field/topic |
| [2.16.5.78](#s-2-16-5-78) | USERNAME | field/topic |
| [2.16.5.79](#s-2-16-5-79) | XE | field/topic |

<a id="s-2-16-5"></a>

## 2.16.5 — Field definitions

Source: [Part 4 §2.16.5, printed p. 1507, PDF p. 2296](../../../OpenXmlSpec.pdf#page=2296).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

The set of fields is divided into the following functional categories: Category Description Fields Date and Time Inserts the current date and/or time, or date and/or time of some kind of event. CREATEDATE (§2.16.5.16), DATE (§2.16.5.18), EDITTIME (§2.16.5.21), PRINTDATE (§2.16.5.54), SAVEDATE (§2.16.5.60), TIME (§2.16.5.72) Document Automation Compares values and takes action based on outcome, run macros, and sends a code to a printer. COMPARE (§2.16.5.15), DOCVARIABLE (§2.16.5.20), GOTOBUTTON (§2.16.5.29), IF (§2.16.5.32), MACROBUTTON (§2.16.5.41), PRINT (§2.16.5.53) Category Description Fields Document Information Inserts or stores information about the document. AUTHOR (§2.16.5.4), COMMENTS (§2.16.5.14), DOCPROPERTY (§2.16.5.19), FILENAME (§2.16.5.23), FILESIZE (§2.16.5.24), INFO (§2.16.5.36), KEYWORDS …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-1"></a>

## 2.16.5.1 — ADDRESSBLOCK

Source: [Part 4 §2.16.5.1, printed p. 1509, PDF p. 2298](../../../OpenXmlSpec.pdf#page=2298).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: ADDRESSBLOCK [ switches ] Description: Inserts a mail merge address block. Field Value: The address block. Switches: Zero or more of the following field-specific-switches. \c field-argument text in this switch's field-argument specifies whether to include the name of the country/region: a value of 0 causes the country/region to be omitted; a value of 1 causes it to be included, and a value of 2 causes country/region to be included, but only if it is different from the value for \e. \d Specifies that the address is to be formatted according to the country/region of the recipient. If this switch …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-2"></a>

## 2.16.5.2 — ADVANCE

Source: [Part 4 §2.16.5.2, printed p. 1509, PDF p. 2298](../../../OpenXmlSpec.pdf#page=2298).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: ADVANCE [ switches ] Description: Moves the starting point of text that follows the field to the right or left, up or down, or to a specific horizontal or vertical position. The switches used by this field can cause text to overlap. Text will not display if it is moved to the previous or next page, or beyond the print margins of the current page. Field Value: None. Switches: Zero or more of the following field-specific-switches. \d field-argument Moves the text that follows the field down by the integral number of points specified by text in this switch's field-argument. …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-3"></a>

## 2.16.5.3 — ASK

Source: [Part 4 §2.16.5.3, printed p. 1510, PDF p. 2299](../../../OpenXmlSpec.pdf#page=2299).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: ASK field-argument-1 field-argument-2 [ switches ] field-argument-1: field-argument field-argument-2: field-argument Description: Prompts the user to enter information and assigns the bookmark designated by field-argument-1 to represent the user's response. text in field-argument-2 specifies the prompt text, which is displayed in a dialog box. The prompt is displayed each time the ASK field is updated. A response remains assigned to the bookmark until a new response is entered. Field Value: None. Switches: Zero or more of the following field-specific-switches. \d field-argument The text in this switch's field-argument specifies a default response if one is not entered. If no default response …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-4"></a>

## 2.16.5.4 — AUTHOR

Source: [Part 4 §2.16.5.4, printed p. 1511, PDF p. 2300](../../../OpenXmlSpec.pdf#page=2300).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: AUTHOR [ field-argument ] [ switch ] Description: Retrieves, and optionally sets, the document author's name, as recorded in the Creator element of the Core File Properties part or, if field-argument is present, the name specified by text in field-argument. Specifying a field-argument shall change Creator to text. Field Value: The document author's name. Switches: One of the following general-formatting-switches: \* Caps, \* FirstCap, \* Lower, or \* Upper.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-5"></a>

## 2.16.5.5 — AUTONUM

Source: [Part 4 §2.16.5.5, printed p. 1512, PDF p. 2301](../../../OpenXmlSpec.pdf#page=2301).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: AUTONUM [ switches ] Description: In paragraphs formatted with one of the nine built-in heading styles, paragraph numbering restarts at 1 in each successive heading level. If headings that contain AUTONUM fields are followed by body text paragraphs that also contain AUTONUM fields, the paragraph numbering of the body text is restarted at 1 after each heading. If the headings don't contain AUTONUM fields, body text paragraphs that contain AUTONUM fields are numbered in a continuous, sequential series throughout the document.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-6"></a>

## 2.16.5.6 — AUTONUMLGL

Source: [Part 4 §2.16.5.6, printed p. 1513, PDF p. 2302](../../../OpenXmlSpec.pdf#page=2302).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: AUTONUMLGL [ switches ] Description: For legal and technical publications, use the nine built-in heading styles to format headings in the document, and then insert an AUTONUMLGL field at the beginning of each heading paragraph. The numbers reflect the heading levels that correspond to the heading styles. If an AUTONUMLGL field is inserted in paragraphs of body text paragraphs not formatted with built-in heading styles, the number of the preceding heading is included in the paragraph number.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-7"></a>

## 2.16.5.7 — AUTONUMOUT

Source: [Part 4 §2.16.5.7, printed p. 1514, PDF p. 2303](../../../OpenXmlSpec.pdf#page=2303).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: AUTONUMOUT Description: Use the nine built-in heading styles to format headings in the document, and then insert an AUTONUMOUT field at the beginning of each heading paragraph. The numbers reflect the heading levels that correspond to the heading styles.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-8"></a>

## 2.16.5.8 — AUTOTEXT

Source: [Part 4 §2.16.5.8, printed p. 1515, PDF p. 2304](../../../OpenXmlSpec.pdf#page=2304).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: AUTOTEXT field-argument Description: Inserts the AutoText entry whose name is specified by text in field-argument. Regarding XML generation, the field result is the value of the autotext.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-9"></a>

## 2.16.5.9 — AUTOTEXTLIST

Source: [Part 4 §2.16.5.9, printed p. 1515, PDF p. 2304](../../../OpenXmlSpec.pdf#page=2304).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: AUTOTEXTLIST field-argument [ switches ] Description: Creates a shortcut menu based on AutoText entries in the active template. The list can vary based on the styles applied to the AutoText entries. text in field-argument is inserted into the document. A complex field XML implementation shall be used, and the field-argument text shall be placed in one or more runs between the separate and end parts of the fldChar element. Field Value: text in field-argument. Switches: Zero or more of the following field-specific-switches. \s field-argument Specifies that the list is to contain entries based on the style specified by text …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-10"></a>

## 2.16.5.10 — BARCODE

Source: [Part 4 §2.16.5.10, printed p. 1516, PDF p. 2305](../../../OpenXmlSpec.pdf#page=2305).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: BARCODE field-argument [ switch ] Description: Produces a postal bar code is a machine-readable form of address used by the U.S. Postal Service. The barcode is in the form of either a POSTNET delivery-point bar code or a Facing Identification Mark (FIM). text in field-argument can be either a postal address or a bookmark name. In the case of a postal address, all that is needed is a 5-digit or 9-digit ZIP code; the rest of the address is superfluous. Field Value: A postal bar code. Switches: Zero or more of the following field-specific-switches. \b Indicates that text in …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-11"></a>

## 2.16.5.11 — BIBLIOGRAPHY

Source: [Part 4 §2.16.5.11, printed p. 1517, PDF p. 2306](../../../OpenXmlSpec.pdf#page=2306).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: BIBLIOGRAPHY [ switch ] Description: Retrieves and displays the contents of the document's Bibliography part in the bibliographic style specified within the SelectedStyle attribute of the Sources (§7.6.2.60) element of the Bibliography part. Field Value: The formatted bibliographic data for all sources in the current document. Switches: The following field-specific-switch. \l field-argument The text in this switch's field-argument specifies the locale that shall be used in to format the bibliographic sources in the document that do not specify a locale using the LCID (§7.6.2.39) element. \f field-argument The text in this switch's field-argument specifies the locale that shall be …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-12"></a>

## 2.16.5.12 — BIDIOUTLINE

Source: [Part 4 §2.16.5.12, printed p. 1518, PDF p. 2307](../../../OpenXmlSpec.pdf#page=2307).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: BIDIOUTLINE Description: Sets the output as being right-to-left. This field is like AUTONUMOUT (§2.16.5.7), except for differences in Arabic/Hebrew numbering

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-13"></a>

## 2.16.5.13 — CITATION

Source: [Part 4 §2.16.5.13, printed p. 1518, PDF p. 2307](../../../OpenXmlSpec.pdf#page=2307).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: CITATION field-argument [ switch ] Description: Displays the contents of the Source (§7.6.2.59) element with a Tag (§7.6.2.65) element value matching field-argument using the bibliographic style specified within the SelectedStyle attribute of the Sources (§7.6.2.60) element of the Bibliography part. Field Value: The comments relating to the current document. Switches: The following field-specific-switch. \l field-argument The text in this switch's field-argument specifies the locale which shall be used in conjunction with the specified bibliographic style to format the citation in the document. \f field-argument The text in this switch's field-argument specifies the prefix which shall be prepended to the …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-14"></a>

## 2.16.5.14 — COMMENTS

Source: [Part 4 §2.16.5.14, printed p. 1520, PDF p. 2309](../../../OpenXmlSpec.pdf#page=2309).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: COMMENTS [ field-argument ] [ switch ] Description: Retrieves, and optionally sets, the comments relating to the current document, as recorded in the Description element of the Core File Properties part or, if field-argument is present, the comments specified by text in field-argument. Specifying a field-argument shall change Description to text. Field Value: The comments relating to the current document. Switches: One of the following general-formatting-switches: \* Caps, \* FirstCap, \* Lower, or \* Upper.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-15"></a>

## 2.16.5.15 — COMPARE

Source: [Part 4 §2.16.5.15, printed p. 1520, PDF p. 2309](../../../OpenXmlSpec.pdf#page=2309).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: COMPARE Expression-1 Operator Expression-2 Expression-1: expression Expression-2: expression Description: Compares the values designated by Expression-1 and Expression-2 using the operator designated by Operator.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-16"></a>

## 2.16.5.16 — CREATEDATE

Source: [Part 4 §2.16.5.16, printed p. 1521, PDF p. 2310](../../../OpenXmlSpec.pdf#page=2310).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: CREATEDATE [ switches ] Description: Retrieves the date and time at which the document was created, as recorded in the DateCreated element of the Core File Properties part. By default, the Gregorian calendar is used and the date-and-time- formatting-switch used is implementation-defined. Field Value: The date and time at which the document was created. Switches: Zero or one date-and-time-formatting-switch and zero or one of the following field-specific-switches. \h Use the Hijri/Lunar calendar. \s Use the Saka Era calendar.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-17"></a>

## 2.16.5.17 — DATABASE

Source: [Part 4 §2.16.5.17, printed p. 1522, PDF p. 2311](../../../OpenXmlSpec.pdf#page=2311).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: DATABASE [ switches ] Description: Inserts the results of a database query into a WordprocessingML table. If the number of columns is 62 or more, the field inserts the results of a query in columns separated by tabs. The DATABASE field contains all the information needed to connect to a database and perform an SQL query. Each time the field is updated, the database is queried again. Field Value: The results of a database query as a WordprocessingML table. Switches: Zero or more of the following field-specific-switches. \b field-argument The text in this switch's field-argument specifies which attributes of …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-18"></a>

## 2.16.5.18 — DATE

Source: [Part 4 §2.16.5.18, printed p. 1523, PDF p. 2312](../../../OpenXmlSpec.pdf#page=2312).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: DATE [ switches ] Description: Retrieves the current date and time. By default, the Gregorian calendar is used, and the date-and- time-formatting-switch used is implementation-defined. Field Value: The current date and time. Switches: Zero or one date-and-time-formatting-switch and zero or one of the following field-specific-switches. \h Use the Hijri/Lunar calendar. \l If no date-and-time-formatting-switch is used, the date shall use the date format last used by the hosting application when inserting a new DATE field. \s Use the Saka Era calendar.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-19"></a>

## 2.16.5.19 — DOCPROPERTY

Source: [Part 4 §2.16.5.19, printed p. 1524, PDF p. 2313](../../../OpenXmlSpec.pdf#page=2313).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: DOCPROPERTY docprop-category [ field-argument ] [ switches ] docprop-category: AUTHOR | BYTES | CATEGORY | CHARACTERS | CHARACTERSWITHSPACES | COMMENTS | COMPANY | CREATETIME | HYPERLINKBASE | KEYWORDS | LASTPRINTED | LASTSAVEDBY | LASTSAVEDTIME | LINES | MANAGER | NAMEOFAPPLICATION | ODMADOCID | PAGES | PARAGRAPHS | REVISIONNUMBER | SECURITY | SUBJECT | TEMPLATE | TITLE | TOTALEDITINGTIME | WORDS Description: Retrieves the indicated document information. For some combinations of DOCPROPERTY and docprop-category, there is an equivalent field, in which case, the description for the combination can be obtained from that field. For those combinations not having an equivalent …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-20"></a>

## 2.16.5.20 — DOCVARIABLE

Source: [Part 4 §2.16.5.20, printed p. 1526, PDF p. 2315](../../../OpenXmlSpec.pdf#page=2315).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: DOCVARIABLE field-argument Description: Inserts the string assigned to the document variable designated by text in field-argument. Each WordprocessingML document has a collection of variables. This field is used to access and display the contents of docVar (§2.15.1.30) elements in the Document Settings part. Field Value: The value of the specified document variable. Switches: None.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-21"></a>

## 2.16.5.21 — EDITTIME

Source: [Part 4 §2.16.5.21, printed p. 1527, PDF p. 2316](../../../OpenXmlSpec.pdf#page=2316).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: EDITTIME [ switch ] Description: Retrieves the total editing time, in minutes, since the document was created, as recorded in the TotalTime element of the Application-Defined File Properties part. By default, the numeric-formatting-switch or general-formatting-switch used is implementation-defined. Field Value: The total editing time, in minutes. Switches: Zero or one numeric-formatting-switch or general-formatting-switch.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-22"></a>

## 2.16.5.22 — EQ

Source: [Part 4 §2.16.5.22, printed p. 1527, PDF p. 2316](../../../OpenXmlSpec.pdf#page=2316).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: EQ eq-primary-switch [ switches ] ( [ eq-argument-list ] ) eq-argument-list is a list of arguments separated using a separator character. For implementations using a period (.) as the radix point, the separator character is a comma (,). For implementations using a comma (,) as the radix point, the separator character is a semicolon (;). Description: Computes the specified mathematical equation. Field Value: The result of the specified mathematical equation.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-23"></a>

## 2.16.5.23 — FILENAME

Source: [Part 4 §2.16.5.23, printed p. 1531, PDF p. 2320](../../../OpenXmlSpec.pdf#page=2320).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: FILENAME [ switch ] Description: Retrieves the name of the current document as stored on disk. Field Value: The name of the current document. Switches: One of the following general-formatting-switches: \* Caps, \* FirstCap, \* Lower, or \* Upper, and zero or one of the following field-specific-switches. \p Include the full file path name.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-24"></a>

## 2.16.5.24 — FILESIZE

Source: [Part 4 §2.16.5.24, printed p. 1531, PDF p. 2320](../../../OpenXmlSpec.pdf#page=2320).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: FILESIZE [ switches ] Description: Retrieves the size of the current document in bytes.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-25"></a>

## 2.16.5.25 — FILLIN

Source: [Part 4 §2.16.5.25, printed p. 1532, PDF p. 2321](../../../OpenXmlSpec.pdf#page=2321).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: FILLIN [ field-argument ] [ switch ] Description: Prompts the user to enter text. text in field-argument contains the prompt. The prompt is displayed each time the field is updated. When a new document is created based on a template containing FILLIN fields, those fields are updated automatically. Field Value: The user's response. Switches: Zero or more of the following field-specific-switches. \d field-argument The text in this switch's field-argument specifies a default response if one is not entered. If no default response is specified, the most recent response is used. To specify a blank entry as the default, field-argument …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-26"></a>

## 2.16.5.26 — FORMCHECKBOX

Source: [Part 4 §2.16.5.26, printed p. 1533, PDF p. 2322](../../../OpenXmlSpec.pdf#page=2322).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: FORMCHECKBOX Description: Inserts a check box style form field which, when the editing of form fields is enabled using the documentProtection element (§2.15.1.28), can be checked and unchecked. An instance of this field shall be accompanied by a use of the ffData element (§2.16.17) which contains the form field's properties. Field Value: A check box based on the properties of the ffData element (§2.16.17). Switches: None.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-27"></a>

## 2.16.5.27 — FORMDROPDOWN

Source: [Part 4 §2.16.5.27, printed p. 1533, PDF p. 2322](../../../OpenXmlSpec.pdf#page=2322).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: FORMDROPDOWN Description: Inserts a drop-down list style form field which, when the editing of form fields is enabled using the documentProtection element (§2.15.1.28), can be used to select an entry in the list. An instance of this field shall be accompanied by a use of the ffData element (§2.16.17) which contains the form field's properties. Field Value: A drop-down list based on the properties of the ffData element (§2.16.17). Switches: None.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-28"></a>

## 2.16.5.28 — FORMTEXT

Source: [Part 4 §2.16.5.28, printed p. 1533, PDF p. 2322](../../../OpenXmlSpec.pdf#page=2322).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: FORMTEXT Description: Inserts a text box style form field which, when the editing of form fields is enabled using the documentProtection element (§2.15.1.28), can be typed into. An instance of this field shall be accompanied by a use of the ffData element (§2.16.17) which contains the form field's properties. Field Value: A text box based on the properties of the ffData element (§2.16.17). Switches: None.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-29"></a>

## 2.16.5.29 — GOTOBUTTON

Source: [Part 4 §2.16.5.29, printed p. 1534, PDF p. 2323](../../../OpenXmlSpec.pdf#page=2323).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: GOTOBUTTON field-argument-1 field-argument-2 field-argument-1: expression field-argument-2: expression Description: Inserts a jump command, such that when it is activated, the insertion point of the document is moved to the location specified by text in field-argument-1. text can be a bookmark, a page number, or some other item (as described below). The page number can be a reference resulting from a REF field. The other items than can be locations are: a n annotation f n footnote l n line p n page s n section where n is an integer that designates the nth occurrence of the corresponding item (which …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-30"></a>

## 2.16.5.30 — GREETINGLINE

Source: [Part 4 §2.16.5.30, printed p. 1535, PDF p. 2324](../../../OpenXmlSpec.pdf#page=2324).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: GREETINGLINE [ switches ] Description: Inserts a mail merge greeting line. Field Value: The greeting line. Switches: Zero or more of the following field-specific-switches. \c field-argument The text in this switch's field-argument specifies the text to include in the merge field if the name field in the data source is blank. \c field-argument The text in this switch's field-argument specifies the format of the name included in the field. \l field-argument The text in this switch's field-argument specifies the language ID used to format the name. it defaults to the language ID of the first character of the document.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-31"></a>

## 2.16.5.31 — HYPERLINK

Source: [Part 4 §2.16.5.31, printed p. 1535, PDF p. 2324](../../../OpenXmlSpec.pdf#page=2324).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: HYPERLINK field-argument [ switches ] Description: When selected, causes control to jump to the location specified by text in field-argument. That location can be a bookmark or a URL. Field Value: None. Switches: Zero or more of the following field-specific-switches. \l field-argument text in this switch's field-argument specifies a location in the file, such as a bookmark, where this hyperlink will jump. \m Appends coordinates to a hyperlink for a server-side image map. \n Causes the destination site to be opened in a new window. \o field-argument text in this switch's field-argument specifies the ScreenTip text for the hyperlink. …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-32"></a>

## 2.16.5.32 — IF

Source: [Part 4 §2.16.5.32, printed p. 1536, PDF p. 2325](../../../OpenXmlSpec.pdf#page=2325).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: IF Expression-1 Operator Expression-2 field-argument-1 field-argument-2 Expression-1: expression Expression-2: expression field-argument-1: expression field-argument-2: expression Description: Compares the values designated by Expression-1 and Expression-2 using the operator designated by Operator. Operator can be any one of the six relational and equality operators specified for operator (§2.16.3.3). If Operator is = or <>, Expression-2 can contain a question mark (?) to represent any single character, or an asterisk (*) to represent any string of characters. The expression shall be enclosed in quotation marks so that it is compared as a character string. If an asterisk is used in Expression-2, the portion …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-33"></a>

## 2.16.5.33 — INCLUDEPICTURE

Source: [Part 4 §2.16.5.33, printed p. 1537, PDF p. 2326](../../../OpenXmlSpec.pdf#page=2326).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: INCLUDEPICTURE field-argument [ switches ] Description: Retrieves the picture contained in the document named by field-argument. If field-argument contains white space, it shall be enclosed in double quotes. If field-argument contains any backslash characters, each one shall be preceded directly by another backslash character. Field Value: The specified picture. Switches: Zero or more of the following field-specific-switches. \c field-argument If text in this switch's field-argument identifies the graphics filter to be used. \d Reduce the file size by not storing graphics data with the document.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-34"></a>

## 2.16.5.34 — INCLUDETEXT

Source: [Part 4 §2.16.5.34, printed p. 1537, PDF p. 2326](../../../OpenXmlSpec.pdf#page=2326).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: INCLUDETEXT field-argument-1 [ field-argument-2 ] [ switches ] field-argument-1: field-argument field-argument-2: field-argument Description: Inserts all or part of the text and graphics contained in the document named by field-argument-1. If the document is a WordprocessingML document, the portion marked by the optional bookmark field-argument- 2 is inserted. If no such bookmark is specified here, the whole document is inserted. If the document is an XML file, the fragment referred to by an XPath expression in the \x switch is inserted. If no such switch is specified, the whole XML file is inserted. If field-argument-1 contains white space, it shall …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-35"></a>

## 2.16.5.35 — INDEX

Source: [Part 4 §2.16.5.35, printed p. 1538, PDF p. 2327](../../../OpenXmlSpec.pdf#page=2327).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: INDEX [ switches ] Description: Builds an index using the index entries specified by XE fields (§2.16.5.79), and inserts that index at this place in the document. Each index entry and subentry is a separate paragraph unless the \r switch is used, in which case, an index entry and all its subentries together make up a paragraph. Field Value: The index. Switches: Zero or more of the following field-specific-switches. \b field- argument Builds an index for the portion of the document marked by the bookmark indicated by text in this switch's field-argument. \c field- argument Builds an index having …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-36"></a>

## 2.16.5.36 — INFO

Source: [Part 4 §2.16.5.36, printed p. 1541, PDF p. 2330](../../../OpenXmlSpec.pdf#page=2330).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: INFO info-category [ field-argument ] [ switches ] info-category: AUTHOR | COMMENTS | CREATEDATE | EDITTIME | FILENAME | FILESIZE | | KEYWORDS | LASTSAVEDBY | NUMCHARS | NUMPAGES | NUMWORDS | PRINTDATE | REVNUM | SAVEDATE | SUBJECT | TEMPLATE | TITLE A field of this kind is treated as if INFO was omitted and info-category was a field-type name.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-37"></a>

## 2.16.5.37 — KEYWORDS

Source: [Part 4 §2.16.5.37, printed p. 1541, PDF p. 2330](../../../OpenXmlSpec.pdf#page=2330).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: KEYWORDS [ field-argument ] [ switch ] Description: Retrieves, and optionally sets, the document's keywords, as recorded in the Keywords element of the Core File Properties part or, if field-argument is present, the subject specified by text in field-argument. Specifying a field-argument shall change Keywords to text. The Keywords element contains a string of text whose format and semantics is unspecified by this Office Open XML Standard. Field Value: The document's keywords Switches: One of the following general-formatting-switches: \* Caps, \* FirstCap, \* Lower, or \* Upper.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-38"></a>

## 2.16.5.38 — LASTSAVEDBY

Source: [Part 4 §2.16.5.38, printed p. 1542, PDF p. 2331](../../../OpenXmlSpec.pdf#page=2331).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: LASTSAVEDBY [ switch ] Description: Retrieves the name of the user who last modified and saved the current document, as recorded in the LastModifiedBy element of the Core File Properties part. Field Value: The name of the user who last modified and saved the current document. Switches: One of the following general-formatting-switches: \* Caps, \* FirstCap, \* Lower, or \* Upper.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-39"></a>

## 2.16.5.39 — LINK

Source: [Part 4 §2.16.5.39, printed p. 1542, PDF p. 2331](../../../OpenXmlSpec.pdf#page=2331).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: LINK field-argument-1 field-argument-2 [ field-argument-3 ] [ switches ] field-argument-1: field-argument field-argument-2: field-argument field-argument-3: field-argument Description: For information copied from another application, this field links that information to its original source file using OLE. The application type of the link information is specified by field-argument-1. The name and location of the source file is specified by field-argument-2. field-argument-3 specifies the portion of the source file that's being linked.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-40"></a>

## 2.16.5.40 — LISTNUM

Source: [Part 4 §2.16.5.40, printed p. 1543, PDF p. 2332](../../../OpenXmlSpec.pdf#page=2332).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: LISTNUM [ field-argument ] [ switches ] Description: Computes the next integral number from the current or a specific series, or a specific number from the next or specific series. This field can be used anywhere in a paragraph, not just at its start. A LISTNUM field can be incorporated into numbering from a simple or outline-numbered list. text in field-argument is used to associates a LISTNUM field with a specific list. To emulate the behavior of the AUTONUM (§2.16.5.5), AUTONUMLGL (§2.16.5.6), and AUTONUMOUT (§2.16.5.7) fields, use the list names NumberDefault, LegalDefault, and OutlineDefault names, respectively. By default, the …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-41"></a>

## 2.16.5.41 — MACROBUTTON

Source: [Part 4 §2.16.5.41, printed p. 1545, PDF p. 2334](../../../OpenXmlSpec.pdf#page=2334).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: MACROBUTTON field-argument-1 field-argument-2 field-argument-1: field-argument field-argument-2: field-argument Description: Allows the macro or command designated by text in field-argument-1 to be run. text in field- argument-2 designates the text or graphic to appear as the "button" that is selected to run the macro or command. Field Value: field-argument-2. Switches: None.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-42"></a>

## 2.16.5.42 — MERGEFIELD

Source: [Part 4 §2.16.5.42, printed p. 1545, PDF p. 2334](../../../OpenXmlSpec.pdf#page=2334).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: MERGEFIELD field-argument [ switch ] Description: Retrieves the name of a data field designated by text in field-argument within the merge characters in a mail merge main document. When the main document is merged with the selected data source, information from the specified data field is inserted in place of the merge field. The name designated by text shall match exactly the field name in the header record. Field Value: The name of a data field designated by text in field-argument. Switches: Zero or more of the following field-specific-switches. \b field-argument The text in this switch's field-argument specifies the …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-43"></a>

## 2.16.5.43 — MERGEREC

Source: [Part 4 §2.16.5.43, printed p. 1546, PDF p. 2335](../../../OpenXmlSpec.pdf#page=2335).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: MERGEREC Description: Results in «MERGEREC». Use this in a mail merge to print the number of the corresponding merged data record in each resulting merged document. The number reflects the sequential order of the data records that were selected and possibly sorted for merging with the active main document. It does not indicate the actual order of the records as they occur in the physical data source.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-44"></a>

## 2.16.5.44 — MERGESEQ

Source: [Part 4 §2.16.5.44, printed p. 1547, PDF p. 2336](../../../OpenXmlSpec.pdf#page=2336).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: MERGESEQ Description: Counts the number of data records that were successfully merged with the main document. Merged records are numbered starting from 1 each time documents are merged.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-45"></a>

## 2.16.5.45 — NEXT

Source: [Part 4 §2.16.5.45, printed p. 1547, PDF p. 2336](../../../OpenXmlSpec.pdf#page=2336).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: NEXT Description: Merges the next data record into the current resulting merged document, rather than starting a new merged document.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-46"></a>

## 2.16.5.46 — NEXTIF

Source: [Part 4 §2.16.5.46, printed p. 1548, PDF p. 2337](../../../OpenXmlSpec.pdf#page=2337).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: NEXTIF Expression-1 Operator Expression-2 Expression-1: expression Expression-2: expression Description: Compares the values designated by Expression-1 and Expression-2 using the operator designated by Operator. If the comparison is true, the next data record is merged into the current merge document. (Merge fields that follow the NEXTIF in the main document are replaced by values from the next data record rather than the current data record.) If the comparison is false, the next data record is merged into a new merge document. Operator can be any one of the six relational and equality operators specified for operator (§2.16.3.3). A NEXTIF fields …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-47"></a>

## 2.16.5.47 — NOTEREF

Source: [Part 4 §2.16.5.47, printed p. 1548, PDF p. 2337](../../../OpenXmlSpec.pdf#page=2337).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: NOTEREF field-argument [ switches ] Description: Inserts the mark of the footnote or endnote that is marked by the bookmark specified by text in field-argument. Field Value: The mark of the footnote or endnote. Switches: Zero or more of the following field-specific-switches. \f For a footnote, inserts the reference mark with the same character formatting as the Footnote Reference style. For an endnote, inserts the reference mark with the same character formatting as the Endnote Reference style. \h Inserts a hyperlink to the bookmarked endnote or footnote. \p Inserts the relative position of the footnote or endnote. If the …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-48"></a>

## 2.16.5.48 — NUMCHARS

Source: [Part 4 §2.16.5.48, printed p. 1549, PDF p. 2338](../../../OpenXmlSpec.pdf#page=2338).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: NUMCHARS [ switch ] Description: Retrieves the number of characters in the current document, as recorded in the Characters element of the Application-Defined File Properties part. Field Value: The number of characters in the current document. Switches: Zero or one numeric-formatting-switch or general-formatting-switch.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-49"></a>

## 2.16.5.49 — NUMPAGES

Source: [Part 4 §2.16.5.49, printed p. 1549, PDF p. 2338](../../../OpenXmlSpec.pdf#page=2338).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: NUMPAGES [ switch ] Description: Retrieves the number of pages in the current document, as recorded in the Pages element of the Application-Defined File Properties part. Field Value: The number of pages in the current document. Switches: Zero or one numeric-formatting-switch or general-formatting-switch.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-50"></a>

## 2.16.5.50 — NUMWORDS

Source: [Part 4 §2.16.5.50, printed p. 1550, PDF p. 2339](../../../OpenXmlSpec.pdf#page=2339).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: NUMWORDS [ switch ] Description: Retrieves the number of words in the current document, as recorded in the Words element of the Application-Defined File Properties part. Field Value: The number of words in the current document. Switches: Zero or one numeric-formatting-switch or general-formatting-switch.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-51"></a>

## 2.16.5.51 — PAGE

Source: [Part 4 §2.16.5.51, printed p. 1550, PDF p. 2339](../../../OpenXmlSpec.pdf#page=2339).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: PAGE [ switches ] Description: Retrieves the number of the current page. Field Value: The number of the current page. Switches: Zero or more general-formatting-switches.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-52"></a>

## 2.16.5.52 — PAGEREF

Source: [Part 4 §2.16.5.52, printed p. 1551, PDF p. 2340](../../../OpenXmlSpec.pdf#page=2340).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: PAGEREF field-argument [ switches ] Description: Inserts the number of the page containing the bookmark specified by text in field-argument for a cross-reference. Field Value: The number of the page containing the bookmark. Switches: Zero or one of the general-formatting-switches, zero or one of the numeric-formatting-switches, and zero or more of the following field-specific-switches. \h Creates a hyperlink to the bookmarked paragraph. \p Causes the field to display its position relative to the source bookmark. If the PAGEREF field is on the same page as the bookmark, it omits "on page #" and returns "above" or "below" only. If …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-53"></a>

## 2.16.5.53 — PRINT

Source: [Part 4 §2.16.5.53, printed p. 1551, PDF p. 2340](../../../OpenXmlSpec.pdf#page=2340).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: PRINT field-argument [ switches ] Description: Sends the printer-specific control code characters specified by text in field-argument to the selected printer. Field Value: None. Switches: Zero or more of the following field-specific-switches. \p field-argument-1 field-argument-2 Allows PostScript strings to be sent to the printer as native PostScript codes. PostScript commands embedded in the document are carried out in the order in which they are inserted. The y-coordinate space used for PostScript commands in as follows: The graphics origin (0,0) is in the lower-left corner of the page, and the positive directions are up and to the right. PostScript drawing …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-54"></a>

## 2.16.5.54 — PRINTDATE

Source: [Part 4 §2.16.5.54, printed p. 1552, PDF p. 2341](../../../OpenXmlSpec.pdf#page=2341).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: PRINTDATE [ switches ] Description: Retrieves the date and time on which the document was last printed, as recorded in the LastPrinted element of the Core File Properties part. By default, the Gregorian calendar is used and the date- and-time-formatting-switch used is implementation-defined. For a document that has never been printed, the date and time corresponds to 0000-00-00T00:00:00 local time and each text component is XXX. Field Value: The date and time on which the document was last printed. Switches: Zero or one date-and-time-formatting-switch and zero or one of the following field-specific-switches. \h Use the Hijri/Lunar calendar. \s Use …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-55"></a>

## 2.16.5.55 — PRIVATE

Source: [Part 4 §2.16.5.55, printed p. 1553, PDF p. 2342](../../../OpenXmlSpec.pdf#page=2342).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: PRIVATE Description: Provides a private storage area. This field is used to store data for documents converted from other file formats. The field contains data needed for converting a document back to its original file format. A PRIVATE field is formatted as hidden text. Field Value: None. Switches: None.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-56"></a>

## 2.16.5.56 — QUOTE

Source: [Part 4 §2.16.5.56, printed p. 1553, PDF p. 2342](../../../OpenXmlSpec.pdf#page=2342).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: QUOTE field-argument Description: Retrieves the text specified by text in field-argument. This text can include any other fields except AUTONUM, AUTONUMLGL, AUTONUMOUT, and SYMBOL. Field Value: The specified text. Switches: One or more of the date-and-time-formatting-switch, general-formatting-switch, or date-and-time- formatting-switches, depending on the type of field-argument.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-57"></a>

## 2.16.5.57 — RD

Source: [Part 4 §2.16.5.57, printed p. 1554, PDF p. 2343](../../../OpenXmlSpec.pdf#page=2343).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: RD field-argument [ switch ] Description: field-argument identifies a file to include when creating a table of contents, a table of authorities, or an index using a TOC (§2.16.5.75), TOA (§2.16.5.74), or INDEX field (§2.16.5.35). RD fields that reference a series of files must be in the same order as the files in the final document. If the location includes a long file name containing spaces, field-argument shall contain delimiting quotes. A single backslash in the file path shall be preceded directly by a backslash. For a complex field implementation in XML the optional field-value storage is not needed. …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-58"></a>

## 2.16.5.58 — REF

Source: [Part 4 §2.16.5.58, printed p. 1554, PDF p. 2343](../../../OpenXmlSpec.pdf#page=2343).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: [ REF ] field-argument [ switches ] Description: Inserts the text or graphics represented by the bookmark specified by text in field-argument. The bookmark shall be defined in the current document. Provided the bookmark name is not exactly the same as a field name, the REF prefix can be omitted. If the text marked by the bookmark contains a paragraph mark, the text preceding the REF field assumes the formatting of the paragraph in the bookmark. Field Value: The specified text or graphics. Switches: One of the following general-formatting-switches: \* Caps, \* FirstCap, \* Lower, or \* Upper, and …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-59"></a>

## 2.16.5.59 — REVNUM

Source: [Part 4 §2.16.5.59, printed p. 1555, PDF p. 2344](../../../OpenXmlSpec.pdf#page=2344).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: REVNUM Description: Retrieves the document's revision number (which indicates the number of times the document has been saved), as recorded in the Revision element of the Core File Properties part. Field Value: The document's revision number. Switches: None.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-60"></a>

## 2.16.5.60 — SAVEDATE

Source: [Part 4 §2.16.5.60, printed p. 1556, PDF p. 2345](../../../OpenXmlSpec.pdf#page=2345).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: SAVEDATE [ switches ] Description: Retrieves the date and time on which the document was last saved, as recorded in the DateModified element of the Core File Properties part. By default, the Gregorian calendar is used and the date- and-time-formatting-switch used is implementation-defined. For a document that has never been saved, the date and time corresponds to 0000-00-00T00:00:00 local time and each text component is XXX. Field Value: The date and time on which the document was last saved. Switches: Zero or one date-and-time-formatting-switch and zero or one of the following field-specific-switches. \h Use the Hijri/Lunar calendar. \s Use …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-61"></a>

## 2.16.5.61 — SECTION

Source: [Part 4 §2.16.5.61, printed p. 1557, PDF p. 2346](../../../OpenXmlSpec.pdf#page=2346).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: SECTION [ switches ] Description: Retrieves the number of the current section. Field Value: The number of the current section. Switches: Zero or more general-formatting-switches.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-62"></a>

## 2.16.5.62 — SECTIONPAGES

Source: [Part 4 §2.16.5.62, printed p. 1557, PDF p. 2346](../../../OpenXmlSpec.pdf#page=2346).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: SECTIONPAGES [ switches ] Description: Retrieves the number of the current page within the current section. Field Value: The number of the current page within the current section. Switches: Zero or more general-formatting-switches.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-63"></a>

## 2.16.5.63 — SEQ

Source: [Part 4 §2.16.5.63, printed p. 1558, PDF p. 2347](../../../OpenXmlSpec.pdf#page=2347).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: SEQ identifier [ field-argument ] [ switches ] Description: Sequentially numbers chapters, tables, figures, and other user-defined lists of items in a document. If an item and its SEQ field are added, deleted, or moved, updating the remaining SEQ fields in the document reflects the new sequence. A SEQ field in a header, footer, annotation, or footnote shall NOT affect the sequence numbering that results from SEQ fields in the document text.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-64"></a>

## 2.16.5.64 — SET

Source: [Part 4 §2.16.5.64, printed p. 1559, PDF p. 2348](../../../OpenXmlSpec.pdf#page=2348).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: SET field-argument-1 field-argument-2 field-argument-1: field-argument field-argument-2: field-argument Description: Defines the bookmark name specified by field-argument-1 to represent the information specified by field-argument-2. Field Value: None. Switches: None.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-65"></a>

## 2.16.5.65 — SKIPIF

Source: [Part 4 §2.16.5.65, printed p. 1560, PDF p. 2349](../../../OpenXmlSpec.pdf#page=2349).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: SKIP Expression-1 Operator Expression-2 Expression-1: expression Expression-2: expression Description: Compares the values designated by Expression-1 and Expression-2 using the operator designated by Operator. If the comparison is true, SKIPIF cancels the current merge document, moves to the next in the data source, and starts a new merge document. If the comparison is false, the current merge document is continued. Operator can be any one of the six relational and equality operators specified for operator (§2.16.3.3). Field Value: None. Switches: None.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-66"></a>

## 2.16.5.66 — STYLEREF

Source: [Part 4 §2.16.5.66, printed p. 1560, PDF p. 2349](../../../OpenXmlSpec.pdf#page=2349).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: STYLEREF field-argument [ switches ] Description: Inserts the nearest piece of text prior to this field that is formatted by the style whose name is specified by text in field-argument. The style can be a paragraph style or a character style. When this field is used in a header or footer, it results in the first or the last text formatted with the specified style on the current page, allowing for dictionary-style headers or footers. The location at which a STYLEREF field is inserted determines the direction searched for the style, as follows:  In document text, by default, …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-67"></a>

## 2.16.5.67 — SUBJECT

Source: [Part 4 §2.16.5.67, printed p. 1562, PDF p. 2351](../../../OpenXmlSpec.pdf#page=2351).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: SUBJECT [ field-argument ] [ switch ] Description: Retrieves, and optionally sets, the document's subject, as recorded in the Subject element of the Core File Properties part or, if field-argument is present, the subject specified by text in field-argument. Specifying a field-argument shall change Subject to text. Field Value: The document's subject. Switches: One of the following general-formatting-switches: \* Caps, \* FirstCap, \* Lower, or \* Upper.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-68"></a>

## 2.16.5.68 — SYMBOL

Source: [Part 4 §2.16.5.68, printed p. 1562, PDF p. 2351](../../../OpenXmlSpec.pdf#page=2351).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: SYMBOL field-argument [ switches ] Description: Retrieves the character whose code point value is specified in decimal or hexadecimal (by using a leading 0x or 0X) by text in field-argument. The formatting switches over ride any formatting applied directly to the result. The XML generated for a complex field implementation shall not have the optional field value stored. Field Value: The specified character. Switches: Zero or more of the following field-specific-switches. \a Interprets text in field-argument as the value of an ANSI character. \f field-argument Interprets text in the switch's field-argument as the name of the font from which …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-69"></a>

## 2.16.5.69 — TA

Source: [Part 4 §2.16.5.69, printed p. 1563, PDF p. 2352](../../../OpenXmlSpec.pdf#page=2352).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: TA [ switches ] Description: Defines the text and page number for a table of authorities entry, which is used by a TOA field (§2.16.5.74). Field Value: None. Switches: Zero or one of the following field-specific-switches. \b Applies bold formatting to the page number for the entry. If the table of authorities style for the entry already has bold formatting, \b removes it. \c field-argument text in this switch's field-argument specifies the integral entry category, which is a number that corresponds to the order of categories. The number determines how citations are grouped in tables of authorities. If \c …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-70"></a>

## 2.16.5.70 — TC

Source: [Part 4 §2.16.5.70, printed p. 1564, PDF p. 2353](../../../OpenXmlSpec.pdf#page=2353).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: TC field-argument [ switches ] Description: Defines the text and page number for a table of contents (including a table of figures) entry, which is used by a TOC field (§2.16.5.75). The text of the entry is text in field-argument. Field Value: None. Switches: Zero or one of the following field-specific-switches. \f field-argument The type of items collected in a particular contents list. Use a unique Type identifier (typically a letter from A-Z) for each type of list. For example, to build a list of illustrations, mark each illustration with a field such as TC "Illustration 1" \f i …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-71"></a>

## 2.16.5.71 — TEMPLATE

Source: [Part 4 §2.16.5.71, printed p. 1565, PDF p. 2354](../../../OpenXmlSpec.pdf#page=2354).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: TEMPLATE [ switch ] Description: Retrieves the disk file name of the template used by the current document. Field Value: The disk file name of the template used by the current document. Switches: One of the following general-formatting-switches: \* Caps, \* FirstCap, \* Lower, or \* Upper, and zero or one of the following field-specific-switches. \p Include the full file path name.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-72"></a>

## 2.16.5.72 — TIME

Source: [Part 4 §2.16.5.72, printed p. 1565, PDF p. 2354](../../../OpenXmlSpec.pdf#page=2354).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: TIME [ switch ] Description: Retrieves the current date and time. The Gregorian calendar is always used. By default, the date- and-time-formatting-switch used is implementation-defined. Field Value: The current date and time. Switches: Zero or one date-and-time-formatting-switch.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-73"></a>

## 2.16.5.73 — TITLE

Source: [Part 4 §2.16.5.73, printed p. 1566, PDF p. 2355](../../../OpenXmlSpec.pdf#page=2355).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: TITLE [ field-argument ] [ switch ] Description: Retrieves, and optionally sets, the document's title, as recorded in the Title element of the Core File Properties part or, if field-argument is present, the name specified by text in field-argument. Specifying a field-argument shall change Title to text. Field Value: The document's title. Switches: One of the following general-formatting-switches: \* Caps, \* FirstCap, \* Lower, or \* Upper.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-74"></a>

## 2.16.5.74 — TOA

Source: [Part 4 §2.16.5.74, printed p. 1567, PDF p. 2356](../../../OpenXmlSpec.pdf#page=2356).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: TOA [ switches ] Description: Builds a table of authorities (that is, a list of the references in a legal document, such as references to cases, statutes, and rules, along with the numbers of the pages on which the references appear) using the entries specified by TA fields (§2.16.5.69). Field Value: The table of authorities. Switches: Zero or more of the following field-specific-switches. \b field-argument Includes entries only from the portion of the document marked by the bookmark specified by text in this switch's field-argument. \c field-argument Includes the entries whose integral category is that specified by text in …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-75"></a>

## 2.16.5.75 — TOC

Source: [Part 4 §2.16.5.75, printed p. 1568, PDF p. 2357](../../../OpenXmlSpec.pdf#page=2357).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: TOC [ switches ] Description: Builds a table of contents (which can also be a table of figures) using the entries specified by TC fields (§2.16.5.70), their heading levels, and specified styles, and inserts that table at this place in the document. Each table entry is a separate paragraph. Field Value: The table of contents. Switches: Zero or more of the following field-specific-switches. \a field-argument Includes captioned items, but omits caption labels and numbers. The identifier designated by text in this switch's field-argument corresponds to the caption label. Use \c to build a table of captions with labels and …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-76"></a>

## 2.16.5.76 — USERADDRESS

Source: [Part 4 §2.16.5.76, printed p. 1570, PDF p. 2359](../../../OpenXmlSpec.pdf#page=2359).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: USERADDRESS [ field-argument ] [ switch ] Description: Retrieves the current user's postal address or, if field-argument is present, the address specified by text in field-argument. Specifying a field-argument shall not change the address of the current user. Field Value: A postal address. Switches: One of the following general-formatting-switches: \* Caps, \* FirstCap, \* Lower, or \* Upper.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-77"></a>

## 2.16.5.77 — USERINITIALS

Source: [Part 4 §2.16.5.77, printed p. 1570, PDF p. 2359](../../../OpenXmlSpec.pdf#page=2359).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: USERINITIALS [ field-argument ] [ switch ] Description: Retrieves the current user's initials or, if field-argument is present, the initials specified by text in field-argument. Specifying a field-argument shall not change the initials of the current user. Field Value: The set of initials. Switches: One of the following general-formatting-switches: \* Caps, \* FirstCap, \* Lower, or \* Upper.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-78"></a>

## 2.16.5.78 — USERNAME

Source: [Part 4 §2.16.5.78, printed p. 1571, PDF p. 2360](../../../OpenXmlSpec.pdf#page=2360).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: USERNAME [ field-argument ] [ switch ] Description: Retrieves the current user's name or, if field-argument is present, the name specified by text in field-argument. Specifying a field-argument shall not change the name of the current user. Field Value: The name. Switches: One of the following general-formatting-switches: \* Caps, \* FirstCap, \* Lower, or \* Upper.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-5-79"></a>

## 2.16.5.79 — XE

Source: [Part 4 §2.16.5.79, printed p. 1571, PDF p. 2360](../../../OpenXmlSpec.pdf#page=2360).

**Kind:** field/topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Syntax: XE field-argument [ switches ] Description: Defines the text and page number for an index entry, which is used by an INDEX field (§2.16.5.35). The text of the entry is text in field-argument. To indicate a subentry, the main entry text and the subentry text shall be separated by a colon (:). Subentries beyond one level are permitted. Field Value: None. Switches: Zero or one of the following field-specific-switches. \b Applies bold formatting to the entry's page number. However, if the index style for that entry is already bold, this switch removes that formatting for that entry. \f field-argument …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
