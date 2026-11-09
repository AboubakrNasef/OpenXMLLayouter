# 2.7.3 — General Style Properties

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.7.3. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Resolve relationships and inherited definitions before layout. Preserve IDs and references; detect cycles and missing targets. These definitions normally affect formatting or generated content rather than becoming independent visible blocks.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.7.3](#s-2-7-3) | General Style Properties | topic |
| [2.7.3.1](#s-2-7-3-1) | aliases (Alternate Style Names) | element |
| [2.7.3.2](#s-2-7-3-2) | autoRedefine (Automatically Merge User Formatting Into Style Definition) | element |
| [2.7.3.3](#s-2-7-3-3) | basedOn (Parent Style ID) | element |
| [2.7.3.4](#s-2-7-3-4) | hidden (Hide Style From User Interface) | element |
| [2.7.3.5](#s-2-7-3-5) | latentStyles (Latent Style Information) | element |
| [2.7.3.6](#s-2-7-3-6) | link (Linked Style Reference) | element |
| [2.7.3.7](#s-2-7-3-7) | locked (Style Cannot Be Applied) | element |
| [2.7.3.8](#s-2-7-3-8) | lsdException (Latent Style Exception) | element |
| [2.7.3.9](#s-2-7-3-9) | name (Primary Style Name) | element |
| [2.7.3.10](#s-2-7-3-10) | next (Style For Next Paragraph) | element |
| [2.7.3.11](#s-2-7-3-11) | personal (E-Mail Message Text Style) | element |
| [2.7.3.12](#s-2-7-3-12) | personalCompose (E-Mail Message Composition Style) | element |
| [2.7.3.13](#s-2-7-3-13) | personalReply (E-Mail Message Reply Style) | element |
| [2.7.3.14](#s-2-7-3-14) | qFormat (Primary Style) | element |
| [2.7.3.15](#s-2-7-3-15) | rsid (Revision Identifier for Style Definition) | element |
| [2.7.3.16](#s-2-7-3-16) | semiHidden (Hide Style From Main User Interface) | element |
| [2.7.3.17](#s-2-7-3-17) | style (Style Definition) | element |
| [2.7.3.18](#s-2-7-3-18) | styles (Style Definitions) | element |
| [2.7.3.19](#s-2-7-3-19) | uiPriority (Optional User Interface Sorting Order) | element |
| [2.7.3.20](#s-2-7-3-20) | unhideWhenUsed (Remove Semi-Hidden Property When Style Is Used) | element |

<a id="s-2-7-3"></a>

## 2.7.3 — General Style Properties

Source: [Part 4 §2.7.3, printed p. 662, PDF p. 1451](../../../OpenXmlSpec.pdf#page=1451).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

General style properties refer to the set of properties which can be used regardless of the type of style.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-3-1"></a>

## 2.7.3.1 — aliases (Alternate Style Names)

Source: [Part 4 §2.7.3.1, printed p. 662, PDF p. 1451](../../../OpenXmlSpec.pdf#page=1451).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the set of alternative names for the parent style definition. These names may be used in an application's user interface as desired. The alternate names shall be stored in this element's val attribute, and each name shall be separated by one or more consecutive comma characters (Unicode character value 002C). All commas present shall be interpreted as separator character and never as part of an alternate style name. If present, the alternate style names shall be used in the user interface in place of the built-in name specified in the name element (§2.7.3.9) when the appropriate value …

**XML:** `w:aliases`.

**SDK candidates:** `Wordprocessing.Aliases`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** style (§2.7.3.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-3-2"></a>

## 2.7.3.2 — autoRedefine (Automatically Merge User Formatting Into Style Definition)

Source: [Part 4 §2.7.3.2, printed p. 664, PDF p. 1453](../../../OpenXmlSpec.pdf#page=1453).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether an application shall automatically modify this style when the contents of an entire paragraph in the document with this style applied are modified, ensuring that although only a single instance of text with this style was modified, that change is stored on the style and therefore propagated to all locations where the style is in use. If this element is omitted, then formatting shall not automatically be merged back into the style definition.

**XML:** `w:autoRedefine`.

**SDK candidates:** `Wordprocessing.AutoRedefine`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** style (§2.7.3.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-3-3"></a>

## 2.7.3.3 — basedOn (Parent Style ID)

Source: [Part 4 §2.7.3.3, printed p. 666, PDF p. 1455](../../../OpenXmlSpec.pdf#page=1455).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the style ID of the parent style from which this style inherits in the style inheritance. The style inheritance refers to a set of styles which inherit from one another to produce the resulting set of properties for a single style. The val attribute of this element specifies the styleId attribute for the parent style in the style inheritance. If this element is omitted, then this style shall not be based on any other style in the current document (i.e. this element is the root of the style inheritance for a style). If no style in the …

**XML:** `w:basedOn`.

**SDK candidates:** `Wordprocessing.BasedOn`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** style (§2.7.3.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-3-4"></a>

## 2.7.3.4 — hidden (Hide Style From User Interface)

Source: [Part 4 §2.7.3.4, printed p. 668, PDF p. 1457](../../../OpenXmlSpec.pdf#page=1457).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether this style shall be hidden from any and all user interfaces when this document is loaded by an application. If this element is set, then this style may be used to format content (i.e. any content which references this style shall have its properties as normal), but the style shall be hidden from all user interface associated with that application.

**XML:** `w:hidden`.

**SDK candidates:** `Wordprocessing.Hidden`, `Wordprocessing.StyleHidden`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** style (§2.7.3.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-3-5"></a>

## 2.7.3.5 — latentStyles (Latent Style Information)

Source: [Part 4 §2.7.3.5, printed p. 670, PDF p. 1459](../../../OpenXmlSpec.pdf#page=1459).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the properties which shall be applied to a set of latent styles for this document. Latent styles refer to any set of style definitions known to an application which have not been included in the current document.

**XML:** `w:latentStyles`.

**SDK candidates:** `Wordprocessing.LatentStyles`.

**Schema type declarations:** `CT_LatentStyles`.

**Referenced schema/base types:** `CT_LsdException`, `ST_DecimalNumber`, `ST_OnOff`.

**Parent contexts:** styles (§2.7.3.18).

**Child element references:** `lsdException` (§2.7.3.8).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `defLockedState` | `ST_OnOff` | not stated | — |
| `defUIPriority` | `ST_DecimalNumber` | not stated | — |
| `defSemiHidden` | `ST_OnOff` | not stated | — |
| `defUnhideWhenUsed` | `ST_OnOff` | not stated | — |
| `defQFormat` | `ST_OnOff` | not stated | — |
| `count` | `ST_DecimalNumber` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-3-6"></a>

## 2.7.3.6 — link (Linked Style Reference)

Source: [Part 4 §2.7.3.6, printed p. 674, PDF p. 1463](../../../OpenXmlSpec.pdf#page=1463).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the pairing of styles which comprise a linked style. A linked style is a grouping of a paragraph style and character style which is used in a user interface to allow the same set of formatting properties to be applied:  To the contents of one or more entire paragraphs (i.e. as a paragraph style)  To the contents of one or more runs within a paragraph (i.e. as a character style) Each style continues to exist independently in the file format as there is both a paragraph and character style present within the styles element (§2.7.3.18), …

**XML:** `w:link`.

**SDK candidates:** `Wordprocessing.LinkedStyle`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** style (§2.7.3.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-3-7"></a>

## 2.7.3.7 — locked (Style Cannot Be Applied)

Source: [Part 4 §2.7.3.7, printed p. 675, PDF p. 1464](../../../OpenXmlSpec.pdf#page=1464).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether an application shall prevent the use of this style when this document is loaded and/or modified. If this element is set, then this style may be used to format existing content (i.e. any content which references this style shall have its properties as normal), but new instances of the style shall be prevented from being applied via all mechanisms associated with that application. If this element is omitted, then the use of the style shall not be prevented by an application processing this document.

**XML:** `w:locked`.

**SDK candidates:** `Wordprocessing.Locked`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** style (§2.7.3.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-3-8"></a>

## 2.7.3.8 — lsdException (Latent Style Exception)

Source: [Part 4 §2.7.3.8, printed p. 676, PDF p. 1465](../../../OpenXmlSpec.pdf#page=1465).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the properties which shall be applied a single latent style for this document. Latent styles refer to any set of known style definitions which have not been included in the current document.

**XML:** `w:lsdException`.

**SDK candidates:** `Wordprocessing.LatentStyleExceptionInfo`.

**Schema type declarations:** `CT_LsdException`.

**Referenced schema/base types:** `ST_DecimalNumber`, `ST_OnOff`, `ST_String`.

**Parent contexts:** latentStyles (§2.7.3.5).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `name` | `ST_String` | required | — |
| `locked` | `ST_OnOff` | not stated | — |
| `uiPriority` | `ST_DecimalNumber` | not stated | — |
| `semiHidden` | `ST_OnOff` | not stated | — |
| `unhideWhenUsed` | `ST_OnOff` | not stated | — |
| `qFormat` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-3-9"></a>

## 2.7.3.9 — name (Primary Style Name)

Source: [Part 4 §2.7.3.9, printed p. 680, PDF p. 1469](../../../OpenXmlSpec.pdf#page=1469).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the primary name for the current style in the document. This name may be used in an application's user interface as desired. The actual primary name for this style is stored in its val attribute. If present, the alternate style names (§2.7.3.1) shall be used in the user interface in place of the built-in name specified when the appropriate value is set in the stylePaneFormatFilter element (§2.15.1.86). If this element is omitted, then the style shall not have a primary style name.

**XML:** `w:name`.

**SDK candidates:** `Wordprocessing.AbstractNumDefinitionName`, `Wordprocessing.DocPartName`, `Wordprocessing.FormFieldName`, `Wordprocessing.FrameName`, `Wordprocessing.Name`, `Wordprocessing.StyleName`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** style (§2.7.3.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-3-10"></a>

## 2.7.3.10 — next (Style For Next Paragraph)

Source: [Part 4 §2.7.3.10, printed p. 681, PDF p. 1470](../../../OpenXmlSpec.pdf#page=1470).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the style which shall automatically be applied to a new paragraph created following a paragraph with the parent paragraph style applied.

**XML:** `w:next`.

**SDK candidates:** `Wordprocessing.NextParagraphStyle`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** style (§2.7.3.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-3-11"></a>

## 2.7.3.11 — personal (E-Mail Message Text Style)

Source: [Part 4 §2.7.3.11, printed p. 682, PDF p. 1471](../../../OpenXmlSpec.pdf#page=1471).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent style, when in use in the context of an e-mail message, was used by default to format all message text from one or more users.

**XML:** `w:personal`.

**SDK candidates:** `Wordprocessing.Personal`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** style (§2.7.3.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-3-12"></a>

## 2.7.3.12 — personalCompose (E-Mail Message Composition Style)

Source: [Part 4 §2.7.3.12, printed p. 684, PDF p. 1473](../../../OpenXmlSpec.pdf#page=1473).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent style, when in use in the context of an e-mail message, may be used by default to format new message text within the e-mail message.

**XML:** `w:personalCompose`.

**SDK candidates:** `Wordprocessing.PersonalCompose`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** style (§2.7.3.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-3-13"></a>

## 2.7.3.13 — personalReply (E-Mail Message Reply Style)

Source: [Part 4 §2.7.3.13, printed p. 685, PDF p. 1474](../../../OpenXmlSpec.pdf#page=1474).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent style, when in use in the context of an e-mail message, may be used by default to format existing message text within the e-mail message when a new reply is generated.

**XML:** `w:personalReply`.

**SDK candidates:** `Wordprocessing.PersonalReply`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** style (§2.7.3.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-3-14"></a>

## 2.7.3.14 — qFormat (Primary Style)

Source: [Part 4 §2.7.3.14, printed p. 686, PDF p. 1475](../../../OpenXmlSpec.pdf#page=1475).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether this style shall be treated as a primary style when this document is loaded by an application. If this element is set, then this style has been designated as being particularly important for the current document, and this information may be used by an application in any means desired.

**XML:** `w:qFormat`.

**SDK candidates:** `Wordprocessing.PrimaryStyle`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** style (§2.7.3.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-3-15"></a>

## 2.7.3.15 — rsid (Revision Identifier for Style Definition)

Source: [Part 4 §2.7.3.15, printed p. 687, PDF p. 1476](../../../OpenXmlSpec.pdf#page=1476).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a unique four digit number which shall be used to determine the editing session in which this style definition was last modified. This value shall follow this following constraint: All document elements which specify the same rsid* values must correspond to changes made during the same editing session. An editing session is defined as the period of editing which takes place between any two subsequent save actions.

**XML:** `w:rsid`.

**SDK candidates:** `Wordprocessing.Rsid`.

**Schema type declarations:** `CT_LongHexNumber`.

**Referenced schema/base types:** `ST_LongHexNumber`.

**Parent contexts:** style (§2.7.3.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_LongHexNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-3-16"></a>

## 2.7.3.16 — semiHidden (Hide Style From Main User Interface)

Source: [Part 4 §2.7.3.16, printed p. 688, PDF p. 1477](../../../OpenXmlSpec.pdf#page=1477).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether this style shall be hidden from the main user interface when this document is loaded by an application. If this element is set, then this style may be used to format content (i.e. any content which references this style shall have its properties as normal), but the style shall be hidden from the main user interface associated with that application.

**XML:** `w:semiHidden`.

**SDK candidates:** `Wordprocessing.SemiHidden`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** style (§2.7.3.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-3-17"></a>

## 2.7.3.17 — style (Style Definition)

Source: [Part 4 §2.7.3.17, printed p. 689, PDF p. 1478](../../../OpenXmlSpec.pdf#page=1478).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the definition of a single style within a WordprocessingML document. A style is a predefined set of table, numbering, paragraph, and/or character properties which can be applied to regions within a document. The style definition for any style definition can be divided into three segments:  General style properties  Style type  Type-specific properties General style properties refers to the set of properties which can be used regardless of the type of style; for example, the style name, additional aliases for the style, a style ID (used by the document content to refer to the style), …

**XML:** `w:style`.

**SDK candidates:** `Wordprocessing.Style`, `Wordprocessing.StyleId`.

**Schema type declarations:** `CT_Style`.

**Referenced schema/base types:** `CT_DecimalNumber`, `CT_LongHexNumber`, `CT_OnOff`, `CT_PPr`, `CT_RPr`, `CT_String`, `CT_TblPrBase`, `CT_TblStylePr`, `CT_TcPr`, `CT_TrPr`, `ST_OnOff`, `ST_String`, `ST_StyleType`.

**Parent contexts:** styles (§2.7.3.18).

**Child element references:** `aliases` (§2.7.3.1); `autoRedefine` (§2.7.3.2); `basedOn` (§2.7.3.3); `hidden` (§2.7.3.4); `link` (§2.7.3.6); `locked` (§2.7.3.7); `name` (§2.7.3.9); `next` (§2.7.3.10); `personal` (§2.7.3.11); `personalCompose` (§2.7.3.12); `personalReply` (§2.7.3.13); `pPr` (§2.7.7.2); `qFormat` (§2.7.3.14); `rPr` (§2.7.8.1); `rsid` (§2.7.3.15); `semiHidden` (§2.7.3.16); `tblPr` (§2.7.5.4); `tblStylePr` (§2.7.5.6); `tcPr` (§2.7.5.8); `trPr` (§2.7.5.11); `uiPriority` (§2.7.3.19); `unhideWhenUsed` (§2.7.3.20).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `type` | `ST_StyleType` | optional | — |
| `styleId` | `ST_String` | optional | — |
| `default` | `ST_OnOff` | optional | — |
| `customStyle` | `ST_OnOff` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-3-18"></a>

## 2.7.3.18 — styles (Style Definitions)

Source: [Part 4 §2.7.3.18, printed p. 696, PDF p. 1485](../../../OpenXmlSpec.pdf#page=1485).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies all of the style information stored in the WordprocessingML document: style definitions as well as latent style information.

**XML:** `w:styles`.

**Schema type declarations:** `CT_Styles`.

**Referenced schema/base types:** `CT_DocDefaults`, `CT_LatentStyles`, `CT_Style`.

**Parent contexts:** Root element of WordprocessingML Style Definitions part.

**Child element references:** `docDefaults` (§2.7.4.1); `latentStyles` (§2.7.3.5); `style` (§2.7.3.17).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-3-19"></a>

## 2.7.3.19 — uiPriority (Optional User Interface Sorting Order)

Source: [Part 4 §2.7.3.19, printed p. 697, PDF p. 1486](../../../OpenXmlSpec.pdf#page=1486).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a number which may be used to sort the set of style definitions in a user interface when this document is loaded by an application and the recommended setting is specified in the stylePaneSortMethod element (§2.15.1.87). If this element is set, then this priority shall be used to sort all available styles in ascending value order. If this element is omitted, then the style shall not have an associated priority value and shall be sorted to the end of the list of style definitions (more or less equivalent to a priority value of infinity) when the recommended …

**XML:** `w:uiPriority`.

**SDK candidates:** `Wordprocessing.UIPriority`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** style (§2.7.3.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-7-3-20"></a>

## 2.7.3.20 — unhideWhenUsed (Remove Semi-Hidden Property When Style Is Used)

Source: [Part 4 §2.7.3.20, printed p. 698, PDF p. 1487](../../../OpenXmlSpec.pdf#page=1487).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether the semiHidden property (§2.7.3.16) shall be removed when this style is used by the content of the document. If this element is set, then an application shall ensure that even if the semiHidden element is specified on a style, that this property is removed when the document is resaved if the style is referenced by any content in the document. If this element is omitted, then the style shall not automatically lose the semi-hidden property when it is used in the document contents.

**XML:** `w:unhideWhenUsed`.

**SDK candidates:** `Wordprocessing.UnhideWhenUsed`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** style (§2.7.3.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
