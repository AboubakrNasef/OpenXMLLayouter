# WordprocessingML DrawingML

[Reference home](../README.md) · [Shared dependency overview](../SHARED-DEPENDENCIES.md)

Inline/floating drawings, anchors, positions, extents, and wrapping.

Inventory of Part 4 §5.5. Source links use physical PDF pages. Prefix `wp` is a convention; use namespace URIs when parsing.

This is source coverage, not a declaration of implementation support. Attribute tables report local schema declarations only; read linked source for inheritance, defaults, relationships, and complete semantics.

## Index

| Section | Type / topic |
|---|---|
| [5.5.2](#s-5-5-2) | Elements |
| [5.5.2.1](#s-5-5-2-1) | align (Relative Horizontal Alignment) |
| [5.5.2.2](#s-5-5-2-2) | align (Relative Vertical Alignment) |
| [5.5.2.3](#s-5-5-2-3) | anchor (Anchor for Floating DrawingML Object) |
| [5.5.2.4](#s-5-5-2-4) | cNvGraphicFramePr (Common DrawingML Non-Visual Properties) |
| [5.5.2.5](#s-5-5-2-5) | docPr (Drawing Object Non-Visual Properties) |
| [5.5.2.6](#s-5-5-2-6) | effectExtent (Object Extents Including Effects) |
| [5.5.2.7](#s-5-5-2-7) | extent (Drawing Object Size) |
| [5.5.2.8](#s-5-5-2-8) | inline (Inline DrawingML Object) |
| [5.5.2.9](#s-5-5-2-9) | lineTo (Wrapping Polygon Line End Position) |
| [5.5.2.10](#s-5-5-2-10) | positionH (Horizontal Positioning) |
| [5.5.2.11](#s-5-5-2-11) | positionV (Vertical Positioning) |
| [5.5.2.12](#s-5-5-2-12) | posOffset (Absolute Position Offset) |
| [5.5.2.13](#s-5-5-2-13) | simplePos (Simple Positioning Coordinates) |
| [5.5.2.14](#s-5-5-2-14) | start (Wrapping Polygon Start) |
| [5.5.2.15](#s-5-5-2-15) | wrapNone (No Text Wrapping) |
| [5.5.2.16](#s-5-5-2-16) | wrapPolygon (Wrapping Polygon) |
| [5.5.2.17](#s-5-5-2-17) | wrapSquare (Square Wrapping) |
| [5.5.2.18](#s-5-5-2-18) | wrapThrough (Through Wrapping) |
| [5.5.2.19](#s-5-5-2-19) | wrapTight (Tight Wrapping) |
| [5.5.2.20](#s-5-5-2-20) | wrapTopAndBottom (Top and Bottom Wrapping) |
| [5.5.3](#s-5-5-3) | Simple Types |
| [5.5.3.1](#s-5-5-3-1) | ST_AlignH (Relative Horizontal Alignment Positions) |
| [5.5.3.2](#s-5-5-3-2) | ST_AlignV (Vertical Alignment Definition) |
| [5.5.3.3](#s-5-5-3-3) | ST_PositionOffset (Absolute Position Offset Value) |
| [5.5.3.4](#s-5-5-3-4) | ST_RelFromH (Horizontal Relative Positioning) |
| [5.5.3.5](#s-5-5-3-5) | ST_RelFromV (Vertical Relative Positioning) |
| [5.5.3.6](#s-5-5-3-6) | ST_WrapDistance (Distance from Text) |
| [5.5.3.7](#s-5-5-3-7) | ST_WrapText (Text Wrapping Location) |

<a id="s-5-5-2"></a>

## 5.5.2 — Elements

Source: [Part 4 §5.5.2, printed p. 3899, PDF p. 4688](../../../OpenXmlSpec.pdf#page=4688).

The following elements define the contents of the WordprocessingML Drawing namespace:

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-2-1"></a>

## 5.5.2.1 — align (Relative Horizontal Alignment)

Source: [Part 4 §5.5.2.1, printed p. 3899, PDF p. 4688](../../../OpenXmlSpec.pdf#page=4688).

This element specifies how a DrawingML object shall be horizontally aligned relative to the horizontal alignment base defined by the parent element. Once an alignment base is defined, this element shall determine how the DrawingML object shall be aligned relative to that location.

**XML:** `wp:align`.

**SDK candidates:** `Drawing.Wordprocessing.HorizontalAlignment`, `Drawing.Wordprocessing.VerticalAlignment`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-2-2"></a>

## 5.5.2.2 — align (Relative Vertical Alignment)

Source: [Part 4 §5.5.2.2, printed p. 3900, PDF p. 4689](../../../OpenXmlSpec.pdf#page=4689).

This element specifies how a DrawingML object shall be vertically aligned relative to the vertical alignment base defined by the parent element. Once an alignment base is defined, this element shall determine how the DrawingML object shall be aligned relative to that location.

**XML:** `wp:align`.

**SDK candidates:** `Drawing.Wordprocessing.HorizontalAlignment`, `Drawing.Wordprocessing.VerticalAlignment`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-2-3"></a>

## 5.5.2.3 — anchor (Anchor for Floating DrawingML Object)

Source: [Part 4 §5.5.2.3, printed p. 3900, PDF p. 4689](../../../OpenXmlSpec.pdf#page=4689).

This element specifies that the DrawingML object located at this position in the document is a floating object. Within a WordprocessingML document, drawing objects can exist in two states:  Inline - The drawing object is in line with the text, and affects the line height and layout of its line (like a character glyph of similar size).  Floating - The drawing object is anchored within the text, but may be absolutely positioned in the document relative to the …

**XML:** `wp:anchor`.

**SDK candidates:** `Drawing.Wordprocessing.Anchor`.

**Schema declarations:** `CT_Anchor`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `distT` | `ST_WrapDistance` | optional | — |
| `distB` | `ST_WrapDistance` | optional | — |
| `distL` | `ST_WrapDistance` | optional | — |
| `distR` | `ST_WrapDistance` | optional | — |
| `simplePos` | `xsd:boolean` | not stated | — |
| `relativeHeight` | `xsd:unsignedInt` | required | — |
| `behindDoc` | `xsd:boolean` | required | — |
| `locked` | `xsd:boolean` | required | — |
| `layoutInCell` | `xsd:boolean` | required | — |
| `hidden` | `xsd:boolean` | optional | — |
| `allowOverlap` | `xsd:boolean` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-2-4"></a>

## 5.5.2.4 — cNvGraphicFramePr (Common DrawingML Non-Visual Properties)

Source: [Part 4 §5.5.2.4, printed p. 3908, PDF p. 4697](../../../OpenXmlSpec.pdf#page=4697).

This element specifies common non-visual DrawingML object properties for the parent DrawingML object. These properties are specified as child elements of this element.

**XML:** `wp:cNvGraphicFramePr`.

**SDK candidates:** `Drawing.Wordprocessing.NonVisualGraphicFrameDrawingProperties`.

**Schema declarations:** `CT_NonVisualGraphicFrameProperties`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-2-5"></a>

## 5.5.2.5 — docPr (Drawing Object Non-Visual Properties)

Source: [Part 4 §5.5.2.5, printed p. 3909, PDF p. 4698](../../../OpenXmlSpec.pdf#page=4698).

This element specifies non-visual object properties for the parent DrawingML object. These properties are specified as child elements of this element.

**XML:** `wp:docPr`.

**SDK candidates:** `Drawing.Wordprocessing.DocProperties`.

**Schema declarations:** `CT_NonVisualDrawingProps`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `id` | `ST_DrawingElementId` | required | — |
| `name` | `xsd:string` | required | — |
| `descr` | `xsd:string` | optional |  |
| `hidden` | `xsd:boolean` | optional | false |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-2-6"></a>

## 5.5.2.6 — effectExtent (Object Extents Including Effects)

Source: [Part 4 §5.5.2.6, printed p. 3911, PDF p. 4700](../../../OpenXmlSpec.pdf#page=4700).

This element specifies the additional extent which shall be added to each edge of the image (top, bottom, left, right) in order to compensate for any drawing effects applied to the DrawingML object. The extent element (§5.5.2.7) specifies the size of the actual DrawingML object; however, an object may have effects applied which change its overall size

**XML:** `wp:effectExtent`.

**SDK candidates:** `Drawing.Wordprocessing.EffectExtent`.

**Schema declarations:** `CT_EffectExtent`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `l` | `a:ST_Coordinate` | required | — |
| `t` | `a:ST_Coordinate` | required | — |
| `r` | `a:ST_Coordinate` | required | — |
| `b` | `a:ST_Coordinate` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-2-7"></a>

## 5.5.2.7 — extent (Drawing Object Size)

Source: [Part 4 §5.5.2.7, printed p. 3915, PDF p. 4704](../../../OpenXmlSpec.pdf#page=4704).

This element specifies the extents of the parent DrawingML object within the document (i.e. its final height and width).

**XML:** `wp:extent`.

**SDK candidates:** `Drawing.Wordprocessing.Extent`.

**Schema declarations:** `CT_PositiveSize2D`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `cx` | `ST_PositiveCoordinate` | required | — |
| `cy` | `ST_PositiveCoordinate` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-2-8"></a>

## 5.5.2.8 — inline (Inline DrawingML Object)

Source: [Part 4 §5.5.2.8, printed p. 3916, PDF p. 4705](../../../OpenXmlSpec.pdf#page=4705).

This element specifies that the DrawingML object located at this position in the document is an inline object. Within a WordprocessingML document, drawing objects can exist in two states:  Inline - The drawing object is in line with the text, and affects the line height and layout of its line (like a character glyph of similar size).  Floating - The drawing object is anchored within the text, but may be absolutely positioned in the document relative to the …

**XML:** `wp:inline`.

**SDK candidates:** `Drawing.Wordprocessing.Inline`.

**Schema declarations:** `CT_Inline`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `distT` | `ST_WrapDistance` | optional | — |
| `distB` | `ST_WrapDistance` | optional | — |
| `distL` | `ST_WrapDistance` | optional | — |
| `distR` | `ST_WrapDistance` | optional | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-2-9"></a>

## 5.5.2.9 — lineTo (Wrapping Polygon Line End Position)

Source: [Part 4 §5.5.2.9, printed p. 3920, PDF p. 4709](../../../OpenXmlSpec.pdf#page=4709).

This element specifies a single point on the wrapping polygon for a DrawingML object. This point shall be the termination of the edge of the wrapping polygon started by the previous start or lineTo element in document order, and shall be the origin of the next edge on the same polygon. The attributes on this element shall dictate the position of the point relative to the upper-left corner of the actual object.

**XML:** `wp:lineTo`.

**SDK candidates:** `Drawing.Wordprocessing.LineTo`.

**Schema declarations:** `CT_Point2D`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `x` | `ST_Coordinate` | required | — |
| `y` | `ST_Coordinate` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-2-10"></a>

## 5.5.2.10 — positionH (Horizontal Positioning)

Source: [Part 4 §5.5.2.10, printed p. 3921, PDF p. 4710](../../../OpenXmlSpec.pdf#page=4710).

This element specifies the horizontal positioning of a floating DrawingML object within a WordprocessingML document. This positioning is specified in two parts:  Positioning Base - The relativeFrom attribute on this element specifies the part of the document from which the positioning shall be calculated.  Positioning - The child element of this element (align or posOffset) specifies how the object is positioned relative to that base.

**XML:** `wp:positionH`.

**SDK candidates:** `Drawing.Wordprocessing.HorizontalPosition`.

**Schema declarations:** `CT_PosH`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `relativeFrom` | `ST_RelFromH` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-2-11"></a>

## 5.5.2.11 — positionV (Vertical Positioning)

Source: [Part 4 §5.5.2.11, printed p. 3923, PDF p. 4712](../../../OpenXmlSpec.pdf#page=4712).

This element specifies the vertical positioning of a floating DrawingML object within a WordprocessingML document. This positioning is specified in two parts:  Positioning Base - The relativeFrom attribute on this element specifies the part of the document from which the positioning shall be calculated.  Positioning - The child element of this element (align or posOffset) specifies how the object is positioned relative to that base.

**XML:** `wp:positionV`.

**SDK candidates:** `Drawing.Wordprocessing.VerticalPosition`.

**Schema declarations:** `CT_PosV`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `relativeFrom` | `ST_RelFromV` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-2-12"></a>

## 5.5.2.12 — posOffset (Absolute Position Offset)

Source: [Part 4 §5.5.2.12, printed p. 3924, PDF p. 4713](../../../OpenXmlSpec.pdf#page=4713).

This element specifies an absolute measurement for the positioning of a floating DrawingML object within a WordprocessingML document. This measurement shall be calculated relative to the top left edge of the positioning base specified by the parent element's relativeFrom attribute.

**XML:** `wp:posOffset`.

**SDK candidates:** `Drawing.Wordprocessing.PositionOffset`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-2-13"></a>

## 5.5.2.13 — simplePos (Simple Positioning Coordinates)

Source: [Part 4 §5.5.2.13, printed p. 3925, PDF p. 4714](../../../OpenXmlSpec.pdf#page=4714).

This element specifies the coordinates at which a DrawingML object shall be positioned relative to the top-left edge of its page, when the simplePos attribute is specified on the anchor element (§5.5.2.3).

**XML:** `wp:simplePos`.

**SDK candidates:** `Drawing.Wordprocessing.SimplePosition`.

**Schema declarations:** `CT_Point2D`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `x` | `ST_Coordinate` | required | — |
| `y` | `ST_Coordinate` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-2-14"></a>

## 5.5.2.14 — start (Wrapping Polygon Start)

Source: [Part 4 §5.5.2.14, printed p. 3926, PDF p. 4715](../../../OpenXmlSpec.pdf#page=4715).

This element specifies the starting point on the wrapping polygon for a DrawingML object. This point shall be the start and termination of the wrapping polygon for the parent object. The attributes on this element shall dictate the position of the point relative to the upper-left corner of the actual object.

**XML:** `wp:start`.

**SDK candidates:** `Drawing.Wordprocessing.StartPoint`.

**Schema declarations:** `CT_Point2D`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `x` | `ST_Coordinate` | required | — |
| `y` | `ST_Coordinate` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-2-15"></a>

## 5.5.2.15 — wrapNone (No Text Wrapping)

Source: [Part 4 §5.5.2.15, printed p. 3927, PDF p. 4716](../../../OpenXmlSpec.pdf#page=4716).

This element specifies that the parent DrawingML object shall not cause any text wrapping within the contents of the host WordprocessingML document based on its display location. In effect, this setting shall place the object in one of two locations:  If the behindDoc attribute on the parent element is true, then the object shall be positioned behind the text as it is normally displayed.  If the behindDoc attribute on the parent element is false, then the object shall …

**XML:** `wp:wrapNone`.

**SDK candidates:** `Drawing.Wordprocessing.WrapNone`.

**Schema declarations:** `CT_WrapNone`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-2-16"></a>

## 5.5.2.16 — wrapPolygon (Wrapping Polygon)

Source: [Part 4 §5.5.2.16, printed p. 3928, PDF p. 4717](../../../OpenXmlSpec.pdf#page=4717).

This element specifies the wrapping polygon which shall be used to determine the extents to which text may wrap around the specified object in the document. This polygon shall be defined by the following:  The start element defines the coordinates of the origin of the wrap polygon  Two or more lineTo elements define the point of the wrap polygon If the set of child elements does not result in a closed polygon (the last lineTo element does not …

**XML:** `wp:wrapPolygon`.

**SDK candidates:** `Drawing.Wordprocessing.WrapPolygon`.

**Schema declarations:** `CT_WrapPath`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `edited` | `xsd:boolean` | optional | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-2-17"></a>

## 5.5.2.17 — wrapSquare (Square Wrapping)

Source: [Part 4 §5.5.2.17, printed p. 3929, PDF p. 4718](../../../OpenXmlSpec.pdf#page=4718).

This element specifies that text shall wrap around a virtual rectangle bounding this object. The bounds of the wrapping rectangle shall be dictated by the extents including the addition of the effectExtent element as a child of this element (if present) or the effectExtent present on the parent element.

**XML:** `wp:wrapSquare`.

**SDK candidates:** `Drawing.Wordprocessing.WrapSquare`.

**Schema declarations:** `CT_WrapSquare`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `wrapText` | `ST_WrapText` | required | — |
| `distT` | `ST_WrapDistance` | optional | — |
| `distB` | `ST_WrapDistance` | optional | — |
| `distL` | `ST_WrapDistance` | optional | — |
| `distR` | `ST_WrapDistance` | optional | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-2-18"></a>

## 5.5.2.18 — wrapThrough (Through Wrapping)

Source: [Part 4 §5.5.2.18, printed p. 3932, PDF p. 4721](../../../OpenXmlSpec.pdf#page=4721).

This element specifies that text shall wrap around the wrapping polygon bounding this object as defined by the child wrapPolygon element. When this element specifies a wrapping polygon, it shall allow text to wrap within the object's maximum left and right extents.

**XML:** `wp:wrapThrough`.

**SDK candidates:** `Drawing.Wordprocessing.WrapThrough`.

**Schema declarations:** `CT_WrapThrough`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `wrapText` | `ST_WrapText` | required | — |
| `distL` | `ST_WrapDistance` | optional | — |
| `distR` | `ST_WrapDistance` | optional | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-2-19"></a>

## 5.5.2.19 — wrapTight (Tight Wrapping)

Source: [Part 4 §5.5.2.19, printed p. 3935, PDF p. 4724](../../../OpenXmlSpec.pdf#page=4724).

This element specifies that text shall wrap around the wrapping polygon bounding this object as defined by the child wrapPolygon element. When this element specifies a wrapping polygon, it shall not allow text to wrap within the object's maximum left and right extents.

**XML:** `wp:wrapTight`.

**SDK candidates:** `Drawing.Wordprocessing.WrapTight`.

**Schema declarations:** `CT_WrapTight`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `wrapText` | `ST_WrapText` | required | — |
| `distL` | `ST_WrapDistance` | optional | — |
| `distR` | `ST_WrapDistance` | optional | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-2-20"></a>

## 5.5.2.20 — wrapTopAndBottom (Top and Bottom Wrapping)

Source: [Part 4 §5.5.2.20, printed p. 3939, PDF p. 4728](../../../OpenXmlSpec.pdf#page=4728).

This element specifies that text shall wrap around the top and bottom of this object, but not its left or right edges.

**XML:** `wp:wrapTopAndBottom`.

**SDK candidates:** `Drawing.Wordprocessing.WrapTopBottom`.

**Schema declarations:** `CT_WrapTopBottom`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `distT` | `ST_WrapDistance` | optional | — |
| `distB` | `ST_WrapDistance` | optional | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-3"></a>

## 5.5.3 — Simple Types

Source: [Part 4 §5.5.3, printed p. 3940, PDF p. 4729](../../../OpenXmlSpec.pdf#page=4729).

This is the complete list of simple types in the http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing namespace.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-3-1"></a>

## 5.5.3.1 — ST_AlignH (Relative Horizontal Alignment Positions)

Source: [Part 4 §5.5.3.1, printed p. 3941, PDF p. 4730](../../../OpenXmlSpec.pdf#page=4730).

This simple type contains the possible settings specifying how a DrawingML object may be horizontally aligned relative to the horizontal alignment base defined by the parent element.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-3-2"></a>

## 5.5.3.2 — ST_AlignV (Vertical Alignment Definition)

Source: [Part 4 §5.5.3.2, printed p. 3942, PDF p. 4731](../../../OpenXmlSpec.pdf#page=4731).

This simple type contains the possible settings specifying how a DrawingML object may be vertically aligned relative to the vertical alignment base defined by the parent element.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-3-3"></a>

## 5.5.3.3 — ST_PositionOffset (Absolute Position Offset Value)

Source: [Part 4 §5.5.3.3, printed p. 3943, PDF p. 4732](../../../OpenXmlSpec.pdf#page=4732).

This simple type represents a one dimensional distance which shall be used to offset an objet from its base positioning location stored in EMUs.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-3-4"></a>

## 5.5.3.4 — ST_RelFromH (Horizontal Relative Positioning)

Source: [Part 4 §5.5.3.4, printed p. 3943, PDF p. 4732](../../../OpenXmlSpec.pdf#page=4732).

This simple type specifies the possible values for the base from which the relative horizontal positioning of an object shall be calculated.

**Schema declarations:** `ST_RelFromH`.

**Enumerated lexical values:** `margin`, `page`, `column`, `character`, `leftMargin`, `rightMargin`, `insideMargin`, `outsideMargin`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-3-5"></a>

## 5.5.3.5 — ST_RelFromV (Vertical Relative Positioning)

Source: [Part 4 §5.5.3.5, printed p. 3945, PDF p. 4734](../../../OpenXmlSpec.pdf#page=4734).

This simple type specifies the possible values for the base from which the relative vertical positioning of an object shall be calculated.

**Schema declarations:** `ST_RelFromV`.

**Enumerated lexical values:** `margin`, `page`, `paragraph`, `line`, `topMargin`, `bottomMargin`, `insideMargin`, `outsideMargin`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-3-6"></a>

## 5.5.3.6 — ST_WrapDistance (Distance from Text)

Source: [Part 4 §5.5.3.6, printed p. 3946, PDF p. 4735](../../../OpenXmlSpec.pdf#page=4735).

This simple type represents a one dimensional distance which shall be used to offset an object from text, stored in EMUs.

**Schema declarations:** `ST_WrapDistance`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-5-5-3-7"></a>

## 5.5.3.7 — ST_WrapText (Text Wrapping Location)

Source: [Part 4 §5.5.3.7, printed p. 3947, PDF p. 4736](../../../OpenXmlSpec.pdf#page=4736).

This simple type specifies the possible settings for how text may wrap around the object's left and right sides.

**Schema declarations:** `ST_WrapText`.

**Enumerated lexical values:** `bothSides`, `left`, `right`, `largest`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.
