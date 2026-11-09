# 2.15 — Settings

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.15. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Classify each setting as layout-affecting, document-behavior, security/preservation, or UI-only. Apply layout-affecting settings early; do not implement editing/printing UI behavior in the PDF renderer.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Subfamilies

- [2.15.1 — Document Settings](2-15-1-document-settings.md)
- [2.15.2 — Web Page Settings](2-15-2-web-page-settings.md)
- [2.15.3 — Compatibility Settings](2-15-3-compatibility-settings.md)

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.15](#s-2-15) | Settings | topic |

<a id="s-2-15"></a>

## 2.15 — Settings

Source: [Part 4 §2.15, printed p. 1104, PDF p. 1893](../../../OpenXmlSpec.pdf#page=1893).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Within a WordprocessingML document, settings specify stored preferences which shall be used when processing the contents of the document. These settings are typically divided into three categories:  Document Settings - settings which influence the appearance and behavior of the current document, as well as store document-level state.  Compatibility Settings - settings which tell applications to perform behaviors which are designed to maintain visual output of previous word processing applications. These settings are for backward compatibility and are all ignorable.  Web Settings - settings which affect how this document shall be handled when it is saved as HTML. …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
