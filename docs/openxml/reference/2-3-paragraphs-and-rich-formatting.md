# 2.3 — Paragraphs and Rich Formatting

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.3. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Decide whether this section changes visible layout, contributes a content container, or stores metadata/references. Preserve source context and avoid treating every XML node as a visible FlowElement.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Subfamilies

- [2.3.1 — Paragraphs](2-3-1-paragraphs.md)
- [2.3.2 — Run](2-3-2-run.md)
- [2.3.3 — Run Content](2-3-3-run-content.md)

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.3](#s-2-3) | Paragraphs and Rich Formatting | topic |

<a id="s-2-3"></a>

## 2.3 — Paragraphs and Rich Formatting

Source: [Part 4 §2.3, printed p. 33, PDF p. 822](../../../OpenXmlSpec.pdf#page=822).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

The basis of a WordprocessingML document is its actual text contents. Those text contents can be stored in many contexts (tables, text boxes, etc.), but the most basic form of text contents in WordprocessingML is the paragraph, specified using the p element (§2.3.1.22). Within the paragraph, all rich formatting at the paragraph level is stored within the pPr element (§2.3.1.25; §2.3.1.26).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
