# 2.18 — Simple Types

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.18. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Use these to validate/normalize values at parsing boundaries. Preserve the distinction between lexical XML values, SDK value wrappers, and internal point-based measurements.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.18](#s-2-18) | Simple Types | topic |
| [2.18.1](#s-2-18-1) | ST_AlgClass (Cryptographic Algorithm Classes) | simple type |
| [2.18.2](#s-2-18-2) | ST_AlgType (Cryptographic Algorithm Types) | simple type |
| [2.18.3](#s-2-18-3) | ST_AnnotationVMerge (Table Cell Vertical Merge Revision Type) | simple type |
| [2.18.4](#s-2-18-4) | ST_Border (Border Styles) | simple type |
| [2.18.5](#s-2-18-5) | ST_BrClear (Line Break Text Wrapping Restart Location) | simple type |
| [2.18.6](#s-2-18-6) | ST_BrType (Break Types) | simple type |
| [2.18.7](#s-2-18-7) | ST_CalendarType (Calendar Types) | simple type |
| [2.18.8](#s-2-18-8) | ST_CaptionPos (Automatic Caption Positioning Values) | simple type |
| [2.18.9](#s-2-18-9) | ST_ChapterSep (Chapter Separator Types) | simple type |
| [2.18.10](#s-2-18-10) | ST_CharacterSpacing (Character-Level Whitespace Compression Settings) | simple type |
| [2.18.11](#s-2-18-11) | ST_Cnf (Conditional Formatting Bitmask) | simple type |
| [2.18.12](#s-2-18-12) | ST_ColorSchemeIndex (Theme Color Reference) | simple type |
| [2.18.13](#s-2-18-13) | ST_CombineBrackets (Two Lines in One Enclosing Character Type) | simple type |
| [2.18.14](#s-2-18-14) | ST_CryptProv (Cryptographic Provider Types) | simple type |
| [2.18.15](#s-2-18-15) | ST_DateTime (Standard Date and Time Storage Format) | simple type |
| [2.18.16](#s-2-18-16) | ST_DecimalNumber (Decimal Number Value) | simple type |
| [2.18.17](#s-2-18-17) | ST_DisplacedByCustomXml (Location of Custom XML Markup Displacing an Annotation) | simple type |
| [2.18.18](#s-2-18-18) | ST_DocGrid (Document Grid Types) | simple type |
| [2.18.19](#s-2-18-19) | ST_DocPartBehavior (Insertion Behavior Types) | simple type |
| [2.18.20](#s-2-18-20) | ST_DocPartGallery (Entry Gallery Types) | simple type |
| [2.18.21](#s-2-18-21) | ST_DocPartType (Entry Types) | simple type |
| [2.18.22](#s-2-18-22) | ST_DocProtect (Document Protection Types) | simple type |
| [2.18.23](#s-2-18-23) | ST_DocType (Document Classification Values) | simple type |
| [2.18.24](#s-2-18-24) | ST_DropCap (Text Frame Drop Cap Location) | simple type |
| [2.18.25](#s-2-18-25) | ST_EdGrp (Range Permision Editing Group) | simple type |
| [2.18.26](#s-2-18-26) | ST_EdnPos (Endnote Positioning Location) | simple type |
| [2.18.27](#s-2-18-27) | ST_EighthPointMeasure (Measurement in Eighths of a Point) | simple type |
| [2.18.28](#s-2-18-28) | ST_Em (Emphasis Mark Type) | simple type |
| [2.18.29](#s-2-18-29) | ST_FFHelpTextVal (Help Text Value) | simple type |
| [2.18.30](#s-2-18-30) | ST_FFName (Form Field Name Value) | simple type |
| [2.18.31](#s-2-18-31) | ST_FFStatusTextVal (Status Text Value) | simple type |
| [2.18.32](#s-2-18-32) | ST_FFTextType (Text Box Form Field Type Values) | simple type |
| [2.18.33](#s-2-18-33) | ST_FldCharType (Complex Field Character Type) | simple type |
| [2.18.34](#s-2-18-34) | ST_FontFamily (Font Family Value) | simple type |
| [2.18.35](#s-2-18-35) | ST_FrameLayout (Frameset Layout Order) | simple type |
| [2.18.36](#s-2-18-36) | ST_FrameScrollbar (Frame Scrollbar Visibility) | simple type |
| [2.18.37](#s-2-18-37) | ST_FtnEdn (Footnote or Endnote Type) | simple type |
| [2.18.38](#s-2-18-38) | ST_FtnPos (Footnote Positioning Location) | simple type |
| [2.18.39](#s-2-18-39) | ST_Guid (128-Bit GUID) | simple type |
| [2.18.40](#s-2-18-40) | ST_HAnchor (Horizontal Anchor Location) | simple type |
| [2.18.41](#s-2-18-41) | ST_HdrFtr (Header or Footer Type) | simple type |
| [2.18.42](#s-2-18-42) | ST_HeightRule (Height Rule) | simple type |
| [2.18.43](#s-2-18-43) | ST_HexColor (Color Value) | simple type |
| [2.18.44](#s-2-18-44) | ST_HexColorAuto (‘Automatic’ Color Value) | simple type |
| [2.18.45](#s-2-18-45) | ST_HexColorRGB (Hexadecimal Color Value) | simple type |
| [2.18.46](#s-2-18-46) | ST_HighlightColor (Text Highlight Colors) | simple type |
| [2.18.47](#s-2-18-47) | ST_Hint (Font Type Hint) | simple type |
| [2.18.48](#s-2-18-48) | ST_HpsMeasure (Measurement in Half-Points) | simple type |
| [2.18.49](#s-2-18-49) | ST_InfoTextType (Help or Status Text Type) | simple type |
| [2.18.50](#s-2-18-50) | ST_Jc (Horizontal Alignment Type) | simple type |
| [2.18.51](#s-2-18-51) | ST_Lang (Language Reference) | simple type |
| [2.18.52](#s-2-18-52) | ST_LangCode (Two Digit Hexadecimal Language Code) | simple type |
| [2.18.53](#s-2-18-53) | ST_LevelSuffix (Content Between Numbering Symbol and Paragraph Text) | simple type |
| [2.18.54](#s-2-18-54) | ST_LineNumberRestart (Line Numbering Restart Position) | simple type |
| [2.18.55](#s-2-18-55) | ST_LineSpacingRule (Line Spacing Rule) | simple type |
| [2.18.56](#s-2-18-56) | ST_Lock (Locking Types) | simple type |
| [2.18.57](#s-2-18-57) | ST_LongHexNumber (Four Digit Hexadecimal Number Value) | simple type |
| [2.18.58](#s-2-18-58) | ST_MacroName (Script Subroutine Name Value) | simple type |
| [2.18.59](#s-2-18-59) | ST_MailMergeDataType (Mail Merge Data Source Type Values) | simple type |
| [2.18.60](#s-2-18-60) | ST_MailMergeDest (Merged Document Destination Types) | simple type |
| [2.18.61](#s-2-18-61) | ST_MailMergeDocType (Source Document Types) | simple type |
| [2.18.62](#s-2-18-62) | ST_MailMergeOdsoFMDFieldType (Merge Field Mapping Types) | simple type |
| [2.18.63](#s-2-18-63) | ST_MailMergeSourceType (Mail Merge ODSO Data Source Types) | simple type |
| [2.18.64](#s-2-18-64) | ST_Merge (Merged Cell Type) | simple type |
| [2.18.65](#s-2-18-65) | ST_MultiLevelType (Numbering Definition Type) | simple type |
| [2.18.66](#s-2-18-66) | ST_NumberFormat (Numbering Format) | simple type |
| [2.18.67](#s-2-18-67) | ST_OnOff (On/Off Value) | simple type |
| [2.18.68](#s-2-18-68) | ST_PageBorderDisplay (Page Border Display Options) | simple type |
| [2.18.69](#s-2-18-69) | ST_PageBorderOffset (Page Border Positioning Base) | simple type |
| [2.18.70](#s-2-18-70) | ST_PageBorderZOrder (Page Border Z-Order) | simple type |
| [2.18.71](#s-2-18-71) | ST_PageOrientation (Page Orientation) | simple type |
| [2.18.72](#s-2-18-72) | ST_Panose (Panose-1 Number) | simple type |
| [2.18.73](#s-2-18-73) | ST_Pitch (Font Pitch Value) | simple type |
| [2.18.74](#s-2-18-74) | ST_PixelsMeasure (Measurement in Pixels) | simple type |
| [2.18.75](#s-2-18-75) | ST_PointMeasure (Measurement in Points) | simple type |
| [2.18.76](#s-2-18-76) | ST_Proof (Proofing State Values) | simple type |
| [2.18.77](#s-2-18-77) | ST_ProofErr (Proofing Error Type) | simple type |
| [2.18.78](#s-2-18-78) | ST_PTabAlignment (Absolute Position Tab Alignment) | simple type |
| [2.18.79](#s-2-18-79) | ST_PTabLeader (Absolute Position Tab Leader Character) | simple type |
| [2.18.80](#s-2-18-80) | ST_PTabRelativeTo (Absolute Position Tab Positioning Base) | simple type |
| [2.18.81](#s-2-18-81) | ST_RestartNumber (Footnote/Endnote Numbering Restart Locations) | simple type |
| [2.18.82](#s-2-18-82) | ST_RubyAlign (Phonetic Guide Text Alignment) | simple type |
| [2.18.83](#s-2-18-83) | ST_SdtDateMappingType (Date Storage Format Types) | simple type |
| [2.18.84](#s-2-18-84) | ST_SectionMark (Section Type) | simple type |
| [2.18.85](#s-2-18-85) | ST_Shd (Shading Patterns) | simple type |
| [2.18.86](#s-2-18-86) | ST_ShortHexNumber (Two Digit Hexadecimal Number Value) | simple type |
| [2.18.87](#s-2-18-87) | ST_SignedHpsMeasure (Signed Measurement in Half-Points) | simple type |
| [2.18.88](#s-2-18-88) | ST_SignedTwipsMeasure (Signed Measurement in Twentieths of a Point) | simple type |
| [2.18.89](#s-2-18-89) | ST_String (String) | simple type |
| [2.18.90](#s-2-18-90) | ST_StyleType (Style Types) | simple type |
| [2.18.91](#s-2-18-91) | ST_TabJc (Custom Tab Stop Type) | simple type |
| [2.18.92](#s-2-18-92) | ST_TabTlc (Custom Tab Stop Leader Character) | simple type |
| [2.18.93](#s-2-18-93) | ST_TargetScreenSz (Target Screen Sizes for Generated Web Pages) | simple type |
| [2.18.94](#s-2-18-94) | ST_TblLayoutType (Table Layout Type) | simple type |
| [2.18.95](#s-2-18-95) | ST_TblOverlap (Table Overlap Setting) | simple type |
| [2.18.96](#s-2-18-96) | ST_TblStyleOverrideType (Conditional Table Style Formatting Types) | simple type |
| [2.18.97](#s-2-18-97) | ST_TblWidth (Table Width Units) | simple type |
| [2.18.98](#s-2-18-98) | ST_TextAlignment (Vertical Text Alignment Types) | simple type |
| [2.18.99](#s-2-18-99) | ST_TextboxTightWrap (Lines To Tight Wrap Within Text Box) | simple type |
| [2.18.100](#s-2-18-100) | ST_TextDirection (Text Flow Direction) | simple type |
| [2.18.101](#s-2-18-101) | ST_TextEffect (Animated Text Effects) | simple type |
| [2.18.102](#s-2-18-102) | ST_TextScale (Text Expansion/Compression Percentage) | simple type |
| [2.18.103](#s-2-18-103) | ST_Theme (Theme Font) | simple type |
| [2.18.104](#s-2-18-104) | ST_ThemeColor (Theme Color) | simple type |
| [2.18.105](#s-2-18-105) | ST_TwipsMeasure (Measurement in Twentieths of a Point) | simple type |
| [2.18.106](#s-2-18-106) | ST_UcharHexNumber (Two Digit Hexadecimal Number Value) | simple type |
| [2.18.107](#s-2-18-107) | ST_Underline (Underline Patterns) | simple type |
| [2.18.108](#s-2-18-108) | ST_UnsignedDecimalNumber (Unsigned Decimal Number Value) | simple type |
| [2.18.109](#s-2-18-109) | ST_VAnchor (Vertical Anchor Location) | simple type |
| [2.18.110](#s-2-18-110) | ST_VerticalAlignRun (Vertical Positioning Location) | simple type |
| [2.18.111](#s-2-18-111) | ST_VerticalJc (Vertical Alignment Type) | simple type |
| [2.18.112](#s-2-18-112) | ST_View (Document View Values) | simple type |
| [2.18.113](#s-2-18-113) | ST_Wrap (Text Wrapping around Text Frame Type) | simple type |
| [2.18.114](#s-2-18-114) | ST_XAlign (Horizontal Alignment Location) | simple type |
| [2.18.115](#s-2-18-115) | ST_YAlign (Vertical Alignment Location) | simple type |
| [2.18.116](#s-2-18-116) | ST_Zoom (Magnification Preset Values) | simple type |

<a id="s-2-18"></a>

## 2.18 — Simple Types

Source: [Part 4 §2.18, printed p. 1629, PDF p. 2418](../../../OpenXmlSpec.pdf#page=2418).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This is the complete list of simple types in the http://schemas.openxmlformats.org/wordprocessingml/2006/main namespace.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-1"></a>

## 2.18.1 — ST_AlgClass (Cryptographic Algorithm Classes)

Source: [Part 4 §2.18.1, printed p. 1629, PDF p. 2418](../../../OpenXmlSpec.pdf#page=2418).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible classes of cryptographic algorithm used by protection.

**Schema type declarations:** `ST_AlgClass`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `hash`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-2"></a>

## 2.18.2 — ST_AlgType (Cryptographic Algorithm Types)

Source: [Part 4 §2.18.2, printed p. 1629, PDF p. 2418](../../../OpenXmlSpec.pdf#page=2418).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible values for the type of cryptographic algorithm used by protection.

**Schema type declarations:** `ST_AlgType`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `typeAny`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-3"></a>

## 2.18.3 — ST_AnnotationVMerge (Table Cell Vertical Merge Revision Type)

Source: [Part 4 §2.18.3, printed p. 1630, PDF p. 2419](../../../OpenXmlSpec.pdf#page=2419).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible values for the vertical merge setting which applied to a table cell by a cell merge (or split) revision.

**Schema type declarations:** `ST_AnnotationVMerge`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `cont`, `rest`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-4"></a>

## 2.18.4 — ST_Border (Border Styles)

Source: [Part 4 §2.18.4, printed p. 1631, PDF p. 2420](../../../OpenXmlSpec.pdf#page=2420).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the types of borders which can be specified for WordprocessingML objects which have a border. Borders can be separated into two types:  Line borders, which specify a pattern to be used when drawing a line around the specified object.  Art borders, which specify a repeated image to be used when drawing a border around the specified object. Line borders may be specified on any object which allows a border, however, art borders may only be used as a border at the page level - the borders under the pgBorders element (§2.6.10).

**Schema type declarations:** `ST_Border`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `nil`, `none`, `single`, `thick`, `double`, `dotted`, `dashed`, `dotDash`, `dotDotDash`, `triple`, `thinThickSmallGap`, `thickThinSmallGap`, `thinThickThinSmallGap`, `thinThickMediumGap`, `thickThinMediumGap`, `thinThickThinMediumGap`, `thinThickLargeGap`, `thickThinLargeGap`, `thinThickThinLargeGap`, `wave`, `doubleWave`, `dashSmallGap`, `dashDotStroked`, `threeDEmboss`, `threeDEngrave`, `outset`, `inset`, `apples`, `archedScallops`, `babyPacifier`, `babyRattle`, `balloons3Colors`, `balloonsHotAir`, `basicBlackDashes`, `basicBlackDots`, `basicBlackSquares`, `basicThinLines`, `basicWhiteDashes`, `basicWhiteDots`, `basicWhiteSquares`, `basicWideInline`, `basicWideMidline`, `basicWideOutline`, `bats`, `birds`, `birdsFlight`, `cabins`, `cakeSlice`, `candyCorn`, `celticKnotwork`, `certificateBanner`, `chainLink`, `champagneBottle`, `checkedBarBlack`, `checkedBarColor`, `checkered`, `christmasTree`, `circlesLines`, `circlesRectangles`, `classicalWave`, `clocks`, `compass`, `confetti`, `confettiGrays`, `confettiOutline`, `confettiStreamers`, `confettiWhite`, `cornerTriangles`, `couponCutoutDashes`, `couponCutoutDots`, `crazyMaze`, `creaturesButterfly`, `creaturesFish`, `creaturesInsects`, `creaturesLadyBug`, `crossStitch`, `cup`, `decoArch`, `decoArchColor`, `decoBlocks`, `diamondsGray`, `doubleD`, `doubleDiamonds`, `earth1`, `earth2`, `eclipsingSquares1`, `eclipsingSquares2`, `eggsBlack`, `fans`, `film`, `firecrackers`, `flowersBlockPrint`, `flowersDaisies`, `flowersModern1`, `flowersModern2`, `flowersPansy`, `flowersRedRose`, `flowersRoses`, `flowersTeacup`, `flowersTiny`, `gems`, `gingerbreadMan`, `gradient`, `handmade1`, `handmade2`, `heartBalloon`, `heartGray`, `hearts`, `heebieJeebies`, `holly`, `houseFunky`, `hypnotic`, `iceCreamCones`, `lightBulb`, `lightning1`, `lightning2`, `mapPins`, `mapleLeaf`, `mapleMuffins`, `marquee`, `marqueeToothed`, `moons`, `mosaic`, `musicNotes`, `northwest`, `ovals`, `packages`, `palmsBlack`, `palmsColor`, `paperClips`, `papyrus`, `partyFavor`, `partyGlass`, `pencils`, `people`, `peopleWaving`, `peopleHats`, `poinsettias`, `postageStamp`, `pumpkin1`, `pushPinNote2`, `pushPinNote1`, `pyramids`, `pyramidsAbove`, `quadrants`, `rings`, `safari`, `sawtooth`, `sawtoothGray`, `scaredCat`, `seattle`, `shadowedSquares`, `sharksTeeth`, `shorebirdTracks`, `skyrocket`, `snowflakeFancy`, `snowflakes`, `sombrero`, `southwest`, `stars`, `starsTop`, `stars3d`, `starsBlack`, `starsShadowed`, `sun`, `swirligig`, `tornPaper`, `tornPaperBlack`, `trees`, `triangleParty`, `triangles`, `tribal1`, `tribal2`, `tribal3`, `tribal4`, `tribal5`, `tribal6`, `twistedLines1`, `twistedLines2`, `vine`, `waveline`, `weavingAngles`, `weavingBraid`, `weavingRibbon`, `weavingStrips`, `whiteFlowers`, `woodwork`, `xIllusions`, `zanyTriangles`, `zigZag`, `zigZagStitch`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-5"></a>

## 2.18.5 — ST_BrClear (Line Break Text Wrapping Restart Location)

Source: [Part 4 §2.18.5, printed p. 1686, PDF p. 2475](../../../OpenXmlSpec.pdf#page=2475).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the set of possible restart locations which may be used as to determine the next available line when a break’s type attribute has a value of textWrapping. This property only affects the restart location when the current run is being displayed on a line which does not span the full text extents due to the presence of a floating object (see enumeration values for details).

**Schema type declarations:** `ST_BrClear`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `none`, `left`, `right`, `all`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-6"></a>

## 2.18.6 — ST_BrType (Break Types)

Source: [Part 4 §2.18.6, printed p. 1688, PDF p. 2477](../../../OpenXmlSpec.pdf#page=2477).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible types of break characters in a WordprocessingML document. The break type determines the next location where text shall be placed after this manual break is applied to the text contents (see enumeration values for details).

**Schema type declarations:** `ST_BrType`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `page`, `column`, `textWrapping`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-7"></a>

## 2.18.7 — ST_CalendarType (Calendar Types)

Source: [Part 4 §2.18.7, printed p. 1690, PDF p. 2479](../../../OpenXmlSpec.pdf#page=2479).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible types of calendars which may be used within the context of a WordprocessingML document.

**Schema type declarations:** `ST_CalendarType`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `gregorian`, `hijri`, `hebrew`, `taiwan`, `japan`, `thai`, `korea`, `saka`, `gregorianXlitEnglish`, `gregorianXlitFrench`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-8"></a>

## 2.18.8 — ST_CaptionPos (Automatic Caption Positioning Values)

Source: [Part 4 §2.18.8, printed p. 1691, PDF p. 2480](../../../OpenXmlSpec.pdf#page=2480).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible values may be used for the position of an automatically inserted caption on an object within this document. These values specify the position a given caption shall be take relative to the object it is used to label.

**Schema type declarations:** `ST_CaptionPos`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `above`, `below`, `left`, `right`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-9"></a>

## 2.18.9 — ST_ChapterSep (Chapter Separator Types)

Source: [Part 4 §2.18.9, printed p. 1692, PDF p. 2481](../../../OpenXmlSpec.pdf#page=2481).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the character which shall be used to separate the chapter number from the page number for page numbers in a given section, when chapter numbers are being displayed.

**Schema type declarations:** `ST_ChapterSep`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `hyphen`, `period`, `colon`, `emDash`, `enDash`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-10"></a>

## 2.18.10 — ST_CharacterSpacing (Character-Level Whitespace Compression Settings)

Source: [Part 4 §2.18.10, printed p. 1694, PDF p. 2483](../../../OpenXmlSpec.pdf#page=2483).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible ways in which full-width characters in the current WordprocessingML document may be compressed to remove additional whitespace when the contents of this document are displayed, specifically by specifying the set(s) of characters which may be compressed to remove additional whitespace.

**Schema type declarations:** `ST_CharacterSpacing`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `doNotCompress`, `compressPunctuation`, `compressPunctuationAndJapaneseKana`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-11"></a>

## 2.18.11 — ST_Cnf (Conditional Formatting Bitmask)

Source: [Part 4 §2.18.11, printed p. 1695, PDF p. 2484](../../../OpenXmlSpec.pdf#page=2484).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the format for the set of conditional formatting properties that have been applied to this object. These properties are expressed using a string serialization of a binary bitmask for each of the following properties (reading from the first character position right):  First Row - Is this the first row of the table?  Last Row - Is this the last row of the table?  First Column - Does this belong to the first column of the table?  Last Column - Does this belong to the last column of the table?  Band 1 …

**Schema type declarations:** `ST_Cnf`.

**Referenced schema/base types:** `xsd:string`.

**Extracted restrictions:** `length=12`; `pattern=[01]*`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-12"></a>

## 2.18.12 — ST_ColorSchemeIndex (Theme Color Reference)

Source: [Part 4 §2.18.12, printed p. 1696, PDF p. 2485](../../../OpenXmlSpec.pdf#page=2485).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible set of theme color stored in the document's Theme part which can be referenced by document content. This reference is used to map the use of the theme colors in the ST_ThemeColor enumeration to the theme colors in the theme part.

**Schema type declarations:** `ST_ColorSchemeIndex`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `dark1`, `light1`, `dark2`, `light2`, `accent1`, `accent2`, `accent3`, `accent4`, `accent5`, `accent6`, `hyperlink`, `followedHyperlink`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-13"></a>

## 2.18.13 — ST_CombineBrackets (Two Lines in One Enclosing Character Type)

Source: [Part 4 §2.18.13, printed p. 1698, PDF p. 2487](../../../OpenXmlSpec.pdf#page=2487).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the type of bracket character which shall be used to enclose the two lines in one text within the current run when displayed

**Schema type declarations:** `ST_CombineBrackets`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `none`, `round`, `square`, `angle`, `curly`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-14"></a>

## 2.18.14 — ST_CryptProv (Cryptographic Provider Types)

Source: [Part 4 §2.18.14, printed p. 1699, PDF p. 2488](../../../OpenXmlSpec.pdf#page=2488).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible types of cryptographic providers which may be used.

**Schema type declarations:** `ST_CryptProv`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `rsaAES`, `rsaFull`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-15"></a>

## 2.18.15 — ST_DateTime (Standard Date and Time Storage Format)

Source: [Part 4 §2.18.15, printed p. 1700, PDF p. 2489](../../../OpenXmlSpec.pdf#page=2489).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies that its contents will contain a date in the standard XML Schema xsd:dateTime format, whose contents are interpreted based on the context of the parent XML element.

**Schema type declarations:** `ST_DateTime`.

**Referenced schema/base types:** `xsd:dateTime`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-16"></a>

## 2.18.16 — ST_DecimalNumber (Decimal Number Value)

Source: [Part 4 §2.18.16, printed p. 1701, PDF p. 2490](../../../OpenXmlSpec.pdf#page=2490).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies that its contents will contain a whole decimal number (positive or negative), whose contents are interpreted based on the context of the parent XML element.

**Schema type declarations:** `ST_DecimalNumber`.

**Referenced schema/base types:** `xsd:integer`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-17"></a>

## 2.18.17 — ST_DisplacedByCustomXml (Location of Custom XML Markup Displacing an Annotation)

Source: [Part 4 §2.18.17, printed p. 1702, PDF p. 2491](../../../OpenXmlSpec.pdf#page=2491).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

an Annotation) This simple type specifies the possible values for the location of a single custom XML element's start and/or end tag relative to the location of an annotation tag in document order. This enumeration shall be used to specify that the parent annotation's placement shall be directly linked with the location of the physical presentation of a custom XML element in the document.

**Schema type declarations:** `ST_DisplacedByCustomXml`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `next`, `prev`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-18"></a>

## 2.18.18 — ST_DocGrid (Document Grid Types)

Source: [Part 4 §2.18.18, printed p. 1704, PDF p. 2493](../../../OpenXmlSpec.pdf#page=2493).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Specifies the type of the current document grid, which defines the grid behavior. The grid can define a grid which snaps all East Asian characters to grid positions, but leaves Latin text with its default spacing; a grid which adds the specified character pitch to all characters on each row; or a grid which affects only the line pitch for the current section.

**Schema type declarations:** `ST_DocGrid`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `default`, `lines`, `linesAndChars`, `snapToChars`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-19"></a>

## 2.18.19 — ST_DocPartBehavior (Insertion Behavior Types)

Source: [Part 4 §2.18.19, printed p. 1706, PDF p. 2495](../../../OpenXmlSpec.pdf#page=2495).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible sets of behaviors which may be applied to the contents of a single glossary document entry (§2.12.5) when it is added to the main document story of a WordprocessingML document.

**Schema type declarations:** `ST_DocPartBehavior`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `content`, `p`, `pg`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-20"></a>

## 2.18.20 — ST_DocPartGallery (Entry Gallery Types)

Source: [Part 4 §2.18.20, printed p. 1707, PDF p. 2496](../../../OpenXmlSpec.pdf#page=2496).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies possible settings for the predefined gallery into which a glossary document part shall be classified. This classification, although its enumeration values may be interpreted to imply semantics around the contents of the parent glossary document entry, shall only be used to classify and sort this entry (via an application or a user interface).

**Schema type declarations:** `ST_DocPartGallery`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `placeholder`, `any`, `default`, `docParts`, `coverPg`, `eq`, `ftrs`, `hdrs`, `pgNum`, `tbls`, `watermarks`, `autoTxt`, `txtBox`, `pgNumT`, `pgNumB`, `pgNumMargins`, `tblOfContents`, `bib`, `custQuickParts`, `custCoverPg`, `custEq`, `custFtrs`, `custHdrs`, `custPgNum`, `custTbls`, `custWatermarks`, `custAutoTxt`, `custTxtBox`, `custPgNumT`, `custPgNumB`, `custPgNumMargins`, `custTblOfContents`, `custBib`, `custom1`, `custom2`, `custom3`, `custom4`, `custom5`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-21"></a>

## 2.18.21 — ST_DocPartType (Entry Types)

Source: [Part 4 §2.18.21, printed p. 1711, PDF p. 2500](../../../OpenXmlSpec.pdf#page=2500).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible types which may be applied to the properties of a single glossary document entry (§2.12.5). Each of these types may, based on their values, influence the visibility and behavior of the parent glossary document entry.

**Schema type declarations:** `ST_DocPartType`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `none`, `normal`, `autoExp`, `toolbar`, `speller`, `formFld`, `bbPlcHdr`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-22"></a>

## 2.18.22 — ST_DocProtect (Document Protection Types)

Source: [Part 4 §2.18.22, printed p. 1713, PDF p. 2502](../../../OpenXmlSpec.pdf#page=2502).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible set of editing restrictions which may be enforced on a given WordprocessingML document.

**Schema type declarations:** `ST_DocProtect`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `none`, `readOnly`, `comments`, `trackedChanges`, `forms`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-23"></a>

## 2.18.23 — ST_DocType (Document Classification Values)

Source: [Part 4 §2.18.23, printed p. 1714, PDF p. 2503](../../../OpenXmlSpec.pdf#page=2503).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible classifications may be used for a WordprocessingML document.

**Schema type declarations:** `ST_DocType`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `notSpecified`, `letter`, `eMail`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-24"></a>

## 2.18.24 — ST_DropCap (Text Frame Drop Cap Location)

Source: [Part 4 §2.18.24, printed p. 1715, PDF p. 2504](../../../OpenXmlSpec.pdf#page=2504).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the location which shall be used to position a drop cap text frame when the contents of that text frame are displayed in the anchor paragraph at display time.

**Schema type declarations:** `ST_DropCap`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `none`, `drop`, `margin`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-25"></a>

## 2.18.25 — ST_EdGrp (Range Permision Editing Group)

Source: [Part 4 §2.18.25, printed p. 1716, PDF p. 2505](../../../OpenXmlSpec.pdf#page=2505).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the set of possible aliases (or editing groups) which may be used as aliases to determine if the current user shall be allowed to edit a single range defined by a range permission within a document. This mechanism simply provides a set of predefined editing groups which may be associated with user accounts by applications in any desired manner.

**Schema type declarations:** `ST_EdGrp`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `none`, `everyone`, `administrators`, `contributors`, `editors`, `owners`, `current`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-26"></a>

## 2.18.26 — ST_EdnPos (Endnote Positioning Location)

Source: [Part 4 §2.18.26, printed p. 1718, PDF p. 2507](../../../OpenXmlSpec.pdf#page=2507).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible positions of endnotes in a document.

**Schema type declarations:** `ST_EdnPos`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `sectEnd`, `docEnd`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-27"></a>

## 2.18.27 — ST_EighthPointMeasure (Measurement in Eighths of a Point)

Source: [Part 4 §2.18.27, printed p. 1718, PDF p. 2507](../../../OpenXmlSpec.pdf#page=2507).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies that its contents will contain a positive whole number, whose contents consist of a measurement in eighths of a point (equivalent to 1/576th of an inch). The contents of this measurement are interpreted based on the context of the parent XML element.

**Schema type declarations:** `ST_EighthPointMeasure`.

**Referenced schema/base types:** `ST_UnsignedDecimalNumber`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-28"></a>

## 2.18.28 — ST_Em (Emphasis Mark Type)

Source: [Part 4 §2.18.28, printed p. 1719, PDF p. 2508](../../../OpenXmlSpec.pdf#page=2508).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies possible types of emphasis marks which may be displayed for each non-space character in a run. This character is rendered above or below the character glyph as specified by enumeration values.

**Schema type declarations:** `ST_Em`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `none`, `dot`, `comma`, `circle`, `underDot`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-29"></a>

## 2.18.29 — ST_FFHelpTextVal (Help Text Value)

Source: [Part 4 §2.18.29, printed p. 1720, PDF p. 2509](../../../OpenXmlSpec.pdf#page=2509).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the format of optional help text which may be associated with the parent form field.

**Schema type declarations:** `ST_FFHelpTextVal`.

**Referenced schema/base types:** `xsd:string`.

**Extracted restrictions:** `maxLength=256`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-30"></a>

## 2.18.30 — ST_FFName (Form Field Name Value)

Source: [Part 4 §2.18.30, printed p. 1721, PDF p. 2510](../../../OpenXmlSpec.pdf#page=2510).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the format of the name which may be associated with the parent form field.

**Schema type declarations:** `ST_FFName`.

**Referenced schema/base types:** `xsd:string`.

**Extracted restrictions:** `maxLength=65`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-31"></a>

## 2.18.31 — ST_FFStatusTextVal (Status Text Value)

Source: [Part 4 §2.18.31, printed p. 1722, PDF p. 2511](../../../OpenXmlSpec.pdf#page=2511).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the format of optional status text which may be associated with the parent form field.

**Schema type declarations:** `ST_FFStatusTextVal`.

**Referenced schema/base types:** `xsd:string`.

**Extracted restrictions:** `maxLength=140`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-32"></a>

## 2.18.32 — ST_FFTextType (Text Box Form Field Type Values)

Source: [Part 4 §2.18.32, printed p. 1723, PDF p. 2512](../../../OpenXmlSpec.pdf#page=2512).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible types of the contents of a text box form field.

**Schema type declarations:** `ST_FFTextType`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `regular`, `number`, `date`, `currentTime`, `currentDate`, `calculated`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-33"></a>

## 2.18.33 — ST_FldCharType (Complex Field Character Type)

Source: [Part 4 §2.18.33, printed p. 1724, PDF p. 2513](../../../OpenXmlSpec.pdf#page=2513).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible values for the type of a single complex field character in the document.

**Schema type declarations:** `ST_FldCharType`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `begin`, `separate`, `end`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-34"></a>

## 2.18.34 — ST_FontFamily (Font Family Value)

Source: [Part 4 §2.18.34, printed p. 1725, PDF p. 2514](../../../OpenXmlSpec.pdf#page=2514).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies possible values for the font family of a font.

**Schema type declarations:** `ST_FontFamily`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `decorative`, `modern`, `roman`, `script`, `swiss`, `auto`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-35"></a>

## 2.18.35 — ST_FrameLayout (Frameset Layout Order)

Source: [Part 4 §2.18.35, printed p. 1726, PDF p. 2515](../../../OpenXmlSpec.pdf#page=2515).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible order in which the frames (and nested framesets) in a frameset may be displayed. When a frameset is created, it can only contain frames which are stacked in one direction:  Vertically (one on top of another)  Horizontally (one next to another)

**Schema type declarations:** `ST_FrameLayout`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `rows`, `cols`, `none`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-36"></a>

## 2.18.36 — ST_FrameScrollbar (Frame Scrollbar Visibility)

Source: [Part 4 §2.18.36, printed p. 1727, PDF p. 2516](../../../OpenXmlSpec.pdf#page=2516).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible settings for when a scrollbar shall be visible for the contents of the current frame.

**Schema type declarations:** `ST_FrameScrollbar`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `on`, `off`, `auto`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-37"></a>

## 2.18.37 — ST_FtnEdn (Footnote or Endnote Type)

Source: [Part 4 §2.18.37, printed p. 1729, PDF p. 2518](../../../OpenXmlSpec.pdf#page=2518).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible types of footnotes and endnotes which may be specified in a WordprocessingML document.

**Schema type declarations:** `ST_FtnEdn`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `normal`, `separator`, `continuationSeparator`, `continuationNotice`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-38"></a>

## 2.18.38 — ST_FtnPos (Footnote Positioning Location)

Source: [Part 4 §2.18.38, printed p. 1731, PDF p. 2520](../../../OpenXmlSpec.pdf#page=2520).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the position of footnotes in the document.

**Schema type declarations:** `ST_FtnPos`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `pageBottom`, `beneathText`, `sectEnd`, `docEnd`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-39"></a>

## 2.18.39 — ST_Guid (128-Bit GUID)

Source: [Part 4 §2.18.39, printed p. 1732, PDF p. 2521](../../../OpenXmlSpec.pdf#page=2521).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies that its values shall be a 128-bit globally unique identifier (GUID) value.

**Schema type declarations:** `ST_Guid`.

**Referenced schema/base types:** `xsd:token`.

**Extracted restrictions:** `pattern=\{[0-9A-F]{8}-[0-9A-F]{4}-[0-9A-F]{4}-[0-9A-F]{4}-[0-9A-F]{12}\}`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-40"></a>

## 2.18.40 — ST_HAnchor (Horizontal Anchor Location)

Source: [Part 4 §2.18.40, printed p. 1733, PDF p. 2522](../../../OpenXmlSpec.pdf#page=2522).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the horizontal position to which the parent object has been anchored in the document. This anchor position shall be used as the base location to determine the final horizontal position of the object in the document.

**Schema type declarations:** `ST_HAnchor`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `text`, `margin`, `page`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-41"></a>

## 2.18.41 — ST_HdrFtr (Header or Footer Type)

Source: [Part 4 §2.18.41, printed p. 1734, PDF p. 2523](../../../OpenXmlSpec.pdf#page=2523).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible types of headers and footers which may be specified for a given header or footer reference in a document. This value determines the page(s) on which the current header or footer shall be displayed.

**Schema type declarations:** `ST_HdrFtr`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `even`, `default`, `first`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-42"></a>

## 2.18.42 — ST_HeightRule (Height Rule)

Source: [Part 4 §2.18.42, printed p. 1735, PDF p. 2524](../../../OpenXmlSpec.pdf#page=2524).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the logic which shall be used to calculate the height of the parent object when it is displayed in the document.

**Schema type declarations:** `ST_HeightRule`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `auto`, `exact`, `atLeast`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-43"></a>

## 2.18.43 — ST_HexColor (Color Value)

Source: [Part 4 §2.18.43, printed p. 1736, PDF p. 2525](../../../OpenXmlSpec.pdf#page=2525).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies that its contents will contain one of the following:  A color values in RRGGBB format (ST_HexColorRGB)  The enumeration value auto (ST_HexColorAuto) The contents of this measurement are interpreted based on the context of the parent XML element.

**Schema type declarations:** `ST_HexColor`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-44"></a>

## 2.18.44 — ST_HexColorAuto (‘Automatic’ Color Value)

Source: [Part 4 §2.18.44, printed p. 1737, PDF p. 2526](../../../OpenXmlSpec.pdf#page=2526).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies that its contents will contain the enumeration value auto. This value shall be used to specify an automatically determined color value, the meaning of which is interpreted based on the context of the parent XML element.

**Schema type declarations:** `ST_HexColorAuto`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `auto`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-45"></a>

## 2.18.45 — ST_HexColorRGB (Hexadecimal Color Value)

Source: [Part 4 §2.18.45, printed p. 1737, PDF p. 2526](../../../OpenXmlSpec.pdf#page=2526).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies that its contents shall contain a color value in RRGGBB hexadecimal format. This specifies that each of the red, green, and blue color values form 0-255 will be encoded as a two-digit hexadecimal number.

**Schema type declarations:** `ST_HexColorRGB`.

**Referenced schema/base types:** `xsd:hexBinary`.

**Extracted restrictions:** `length=3`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-46"></a>

## 2.18.46 — ST_HighlightColor (Text Highlight Colors)

Source: [Part 4 §2.18.46, printed p. 1738, PDF p. 2527](../../../OpenXmlSpec.pdf#page=2527).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible values for highlighting colors which may be applied as a background behind the contents of a text run.

**Schema type declarations:** `ST_HighlightColor`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `black`, `blue`, `cyan`, `green`, `magenta`, `red`, `yellow`, `white`, `darkBlue`, `darkCyan`, `darkGreen`, `darkMagenta`, `darkRed`, `darkYellow`, `darkGray`, `lightGray`, `none`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-47"></a>

## 2.18.47 — ST_Hint (Font Type Hint)

Source: [Part 4 §2.18.47, printed p. 1741, PDF p. 2530](../../../OpenXmlSpec.pdf#page=2530).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Specifies the font type which shall be used to format any ambiguous characters in the current run. There are certain characters which are not explicitly stored in the document, and may be mapped into multiple categories of the four mentioned above. This attribute shall be used to arbitrate that conflict, and determine how ambiguities in this run shall be handled.

**Schema type declarations:** `ST_Hint`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `default`, `eastAsia`, `cs`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-48"></a>

## 2.18.48 — ST_HpsMeasure (Measurement in Half-Points)

Source: [Part 4 §2.18.48, printed p. 1742, PDF p. 2531](../../../OpenXmlSpec.pdf#page=2531).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies that its contents will contain a positive whole number, whose contents consist of a measurement in half-points (equivalent to 1/144th of an inch). The contents of this measurement are interpreted based on the context of the parent XML element.

**Schema type declarations:** `ST_HpsMeasure`.

**Referenced schema/base types:** `ST_UnsignedDecimalNumber`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-49"></a>

## 2.18.49 — ST_InfoTextType (Help or Status Text Type)

Source: [Part 4 §2.18.49, printed p. 1743, PDF p. 2532](../../../OpenXmlSpec.pdf#page=2532).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible values for the type of help or status text which may be associated with a form field.

**Schema type declarations:** `ST_InfoTextType`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `text`, `autoText`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-50"></a>

## 2.18.50 — ST_Jc (Horizontal Alignment Type)

Source: [Part 4 §2.18.50, printed p. 1743, PDF p. 2532](../../../OpenXmlSpec.pdf#page=2532).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies all types of alignment which are available to be applied to objects in a WordprocessingML document.

**Schema type declarations:** `ST_Jc`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `left`, `center`, `right`, `both`, `mediumKashida`, `distribute`, `numTab`, `highKashida`, `lowKashida`, `thaiDistribute`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-51"></a>

## 2.18.51 — ST_Lang (Language Reference)

Source: [Part 4 §2.18.51, printed p. 1747, PDF p. 2536](../../../OpenXmlSpec.pdf#page=2536).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies that its contents will contain one of the following:  A hexadecimal language code (ST_LangCode)  An ISO 639-1 letter code plus a dash plus an ISO 3166-1 alpha-2 letter code (ST_String) The contents of this language are interpreted based on the context of the parent XML element.

**Schema type declarations:** `ST_Lang`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-52"></a>

## 2.18.52 — ST_LangCode (Two Digit Hexadecimal Language Code)

Source: [Part 4 §2.18.52, printed p. 1748, PDF p. 2537](../../../OpenXmlSpec.pdf#page=2537).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies that its contents will contain a two digit hexadecimal language code defined as follows: Language Code Language - Country/Region 1025 Arabic - Saudi Arabia 1026 Bulgarian 1027 Catalan 1028 Chinese - Taiwan 1029 Czech 1030 Danish 1031 German - Germany 1032 Greek 1033 English - United States 1034 Spanish - Spain (Traditional Sort) 1035 Finnish 1036 French - France 1037 Hebrew 1038 Hungarian 1039 Icelandic 1040 Italian - Italy 1041 Japanese 1042 Korean 1043 Dutch - Netherlands 1044 Norwegian (Bokmål) 1045 Polish 1046 Portuguese - Brazil 1047 Rhaeto-Romanic 1048 Romanian 1049 Russian 1050 Croatian 1051 Slovak …

**Schema type declarations:** `ST_LangCode`.

**Referenced schema/base types:** `xsd:hexBinary`.

**Extracted restrictions:** `length=2`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-53"></a>

## 2.18.53 — ST_LevelSuffix (Content Between Numbering Symbol and Paragraph Text)

Source: [Part 4 §2.18.53, printed p. 1755, PDF p. 2544](../../../OpenXmlSpec.pdf#page=2544).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the types of content which shall be possible between a given numbering level's text and the text of every numbered paragraph which references that numbering level.

**Schema type declarations:** `ST_LevelSuffix`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `tab`, `space`, `nothing`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-54"></a>

## 2.18.54 — ST_LineNumberRestart (Line Numbering Restart Position)

Source: [Part 4 §2.18.54, printed p. 1756, PDF p. 2545](../../../OpenXmlSpec.pdf#page=2545).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies when the line numbering in the parent section shall be reset to its restart value. The line numbering increments for each line (even if the line number itself is not displayed) until it reaches the restart point specified by this element.

**Schema type declarations:** `ST_LineNumberRestart`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `newPage`, `newSection`, `continuous`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-55"></a>

## 2.18.55 — ST_LineSpacingRule (Line Spacing Rule)

Source: [Part 4 §2.18.55, printed p. 1757, PDF p. 2546](../../../OpenXmlSpec.pdf#page=2546).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the logic which shall be used to calculate the line spacing of the parent object when it is displayed in the document.

**Schema type declarations:** `ST_LineSpacingRule`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `auto`, `exact`, `atLeast`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-56"></a>

## 2.18.56 — ST_Lock (Locking Types)

Source: [Part 4 §2.18.56, printed p. 1758, PDF p. 2547](../../../OpenXmlSpec.pdf#page=2547).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible set of locking behaviors which may be applied to the contents of the parent structured document tag when the contents of this documents are edited by an application (whether through a user interface or directly).

**Schema type declarations:** `ST_Lock`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `sdtLocked`, `contentLocked`, `unlocked`, `sdtContentLocked`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-57"></a>

## 2.18.57 — ST_LongHexNumber (Four Digit Hexadecimal Number Value)

Source: [Part 4 §2.18.57, printed p. 1759, PDF p. 2548](../../../OpenXmlSpec.pdf#page=2548).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies a number value specified as a four octet (eight digit) hexadecimal number), whose contents are interpreted based on the context of the parent XML element.

**Schema type declarations:** `ST_LongHexNumber`.

**Referenced schema/base types:** `xsd:hexBinary`.

**Extracted restrictions:** `length=4`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-58"></a>

## 2.18.58 — ST_MacroName (Script Subroutine Name Value)

Source: [Part 4 §2.18.58, printed p. 1760, PDF p. 2549](../../../OpenXmlSpec.pdf#page=2549).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies a subroutine in a scripting language which may be executed based on the context of the parent XML element. The language and location of this subroutine may be determined using any method desired by an application.

**Schema type declarations:** `ST_MacroName`.

**Referenced schema/base types:** `xsd:string`.

**Extracted restrictions:** `maxLength=33`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-59"></a>

## 2.18.59 — ST_MailMergeDataType (Mail Merge Data Source Type Values)

Source: [Part 4 §2.18.59, printed p. 1761, PDF p. 2550](../../../OpenXmlSpec.pdf#page=2550).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible values for the types of external data sources to be connected to via the Dynamic Data Exchange (DDE) system (such as a spreadsheet or database), or the alternative method of data access if the Dynamic Data Exchange system is not used. This setting is purely a suggestion of the data source access mechanism which shall be used, and may be ignored in favor of an alternative mechanism if one is present.

**Schema type declarations:** `ST_MailMergeDataType`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `textFile`, `database`, `spreadsheet`, `query`, `odbc`, `native`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-60"></a>

## 2.18.60 — ST_MailMergeDest (Merged Document Destination Types)

Source: [Part 4 §2.18.60, printed p. 1762, PDF p. 2551](../../../OpenXmlSpec.pdf#page=2551).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible results which may be generated when a mail merge is carried out on a given WordprocessingML source document. In other words, this element is used to specify what is to be done with the merged documents that result from populating the fields within a given merged WordprocessingML document with data from the specified external data source.

**Schema type declarations:** `ST_MailMergeDest`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `newDocument`, `printer`, `email`, `fax`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-61"></a>

## 2.18.61 — ST_MailMergeDocType (Source Document Types)

Source: [Part 4 §2.18.61, printed p. 1763, PDF p. 2552](../../../OpenXmlSpec.pdf#page=2552).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple types specifies the possible types for a given WordprocessingML source document.

**Schema type declarations:** `ST_MailMergeDocType`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `catalog`, `envelopes`, `mailingLabels`, `formLetters`, `email`, `fax`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-62"></a>

## 2.18.62 — ST_MailMergeOdsoFMDFieldType (Merge Field Mapping Types)

Source: [Part 4 §2.18.62, printed p. 1764, PDF p. 2553](../../../OpenXmlSpec.pdf#page=2553).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple types specifies the possible types used to indicate if a given mail merge field has been mapped to a column in the given external data source.

**Schema type declarations:** `ST_MailMergeOdsoFMDFieldType`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `null`, `dbColumn`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-63"></a>

## 2.18.63 — ST_MailMergeSourceType (Mail Merge ODSO Data Source Types)

Source: [Part 4 §2.18.63, printed p. 1765, PDF p. 2554](../../../OpenXmlSpec.pdf#page=2554).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the type of external data source to be connected to via as part of the ODSO connection information for this mail merge. This setting is purely a suggestion of the data source type which is being used for this mail merge, and may be ignored in favor of an alternative mechanism if one is present.

**Schema type declarations:** `ST_MailMergeSourceType`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `database`, `addressBook`, `document1`, `document2`, `text`, `email`, `native`, `legacy`, `master`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-64"></a>

## 2.18.64 — ST_Merge (Merged Cell Type)

Source: [Part 4 §2.18.64, printed p. 1767, PDF p. 2556](../../../OpenXmlSpec.pdf#page=2556).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the way in which a cell shall be included in a merged group of cells (horizontally or vertically) within the parent table.

**Schema type declarations:** `ST_Merge`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `continue`, `restart`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-65"></a>

## 2.18.65 — ST_MultiLevelType (Numbering Definition Type)

Source: [Part 4 §2.18.65, printed p. 1770, PDF p. 2559](../../../OpenXmlSpec.pdf#page=2559).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible types of numbering which may be defined by a given abstract numbering type. This information shall only be used by a consumer to determine user interface behaviors for this numbering definition, and shall not be used to limit the behavior of the list (i.e. a list with multiple levels marked as singleLevel shall not be prevented from using levels 2 through 9).

**Schema type declarations:** `ST_MultiLevelType`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `singleLevel`, `multilevel`, `hybridMultilevel`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-66"></a>

## 2.18.66 — ST_NumberFormat (Numbering Format)

Source: [Part 4 §2.18.66, printed p. 1771, PDF p. 2560](../../../OpenXmlSpec.pdf#page=2560).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the numbering format which shall be used for a group of automatically numbered objects,

**Schema type declarations:** `ST_NumberFormat`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `decimal`, `upperRoman`, `lowerRoman`, `upperLetter`, `lowerLetter`, `ordinal`, `cardinalText`, `ordinalText`, `hex`, `chicago`, `ideographDigital`, `japaneseCounting`, `aiueo`, `iroha`, `decimalFullWidth`, `decimalHalfWidth`, `japaneseLegal`, `japaneseDigitalTenThousand`, `decimalEnclosedCircle`, `decimalFullWidth2`, `aiueoFullWidth`, `irohaFullWidth`, `decimalZero`, `bullet`, `ganada`, `chosung`, `decimalEnclosedFullstop`, `decimalEnclosedParen`, `decimalEnclosedCircleChinese`, `ideographEnclosedCircle`, `ideographTraditional`, `ideographZodiac`, `ideographZodiacTraditional`, `taiwaneseCounting`, `ideographLegalTraditional`, `taiwaneseCountingThousand`, `taiwaneseDigital`, `chineseCounting`, `chineseLegalSimplified`, `chineseCountingThousand`, `koreanDigital`, `koreanCounting`, `koreanLegal`, `koreanDigital2`, `vietnameseCounting`, `russianLower`, `russianUpper`, `none`, `numberInDash`, `hebrew1`, `hebrew2`, `arabicAlpha`, `arabicAbjad`, `hindiVowels`, `hindiConsonants`, `hindiNumbers`, `hindiCounting`, `thaiLetters`, `thaiNumbers`, `thaiCounting`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-67"></a>

## 2.18.67 — ST_OnOff (On/Off Value)

Source: [Part 4 §2.18.67, printed p. 1779, PDF p. 2568](../../../OpenXmlSpec.pdf#page=2568).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies a set of values for any binary (on or off) property defined in a WordprocessingML document. A value of on, 1, or true specifies that the property shall be turned on. This is the default value for this attribute, and is implied when the parent element is present, but this attribute is omitted. A value of off, 0, or false specifies that the property shall be explicitly turned off. This simple type's contents are a restriction of the XML Schema string datatype. The following are possible enumeration values for this type: Enumeration Value Description 0 (False) …

**Schema type declarations:** `ST_OnOff`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `true`, `false`, `on`, `off`, `0`, `1`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-68"></a>

## 2.18.68 — ST_PageBorderDisplay (Page Border Display Options)

Source: [Part 4 §2.18.68, printed p. 1782, PDF p. 2571](../../../OpenXmlSpec.pdf#page=2571).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the pages in the parent section on which the page border shall be printed.

**Schema type declarations:** `ST_PageBorderDisplay`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `allPages`, `firstPage`, `notFirstPage`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-69"></a>

## 2.18.69 — ST_PageBorderOffset (Page Border Positioning Base)

Source: [Part 4 §2.18.69, printed p. 1783, PDF p. 2572](../../../OpenXmlSpec.pdf#page=2572).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies how the relative positioning of the page borders shall be calculated. If the value of this attribute is text, then the space attribute on each page border shall be interpreted as the distance from the text margins that shall be left before the page border.

**Schema type declarations:** `ST_PageBorderOffset`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `page`, `text`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-70"></a>

## 2.18.70 — ST_PageBorderZOrder (Page Border Z-Order)

Source: [Part 4 §2.18.70, printed p. 1784, PDF p. 2573](../../../OpenXmlSpec.pdf#page=2573).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies whether the page border is positioned above or below intersecting texts and objects in this document.

**Schema type declarations:** `ST_PageBorderZOrder`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `front`, `back`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-71"></a>

## 2.18.71 — ST_PageOrientation (Page Orientation)

Source: [Part 4 §2.18.71, printed p. 1785, PDF p. 2574](../../../OpenXmlSpec.pdf#page=2574).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the orientation of all pages in the parent section. This information is used to determine the actual paper size to use when printing the file.

**Schema type declarations:** `ST_PageOrientation`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `portrait`, `landscape`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-72"></a>

## 2.18.72 — ST_Panose (Panose-1 Number)

Source: [Part 4 §2.18.72, printed p. 1786, PDF p. 2575](../../../OpenXmlSpec.pdf#page=2575).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies a number consisting of 10 hexadecimal digits which defines the Panose-1 classification number a font.

**Schema type declarations:** `ST_Panose`.

**Referenced schema/base types:** `xsd:hexBinary`.

**Extracted restrictions:** `length=10`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-73"></a>

## 2.18.73 — ST_Pitch (Font Pitch Value)

Source: [Part 4 §2.18.73, printed p. 1787, PDF p. 2576](../../../OpenXmlSpec.pdf#page=2576).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible values for the font pitch of a font.

**Schema type declarations:** `ST_Pitch`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `fixed`, `variable`, `default`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-74"></a>

## 2.18.74 — ST_PixelsMeasure (Measurement in Pixels)

Source: [Part 4 §2.18.74, printed p. 1787, PDF p. 2576](../../../OpenXmlSpec.pdf#page=2576).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies that its contents will contain a positive whole number, whose contents consist of a measurement in pixels. The contents of this measurement are interpreted based on the context of the parent XML element.

**Schema type declarations:** `ST_PixelsMeasure`.

**Referenced schema/base types:** `ST_UnsignedDecimalNumber`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-75"></a>

## 2.18.75 — ST_PointMeasure (Measurement in Points)

Source: [Part 4 §2.18.75, printed p. 1788, PDF p. 2577](../../../OpenXmlSpec.pdf#page=2577).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies that its contents will contain a positive whole number, whose contents consist of a measurement in points (equivalent to 1/72nd of an inch). The contents of this measurement are interpreted based on the context of the parent XML element.

**Schema type declarations:** `ST_PointMeasure`.

**Referenced schema/base types:** `ST_UnsignedDecimalNumber`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-76"></a>

## 2.18.76 — ST_Proof (Proofing State Values)

Source: [Part 4 §2.18.76, printed p. 1788, PDF p. 2577](../../../OpenXmlSpec.pdf#page=2577).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the values which may be used to indicate the status of a given hosting application's grammar and spell checking when a given WordprocessingML document was last saved.

**Schema type declarations:** `ST_Proof`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `clean`, `dirty`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-77"></a>

## 2.18.77 — ST_ProofErr (Proofing Error Type)

Source: [Part 4 §2.18.77, printed p. 1789, PDF p. 2578](../../../OpenXmlSpec.pdf#page=2578).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible values for the types of proofing error markers which can appear in the contents of a WordprocessingML document to indicate the last known state of any spell- and grammar-checking performed on the contents of this document.

**Schema type declarations:** `ST_ProofErr`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `spellStart`, `spellEnd`, `gramStart`, `gramEnd`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-78"></a>

## 2.18.78 — ST_PTabAlignment (Absolute Position Tab Alignment)

Source: [Part 4 §2.18.78, printed p. 1791, PDF p. 2580](../../../OpenXmlSpec.pdf#page=2580).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the alignment of an absolutely positioned tab character in a document. This alignment value determines the position on the line to which this absolute tab shall advance, as well as the alignment of the text entered after the alignment tab character position.

**Schema type declarations:** `ST_PTabAlignment`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `left`, `center`, `right`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-79"></a>

## 2.18.79 — ST_PTabLeader (Absolute Position Tab Leader Character)

Source: [Part 4 §2.18.79, printed p. 1792, PDF p. 2581](../../../OpenXmlSpec.pdf#page=2581).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the characters which may be used to fill in the space created by a positional tab. This character shall be repeated as required to completely fill the tab spacing generated by the positional tab character.

**Schema type declarations:** `ST_PTabLeader`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `none`, `dot`, `hyphen`, `underscore`, `middleDot`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-80"></a>

## 2.18.80 — ST_PTabRelativeTo (Absolute Position Tab Positioning Base)

Source: [Part 4 §2.18.80, printed p. 1793, PDF p. 2582](../../../OpenXmlSpec.pdf#page=2582).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Specifies the possible extents which may be used to calculate the absolute positioning of this positional tab character.

**Schema type declarations:** `ST_PTabRelativeTo`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `margin`, `indent`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-81"></a>

## 2.18.81 — ST_RestartNumber (Footnote/Endnote Numbering Restart Locations)

Source: [Part 4 §2.18.81, printed p. 1794, PDF p. 2583](../../../OpenXmlSpec.pdf#page=2583).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible values for when the automatic numbering of footnotes or endnotes shall be restarted.

**Schema type declarations:** `ST_RestartNumber`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `continuous`, `eachSect`, `eachPage`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-82"></a>

## 2.18.82 — ST_RubyAlign (Phonetic Guide Text Alignment)

Source: [Part 4 §2.18.82, printed p. 1795, PDF p. 2584](../../../OpenXmlSpec.pdf#page=2584).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible alignment settings which may be used to determine the placement of phonetic guide text with respect to the base text when this phonetic guide is displayed.

**Schema type declarations:** `ST_RubyAlign`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `center`, `distributeLetter`, `distributeSpace`, `left`, `right`, `rightVertical`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-83"></a>

## 2.18.83 — ST_SdtDateMappingType (Date Storage Format Types)

Source: [Part 4 §2.18.83, printed p. 1798, PDF p. 2587](../../../OpenXmlSpec.pdf#page=2587).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies then possible types of translations which may be performed on the displayed date in a date picker structured document tag when the current contents are saved into the associated custom XML data via the dataBinding element (§2.5.2.6).

**Schema type declarations:** `ST_SdtDateMappingType`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `text`, `date`, `dateTime`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-84"></a>

## 2.18.84 — ST_SectionMark (Section Type)

Source: [Part 4 §2.18.84, printed p. 1799, PDF p. 2588](../../../OpenXmlSpec.pdf#page=2588).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Specifies the type of the current section.

**Schema type declarations:** `ST_SectionMark`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `nextPage`, `nextColumn`, `continuous`, `evenPage`, `oddPage`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-85"></a>

## 2.18.85 — ST_Shd (Shading Patterns)

Source: [Part 4 §2.18.85, printed p. 1800, PDF p. 2589](../../../OpenXmlSpec.pdf#page=2589).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the pattern which shall be used to lay the pattern color over the background color for a shading. This pattern consists of a mask which is applied over the background shading color to get the locations where the pattern color should be shown. Each of these possible masks are shown in the enumeration values located below. In each example, black has been used as the fill color, and white has been used as the pattern color.

**Schema type declarations:** `ST_Shd`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `nil`, `clear`, `solid`, `horzStripe`, `vertStripe`, `reverseDiagStripe`, `diagStripe`, `horzCross`, `diagCross`, `thinHorzStripe`, `thinVertStripe`, `thinReverseDiagStripe`, `thinDiagStripe`, `thinHorzCross`, `thinDiagCross`, `pct5`, `pct10`, `pct12`, `pct15`, `pct20`, `pct25`, `pct30`, `pct35`, `pct37`, `pct40`, `pct45`, `pct50`, `pct55`, `pct60`, `pct62`, `pct65`, `pct70`, `pct75`, `pct80`, `pct85`, `pct87`, `pct90`, `pct95`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-86"></a>

## 2.18.86 — ST_ShortHexNumber (Two Digit Hexadecimal Number Value)

Source: [Part 4 §2.18.86, printed p. 1808, PDF p. 2597](../../../OpenXmlSpec.pdf#page=2597).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies a number value specified as a two octet hexadecimal number), whose contents are interpreted based on the context of the parent XML element.

**Schema type declarations:** `ST_ShortHexNumber`.

**Referenced schema/base types:** `xsd:hexBinary`.

**Extracted restrictions:** `length=2`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-87"></a>

## 2.18.87 — ST_SignedHpsMeasure (Signed Measurement in Half-Points)

Source: [Part 4 §2.18.87, printed p. 1809, PDF p. 2598](../../../OpenXmlSpec.pdf#page=2598).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies that its contents will contain a positive or negative whole number, whose contents consist of a measurement in half-points (equivalent to 1/144th of an inch). The contents of this measurement are interpreted based on the context of the parent XML element.

**Schema type declarations:** `ST_SignedHpsMeasure`.

**Referenced schema/base types:** `xsd:integer`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-88"></a>

## 2.18.88 — ST_SignedTwipsMeasure (Signed Measurement in Twentieths of a Point)

Source: [Part 4 §2.18.88, printed p. 1809, PDF p. 2598](../../../OpenXmlSpec.pdf#page=2598).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies that its contents will contain a positive or negative whole number, whose contents consist of a measurement in twentieths of a point (equivalent to 1/1440th of an inch). The contents of this measurement are interpreted based on the context of the parent XML element.

**Schema type declarations:** `ST_SignedTwipsMeasure`.

**Referenced schema/base types:** `xsd:integer`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-89"></a>

## 2.18.89 — ST_String (String)

Source: [Part 4 §2.18.89, printed p. 1810, PDF p. 2599](../../../OpenXmlSpec.pdf#page=2599).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies that its contents will contain a string. The contents of this string are interpreted based on the context of the parent XML element.

**Schema type declarations:** `ST_String`.

**Referenced schema/base types:** `xsd:string`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-90"></a>

## 2.18.90 — ST_StyleType (Style Types)

Source: [Part 4 §2.18.90, printed p. 1812, PDF p. 2601](../../../OpenXmlSpec.pdf#page=2601).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible values for the types of style definitions defined within a WordprocessingML document. WordprocessingML supports six types of style definitions:  Paragraph styles  Character styles  Table styles  Numbering styles  Linked styles (paragraph + character)  Default paragraph + character properties Each of the first four types corresponds to a different value below, and therefore defines the type of the current style.

**Schema type declarations:** `ST_StyleType`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `paragraph`, `character`, `table`, `numbering`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-91"></a>

## 2.18.91 — ST_TabJc (Custom Tab Stop Type)

Source: [Part 4 §2.18.91, printed p. 1813, PDF p. 2602](../../../OpenXmlSpec.pdf#page=2602).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the available types of custom tab stop, which determines the behavior of the tab stop and the alignment which shall be applied to text entered at the current custom tab stop.

**Schema type declarations:** `ST_TabJc`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `clear`, `left`, `center`, `right`, `decimal`, `bar`, `num`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-92"></a>

## 2.18.92 — ST_TabTlc (Custom Tab Stop Leader Character)

Source: [Part 4 §2.18.92, printed p. 1815, PDF p. 2604](../../../OpenXmlSpec.pdf#page=2604).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the characters which may be used to fill in the space created by a tab which ends at this custom tab stop. The chosen character shall be repeated as required to completely fill the tab spacing generated by the tab character.

**Schema type declarations:** `ST_TabTlc`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `none`, `dot`, `hyphen`, `underscore`, `heavy`, `middleDot`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-93"></a>

## 2.18.93 — ST_TargetScreenSz (Target Screen Sizes for Generated Web Pages)

Source: [Part 4 §2.18.93, printed p. 1817, PDF p. 2606](../../../OpenXmlSpec.pdf#page=2606).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies possible ideal minimum target screen sizes (width by height, specified in pixels) for which web pages generated may be optimized when saving this document as a web page.

**Schema type declarations:** `ST_TargetScreenSz`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `544x376`, `640x480`, `720x512`, `800x600`, `1024x768`, `1152x882`, `1152x900`, `1280x1024`, `1600x1200`, `1800x1440`, `1920x1200`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-94"></a>

## 2.18.94 — ST_TblLayoutType (Table Layout Type)

Source: [Part 4 §2.18.94, printed p. 1818, PDF p. 2607](../../../OpenXmlSpec.pdf#page=2607).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type defines the possible types of layout algorithms which may be used to lay out a table within a WordprocessingML document. These algorithms are defined in the following paragraphs (noting, of course, that implementations are free to implement more efficient versions of each). Fixed Width Table Layout - This method of table layout uses the preferred widths on the table items to generate the final sizing of the table, but does not change that size regardless of the contents of each table cell, hence the table is fixed width. [Guidance: Although an application may choose to use a …

**Schema type declarations:** `ST_TblLayoutType`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `fixed`, `autofit`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-95"></a>

## 2.18.95 — ST_TblOverlap (Table Overlap Setting)

Source: [Part 4 §2.18.95, printed p. 1822, PDF p. 2611](../../../OpenXmlSpec.pdf#page=2611).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type contains the possible settings for a floating table which shall be used to determine if the table can overlap with other floating tables when displayed in the document.

**Schema type declarations:** `ST_TblOverlap`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `never`, `overlap`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-96"></a>

## 2.18.96 — ST_TblStyleOverrideType (Conditional Table Style Formatting Types)

Source: [Part 4 §2.18.96, printed p. 1824, PDF p. 2613](../../../OpenXmlSpec.pdf#page=2613).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies possible values for the sections of the table to which the current conditional formatting properties shall be applied when this table style is used.

**Schema type declarations:** `ST_TblStyleOverrideType`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `wholeTable`, `firstRow`, `lastRow`, `firstCol`, `lastCol`, `band1Vert`, `band2Vert`, `band1Horz`, `band2Horz`, `neCell`, `nwCell`, `seCell`, `swCell`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-97"></a>

## 2.18.97 — ST_TblWidth (Table Width Units)

Source: [Part 4 §2.18.97, printed p. 1825, PDF p. 2614](../../../OpenXmlSpec.pdf#page=2614).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible values for the units of the width property being defined by a specific table width property. These properties are used to define various properties of a table, including: cell spacing, preferred width, and table margins.

**Schema type declarations:** `ST_TblWidth`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `nil`, `pct`, `dxa`, `auto`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-98"></a>

## 2.18.98 — ST_TextAlignment (Vertical Text Alignment Types)

Source: [Part 4 §2.18.98, printed p. 1827, PDF p. 2616](../../../OpenXmlSpec.pdf#page=2616).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the type of vertical alignment which shall be used to align the characters on each line in the parent object.

**Schema type declarations:** `ST_TextAlignment`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `top`, `center`, `baseline`, `bottom`, `auto`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-99"></a>

## 2.18.99 — ST_TextboxTightWrap (Lines To Tight Wrap Within Text Box)

Source: [Part 4 §2.18.99, printed p. 1828, PDF p. 2617](../../../OpenXmlSpec.pdf#page=2617).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the lines in the parent paragraph which shall allow the text to be tight wrapped to the paragraph (and not the containing text box) extents when displaying the document.

**Schema type declarations:** `ST_TextboxTightWrap`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `none`, `allLines`, `firstAndLastLine`, `firstLineOnly`, `lastLineOnly`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-100"></a>

## 2.18.100 — ST_TextDirection (Text Flow Direction)

Source: [Part 4 §2.18.100, printed p. 1829, PDF p. 2618](../../../OpenXmlSpec.pdf#page=2618).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the direction of the text flow for the parent object.

**Schema type declarations:** `ST_TextDirection`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `lrTb`, `tbRl`, `btLr`, `lrTbV`, `tbRlV`, `tbLrV`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-101"></a>

## 2.18.101 — ST_TextEffect (Animated Text Effects)

Source: [Part 4 §2.18.101, printed p. 1831, PDF p. 2620](../../../OpenXmlSpec.pdf#page=2620).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the possible types of animated text effect which may be applied to a text run when it is displayed..

**Schema type declarations:** `ST_TextEffect`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `blinkBackground`, `lights`, `antsBlack`, `antsRed`, `shimmer`, `sparkle`, `none`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-102"></a>

## 2.18.102 — ST_TextScale (Text Expansion/Compression Percentage)

Source: [Part 4 §2.18.102, printed p. 1832, PDF p. 2621](../../../OpenXmlSpec.pdf#page=2621).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies that the percentage by which the contents of a run shall be expanded or compressed with respect to its normal (100%) character width, with a minimum width of 1% and maximum width of 600%.

**Schema type declarations:** `ST_TextScale`.

**Referenced schema/base types:** `xsd:integer`.

**Extracted restrictions:** `minInclusive=0`; `maxInclusive=600`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-103"></a>

## 2.18.103 — ST_Theme (Theme Font)

Source: [Part 4 §2.18.103, printed p. 1833, PDF p. 2622](../../../OpenXmlSpec.pdf#page=2622).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies a theme font type which may be referenced as a theme font within the parent run properties. This theme font is a reference to one of the predefined theme fonts, located in the document's Theme part,which allows for font information to be set centrally in the document.

**Schema type declarations:** `ST_Theme`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `majorEastAsia`, `majorBidi`, `majorAscii`, `majorHAnsi`, `minorEastAsia`, `minorBidi`, `minorAscii`, `minorHAnsi`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-104"></a>

## 2.18.104 — ST_ThemeColor (Theme Color)

Source: [Part 4 §2.18.104, printed p. 1834, PDF p. 2623](../../../OpenXmlSpec.pdf#page=2623).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies a theme color to be applied to the current object. The specified theme color is a reference to one of the predefined theme colors, located in the document's Theme part, which allows color information to be set centrally in the document.

**Schema type declarations:** `ST_ThemeColor`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `dark1`, `light1`, `dark2`, `light2`, `accent1`, `accent2`, `accent3`, `accent4`, `accent5`, `accent6`, `hyperlink`, `followedHyperlink`, `none`, `background1`, `text1`, `background2`, `text2`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-105"></a>

## 2.18.105 — ST_TwipsMeasure (Measurement in Twentieths of a Point)

Source: [Part 4 §2.18.105, printed p. 1836, PDF p. 2625](../../../OpenXmlSpec.pdf#page=2625).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies that its contents will contain a positive whole number, whose contents consist of a measurement in twentieths of a point (equivalent to 1/1440th of an inch). The contents of this measurement are interpreted based on the context of the parent XML element.

**Schema type declarations:** `ST_TwipsMeasure`.

**Referenced schema/base types:** `ST_UnsignedDecimalNumber`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-106"></a>

## 2.18.106 — ST_UcharHexNumber (Two Digit Hexadecimal Number Value)

Source: [Part 4 §2.18.106, printed p. 1837, PDF p. 2626](../../../OpenXmlSpec.pdf#page=2626).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies a number value specified as a two digit (one octet) hexadecimal number), whose contents are interpreted based on the context of the parent XML element.

**Schema type declarations:** `ST_UcharHexNumber`.

**Referenced schema/base types:** `xsd:hexBinary`.

**Extracted restrictions:** `length=1`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-107"></a>

## 2.18.107 — ST_Underline (Underline Patterns)

Source: [Part 4 §2.18.107, printed p. 1838, PDF p. 2627](../../../OpenXmlSpec.pdf#page=2627).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the types of patterns which may be used to create the underline applied beneath the text in a run.

**Schema type declarations:** `ST_Underline`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `single`, `words`, `double`, `thick`, `dotted`, `dottedHeavy`, `dash`, `dashedHeavy`, `dashLong`, `dashLongHeavy`, `dotDash`, `dashDotHeavy`, `dotDotDash`, `dashDotDotHeavy`, `wave`, `wavyHeavy`, `wavyDouble`, `none`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-108"></a>

## 2.18.108 — ST_UnsignedDecimalNumber (Unsigned Decimal Number Value)

Source: [Part 4 §2.18.108, printed p. 1843, PDF p. 2632](../../../OpenXmlSpec.pdf#page=2632).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies that its contents will contain a positive whole decimal number, whose contents are interpreted based on the context of the parent XML element.

**Schema type declarations:** `ST_UnsignedDecimalNumber`.

**Referenced schema/base types:** `xsd:unsignedLong`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-109"></a>

## 2.18.109 — ST_VAnchor (Vertical Anchor Location)

Source: [Part 4 §2.18.109, printed p. 1843, PDF p. 2632](../../../OpenXmlSpec.pdf#page=2632).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the vertical position to which the parent object has been anchored in the document. This anchor position shall be used as the base location to determine the final vertical position of the object in the document.

**Schema type declarations:** `ST_VAnchor`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `text`, `margin`, `page`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-110"></a>

## 2.18.110 — ST_VerticalAlignRun (Vertical Positioning Location)

Source: [Part 4 §2.18.110, printed p. 1844, PDF p. 2633](../../../OpenXmlSpec.pdf#page=2633).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies possible values for the alignment of the contents of this run in relation to the default appearance of the run's text. This allows the text to be repositioned as subscript or superscript without altering the font size of the run properties.

**Schema type declarations:** `ST_VerticalAlignRun`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `baseline`, `superscript`, `subscript`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-111"></a>

## 2.18.111 — ST_VerticalJc (Vertical Alignment Type)

Source: [Part 4 §2.18.111, printed p. 1845, PDF p. 2634](../../../OpenXmlSpec.pdf#page=2634).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the vertical alignment for text between the top and bottom margins of the parent container (page or table cell).

**Schema type declarations:** `ST_VerticalJc`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `top`, `center`, `both`, `bottom`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-112"></a>

## 2.18.112 — ST_View (Document View Values)

Source: [Part 4 §2.18.112, printed p. 1847, PDF p. 2636](../../../OpenXmlSpec.pdf#page=2636).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type defines the possible views which may be used to determine how WordprocessingML documents may be rendered when displayed by an application.

**Schema type declarations:** `ST_View`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `none`, `print`, `outline`, `masterPages`, `normal`, `web`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-113"></a>

## 2.18.113 — ST_Wrap (Text Wrapping around Text Frame Type)

Source: [Part 4 §2.18.113, printed p. 1848, PDF p. 2637](../../../OpenXmlSpec.pdf#page=2637).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the type of text wrapping which shall be allowed around a text frame within a document.

**Schema type declarations:** `ST_Wrap`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `auto`, `notBeside`, `around`, `tight`, `through`, `none`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-114"></a>

## 2.18.114 — ST_XAlign (Horizontal Alignment Location)

Source: [Part 4 §2.18.114, printed p. 1850, PDF p. 2639](../../../OpenXmlSpec.pdf#page=2639).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the set of possible relative horizontal positions for the parent floating object. This relative position is specified relative to the horizontal anchor specified by the parent object.

**Schema type declarations:** `ST_XAlign`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `left`, `center`, `right`, `inside`, `outside`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-115"></a>

## 2.18.115 — ST_YAlign (Vertical Alignment Location)

Source: [Part 4 §2.18.115, printed p. 1851, PDF p. 2640](../../../OpenXmlSpec.pdf#page=2640).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the set of possible relative vertical positions for the parent floating object. This relative position is specified relative to the vertical anchor specified by the parent object.

**Schema type declarations:** `ST_YAlign`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `inline`, `top`, `center`, `bottom`, `inside`, `outside`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-18-116"></a>

## 2.18.116 — ST_Zoom (Magnification Preset Values)

Source: [Part 4 §2.18.116, printed p. 1853, PDF p. 2642](../../../OpenXmlSpec.pdf#page=2642).

**Kind:** simple type. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This simple type specifies the type of magnification settings which may be applied to a given document on open.

**Schema type declarations:** `ST_Zoom`.

**Referenced schema/base types:** `xsd:string`.

**Enumerated lexical values:** `none`, `fullPage`, `bestFit`, `textFit`.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
