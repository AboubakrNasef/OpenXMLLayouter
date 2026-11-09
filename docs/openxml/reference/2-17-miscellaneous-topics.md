# 2.17 — Miscellaneous Topics

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.17. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Decide whether this section changes visible layout, contributes a content container, or stores metadata/references. Preserve source context and avoid treating every XML node as a visible FlowElement.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Subfamilies

- [2.17.1 — Text Box Content](2-17-1-text-box-content.md)
- [2.17.2 — Subdocuments](2-17-2-subdocuments.md)
- [2.17.3 — External Content Import](2-17-3-external-content-import.md)
- [2.17.4 — Roundtripping Alternate Content](2-17-4-roundtripping-alternate-content.md)

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.17](#s-2-17) | Miscellaneous Topics | topic |

<a id="s-2-17"></a>

## 2.17 — Miscellaneous Topics

Source: [Part 4 §2.17, printed p. 1615, PDF p. 2404](../../../OpenXmlSpec.pdf#page=2404).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This section covers topics not covered elsewhere within the WordprocessingML documentation.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
