# 2.13.3 — Property Annotations

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.13.3. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Choose a display policy for revisions/comments/annotations. Preserve range IDs and crossing boundaries; many range markers are not a nested tree and should not create visible glyphs.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.13.3](#s-2-13-3) | Property Annotations | topic |

<a id="s-2-13-3"></a>

## 2.13.3 — Property Annotations

Source: [Part 4 §2.13.3, printed p. 896, PDF p. 1685](../../../OpenXmlSpec.pdf#page=1685).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Property annotations describe the class of annotations which are stored as a property on an object

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
