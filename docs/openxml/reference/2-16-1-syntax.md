# 2.16.1 — Syntax

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.16.1. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Distinguish field instructions from cached display results. Define an explicit field-update policy; do not execute commands or fetch external data merely because a document contains a field.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.16.1](#s-2-16-1) | Syntax | topic |

<a id="s-2-16-1"></a>

## 2.16.1 — Syntax

Source: [Part 4 §2.16.1, printed p. 1487, PDF p. 2276](../../../OpenXmlSpec.pdf#page=2276).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

The general syntax of a field is as follows: field: field-type [ instruction ] field-type: date-and-time document-automation document-information equations-and-formulas index-and-tables links-and-references mail-merge numbering user-information form-field date-and-time: CREATEDATE | DATE | EDITTIME | PRINTDATE | SAVEDATE | TIME document-automation: COMPARE | DOCVARIABLE | GOTOBUTTON | IF | MACROBUTTON | PRINT document-information: AUTHOR | COMMENTS | DOCPROPERTY | FILENAME | FILESIZE | INFO | KEYWORDS | LASTSAVEDBY | NUMCHARS | NUMPAGES | NUMWORDS | SUBJECT | TEMPLATE | TITLE equations-and-formulas: = formula | ADVANCE | EQ | SYMBOL index-and-tables: INDEX | RD | TA | TC | TOA | TOC | XE …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
