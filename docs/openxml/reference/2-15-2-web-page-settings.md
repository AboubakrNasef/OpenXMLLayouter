# 2.15.2 — Web Page Settings

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.15.2. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Classify each setting as layout-affecting, document-behavior, security/preservation, or UI-only. Apply layout-affecting settings early; do not implement editing/printing UI behavior in the PDF renderer.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.15.2](#s-2-15-2) | Web Page Settings | topic |
| [2.15.2.1](#s-2-15-2-1) | allowPNG (Allow PNG as Graphic Format) | element |
| [2.15.2.2](#s-2-15-2-2) | blockQuote (Data for HTML blockquote Element) | element |
| [2.15.2.3](#s-2-15-2-3) | bodyDiv (Data for HTML body Element) | element |
| [2.15.2.4](#s-2-15-2-4) | bottom (Bottom Border for HTML div) | element |
| [2.15.2.5](#s-2-15-2-5) | color (Frameset Splitter Color) | element |
| [2.15.2.6](#s-2-15-2-6) | div (Information About Single HTML div Element) | element |
| [2.15.2.7](#s-2-15-2-7) | divBdr (Set of Borders for HTML div) | element |
| [2.15.2.8](#s-2-15-2-8) | divs (Information about HTML div Elements) | element |
| [2.15.2.9](#s-2-15-2-9) | divsChild (Child div Elements Contained within Current div) | element |
| [2.15.2.10](#s-2-15-2-10) | doNotOrganizeInFolder (Do Not Place Supporting Files in Subdirectory) | element |
| [2.15.2.11](#s-2-15-2-11) | doNotRelyOnCSS (Do Not Rely on CSS for Font Face Formatting) | element |
| [2.15.2.12](#s-2-15-2-12) | doNotSaveAsSingleFile (Recommend Web Page Format over Single File Web Page Format) | element |
| [2.15.2.13](#s-2-15-2-13) | doNotUseLongFileNames (Do Not Use File Names Longer than 8.3 Characters) | element |
| [2.15.2.14](#s-2-15-2-14) | encoding (Output Encoding When Saving as Web Page) | element |
| [2.15.2.15](#s-2-15-2-15) | flatBorders (Frameset Splitter Border Style) | element |
| [2.15.2.16](#s-2-15-2-16) | frame (Single Frame Properties) | element |
| [2.15.2.17](#s-2-15-2-17) | frameLayout (Frameset Layout) | element |
| [2.15.2.18](#s-2-15-2-18) | frameset (Root Frameset Definition) | element |
| [2.15.2.19](#s-2-15-2-19) | frameset (Nested Frameset Definition) | element |
| [2.15.2.20](#s-2-15-2-20) | framesetSplitbar (Frameset Splitter Properties) | element |
| [2.15.2.21](#s-2-15-2-21) | left (Left Border for HTML div) | element |
| [2.15.2.22](#s-2-15-2-22) | linkedToFile (Maintain Link to Existing File) | element |
| [2.15.2.23](#s-2-15-2-23) | marBottom (Bottom Margin for HTML div) | element |
| [2.15.2.24](#s-2-15-2-24) | marH (Top and Bottom Margin for Frame) | element |
| [2.15.2.25](#s-2-15-2-25) | marLeft (Left Margin for HTML div) | element |
| [2.15.2.26](#s-2-15-2-26) | marRight (Right Margin for HTML div) | element |
| [2.15.2.27](#s-2-15-2-27) | marTop (Top Margin for HTML div) | element |
| [2.15.2.28](#s-2-15-2-28) | marW (Left and Right Margin for Frame) | element |
| [2.15.2.29](#s-2-15-2-29) | name (Frame Name) | element |
| [2.15.2.30](#s-2-15-2-30) | noBorder (Do Not Display Frameset Splitters) | element |
| [2.15.2.31](#s-2-15-2-31) | noResizeAllowed (Frame Cannot Be Resized) | element |
| [2.15.2.32](#s-2-15-2-32) | optimizeForBrowser (Disable Features Not Supported by Target Web Browser) | element |
| [2.15.2.33](#s-2-15-2-33) | pixelsPerInch (Pixels per Inch for Graphics/Images) | element |
| [2.15.2.34](#s-2-15-2-34) | relyOnVML (Utilize VML When Saving as Web Page) | element |
| [2.15.2.35](#s-2-15-2-35) | right (Right Border for HTML div) | element |
| [2.15.2.36](#s-2-15-2-36) | saveSmartTagsAsXml (Save Smart Tag Data in XML Property Bag) | element |
| [2.15.2.37](#s-2-15-2-37) | scrollbar (Scrollbar Display Option) | element |
| [2.15.2.38](#s-2-15-2-38) | sourceFileName (Source File for Frame) | element |
| [2.15.2.39](#s-2-15-2-39) | sz (Frame Size) | element |
| [2.15.2.40](#s-2-15-2-40) | sz (Nested Frameset Size) | element |
| [2.15.2.41](#s-2-15-2-41) | targetScreenSz (Target Screen Size for Web Page) | element |
| [2.15.2.42](#s-2-15-2-42) | top (Top Border for HTML div) | element |
| [2.15.2.43](#s-2-15-2-43) | w (Frameset Splitter Width) | element |
| [2.15.2.44](#s-2-15-2-44) | webSettings (Web Page Settings) | element |

<a id="s-2-15-2"></a>

## 2.15.2 — Web Page Settings

Source: [Part 4 §2.15.2, printed p. 1273, PDF p. 2062](../../../OpenXmlSpec.pdf#page=2062).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

The next group of settings stored in WordprocessingML is web page settings. These settings specify two categories of settings:  Settings which are related to HTML documents (i.e. frameset definitions) that may be used in WordprocessingML documents as well  All settings which affect how this document shall be handled when it is saved as HTML. Actually saving a document as HTML is outside of the scope of this Office Open XML Standard, but in order to ensure the maximum interoperability between a WordprocessingML document and an HTML document, settings not explicitly stored elsewhere are stored in these settings.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-1"></a>

## 2.15.2.1 — allowPNG (Allow PNG as Graphic Format)

Source: [Part 4 §2.15.2.1, printed p. 1273, PDF p. 2062](../../../OpenXmlSpec.pdf#page=2062).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that applications shall allow use of the PNG file format when the contents of this WordprocessingML document are saved as a web page. This includes all supporting images used as part of this HTML web page. If this element is omitted from the document, then the PNG file format shall not be allowed when this document is saved as a web page, and that another suitable file format (such as the JPEG file format) should be utilized in its place.

**XML:** `w:allowPNG`.

**SDK candidates:** `Wordprocessing.AllowPNG`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** webSettings (§2.15.2.44).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-2"></a>

## 2.15.2.2 — blockQuote (Data for HTML blockquote Element)

Source: [Part 4 §2.15.2.2, printed p. 1275, PDF p. 2064](../../../OpenXmlSpec.pdf#page=2064).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the current div element does not represent an HTML div element, but rather represents an HTML blockquote element. This element shall specify that this container shall be written out using the blockquote element if this document is subsequently saved as HTML. If this element is omitted, then the current div element does not represent an HTML blockquote element. If both this element and the bodyDiv element (§2.15.2.3) are specified, then this element shall take precedence in all cases.

**XML:** `w:blockQuote`.

**SDK candidates:** `Wordprocessing.BlockQuote`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** div (§2.15.2.6).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-3"></a>

## 2.15.2.3 — bodyDiv (Data for HTML body Element)

Source: [Part 4 §2.15.2.3, printed p. 1276, PDF p. 2065](../../../OpenXmlSpec.pdf#page=2065).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the current div element does not represent an HTML div element, but rather represents formatting properties on the HTML body element. This element shall specify that the properties specified by this container shall be written out onto the body element if this document is subsequently saved as HTML. If this element is omitted, then the current div element does not represent an HTML body element. If both this element and the blockQuote element (§2.15.2.2) are specified, then this element shall be ignored. If this element is specified on any div which is not the main div …

**XML:** `w:bodyDiv`.

**SDK candidates:** `Wordprocessing.BodyDiv`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** div (§2.15.2.6).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-4"></a>

## 2.15.2.4 — bottom (Bottom Border for HTML div)

Source: [Part 4 §2.15.2.4, printed p. 1277, PDF p. 2066](../../../OpenXmlSpec.pdf#page=2066).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which shall be displayed at the bottom of the boundaries of the current HTML div object. If this element is omitted, then this HTML div object shall not have a bottom border.

**XML:** `w:bottom`.

**SDK candidates:** `Wordprocessing.BottomBorder`, `Wordprocessing.BottomMargin`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** divBdr (§2.15.2.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Border` | required | — |
| `color` | `ST_HexColor` | optional | — |
| `themeColor` | `ST_ThemeColor` | optional | — |
| `themeTint` | `ST_UcharHexNumber` | optional | — |
| `themeShade` | `ST_UcharHexNumber` | optional | — |
| `sz` | `ST_EighthPointMeasure` | optional | — |
| `space` | `ST_PointMeasure` | optional | — |
| `shadow` | `ST_OnOff` | optional | — |
| `frame` | `ST_OnOff` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-5"></a>

## 2.15.2.5 — color (Frameset Splitter Color)

Source: [Part 4 §2.15.2.5, printed p. 1284, PDF p. 2073](../../../OpenXmlSpec.pdf#page=2073).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the color of the splitters within the frameset in this WordprocessingML document. This element shall only be honored on the root frameset for this document, and may be ignored for all nested framesets in this document. If this element is omitted, then the default color of the splitter may be automatically determined by the application displaying this WordprocessingML document (equivalent to a val attribute value of auto).

**XML:** `w:color`.

**SDK candidates:** `Wordprocessing.Color`.

**Schema type declarations:** `CT_Color`.

**Referenced schema/base types:** `ST_HexColor`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** framesetSplitbar (§2.15.2.20).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_HexColor` | required | — |
| `themeColor` | `ST_ThemeColor` | optional | — |
| `themeTint` | `ST_UcharHexNumber` | optional | — |
| `themeShade` | `ST_UcharHexNumber` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-6"></a>

## 2.15.2.6 — div (Information About Single HTML div Element)

Source: [Part 4 §2.15.2.6, printed p. 1288, PDF p. 2077](../../../OpenXmlSpec.pdf#page=2077).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies information about a single HTML div, body, or blockquote element which was included in this document, so that that information (which is stored on a logical structure with no direct analog in WordprocessingML) may be maintained when an HTML document is stored in the WordprocessingML format. The div element stores the following information about these structures:  The child HTML div, and blockquote elements  The borders for the element  The margins for the element When the resulting WordprocessingML document is displayed by an application, the settings specified by this information shall be reflected in the …

**XML:** `w:div`.

**SDK candidates:** `Wordprocessing.Div`.

**Schema type declarations:** `CT_Div`.

**Referenced schema/base types:** `CT_DivBdr`, `CT_Divs`, `CT_OnOff`, `CT_SignedTwipsMeasure`, `ST_DecimalNumber`.

**Parent contexts:** divs (§2.15.2.8); divsChild (§2.15.2.9).

**Child element references:** `blockQuote` (§2.15.2.2); `bodyDiv` (§2.15.2.3); `divBdr` (§2.15.2.7); `divsChild` (§2.15.2.9); `marBottom` (§2.15.2.23); `marLeft` (§2.15.2.25); `marRight` (§2.15.2.26); `marTop` (§2.15.2.27).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `id` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-7"></a>

## 2.15.2.7 — divBdr (Set of Borders for HTML div)

Source: [Part 4 §2.15.2.7, printed p. 1292, PDF p. 2081](../../../OpenXmlSpec.pdf#page=2081).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of borders for the boundaries of the current HTML div, body, or blockquote element, using the four border types defined by its child elements. If this element is omitted, then there shall be no borders associated with the current HTML v, body, or blockquote element.

**XML:** `w:divBdr`.

**SDK candidates:** `Wordprocessing.DivBorder`.

**Schema type declarations:** `CT_DivBdr`.

**Referenced schema/base types:** `CT_Border`.

**Parent contexts:** div (§2.15.2.6).

**Child element references:** `bottom` (§2.15.2.4); `left` (§2.15.2.21); `right` (§2.15.2.35); `top` (§2.15.2.42).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-8"></a>

## 2.15.2.8 — divs (Information about HTML div Elements)

Source: [Part 4 §2.15.2.8, printed p. 1293, PDF p. 2082](../../../OpenXmlSpec.pdf#page=2082).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies all information about the set of HTML div elements (as well as the body and blockquote elements) which were included in this document, so that that information (which is stored on a logical structure with no direct analog in WordprocessingML) may be maintained when an HTML document is stored in the WordprocessingML format. The divs element stores the following information about these structures:  The parent/child structure of HTML div, blockquote, and body elements  The borders for each of these elements  The margins for each of these elements When the resulting WordprocessingML document is displayed …

**XML:** `w:divs`.

**SDK candidates:** `Wordprocessing.Divs`.

**Schema type declarations:** `CT_Divs`.

**Referenced schema/base types:** `CT_Div`.

**Parent contexts:** webSettings (§2.15.2.44).

**Child element references:** `div` (§2.15.2.6).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-9"></a>

## 2.15.2.9 — divsChild (Child div Elements Contained within Current div)

Source: [Part 4 §2.15.2.9, printed p. 1295, PDF p. 2084](../../../OpenXmlSpec.pdf#page=2084).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of HTML div or blockquote elements which are contained within the current HTML div, body, or blockquote element, establishing the parent/child hierarchy of the original set of these elements. When an HTML document containing these objects is saved in the WordprocessingML format, WordprocessingML objects store a reference to their most immediate parent div, body, or blockquote element using the divId element. However, since only a single reference is stored, this information is often insufficient to determine the appropriate parent/child hierarchy for the original HTML div data, so it can be applied appropriately. This element allows …

**XML:** `w:divsChild`.

**SDK candidates:** `Wordprocessing.DivsChild`.

**Schema type declarations:** `CT_Divs`.

**Referenced schema/base types:** `CT_Div`.

**Parent contexts:** div (§2.15.2.6).

**Child element references:** `div` (§2.15.2.6).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-10"></a>

## 2.15.2.10 — doNotOrganizeInFolder (Do Not Place Supporting Files in Subdirectory)

Source: [Part 4 §2.15.2.10, printed p. 1297, PDF p. 2086](../../../OpenXmlSpec.pdf#page=2086).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that applications shall not automatically place all supporting files (images which are part of this HTML web page, etc.) in a subdirectory when the contents of this WordprocessingML document are saved as a web page. Typically, applications which save a document as a web page consisting of multiple files save all supporting files in a subdirectory next to the main HTML file (in order to keep those files organized). This element specifies the files shall be placed in the same directory as the actual web page. If this element is omitted from the document, then all supporting …

**XML:** `w:doNotOrganizeInFolder`.

**SDK candidates:** `Wordprocessing.DoNotOrganizeInFolder`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** webSettings (§2.15.2.44).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-11"></a>

## 2.15.2.11 — doNotRelyOnCSS (Do Not Rely on CSS for Font Face Formatting)

Source: [Part 4 §2.15.2.11, printed p. 1298, PDF p. 2087](../../../OpenXmlSpec.pdf#page=2087).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether applications may rely on the CSS properties for font face (the font-family property) when saving this WordprocessingML document as a web page. If this element is utilized, then the HTML font element should be used either in place of or in concert with these CSS properties in order to specify the font face formatting for the resulting web page. If this element is omitted, then applications may choose to rely on the CSS properties for font face as desired.

**XML:** `w:doNotRelyOnCSS`.

**SDK candidates:** `Wordprocessing.DoNotRelyOnCSS`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** webSettings (§2.15.2.44).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-12"></a>

## 2.15.2.12 — doNotSaveAsSingleFile (Recommend Web Page Format over Single File Web Page Format)

Source: [Part 4 §2.15.2.12, printed p. 1300, PDF p. 2089](../../../OpenXmlSpec.pdf#page=2089).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Format) This element specifies that applications should recommend that new web page files generated using this WordprocessingML document use a multi-file web page format (HTML), rather than a single-file web page format (MHTML) when this document is saved as an HTML web page. This setting shall not prevent the use of the MHTML format; it shall only cause applications to recommend (via a default) a non single-file format when saving as a web page.

**XML:** `w:doNotSaveAsSingleFile`.

**SDK candidates:** `Wordprocessing.DoNotSaveAsSingleFile`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** webSettings (§2.15.2.44).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-13"></a>

## 2.15.2.13 — doNotUseLongFileNames (Do Not Use File Names Longer than 8.3 Characters)

Source: [Part 4 §2.15.2.13, printed p. 1301, PDF p. 2090](../../../OpenXmlSpec.pdf#page=2090).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that applications shall ensure that the file names for all files generated when saving this document as a web page do not exceed eight characters with a three character extension. This includes all supporting files (images which are part of this HTML web page, etc.).

**XML:** `w:doNotUseLongFileNames`.

**SDK candidates:** `Wordprocessing.DoNotUseLongFileNames`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** webSettings (§2.15.2.44).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-14"></a>

## 2.15.2.14 — encoding (Output Encoding When Saving as Web Page)

Source: [Part 4 §2.15.2.14, printed p. 1302, PDF p. 2091](../../../OpenXmlSpec.pdf#page=2091).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the encoding which shall be used for the contents of this WordprocessingML document when it is saved as an HTML web page. The set of encodings supported by this element shall be derived from the standard set of character set definitions provided at http://www.iana.org/assignments/character-sets. If this element is omitted, then the default encoding for the current system shall be used when this document is saved as a web page. If the value of the val attribute is unknown or supported by an application, then the default encoding for the current system shall be used when this document …

**XML:** `w:encoding`.

**SDK candidates:** `Wordprocessing.WebPageEncoding`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** webSettings (§2.15.2.44).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-15"></a>

## 2.15.2.15 — flatBorders (Frameset Splitter Border Style)

Source: [Part 4 §2.15.2.15, printed p. 1303, PDF p. 2092](../../../OpenXmlSpec.pdf#page=2092).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the 3D style of the splitters within the frameset in this WordprocessingML document. This element shall only be honored on the root frameset for this document, and may be ignored for all nested framesets in this document. When this property is turned on, the borders for this frameset shall be flat (not 3D), otherwise they may be presented as 3D splitter when they are displayed. If this element is omitted, then the default style of the splitter should be a 3D splitter.

**XML:** `w:flatBorders`.

**SDK candidates:** `Wordprocessing.FlatBorders`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** framesetSplitbar (§2.15.2.20).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-16"></a>

## 2.15.2.16 — frame (Single Frame Properties)

Source: [Part 4 §2.15.2.16, printed p. 1304, PDF p. 2093](../../../OpenXmlSpec.pdf#page=2093).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the properties for a single frame within a frameset document. When a document defines a frameset using the frameset element; that frameset is composed of a set of frames, each of which is specified by a single frame element.

**XML:** `w:frame`.

**SDK candidates:** `Wordprocessing.Frame`.

**Schema type declarations:** `CT_Frame`.

**Referenced schema/base types:** `CT_FrameScrollbar`, `CT_OnOff`, `CT_PixelsMeasure`, `CT_Rel`, `CT_String`.

**Parent contexts:** frameset (§2.15.2.18); frameset (§2.15.2.19).

**Child element references:** `linkedToFile` (§2.15.2.22); `marH` (§2.15.2.24); `marW` (§2.15.2.28); `name` (§2.15.2.29); `noResizeAllowed` (§2.15.2.31); `scrollbar` (§2.15.2.37); `sourceFileName` (§2.15.2.38); `sz` (§2.15.2.39).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-17"></a>

## 2.15.2.17 — frameLayout (Frameset Layout)

Source: [Part 4 §2.15.2.17, printed p. 1306, PDF p. 2095](../../../OpenXmlSpec.pdf#page=2095).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the order in which the frames (and nested framesets) in a frameset shall be displayed. When a frameset is created, it can only contain frames which are stacked in one direction:  Vertically (one on top of another)  Horizontally (one next to another) This element specifies how the frames in this frameset are stacked, which shall also be used to interpret the sizes defined by the sz element (§2.15.2.39) for each frame. In order to determine the ordering of the constituent frames within this frameset, the ordering of the child frame and frameset elements shall be …

**XML:** `w:frameLayout`.

**SDK candidates:** `Wordprocessing.FrameLayout`.

**Schema type declarations:** `CT_FrameLayout`.

**Referenced schema/base types:** `ST_FrameLayout`.

**Parent contexts:** frameset (§2.15.2.18); frameset (§2.15.2.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_FrameLayout` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-18"></a>

## 2.15.2.18 — frameset (Root Frameset Definition)

Source: [Part 4 §2.15.2.18, printed p. 1308, PDF p. 2097](../../../OpenXmlSpec.pdf#page=2097).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that this document is the container for a frameset. This WordprocessingML element is analogous to the frameset element in HTML. When the frameset element is present within a document, that document shall serve as a frameset definition only; all of its normal document content shall therefore not be displayed as long as it contains at least one child frame or frameset element. If this element is omitted, then the currently document shall not be treated as a frameset definition; its regular document content shall be displayed.

**XML:** `w:frameset`.

**SDK candidates:** `Wordprocessing.Frameset`.

**Schema type declarations:** `CT_Frameset`.

**Referenced schema/base types:** `CT_Frame`, `CT_FrameLayout`, `CT_Frameset`, `CT_FramesetSplitbar`, `CT_String`.

**Parent contexts:** webSettings (§2.15.2.44).

**Child element references:** `frame` (§2.15.2.16); `frameLayout` (§2.15.2.17); `frameset` (§2.15.2.19); `framesetSplitbar` (§2.15.2.20); `sz` (§2.15.2.40).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-19"></a>

## 2.15.2.19 — frameset (Nested Frameset Definition)

Source: [Part 4 §2.15.2.19, printed p. 1310, PDF p. 2099](../../../OpenXmlSpec.pdf#page=2099).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a frameset which has been nested within another frameset within a WordprocessingML document. This WordprocessingML element is analogous to the frameset element in HTML (when that frameset is the child of another frameset element).

**XML:** `w:frameset`.

**SDK candidates:** `Wordprocessing.Frameset`.

**Schema type declarations:** `CT_Frameset`.

**Referenced schema/base types:** `CT_Frame`, `CT_FrameLayout`, `CT_Frameset`, `CT_FramesetSplitbar`, `CT_String`.

**Parent contexts:** frameset (§2.15.2.18); frameset (§2.15.2.19).

**Child element references:** `frame` (§2.15.2.16); `frameLayout` (§2.15.2.17); `frameset` (§2.15.2.19); `framesetSplitbar` (§2.15.2.20); `sz` (§2.15.2.40).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-20"></a>

## 2.15.2.20 — framesetSplitbar (Frameset Splitter Properties)

Source: [Part 4 §2.15.2.20, printed p. 1312, PDF p. 2101](../../../OpenXmlSpec.pdf#page=2101).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the properties for the splitters associated with this frameset. A splitter is a horizontal or vertical line which visually separates the contents of one frame from another within a frameset. If this element is omitted, then the default parameters for each of the child frameset properties shall be used for all splitters in this frameset.

**XML:** `w:framesetSplitbar`.

**SDK candidates:** `Wordprocessing.FramesetSplitbar`.

**Schema type declarations:** `CT_FramesetSplitbar`.

**Referenced schema/base types:** `CT_Color`, `CT_OnOff`, `CT_TwipsMeasure`.

**Parent contexts:** frameset (§2.15.2.18); frameset (§2.15.2.19).

**Child element references:** `color` (§2.15.2.5); `flatBorders` (§2.15.2.15); `noBorder` (§2.15.2.30); `w` (§2.15.2.43).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-21"></a>

## 2.15.2.21 — left (Left Border for HTML div)

Source: [Part 4 §2.15.2.21, printed p. 1313, PDF p. 2102](../../../OpenXmlSpec.pdf#page=2102).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which shall be displayed at the left of the boundaries of the current HTML div object. If this element is omitted, then this HTML div object shall not have a left border.

**XML:** `w:left`.

**SDK candidates:** `Wordprocessing.LeftBorder`, `Wordprocessing.LeftMargin`, `Wordprocessing.TableCellLeftMargin`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** divBdr (§2.15.2.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Border` | required | — |
| `color` | `ST_HexColor` | optional | — |
| `themeColor` | `ST_ThemeColor` | optional | — |
| `themeTint` | `ST_UcharHexNumber` | optional | — |
| `themeShade` | `ST_UcharHexNumber` | optional | — |
| `sz` | `ST_EighthPointMeasure` | optional | — |
| `space` | `ST_PointMeasure` | optional | — |
| `shadow` | `ST_OnOff` | optional | — |
| `frame` | `ST_OnOff` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-22"></a>

## 2.15.2.22 — linkedToFile (Maintain Link to Existing File)

Source: [Part 4 §2.15.2.22, printed p. 1320, PDF p. 2109](../../../OpenXmlSpec.pdf#page=2109).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the file referenced by the sourceFileName element (§2.15.2.38) as the basis for the current frame shall not be changed, even when the file defined by the parent frameset is moved - i.e. the link shall remain exactly as specified. [Guidance: Typically, when a document is incorporated into a frameset, a copy of that document is made such that all files encompassing the frameset are stored in a single subdirectory (so they can be moved as a single unit). However, if the link to the current file is absolute and shall not be changed even when the …

**XML:** `w:linkedToFile`.

**SDK candidates:** `Wordprocessing.LinkedToFile`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** frame (§2.15.2.16).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-23"></a>

## 2.15.2.23 — marBottom (Bottom Margin for HTML div)

Source: [Part 4 §2.15.2.23, printed p. 1322, PDF p. 2111](../../../OpenXmlSpec.pdf#page=2111).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the margin which shall be displayed at the bottom of the boundaries of the current HTML div object. If this element is omitted, then this HTML div object shall not have a bottom margin.

**XML:** `w:marBottom`.

**SDK candidates:** `Wordprocessing.BottomMarginDiv`.

**Schema type declarations:** `CT_SignedTwipsMeasure`.

**Referenced schema/base types:** `ST_SignedTwipsMeasure`.

**Parent contexts:** div (§2.15.2.6).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_SignedTwipsMeasure` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-24"></a>

## 2.15.2.24 — marH (Top and Bottom Margin for Frame)

Source: [Part 4 §2.15.2.24, printed p. 1323, PDF p. 2112](../../../OpenXmlSpec.pdf#page=2112).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the top and bottom margin height for a single frame in a frameset document, as follows: This height is expressed in pixels. If this element is omitted, then no top or bottom margin shall be used for this frame.

**XML:** `w:marH`.

**SDK candidates:** `Wordprocessing.MarginHeight`.

**Schema type declarations:** `CT_PixelsMeasure`.

**Referenced schema/base types:** `ST_PixelsMeasure`.

**Parent contexts:** frame (§2.15.2.16).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_PixelsMeasure` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-25"></a>

## 2.15.2.25 — marLeft (Left Margin for HTML div)

Source: [Part 4 §2.15.2.25, printed p. 1325, PDF p. 2114](../../../OpenXmlSpec.pdf#page=2114).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the margin which shall be displayed at the left of the boundaries of the current HTML div object. If this element is omitted, then this HTML div object shall not have a left margin.

**XML:** `w:marLeft`.

**SDK candidates:** `Wordprocessing.LeftMarginDiv`.

**Schema type declarations:** `CT_SignedTwipsMeasure`.

**Referenced schema/base types:** `ST_SignedTwipsMeasure`.

**Parent contexts:** div (§2.15.2.6).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_SignedTwipsMeasure` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-26"></a>

## 2.15.2.26 — marRight (Right Margin for HTML div)

Source: [Part 4 §2.15.2.26, printed p. 1327, PDF p. 2116](../../../OpenXmlSpec.pdf#page=2116).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the margin which shall be displayed at the right of the boundaries of the current HTML div object. If this element is omitted, then this HTML div object shall not have a right margin.

**XML:** `w:marRight`.

**SDK candidates:** `Wordprocessing.RightMarginDiv`.

**Schema type declarations:** `CT_SignedTwipsMeasure`.

**Referenced schema/base types:** `ST_SignedTwipsMeasure`.

**Parent contexts:** div (§2.15.2.6).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_SignedTwipsMeasure` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-27"></a>

## 2.15.2.27 — marTop (Top Margin for HTML div)

Source: [Part 4 §2.15.2.27, printed p. 1328, PDF p. 2117](../../../OpenXmlSpec.pdf#page=2117).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the margin which shall be displayed at the top of the boundaries of the current HTML div object. If this element is omitted, then this HTML div object shall not have a top margin.

**XML:** `w:marTop`.

**SDK candidates:** `Wordprocessing.TopMarginDiv`.

**Schema type declarations:** `CT_SignedTwipsMeasure`.

**Referenced schema/base types:** `ST_SignedTwipsMeasure`.

**Parent contexts:** div (§2.15.2.6).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_SignedTwipsMeasure` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-28"></a>

## 2.15.2.28 — marW (Left and Right Margin for Frame)

Source: [Part 4 §2.15.2.28, printed p. 1330, PDF p. 2119](../../../OpenXmlSpec.pdf#page=2119).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the left and right margin height for a single frame in a frameset document, as follows: This height is expressed in pixels. If this element is omitted, then no left or right margin shall be used for this frame.

**XML:** `w:marW`.

**SDK candidates:** `Wordprocessing.MarginWidth`.

**Schema type declarations:** `CT_PixelsMeasure`.

**Referenced schema/base types:** `ST_PixelsMeasure`.

**Parent contexts:** frame (§2.15.2.16).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_PixelsMeasure` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-29"></a>

## 2.15.2.29 — name (Frame Name)

Source: [Part 4 §2.15.2.29, printed p. 1331, PDF p. 2120](../../../OpenXmlSpec.pdf#page=2120).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the name of a single frame within a frameset document. This property is analogous to the name attribute on the frame element in HTML.

**XML:** `w:name`.

**SDK candidates:** `Wordprocessing.AbstractNumDefinitionName`, `Wordprocessing.DocPartName`, `Wordprocessing.FormFieldName`, `Wordprocessing.FrameName`, `Wordprocessing.Name`, `Wordprocessing.StyleName`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** frame (§2.15.2.16).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-30"></a>

## 2.15.2.30 — noBorder (Do Not Display Frameset Splitters)

Source: [Part 4 §2.15.2.30, printed p. 1333, PDF p. 2122](../../../OpenXmlSpec.pdf#page=2122).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether the splitters shall be displayed for the contents of the frameset in this WordprocessingML document. This element shall only be honored on the root frameset for this document, and may be ignored for all nested framesets in this document. If this element is present, then no splitters shall be displayed, and all other frameset splitter properties may be ignored. If this element is omitted, then the splitters in this document shall be displayed as defined by the w and color elements.

**XML:** `w:noBorder`.

**SDK candidates:** `Wordprocessing.NoBorder`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** framesetSplitbar (§2.15.2.20).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-31"></a>

## 2.15.2.31 — noResizeAllowed (Frame Cannot Be Resized)

Source: [Part 4 §2.15.2.31, printed p. 1336, PDF p. 2125](../../../OpenXmlSpec.pdf#page=2125).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether or not the size of the current frame shall be modifiable (i.e. whether the frame can be resized) when the contents of this document are saved as HTML and displayed in a web browser. When this element is set, the size of the frame shall be set to its current values. This property is analogous to the noresize attribute on the frame element in HTML. If this element is omitted, the size of the frame shall be modifiable (the frame may be resized when it is displayed).

**XML:** `w:noResizeAllowed`.

**SDK candidates:** `Wordprocessing.NoResizeAllowed`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** frame (§2.15.2.16).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-32"></a>

## 2.15.2.32 — optimizeForBrowser (Disable Features Not Supported by Target Web Browser)

Source: [Part 4 §2.15.2.32, printed p. 1337, PDF p. 2126](../../../OpenXmlSpec.pdf#page=2126).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether applications should attempt to detect the target web browser for any web page produced from this document, and subsequently disable all user interface and output which is not supported by that target web browser. The target web browser can be determined by the state of the following elements:  allowPNG  doNotRelyOnCSS  relyOnVML  doNotSaveWebPagesAsSingleFile The following table determines how this determination is made: Settings Target Browser Settings Target Browser allowPNG is off doNotRelyOnCSS is on relyOnVML is off doNotSaveWebPagesAsSingleFile is on Microsoft Internet Explorer 3.0 or later Netscape Navigator 3.0 or later allowPNG is …

**XML:** `w:optimizeForBrowser`.

**SDK candidates:** `Wordprocessing.OptimizeForBrowser`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** webSettings (§2.15.2.44).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-33"></a>

## 2.15.2.33 — pixelsPerInch (Pixels per Inch for Graphics/Images)

Source: [Part 4 §2.15.2.33, printed p. 1339, PDF p. 2128](../../../OpenXmlSpec.pdf#page=2128).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the number of pixels per inch (or density) that will be used for the display of pictures or table cells when a WordprocessingML document is saved as a web page. The size that is specified by this element affects the size of the pictures or table cells relative to the size of text in the document. The pixels per inch (ppi) measurement is relative to the screen resolution, and the resulting physical dimensions of the resulting image or cell in pixels (which are used in web pages, but not for printed documents) are the result of the …

**XML:** `w:pixelsPerInch`.

**SDK candidates:** `Wordprocessing.PixelsPerInch`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** webSettings (§2.15.2.44).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-34"></a>

## 2.15.2.34 — relyOnVML (Utilize VML When Saving as Web Page)

Source: [Part 4 §2.15.2.34, printed p. 1340, PDF p. 2129](../../../OpenXmlSpec.pdf#page=2129).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether applications may utilize the Vector Markup Language format when saving the content of this WordprocessingML document as a web page, when graphical elements which can leverage this format are present in the document. If this element is omitted, then a graphic image format should be used either in place of or in concert with the Vector Markup Language output in order to specify the formatting and positioning for objects which are part of the resulting web page.

**XML:** `w:relyOnVML`.

**SDK candidates:** `Wordprocessing.RelyOnVML`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** webSettings (§2.15.2.44).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-35"></a>

## 2.15.2.35 — right (Right Border for HTML div)

Source: [Part 4 §2.15.2.35, printed p. 1341, PDF p. 2130](../../../OpenXmlSpec.pdf#page=2130).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which shall be displayed at the right of the boundaries of the current HTML div object. If this element is omitted, then this HTML div object shall not have a right border.

**XML:** `w:right`.

**SDK candidates:** `Wordprocessing.RightBorder`, `Wordprocessing.RightMargin`, `Wordprocessing.TableCellRightMargin`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** divBdr (§2.15.2.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Border` | required | — |
| `color` | `ST_HexColor` | optional | — |
| `themeColor` | `ST_ThemeColor` | optional | — |
| `themeTint` | `ST_UcharHexNumber` | optional | — |
| `themeShade` | `ST_UcharHexNumber` | optional | — |
| `sz` | `ST_EighthPointMeasure` | optional | — |
| `space` | `ST_PointMeasure` | optional | — |
| `shadow` | `ST_OnOff` | optional | — |
| `frame` | `ST_OnOff` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-36"></a>

## 2.15.2.36 — saveSmartTagsAsXml (Save Smart Tag Data in XML Property Bag)

Source: [Part 4 §2.15.2.36, printed p. 1348, PDF p. 2137](../../../OpenXmlSpec.pdf#page=2137).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the information pertaining to all smart tags () in the current document shall be saved into a separate XML-based property bag at the head of the web page when this WordprocessingML document is saved as a web page. [Rationale: This setting is typically used when saving documents known to contain smart tags as web pages, in order to allow the smart tag data within the web page to be processed as a separate XML document by a separate parser, even though the actual HTML content of the resulting web page cannot be parsed by an XML- …

**XML:** `w:saveSmartTagsAsXml`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** webSettings (§2.15.2.44).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-37"></a>

## 2.15.2.37 — scrollbar (Scrollbar Display Option)

Source: [Part 4 §2.15.2.37, printed p. 1350, PDF p. 2139](../../../OpenXmlSpec.pdf#page=2139).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies when a scrollbar shall be visible for the contents of the current frame. When this element is set, the val attribute determines exactly when the scrollbar shall be visible. This property is analogous to the scrolling attribute on the frame element in HTML. If this element is omitted, the scrollbar shall only be displayed when the contents of the frame exceed the visible space for the frame (i.e. when the scrollbar is needed to display all of the content).

**XML:** `w:scrollbar`.

**SDK candidates:** `Wordprocessing.ScrollbarVisibility`.

**Schema type declarations:** `CT_FrameScrollbar`.

**Referenced schema/base types:** `ST_FrameScrollbar`.

**Parent contexts:** frame (§2.15.2.16).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_FrameScrollbar` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-38"></a>

## 2.15.2.38 — sourceFileName (Source File for Frame)

Source: [Part 4 §2.15.2.38, printed p. 1351, PDF p. 2140](../../../OpenXmlSpec.pdf#page=2140).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the ID for the relationship which specifies the source file for a single frame within a frameset document. The relationship referenced by this element's id attribute shall exist in the relationship part item for the Web Settings part,or this document shall be considered non-conformant. Also, the type of the relationship referenced by this element's id attribute shall be http://schemas.openxmlformats.org/officeDocument/2006/relationships/frame, or this document shall be considered non-conformant. If this element is omitted, then no source file is present for the current frame, and one may be created dynamically as needed to display content within the frame.

**XML:** `w:sourceFileName`.

**SDK candidates:** `Wordprocessing.SourceFileReference`.

**Schema type declarations:** `CT_Rel`.

**Parent contexts:** frame (§2.15.2.16).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `r:id` | `reference/inline` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-39"></a>

## 2.15.2.39 — sz (Frame Size)

Source: [Part 4 §2.15.2.39, printed p. 1353, PDF p. 2142](../../../OpenXmlSpec.pdf#page=2142).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the size for a single frame within a frameset. This size shall be interpreted based on the contents of the frameLayout element (§2.15.2.17) for the parent frameset, as follows:  If the val attribute on that element is cols, then this element specifies the width of the frame  If the val attribute on that element is rows, then this element specifies the height of the frame Once the axis of this measurement has been established using the criteria above, the actual value of the measurement shall be determined by the following:  If the val attribute …

**XML:** `w:sz`.

**SDK candidates:** `Wordprocessing.FontSize`, `Wordprocessing.FrameSize`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** frame (§2.15.2.16).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-40"></a>

## 2.15.2.40 — sz (Nested Frameset Size)

Source: [Part 4 §2.15.2.40, printed p. 1355, PDF p. 2144](../../../OpenXmlSpec.pdf#page=2144).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the size for a frameset that has been nested within another frameset. If this size appears on a root frameset, then it may be ignored and the main frameset shall encompass the entire window. This size shall be interpreted based on the contents of the frameLayout element (§2.15.2.17) for the parent frameset (not the current nested frameset), as follows:  If the val attribute on that element is cols, then this element specifies the width of the frameset  If the val attribute on that element is rows, then this element specifies the height of the frameset …

**XML:** `w:sz`.

**SDK candidates:** `Wordprocessing.FontSize`, `Wordprocessing.FrameSize`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** frameset (§2.15.2.18); frameset (§2.15.2.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-41"></a>

## 2.15.2.41 — targetScreenSz (Target Screen Size for Web Page)

Source: [Part 4 §2.15.2.41, printed p. 1357, PDF p. 2146](../../../OpenXmlSpec.pdf#page=2146).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the ideal minimum target screen size (width by height, specified in pixels) on which web pages generated when saving this document will be displayed. This setting may be used to optimize the output of web pages produced from this document. If this element is omitted, then the target screen size for web pages produced from this document shall be assumed to be 800x600.

**XML:** `w:targetScreenSz`.

**SDK candidates:** `Wordprocessing.TargetScreenSize`.

**Schema type declarations:** `CT_TargetScreenSz`.

**Referenced schema/base types:** `ST_TargetScreenSz`.

**Parent contexts:** webSettings (§2.15.2.44).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TargetScreenSz` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-42"></a>

## 2.15.2.42 — top (Top Border for HTML div)

Source: [Part 4 §2.15.2.42, printed p. 1358, PDF p. 2147](../../../OpenXmlSpec.pdf#page=2147).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the border which shall be displayed at the top of the boundaries of the current HTML div object. If this element is omitted, then this HTML div object shall not have a top border.

**XML:** `w:top`.

**SDK candidates:** `Wordprocessing.TopBorder`, `Wordprocessing.TopMargin`.

**Schema type declarations:** `CT_Border`.

**Referenced schema/base types:** `ST_Border`, `ST_EighthPointMeasure`, `ST_HexColor`, `ST_OnOff`, `ST_PointMeasure`, `ST_ThemeColor`, `ST_UcharHexNumber`.

**Parent contexts:** divBdr (§2.15.2.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Border` | required | — |
| `color` | `ST_HexColor` | optional | — |
| `themeColor` | `ST_ThemeColor` | optional | — |
| `themeTint` | `ST_UcharHexNumber` | optional | — |
| `themeShade` | `ST_UcharHexNumber` | optional | — |
| `sz` | `ST_EighthPointMeasure` | optional | — |
| `space` | `ST_PointMeasure` | optional | — |
| `shadow` | `ST_OnOff` | optional | — |
| `frame` | `ST_OnOff` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-43"></a>

## 2.15.2.43 — w (Frameset Splitter Width)

Source: [Part 4 §2.15.2.43, printed p. 1365, PDF p. 2154](../../../OpenXmlSpec.pdf#page=2154).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the width of the splitters within the frameset in this WordprocessingML document. This element shall only be honored on the root frameset for this document, and may be ignored for all nested framesets in this document. If this element is omitted, then the default width of the splitters in this document shall be 4.5 points (90 twentieths of a point) wide. If the noBorder element (§2.15.2.30) is also specified, then this element shall be ignored and no splitters shall be displayed.

**XML:** `w:w`.

**SDK candidates:** `Wordprocessing.CharacterScale`, `Wordprocessing.Width`.

**Schema type declarations:** `CT_TwipsMeasure`.

**Referenced schema/base types:** `ST_TwipsMeasure`.

**Parent contexts:** framesetSplitbar (§2.15.2.20).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TwipsMeasure` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-15-2-44"></a>

## 2.15.2.44 — webSettings (Web Page Settings)

Source: [Part 4 §2.15.2.44, printed p. 1366, PDF p. 2155](../../../OpenXmlSpec.pdf#page=2155).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of web page settings that have been specified for a single WordprocessingML document. This element is the root element for the Web Settings part within a WordprocessingML document.

**XML:** `w:webSettings`.

**SDK candidates:** `Wordprocessing.WebSettings`.

**Schema type declarations:** `CT_WebSettings`.

**Referenced schema/base types:** `CT_DecimalNumber`, `CT_Divs`, `CT_Frameset`, `CT_OnOff`, `CT_String`, `CT_TargetScreenSz`.

**Parent contexts:** Root element of WordprocessingML Web Settings part.

**Child element references:** `allowPNG` (§2.15.2.1); `divs` (§2.15.2.8); `doNotOrganizeInFolder` (§2.15.2.10); `doNotRelyOnCSS` (§2.15.2.11); `doNotSaveAsSingleFile` (§2.15.2.12); `doNotUseLongFileNames` (§2.15.2.13); `encoding` (§2.15.2.14); `frameset` (§2.15.2.18); `optimizeForBrowser` (§2.15.2.32); `pixelsPerInch` (§2.15.2.33); `relyOnVML` (§2.15.2.34); `saveSmartTagsAsXml` (§2.15.2.36); `targetScreenSz` (§2.15.2.41).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
