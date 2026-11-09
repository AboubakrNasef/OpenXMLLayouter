# 2.13.7 — Range Permissions

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.13.7. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Choose a display policy for revisions/comments/annotations. Preserve range IDs and crossing boundaries; many range markers are not a nested tree and should not create visible glyphs.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.13.7](#s-2-13-7) | Range Permissions | topic |
| [2.13.7.1](#s-2-13-7-1) | permEnd (Range Permission End) | element |
| [2.13.7.2](#s-2-13-7-2) | permStart (Range Permission Start) | element |

<a id="s-2-13-7"></a>

## 2.13.7 — Range Permissions

Source: [Part 4 §2.13.7, printed p. 1042, PDF p. 1831](../../../OpenXmlSpec.pdf#page=1831).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Range permissions in a WordprocessingML document refer to a special type of bookmark used to control which subset(s) of users may edit a particular region of a document. Range permissions specify the user or set of users which are allowed to edit all content between them whenever the document protection specified by the documentProtection element (§2.15.1.28) is enabled and set to readOnly or comments. Like bookmarks, range permissions are a legacy word processing function which predates the concepts of XML and well-formedness, so they can start and end at any location within a document's contents and therefore must use the …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-7-1"></a>

## 2.13.7.1 — permEnd (Range Permission End)

Source: [Part 4 §2.13.7.1, printed p. 1043, PDF p. 1832](../../../OpenXmlSpec.pdf#page=1832).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the end of a single range permission within a WordprocessingML document. This end marker is matched with the appropriately paired start marker by matching the value of the id attribute from the associated permStart element. If no permStart element exists prior to this element in document order with a matching id attribute value, then this element is ignored and no range permission is present in the document.

**XML:** `w:permEnd`.

**SDK candidates:** `Wordprocessing.PermEnd`.

**Schema type declarations:** `CT_Perm`.

**Referenced schema/base types:** `ST_DisplacedByCustomXml`, `ST_String`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.3); customXml (§2.5.1.4); customXml (§2.5.1.5); customXml (§2.5.1.6); deg (§7.1.2.26); del (§2.13.5.12); den (§7.1.2.28); docPartBody (§2.12.6); e (§7.1.2.32); endnote (§2.11.2); fldSimple (§2.16.21); fName (§7.1.2.37); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); hyperlink (§2.16.24); ins (§2.13.5.20); lim (§7.1.2.52); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); num (§7.1.2.75); oMath (§7.1.2.77); p (§2.3.1.22); rt (§2.3.3.23); rubyBase (§2.3.3.26); sdtContent (§2.5.2.32); sdtContent (§2.5.2.33); sdtContent (§2.5.2.34); sdtContent (§2.5.2.35); smartTag (§2.5.1.9); sub (§7.1.2.112); sup (§7.1.2.114); tbl (§2.4.36); tc (§2.4.62); tr (§2.4.75); txbxContent (§2.17.1.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `id` | `ST_String` | required | — |
| `displacedByCustomXml` | `ST_DisplacedByCustomXml` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-7-2"></a>

## 2.13.7.2 — permStart (Range Permission Start)

Source: [Part 4 §2.13.7.2, printed p. 1046, PDF p. 1835](../../../OpenXmlSpec.pdf#page=1835).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the start of a range permission within a WordprocessingML document. This start marker is matched with the appropriately paired end marker by matching the value of the id attribute from the associated permEnd element. If no permEnd element exists subsequent to this element in document order with a matching id attribute value, then this element is ignored and no range permission is present in the document. If a range permission begins and ends within a single table, it is possible for that permission to cover discontiguous parts of that table which are logically related (e.g. a single …

**XML:** `w:permStart`.

**SDK candidates:** `Wordprocessing.PermStart`.

**Schema type declarations:** `CT_PermStart`.

**Referenced schema/base types:** `CT_Perm`, `ST_DecimalNumber`, `ST_EdGrp`, `ST_String`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.3); customXml (§2.5.1.4); customXml (§2.5.1.5); customXml (§2.5.1.6); deg (§7.1.2.26); del (§2.13.5.12); den (§7.1.2.28); docPartBody (§2.12.6); e (§7.1.2.32); endnote (§2.11.2); fldSimple (§2.16.21); fName (§7.1.2.37); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); hyperlink (§2.16.24); ins (§2.13.5.20); lim (§7.1.2.52); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); num (§7.1.2.75); oMath (§7.1.2.77); p (§2.3.1.22); rt (§2.3.3.23); rubyBase (§2.3.3.26); sdtContent (§2.5.2.32); Parent Elements sdtContent (§2.5.2.33); sdtContent (§2.5.2.34); sdtContent (§2.5.2.35); smartTag (§2.5.1.9); sub (§7.1.2.112); sup (§7.1.2.114); tbl (§2.4.36); tc (§2.4.62); tr (§2.4.75); txbxContent (§2.17.1.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `edGrp` | `ST_EdGrp` | optional | — |
| `ed` | `ST_String` | optional | — |
| `colFirst` | `ST_DecimalNumber` | optional | — |
| `colLast` | `ST_DecimalNumber` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
