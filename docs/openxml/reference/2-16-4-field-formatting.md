# 2.16.4 — Field formatting

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.16.4. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Distinguish field instructions from cached display results. Define an explicit field-update policy; do not execute commands or fetch external data merely because a document contains a field.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.16.4](#s-2-16-4) | Field formatting | topic |
| [2.16.4.1](#s-2-16-4-1) | Date and time formatting | topic |
| [2.16.4.2](#s-2-16-4-2) | Numeric formatting | topic |
| [2.16.4.3](#s-2-16-4-3) | General formatting | topic |

<a id="s-2-16-4"></a>

## 2.16.4 — Field formatting

Source: [Part 4 §2.16.4, printed p. 1497, PDF p. 2286](../../../OpenXmlSpec.pdf#page=2286).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

The result of a field has a format, either by default or because that field contains a formatting-switch. There are three kinds of field formatting: date and time (§2.16.4.1), numeric (§2.16.4.2), and general (§2.16.4.3).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-4-1"></a>

## 2.16.4.1 — Date and time formatting

Source: [Part 4 §2.16.4.1, printed p. 1497, PDF p. 2286](../../../OpenXmlSpec.pdf#page=2286).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

date-and-time-formatting-switch: \@ [ " ] switch-argument [ " ] A date-and-time-formatting-switch specifies the format of a date or time result.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-4-2"></a>

## 2.16.4.2 — Numeric formatting

Source: [Part 4 §2.16.4.2, printed p. 1499, PDF p. 2288](../../../OpenXmlSpec.pdf#page=2288).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

numeric-formatting-switch: \# [ " ] switch-argument [ " ] A numeric-formatting-switch specifies the format of a numeric result. If the result of a field is not a number, this switch has no effect. Quotation marks are required around switch-argument if it contains white space; otherwise, they are optional. If no numeric-formatting-switch is present, a numeric result is formatted without leading spaces or trailing fractional zeros. If the result is negative, a leading minus sign is present. If the result is a whole number, no radix point is present. A numeric switch-argument is made up of a series of picture items. …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-4-3"></a>

## 2.16.4.3 — General formatting

Source: [Part 4 §2.16.4.3, printed p. 1500, PDF p. 2289](../../../OpenXmlSpec.pdf#page=2289).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

general-formatting-switch: \* [ " ] switch-argument [ " ] A general-formatting-switch specifies a variety of formats for a numeric or text result. If the result type of a field does not correspond to the format specified, this switch has no effect. Quotation marks are required around switch-argument if it contains white space; otherwise, they are optional. A switch-argument is made up of a series of picture items. General Formatting Switch Arguments Switch Argument Description AIUEO Formats a numeric result using hiragana characters in the traditional a-i-u-e-o General Formatting Switch Arguments order.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
