# Custom XML schema references

[Reference home](../README.md) · [Shared dependency overview](../SHARED-DEPENDENCIES.md)

Schema references attached to documents/custom XML; generally metadata rather than visible layout.

Inventory of Part 4 §8. Source links use physical PDF pages. Prefix `sl` is a convention; use namespace URIs when parsing.

This is source coverage, not a declaration of implementation support. Attribute tables report local schema declarations only; read linked source for inheritance, defaults, relationships, and complete semantics.

## Index

| Section | Type / topic |
|---|---|
| [8.2](#s-8-2) | Elements |
| [8.2.1](#s-8-2-1) | schema (Custom XML Schema Reference) |
| [8.2.2](#s-8-2-2) | schemaLibrary (Embedded Custom XML Schema Supplementary Data) |

<a id="s-8-2"></a>

## 8.2 — Elements

Source: [Part 4 §8.2, printed p. 5199, PDF p. 5988](../../../OpenXmlSpec.pdf#page=5988).

The following information describes the elements in this namespace:

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-8-2-1"></a>

## 8.2.1 — schema (Custom XML Schema Reference)

Source: [Part 4 §8.2.1, printed p. 5199, PDF p. 5988](../../../OpenXmlSpec.pdf#page=5988).

This element specifies the properties associated with a single XML namespace, for which all known XML schemas shall be loaded in order to validate the custom XML markup stored within this document. These properties may be used appropriately to locate custom XML schema(s) for use with the document.

**XML:** `sl:schema`.

**SDK candidates:** `CustomXmlSchemaReferences.Schema`.

**Schema declarations:** `CT_Schema`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `uri` | `xsd:string` | not stated |  |
| `manifestLocation` | `xsd:string` | not stated | — |
| `schemaLocation` | `xsd:string` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-8-2-2"></a>

## 8.2.2 — schemaLibrary (Embedded Custom XML Schema Supplementary Data)

Source: [Part 4 §8.2.2, printed p. 5201, PDF p. 5990](../../../OpenXmlSpec.pdf#page=5990).

This element specifies the set of XML namespaces which have been associated with the contents of the custom XML markup within the current Office Open XML document. Each unique namespace which is referenced within the document may be referenced within this element by a single schema element, regardless of the number of constituent XML schemas which comprise that namespace.

**XML:** `sl:schemaLibrary`.

**SDK candidates:** `CustomXmlSchemaReferences.SchemaLibrary`.

**Schema declarations:** `CT_SchemaLibrary`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.
