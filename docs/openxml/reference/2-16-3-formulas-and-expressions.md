# 2.16.3 — Formulas and expressions

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.16.3. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Distinguish field instructions from cached display results. Define an explicit field-update policy; do not execute commands or fetch external data merely because a document contains a field.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.16.3](#s-2-16-3) | Formulas and expressions | topic |
| [2.16.3.1](#s-2-16-3-1) | Constants | topic |
| [2.16.3.2](#s-2-16-3-2) | Bookmarks | topic |
| [2.16.3.3](#s-2-16-3-3) | Operators | topic |
| [2.16.3.4](#s-2-16-3-4) | Functions | topic |
| [2.16.3.5](#s-2-16-3-5) | Table cell references | topic |

<a id="s-2-16-3"></a>

## 2.16.3 — Formulas and expressions

Source: [Part 4 §2.16.3, printed p. 1492, PDF p. 2281](../../../OpenXmlSpec.pdf#page=2281).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

A field instruction can involve a calculation via a formula: formula: expression where expression can be an arbitrary complex arithmetic expression involving constants (§2.16.3.1), bookmarks that refer to expressions (§2.16.3.2), arithmetic and logical operators (§2.16.3.3), functions (§2.16.3.4), values of cells in a table (§2.16.3.5), and fields that result in a single value. expression can contain grouping parentheses to document the default precedence or to override it. All arithmetic terms in an expression are real numbers. Infinities and NaN (Not-a-Number) are not supported.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-3-1"></a>

## 2.16.3.1 — Constants

Source: [Part 4 §2.16.3.1, printed p. 1493, PDF p. 2282](../../../OpenXmlSpec.pdf#page=2282).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

A constant has the following form: constant: number number: whole-number-part [ . ] . fractional-part whole-number-part . fractional-part whole-number-part: series of one or more decimal digits fractional-part: series of one or more decimal digits

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-3-2"></a>

## 2.16.3.2 — Bookmarks

Source: [Part 4 §2.16.3.2, printed p. 1493, PDF p. 2282](../../../OpenXmlSpec.pdf#page=2282).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Any arbitrary piece of text and/or graphics in a WordprocessingML document can be assigned a name, called a bookmark. If a bookmark references text that represents an expression, that bookmark's name can be used as an operand in another expression. If a whole field is bookmarked, its bookmark name can also be used as an operand in an expression.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-3-3"></a>

## 2.16.3.3 — Operators

Source: [Part 4 §2.16.3.3, printed p. 1493, PDF p. 2282](../../../OpenXmlSpec.pdf#page=2282).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

The operators permitted in expression are: Operators Operator Description Precedence - Unary minus highest ^ Powers and roots * Multiplication / Division % Percentage + Addition Operators - Subtraction = Equal to <> Not equal to < Less than lowest <= Less than or equal to > Greater than >= Greater than or equal to Operators in expression having the same precedence associate left-to-right.

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-3-4"></a>

## 2.16.3.4 — Functions

Source: [Part 4 §2.16.3.4, printed p. 1494, PDF p. 2283](../../../OpenXmlSpec.pdf#page=2283).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

A function is a predefined procedure that computes and returns a result. Functions defined below with a parameter list of list accept two or more arguments separated by commas (,) or semicolons (;). As to which separator is permitted, is defined by the document's listSeparator (§2.15.1.56) element. Arguments to functions can be constants, formulas, or bookmark names that refer to constants or formulas. The functions AVERAGE, COUNT, MAX, MIN, PRODUCT, and SUM can also accept references to table cells as arguments. In the context of a table cell, functions taking a list also accept a single argument that designates a …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-3-5"></a>

## 2.16.3.5 — Table cell references

Source: [Part 4 §2.16.3.5, printed p. 1495, PDF p. 2284](../../../OpenXmlSpec.pdf#page=2284).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Items in a WordprocessingML table are organized into rows and columns with the box formed by the intersection of a row and column being called a cell. Cells have names such as A1, A2, B1, B2, and so on, with the letter representing a column and the number representing a row. The cell at the top-left corner of each table is named A1. Column letters are not case-sensitive. A cell reference shall be one of the following:  The name of a cell.  A comma-separated set of cell names.  A cell range where a colon (:) is used …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
