# Word OpenXML implementation reference

Start with [the implementation roadmap](IMPLEMENTATION-ROADMAP.md). Use the catalogs below when implementing an individual element or property.

Concrete delivery plans: [overall implementation plan](../superpowers/plans/2026-11-09-word-layout-delivery-plan.md)
and [Phase 1 task plan: formatting resolution](../superpowers/plans/2026-11-09-word-layout-phase-1-formatting.md).

## Source and coverage

- Source: [OpenXmlSpec.pdf](../../OpenXmlSpec.pdf), **ECMA-376 first edition, December 2006**, a 6,045-page compilation of Parts 1–5.
- Complete Part 4 WordprocessingML chapter catalog: **993 sections**, comprising **738 element entries**, **116 simple types**, and **139 structural/field/topic sections**, organized into **51 family files**.
- **262 distinct complex schema type names** extracted from the chapter's schema fragments; see [the complex-type index](COMPLEX-TYPES.md).
- WordprocessingML reference source range: Part 4 printed pp. 26–1854, one-based PDF pp. 815–2643; its table of contents occupies PDF pp. 794–815.
- The chapter heading and informational §2.1 table of contents are not implementation entries; all 993 substantive entries listed beneath them are covered.
- Every chapter entry has a source section and PDF page link. Repeated local names such as `pPr`, `rPr`, `top`, and `left` are kept separate by section/context.
- Element descriptions and local attribute/type declarations were extracted from the PDF. Tables are navigation aids, not a replacement for normative prose and XSD validation.
- SDK class candidates were cross-referenced against installed OpenXML SDK 3.0.2 documentation. Later Office namespaces (`w14`, `w15`, etc.) and modern ISO editions require additional references; they are outside this 2006 source.
- The PDF says some schema annex data is electronic-only. This reference cannot reconstruct XSD files that are not embedded in the supplied PDF.
- Current-support notes are based on source inspection, not execution. No application, build, or test suite was run.

## Catalogs

| Section | Family | Entries in file |
|---|---|---|
| 2.2 | [Main Document Story](reference/2-2-main-document-story.md) | 4 |
| 2.3 | [Paragraphs and Rich Formatting](reference/2-3-paragraphs-and-rich-formatting.md) | 1 |
| 2.3.1 | [Paragraphs](reference/2-3-1-paragraphs.md) | 46 |
| 2.3.2 | [Run](reference/2-3-2-run.md) | 43 |
| 2.3.3 | [Run Content](reference/2-3-3-run-content.md) | 34 |
| 2.4 | [Tables](reference/2-4-tables.md) | 84 |
| 2.5 | [Custom Markup](reference/2-5-custom-markup.md) | 1 |
| 2.5.1 | [Custom XML and Smart Tags](reference/2-5-1-custom-xml-and-smart-tags.md) | 11 |
| 2.5.2 | [Structured Document Tags](reference/2-5-2-structured-document-tags.md) | 43 |
| 2.6 | [Sections](reference/2-6-sections.md) | 24 |
| 2.7 | [Styles](reference/2-7-styles.md) | 3 |
| 2.7.1 | [Style Inheritance](reference/2-7-1-style-inheritance.md) | 1 |
| 2.7.2 | [Style Hierarchy](reference/2-7-2-style-hierarchy.md) | 1 |
| 2.7.3 | [General Style Properties](reference/2-7-3-general-style-properties.md) | 21 |
| 2.7.4 | [Document Defaults](reference/2-7-4-document-defaults.md) | 6 |
| 2.7.5 | [Table Styles](reference/2-7-5-table-styles.md) | 12 |
| 2.7.6 | [Numbering Styles](reference/2-7-6-numbering-styles.md) | 1 |
| 2.7.7 | [Paragraph Styles](reference/2-7-7-paragraph-styles.md) | 3 |
| 2.8 | [Fonts](reference/2-8-fonts.md) | 1 |
| 2.8.1 | [Font Embedding](reference/2-8-1-font-embedding.md) | 1 |
| 2.8.2 | [Elements](reference/2-8-2-elements.md) | 17 |
| 2.9 | [Numbering](reference/2-9-numbering.md) | 32 |
| 2.10 | [Headers and Footers](reference/2-10-headers-and-footers.md) | 7 |
| 2.11 | [Footnotes and Endnotes](reference/2-11-footnotes-and-endnotes.md) | 24 |
| 2.12 | [Glossary Document](reference/2-12-glossary-document.md) | 17 |
| 2.13 | [Annotations](reference/2-13-annotations.md) | 1 |
| 2.13.1 | [Inline Annotations](reference/2-13-1-inline-annotations.md) | 1 |
| 2.13.2 | ["Cross Structure" Annotations](reference/2-13-2-cross-structure-annotations.md) | 1 |
| 2.13.3 | [Property Annotations](reference/2-13-3-property-annotations.md) | 1 |
| 2.13.4 | [Comments](reference/2-13-4-comments.md) | 7 |
| 2.13.5 | [Revisions](reference/2-13-5-revisions.md) | 40 |
| 2.13.6 | [Bookmarks](reference/2-13-6-bookmarks.md) | 3 |
| 2.13.7 | [Range Permissions](reference/2-13-7-range-permissions.md) | 3 |
| 2.13.8 | [Spelling & Grammar](reference/2-13-8-spelling-grammar.md) | 2 |
| 2.14 | [Mail Merge](reference/2-14-mail-merge.md) | 37 |
| 2.15 | [Settings](reference/2-15-settings.md) | 1 |
| 2.15.1 | [Document Settings](reference/2-15-1-document-settings.md) | 96 |
| 2.15.2 | [Web Page Settings](reference/2-15-2-web-page-settings.md) | 45 |
| 2.15.3 | [Compatibility Settings](reference/2-15-3-compatibility-settings.md) | 68 |
| 2.16 | [Fields & Hyperlinks](reference/2-16-fields-hyperlinks.md) | 30 |
| 2.16.1 | [Syntax](reference/2-16-1-syntax.md) | 1 |
| 2.16.2 | [XML representation](reference/2-16-2-xml-representation.md) | 1 |
| 2.16.3 | [Formulas and expressions](reference/2-16-3-formulas-and-expressions.md) | 6 |
| 2.16.4 | [Field formatting](reference/2-16-4-field-formatting.md) | 4 |
| 2.16.5 | [Field definitions](reference/2-16-5-field-definitions.md) | 80 |
| 2.17 | [Miscellaneous Topics](reference/2-17-miscellaneous-topics.md) | 1 |
| 2.17.1 | [Text Box Content](reference/2-17-1-text-box-content.md) | 2 |
| 2.17.2 | [Subdocuments](reference/2-17-2-subdocuments.md) | 2 |
| 2.17.3 | [External Content Import](reference/2-17-3-external-content-import.md) | 4 |
| 2.17.4 | [Roundtripping Alternate Content](reference/2-17-4-roundtripping-alternate-content.md) | 1 |
| 2.18 | [Simple Types](reference/2-18-simple-types.md) | 117 |

## Supporting material

- [Package parts, relationships, units, and namespaces](FOUNDATIONS.md)
- [Shared Word dependencies: drawings, VML, math, bibliography, and relationships](SHARED-DEPENDENCIES.md)
- [Complex schema types](COMPLEX-TYPES.md)
- [Current implementation and limits](CURRENT-SUPPORT.md)

## Using an entry

1. Find the XML name **and its parent context**, not only the SDK class name.
2. Read the linked source, especially omitted-value defaults, inheritance, units, and relationship rules.
3. Classify the behavior: parsing/preservation, formatting resolution, measurement, pagination/placement, or rendering.
4. Add a focused document fixture, implement the shared behavior, and check the fixture before ticking the entry.
5. Record a deliberate unsupported/preservation policy for features that do not belong in a PDF layout engine.

Rendering an element, preserving it, and fully supporting its standard semantics are different completion claims. All checkboxes remain open until verified.
