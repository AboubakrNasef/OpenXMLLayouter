# 2.5 — Custom Markup

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.5. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Decide whether this section changes visible layout, contributes a content container, or stores metadata/references. Preserve source context and avoid treating every XML node as a visible FlowElement.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Subfamilies

- [2.5.1 — Custom XML and Smart Tags](2-5-1-custom-xml-and-smart-tags.md)
- [2.5.2 — Structured Document Tags](2-5-2-structured-document-tags.md)

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.5](#s-2-5) | Custom Markup | topic |

<a id="s-2-5"></a>

## 2.5 — Custom Markup

Source: [Part 4 §2.5, printed p. 513, PDF p. 1302](../../../OpenXmlSpec.pdf#page=1302).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Within a WordprocessingML document, it is often necessary for specific documents to contain semantic information beyond the presentation information specified by this Office Open XML Standard.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
