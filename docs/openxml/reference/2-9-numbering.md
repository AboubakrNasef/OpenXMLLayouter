# 2.9 — Numbering

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.9. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Resolve relationships and inherited definitions before layout. Preserve IDs and references; detect cycles and missing targets. These definitions normally affect formatting or generated content rather than becoming independent visible blocks.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.9](#s-2-9) | Numbering | topic |
| [2.9.1](#s-2-9-1) | abstractNum (Abstract Numbering Definition) | element |
| [2.9.2](#s-2-9-2) | abstractNumId (Abstract Numbering Definition Reference) | element |
| [2.9.3](#s-2-9-3) | ilvl (Numbering Level Reference) | element |
| [2.9.4](#s-2-9-4) | isLgl (Display All Levels Using Arabic Numerals) | element |
| [2.9.5](#s-2-9-5) | legacy (Legacy Numbering Level Properties) | element |
| [2.9.6](#s-2-9-6) | lvl (Numbering Level Override Definition) | element |
| [2.9.7](#s-2-9-7) | lvl (Numbering Level Definition) | element |
| [2.9.8](#s-2-9-8) | lvlJc (Justification) | element |
| [2.9.9](#s-2-9-9) | lvlOverride (Numbering Level Definition Override) | element |
| [2.9.10](#s-2-9-10) | lvlPicBulletId (Picture Numbering Symbol Definition Reference) | element |
| [2.9.11](#s-2-9-11) | lvlRestart (Restart Numbering Level Symbol) | element |
| [2.9.12](#s-2-9-12) | lvlText (Numbering Level Text) | element |
| [2.9.13](#s-2-9-13) | multiLevelType (Abstract Numbering Definition Type) | element |
| [2.9.14](#s-2-9-14) | name (Abstract Numbering Definition Name) | element |
| [2.9.15](#s-2-9-15) | nsid (Abstract Numbering Definition Identifier) | element |
| [2.9.16](#s-2-9-16) | num (Numbering Definition Instance) | element |
| [2.9.17](#s-2-9-17) | numbering (Numbering Definitions) | element |
| [2.9.18](#s-2-9-18) | numFmt (Numbering Format) | element |
| [2.9.19](#s-2-9-19) | numId (Numbering Definition Instance Reference) | element |
| [2.9.20](#s-2-9-20) | numIdMacAtCleanup (Last Reviewed Abstract Numbering Definition) | element |
| [2.9.21](#s-2-9-21) | numPicBullet (Picture Numbering Symbol Definition) | element |
| [2.9.22](#s-2-9-22) | numStyleLink (Numbering Style Reference) | element |
| [2.9.23](#s-2-9-23) | pict (Picture Numbering Symbol Properties) | element |
| [2.9.24](#s-2-9-24) | pPr (Numbering Level Associated Paragraph Properties) | element |
| [2.9.25](#s-2-9-25) | pStyle (Paragraph Style's Associated Numbering Level) | element |
| [2.9.26](#s-2-9-26) | rPr (Numbering Symbol Run Properties) | element |
| [2.9.27](#s-2-9-27) | start (Starting Value) | element |
| [2.9.28](#s-2-9-28) | startOverride (Numbering Level Starting Value Override) | element |
| [2.9.29](#s-2-9-29) | styleLink (Numbering Style Definition) | element |
| [2.9.30](#s-2-9-30) | suff (Content Between Numbering Symbol and Paragraph Text) | element |
| [2.9.31](#s-2-9-31) | tmpl (Numbering Template Code) | element |

<a id="s-2-9"></a>

## 2.9 — Numbering

Source: [Part 4 §2.9, printed p. 763, PDF p. 1552](../../../OpenXmlSpec.pdf#page=1552).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Numbering refers to symbols - Arabic numerals, Roman numerals, symbol characters ("bullets"), text strings, etc. - in WordprocessingML that are used to label individual paragraphs of text.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-1"></a>

## 2.9.1 — abstractNum (Abstract Numbering Definition)

Source: [Part 4 §2.9.1, printed p. 765, PDF p. 1554](../../../OpenXmlSpec.pdf#page=1554).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a set of properties which shall dictate the appearance and behavior of a set of numbered paragraphs in a WordprocessingML document. These properties are collectively called an abstract numbering definition, and are the basis for all numbering information in a WordprocessingML document. Although an abstract numbering definition contains a complete set of numbering, it shall not be directly referenced by content (hence the use of abstract). Instead, these properties shall be inherited by a numbering definition instance using the num element (§2.9.16), which can then itself be referenced by content.

**XML:** `w:abstractNum`.

**SDK candidates:** `Wordprocessing.AbstractNum`.

**Schema type declarations:** `CT_AbstractNum`.

**Referenced schema/base types:** `CT_LongHexNumber`, `CT_Lvl`, `CT_MultiLevelType`, `CT_String`, `ST_DecimalNumber`.

**Parent contexts:** numbering (§2.9.17).

**Child element references:** `lvl` (§2.9.7); `multiLevelType` (§2.9.13); `name` (§2.9.14); `nsid` (§2.9.15); `numStyleLink` (§2.9.22); `styleLink` (§2.9.29); `tmpl` (§2.9.31).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `abstractNumId` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-2"></a>

## 2.9.2 — abstractNumId (Abstract Numbering Definition Reference)

Source: [Part 4 §2.9.2, printed p. 767, PDF p. 1556](../../../OpenXmlSpec.pdf#page=1556).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the abstract numbering definition information whose properties shall be inherited by the parent numbering definition instance.

**XML:** `w:abstractNumId`.

**SDK candidates:** `Wordprocessing.AbstractNumId`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** num (§2.9.16).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-3"></a>

## 2.9.3 — ilvl (Numbering Level Reference)

Source: [Part 4 §2.9.3, printed p. 768, PDF p. 1557](../../../OpenXmlSpec.pdf#page=1557).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the numbering level of the numbering definition instance which shall be applied to the parent paragraph. This numbering level is specified on either the abstract numbering definition's lvl element (§2.9.7), and may be overridden by a numbering definition instance level override's lvl element (§2.9.6).

**XML:** `w:ilvl`.

**SDK candidates:** `Wordprocessing.NumberingLevelReference`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** numPr (§2.3.1.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-4"></a>

## 2.9.4 — isLgl (Display All Levels Using Arabic Numerals)

Source: [Part 4 §2.9.4, printed p. 770, PDF p. 1559](../../../OpenXmlSpec.pdf#page=1559).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether or not all previous levels displayed for a given numbering level's text shall be displayed using the decimal number format, regardless of the actual number format of that level in the list.

**XML:** `w:isLgl`.

**SDK candidates:** `Wordprocessing.IsLegalNumberingStyle`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** lvl (§2.9.6); lvl (§2.9.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-5"></a>

## 2.9.5 — legacy (Legacy Numbering Level Properties)

Source: [Part 4 §2.9.5, printed p. 772, PDF p. 1561](../../../OpenXmlSpec.pdf#page=1561).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that a given numbering level is from an earlier word processing application which did not support the full richness of the numbering properties supported by WordprocessingML. These properties shall be used to render any numbered paragraph which references this numbering level if the legacy attribute is set.

**XML:** `w:legacy`.

**SDK candidates:** `Wordprocessing.LegacyNumbering`.

**Schema type declarations:** `CT_LvlLegacy`.

**Referenced schema/base types:** `ST_OnOff`, `ST_SignedTwipsMeasure`, `ST_TwipsMeasure`.

**Parent contexts:** lvl (§2.9.6); lvl (§2.9.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `legacy` | `ST_OnOff` | optional | — |
| `legacySpace` | `ST_TwipsMeasure` | optional | — |
| `legacyIndent` | `ST_SignedTwipsMeasure` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-6"></a>

## 2.9.6 — lvl (Numbering Level Override Definition)

Source: [Part 4 §2.9.6, printed p. 774, PDF p. 1563](../../../OpenXmlSpec.pdf#page=1563).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the appearance and behavior of a specific numbering level within a given numbering level definition override defined using the lvlOverride element (§2.9.9). A numbering level override definition is identical to a numbering level definition, except for the fact that it is defined as part of a numbering definition instance using the num element (§2.9.16) rather than as part of an abstract numbering definition using the abstractNum element (§2.9.1).

**XML:** `w:lvl`.

**SDK candidates:** `Wordprocessing.Level`.

**Schema type declarations:** `CT_Lvl`.

**Referenced schema/base types:** `CT_DecimalNumber`, `CT_Jc`, `CT_LevelSuffix`, `CT_LevelText`, `CT_LvlLegacy`, `CT_NumFmt`, `CT_OnOff`, `CT_PPr`, `CT_RPr`, `CT_String`, `ST_DecimalNumber`, `ST_LongHexNumber`, `ST_OnOff`.

**Parent contexts:** lvlOverride (§2.9.9).

**Child element references:** `isLgl` (§2.9.4); `legacy` (§2.9.5); `lvlJc` (§2.9.8); `lvlPicBulletId` (§2.9.10); `lvlRestart` (§2.9.11); `lvlText` (§2.9.12); `numFmt` (§2.9.18); `pPr` (§2.9.24); `pStyle` (§2.9.25); `rPr` (§2.9.26); `start` (§2.9.27); `suff` (§2.9.30).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `ilvl` | `ST_DecimalNumber` | required | — |
| `tplc` | `ST_LongHexNumber` | optional | — |
| `tentative` | `ST_OnOff` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-7"></a>

## 2.9.7 — lvl (Numbering Level Definition)

Source: [Part 4 §2.9.7, printed p. 778, PDF p. 1567](../../../OpenXmlSpec.pdf#page=1567).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the appearance and behavior of a numbering level within a given abstract numbering definition. A numbering level contains a set of properties for the display of the numbering for a given numbering level within an abstract numbering definition. A numbering level definition is identical to a numbering level override definition, except for the fact that it is defined as part of a numbering definition instance using the abstractNum element (§2.9.1) rather than as part of an abstract numbering definition using the num element (§2.9.16).

**XML:** `w:lvl`.

**SDK candidates:** `Wordprocessing.Level`.

**Schema type declarations:** `CT_Lvl`.

**Referenced schema/base types:** `CT_DecimalNumber`, `CT_Jc`, `CT_LevelSuffix`, `CT_LevelText`, `CT_LvlLegacy`, `CT_NumFmt`, `CT_OnOff`, `CT_PPr`, `CT_RPr`, `CT_String`, `ST_DecimalNumber`, `ST_LongHexNumber`, `ST_OnOff`.

**Parent contexts:** abstractNum (§2.9.1).

**Child element references:** `isLgl` (§2.9.4); `legacy` (§2.9.5); `lvlJc` (§2.9.8); `lvlPicBulletId` (§2.9.10); `lvlRestart` (§2.9.11); `lvlText` (§2.9.12); `numFmt` (§2.9.18); `pPr` (§2.9.24); `pStyle` (§2.9.25); `rPr` (§2.9.26); `start` (§2.9.27); `suff` (§2.9.30).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `ilvl` | `ST_DecimalNumber` | required | — |
| `tplc` | `ST_LongHexNumber` | optional | — |
| `tentative` | `ST_OnOff` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-8"></a>

## 2.9.8 — lvlJc (Justification)

Source: [Part 4 §2.9.8, printed p. 781, PDF p. 1570](../../../OpenXmlSpec.pdf#page=1570).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the type of justification used on a numbering level's text within a given numbering level. This justification is applied relative to the text margin of the parent numbered paragraph in the document. If omitted, the paragraph shall have left justification relative to the text margin in left-to-right paragraphs, and right justification relative to the text margin in right-to-left paragraphs.

**XML:** `w:lvlJc`.

**SDK candidates:** `Wordprocessing.LevelJustification`.

**Schema type declarations:** `CT_Jc`.

**Referenced schema/base types:** `ST_Jc`.

**Parent contexts:** lvl (§2.9.6); lvl (§2.9.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Jc` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-9"></a>

## 2.9.9 — lvlOverride (Numbering Level Definition Override)

Source: [Part 4 §2.9.9, printed p. 782, PDF p. 1571](../../../OpenXmlSpec.pdf#page=1571).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies an optional override which shall be applied in place of zero or more levels from the abstract numbering definition for a given numbering definition instance. Each instance of this element is used to override the appearance and behavior of a given numbering level definition within the given abstract numbering definition.

**XML:** `w:lvlOverride`.

**SDK candidates:** `Wordprocessing.LevelOverride`.

**Schema type declarations:** `CT_NumLvl`.

**Referenced schema/base types:** `CT_DecimalNumber`, `CT_Lvl`, `ST_DecimalNumber`.

**Parent contexts:** num (§2.9.16).

**Child element references:** `lvl` (§2.9.6); `startOverride` (§2.9.28).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `ilvl` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-10"></a>

## 2.9.10 — lvlPicBulletId (Picture Numbering Symbol Definition Reference)

Source: [Part 4 §2.9.10, printed p. 785, PDF p. 1574](../../../OpenXmlSpec.pdf#page=1574).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a picture which shall be used as a numbering symbol for a given numbering level by referring to a picture numbering symbol definition's numPictBullet element (§2.9.21). This reference is made through this element's val attribute. The picture shall be added to the numbering level by replacing each character in the lvlText with on instance of this image

**XML:** `w:lvlPicBulletId`.

**SDK candidates:** `Wordprocessing.LevelPictureBulletId`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** lvl (§2.9.6); lvl (§2.9.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-11"></a>

## 2.9.11 — lvlRestart (Restart Numbering Level Symbol)

Source: [Part 4 §2.9.11, printed p. 786, PDF p. 1575](../../../OpenXmlSpec.pdf#page=1575).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a one-based index which determines when a numbering level should restart to its start value (§2.9.27). A numbering level restarts when an instance of the specified numbering level, which shall be higher (earlier than the this level) is used in the given document's contents. If this element is omitted, the numbering level shall restart each time the previous numbering level is used. If the specified level is higher than the current level, then this element shall be ignored. As well, a value of 0 shall specify that this level shall never restart.

**XML:** `w:lvlRestart`.

**SDK candidates:** `Wordprocessing.LevelRestart`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** lvl (§2.9.6); lvl (§2.9.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-12"></a>

## 2.9.12 — lvlText (Numbering Level Text)

Source: [Part 4 §2.9.12, printed p. 789, PDF p. 1578](../../../OpenXmlSpec.pdf#page=1578).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the textual content which shall be displayed when displaying a paragraph with the given numbering level. All text in this element's val attribute shall be taken as literal text to be repeated in each instance of this numbering level, except for any use of the percent symbol (%) followed by a number, which shall be used to indicate the one-based index of the number to be used at this level. Any number of a level higher than this level shall be ignored. When the % syntax is used, the number shall be incremented for each subsequent paragraph …

**XML:** `w:lvlText`.

**SDK candidates:** `Wordprocessing.LevelText`.

**Schema type declarations:** `CT_LevelText`.

**Referenced schema/base types:** `ST_OnOff`, `ST_String`.

**Parent contexts:** lvl (§2.9.6); lvl (§2.9.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | optional | — |
| `null` | `ST_OnOff` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-13"></a>

## 2.9.13 — multiLevelType (Abstract Numbering Definition Type)

Source: [Part 4 §2.9.13, printed p. 791, PDF p. 1580](../../../OpenXmlSpec.pdf#page=1580).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the type of numbering defined by a given abstract numbering type. This information shall only be used by a consumer to determine user interface behaviors for this numbering definition, and shall not be used to limit the behavior of the list (i.e. a list with multiple levels marked as singleLevel shall not be prevented from using levels 2 through 9). If this element is omitted, then the list shall be assumed to be of any type desired by the consumer.

**XML:** `w:multiLevelType`.

**SDK candidates:** `Wordprocessing.MultiLevelType`.

**Schema type declarations:** `CT_MultiLevelType`.

**Referenced schema/base types:** `ST_MultiLevelType`.

**Parent contexts:** abstractNum (§2.9.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_MultiLevelType` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-14"></a>

## 2.9.14 — name (Abstract Numbering Definition Name)

Source: [Part 4 §2.9.14, printed p. 792, PDF p. 1581](../../../OpenXmlSpec.pdf#page=1581).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the name of a given abstract numbering definition. This name may be surfaced in order to provide a user friendly alias for a given numbering definition, but shall not influence the behavior of the list - two identical definitions with different name elements shall behave identically. If this element is omitted, then this abstract numbering definition shall have no name.

**XML:** `w:name`.

**SDK candidates:** `Wordprocessing.AbstractNumDefinitionName`, `Wordprocessing.DocPartName`, `Wordprocessing.FormFieldName`, `Wordprocessing.FrameName`, `Wordprocessing.Name`, `Wordprocessing.StyleName`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** abstractNum (§2.9.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-15"></a>

## 2.9.15 — nsid (Abstract Numbering Definition Identifier)

Source: [Part 4 §2.9.15, printed p. 793, PDF p. 1582](../../../OpenXmlSpec.pdf#page=1582).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element associates a unique hexadecimal ID to the parent abstract numbering definition. This number shall be identical for two abstract numbering definitions that are based from the same initial numbering definition - if a document is repurposed and the underlying numbering definition is changed, it shall maintain its original nsid. If this element is omitted, then the list shall have no nsid and one may be added by a producer arbitrarily.

**XML:** `w:nsid`.

**SDK candidates:** `Wordprocessing.Nsid`.

**Schema type declarations:** `CT_LongHexNumber`.

**Referenced schema/base types:** `ST_LongHexNumber`.

**Parent contexts:** abstractNum (§2.9.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_LongHexNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-16"></a>

## 2.9.16 — num (Numbering Definition Instance)

Source: [Part 4 §2.9.16, printed p. 794, PDF p. 1583](../../../OpenXmlSpec.pdf#page=1583).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a unique instance of numbering information that can be referenced by zero or more paragraphs within the parent WordprocessingML document. This instance requires the referencing of a base abstract numbering definition through the abstractNumId child element (§2.9.2). This element also can be used to specify a set of optional overrides applied to zero or more levels from the abstract numbering definition inherited by this instance second though the optional lvlOverride child elements (§2.9.9).

**XML:** `w:num`.

**SDK candidates:** `Wordprocessing.NumberingInstance`.

**Schema type declarations:** `CT_Num`.

**Referenced schema/base types:** `CT_DecimalNumber`, `CT_NumLvl`, `ST_DecimalNumber`.

**Parent contexts:** numbering (§2.9.17).

**Child element references:** `abstractNumId` (§2.9.2); `lvlOverride` (§2.9.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `numId` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-17"></a>

## 2.9.17 — numbering (Numbering Definitions)

Source: [Part 4 §2.9.17, printed p. 797, PDF p. 1586](../../../OpenXmlSpec.pdf#page=1586).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the formatting, display, and functionality of numbering - Arabic numerals, Roman numerals, symbol characters ("bullets"), text strings, etc. - in WordprocessingML documents, which are used to label individual paragraphs of text.

**XML:** `w:numbering`.

**SDK candidates:** `Wordprocessing.Numbering`.

**Schema type declarations:** `CT_Numbering`.

**Referenced schema/base types:** `CT_AbstractNum`, `CT_DecimalNumber`, `CT_Num`, `CT_NumPicBullet`.

**Parent contexts:** Root element of WordprocessingML Numbering Definitions part.

**Child element references:** `abstractNum` (§2.9.1); `num` (§2.9.16); `numIdMacAtCleanup` (§2.9.20); `numPicBullet` (§2.9.21).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-18"></a>

## 2.9.18 — numFmt (Numbering Format)

Source: [Part 4 §2.9.18, printed p. 797, PDF p. 1586](../../../OpenXmlSpec.pdf#page=1586).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the number format which shall be used to display all numbering at this level in the numbering definition. This information is used to replace the level text string %x, where x is a particular one- based level index, with the appropriate value. This value shall be calculated by counting the number of paragraphs at this level since the last restart using the numbering system defined in the val attribute. If omitted, the level shall be assumed to be of type decimal.

**XML:** `w:numFmt`.

**SDK candidates:** `Wordprocessing.NumberingFormat`.

**Schema type declarations:** `CT_NumFmt`.

**Referenced schema/base types:** `ST_NumberFormat`.

**Parent contexts:** lvl (§2.9.6); lvl (§2.9.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_NumberFormat` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-19"></a>

## 2.9.19 — numId (Numbering Definition Instance Reference)

Source: [Part 4 §2.9.19, printed p. 798, PDF p. 1587](../../../OpenXmlSpec.pdf#page=1587).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the numbering definition instance which shall be used for the given parent numbered paragraph in the WordprocessingML document. A value of 0 for the val attribute shall never be used to point to a numbering definition instance, and shall instead only be used to designate the removal of numbering properties at a particular level in the style hierarchy (typically via direct formatting).

**XML:** `w:numId`.

**SDK candidates:** `Wordprocessing.NumberingId`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** numPr (§2.3.1.19).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-20"></a>

## 2.9.20 — numIdMacAtCleanup (Last Reviewed Abstract Numbering Definition)

Source: [Part 4 §2.9.20, printed p. 800, PDF p. 1589](../../../OpenXmlSpec.pdf#page=1589).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies to a consumer the progress in the last attempt made by the application to remove unused abstract numbering definitions from a given document. If a legacy document is opened by a consumer, it may choose to remove abstract numbering definition which are 'orphaned' (have no associated numbering definition instances). This element is used by those consumers to indicate their progress (if not complete) in reviewing existing abstract numbering definitions.

**XML:** `w:numIdMacAtCleanup`.

**SDK candidates:** `Wordprocessing.NumberingIdMacAtCleanup`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** numbering (§2.9.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-21"></a>

## 2.9.21 — numPicBullet (Picture Numbering Symbol Definition)

Source: [Part 4 §2.9.21, printed p. 801, PDF p. 1590](../../../OpenXmlSpec.pdf#page=1590).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the appearance and behavior of a specific picture to be used as the numbering symbol within a numbering level definition in a document, and is the basis for all picture numbering symbol information in a WordprocessingML document. This element is not used directly within abstract numbering definitions but rather is referenced through its numPicBulletId attribute by the lvlPicBulletId element (§2.9.10) used within numbering level definitions.

**XML:** `w:numPicBullet`.

**SDK candidates:** `Wordprocessing.NumberingPictureBullet`.

**Schema type declarations:** `CT_NumPicBullet`.

**Referenced schema/base types:** `CT_Picture`, `ST_DecimalNumber`.

**Parent contexts:** numbering (§2.9.17).

**Child element references:** `pict` (§2.9.23).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `numPicBulletId` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-22"></a>

## 2.9.22 — numStyleLink (Numbering Style Reference)

Source: [Part 4 §2.9.22, printed p. 802, PDF p. 1591](../../../OpenXmlSpec.pdf#page=1591).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies an abstract numbering does not contain the actual numbering properties for its type, but rather serves as a reference to a numbering style stored in the document, which shall be applied when this abstract numbering definition is referenced, and itself points at the actual underlying abstract numbering definition to be used. The numbering style that is to be applied when this abstract numbering definition is referenced is identified by the string contained in numStyleLink's val attribute.

**XML:** `w:numStyleLink`.

**SDK candidates:** `Wordprocessing.NumberingStyleLink`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** abstractNum (§2.9.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-23"></a>

## 2.9.23 — pict (Picture Numbering Symbol Properties)

Source: [Part 4 §2.9.23, printed p. 804, PDF p. 1593](../../../OpenXmlSpec.pdf#page=1593).

**Kind:** element. **Project status:** Explicitly rejected in the current layout path (code inspection only).

This element specifies the properties for a picture which shall be used as a picture numbering symbol in a given document, using the VML syntax.

**XML:** `w:pict`.

**SDK candidates:** `Wordprocessing.Picture`, `Wordprocessing.PictureBulletBase`.

**Schema type declarations:** `CT_Picture`.

**Referenced schema/base types:** `CT_Control`, `CT_PictureBase`, `CT_Rel`.

**Parent contexts:** numPicBullet (§2.9.21).

**Child element references:** `control` (§2.3.3.2); `movie` (§2.3.3.17).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-24"></a>

## 2.9.24 — pPr (Numbering Level Associated Paragraph Properties)

Source: [Part 4 §2.9.24, printed p. 805, PDF p. 1594](../../../OpenXmlSpec.pdf#page=1594).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the paragraph properties which shall be applied as part of a given numbering level within the parent numbering definition. These paragraph properties are applied to any numbered paragraph that references the given numbering definition and numbering level. Paragraph properties specified on the numbered paragraph itself override the paragraph properties specified by pPr elements within a numbering lvl element (§2.9.6, §2.9.7).

**XML:** `w:pPr`.

**SDK candidates:** `Wordprocessing.ParagraphProperties`, `Wordprocessing.ParagraphPropertiesBaseStyle`, `Wordprocessing.ParagraphPropertiesExtended`, `Wordprocessing.PreviousParagraphProperties`, `Wordprocessing.StyleParagraphProperties`.

**Schema type declarations:** `CT_PPr`.

**Referenced schema/base types:** `CT_PPrBase`, `CT_PPrChange`, `CT_ParaRPr`, `CT_SectPr`.

**Parent contexts:** lvl (§2.9.6); lvl (§2.9.7).

**Child element references:** `adjustRightInd` (§2.3.1.1); `autoSpaceDE` (§2.3.1.2); `autoSpaceDN` (§2.3.1.3); `bidi` (§2.3.1.6); `cnfStyle` (§2.3.1.8); `contextualSpacing` (§2.3.1.9); `divId` (§2.3.1.10); `framePr` (§2.3.1.11); `ind` (§2.3.1.12); `jc` (§2.3.1.13); `keepLines` (§2.3.1.14); `keepNext` (§2.3.1.15); `kinsoku` (§2.3.1.16); `mirrorIndents` (§2.3.1.18); `numPr` (§2.3.1.19); `outlineLvl` (§2.3.1.20); `overflowPunct` (§2.3.1.21); `pageBreakBefore` (§2.3.1.23); `pBdr` (§2.3.1.24); `pPrChange` (§2.13.5.31); `pStyle` (§2.3.1.27); `rPr` (§2.3.1.29); `sectPr` (§2.6.19); `shd` (§2.3.1.31); `snapToGrid` (§2.3.1.32); `spacing` (§2.3.1.33); `suppressAutoHyphens` (§2.3.1.34); `suppressLineNumbers` (§2.3.1.35); `suppressOverlap` (§2.3.1.36); `tabs` (§2.3.1.38); `textAlignment` (§2.3.1.39); `textboxTightWrap` (§2.3.1.40); `textDirection` (§2.3.1.41); `topLinePunct` (§2.3.1.43); `widowControl` (§2.3.1.44); `wordWrap` (§2.3.1.45).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-25"></a>

## 2.9.25 — pStyle (Paragraph Style's Associated Numbering Level)

Source: [Part 4 §2.9.25, printed p. 807, PDF p. 1596](../../../OpenXmlSpec.pdf#page=1596).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the name of a paragraph style which shall automatically this numbering level when applied to the contents of the document. When a paragraph style is defined to include a numbering definition, any numbering level defined by the numPr element (§2.3.1.19) shall be ignored, and instead this element shall specify the numbering level associated with that paragraph style. If this element references a style which does not exist, or is not a paragraph style, then it may be ignored.

**XML:** `w:pStyle`.

**SDK candidates:** `Wordprocessing.ParagraphStyleId`, `Wordprocessing.ParagraphStyleIdInLevel`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** lvl (§2.9.6); lvl (§2.9.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-26"></a>

## 2.9.26 — rPr (Numbering Symbol Run Properties)

Source: [Part 4 §2.9.26, printed p. 809, PDF p. 1598](../../../OpenXmlSpec.pdf#page=1598).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the run properties which shall be applied to the numbering level's text specified in the lvlText element (§2.9.12) when it is applied to paragraphs in this document. These run properties are applied to all numbering level text used by a given abstract numbering definition and numbering level. It should be noted that run properties specified on a numbered paragraph itself, or on text runs within a numbered paragraph, are separate from the run properties specified by rPr elements within a numbering level, as the latter affects only the numbering text itself, not the remainder of runs in …

**XML:** `w:rPr`.

**SDK candidates:** `Wordprocessing.NumberingSymbolRunProperties`, `Wordprocessing.ParagraphMarkRunProperties`, `Wordprocessing.PreviousParagraphMarkRunProperties`, `Wordprocessing.PreviousRunProperties`, `Wordprocessing.RunProperties`, `Wordprocessing.RunPropertiesBaseStyle`, `Wordprocessing.StyleRunProperties`.

**Schema type declarations:** `CT_RPr`.

**Parent contexts:** lvl (§2.9.6); lvl (§2.9.7).

**Child element references:** `b` (§2.3.2.1); `bCs` (§2.3.2.2); `bdr` (§2.3.2.3); `caps` (§2.3.2.4); `color` (§2.3.2.5); `cs` (§2.3.2.6); `dstrike` (§2.3.2.7); `eastAsianLayout` (§2.3.2.8); `effect` (§2.3.2.9); `em` (§2.3.2.10); `emboss` (§2.3.2.11); `fitText` (§2.3.2.12); `highlight` (§2.3.2.13); `i` (§2.3.2.14); `iCs` (§2.3.2.15); `imprint` (§2.3.2.16); `kern` (§2.3.2.17); `lang` (§2.3.2.18); `noProof` (§2.3.2.19); `oMath` (§2.3.2.20); `outline` (§2.3.2.21); `position` (§2.3.2.22); `rFonts` (§2.3.2.24); `rPrChange` (§2.13.5.32); `rStyle` (§2.3.2.27); `rtl` (§2.3.2.28); `shadow` (§2.3.2.29); `shd` (§2.3.2.30); `smallCaps` (§2.3.2.31); `snapToGrid` (§2.3.2.32); `spacing` (§2.3.2.33); `specVanish` (§2.3.2.34); `strike` (§2.3.2.35); `sz` (§2.3.2.36); `szCs` (§2.3.2.37); `u` (§2.3.2.38); `vanish` (§2.3.2.39); `vertAlign` (§2.3.2.40); `w` (§2.3.2.41); `webHidden` (§2.3.2.42).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-27"></a>

## 2.9.27 — start (Starting Value)

Source: [Part 4 §2.9.27, printed p. 811, PDF p. 1600](../../../OpenXmlSpec.pdf#page=1600).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the starting value for the numbering used by the parent numbering level within a given numbering level definition. This value is used when this level initially starts in a document, as well as whenever it is restarted via the properties set in the lvlRestart element (§2.9.11). If this element is omitted, then the starting value shall be zero (0).

**XML:** `w:start`.

**SDK candidates:** `Wordprocessing.StartBorder`, `Wordprocessing.StartMargin`, `Wordprocessing.StartNumberingValue`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** lvl (§2.9.6); lvl (§2.9.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-28"></a>

## 2.9.28 — startOverride (Numbering Level Starting Value Override)

Source: [Part 4 §2.9.28, printed p. 812, PDF p. 1601](../../../OpenXmlSpec.pdf#page=1601).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the number which the specified level override shall begin with. This value is used when this level initially starts in a document, as well as whenever it is restarted via the properties set in the lvlRestart element (§2.9.11). If they disagree, this value shall override the starting number of the child lvl element (§2.9.6).

**XML:** `w:startOverride`.

**SDK candidates:** `Wordprocessing.StartOverrideNumberingValue`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** lvlOverride (§2.9.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-29"></a>

## 2.9.29 — styleLink (Numbering Style Definition)

Source: [Part 4 §2.9.29, printed p. 813, PDF p. 1602](../../../OpenXmlSpec.pdf#page=1602).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent abstract numbering definition is the base numbering definition for the specified numbering style referenced in its val attribute. If this element is omitted, or it references a style which does not exist, then this numbering definition shall not be the underlying properties for a numbering style.

**XML:** `w:styleLink`.

**SDK candidates:** `Wordprocessing.StyleLink`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** abstractNum (§2.9.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-30"></a>

## 2.9.30 — suff (Content Between Numbering Symbol and Paragraph Text)

Source: [Part 4 §2.9.30, printed p. 815, PDF p. 1604](../../../OpenXmlSpec.pdf#page=1604).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the content which shall be added between a given numbering level's text and the text of every numbered paragraph which references that numbering level. If this element is omitted, then its value shall be assumed to be tab.

**XML:** `w:suff`.

**SDK candidates:** `Wordprocessing.LevelSuffix`.

**Schema type declarations:** `CT_LevelSuffix`.

**Referenced schema/base types:** `ST_LevelSuffix`.

**Parent contexts:** lvl (§2.9.6); lvl (§2.9.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_LevelSuffix` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-9-31"></a>

## 2.9.31 — tmpl (Numbering Template Code)

Source: [Part 4 §2.9.31, printed p. 816, PDF p. 1605](../../../OpenXmlSpec.pdf#page=1605).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a unique hexadecimal code which may be used to determine a location within application user interface in which this abstract numbering definition shall be displayed. If this element is omitted, then this abstract numbering definition may be displayed in any location chosen by the consumer.

**XML:** `w:tmpl`.

**SDK candidates:** `Wordprocessing.TemplateCode`.

**Schema type declarations:** `CT_LongHexNumber`.

**Referenced schema/base types:** `ST_LongHexNumber`.

**Parent contexts:** abstractNum (§2.9.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_LongHexNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
