# 2.13.4 — Comments

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.13.4. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Choose a display policy for revisions/comments/annotations. Preserve range IDs and crossing boundaries; many range markers are not a nested tree and should not create visible glyphs.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.13.4](#s-2-13-4) | Comments | topic |
| [2.13.4.1](#s-2-13-4-1) | annotationRef (Comment Information Block) | element |
| [2.13.4.2](#s-2-13-4-2) | comment (Comment Content) | element |
| [2.13.4.3](#s-2-13-4-3) | commentRangeEnd (Comment Anchor Range End) | element |
| [2.13.4.4](#s-2-13-4-4) | commentRangeStart (Comment Anchor Range Start) | element |
| [2.13.4.5](#s-2-13-4-5) | commentReference (Comment Content Reference Mark) | element |
| [2.13.4.6](#s-2-13-4-6) | comments (Comments Collection) | element |

<a id="s-2-13-4"></a>

## 2.13.4 — Comments

Source: [Part 4 §2.13.4, printed p. 897, PDF p. 1686](../../../OpenXmlSpec.pdf#page=1686).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Comments describe annotations which are anchored to a region of document content, but which contain an arbitrary amount of block-level content stored in their own separate document stories. Within a WordprocessingML document, comments are stored in a separate Comments part within the document package. A comment in a WordprocessingML document is divided into two components:  The comment anchor (the text on which the comment applies)  The comment content (the contents of the comment) The comment anchor is the cross structure annotation which defines the region of text on which the comment in anchored. The comment content is the …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-4-1"></a>

## 2.13.4.1 — annotationRef (Comment Information Block)

Source: [Part 4 §2.13.4.1, printed p. 899, PDF p. 1688](../../../OpenXmlSpec.pdf#page=1688).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of an annotation reference mark at the current location in the comment. An annotation reference mark is an information block that represents the metadata about the current comment within the document. This annotation reference mark should typically consist of the initials and a unique integer associated with its position in the document, but may be displayed in any desired format. If this element is omitted from a single comment's contents, then an annotation reference mark may be added at the start of the comment in reading order (right in a right-to-left paragraph or left in …

**XML:** `w:annotationRef`.

**SDK candidates:** `Wordprocessing.AnnotationReferenceMark`.

**Schema type declarations:** `CT_Empty`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-4-2"></a>

## 2.13.4.2 — comment (Comment Content)

Source: [Part 4 §2.13.4.2, printed p. 899, PDF p. 1688](../../../OpenXmlSpec.pdf#page=1688).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the content of a single comment stored in the Comments part of a WordprocessingML document. If a comment is not referenced by document content via a matching id attribute on a valid use of the commentReference element (§2.13.4.5), then it may be ignored when loading the document. If more than one comment shares the same value for the id attribute, then only one comment shall be loaded and the others may be ignored.

**XML:** `w:comment`.

**SDK candidates:** `Wordprocessing.Comment`.

**Schema type declarations:** `CT_Comment`.

**Referenced schema/base types:** `CT_TrackChange`, `ST_String`.

**Parent contexts:** comments (§2.13.4.6).

**Child element references:** `altChunk` (§2.17.3.1); `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.6); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `p` (§2.3.1.22); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `sdt` (§2.5.2.30); `tbl` (§2.4.36).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `initials` | `ST_String` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-4-3"></a>

## 2.13.4.3 — commentRangeEnd (Comment Anchor Range End)

Source: [Part 4 §2.13.4.3, printed p. 903, PDF p. 1692](../../../OpenXmlSpec.pdf#page=1692).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the end of the range around which a comment is anchored in the content of the WordprocessingML document. The id attribute on this element shall be used to link the corresponding comment anchor range start element and comment reference. The following restrictions shall be applied to this element:  If this element occurs without a corresponding commentRangeStart element (§2.13.4.4) with a matching id attribute value, then it shall be considered the single anchor point for the associated comment reference.  If this element appears without a corresponding commentReference element (§2.13.4.5) in the current document story with a …

**XML:** `w:commentRangeEnd`.

**SDK candidates:** `Wordprocessing.CommentRangeEnd`.

**Schema type declarations:** `CT_MarkupRange`.

**Referenced schema/base types:** `CT_Markup`, `ST_DisplacedByCustomXml`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.3); customXml (§2.5.1.4); customXml (§2.5.1.5); customXml (§2.5.1.6); deg (§7.1.2.26); del (§2.13.5.12); den (§7.1.2.28); docPartBody (§2.12.6); e (§7.1.2.32); endnote (§2.11.2); fldSimple (§2.16.21); fName (§7.1.2.37); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); hyperlink (§2.16.24); ins (§2.13.5.20); lim (§7.1.2.52); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); num (§7.1.2.75); oMath (§7.1.2.77); p (§2.3.1.22); rt (§2.3.3.23); rubyBase (§2.3.3.26); sdtContent (§2.5.2.32); sdtContent (§2.5.2.33); sdtContent (§2.5.2.34); sdtContent (§2.5.2.35); smartTag (§2.5.1.9); sub (§7.1.2.112); sup (§7.1.2.114); tbl (§2.4.36); tc (§2.4.62); tr (§2.4.75); txbxContent (§2.17.1.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `displacedByCustomXml` | `ST_DisplacedByCustomXml` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-4-4"></a>

## 2.13.4.4 — commentRangeStart (Comment Anchor Range Start)

Source: [Part 4 §2.13.4.4, printed p. 906, PDF p. 1695](../../../OpenXmlSpec.pdf#page=1695).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the start of the range around which a comment is anchored in the content of the WordprocessingML document. The id attribute on this element shall be used to link the corresponding comment anchor range end element and comment reference. The following restrictions shall be applied to this element:  If this element occurs without a corresponding commentRangeEnd element (§2.13.4.3) with a matching id attribute value, then it shall be considered the single anchor point for the associated comment reference.  If this element appears without a corresponding commentReference element (§2.13.4.5) in the current document story with a …

**XML:** `w:commentRangeStart`.

**SDK candidates:** `Wordprocessing.CommentRangeStart`.

**Schema type declarations:** `CT_MarkupRange`.

**Referenced schema/base types:** `CT_Markup`, `ST_DisplacedByCustomXml`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.3); customXml (§2.5.1.4); customXml (§2.5.1.5); customXml (§2.5.1.6); deg (§7.1.2.26); del (§2.13.5.12); den (§7.1.2.28); docPartBody (§2.12.6); e (§7.1.2.32); endnote (§2.11.2); fldSimple (§2.16.21); fName (§7.1.2.37); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); hyperlink (§2.16.24); ins (§2.13.5.20); lim (§7.1.2.52); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); num (§7.1.2.75); oMath (§7.1.2.77); p (§2.3.1.22); rt (§2.3.3.23); rubyBase (§2.3.3.26); sdtContent (§2.5.2.32); sdtContent (§2.5.2.33); sdtContent (§2.5.2.34); sdtContent (§2.5.2.35); smartTag (§2.5.1.9); sub (§7.1.2.112); sup (§7.1.2.114); tbl (§2.4.36); tc (§2.4.62); tr (§2.4.75); txbxContent (§2.17.1.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `displacedByCustomXml` | `ST_DisplacedByCustomXml` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-4-5"></a>

## 2.13.4.5 — commentReference (Comment Content Reference Mark)

Source: [Part 4 §2.13.4.5, printed p. 908, PDF p. 1697](../../../OpenXmlSpec.pdf#page=1697).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a comment content reference mark, which links the comment content (§2.13.4.2) with the contents of a document story. This link is established by matching the comment whose id attribute matches the id attribute on this element. The resulting comment is anchored to the range with comment range elements with the same id attribute values (if present) as follows:  If either or both of the commentRangeStart and commentRangeEnd elements (§2.13.4.4; §2.13.4.3) are present, then the comment reference shall anchor the comment to the resulting range.  If neither element is present, then the comment …

**XML:** `w:commentReference`.

**SDK candidates:** `Wordprocessing.CommentReference`.

**Schema type declarations:** `CT_Markup`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `id` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-4-6"></a>

## 2.13.4.6 — comments (Comments Collection)

Source: [Part 4 §2.13.4.6, printed p. 910, PDF p. 1699](../../../OpenXmlSpec.pdf#page=1699).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies all of the comments defined in the current document. It is the root element of the Comments part of a WordprocessingML document.

**XML:** `w:comments`.

**SDK candidates:** `Wordprocessing.Comments`.

**Schema type declarations:** `CT_Comments`.

**Referenced schema/base types:** `CT_Comment`.

**Parent contexts:** Root element of WordprocessingML Comments part.

**Child element references:** `comment` (§2.13.4.2).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
