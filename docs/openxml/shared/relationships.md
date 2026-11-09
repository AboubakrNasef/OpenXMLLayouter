# Office document relationship IDs

[Reference home](../README.md) · [Shared dependency overview](../SHARED-DEPENDENCIES.md)

IDs used to resolve explicit relationships relative to the owning package part.

Inventory of Part 4 §7.8. Source links use physical PDF pages. Prefix `r` is a convention; use namespace URIs when parsing.

This is source coverage, not a declaration of implementation support. Attribute tables report local schema declarations only; read linked source for inheritance, defaults, relationships, and complete semantics.

## Index

| Section | Type / topic |
|---|---|
| [7.8.2](#s-7-8-2) | Simple Types |
| [7.8.2.1](#s-7-8-2-1) | ST_RelationshipId (Explicit Relationship ID) |

<a id="s-7-8-2"></a>

## 7.8.2 — Simple Types

Source: [Part 4 §7.8.2, printed p. 5196, PDF p. 5985](../../../OpenXmlSpec.pdf#page=5985).

This is the complete list of simple types in the http://schemas.openxmlformats.org/officeDocument/2006/relationships namespace.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-8-2-1"></a>

## 7.8.2.1 — ST_RelationshipId (Explicit Relationship ID)

Source: [Part 4 §7.8.2.1, printed p. 5197, PDF p. 5986](../../../OpenXmlSpec.pdf#page=5986).

This simple type specifies the relationship ID in a part's relationship item which is the target of an explicit relationship from the parent XML element. The type of relationship which shall be the target of the relationship specified shall be determined based on the context of the parent XML element.

**Schema declarations:** `ST_RelationshipId`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.
