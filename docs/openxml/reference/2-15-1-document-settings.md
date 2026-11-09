# 2.15.1 — Document Settings

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.15.1. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Classify each setting as layout-affecting, document-behavior, security/preservation, or UI-only. Apply layout-affecting settings early; do not implement editing/printing UI behavior in the PDF renderer.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.15.1](#s-2-15-1) | Document Settings | topic |
| [2.15.1.1](#s-2-15-1-1) | activeWritingStyle (Grammar Checking Settings) | element |
| [2.15.1.2](#s-2-15-1-2) | alignBordersAndEdges (Align Paragraph and Table Borders with Page Border) | element |
| [2.15.1.3](#s-2-15-1-3) | alwaysMergeEmptyNamespace (Do Not Mark Custom XML Elements With No Namespace As  Invalid) 1109 2.15.1.4 alwaysShowPlaceholderText (Use Custom XML Element Names as Default Placeholder Text) | element |
| [2.15.1.4](#s-2-15-1-4) | alwaysShowPlaceholderText (Use Custom XML Element Names as Default Placeholder Text) | element |
| [2.15.1.5](#s-2-15-1-5) | attachedSchema (Attached Custom XML Schema) | element |
| [2.15.1.6](#s-2-15-1-6) | attachedTemplate (Attached Document Template) | element |
| [2.15.1.7](#s-2-15-1-7) | autoCaption (Single Automatic Captioning Setting) | element |
| [2.15.1.8](#s-2-15-1-8) | autoCaptions (Automatic Captioning Settings) | element |
| [2.15.1.9](#s-2-15-1-9) | autoFormatOverride (Allow Automatic Formatting to Override Formatting Protection Settings)1117  2.15.1.10 autoHyphenation (Automatically Hyphenate Document Contents When Displayed) | element |
| [2.15.1.10](#s-2-15-1-10) | autoHyphenation (Automatically Hyphenate Document Contents When Displayed) | element |
| [2.15.1.11](#s-2-15-1-11) | bookFoldPrinting (Book Fold Printing) | element |
| [2.15.1.12](#s-2-15-1-12) | bookFoldPrintingSheets (Number of Pages Per Booklet) | element |
| [2.15.1.13](#s-2-15-1-13) | bookFoldRevPrinting (Reverse Book Fold Printing) | element |
| [2.15.1.14](#s-2-15-1-14) | bordersDoNotSurroundFooter (Page Border Excludes Footer) | element |
| [2.15.1.15](#s-2-15-1-15) | bordersDoNotSurroundHeader (Page Border Excludes Header) | element |
| [2.15.1.16](#s-2-15-1-16) | caption (Single Caption Type Definition) | element |
| [2.15.1.17](#s-2-15-1-17) | captions (Caption Settings) | element |
| [2.15.1.18](#s-2-15-1-18) | characterSpacingControl (Character-Level Whitespace Compression) | element |
| [2.15.1.19](#s-2-15-1-19) | clickAndTypeStyle (Paragraph Style Applied to Automatically Generated Paragraphs) | element |
| [2.15.1.20](#s-2-15-1-20) | clrSchemeMapping (Theme Color Mappings) | element |
| [2.15.1.21](#s-2-15-1-21) | consecutiveHyphenLimit (Maximum Number of Consecutively Hyphenated Lines) | element |
| [2.15.1.22](#s-2-15-1-22) | decimalSymbol (Radix Point for Field Code Evaluation) | element |
| [2.15.1.23](#s-2-15-1-23) | defaultTableStyle (Default Table Style for Newly Inserted Tables) | element |
| [2.15.1.24](#s-2-15-1-24) | defaultTabStop (Distance Between Automatic Tab Stops) | element |
| [2.15.1.25](#s-2-15-1-25) | displayBackgroundShape (Display Background Objects When Displaying Document) | element |
| [2.15.1.26](#s-2-15-1-26) | displayHorizontalDrawingGridEvery (Distance between Horizontal Gridlines) | element |
| [2.15.1.27](#s-2-15-1-27) | displayVerticalDrawingGridEvery (Distance between Vertical Gridlines) | element |
| [2.15.1.28](#s-2-15-1-28) | documentProtection (Document Editing Restrictions) | element |
| [2.15.1.29](#s-2-15-1-29) | documentType (Document Classification) | element |
| [2.15.1.30](#s-2-15-1-30) | docVar (Single Document Variable) | element |
| [2.15.1.31](#s-2-15-1-31) | docVars (Document Variables) | element |
| [2.15.1.32](#s-2-15-1-32) | doNotAutoCompressPictures (Do Not Automatically Compress Images) | element |
| [2.15.1.33](#s-2-15-1-33) | doNotDemarcateInvalidXml (Do Not Show Visual Indicator For Invalid Custom XML Markup) 1176  2.15.1.34 doNotDisplayPageBoundaries (Do Not Display Visual Boundary For Header/Footer or Between Pages) 1177 2.15.1.35 doNotEmbedSmartTags (Remove Smart Tags When Saving) | element |
| [2.15.1.34](#s-2-15-1-34) | doNotDisplayPageBoundaries (Do Not Display Visual Boundary For Header/Footer or Between  Pages) 1177 2.15.1.35 doNotEmbedSmartTags (Remove Smart Tags When Saving) | element |
| [2.15.1.35](#s-2-15-1-35) | doNotEmbedSmartTags (Remove Smart Tags When Saving) | element |
| [2.15.1.36](#s-2-15-1-36) | doNotHyphenateCaps (Do Not Hyphenate Words in ALL CAPITAL LETTERS) | element |
| [2.15.1.37](#s-2-15-1-37) | doNotIncludeSubdocsInStats (Do Not Include Content in Text Boxes, Footnotes, and Endnotes in  Document Statistics) | element |
| [2.15.1.38](#s-2-15-1-38) | doNotShadeFormData (Do Not Show Visual Indicator For Form Fields) | element |
| [2.15.1.39](#s-2-15-1-39) | doNotTrackFormatting (Do Not Track Formatting Revisions When Tracking Revisions) | element |
| [2.15.1.40](#s-2-15-1-40) | doNotTrackMoves (Do Not Use Move Syntax When Tracking Revisions) | element |
| [2.15.1.41](#s-2-15-1-41) | doNotUseMarginsForDrawingGridOrigin (Do Not Use Margins for Drawing Grid Origin) | element |
| [2.15.1.42](#s-2-15-1-42) | doNotValidateAgainstSchema (Do Not Validate Custom XML Markup Against Schemas) | element |
| [2.15.1.43](#s-2-15-1-43) | drawingGridHorizontalOrigin (Drawing Grid Horizontal Origin Point) | element |
| [2.15.1.44](#s-2-15-1-44) | drawingGridHorizontalSpacing (Drawing Grid Horizontal Grid Unit Size) | element |
| [2.15.1.45](#s-2-15-1-45) | drawingGridVerticalOrigin (Drawing Grid Vertical Origin Point) | element |
| [2.15.1.46](#s-2-15-1-46) | drawingGridVerticalSpacing (Drawing Grid Vertical Grid Unit Size) | element |
| [2.15.1.47](#s-2-15-1-47) | forceUpgrade (Upgrade Document on Open) | element |
| [2.15.1.48](#s-2-15-1-48) | formsDesign (Structured Document Tag Placeholder Text Should be Resaved) | element |
| [2.15.1.49](#s-2-15-1-49) | gutterAtTop (Position Gutter At Top of Page) | element |
| [2.15.1.50](#s-2-15-1-50) | hdrShapeDefaults (Default Properties for VML Objects in Header and Footer) | element |
| [2.15.1.51](#s-2-15-1-51) | hideGrammaticalErrors (Do Not Display Visual Indication of Grammatical Errors) | element |
| [2.15.1.52](#s-2-15-1-52) | hideSpellingErrors (Do Not Display Visual Indication of Spelling Errors) | element |
| [2.15.1.53](#s-2-15-1-53) | hyphenationZone (Hyphenation Zone) | element |
| [2.15.1.54](#s-2-15-1-54) | ignoreMixedContent (Ignore Mixed Content When Validating Custom XML Markup) | element |
| [2.15.1.55](#s-2-15-1-55) | linkStyles (Automatically Update Styles From Document Template) | element |
| [2.15.1.56](#s-2-15-1-56) | listSeparator (List Separator for Field Code Evaluation) | element |
| [2.15.1.57](#s-2-15-1-57) | mirrorMargins (Mirror Page Margins) | element |
| [2.15.1.58](#s-2-15-1-58) | noLineBreaksAfter (Custom Set of Characters Which Cannot End a Line) | element |
| [2.15.1.59](#s-2-15-1-59) | noLineBreaksBefore (Custom Set Of Characters Which Cannot Begin A Line) | element |
| [2.15.1.60](#s-2-15-1-60) | noPunctuationKerning (Never Kern Punctuation Characters) | element |
| [2.15.1.61](#s-2-15-1-61) | printFormsData (Only Print Form Field Content) | element |
| [2.15.1.62](#s-2-15-1-62) | printFractionalCharacterWidth (Print Fractional Character Widths) | element |
| [2.15.1.63](#s-2-15-1-63) | printPostScriptOverText (Print PostScript Codes With Document Text) | element |
| [2.15.1.64](#s-2-15-1-64) | printTwoOnOne (Print Two Pages Per Sheet) | element |
| [2.15.1.65](#s-2-15-1-65) | proofState (Spelling and Grammatical Checking State) | element |
| [2.15.1.66](#s-2-15-1-66) | readModeInkLockDown (Freeze Document Layout) | element |
| [2.15.1.67](#s-2-15-1-67) | removeDateAndTime (Remove Date and Time from Annotations) | element |
| [2.15.1.68](#s-2-15-1-68) | removePersonalInformation (Remove Personal Information from Document Properties) | element |
| [2.15.1.69](#s-2-15-1-69) | revisionView (Visibility of Annotation Types) | element |
| [2.15.1.70](#s-2-15-1-70) | rsid (Single Session Revision Save ID) | element |
| [2.15.1.71](#s-2-15-1-71) | rsidRoot (Original Document Revision Save ID) | element |
| [2.15.1.72](#s-2-15-1-72) | rsids (Listing of All Revision Save ID Values) | element |
| [2.15.1.73](#s-2-15-1-73) | saveFormsData (Only Save Form Field Content) | element |
| [2.15.1.74](#s-2-15-1-74) | saveInvalidXml (Allow Saving Document As XML File When Custom XML Markup Is Invalid) | element |
| [2.15.1.75](#s-2-15-1-75) | savePreviewPicture (Generate Thumbnail For Document On Save) | element |
| [2.15.1.76](#s-2-15-1-76) | saveThroughXslt (Custom XSL Transform To Use When Saving As XML File) | element |
| [2.15.1.77](#s-2-15-1-77) | saveXmlDataOnly (Only Save Custom XML Markup) | element |
| [2.15.1.78](#s-2-15-1-78) | settings (Document Settings) | element |
| [2.15.1.79](#s-2-15-1-79) | shapeDefaults (Default Properties for VML Objects in Main Document) | element |
| [2.15.1.80](#s-2-15-1-80) | showEnvelope (Show E-Mail Message Header) | element |
| [2.15.1.81](#s-2-15-1-81) | showXMLTags (Show Visual Indicators for Custom XML Markup Start/End Locations) | element |
| [2.15.1.82](#s-2-15-1-82) | smartTagType (Supplementary Smart Tag Information) | element |
| [2.15.1.83](#s-2-15-1-83) | strictFirstAndLastChars (Use Strict Kinsoku Rules for Japanese Text) | element |
| [2.15.1.84](#s-2-15-1-84) | styleLockQFSet (Prevent Replacement of Styles Part) | element |
| [2.15.1.85](#s-2-15-1-85) | styleLockTheme (Prevent Modification of Themes Part) | element |
| [2.15.1.86](#s-2-15-1-86) | stylePaneFormatFilter (Suggested Filtering for List of Document Styles) | element |
| [2.15.1.87](#s-2-15-1-87) | stylePaneSortMethod (Suggested Sorting for List of Document Styles) | element |
| [2.15.1.88](#s-2-15-1-88) | summaryLength (Percentage of Document to Use When Generating Summary) | element |
| [2.15.1.89](#s-2-15-1-89) | themeFontLang (Theme Font Languages) | element |
| [2.15.1.90](#s-2-15-1-90) | trackRevisions (Track Revisions to Document) | element |
| [2.15.1.91](#s-2-15-1-91) | updateFields (Automatically Recalculate Fields on Open) | element |
| [2.15.1.92](#s-2-15-1-92) | useXSLTWhenSaving (Save Document as XML File through Custom XSL Transform) | element |
| [2.15.1.93](#s-2-15-1-93) | view (Document View Setting) | element |
| [2.15.1.94](#s-2-15-1-94) | writeProtection (Write Protection) | element |
| [2.15.1.95](#s-2-15-1-95) | zoom (Magnification Setting) | element |

<a id="s-2-15-1"></a>

## 2.15.1 — Document Settings

Source: [Part 4 §2.15.1, printed p. 1105, PDF p. 1894](../../../OpenXmlSpec.pdf#page=1894).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

The first group of settings stored in WordprocessingML is document settings. These settings specify all document-level properties which affect the handling of the current document.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-1"></a>

## 2.15.1.1 — activeWritingStyle (Grammar Checking Settings)

Source: [Part 4 §2.15.1.1, printed p. 1105, PDF p. 1894](../../../OpenXmlSpec.pdf#page=1894).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies information about the parameters of the grammar checking which was performed on the contents of the current WordprocessingML document.

**XML:** `w:activeWritingStyle`.

**SDK candidates:** `Wordprocessing.ActiveWritingStyle`.

**Schema type declarations:** `CT_WritingStyle`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_Lang`, `ST_OnOff`, `ST_String`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `lang` | `ST_Lang` | required | — |
| `vendorID` | `ST_DecimalNumber` | required | — |
| `dllVersion` | `ST_DecimalNumber` | required | — |
| `nlCheck` | `ST_OnOff` | optional | — |
| `checkStyle` | `ST_OnOff` | required | — |
| `appName` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-2"></a>

## 2.15.1.2 — alignBordersAndEdges (Align Paragraph and Table Borders with Page Border)

Source: [Part 4 §2.15.1.2, printed p. 1107, PDF p. 1896](../../../OpenXmlSpec.pdf#page=1896).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that paragraph borders specified using the pBdr element (§2.3.1.24) and table borders using the tblBorders element (§2.4.37) shall be adjusted to align with extents of the page border defined using the pgBorders element (§2.6.10) if the spacing between these borders is less than or equal to 10.5 points (one character width) or less from the page border. The presence of this setting shall ensure there are no gaps of one character width or less between adjoining page and paragraph/table borders, as borders which are perfectly aligning shall not be displayed in favor of the intervening page border. …

**XML:** `w:alignBordersAndEdges`.

**SDK candidates:** `Wordprocessing.AlignBorderAndEdges`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-3"></a>

## 2.15.1.3 — alwaysMergeEmptyNamespace (Do Not Mark Custom XML Elements With No Namespace As  Invalid) 1109 2.15.1.4 alwaysShowPlaceholderText (Use Custom XML Element Names as Default Placeholder Text)

Source: [Part 4 §2.15.1.3, printed p. 1110, PDF p. 1899](../../../OpenXmlSpec.pdf#page=1899).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Namespace As Invalid) This element specifies whether custom XML markup specified via the customXml element which has no associated namespace shall be treated as an error and moved into a special error namespace (for the purposes of validation) when the document is opened. If this element is turned on, when an application determines that the current XML markup is in the empty namespace, those elements shall not automatically be moved into an error namespace. If this element is not present in a WordprocessingML document than custom XML markup which has no associated namespace shall be treated as an error and …

**XML:** `w:alwaysMergeEmptyNamespace`.

**SDK candidates:** `Wordprocessing.AlwaysMergeEmptyNamespace`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-4"></a>

## 2.15.1.4 — alwaysShowPlaceholderText (Use Custom XML Element Names as Default Placeholder Text)

Source: [Part 4 §2.15.1.4, printed p. 1110, PDF p. 1899](../../../OpenXmlSpec.pdf#page=1899).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Placeholder Text) This element specifies that each custom XML element specified using the customXml element within this document shall always show some form of in-document placeholder text presentation when it contains no run content. If the placeholder element (§2.5.2.24) is present in the custom XML element's properties, then this is the placeholder text displayed and this effect has no effect. If the placeholder element is omitted, then the application shall use the name of the element to generate default placeholder text in its place. If this element is omitted, then custom XML markup which does not contain a placeholder element …

**XML:** `w:alwaysShowPlaceholderText`.

**SDK candidates:** `Wordprocessing.AlwaysShowPlaceholderText`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-5"></a>

## 2.15.1.5 — attachedSchema (Attached Custom XML Schema)

Source: [Part 4 §2.15.1.5, printed p. 1111, PDF p. 1900](../../../OpenXmlSpec.pdf#page=1900).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the custom XML schema whose target namespace matches the value specified in the val attribute should be associated with this document when it is loaded, if such a schema is available to the hosting application. Applications may also load and utilize any additional schemas as well as those explicitly mentioned here.

**XML:** `w:attachedSchema`.

**SDK candidates:** `Wordprocessing.AttachedSchema`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-6"></a>

## 2.15.1.6 — attachedTemplate (Attached Document Template)

Source: [Part 4 §2.15.1.6, printed p. 1113, PDF p. 1902](../../../OpenXmlSpec.pdf#page=1902).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the location of a document template which shall be attached to the current WordprocessingML document if it is accessible and of a format supported by an application. Specifically, this element's val attribute shall contain the file path of the associated document template. If this element is omitted, then the document shall not have an attached document template, and applications should use their default template in its place.

**XML:** `w:attachedTemplate`.

**SDK candidates:** `Wordprocessing.AttachedTemplate`.

**Schema type declarations:** `CT_Rel`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `r:id` | `reference/inline` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-7"></a>

## 2.15.1.7 — autoCaption (Single Automatic Captioning Setting)

Source: [Part 4 §2.15.1.7, printed p. 1114, PDF p. 1903](../../../OpenXmlSpec.pdf#page=1903).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies what type(s) of objects shall automatically labeled with captions (§2.15.1.17), and with which captions the specified objects shall be labeled as defined in the caption element (§2.15.1.16).

**XML:** `w:autoCaption`.

**SDK candidates:** `Wordprocessing.AutoCaption`.

**Schema type declarations:** `CT_AutoCaption`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** Parent Elements autoCaptions (§2.15.1.8).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `name` | `ST_String` | required | — |
| `caption` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-8"></a>

## 2.15.1.8 — autoCaptions (Automatic Captioning Settings)

Source: [Part 4 §2.15.1.8, printed p. 1116, PDF p. 1905](../../../OpenXmlSpec.pdf#page=1905).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that one or more types of objects, when inserted into a WordprocessingML document, will automatically be labeled with a specific caption defined using the caption element (§2.15.1.16).

**XML:** `w:autoCaptions`.

**SDK candidates:** `Wordprocessing.AutoCaptions`.

**Schema type declarations:** `CT_AutoCaptions`.

**Referenced schema/base types:** `CT_AutoCaption`.

**Parent contexts:** captions (§2.15.1.17).

**Child element references:** `autoCaption` (§2.15.1.7).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-9"></a>

## 2.15.1.9 — autoFormatOverride (Allow Automatic Formatting to Override Formatting Protection Settings)1117  2.15.1.10 autoHyphenation (Automatically Hyphenate Document Contents When Displayed)

Source: [Part 4 §2.15.1.9, printed p. 1118, PDF p. 1907](../../../OpenXmlSpec.pdf#page=1907).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Protection Settings) This element specifies whether formatting automatically applied by an application (i.e. not explicitly applied by a use or an application) shall be allowed to override formatting protection enabled via the formatting attribute on the documentProtection element (§2.15.1.9) when those formatting operations would add formatting which has been explicitly disabled.

**XML:** `w:autoFormatOverride`.

**SDK candidates:** `Wordprocessing.AutoFormatOverride`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-10"></a>

## 2.15.1.10 — autoHyphenation (Automatically Hyphenate Document Contents When Displayed)

Source: [Part 4 §2.15.1.10, printed p. 1118, PDF p. 1907](../../../OpenXmlSpec.pdf#page=1907).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether the content of a given WordprocessingML document should automatically be hyphenated by the hosting application before it is displayed, if the application supports this functionality. If this element is omitted, then hyphenation shall not automatically be performed by application displaying this document.

**XML:** `w:autoHyphenation`.

**SDK candidates:** `Wordprocessing.AutoHyphenation`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-11"></a>

## 2.15.1.11 — bookFoldPrinting (Book Fold Printing)

Source: [Part 4 §2.15.1.11, printed p. 1119, PDF p. 1908](../../../OpenXmlSpec.pdf#page=1908).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies if the contents of a given WordprocessingML document should be printed as signatures. Signatures are printed sheets, which depict several pages of a document that are folded and bound with other signatures to form a booklet, a set of which can be bound together to form a book like publication. Specifically, this element specifies that each page in a given WordprocessingML document should be oriented in a landscape fashion, divided in half vertically with two left margins emanating from the bisector of the page, and two right margins instantiated at the left and right side of each …

**XML:** `w:bookFoldPrinting`.

**SDK candidates:** `Wordprocessing.BookFoldPrinting`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-12"></a>

## 2.15.1.12 — bookFoldPrintingSheets (Number of Pages Per Booklet)

Source: [Part 4 §2.15.1.12, printed p. 1121, PDF p. 1910](../../../OpenXmlSpec.pdf#page=1910).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element shall be used in conjunction with the bookFoldPrinting (§2.15.1.11) and bookFoldRevPrinting (§2.15.1.13) elements to specify the number of pages to be included in each booklet when printing a series of signatures. Signatures are printed sheets, which depict several pages of a document that are to be folded and bound with other signatures to form a booklet. Booklets can be bound together to form a book like publication. If this element is omitted, then its default behavior shall be to print the contents of the content on a single sheet. A sheet is a single piece of paper which …

**XML:** `w:bookFoldPrintingSheets`.

**SDK candidates:** `Wordprocessing.BookFoldPrintingSheets`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-13"></a>

## 2.15.1.13 — bookFoldRevPrinting (Reverse Book Fold Printing)

Source: [Part 4 §2.15.1.13, printed p. 1123, PDF p. 1912](../../../OpenXmlSpec.pdf#page=1912).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies if pages of a given WordprocessingML document are to be printed as signatures in reverse order. Signatures are printed sheets, which depict several pages of a document that are folded and bound with other signatures to form a booklet, a set of which can be bound together to form a book like publication. Specifically, this element specifies that each page in a given WordprocessingML document should be oriented in a landscape fashion and divided in half vertically, with two left margins emanating from the bisector of the page, and right margins instantiated at the left and right …

**XML:** `w:bookFoldRevPrinting`.

**SDK candidates:** `Wordprocessing.BookFoldReversePrinting`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-14"></a>

## 2.15.1.14 — bordersDoNotSurroundFooter (Page Border Excludes Footer)

Source: [Part 4 §2.15.1.14, printed p. 1126, PDF p. 1915](../../../OpenXmlSpec.pdf#page=1915).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that a given WordprocessingML document’s page border specified using the pgBorders element (§2.6.10) should not surround contents of the footer. If this element is omitted, then the page border shall not exclude the footer on the page. As well, this element shall be ignored if the pgBorders element has an offsetFrom attribute which is not equal to text.

**XML:** `w:bordersDoNotSurroundFooter`.

**SDK candidates:** `Wordprocessing.BordersDoNotSurroundFooter`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-15"></a>

## 2.15.1.15 — bordersDoNotSurroundHeader (Page Border Excludes Header)

Source: [Part 4 §2.15.1.15, printed p. 1127, PDF p. 1916](../../../OpenXmlSpec.pdf#page=1916).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that a given WordprocessingML document’s page border specified using the pgBorders element (§2.6.10) should not surround contents of the header. If this element is omitted, then the page border shall not exclude the header on the page. As well, this element shall be ignored if the pgBorders element has a offsetFrom attribute which is not equal to text.

**XML:** `w:bordersDoNotSurroundHeader`.

**SDK candidates:** `Wordprocessing.BordersDoNotSurroundHeader`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-16"></a>

## 2.15.1.16 — caption (Single Caption Type Definition)

Source: [Part 4 §2.15.1.16, printed p. 1129, PDF p. 1918](../../../OpenXmlSpec.pdf#page=1918).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the contents and positioning for captions which may be used to automatically label objects in a WordprocessingML document. A caption is a string that labels an object included in a WordprocessingML document, and typically consists of a string plus a field which numbers this item within a collection of similar objects.

**XML:** `w:caption`.

**SDK candidates:** `Wordprocessing.Caption`.

**Schema type declarations:** `CT_Caption`.

**Referenced schema/base types:** `ST_CaptionPos`, `ST_ChapterSep`, `ST_DecimalNumber`, `ST_NumberFormat`, `ST_OnOff`, `ST_String`.

**Parent contexts:** captions (§2.15.1.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `name` | `ST_String` | required | — |
| `pos` | `ST_CaptionPos` | optional | — |
| `chapNum` | `ST_OnOff` | optional | — |
| `heading` | `ST_DecimalNumber` | optional | — |
| `noLabel` | `ST_OnOff` | optional | — |
| `numFmt` | `ST_NumberFormat` | optional | — |
| `sep` | `ST_ChapterSep` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-17"></a>

## 2.15.1.17 — captions (Caption Settings)

Source: [Part 4 §2.15.1.17, printed p. 1138, PDF p. 1927](../../../OpenXmlSpec.pdf#page=1927).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of information about captions in a given WordprocessingML document. This information is divided into two components:  The child element caption defines the format for a single type of caption to be automatically added to the document.  The child element autoCaptions defines the types of objects to which a caption format shall automatically be applied. This information should be used to determine the captions which are automatically added to objects when they are inserted into a WordprocessingML document.

**XML:** `w:captions`.

**SDK candidates:** `Wordprocessing.Captions`.

**Schema type declarations:** `CT_Captions`.

**Referenced schema/base types:** `CT_AutoCaptions`, `CT_Caption`.

**Parent contexts:** settings (§2.15.1.78).

**Child element references:** `autoCaptions` (§2.15.1.8); `caption` (§2.15.1.16).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-18"></a>

## 2.15.1.18 — characterSpacingControl (Character-Level Whitespace Compression)

Source: [Part 4 §2.15.1.18, printed p. 1140, PDF p. 1929](../../../OpenXmlSpec.pdf#page=1929).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies how full-width characters in the current WordprocessingML document should be compressed to remove additional whitespace when the contents of this document are displayed, specifically by specifying the set(s) of characters which may be compressed to remove additional whitespace.

**XML:** `w:characterSpacingControl`.

**SDK candidates:** `Wordprocessing.CharacterSpacingControl`.

**Schema type declarations:** `CT_CharacterSpacing`.

**Referenced schema/base types:** `ST_CharacterSpacing`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_CharacterSpacing` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-19"></a>

## 2.15.1.19 — clickAndTypeStyle (Paragraph Style Applied to Automatically Generated Paragraphs)

Source: [Part 4 §2.15.1.19, printed p. 1141, PDF p. 1930](../../../OpenXmlSpec.pdf#page=1930).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Paragraphs) This element specifies the paragraph style, specified using the style element, which shall be applied to paragraphs which are automatically created when text is inserted into a WordprocessingML document in an area of the document that has no other style associated with it. This style is referenced via the val attribute, which stores the style ID of the style (stored in the styleId attribute on the style definition). [Guidance: Consider a WordprocessingML document opened in an application that allows users to place their cursor anywhere within the document editing canvas and enter text. The clickAndTypeStyle element should be used …

**XML:** `w:clickAndTypeStyle`.

**SDK candidates:** `Wordprocessing.ClickAndTypeStyle`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-20"></a>

## 2.15.1.20 — clrSchemeMapping (Theme Color Mappings)

Source: [Part 4 §2.15.1.20, printed p. 1142, PDF p. 1931](../../../OpenXmlSpec.pdf#page=1931).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the theme color, stored in the document's Theme part to which the value of this theme color shall be mapped. This mapping enables multiple theme colors to be chained together.

**XML:** `w:clrSchemeMapping`.

**SDK candidates:** `Wordprocessing.ColorSchemeMapping`.

**Schema type declarations:** `CT_ColorSchemeMapping`.

**Referenced schema/base types:** `ST_ColorSchemeIndex`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `bg1` | `ST_ColorSchemeIndex` | not stated | — |
| `t1` | `ST_ColorSchemeIndex` | not stated | — |
| `bg2` | `ST_ColorSchemeIndex` | not stated | — |
| `t2` | `ST_ColorSchemeIndex` | not stated | — |
| `accent1` | `ST_ColorSchemeIndex` | not stated | — |
| `accent2` | `ST_ColorSchemeIndex` | not stated | — |
| `accent3` | `ST_ColorSchemeIndex` | not stated | — |
| `accent4` | `ST_ColorSchemeIndex` | not stated | — |
| `accent5` | `ST_ColorSchemeIndex` | not stated | — |
| `accent6` | `ST_ColorSchemeIndex` | not stated | — |
| `hyperlink` | `ST_ColorSchemeIndex` | not stated | — |
| `followedHyperlink` | `ST_ColorSchemeIndex` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-21"></a>

## 2.15.1.21 — consecutiveHyphenLimit (Maximum Number of Consecutively Hyphenated Lines)

Source: [Part 4 §2.15.1.21, printed p. 1148, PDF p. 1937](../../../OpenXmlSpec.pdf#page=1937).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the maximum number of consecutive lines of text that can end with a hyphen when the contents of this document are displayed. Once this limit has been reached, the following line shall not be hyphenated regardless of whether or not it meets the criteria needed for hyphenation. If this element is omitted or has its val attribute equal to 0, the given WordprocessingML document shall have no limit on the number of consecutive lines of text .nehpyh a htiw dne yam taht

**XML:** `w:consecutiveHyphenLimit`.

**SDK candidates:** `Wordprocessing.ConsecutiveHyphenLimit`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-22"></a>

## 2.15.1.22 — decimalSymbol (Radix Point for Field Code Evaluation)

Source: [Part 4 §2.15.1.22, printed p. 1149, PDF p. 1938](../../../OpenXmlSpec.pdf#page=1938).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the character that shall be interpreted as the radix point when evaluating the contents of all fields in the current document. [Rationale: When evaluating field instructions based on the contents of the current document, it is necessary to know the character which shall be treated as the radix point in order to prevent changes to the calculation of the same field instructions based on the current user's locale. This element stores the radix point which shall be used to evaluate fields in the contents of this document, irrespective of the locale of the application loading the file. …

**XML:** `w:decimalSymbol`.

**SDK candidates:** `Wordprocessing.DecimalSymbol`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-23"></a>

## 2.15.1.23 — defaultTableStyle (Default Table Style for Newly Inserted Tables)

Source: [Part 4 §2.15.1.23, printed p. 1150, PDF p. 1939](../../../OpenXmlSpec.pdf#page=1939).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the table style which shall automatically be applied to the table properties of tables added to this document by an application. Note that it does not change the table style applied to tables which do not reference a style, instead, it automatically applies the style to that table via the tblStyle element (§2.4.59). This link is made by referencing the styleId attribute value of the table style which shall be used to format newly inserted tables. If this element is omitted, then no table style shall automatically be applied to inserted tables (therefore inheriting the default table …

**XML:** `w:defaultTableStyle`.

**SDK candidates:** `Wordprocessing.DefaultTableStyle`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-24"></a>

## 2.15.1.24 — defaultTabStop (Distance Between Automatic Tab Stops)

Source: [Part 4 §2.15.1.24, printed p. 1152, PDF p. 1941](../../../OpenXmlSpec.pdf#page=1941).

**Kind:** element. **Project status:** Partial (code inspection only): defaults are read in the current visitor; full conformance is not verified.

This element specifies the value which shall be used as the multiplier to generate automatic tab stops in this document. Automatic tab stops refer to the tab stop locations which occur after all custom tab stops in the current paragraph have been surpassed. If this element is omitted, then automatic tab stops should be generated at 720 twentieths of a point (0.5") intervals across the displayed page.

**XML:** `w:defaultTabStop`.

**SDK candidates:** `Wordprocessing.DefaultTabStop`.

**Schema type declarations:** `CT_TwipsMeasure`.

**Referenced schema/base types:** `ST_TwipsMeasure`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TwipsMeasure` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-25"></a>

## 2.15.1.25 — displayBackgroundShape (Display Background Objects When Displaying Document)

Source: [Part 4 §2.15.1.25, printed p. 1153, PDF p. 1942](../../../OpenXmlSpec.pdf#page=1942).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Document) This element specifies whether the images and colors defined in the document's background using the background element (§2.2.1) shall be displayed when the document is displayed in print layout view as specified in the view element (§2.15.1.93). If this element is omitted, then background shapes shall not be displayed when the document is displayed in print layout view.

**XML:** `w:displayBackgroundShape`.

**SDK candidates:** `Wordprocessing.DisplayBackgroundShape`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-26"></a>

## 2.15.1.26 — displayHorizontalDrawingGridEvery (Distance between Horizontal Gridlines)

Source: [Part 4 §2.15.1.26, printed p. 1155, PDF p. 1944](../../../OpenXmlSpec.pdf#page=1944).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the number of horizontal grid units defined using the drawingGridHorizontalSpacing element (§2.15.1.44) which shall be allowed between subsequent visible horizontal drawing grid lines in this document, if gridlines are being shown.

**XML:** `w:displayHorizontalDrawingGridEvery`.

**SDK candidates:** `Wordprocessing.DisplayHorizontalDrawingGrid`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-27"></a>

## 2.15.1.27 — displayVerticalDrawingGridEvery (Distance between Vertical Gridlines)

Source: [Part 4 §2.15.1.27, printed p. 1156, PDF p. 1945](../../../OpenXmlSpec.pdf#page=1945).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the number of vertical grid units defined using the drawingGridVerticalSpacing element (§2.15.1.46) which shall be allowed between subsequent vertical gridlines in this document, if gridlines are being shown.

**XML:** `w:displayVerticalDrawingGridEvery`.

**SDK candidates:** `Wordprocessing.DisplayVerticalDrawingGrid`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-28"></a>

## 2.15.1.28 — documentProtection (Document Editing Restrictions)

Source: [Part 4 §2.15.1.28, printed p. 1158, PDF p. 1947](../../../OpenXmlSpec.pdf#page=1947).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of document protection restrictions which have been applied to the contents of a WordprocessingML document. These restrictions shall be enforced by applications editing this document when the enforcement attribute is turned on, and should be ignored (but persisted) otherwise. Document protection is a set of restrictions used to prevent unintentional changes to all or part of a WordprocessingML document - since this protection does not encrypt the document, malicious applications may circumvent its use. This protection is not intended as a security feature and may be ignored. If this element is omitted, then no protection …

**XML:** `w:documentProtection`.

**SDK candidates:** `Wordprocessing.DocumentProtection`.

**Schema type declarations:** `CT_DocProtect`.

**Referenced schema/base types:** `ST_DocProtect`, `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `edit` | `ST_DocProtect` | optional | — |
| `formatting` | `ST_OnOff` | optional | — |
| `enforcement` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-29"></a>

## 2.15.1.29 — documentType (Document Classification)

Source: [Part 4 §2.15.1.29, printed p. 1172, PDF p. 1961](../../../OpenXmlSpec.pdf#page=1961).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the classification of a given WordprocessingML document as a letter, email, or general document.

**XML:** `w:documentType`.

**SDK candidates:** `Wordprocessing.DocumentType`.

**Schema type declarations:** `CT_DocType`.

**Referenced schema/base types:** `ST_DocType`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DocType` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-30"></a>

## 2.15.1.30 — docVar (Single Document Variable)

Source: [Part 4 §2.15.1.30, printed p. 1173, PDF p. 1962](../../../OpenXmlSpec.pdf#page=1962).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the parameters of a single document variable. A document variable is a storage location for arbitrary customer data in name/value pairs that will be persisted in a given WordprocessingML document. Specifically, this element specifies through its name and val attributes the name and value pair for a given document variable.

**XML:** `w:docVar`.

**SDK candidates:** `Wordprocessing.DocumentVariable`.

**Schema type declarations:** `CT_DocVar`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** docVars (§2.15.1.31).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `name` | `ST_String` | required | — |
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-31"></a>

## 2.15.1.31 — docVars (Document Variables)

Source: [Part 4 §2.15.1.31, printed p. 1175, PDF p. 1964](../../../OpenXmlSpec.pdf#page=1964).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of document variables in a WordprocessingML. A document variable is a storage location for arbitrary customer data in name/value pairs that will be persisted in a given WordprocessingML document.

**XML:** `w:docVars`.

**SDK candidates:** `Wordprocessing.DocumentVariables`.

**Schema type declarations:** `CT_DocVars`.

**Referenced schema/base types:** `CT_DocVar`.

**Parent contexts:** settings (§2.15.1.78).

**Child element references:** `docVar` (§2.15.1.30).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-32"></a>

## 2.15.1.32 — doNotAutoCompressPictures (Do Not Automatically Compress Images)

Source: [Part 4 §2.15.1.32, printed p. 1175, PDF p. 1964](../../../OpenXmlSpec.pdf#page=1964).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that pictures in this document shall not automatically be compressed when saving the document in order to reduce the overall size of the resulting WordprocessingML document. If this element is omitted, applications may perform basic compression on images before saving the contents of the document.

**XML:** `w:doNotAutoCompressPictures`.

**SDK candidates:** `Wordprocessing.DoNotAutoCompressPictures`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-33"></a>

## 2.15.1.33 — doNotDemarcateInvalidXml (Do Not Show Visual Indicator For Invalid Custom XML Markup) 1176  2.15.1.34 doNotDisplayPageBoundaries (Do Not Display Visual Boundary For Header/Footer or Between Pages) 1177 2.15.1.35 doNotEmbedSmartTags (Remove Smart Tags When Saving)

Source: [Part 4 §2.15.1.33, printed p. 1179, PDF p. 1968](../../../OpenXmlSpec.pdf#page=1968).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Markup) This element specifies whether a visual cue should be displayed around content contained in a WordprocessingML document which is contained with custom XML markup specified via the customXml element when an application determines that the current XML markup (or its contents) violate the constraints of the attached XML schema(s). If this element is not present in a WordprocessingML document visual cues shall be displayed on content contained in custom XML markup in a WordprocessingML document which is considered to be invalid based on the associated XML schema(s).

**XML:** `w:doNotDemarcateInvalidXml`.

**SDK candidates:** `Wordprocessing.DoNotDemarcateInvalidXml`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-34"></a>

## 2.15.1.34 — doNotDisplayPageBoundaries (Do Not Display Visual Boundary For Header/Footer or Between  Pages) 1177 2.15.1.35 doNotEmbedSmartTags (Remove Smart Tags When Saving)

Source: [Part 4 §2.15.1.34, printed p. 1179, PDF p. 1968](../../../OpenXmlSpec.pdf#page=1968).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

or Between Pages) This element specifies whether applications displaying this document should display the contents of the header and footer when displaying the document in print layout view (§2.15.1.93) or should collapse those areas as well as the whitespace on all displayed pages so that the text extents are directly following one another. [Rationale: Collapsing the ends of pages makes it easier to read the contents of the document, since the text flows between pages without whitespace, while maintaining the WYSIWYG functionality of print layout view for the document's main content. end rationale] If this element is omitted, then all …

**XML:** `w:doNotDisplayPageBoundaries`.

**SDK candidates:** `Wordprocessing.DoNotDisplayPageBoundaries`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-35"></a>

## 2.15.1.35 — doNotEmbedSmartTags (Remove Smart Tags When Saving)

Source: [Part 4 §2.15.1.35, printed p. 1179, PDF p. 1968](../../../OpenXmlSpec.pdf#page=1968).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies if any smart tags specified using the smartTag element shall be removed from the contents of this document before it is resaved. This setting shall also prevent the addition of new smart tags to the content of the document. If this element is omitted, then smart tags shall not be removed from the file when it is saved.

**XML:** `w:doNotEmbedSmartTags`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-36"></a>

## 2.15.1.36 — doNotHyphenateCaps (Do Not Hyphenate Words in ALL CAPITAL LETTERS)

Source: [Part 4 §2.15.1.36, printed p. 1180, PDF p. 1969](../../../OpenXmlSpec.pdf#page=1969).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether or not words comprised of all capital letters shall be hyphenated within a given document when automatic hyphenation is specified via the autoHyphenation element (§2.15.1.10). If this element is omitted, then words in ALL CAPITAL LETTERS shall be hyphenated when the document is hyphenated.

**XML:** `w:doNotHyphenateCaps`.

**SDK candidates:** `Wordprocessing.DoNotHyphenateCaps`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-37"></a>

## 2.15.1.37 — doNotIncludeSubdocsInStats (Do Not Include Content in Text Boxes, Footnotes, and Endnotes in  Document Statistics)

Source: [Part 4 §2.15.1.37, printed p. 1182, PDF p. 1971](../../../OpenXmlSpec.pdf#page=1971).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Endnotes in Document Statistics) This element specifies if document content contained in text boxes, footnotes, and endnotes shall be excluded when an application calculates a given document’s statistics when these values are calculated and/or displayed by an application.

**XML:** `w:doNotIncludeSubdocsInStats`.

**SDK candidates:** `Wordprocessing.DoNotIncludeSubdocsInStats`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-38"></a>

## 2.15.1.38 — doNotShadeFormData (Do Not Show Visual Indicator For Form Fields)

Source: [Part 4 §2.15.1.38, printed p. 1183, PDF p. 1972](../../../OpenXmlSpec.pdf#page=1972).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether a visual cue should be displayed around form fields contained in a WordprocessingML document specified via the FORMTEXT, FORMCHECKBOX, or FORMDROPDOWN fields. If this element is not present in a WordprocessingML document visual cues should be displayed on form fields contained in the document.

**XML:** `w:doNotShadeFormData`.

**SDK candidates:** `Wordprocessing.DoNotShadeFormData`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-39"></a>

## 2.15.1.39 — doNotTrackFormatting (Do Not Track Formatting Revisions When Tracking Revisions)

Source: [Part 4 §2.15.1.39, printed p. 1184, PDF p. 1973](../../../OpenXmlSpec.pdf#page=1973).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Revisions) This element specifies that applications shall not track revisions made to the formatting of this WordprocessingML document when the trackRevisions element (§2.15.1.90) is turned on. If this element is omitted, then revisions to formatting shall be generated by changes to the contents of this document when the trackRevisions element is turned on.

**XML:** `w:doNotTrackFormatting`.

**SDK candidates:** `Wordprocessing.DoNotTrackFormatting`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-40"></a>

## 2.15.1.40 — doNotTrackMoves (Do Not Use Move Syntax When Tracking Revisions)

Source: [Part 4 §2.15.1.40, printed p. 1187, PDF p. 1976](../../../OpenXmlSpec.pdf#page=1976).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that applications shall not track revisions made to this WordprocessingML document as moves when the trackRevisions element (§2.15.1.90) is turned on, even when that syntax is appropriate. Instead, applications should use a standard insertion and deletion annotation syntax. Existing moves shall not be modified. [Rationale: This element is provided to enable interoperability with earlier word processing applications which do not understand moves. end rationale] If this element is omitted, then move annotations may be generated by changes to the contents of this document when the trackRevisions element is turned on as appropriate.

**XML:** `w:doNotTrackMoves`.

**SDK candidates:** `Wordprocessing.DoNotTrackMoves`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-41"></a>

## 2.15.1.41 — doNotUseMarginsForDrawingGridOrigin (Do Not Use Margins for Drawing Grid Origin)

Source: [Part 4 §2.15.1.41, printed p. 1188, PDF p. 1977](../../../OpenXmlSpec.pdf#page=1977).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Origin) This element specifies that the top-left corner of the page shall not be used as the origin for the drawing grid. The drawing grid is a virtual grid which may be used by applications to specify where drawing objects shall be positioned on a page when inserted (i.e. to ensure objects are aligned, etc.). If this element is present the grid shall start at the top-left edge of the page and not the text extents. If this element is omitted, then the gridlines shall start at the topmost edge of the text extents.

**XML:** `w:doNotUseMarginsForDrawingGridOrigin`.

**SDK candidates:** `Wordprocessing.DoNotUseMarginsForDrawingGridOrigin`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-42"></a>

## 2.15.1.42 — doNotValidateAgainstSchema (Do Not Validate Custom XML Markup Against Schemas)

Source: [Part 4 §2.15.1.42, printed p. 1189, PDF p. 1978](../../../OpenXmlSpec.pdf#page=1978).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Schemas) This element specifies that applications shall not validate the custom XML markup in this document against the applicable custom XML schema(s), even when those schemas are available. The application should silently behave as if it was unable to provide this functionality. If this element is omitted, then applications which support this functionality should attempt to validate the custom XML contents against any available related custom XML schema(s).

**XML:** `w:doNotValidateAgainstSchema`.

**SDK candidates:** `Wordprocessing.DoNotValidateAgainstSchema`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-43"></a>

## 2.15.1.43 — drawingGridHorizontalOrigin (Drawing Grid Horizontal Origin Point)

Source: [Part 4 §2.15.1.43, printed p. 1190, PDF p. 1979](../../../OpenXmlSpec.pdf#page=1979).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the distance from of the left edge of the page which shall be used as the origin for the horizontal gridlines used by the drawing grid. The drawing grid is a virtual grid which may be used by applications to specify where drawing objects shall be positioned on a page when inserted (i.e. to ensure objects are aligned, etc.). Since the grid always covers the entire page when the doNotUseMarginsForDrawingGridOrigin element (§2.15.1.41) is specified, this element shall only affect the starting edge of the first horizontal gridline displayed (i.e. it only adjusts the grid by the modulus …

**XML:** `w:drawingGridHorizontalOrigin`.

**SDK candidates:** `Wordprocessing.DrawingGridHorizontalOrigin`.

**Schema type declarations:** `CT_TwipsMeasure`.

**Referenced schema/base types:** `ST_TwipsMeasure`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TwipsMeasure` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-44"></a>

## 2.15.1.44 — drawingGridHorizontalSpacing (Drawing Grid Horizontal Grid Unit Size)

Source: [Part 4 §2.15.1.44, printed p. 1191, PDF p. 1980](../../../OpenXmlSpec.pdf#page=1980).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the width of horizontal grid units in this document. The drawing grid is a grid which may be used by applications to help position floating objects in the document. If this element is omitted, then each horizontal grid unit shall be 180 twentieths of a point (0.125") in width.

**XML:** `w:drawingGridHorizontalSpacing`.

**SDK candidates:** `Wordprocessing.DrawingGridHorizontalSpacing`.

**Schema type declarations:** `CT_TwipsMeasure`.

**Referenced schema/base types:** `ST_TwipsMeasure`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TwipsMeasure` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-45"></a>

## 2.15.1.45 — drawingGridVerticalOrigin (Drawing Grid Vertical Origin Point)

Source: [Part 4 §2.15.1.45, printed p. 1193, PDF p. 1982](../../../OpenXmlSpec.pdf#page=1982).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the distance from of the top edge of the page which shall be used as the origin for the vertical gridlines used by the drawing grid. The drawing grid is a virtual grid which may be used by applications to specify where drawing objects shall be positioned on a page when inserted (i.e. to ensure objects are aligned, etc.). Since the grid always covers the entire page when the doNotUseMarginsForDrawingGridOrigin element (§2.15.1.41) is specified, this element shall only affect the starting edge of the first vertical gridline displayed (i.e. it only adjusts the grid by the modulus …

**XML:** `w:drawingGridVerticalOrigin`.

**SDK candidates:** `Wordprocessing.DrawingGridVerticalOrigin`.

**Schema type declarations:** `CT_TwipsMeasure`.

**Referenced schema/base types:** `ST_TwipsMeasure`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TwipsMeasure` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-46"></a>

## 2.15.1.46 — drawingGridVerticalSpacing (Drawing Grid Vertical Grid Unit Size)

Source: [Part 4 §2.15.1.46, printed p. 1194, PDF p. 1983](../../../OpenXmlSpec.pdf#page=1983).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the width of vertical grid units in this document. The drawing grid is a grid which may be used by applications to help position floating objects in the document. If this element is omitted, then each vertical grid unit shall be 180 twentieths of a point (0.125") in width.

**XML:** `w:drawingGridVerticalSpacing`.

**SDK candidates:** `Wordprocessing.DrawingGridVerticalSpacing`.

**Schema type declarations:** `CT_TwipsMeasure`.

**Referenced schema/base types:** `ST_TwipsMeasure`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TwipsMeasure` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-47"></a>

## 2.15.1.47 — forceUpgrade (Upgrade Document on Open)

Source: [Part 4 §2.15.1.47, printed p. 1196, PDF p. 1985](../../../OpenXmlSpec.pdf#page=1985).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the contents of this document may be upgraded and that the resulting document shall not have its functionality limited to only those functions compatible with earlier word processing applications. The only actions required as part of upgrading the document are:  The removal of this and the uiCompat97to2003 element (§2.15.3.54). This is needed in order to prevent future applications from disabling functionality on the resulting 'upgraded' document. If an application does not know how to upgrade a document, this element and the uiCompat97to2003 element should be ignored and persisted.  The removal of all compatibility options …

**XML:** `w:forceUpgrade`.

**SDK candidates:** `Wordprocessing.ForceUpgrade`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** settings (§2.15.1.78).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-48"></a>

## 2.15.1.48 — formsDesign (Structured Document Tag Placeholder Text Should be Resaved)

Source: [Part 4 §2.15.1.48, printed p. 1196, PDF p. 1985](../../../OpenXmlSpec.pdf#page=1985).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the document was last saved while the placeholder text of all structured document tags in this document were being edited. This means that the placeholder text currently displayed in all structured document tags which are displaying the showingPlcHdr element (§2.5.2.38) shall be committed to the corresponding glossary document entry as specified using the docPart element (§2.12.5) when this document is opened, in order to ensure that the most recent placeholder text is stored in the glossary document entry. If the current placeholder text cannot be saved as a glossary document entry, then it should be modified …

**XML:** `w:formsDesign`.

**SDK candidates:** `Wordprocessing.FormsDesign`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-49"></a>

## 2.15.1.49 — gutterAtTop (Position Gutter At Top of Page)

Source: [Part 4 §2.15.1.49, printed p. 1197, PDF p. 1986](../../../OpenXmlSpec.pdf#page=1986).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that a given WordprocessingML document’s gutter shall be positioned at the top of the document’s pages when the document is displayed. A gutter is the white space formed by the inner margins of two pages facing one another; such as the white space between the text on pages of a book when the book is opened. If this element is omitted, then the gutter shall not be positioned at the top of the page. If the mirrorMargins (§2.15.1.57), bookFoldPrinting (§2.15.1.11), bookFoldRevPrinting (§2.15.1.13), or printTwoOnOne (§2.15.1.64) elements are used within a given document, the gutterAtTop element shall not …

**XML:** `w:gutterAtTop`.

**SDK candidates:** `Wordprocessing.GutterAtTop`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-50"></a>

## 2.15.1.50 — hdrShapeDefaults (Default Properties for VML Objects in Header and Footer)

Source: [Part 4 §2.15.1.50, printed p. 1199, PDF p. 1988](../../../OpenXmlSpec.pdf#page=1988).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the default parameters for object using the ' (§6.1) inserted in the header and footer of a WordprocessingML document. The definition and semantics of these parameters is described in the VML - Office Drawing subclause (§6.2) of this Office Open XML Standard. If this element is omitted, then no default properties are applied to VML objects in the header and footer of this document.

**XML:** `w:hdrShapeDefaults`.

**SDK candidates:** `Wordprocessing.HeaderShapeDefaults`.

**Schema type declarations:** `CT_ShapeDefaults`.

**Parent contexts:** settings (§2.15.1.78).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-51"></a>

## 2.15.1.51 — hideGrammaticalErrors (Do Not Display Visual Indication of Grammatical Errors)

Source: [Part 4 §2.15.1.51, printed p. 1200, PDF p. 1989](../../../OpenXmlSpec.pdf#page=1989).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether a visual cue should be displayed around run content contained in a WordprocessingML document which has been flagged as a possible grammatical error using the proofErr element (§2.13.8.1) or via the application's own grammar engine. If this element is not present in a WordprocessingML document, visual cues shall be displayed on content contained in a WordprocessingML document which is considered to contain grammatical errors.

**XML:** `w:hideGrammaticalErrors`.

**SDK candidates:** `Wordprocessing.HideGrammaticalErrors`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-52"></a>

## 2.15.1.52 — hideSpellingErrors (Do Not Display Visual Indication of Spelling Errors)

Source: [Part 4 §2.15.1.52, printed p. 1201, PDF p. 1990](../../../OpenXmlSpec.pdf#page=1990).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether a visual cue should be displayed around run content contained in a WordprocessingML document which has been flagged as a possible spelling error using the proofErr element (§2.13.8.1) or via the application's own spelling engine. If this element is not present in a WordprocessingML document, visual cues shall be displayed on content contained in a WordprocessingML document which is considered to contain spelling errors.

**XML:** `w:hideSpellingErrors`.

**SDK candidates:** `Wordprocessing.HideSpellingErrors`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-53"></a>

## 2.15.1.53 — hyphenationZone (Hyphenation Zone)

Source: [Part 4 §2.15.1.53, printed p. 1202, PDF p. 1991](../../../OpenXmlSpec.pdf#page=1991).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the hyphenation zone which shall be used when automatically or manually hyphenating the contents of this document. The hyphenation zone is the amount of whitespace which may be left at the end of a line (or added to justified lines) before hyphenation should be attempted on the next word in the document (in order to reduce the amount of whitespace on the line). A smaller hyphenation zone should reduce the raggedness of the right edge of a given document's body text, as more words will be hyphenated. Conversely, a larger hyphenation zone should increase the raggedness of …

**XML:** `w:hyphenationZone`.

**SDK candidates:** `Wordprocessing.HyphenationZone`.

**Schema type declarations:** `CT_TwipsMeasure`.

**Referenced schema/base types:** `ST_TwipsMeasure`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TwipsMeasure` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-54"></a>

## 2.15.1.54 — ignoreMixedContent (Ignore Mixed Content When Validating Custom XML Markup)

Source: [Part 4 §2.15.1.54, printed p. 1203, PDF p. 1992](../../../OpenXmlSpec.pdf#page=1992).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that applications should ignore all text content which is not contained within a leaf custom XML markup element when validating the contents of the custom XML markup in this document against one or more attached custom XML schema(s). A leaf element is a custom XML element which has no child custom XML elements (it is a leaf in the custom XML tree). If this element is omitted, then text content in leaf elements shall not be ignored when validating the custom XML markup against one or more custom XML schema(s).

**XML:** `w:ignoreMixedContent`.

**SDK candidates:** `Wordprocessing.IgnoreMixedContent`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-55"></a>

## 2.15.1.55 — linkStyles (Automatically Update Styles From Document Template)

Source: [Part 4 §2.15.1.55, printed p. 1204, PDF p. 1993](../../../OpenXmlSpec.pdf#page=1993).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that styles in the given document shall be updated to match the styles in the attached template specified using the attachedTemplate element (§2.15.1.6) when the document is opened by a hosting application. This setting enables the styles contained in documents with attached templates to stay synchronized with the styles used in the attached template. If this element is omitted, then styles shall not be updated based on the document template regardless of its availability. If the attached template cannot be located or is not a valid file, then this setting should be silently ignored.

**XML:** `w:linkStyles`.

**SDK candidates:** `Wordprocessing.LinkStyles`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-56"></a>

## 2.15.1.56 — listSeparator (List Separator for Field Code Evaluation)

Source: [Part 4 §2.15.1.56, printed p. 1205, PDF p. 1994](../../../OpenXmlSpec.pdf#page=1994).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the character that shall be interpreted as a list item separator when evaluating the contents of all fields in the current document. [Rationale: When evaluating field instructions based on the contents of the current document, it is necessary to know the character which shall be treated as the list separator in order to prevent changes to the calculation of the same field instructions based on the current user's locale. This element stores the list separator which shall be used to evaluate fields in the contents of this document, irrespective of the locale of the application loading the …

**XML:** `w:listSeparator`.

**SDK candidates:** `Wordprocessing.ListSeparator`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-57"></a>

## 2.15.1.57 — mirrorMargins (Mirror Page Margins)

Source: [Part 4 §2.15.1.57, printed p. 1206, PDF p. 1995](../../../OpenXmlSpec.pdf#page=1995).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the left and right margins defined in the section properties shall be swapped on facing pages. [Guidance: This setting is generally used when printing on both sides of pages and binding them like a book. end guidance]

**XML:** `w:mirrorMargins`.

**SDK candidates:** `Wordprocessing.MirrorMargins`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-58"></a>

## 2.15.1.58 — noLineBreaksAfter (Custom Set of Characters Which Cannot End a Line)

Source: [Part 4 §2.15.1.58, printed p. 1208, PDF p. 1997](../../../OpenXmlSpec.pdf#page=1997).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of characters which shall be restricted from ending a line for runs of text which shall be subject to custom line breaking logic using the kinsoku element (§2.3.1.16) when the contents of the document are displayed. This constraint shall only apply to text which has been flagged in the language of this rule via the lang element (§2.3.2.18) or automatic detection methods outside the scope of this Office Open XML Standard. If this element is omitted, then no custom set of characters shall be used to restrict the characters which may end a line when …

**XML:** `w:noLineBreaksAfter`.

**SDK candidates:** `Wordprocessing.NoLineBreaksAfterKinsoku`.

**Schema type declarations:** `CT_Kinsoku`.

**Referenced schema/base types:** `ST_Lang`, `ST_String`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `lang` | `ST_Lang` | required | — |
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-59"></a>

## 2.15.1.59 — noLineBreaksBefore (Custom Set Of Characters Which Cannot Begin A Line)

Source: [Part 4 §2.15.1.59, printed p. 1209, PDF p. 1998](../../../OpenXmlSpec.pdf#page=1998).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of characters which shall be restricted from beginning a new line for runs of text which shall be subject to custom line breaking logic using the kinsoku element (§2.3.1.16) when the contents of the document are displayed. This constraint shall only apply to text which has been flagged in the language of this rule via the lang element (§2.3.2.18) or automatic detection methods outside the scope of this Office Open XML Standard. If this element is omitted, then no custom set of characters shall be used to restrict the characters which may end a line …

**XML:** `w:noLineBreaksBefore`.

**SDK candidates:** `Wordprocessing.NoLineBreaksBeforeKinsoku`.

**Schema type declarations:** `CT_Kinsoku`.

**Referenced schema/base types:** `ST_Lang`, `ST_String`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `lang` | `ST_Lang` | required | — |
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-60"></a>

## 2.15.1.60 — noPunctuationKerning (Never Kern Punctuation Characters)

Source: [Part 4 §2.15.1.60, printed p. 1211, PDF p. 2000](../../../OpenXmlSpec.pdf#page=2000).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that punctuation characters shall not be kerned in the current document when kerning is enabled on a run using the kern element (§2.3.2.17). Kerning refers to a process by which a hosting application shall reduce the spacing of adjacent characters and/or punctuation to improve the visual appearance of text. Well kerned text has a similar amount of blank space between each pair of characters and/or each set of a character and punctuation symbol. When kerning is enabled, Latin text shall always be kerned, and this option shall control whether punctuation characters are also kerned. If this element …

**XML:** `w:noPunctuationKerning`.

**SDK candidates:** `Wordprocessing.NoPunctuationKerning`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-61"></a>

## 2.15.1.61 — printFormsData (Only Print Form Field Content)

Source: [Part 4 §2.15.1.61, printed p. 1212, PDF p. 2001](../../../OpenXmlSpec.pdf#page=2001).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that printing the contents of this document shall only print the contents of WordprocessingML form fields defined using the FORMTEXT, FORMCHECKBOX, and FORMDROPDOWN field codes in their current locations on the page - all other document contents shall be suppressed. [Rationale: This setting is typically used to allow duplication of paper forms in electronic WordprocessingML document form, allowing the resulting online document to be printed into the correct locations on the existing paper form. end rationale] If this element is omitted, then the contents of the entire document (not just form fields) should be printed according to …

**XML:** `w:printFormsData`.

**SDK candidates:** `Wordprocessing.PrintFormsData`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-62"></a>

## 2.15.1.62 — printFractionalCharacterWidth (Print Fractional Character Widths)

Source: [Part 4 §2.15.1.62, printed p. 1214, PDF p. 2003](../../../OpenXmlSpec.pdf#page=2003).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the contents of this document shall be printed with fractional character widths. Fractional character widths exist when the spacing between characters is not constant (i.e. a proportional font face is used).

**XML:** `w:printFractionalCharacterWidth`.

**SDK candidates:** `Wordprocessing.PrintFractionalCharacterWidth`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-63"></a>

## 2.15.1.63 — printPostScriptOverText (Print PostScript Codes With Document Text)

Source: [Part 4 §2.15.1.63, printed p. 1215, PDF p. 2004](../../../OpenXmlSpec.pdf#page=2004).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the PostScript codes specified in WordprocessingML documents containing PRINT fields shall be included in foreground (on the same Z-order as text) with the data printed in the contents of a given WordprocessingML document.

**XML:** `w:printPostScriptOverText`.

**SDK candidates:** `Wordprocessing.PrintPostScriptOverText`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-64"></a>

## 2.15.1.64 — printTwoOnOne (Print Two Pages Per Sheet)

Source: [Part 4 §2.15.1.64, printed p. 1216, PDF p. 2005](../../../OpenXmlSpec.pdf#page=2005).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether two pages should be printed on one sheet of paper when this document is printed. Specifically, this element specifies that each page displayed for the contents in a given WordprocessingML document should be the page size specified in the section settings divided in half with two top margins originating from the bisector of the page, and bottom margins instantiated at the top and bottom of each page. If this element is omitted, then pages should be displayed and printed as one per sheet.

**XML:** `w:printTwoOnOne`.

**SDK candidates:** `Wordprocessing.PrintTwoOnOne`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-65"></a>

## 2.15.1.65 — proofState (Spelling and Grammatical Checking State)

Source: [Part 4 §2.15.1.65, printed p. 1219, PDF p. 2008](../../../OpenXmlSpec.pdf#page=2008).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies if the grammar and spell checking engines of the last application to process this document completed checking the grammar and spelling of a the document before the document was last saved. Applications which modify the document contents without checking spelling or grammar should reset these states as needed.

**XML:** `w:proofState`.

**SDK candidates:** `Wordprocessing.ProofState`.

**Schema type declarations:** `CT_Proof`.

**Referenced schema/base types:** `ST_Proof`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `spelling` | `ST_Proof` | optional | — |
| `grammar` | `ST_Proof` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-66"></a>

## 2.15.1.66 — readModeInkLockDown (Freeze Document Layout)

Source: [Part 4 §2.15.1.66, printed p. 1220, PDF p. 2009](../../../OpenXmlSpec.pdf#page=2009).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the exact set of page and text sizing parameters which shall be used to display the contents of a WordprocessingML document. [Rationale: This setting is typically used for documents that have been annotated using ink. This setting freezes the document's presentation such that the ink annotations shall exist at the same position of the WordprocessingML document irrespective of the monitor on which the WordprocessingML document is rendered. end rationale] This element shall only affect the display of WordprocessingML documents as follows:  When the actualPage attribute is specified with a value of true, the given WordprocessingML document's …

**XML:** `w:readModeInkLockDown`.

**SDK candidates:** `Wordprocessing.ReadModeInkLockDown`.

**Schema type declarations:** `CT_ReadingModeInkLockDown`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_OnOff`, `ST_PixelsMeasure`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `actualPg` | `ST_OnOff` | required | — |
| `w` | `ST_PixelsMeasure` | required | — |
| `h` | `ST_PixelsMeasure` | required | — |
| `fontSz` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-67"></a>

## 2.15.1.67 — removeDateAndTime (Remove Date and Time from Annotations)

Source: [Part 4 §2.15.1.67, printed p. 1223, PDF p. 2012](../../../OpenXmlSpec.pdf#page=2012).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the date and time information shall be removed from all annotations which are present in the current document when it is saved. Annotations store this information in the date attribute on the annotation's XML element. If this element is omitted, then date information shall not be removed when the document is saved. If the removePersonalInformation element is not turned on, then this setting shall be ignored.

**XML:** `w:removeDateAndTime`.

**SDK candidates:** `Wordprocessing.RemoveDateAndTime`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-68"></a>

## 2.15.1.68 — removePersonalInformation (Remove Personal Information from Document Properties)

Source: [Part 4 §2.15.1.68, printed p. 1224, PDF p. 2013](../../../OpenXmlSpec.pdf#page=2013).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Properties) This element specifies that hosting applications shall remove all personal information of document authors upon saving a given WordprocessingML document. The definition and extent of personal information is not defined by this Office Open XML Standard. If this element is omitted, then personal information shall not be removed when the document is saved.

**XML:** `w:removePersonalInformation`.

**SDK candidates:** `Wordprocessing.RemovePersonalInformation`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-69"></a>

## 2.15.1.69 — revisionView (Visibility of Annotation Types)

Source: [Part 4 §2.15.1.69, printed p. 1225, PDF p. 2014](../../../OpenXmlSpec.pdf#page=2014).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies which forms of annotations shall be visible for a WordprocessingML document when it is displayed. This setting shall not affect whether annotations are added or persisted, it shall only affect the display of the annotations which exist in the document's contents (persisted or in memory). If this element is omitted, then all forms of annotations shall be visible.

**XML:** `w:revisionView`.

**SDK candidates:** `Wordprocessing.RevisionView`.

**Schema type declarations:** `CT_TrackChangesView`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `markup` | `ST_OnOff` | optional | — |
| `comments` | `ST_OnOff` | optional | — |
| `insDel` | `ST_OnOff` | optional | — |
| `formatting` | `ST_OnOff` | optional | — |
| `inkAnnotations` | `ST_OnOff` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-70"></a>

## 2.15.1.70 — rsid (Single Session Revision Save ID)

Source: [Part 4 §2.15.1.70, printed p. 1227, PDF p. 2016](../../../OpenXmlSpec.pdf#page=2016).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the revision save ID that was associated with a single editing session for a document. An editing session is a span of time that begins and ends with any event that produces an editable file, such as a save or an e-mail send, and contains no such event. When revision save IDs are added to a document, they shall follow these rules:  Every editing session shall be assigned a revision save ID that is larger than all earlier ones in the same file  Revision save IDs should be randomly generated based on the current time …

**XML:** `w:rsid`.

**SDK candidates:** `Wordprocessing.Rsid`.

**Schema type declarations:** `CT_LongHexNumber`.

**Referenced schema/base types:** `ST_LongHexNumber`.

**Parent contexts:** rsids (§2.15.1.72).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_LongHexNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-71"></a>

## 2.15.1.71 — rsidRoot (Original Document Revision Save ID)

Source: [Part 4 §2.15.1.71, printed p. 1229, PDF p. 2018](../../../OpenXmlSpec.pdf#page=2018).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the revision save ID which was associated with the first editing session for this document.

**XML:** `w:rsidRoot`.

**SDK candidates:** `Wordprocessing.RsidRoot`.

**Schema type declarations:** `CT_LongHexNumber`.

**Referenced schema/base types:** `ST_LongHexNumber`.

**Parent contexts:** rsids (§2.15.1.72).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_LongHexNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-72"></a>

## 2.15.1.72 — rsids (Listing of All Revision Save ID Values)

Source: [Part 4 §2.15.1.72, printed p. 1230, PDF p. 2019](../../../OpenXmlSpec.pdf#page=2019).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of revision save ID values for the current document. Revision save ID values refer to four digit hexadecimal values which uniquely identify an editing session in the life of the current document. An editing session is the period of time between two subsequent save operations by an application. [Guidance: The set of revision save IDs stored with a document only supplies information about the editing session in which document components were last saved, which may be used by applications in any manner desired. end guidance] If this element is omitted, then no information is available …

**XML:** `w:rsids`.

**SDK candidates:** `Wordprocessing.Rsids`.

**Schema type declarations:** `CT_DocRsids`.

**Referenced schema/base types:** `CT_LongHexNumber`.

**Parent contexts:** settings (§2.15.1.78).

**Child element references:** `rsid` (§2.15.1.70); `rsidRoot` (§2.15.1.71).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-73"></a>

## 2.15.1.73 — saveFormsData (Only Save Form Field Content)

Source: [Part 4 §2.15.1.73, printed p. 1231, PDF p. 2020](../../../OpenXmlSpec.pdf#page=2020).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that saving the contents of this document shall only save the contents of WordprocessingML form fields defined using the FORMTEXT, FORMCHECKBOX, and FORMDROPDOWN field codes in a comma-delimited text format which does not conform to this Office Open XML Standard (i.e. it is a one-way export from a WordprocessingML document). [Rationale: This setting is typically used to allow duplication of paper forms in electronic WordprocessingML document form, allowing the resulting content to be extracted as a comma-delimited text file. end rationale] If this element is omitted, then the contents of the entire document (not just form fields) …

**XML:** `w:saveFormsData`.

**SDK candidates:** `Wordprocessing.SaveFormsData`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-74"></a>

## 2.15.1.74 — saveInvalidXml (Allow Saving Document As XML File When Custom XML Markup Is Invalid)

Source: [Part 4 §2.15.1.74, printed p. 1232, PDF p. 2021](../../../OpenXmlSpec.pdf#page=2021).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Invalid) This element specifies that this document should be capable of being saved into a format consisting of a single XML file (not defined by this Office Open XML Standard) when its contents are invalid based on the custom XML markup contained in the document. This setting has no effect on documents that do not contain custom XML markup, or that do contain custom XML markup but do not have a schema attached. [Guidance: Because this setting specifies behavior when saving to an alternative file format not defined by this Office Open XML Standard, this behavior is optional. end guidance] …

**XML:** `w:saveInvalidXml`.

**SDK candidates:** `Wordprocessing.SaveInvalidXml`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-75"></a>

## 2.15.1.75 — savePreviewPicture (Generate Thumbnail For Document On Save)

Source: [Part 4 §2.15.1.75, printed p. 1233, PDF p. 2022](../../../OpenXmlSpec.pdf#page=2022).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies if a document's Thumbnail part should be generated for the contents of the first page of this document when saved by application which support document thumbnail generation. If this element is omitted, then applications may choose to save a thumbnail, however, that behavior is not required. If this element is specified, a thumbnail must be produced if that functionality is supported.

**XML:** `w:savePreviewPicture`.

**SDK candidates:** `Wordprocessing.SavePreviewPicture`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** Parent Elements settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-76"></a>

## 2.15.1.76 — saveThroughXslt (Custom XSL Transform To Use When Saving As XML File)

Source: [Part 4 §2.15.1.76, printed p. 1234, PDF p. 2023](../../../OpenXmlSpec.pdf#page=2023).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the location of a custom XSL transform which shall be used when this document is saved as a single XML file (in a format not defined by this Office Open XML Standard). [Guidance: Because this setting specifies behavior when saving to an alternative file format not defined by this Office Open XML Standard, this behavior is optional. end guidance] If this element is omitted, then no custom XSL transform shall be used when saving this file as a single XML file. If the useXSLTWhenSaving element (§2.15.1.92) is omitted or set to false, then this transform shall not …

**XML:** `w:saveThroughXslt`.

**SDK candidates:** `Wordprocessing.SaveThroughXslt`.

**Schema type declarations:** `CT_SaveThroughXslt`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `r:id` | `reference/inline` | optional | — |
| `solutionID` | `ST_String` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-77"></a>

## 2.15.1.77 — saveXmlDataOnly (Only Save Custom XML Markup)

Source: [Part 4 §2.15.1.77, printed p. 1236, PDF p. 2025](../../../OpenXmlSpec.pdf#page=2025).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the contents of this document shall be saved as an XML file containing only the custom XML markup in this document in its regular form. The resulting document will not conform to this Office Open XML Standard (i.e. this is an export-only save option for a WordprocessingML document). [Rationale: This setting is typically used to extract custom XML markup from a WordprocessingML document for further processing by XML-enabled applications. end rationale] If this element is omitted, then the contents of the entire document (not just custom XML markup) should be saved according to the definition of …

**XML:** `w:saveXmlDataOnly`.

**SDK candidates:** `Wordprocessing.SaveXmlDataOnly`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-78"></a>

## 2.15.1.78 — settings (Document Settings)

Source: [Part 4 §2.15.1.78, printed p. 1237, PDF p. 2026](../../../OpenXmlSpec.pdf#page=2026).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the settings that are applied to a WordprocessingML document. This element is the root element of the Document Settings part in a WordprocessingML document.

**XML:** `w:settings`.

**SDK candidates:** `Wordprocessing.Settings`.

**Schema type declarations:** `CT_Settings`.

**Referenced schema/base types:** `CT_Captions`, `CT_CharacterSpacing`, `CT_ColorSchemeMapping`, `CT_Compat`, `CT_DecimalNumber`, `CT_DocProtect`, `CT_DocRsids`, `CT_DocType`, `CT_DocVars`, `CT_EdnDocProps`, `CT_Empty`, `CT_FtnDocProps`, `CT_Kinsoku`, `CT_Language`, `CT_MailMerge`, `CT_OnOff`, `CT_Proof`, `CT_ReadingModeInkLockDown`, `CT_Rel`, `CT_SaveThroughXslt`, `CT_ShapeDefaults`, `CT_ShortHexNumber`, `CT_SmartTagType`, `CT_String`, `CT_TrackChangesView`, `CT_TwipsMeasure`, `CT_View`, `CT_WriteProtection`, `CT_WritingStyle`, `CT_Zoom`.

**Parent contexts:** Parent Elements Root element of WordprocessingML Document Settings part.

**Child element references:** `activeWritingStyle` (§2.15.1.1); `alignBordersAndEdges` (§2.15.1.2); `alwaysShowPlaceholderText` (§2.15.1.4); `attachedSchema` (§2.15.1.5); `attachedTemplate` (§2.15.1.6); `autoFormatOverride` (§2.15.1.9); `autoHyphenation` (§2.15.1.10); `bookFoldPrinting` (§2.15.1.11); `bookFoldPrintingSheets` (§2.15.1.12); `bookFoldRevPrinting` (§2.15.1.13); `bordersDoNotSurroundFooter` (§2.15.1.14); `bordersDoNotSurroundHeader` (§2.15.1.15); `captions` (§2.15.1.17); `characterSpacingControl` (§2.15.1.18); `clickAndTypeStyle` (§2.15.1.19); `clrSchemeMapping` (§2.15.1.20); `compat` (§2.15.3.9); `consecutiveHyphenLimit` (§2.15.1.21); `decimalSymbol` (§2.15.1.22); `defaultTableStyle` (§2.15.1.23); `defaultTabStop` (§2.15.1.24); `displayBackgroundShape` (§2.15.1.25); `displayHorizontalDrawingGridEvery` (§2.15.1.26); `displayVerticalDrawingGridEvery` (§2.15.1.27); `documentProtection` (§2.15.1.28); `documentType` (§2.15.1.29); `docVars` (§2.15.1.31); `doNotAutoCompressPictures` (§2.15.1.32); `doNotDemarcateInvalidXml` (§2.15.1.33); `doNotEmbedSmartTags` (§2.15.1.35); `doNotHyphenateCaps` (§2.15.1.36); `doNotShadeFormData` (§2.15.1.38); `doNotTrackFormatting` (§2.15.1.39); `doNotTrackMoves` (§2.15.1.40); `doNotUseMarginsForDrawingGridOrigin` (§2.15.1.41); `doNotValidateAgainstSchema` (§2.15.1.42); `drawingGridHorizontalOrigin` (§2.15.1.43); `drawingGridHorizontalSpacing` (§2.15.1.44); `drawingGridVerticalOrigin` (§2.15.1.45); `drawingGridVerticalSpacing` (§2.15.1.46); `embedSystemFonts` (§2.8.2.7); `embedTrueTypeFonts` (§2.8.2.8); `endnotePr` (§2.11.4); `evenAndOddHeaders` (§2.10.1); `footnotePr` (§2.11.11); `forceUpgrade` (§2.15.1.47); `formsDesign` (§2.15.1.48); `gutterAtTop` (§2.15.1.49); `hdrShapeDefaults` (§2.15.1.50); `hideGrammaticalErrors` (§2.15.1.51); `hideSpellingErrors` (§2.15.1.52); `hyphenationZone` (§2.15.1.53); `ignoreMixedContent` (§2.15.1.54); `linkStyles` (§2.15.1.55); `listSeparator` (§2.15.1.56); `mailMerge` (§2.14.20); `mirrorMargins` (§2.15.1.57); `noLineBreaksAfter` (§2.15.1.58); `noLineBreaksBefore` (§2.15.1.59); `noPunctuationKerning` (§2.15.1.60); `printFormsData` (§2.15.1.61); `printFractionalCharacterWidth` (§2.15.1.62); `printPostScriptOverText` (§2.15.1.63); `printTwoOnOne` (§2.15.1.64); `proofState` (§2.15.1.65); `readModeInkLockDown` (§2.15.1.66); `removeDateAndTime` (§2.15.1.67); `removePersonalInformation` (§2.15.1.68); `revisionView` (§2.15.1.69); `rsids` (§2.15.1.72); `saveFormsData` (§2.15.1.73); `saveInvalidXml` (§2.15.1.74); `savePreviewPicture` (§2.15.1.75); `saveSubsetFonts` (§2.8.2.15); `saveThroughXslt` (§2.15.1.76); `saveXmlDataOnly` (§2.15.1.77); `shapeDefaults` (§2.15.1.79); `showEnvelope` (§2.15.1.80); `showXMLTags` (§2.15.1.81); `smartTagType` (§2.15.1.82); `strictFirstAndLastChars` (§2.15.1.83); `styleLockQFSet` (§2.15.1.84); `styleLockTheme` (§2.15.1.85); `stylePaneFormatFilter` (§2.15.1.86); `stylePaneSortMethod` (§2.15.1.87); `summaryLength` (§2.15.1.88); `themeFontLang` (§2.15.1.89); `trackRevisions` (§2.15.1.90); `uiCompat97To2003` (§2.15.3.54); `updateFields` (§2.15.1.91); `useXSLTWhenSaving` (§2.15.1.92); `view` (§2.15.1.93); `writeProtection` (§2.15.1.94); `zoom` (§2.15.1.95).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-79"></a>

## 2.15.1.79 — shapeDefaults (Default Properties for VML Objects in Main Document)

Source: [Part 4 §2.15.1.79, printed p. 1244, PDF p. 2033](../../../OpenXmlSpec.pdf#page=2033).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the default parameters for object using the VML syntax (§6.1) inserted in the body (the main document story, comments, footnotes, and endnotes) of the WordprocessingML document. The definition and semantics of these parameters is described in the VML - Office Drawing subclause (§6.2) of this Office Open XML Standard. If this element is omitted, then no default properties are applied to VML objects in the body of this document.

**XML:** `w:shapeDefaults`.

**SDK candidates:** `Wordprocessing.ShapeDefaults`.

**Schema type declarations:** `CT_ShapeDefaults`.

**Parent contexts:** settings (§2.15.1.78).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-80"></a>

## 2.15.1.80 — showEnvelope (Show E-Mail Message Header)

Source: [Part 4 §2.15.1.80, printed p. 1244, PDF p. 2033](../../../OpenXmlSpec.pdf#page=2033).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that an e-mail message header shall be displayed when this document is opened, if an e- mail header is supported by the application opening the file. If this element is omitted, then applications shall not display the e-mail message header automatically when this file is opened, even if one is available in the application opening the file.

**XML:** `w:showEnvelope`.

**SDK candidates:** `Wordprocessing.ShowEnvelope`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-81"></a>

## 2.15.1.81 — showXMLTags (Show Visual Indicators for Custom XML Markup Start/End Locations)

Source: [Part 4 §2.15.1.81, printed p. 1245, PDF p. 2034](../../../OpenXmlSpec.pdf#page=2034).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Locations) This element specifies that some visual indicator shall be provided for the start and end locations of custom XML markup present in this document, if any. If this element is omitted, then applications should not provide any visual indicator of the locations of custom XML markup start/end tags.

**XML:** `w:showXMLTags`.

**SDK candidates:** `Wordprocessing.ShowXmlTags`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-82"></a>

## 2.15.1.82 — smartTagType (Supplementary Smart Tag Information)

Source: [Part 4 §2.15.1.82, printed p. 1246, PDF p. 2035](../../../OpenXmlSpec.pdf#page=2035).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies optional supplementary information about one or more smart tags (§2.5.1.9) used in the current WordprocessingML document. This supplementary data is linked to the smart tag to which it applies via its name and namespaceuri attributes.

**XML:** `w:smartTagType`.

**Schema type declarations:** `CT_SmartTagType`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** Parent Elements settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `namespaceuri` | `ST_String` | not stated | — |
| `name` | `ST_String` | not stated | — |
| `url` | `ST_String` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-83"></a>

## 2.15.1.83 — strictFirstAndLastChars (Use Strict Kinsoku Rules for Japanese Text)

Source: [Part 4 §2.15.1.83, printed p. 1248, PDF p. 2037](../../../OpenXmlSpec.pdf#page=2037).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the strict set of Kinsoku rules shall be applied to Japanese text in this document when the kinsoku element (§2.3.1.16) is applied to that text. The resulting line breaking rules are provided on the kinsoku element. If this element is omitted, then standard rules shall apply to Japanese text when the kinsoku element is applied to that text.

**XML:** `w:strictFirstAndLastChars`.

**SDK candidates:** `Wordprocessing.StrictFirstAndLastChars`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-84"></a>

## 2.15.1.84 — styleLockQFSet (Prevent Replacement of Styles Part)

Source: [Part 4 §2.15.1.84, printed p. 1249, PDF p. 2038](../../../OpenXmlSpec.pdf#page=2038).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether applications shall prevent the replacement of the complete set of styles stored in the Styles part when editing this document. This setting should not preclude the editing or removal of individual styles, instead, it should only prevent the removal and replacement of the entire styles part in a single operation (either through a user interface or a programmatic operation). If this element is omitted, then applications may allow the replacement of the entire styles part in this document.

**XML:** `w:styleLockQFSet`.

**SDK candidates:** `Wordprocessing.StyleLockStylesPart`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-85"></a>

## 2.15.1.85 — styleLockTheme (Prevent Modification of Themes Part)

Source: [Part 4 §2.15.1.85, printed p. 1250, PDF p. 2039](../../../OpenXmlSpec.pdf#page=2039).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether applications shall prevent the modification of the document's theme information stored in the Theme part when editing this document. This setting should not preclude the use of the theme information, instead, it should only prevent the modification of the theme part in a single operation (either through a user interface or a programmatic operation). If this element is omitted, then applications may allow the replacement or modification of the theme part in this document.

**XML:** `w:styleLockTheme`.

**SDK candidates:** `Wordprocessing.StyleLockThemesPart`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-86"></a>

## 2.15.1.86 — stylePaneFormatFilter (Suggested Filtering for List of Document Styles)

Source: [Part 4 §2.15.1.86, printed p. 1251, PDF p. 2040](../../../OpenXmlSpec.pdf#page=2040).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a set of suggested filters which should be applied to the list of document styles in this application if the styles are displayed in a user interface. The val attribute of this element contains a bitmask of the following filtering options: Value Description 0x0001 Specifies that all styles present in the styles part should be displayed in the list of document styles. 0x0002 Specifies that only styles with the customStyle attribute should be displayed in the list of document styles. 0x0004 Specifies that all latent styles should be displayed in the list of document styles. 0x0008 Specifies …

**XML:** `w:stylePaneFormatFilter`.

**SDK candidates:** `Wordprocessing.StylePaneFormatFilter`.

**Schema type declarations:** `CT_ShortHexNumber`.

**Referenced schema/base types:** `ST_ShortHexNumber`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_ShortHexNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-87"></a>

## 2.15.1.87 — stylePaneSortMethod (Suggested Sorting for List of Document Styles)

Source: [Part 4 §2.15.1.87, printed p. 1253, PDF p. 2042](../../../OpenXmlSpec.pdf#page=2042).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a suggested sorting which should be applied to the list of document styles in this application if the styles are displayed in a user interface. The val attribute of this element specifies one of the following sorting options: Value Description 0x0000 Specifies that styles which are visible should be sorted by their names. 0x0001 Specifies that styles which are visible should be sorted by their UI priority using the uiPriority element (§2.7.3.19). 0x0002 Specifies that styles which are visible should be sorted by the default sorting of the host application. 0x0003 Specifies that styles which are visible …

**XML:** `w:stylePaneSortMethod`.

**SDK candidates:** `Wordprocessing.StylePaneSortMethods`.

**Schema type declarations:** `CT_ShortHexNumber`.

**Referenced schema/base types:** `ST_ShortHexNumber`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_ShortHexNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-88"></a>

## 2.15.1.88 — summaryLength (Percentage of Document to Use When Generating Summary)

Source: [Part 4 §2.15.1.88, printed p. 1254, PDF p. 2043](../../../OpenXmlSpec.pdf#page=2043).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the size for automatic document summaries performed on the content of a WordprocessingML document. An automatic document summary is a subset of text contained in a document deemed by the hosting application to summarize the content of the WordprocessingML document. The val attribute of this element specifies the size of an automatic document summary to be performed on a given WordprocessingML document as a percentage of the total size of the given WordprocessingML document. Performing an automatic document summary is a runtime operation outside the scope of this Office Open XML Standard. If this element is omitted, …

**XML:** `w:summaryLength`.

**SDK candidates:** `Wordprocessing.SummaryLength`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-89"></a>

## 2.15.1.89 — themeFontLang (Theme Font Languages)

Source: [Part 4 §2.15.1.89, printed p. 1255, PDF p. 2044](../../../OpenXmlSpec.pdf#page=2044).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the language which shall be used to determine the appropriate theme fonts in the document's Theme part which map to the major/minor theme fonts. These mappings are performed as follows:  For majorAscii/majorHAnsi, locate the font element (§5.1.4.1.16) in the majorFont element (§5.1.4.1.24) in the theme part for the language specified by the val attribute  For majorBidi, locate the font element in the majorFont element in the theme part for the language specified by the bidi attribute  For majorEastAsia, locate the font element in the majorFont element in the theme part for the language specified …

**XML:** `w:themeFontLang`.

**SDK candidates:** `Wordprocessing.ThemeFontLanguages`.

**Schema type declarations:** `CT_Language`.

**Referenced schema/base types:** `ST_Lang`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Lang` | optional | — |
| `eastAsia` | `ST_Lang` | optional | — |
| `bidi` | `ST_Lang` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-90"></a>

## 2.15.1.90 — trackRevisions (Track Revisions to Document)

Source: [Part 4 §2.15.1.90, printed p. 1258, PDF p. 2047](../../../OpenXmlSpec.pdf#page=2047).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that applications shall track revisions made to the WordprocessingML document. Revisions are changes to a WordprocessingML document which are recorded such that they can be viewed independently, accepted or removed, and reverted if needed. When revisions are tracked, the resulting WordprocessingML markup in the Revisions subclause of this document describes the necessary syntax. If this element is omitted, then revisions shall not be generated by changes to the contents of this document.

**XML:** `w:trackRevisions`.

**SDK candidates:** `Wordprocessing.TrackRevisions`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-91"></a>

## 2.15.1.91 — updateFields (Automatically Recalculate Fields on Open)

Source: [Part 4 §2.15.1.91, printed p. 1261, PDF p. 2050](../../../OpenXmlSpec.pdf#page=2050).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether the fields contained in this document should automatically have their field result recalculated from the field codes when this document is opened by an application which supports field calculations.

**XML:** `w:updateFields`.

**SDK candidates:** `Wordprocessing.UpdateFieldsOnOpen`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-92"></a>

## 2.15.1.92 — useXSLTWhenSaving (Save Document as XML File through Custom XSL Transform)

Source: [Part 4 §2.15.1.92, printed p. 1262, PDF p. 2051](../../../OpenXmlSpec.pdf#page=2051).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that this document should be saved through the custom XSLT transform defined by the saveThroughXslt element (§2.15.1.76) in this document when it is saved as a single XML file (not defined by this Office Open XML Standard). [Guidance: Because this setting specifies behavior when saving to an alternative file format not defined by this Office Open XML Standard, this behavior is optional. end guidance] If the saveXmlDataOnly element (§2.15.1.77) is specified, then the single XML file to be transformed is the custom XML markup of the document, otherwise, it a format outside the scope of this Office …

**XML:** `w:useXSLTWhenSaving`.

**SDK candidates:** `Wordprocessing.UseXsltWhenSaving`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-93"></a>

## 2.15.1.93 — view (Document View Setting)

Source: [Part 4 §2.15.1.93, printed p. 1263, PDF p. 2052](../../../OpenXmlSpec.pdf#page=2052).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the manner in which the contents of this document should be displayed when opened by an application. If this element is omitted, then an application may view the document in any desired default state.

**XML:** `w:view`.

**SDK candidates:** `Wordprocessing.View`.

**Schema type declarations:** `CT_View`.

**Referenced schema/base types:** `ST_View`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_View` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-94"></a>

## 2.15.1.94 — writeProtection (Write Protection)

Source: [Part 4 §2.15.1.94, printed p. 1264, PDF p. 2053](../../../OpenXmlSpec.pdf#page=2053).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the write protection settings which have been applied to a WordprocessingML document. Write protection refers to a mode in which the document's contents cannot be edited, and the document cannot be resaved using the same file name. This setting is independent of the documentProtection (§2.15.1.28) element, but like document protection, this setting is not intended as a security feature and may be ignored. When present, the write protection shall result in one of two write protection behaviors:  If the password attribute is present, or both attributes are omitted, then the application shall prompt for a password …

**XML:** `w:writeProtection`.

**SDK candidates:** `Wordprocessing.WriteProtection`.

**Schema type declarations:** `CT_WriteProtection`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `recommended` | `ST_OnOff` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-1-95"></a>

## 2.15.1.95 — zoom (Magnification Setting)

Source: [Part 4 §2.15.1.95, printed p. 1271, PDF p. 2060](../../../OpenXmlSpec.pdf#page=2060).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the magnification level which should be applied to a document when it is displayed by an application. The zoom level is specified with the use of two attributes stored on this element:  val, which stores the type of zoom applied to the document  percent, which stores the zoom percentage to be used when rendering the document If both attributes are present, then the percent attribute shall be treated as a 'cached' value and only used when the value none is specified for the val attribute. If this element is omitted, then applications may display the …

**XML:** `w:zoom`.

**SDK candidates:** `Wordprocessing.Zoom`.

**Schema type declarations:** `CT_Zoom`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_Zoom`.

**Parent contexts:** settings (§2.15.1.78).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Zoom` | optional | — |
| `percent` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
