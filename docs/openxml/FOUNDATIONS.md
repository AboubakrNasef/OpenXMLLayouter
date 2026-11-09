# Foundations: parts, types, and coordinates

[Reference home](README.md) · [Roadmap](IMPLEMENTATION-ROADMAP.md)

Sources: Part 1 §§11–11.3 ([PDF p. 36 onward](../../OpenXmlSpec.pdf#page=36)),
Part 2 Open Packaging Conventions, Part 3 §2
([WordprocessingML primer, PDF p. 323](../../OpenXmlSpec.pdf#page=323)),
and Part 4 §1.1 ([root-part summary, PDF p. 790](../../OpenXmlSpec.pdf#page=790)).

## What “type” means here

| Kind | Example | Implementation role |
|---|---|---|
| Package part | Main document, styles, numbering, header | Load through package relationships; preserve part ownership. |
| XML element | `w:p`, `w:r`, `w:t` | Parse with namespace and parent context. |
| Complex schema type | `CT_P`, `CT_R`, `CT_Ind` | Defines structure/attributes; not necessarily a visible node. |
| Simple schema type | `ST_OnOff`, `ST_TwipsMeasure` | Validate and interpret a lexical value. |
| SDK class | `Paragraph`, `Text`, `Indentation` | Library representation of markup; several classes can serialize the same name in different contexts. |
| Flow model node | `ParagraphElement`, `TextElement`, fragment | Represents resolved content or measured output for layout/rendering. |

The element catalog is exhaustive for the supplied Part 4 WordprocessingML
chapter. Schema-fragment attributes do not expand all inherited definitions or
electronic-only annex files.

## WordprocessingML parts in the source

| Part / story | Root or payload | First implementation responsibility |
|---|---|---|
| Main document | `w:document` / `w:body` | Parse body content in order and retain section boundaries. |
| Styles | `w:styles` | Resolve defaults, styles, inheritance, and links. |
| Numbering definitions | `w:numbering` | Resolve lists, levels, instances, and generated labels. |
| Document settings | `w:settings` | Read layout settings before measuring content. |
| Font table | `w:fonts` | Resolve font information and embedded-font relationships where supported. |
| Header | `w:hdr` | Collect a separate story and select it per section/page. |
| Footer | `w:ftr` | Collect and place a separate story. |
| Footnotes | `w:footnotes` | Resolve references, separators, numbering, and page placement. |
| Endnotes | `w:endnotes` | Resolve references and endnote placement rules. |
| Comments | `w:comments` | Pair references/ranges and choose a PDF display policy. |
| Glossary document | `w:glossaryDocument` | Preserve building blocks; do not automatically append them to the main story. |
| Web settings | `w:webSettings` | Preserve web-specific settings; classify relevance to PDF. |
| Mail-merge recipient data | `w:recipients` | Preserve or implement an explicitly requested merge operation. |
| Alternative format import | Payload format depends on relationship | Convert/import deliberately or reject; not an ordinary paragraph. |
| Theme, images, embedded fonts, objects, custom XML, properties | Shared parts / binary data | Resolve using the relationship owner; see shared dependencies. |

Filenames such as `word/document.xml` are common package paths, not a substitute
for following relationships. An `r:id` is resolved against the relationships of
the part containing the reference, including headers/footers and other stories.

## Namespaces encountered in Word files

| Prefix convention | Namespace / purpose |
|---|---|
| `w` | `http://schemas.openxmlformats.org/wordprocessingml/2006/main` |
| `r` | `http://schemas.openxmlformats.org/officeDocument/2006/relationships` |
| `wp` | `http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing` |
| `a` | `http://schemas.openxmlformats.org/drawingml/2006/main` |
| `pic` | `http://schemas.openxmlformats.org/drawingml/2006/picture` |
| `m` | `http://schemas.openxmlformats.org/officeDocument/2006/math` |
| `v` | `urn:schemas-microsoft-com:vml` |
| `w10` | `urn:schemas-microsoft-com:office:word` (legacy Word/VML integration) |
| `mc` | `http://schemas.openxmlformats.org/markup-compatibility/2006` |

Prefixes are aliases; match namespace URIs and local names. This source predates
later Office extensions and modern Strict namespace rules; do not assume this
list covers every namespace accepted by SDK 3.0.2.

## Units to keep separate

| Source value | Conversion to points / interpretation |
|---|---|
| Twips / twentieths of a point | divide by 20 |
| Half-points | divide by 2 |
| Eighth-points | divide by 8 |
| EMUs | divide by 12,700 |
| Inches | multiply by 72 |
| Automatic paragraph line-spacing value | divide by 240 to get a line-height multiplier, not a point length |
| Table percentage in fiftieths of a percent | divide by 50 to get a percent; 5,000 means 100% |
| Character-based indentation | interpret through its own schema/paragraph rules; not a twip value |

Read the individual attribute's definition before converting. The same-looking
number can mean a size, percentage, multiplier, or ID. Use invariant-culture
parsing for XML numbers and preserve fractional results.

## Parser, layout, and renderer boundaries

1. **Package/parser:** identify source context, relationships, and properties; preserve source order.
2. **Formatting resolution:** combine defaults/styles/direct properties and resolve fonts/colors.
3. **Measurement/line breaking:** determine glyph advances, baselines, line boxes, and fragments.
4. **Page arrangement:** determine page/story ownership and final positions.
5. **PDF visitor:** draw the arranged model without making new line/page-break decisions.

`OpenXML_Extensions` is an XML traversal mechanism, not a layout engine. Its
generic fallback does not mean unknown markup is semantically supported.

## Markup compatibility

Part 5 ([PDF p. 6007 onward](../../OpenXmlSpec.pdf#page=6007)) defines compatibility
processing. Before claiming faithful rendering, define how to process
`mc:AlternateContent`, `mc:Choice`, `mc:Fallback`, ignorable namespaces, and
must-understand/preservation directives. Blindly traversing both choice and
fallback can duplicate visible content. Preserve unsupported information when
editing; reject unsupported visible requirements when rendering cannot honor them.
