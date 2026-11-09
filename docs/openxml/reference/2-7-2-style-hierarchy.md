# 2.7.2 — Style Hierarchy

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.7.2. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Resolve relationships and inherited definitions before layout. Preserve IDs and references; detect cycles and missing targets. These definitions normally affect formatting or generated content rather than becoming independent visible blocks.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.7.2](#s-2-7-2) | Style Hierarchy | topic |

<a id="s-2-7-2"></a>

## 2.7.2 — Style Hierarchy

Source: [Part 4 §2.7.2, printed p. 661, PDF p. 1450](../../../OpenXmlSpec.pdf#page=1450).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

With the various flavors of styles available (see each of the subclauses below), multiple style types can be applied to the same content within a file, which means that properties must be applied in a specific deterministic order. As with inheritance, the resulting formatting properties set by one type can be unchanged, removed, or altered by following types. The following table illustrates the order of application of these defaults, and which properties are impacted by each: This process can be described as follows:  First, the document defaults are applied to all runs and paragraphs in the document.  Next, …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
