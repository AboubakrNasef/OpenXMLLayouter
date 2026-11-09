# 2.17.4 — Roundtripping Alternate Content

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.17.4. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Decide whether this section changes visible layout, contributes a content container, or stores metadata/references. Preserve source context and avoid treating every XML node as a visible FlowElement.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.17.4](#s-2-17-4) | Roundtripping Alternate Content | topic |

<a id="s-2-17-4"></a>

## 2.17.4 — Roundtripping Alternate Content

Source: [Part 4 §2.17.4, printed p. 1627, PDF p. 2416](../../../OpenXmlSpec.pdf#page=2416).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Office Open XML defines a mechanism for the storage of content which is not defined by this Office Open XML Standard, for example extensions developed by future software applications which leverage the Open XML formats. This mechanism allows for the storage of a series of alternative representations of content, of which the consuming application should use the first alternative whose requirements are met.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
