# 2.16.2 — XML representation

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.16.2. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Distinguish field instructions from cached display results. Define an explicit field-update policy; do not execute commands or fetch external data merely because a document contains a field.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.16.2](#s-2-16-2) | XML representation | topic |

<a id="s-2-16-2"></a>

## 2.16.2 — XML representation

Source: [Part 4 §2.16.2, printed p. 1490, PDF p. 2279](../../../OpenXmlSpec.pdf#page=2279).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Fields shall be implemented in XML using either of two approaches:  As a simple field implementation, using the fldSimple element, or  As a complex field implementation, using a set of runs involving the fldChar and instrText elements. For a simple field implementation, only one element, fldSimple, shall be used, in which case, its instr attribute shall contain a field, and the body of the element shall contain the most recently updated field result.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
