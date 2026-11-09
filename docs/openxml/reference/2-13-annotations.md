# 2.13 — Annotations

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.13. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Choose a display policy for revisions/comments/annotations. Preserve range IDs and crossing boundaries; many range markers are not a nested tree and should not create visible glyphs.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Subfamilies

- [2.13.1 — Inline Annotations](2-13-1-inline-annotations.md)
- [2.13.2 — "Cross Structure" Annotations](2-13-2-cross-structure-annotations.md)
- [2.13.3 — Property Annotations](2-13-3-property-annotations.md)
- [2.13.4 — Comments](2-13-4-comments.md)
- [2.13.5 — Revisions](2-13-5-revisions.md)
- [2.13.6 — Bookmarks](2-13-6-bookmarks.md)
- [2.13.7 — Range Permissions](2-13-7-range-permissions.md)
- [2.13.8 — Spelling & Grammar](2-13-8-spelling-grammar.md)

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.13](#s-2-13) | Annotations | topic |

<a id="s-2-13"></a>

## 2.13 — Annotations

Source: [Part 4 §2.13, printed p. 894, PDF p. 1683](../../../OpenXmlSpec.pdf#page=1683).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Within a WordprocessingML document, annotations refer to various types of supplementary markup which may be stored inside or around a region of text within the document's contents.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
