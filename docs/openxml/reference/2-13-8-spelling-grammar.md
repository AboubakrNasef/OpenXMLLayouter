# 2.13.8 — Spelling & Grammar

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.13.8. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Choose a display policy for revisions/comments/annotations. Preserve range IDs and crossing boundaries; many range markers are not a nested tree and should not create visible glyphs.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.13.8](#s-2-13-8) | Spelling & Grammar | topic |
| [2.13.8.1](#s-2-13-8-1) | proofErr (Proofing Error Anchor) | element |

<a id="s-2-13-8"></a>

## 2.13.8 — Spelling & Grammar

Source: [Part 4 §2.13.8, printed p. 1053, PDF p. 1842](../../../OpenXmlSpec.pdf#page=1842).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

The final type of annotation stored in a WordprocessingML document, spelling and grammar errors are annotations used to specify the locations of existing spelling and grammatical errors within the contents of a document. [Rationale: When a WordprocessingML document is saved, applications may choose to save currently flagged spelling and grammar errors, for two reasons:  In order to increase the performance subsequent loads of the document (as those load operations can rely on the persisted proofing state of the document)  In order to store words which shall not be marked as proofing errors regardless of how they would normally …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-13-8-1"></a>

## 2.13.8.1 — proofErr (Proofing Error Anchor)

Source: [Part 4 §2.13.8.1, printed p. 1054, PDF p. 1843](../../../OpenXmlSpec.pdf#page=1843).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a start or end anchor for a single proofing error within a WordprocessingML document. When proofing errors are stored in a document, their semantics shall be interpreted as follows:  Each proofing error with a type attribute value of spellStart shall be linked with the next error with a type attribute of spellEnd. If one does not exist, then this error should be ignored.  Each proofing error with a type attribute value of spellEnd which was not preceded by an error with a type attribute value of spellStart (that was not previously matched …

**XML:** `w:proofErr`.

**SDK candidates:** `Wordprocessing.ProofError`.

**Schema type declarations:** `CT_ProofErr`.

**Referenced schema/base types:** `ST_ProofErr`.

**Parent contexts:** body (§2.2.2); comment (§2.13.4.2); customXml (§2.5.1.3); customXml (§2.5.1.4); customXml (§2.5.1.5); customXml (§2.5.1.6); deg (§7.1.2.26); del (§2.13.5.12); den (§7.1.2.28); docPartBody (§2.12.6); e (§7.1.2.32); endnote (§2.11.2); fldSimple (§2.16.21); fName (§7.1.2.37); footnote (§2.11.10); ftr (§2.10.3); hdr (§2.10.4); hyperlink (§2.16.24); ins (§2.13.5.20); lim (§7.1.2.52); moveFrom (§2.13.5.21); moveTo (§2.13.5.26); num (§7.1.2.75); oMath (§7.1.2.77); p (§2.3.1.22); rt (§2.3.3.23); rubyBase (§2.3.3.26); sdtContent (§2.5.2.32); sdtContent (§2.5.2.33); sdtContent (§2.5.2.34); sdtContent (§2.5.2.35); smartTag (§2.5.1.9); sub (§7.1.2.112); sup (§7.1.2.114); tbl (§2.4.36); tc (§2.4.62); tr (§2.4.75); txbxContent (§2.17.1.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `type` | `ST_ProofErr` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
