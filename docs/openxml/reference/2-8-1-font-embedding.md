# 2.8.1 — Font Embedding

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.8.1. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Resolve relationships and inherited definitions before layout. Preserve IDs and references; detect cycles and missing targets. These definitions normally affect formatting or generated content rather than becoming independent visible blocks.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.8.1](#s-2-8-1) | Font Embedding | topic |

<a id="s-2-8-1"></a>

## 2.8.1 — Font Embedding

Source: [Part 4 §2.8.1, printed p. 737, PDF p. 1526](../../../OpenXmlSpec.pdf#page=1526).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Within a WordprocessingML document, font embedding refers to a process in which the some or all of the fonts used in the current document are included in that document such that it can be guaranteed that they are available for use when the document is subsequently opened. Embedded fonts are stored in an Embedded Font part within the package. When a font is embedded within a WordprocessingML document, it shall be obfuscated to prevent it from being used outside of this document. This obfuscation shall be done using the following algorithm:  Generate a GUID, which will be used and …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
