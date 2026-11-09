# Legacy Word VML integration

[Reference home](../README.md) · [Shared dependency overview](../SHARED-DEPENDENCIES.md)

Legacy drawing anchors, borders, and wrapping; depends on the wider VML vocabulary.

Inventory of Part 4 §6.3. Source links use physical PDF pages. Prefix `w10` is a convention; use namespace URIs when parsing.

This is source coverage, not a declaration of implementation support. Attribute tables report local schema declarations only; read linked source for inheritance, defaults, relationships, and complete semantics.

## Index

| Section | Type / topic |
|---|---|
| [6.3.2](#s-6-3-2) | Elements |
| [6.3.2.1](#s-6-3-2-1) | anchorlock (Anchor Location Is Locked) |
| [6.3.2.2](#s-6-3-2-2) | borderbottom (Bottom Border) |
| [6.3.2.3](#s-6-3-2-3) | borderleft (Left Border) |
| [6.3.2.4](#s-6-3-2-4) | borderright (Right Border) |
| [6.3.2.5](#s-6-3-2-5) | bordertop (Top Border) |
| [6.3.2.6](#s-6-3-2-6) | wrap (Text Wrapping) |
| [6.3.3](#s-6-3-3) | Simple Types |
| [6.3.3.1](#s-6-3-3-1) | ST_BorderShadow (Border Shadow Type) |
| [6.3.3.2](#s-6-3-3-2) | ST_BorderType (Border Type) |
| [6.3.3.3](#s-6-3-3-3) | ST_HorizontalAnchor (Horizontal Anchor Type) |
| [6.3.3.4](#s-6-3-3-4) | ST_VerticalAnchor (Vertical Anchor Type) |
| [6.3.3.5](#s-6-3-3-5) | ST_WrapSide (Text Wrapping Side) |
| [6.3.3.6](#s-6-3-3-6) | ST_WrapType (Text Wrapping Type) |

<a id="s-6-3-2"></a>

## 6.3.2 — Elements

Source: [Part 4 §6.3.2, printed p. 4903, PDF p. 5692](../../../OpenXmlSpec.pdf#page=5692).

The following elements comprise the contents of the urn:schemas-microsoft-com:office:word namespace:

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-6-3-2-1"></a>

## 6.3.2.1 — anchorlock (Anchor Location Is Locked)

Source: [Part 4 §6.3.2.1, printed p. 4903, PDF p. 5692](../../../OpenXmlSpec.pdf#page=5692).

This element specifies that the anchor location for this object shall not be modified at runtime when an application edits the contents of this document. [Guidance: An application might have automatic behaviors which reposition the anchor for a VML object based on user interaction - for example, moving it from one page to another as needed. This element shall tell applications not to perform any such behaviors. end guidance] If this element is omitted, then the anchor shall not be …

**XML:** `w10:anchorlock`.

**SDK candidates:** `Vml.Wordprocessing.AnchorLock`.

**Schema declarations:** `CT_AnchorLock`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-6-3-2-2"></a>

## 6.3.2.2 — borderbottom (Bottom Border)

Source: [Part 4 §6.3.2.2, printed p. 4904, PDF p. 5693](../../../OpenXmlSpec.pdf#page=5693).

This element specifies the properties for the bottom border of a VML object.

**XML:** `w10:borderbottom`.

**SDK candidates:** `Vml.Wordprocessing.BottomBorder`.

**Schema declarations:** `CT_Border`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `type` | `ST_BorderType` | optional | — |
| `width` | `xsd:positiveInteger` | optional | — |
| `shadow` | `ST_BorderShadow` | optional | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-6-3-2-3"></a>

## 6.3.2.3 — borderleft (Left Border)

Source: [Part 4 §6.3.2.3, printed p. 4905, PDF p. 5694](../../../OpenXmlSpec.pdf#page=5694).

This element represents the properties for the left border of a VML object.

**XML:** `w10:borderleft`.

**SDK candidates:** `Vml.Wordprocessing.LeftBorder`.

**Schema declarations:** `CT_Border`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `type` | `ST_BorderType` | optional | — |
| `width` | `xsd:positiveInteger` | optional | — |
| `shadow` | `ST_BorderShadow` | optional | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-6-3-2-4"></a>

## 6.3.2.4 — borderright (Right Border)

Source: [Part 4 §6.3.2.4, printed p. 4907, PDF p. 5696](../../../OpenXmlSpec.pdf#page=5696).

This element specifies the properties for the right border of a VML object.

**XML:** `w10:borderright`.

**SDK candidates:** `Vml.Wordprocessing.RightBorder`.

**Schema declarations:** `CT_Border`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `type` | `ST_BorderType` | optional | — |
| `width` | `xsd:positiveInteger` | optional | — |
| `shadow` | `ST_BorderShadow` | optional | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-6-3-2-5"></a>

## 6.3.2.5 — bordertop (Top Border)

Source: [Part 4 §6.3.2.5, printed p. 4908, PDF p. 5697](../../../OpenXmlSpec.pdf#page=5697).

This element specifies the properties for the top border of a VML object.

**XML:** `w10:bordertop`.

**SDK candidates:** `Vml.Wordprocessing.TopBorder`.

**Schema declarations:** `CT_Border`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `type` | `ST_BorderType` | optional | — |
| `width` | `xsd:positiveInteger` | optional | — |
| `shadow` | `ST_BorderShadow` | optional | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-6-3-2-6"></a>

## 6.3.2.6 — wrap (Text Wrapping)

Source: [Part 4 §6.3.2.6, printed p. 4910, PDF p. 5699](../../../OpenXmlSpec.pdf#page=5699).

This element specifies the type of text wrapping which should be allowed around the contents of this VML object. If this element is omitted, then no text wrapping shall be performed (i.e. the object shall be presented in line with text).

**XML:** `w10:wrap`.

**SDK candidates:** `Vml.Wordprocessing.TextWrap`.

**Schema declarations:** `CT_Wrap`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `type` | `ST_WrapType` | optional | — |
| `side` | `ST_WrapSide` | optional | — |
| `anchorx` | `ST_HorizontalAnchor` | optional | — |
| `anchory` | `ST_VerticalAnchor` | optional | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-6-3-3"></a>

## 6.3.3 — Simple Types

Source: [Part 4 §6.3.3, printed p. 4912, PDF p. 5701](../../../OpenXmlSpec.pdf#page=5701).

This is the complete list of simple types in the urn:schemas-microsoft-com:office:word namespace.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-6-3-3-1"></a>

## 6.3.3.1 — ST_BorderShadow (Border Shadow Type)

Source: [Part 4 §6.3.3.1, printed p. 4912, PDF p. 5701](../../../OpenXmlSpec.pdf#page=5701).

This simple type specifies logical true and false values. This simple type's contents are a restriction of the XML Schema string datatype. The following are possible enumeration values for this type: Enumeration Value Description f (False) Logical false. false (False) Logical false. t (True) Logical true. true (True) Logical true. Referenced By borderbottom@shadow (§6.3.2.2); borderleft@shadow (§6.3.2.3); borderright@shadow (§6.3.2.4); bordertop@shadow (§6.3.2.5)

**Schema declarations:** `ST_BorderShadow`.

**Enumerated lexical values:** `t`, `true`, `f`, `false`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-6-3-3-2"></a>

## 6.3.3.2 — ST_BorderType (Border Type)

Source: [Part 4 §6.3.3.2, printed p. 4913, PDF p. 5702](../../../OpenXmlSpec.pdf#page=5702).

This type defines which types of borders are supported. This simple type's contents are a restriction of the XML Schema string datatype. The following are possible enumeration values for this type: Enumeration Value Description dash (pecifies a line border consisting of a dashed line around the parent object.) Specifies a line border consisting of a dashed line around the parent object. dashDotDot (Dash Dot Dot Border) Specifies a line border consisting of a alternating dotted, dotted, dashed line around the …

**Schema declarations:** `ST_BorderType`.

**Enumerated lexical values:** `none`, `single`, `thick`, `double`, `hairline`, `dot`, `dash`, `dotDash`, `dashDotDot`, `triple`, `thinThickSmall`, `thickThinSmall`, `thickBetweenThinSmall`, `thinThick`, `thickThin`, `thickBetweenThin`, `thinThickLarge`, `thickThinLarge`, `thickBetweenThinLarge`, `wave`, `doubleWave`, `dashedSmall`, `dashDotStroked`, `threeDEmboss`, `threeDEngrave`, `HTMLOutset`, `HTMLInset`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-6-3-3-3"></a>

## 6.3.3.3 — ST_HorizontalAnchor (Horizontal Anchor Type)

Source: [Part 4 §6.3.3.3, printed p. 4916, PDF p. 5705](../../../OpenXmlSpec.pdf#page=5705).

This simple type specifies the horizontal position to which the parent object has been anchored in the document. This anchor position shall be used as the base location to determine the final horizontal position of the object in the document. This simple type's contents are a restriction of the XML Schema string datatype. The following are possible enumeration values for this type: Enumeration Value Description char (Character) Specifies that the parent object shall be horizontally anchored based on the position …

**Schema declarations:** `ST_HorizontalAnchor`.

**Enumerated lexical values:** `margin`, `page`, `text`, `char`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-6-3-3-4"></a>

## 6.3.3.4 — ST_VerticalAnchor (Vertical Anchor Type)

Source: [Part 4 §6.3.3.4, printed p. 4917, PDF p. 5706](../../../OpenXmlSpec.pdf#page=5706).

This simple type specifies the vertical position to which the parent object has been anchored in the document. This anchor position shall be used as the base location to determine the final vertical position of the object in the document. This simple type's contents are a restriction of the XML Schema string datatype. The following are possible enumeration values for this type: Enumeration Value Description line (Line) Specifies that the parent object shall be vertically anchored to the line on …

**Schema declarations:** `ST_VerticalAnchor`.

**Enumerated lexical values:** `margin`, `page`, `text`, `line`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-6-3-3-5"></a>

## 6.3.3.5 — ST_WrapSide (Text Wrapping Side)

Source: [Part 4 §6.3.3.5, printed p. 4918, PDF p. 5707](../../../OpenXmlSpec.pdf#page=5707).

This type defines which sides text can wrap around a VML object. This simple type's contents are a restriction of the XML Schema string datatype. The following are possible enumeration values for this type: Enumeration Value Description both (Both sides) Wrap text on both sides. largest (Largest side) Wrap text on largest side. left (Left side) Wrap text on left side. right (Right side) Wrap text on right side. Referenced By wrap@side (§6.3.2.6)

**Schema declarations:** `ST_WrapSide`.

**Enumerated lexical values:** `both`, `left`, `right`, `largest`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-6-3-3-6"></a>

## 6.3.3.6 — ST_WrapType (Text Wrapping Type)

Source: [Part 4 §6.3.3.6, printed p. 4919, PDF p. 5708](../../../OpenXmlSpec.pdf#page=5708).

This simple type specifies the type of text wrapping which shall be allowed around a VML object within a document. This simple type's contents are a restriction of the XML Schema string datatype. The following are possible enumeration values for this type: Enumeration Value Description none (No wrapping) Specifies that text shall not be allowed to wrap around the remaining space on each lines around this VML object. square (Square wrapping) Specifies that text shall be allowed to wrap around …

**Schema declarations:** `ST_WrapType`.

**Enumerated lexical values:** `topAndBottom`, `square`, `none`, `tight`, `through`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.
