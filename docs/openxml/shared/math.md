# Office Math

[Reference home](../README.md) · [Shared dependency overview](../SHARED-DEPENDENCIES.md)

Equation structures, mathematical formatting, and mathematical simple types.

Inventory of Part 4 §7.1. Source links use physical PDF pages. Prefix `m` is a convention; use namespace URIs when parsing.

This is source coverage, not a declaration of implementation support. Attribute tables report local schema declarations only; read linked source for inheritance, defaults, relationships, and complete semantics.

## Index

| Section | Type / topic |
|---|---|
| [7.1.2](#s-7-1-2) | Elements |
| [7.1.2.1](#s-7-1-2-1) | acc (Accent) |
| [7.1.2.2](#s-7-1-2-2) | accPr (Accent Properties) |
| [7.1.2.3](#s-7-1-2-3) | aln (Alignment) |
| [7.1.2.4](#s-7-1-2-4) | alnScr (Align Scripts) |
| [7.1.2.5](#s-7-1-2-5) | argPr (Argument Properties) |
| [7.1.2.6](#s-7-1-2-6) | argSz (Argument Size) |
| [7.1.2.7](#s-7-1-2-7) | bar (Bar) |
| [7.1.2.8](#s-7-1-2-8) | barPr (Bar Properties) |
| [7.1.2.9](#s-7-1-2-9) | baseJc (Matrix Base Justification) |
| [7.1.2.10](#s-7-1-2-10) | begChr (Delimiter Beginning Character) |
| [7.1.2.11](#s-7-1-2-11) | borderBox (Border-Box Function) |
| [7.1.2.12](#s-7-1-2-12) | borderBoxPr (Border Box Properties) |
| [7.1.2.13](#s-7-1-2-13) | box (Box Function) |
| [7.1.2.14](#s-7-1-2-14) | boxPr (Box Properties) |
| [7.1.2.15](#s-7-1-2-15) | brk (Break) |
| [7.1.2.16](#s-7-1-2-16) | brkBin (Break on Binary Operators) |
| [7.1.2.17](#s-7-1-2-17) | brkBinSub (Break on Binary Subtraction) |
| [7.1.2.18](#s-7-1-2-18) | cGp (Matrix Column Gap) |
| [7.1.2.19](#s-7-1-2-19) | cGpRule (Matrix Column Gap Rule) |
| [7.1.2.20](#s-7-1-2-20) | chr (Accent Character) |
| [7.1.2.21](#s-7-1-2-21) | count (Matrix Column Count) |
| [7.1.2.22](#s-7-1-2-22) | cSp (Matrix Column Spacing) |
| [7.1.2.23](#s-7-1-2-23) | ctrlPr (Control Properties) |
| [7.1.2.24](#s-7-1-2-24) | d (Delimiter Function) |
| [7.1.2.25](#s-7-1-2-25) | defJc (Default Justification) |
| [7.1.2.26](#s-7-1-2-26) | deg (Degree) |
| [7.1.2.27](#s-7-1-2-27) | degHide (Hide Degree) |
| [7.1.2.28](#s-7-1-2-28) | den (Denominator) |
| [7.1.2.29](#s-7-1-2-29) | diff (Differential) |
| [7.1.2.30](#s-7-1-2-30) | dispDef (Use Display Math Defaults) |
| [7.1.2.31](#s-7-1-2-31) | dPr (Delimiter Properties) |
| [7.1.2.32](#s-7-1-2-32) | e (Base (Argument)) |
| [7.1.2.33](#s-7-1-2-33) | endChr (Delimiter Ending Character) |
| [7.1.2.34](#s-7-1-2-34) | eqArr (Equation-Array Function) |
| [7.1.2.35](#s-7-1-2-35) | eqArrPr (Equation Array Properties) |
| [7.1.2.36](#s-7-1-2-36) | f (Fraction Function) |
| [7.1.2.37](#s-7-1-2-37) | fName (Function Name) |
| [7.1.2.38](#s-7-1-2-38) | fPr (Fraction Properties) |
| [7.1.2.39](#s-7-1-2-39) | func (Function Apply Function) |
| [7.1.2.40](#s-7-1-2-40) | funcPr (Function Properties) |
| [7.1.2.41](#s-7-1-2-41) | groupChr (Group-Character Function) |
| [7.1.2.42](#s-7-1-2-42) | groupChrPr (Group-Character Properties) |
| [7.1.2.43](#s-7-1-2-43) | grow (n-ary Grow) |
| [7.1.2.44](#s-7-1-2-44) | hideBot (Hide Bottom Edge) |
| [7.1.2.45](#s-7-1-2-45) | hideLeft (Hide Left Edge) |
| [7.1.2.46](#s-7-1-2-46) | hideRight (Hide Right Edge) |
| [7.1.2.47](#s-7-1-2-47) | hideTop (Hide Top Edge) |
| [7.1.2.48](#s-7-1-2-48) | interSp (Inter-Equation Spacing) |
| [7.1.2.49](#s-7-1-2-49) | intLim (Integral Limit Locations) |
| [7.1.2.50](#s-7-1-2-50) | intraSp (Intra-Equation Spacing) |
| [7.1.2.51](#s-7-1-2-51) | jc (Justification) |
| [7.1.2.52](#s-7-1-2-52) | lim (Limit (Lower)) |
| [7.1.2.53](#s-7-1-2-53) | limLoc (n-ary Limit Location) |
| [7.1.2.54](#s-7-1-2-54) | limLow (Lower-Limit Function) |
| [7.1.2.55](#s-7-1-2-55) | limLowPr (Lower Limit Properties) |
| [7.1.2.56](#s-7-1-2-56) | limUpp (Upper-Limit Function) |
| [7.1.2.57](#s-7-1-2-57) | limUppPr (Upper Limit Properties) |
| [7.1.2.58](#s-7-1-2-58) | lit (Literal) |
| [7.1.2.59](#s-7-1-2-59) | lMargin (Left Margin) |
| [7.1.2.60](#s-7-1-2-60) | m (Matrix Function) |
| [7.1.2.61](#s-7-1-2-61) | mathFont (Math Font) |
| [7.1.2.62](#s-7-1-2-62) | mathPr (Math Properties) |
| [7.1.2.63](#s-7-1-2-63) | maxDist (Maximum Distribution) |
| [7.1.2.64](#s-7-1-2-64) | mc (Matrix Column) |
| [7.1.2.65](#s-7-1-2-65) | mcJc (Matrix Column Justification) |
| [7.1.2.66](#s-7-1-2-66) | mcPr (Matrix Column Properties) |
| [7.1.2.67](#s-7-1-2-67) | mcs (Matrix Columns) |
| [7.1.2.68](#s-7-1-2-68) | mPr (Matrix Properties) |
| [7.1.2.69](#s-7-1-2-69) | mr (Matrix Row) |
| [7.1.2.70](#s-7-1-2-70) | nary (n-ary Operator Function) |
| [7.1.2.71](#s-7-1-2-71) | naryLim (n-ary Limit Location) |
| [7.1.2.72](#s-7-1-2-72) | naryPr (n-ary Properties) |
| [7.1.2.73](#s-7-1-2-73) | noBreak (No Break) |
| [7.1.2.74](#s-7-1-2-74) | nor (Normal Text) |
| [7.1.2.75](#s-7-1-2-75) | num (Numerator) |
| [7.1.2.76](#s-7-1-2-76) | objDist (Object Distribution) |
| [7.1.2.77](#s-7-1-2-77) | oMath (Office Math) |
| [7.1.2.78](#s-7-1-2-78) | oMathPara (Math Paragraph) |
| [7.1.2.79](#s-7-1-2-79) | oMathParaPr (Office Math Paragraph Properties) |
| [7.1.2.80](#s-7-1-2-80) | opEmu (Operator Emulator) |
| [7.1.2.81](#s-7-1-2-81) | phant (Phantom Function) |
| [7.1.2.82](#s-7-1-2-82) | phantPr (Phantom Properties) |
| [7.1.2.83](#s-7-1-2-83) | plcHide (Hide Placeholders (Matrix)) |
| [7.1.2.84](#s-7-1-2-84) | pos (Position (Bar)) |
| [7.1.2.85](#s-7-1-2-85) | postSp (Post-Equation Spacing) |
| [7.1.2.86](#s-7-1-2-86) | preSp (Pre-Equation Spacing) |
| [7.1.2.87](#s-7-1-2-87) | r (Run) |
| [7.1.2.88](#s-7-1-2-88) | rad (Radical Function) |
| [7.1.2.89](#s-7-1-2-89) | radPr (Radical Properties) |
| [7.1.2.90](#s-7-1-2-90) | rMargin (Right Margin) |
| [7.1.2.91](#s-7-1-2-91) | rPr (Run Properties) |
| [7.1.2.92](#s-7-1-2-92) | rSp (Row Spacing (Equation Array)) |
| [7.1.2.93](#s-7-1-2-93) | rSpRule (Row Spacing Rule) |
| [7.1.2.94](#s-7-1-2-94) | scr (Script) |
| [7.1.2.95](#s-7-1-2-95) | sepChr (Delimiter Separator Character) |
| [7.1.2.96](#s-7-1-2-96) | show (Phantom Show) |
| [7.1.2.97](#s-7-1-2-97) | shp (Shape (Delimiters)) |
| [7.1.2.98](#s-7-1-2-98) | smallFrac (Small Fraction) |
| [7.1.2.99](#s-7-1-2-99) | sPre (Pre-Sub-Superscript Function) |
| [7.1.2.100](#s-7-1-2-100) | sPrePr (Pre-Sub-Superscript Properties) |
| [7.1.2.101](#s-7-1-2-101) | sSub (Subscript Function) |
| [7.1.2.102](#s-7-1-2-102) | sSubPr (Subscript Properties) |
| [7.1.2.103](#s-7-1-2-103) | sSubSup (Sub-Superscript Function) |
| [7.1.2.104](#s-7-1-2-104) | sSubSupPr (Sub-Superscript Properties) |
| [7.1.2.105](#s-7-1-2-105) | sSup (Superscript Function) |
| [7.1.2.106](#s-7-1-2-106) | sSupPr (Superscript Properties) |
| [7.1.2.107](#s-7-1-2-107) | strikeBLTR (Border Box Strikethrough Bottom-Left to Top-Right) |
| [7.1.2.108](#s-7-1-2-108) | strikeH (Border Box Strikethrough Horizontal) |
| [7.1.2.109](#s-7-1-2-109) | strikeTLBR (Border Box Strikethrough Top-Left to Bottom-Right) |
| [7.1.2.110](#s-7-1-2-110) | strikeV (Border Box Strikethrough Vertical) |
| [7.1.2.111](#s-7-1-2-111) | sty (style) |
| [7.1.2.112](#s-7-1-2-112) | sub (Subscript (Pre-Sub-Superscript)) |
| [7.1.2.113](#s-7-1-2-113) | subHide (Hide Subscript (n-ary)) |
| [7.1.2.114](#s-7-1-2-114) | sup (Superscript (Superscript function)) |
| [7.1.2.115](#s-7-1-2-115) | supHide (Hide Superscript (n-ary)) |
| [7.1.2.116](#s-7-1-2-116) | t (Text) |
| [7.1.2.117](#s-7-1-2-117) | transp (Transparent (Phantom)) |
| [7.1.2.118](#s-7-1-2-118) | type (Fraction type) |
| [7.1.2.119](#s-7-1-2-119) | vertJc (Vertical Justification) |
| [7.1.2.120](#s-7-1-2-120) | wrapIndent (Wrap Indent) |
| [7.1.2.121](#s-7-1-2-121) | wrapRight (Wrap Right) |
| [7.1.2.122](#s-7-1-2-122) | zeroAsc (Phantom Zero Ascent) |
| [7.1.2.123](#s-7-1-2-123) | zeroDesc (Phantom Zero Descent) |
| [7.1.2.124](#s-7-1-2-124) | zeroWid (Phantom Zero Width) |
| [7.1.3](#s-7-1-3) | Simple Types |
| [7.1.3.1](#s-7-1-3-1) | ST_BreakBin (Break Binary Operators) |
| [7.1.3.2](#s-7-1-3-2) | ST_BreakBinSub (Break on Binary Subtraction) |
| [7.1.3.3](#s-7-1-3-3) | ST_Char (Character) |
| [7.1.3.4](#s-7-1-3-4) | ST_FType (Fraction Type) |
| [7.1.3.5](#s-7-1-3-5) | ST_Integer2 (Integer value (-2 to 2)) |
| [7.1.3.6](#s-7-1-3-6) | ST_Integer255 (Integer value (1 to 255)) |
| [7.1.3.7](#s-7-1-3-7) | ST_Jc (Justification) |
| [7.1.3.8](#s-7-1-3-8) | ST_LimLoc (Limit Location) |
| [7.1.3.9](#s-7-1-3-9) | ST_OnOff (On Off) |
| [7.1.3.10](#s-7-1-3-10) | ST_Script (Script) |
| [7.1.3.11](#s-7-1-3-11) | ST_Shp (Shape (Delimiters)) |
| [7.1.3.12](#s-7-1-3-12) | ST_SpacingRule (Spacing Rule) |
| [7.1.3.13](#s-7-1-3-13) | ST_String (String) |
| [7.1.3.14](#s-7-1-3-14) | ST_Style (Style) |
| [7.1.3.15](#s-7-1-3-15) | ST_TopBot (Top-Bottom) |
| [7.1.3.16](#s-7-1-3-16) | ST_TwipsMeasure (Twips measurement) |
| [7.1.3.17](#s-7-1-3-17) | ST_UnSignedInteger (Unsigned integer.) |
| [7.1.3.18](#s-7-1-3-18) | ST_XAlign (Horizontal Alignment) |
| [7.1.3.19](#s-7-1-3-19) | ST_YAlign (Vertical Alignment) |

<a id="s-7-1-2"></a>

## 7.1.2 — Elements

Source: [Part 4 §7.1.2, printed p. 4964, PDF p. 5753](../../../OpenXmlSpec.pdf#page=5753).

The following elements describe contents of equations.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-1"></a>

## 7.1.2.1 — acc (Accent)

Source: [Part 4 §7.1.2.1, printed p. 4964, PDF p. 5753](../../../OpenXmlSpec.pdf#page=5753).

This element specifies the accent function, consisting of a base and a combining diacritical mark.

**XML:** `m:acc`.

**SDK candidates:** `Math.Accent`.

**Schema declarations:** `CT_Acc`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-2"></a>

## 7.1.2.2 — accPr (Accent Properties)

Source: [Part 4 §7.1.2.2, printed p. 4965, PDF p. 5754](../../../OpenXmlSpec.pdf#page=5754).

This element specifies the properties of the Accent function.

**XML:** `m:accPr`.

**SDK candidates:** `Math.AccentProperties`.

**Schema declarations:** `CT_AccPr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-3"></a>

## 7.1.2.3 — aln (Alignment)

Source: [Part 4 §7.1.2.3, printed p. 4966, PDF p. 5755](../../../OpenXmlSpec.pdf#page=5755).

This element specifies the alignment property on the box function. It is utilized only when the box is designated as an operator emulator. When true, this operator emulator serves as an alignment point; that is, designated alignment points in other equations can be aligned with it.

**XML:** `m:aln`.

**SDK candidates:** `Math.Alignment`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-4"></a>

## 7.1.2.4 — alnScr (Align Scripts)

Source: [Part 4 §7.1.2.4, printed p. 4967, PDF p. 5756](../../../OpenXmlSpec.pdf#page=5756).

This element specifies the alignment of scripts in the subscript/superscript function. When on, subscripts and superscripts are aligned to each other. When off, they are kerned to the shape of the base. If this element is omitted, scripts are not aligned.

**XML:** `m:alnScr`.

**SDK candidates:** `Math.AlignScripts`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-5"></a>

## 7.1.2.5 — argPr (Argument Properties)

Source: [Part 4 §7.1.2.5, printed p. 4968, PDF p. 5757](../../../OpenXmlSpec.pdf#page=5757).

This element specifies any properties of the math argument.

**XML:** `m:argPr`.

**SDK candidates:** `Math.ArgumentProperties`.

**Schema declarations:** `CT_OMathArgPr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-6"></a>

## 7.1.2.6 — argSz (Argument Size)

Source: [Part 4 §7.1.2.6, printed p. 4969, PDF p. 5758](../../../OpenXmlSpec.pdf#page=5758).

This element specifies the size, or script level, of an argument. If the element is omitted, the default argument size is 0.

**XML:** `m:argSz`.

**SDK candidates:** `Math.ArgumentSize`.

**Schema declarations:** `CT_Integer2`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Integer2` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-7"></a>

## 7.1.2.7 — bar (Bar)

Source: [Part 4 §7.1.2.7, printed p. 4970, PDF p. 5759](../../../OpenXmlSpec.pdf#page=5759).

This element specifies the bar function, consisting of a base argument and an overbar or underbar, as in 𝑎and 𝑎.

**XML:** `m:bar`.

**SDK candidates:** `Math.Bar`.

**Schema declarations:** `CT_Bar`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-8"></a>

## 7.1.2.8 — barPr (Bar Properties)

Source: [Part 4 §7.1.2.8, printed p. 4971, PDF p. 5760](../../../OpenXmlSpec.pdf#page=5760).

This element specifies properties of the bar function. If this element is omitted, the bar assumes its default location of top (the mathematical overbar).

**XML:** `m:barPr`.

**SDK candidates:** `Math.BarProperties`.

**Schema declarations:** `CT_BarPr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-9"></a>

## 7.1.2.9 — baseJc (Matrix Base Justification)

Source: [Part 4 §7.1.2.9, printed p. 4972, PDF p. 5761](../../../OpenXmlSpec.pdf#page=5761).

This element specifies the justification of the matrix. Text outside of the matrix can be aligned with the bottom, top, or center of a matrix function. If this element is omitted, the matrix assumes center justification.

**XML:** `m:baseJc`.

**SDK candidates:** `Math.BaseJustification`.

**Schema declarations:** `CT_YAlign`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_YAlign` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-10"></a>

## 7.1.2.10 — begChr (Delimiter Beginning Character)

Source: [Part 4 §7.1.2.10, printed p. 4975, PDF p. 5764](../../../OpenXmlSpec.pdf#page=5764).

This element specifies the beginning, or opening, delimiter character. Mathematical delimiters are enclosing characters such as parentheses, brackets, and braces. If this element is omitted, the default begChr is '('.

**XML:** `m:begChr`.

**SDK candidates:** `Math.BeginChar`.

**Schema declarations:** `CT_Char`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Char` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-11"></a>

## 7.1.2.11 — borderBox (Border-Box Function)

Source: [Part 4 §7.1.2.11, printed p. 4975, PDF p. 5764](../../../OpenXmlSpec.pdf#page=5764).

This element specifies the Border Box function, consisting of a border drawn around an equation, as in 𝑎2 + 𝑏2 = 𝑐2 .

**XML:** `m:borderBox`.

**SDK candidates:** `Math.BorderBox`.

**Schema declarations:** `CT_BorderBox`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-12"></a>

## 7.1.2.12 — borderBoxPr (Border Box Properties)

Source: [Part 4 §7.1.2.12, printed p. 4976, PDF p. 5765](../../../OpenXmlSpec.pdf#page=5765).

This element specifies the properties of the Border Box function, which dictate the types of lines that can be drawn as part of the border.

**XML:** `m:borderBoxPr`.

**SDK candidates:** `Math.BorderBoxProperties`.

**Schema declarations:** `CT_BorderBoxPr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-13"></a>

## 7.1.2.13 — box (Box Function)

Source: [Part 4 §7.1.2.13, printed p. 4977, PDF p. 5766](../../../OpenXmlSpec.pdf#page=5766).

This element specifies the box function, which is used to group components of an equation. A boxed object can (for example) serve as an operator emulator with or without an alignment point, serve as a line break point, have associated argSz, or be grouped such as not to allow line breaks within. The equation 𝑎 == 𝑏 uses a box around the double equal sign.

**XML:** `m:box`.

**SDK candidates:** `Math.Box`.

**Schema declarations:** `CT_Box`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-14"></a>

## 7.1.2.14 — boxPr (Box Properties)

Source: [Part 4 §7.1.2.14, printed p. 4978, PDF p. 5767](../../../OpenXmlSpec.pdf#page=5767).

This element specifies properties of the Box function, for example, whether the Box serves as operator emulator with or without an alignment point, serves as a line break point, or receives the correct spacing for the mathematical differential.

**XML:** `m:boxPr`.

**SDK candidates:** `Math.BoxProperties`.

**Schema declarations:** `CT_BoxPr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-15"></a>

## 7.1.2.15 — brk (Break)

Source: [Part 4 §7.1.2.15, printed p. 4979, PDF p. 5768](../../../OpenXmlSpec.pdf#page=5768).

This element specifies whether there is a line break at the start of a run, or at the start of the Box function, such that the line wraps at the start of the run or function. If this element is omitted, a manual break is not inserted. The line may happen to wrap at this point if the equation exceeds the column width.

**XML:** `m:brk`.

**SDK candidates:** `Math.Break`.

**Schema declarations:** `CT_ManualBreak`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `alnAt` | `ST_Integer255` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-16"></a>

## 7.1.2.16 — brkBin (Break on Binary Operators)

Source: [Part 4 §7.1.2.16, printed p. 4980, PDF p. 5769](../../../OpenXmlSpec.pdf#page=5769).

This element specifies how binary operators are treated when they coincide with a line break. If this element is omitted, the line break occurs before the binary operator. That is, the binary operator is the first element on the wrapped line.

**XML:** `m:brkBin`.

**SDK candidates:** `Math.BreakBinary`.

**Schema declarations:** `CT_BreakBin`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_BreakBin` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-17"></a>

## 7.1.2.17 — brkBinSub (Break on Binary Subtraction)

Source: [Part 4 §7.1.2.17, printed p. 4981, PDF p. 5770](../../../OpenXmlSpec.pdf#page=5770).

This element specifies how the subtraction operator is treated when it coincides with a line break, when brkBin is set to repeat. If this element is omitted, the subtraction operator is repeated before and after the break.

**XML:** `m:brkBinSub`.

**SDK candidates:** `Math.BreakBinarySubtraction`.

**Schema declarations:** `CT_BreakBinSub`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_BreakBinSub` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-18"></a>

## 7.1.2.18 — cGp (Matrix Column Gap)

Source: [Part 4 §7.1.2.18, printed p. 4982, PDF p. 5771](../../../OpenXmlSpec.pdf#page=5771).

The additional (custom) column gap spacing information; the default is'0'.

**XML:** `m:cGp`.

**SDK candidates:** `Math.ColumnGap`.

**Schema declarations:** `CT_UnSignedInteger`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_UnSignedInteger` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-19"></a>

## 7.1.2.19 — cGpRule (Matrix Column Gap Rule)

Source: [Part 4 §7.1.2.19, printed p. 4983, PDF p. 5772](../../../OpenXmlSpec.pdf#page=5772).

This element specifies the type of horizontal spacing between columns in a matrix. Type of gap (horizontal spacing) between columns of a Matrix; the default is '0'.

**XML:** `m:cGpRule`.

**SDK candidates:** `Math.ColumnGapRule`.

**Schema declarations:** `CT_SpacingRule`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_SpacingRule` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-20"></a>

## 7.1.2.20 — chr (Accent Character)

Source: [Part 4 §7.1.2.20, printed p. 4984, PDF p. 5773](../../../OpenXmlSpec.pdf#page=5773).

This element specifies the type of combining diacritical mark attached to the base of the accent function. If this property is omitted, the default accent character is U+0302.

**XML:** `m:chr`.

**SDK candidates:** `Math.AccentChar`.

**Schema declarations:** `CT_Char`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Char` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-21"></a>

## 7.1.2.21 — count (Matrix Column Count)

Source: [Part 4 §7.1.2.21, printed p. 4985, PDF p. 5774](../../../OpenXmlSpec.pdf#page=5774).

This element specifies the number of columns to which a property applies.

**XML:** `m:count`.

**SDK candidates:** `Math.MatrixColumnCount`.

**Schema declarations:** `CT_Integer255`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Integer255` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-22"></a>

## 7.1.2.22 — cSp (Matrix Column Spacing)

Source: [Part 4 §7.1.2.22, printed p. 4986, PDF p. 5775](../../../OpenXmlSpec.pdf#page=5775).

This element specifies the minimum spacing between the edge of one column and the corresponding edge of the adjacent column. Additional spacing can be added to enhance appearance. If this element is omitted, the default is column spacing is '0'.

**XML:** `m:cSp`.

**SDK candidates:** `Math.ColumnSpacing`.

**Schema declarations:** `CT_UnSignedInteger`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_UnSignedInteger` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-23"></a>

## 7.1.2.23 — ctrlPr (Control Properties)

Source: [Part 4 §7.1.2.23, printed p. 4987, PDF p. 5776](../../../OpenXmlSpec.pdf#page=5776).

This element specifies properties on control characters; that is, object characters that cannot be selected. Examples of control characters are n-ary operators (excluding their limits and bases), fraction bars (excluding the numerator and denominator), and grouping characters (excluding the base). ctrlPr allows formatting properties to be stored on these control characters. The control character inherits its formatting from the paragraph formatting; ctrlPr contains the formatting differences between the control character and the paragraph formatting.

**XML:** `m:ctrlPr`.

**SDK candidates:** `Math.ControlProperties`.

**Schema declarations:** `CT_CtrlPr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-24"></a>

## 7.1.2.24 — d (Delimiter Function)

Source: [Part 4 §7.1.2.24, printed p. 4988, PDF p. 5777](../../../OpenXmlSpec.pdf#page=5777).

This element specifies the delimiter function, consisting of opening and closing delimiters (such as parentheses, braces, brackets, and vertical bars), and an element contained inside. The delimiter may have more than one element, with a designated separator character between each element.

**XML:** `m:d`.

**SDK candidates:** `Math.Delimiter`.

**Schema declarations:** `CT_D`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-25"></a>

## 7.1.2.25 — defJc (Default Justification)

Source: [Part 4 §7.1.2.25, printed p. 4989, PDF p. 5778](../../../OpenXmlSpec.pdf#page=5778).

This element specifies the default justification of display math, at the document level. Individual equations can overrule the default setting. Display math can be left justified, right justified, centered, or centered as a group. When display math is centered as a group, the equations are left aligned within a block, and the entire block is centered with respect to column margins. If this element is omitted, the equations are centered as a group.

**XML:** `m:defJc`.

**SDK candidates:** `Math.DefaultJustification`.

**Schema declarations:** `CT_OMathJc`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Jc` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-26"></a>

## 7.1.2.26 — deg (Degree)

Source: [Part 4 §7.1.2.26, printed p. 4990, PDF p. 5779](../../../OpenXmlSpec.pdf#page=5779).

This element specifies the degree in the mathematical radical, for example the 3 in 𝑥 3 (XML representation is below). This element is optional. When omitted, the square root function, as in 𝑥, is assumed.

**XML:** `m:deg`.

**SDK candidates:** `Math.Degree`.

**Schema declarations:** `CT_OMathArg`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-27"></a>

## 7.1.2.27 — degHide (Hide Degree)

Source: [Part 4 §7.1.2.27, printed p. 4993, PDF p. 5782](../../../OpenXmlSpec.pdf#page=5782).

This element specifies the per-object option to hide the degree of a radical. Every rad has a deg, but the deg can appear or not appear. When degHide is set to 'on,' the degree is not shown, as in 𝑥 (XML shown below). When degHide is omitted, the default is 'off'; that is, the degree is not hidden.

**XML:** `m:degHide`.

**SDK candidates:** `Math.HideDegree`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-28"></a>

## 7.1.2.28 — den (Denominator)

Source: [Part 4 §7.1.2.28, printed p. 4994, PDF p. 5783](../../../OpenXmlSpec.pdf#page=5783).

This element specifies the denominator of a fraction.

**XML:** `m:den`.

**SDK candidates:** `Math.Denominator`.

**Schema declarations:** `CT_OMathArg`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-29"></a>

## 7.1.2.29 — diff (Differential)

Source: [Part 4 §7.1.2.29, printed p. 4996, PDF p. 5785](../../../OpenXmlSpec.pdf#page=5785).

The element specifies the differential property on box. When 'on,' the box acts as a differential (e.g., 𝑑𝑥 in an integrand), and receives the appropriate horizontal spacing for the mathematical differential. When this property is omitted, the box is not treated as a differential.

**XML:** `m:diff`.

**SDK candidates:** `Math.Differential`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-30"></a>

## 7.1.2.30 — dispDef (Use Display Math Defaults)

Source: [Part 4 §7.1.2.30, printed p. 4998, PDF p. 5787](../../../OpenXmlSpec.pdf#page=5787).

This element specifies the document-level property to overwrite paragraph settings for equations. When omitted, this element is set to 'on' and special math settings are applied.

**XML:** `m:dispDef`.

**SDK candidates:** `Math.DisplayDefaults`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-31"></a>

## 7.1.2.31 — dPr (Delimiter Properties)

Source: [Part 4 §7.1.2.31, printed p. 4999, PDF p. 5788](../../../OpenXmlSpec.pdf#page=5788).

This element specifies the properties of d, including the enclosing and separating characters, and the properties that affect the shape of the delimiters.

**XML:** `m:dPr`.

**SDK candidates:** `Math.DelimiterProperties`.

**Schema declarations:** `CT_DPr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-32"></a>

## 7.1.2.32 — e (Base (Argument))

Source: [Part 4 §7.1.2.32, printed p. 4999, PDF p. 5788](../../../OpenXmlSpec.pdf#page=5788).

This element specifies the base argument of a mathematical function.

**XML:** `m:e`.

**SDK candidates:** `Math.Base`.

**Schema declarations:** `CT_OMathArg`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-33"></a>

## 7.1.2.33 — endChr (Delimiter Ending Character)

Source: [Part 4 §7.1.2.33, printed p. 5002, PDF p. 5791](../../../OpenXmlSpec.pdf#page=5791).

This element specifies the ending, or closing, delimiter character. Mathematical delimiters are enclosing characters such as parentheses, brackets, and braces. If this element is omitted, the default endChr is ')'.

**XML:** `m:endChr`.

**SDK candidates:** `Math.EndChar`.

**Schema declarations:** `CT_Char`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Char` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-34"></a>

## 7.1.2.34 — eqArr (Equation-Array Function)

Source: [Part 4 §7.1.2.34, printed p. 5003, PDF p. 5792](../../../OpenXmlSpec.pdf#page=5792).

This element specifies the Equation-Array function, an object consisting of one or more equations that can be vertically justified as a unit respect to surrounding text on the line. Alignment of multiple points within each equation can occur within the equation array.

**XML:** `m:eqArr`.

**SDK candidates:** `Math.EquationArray`.

**Schema declarations:** `CT_EqArr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-35"></a>

## 7.1.2.35 — eqArrPr (Equation Array Properties)

Source: [Part 4 §7.1.2.35, printed p. 5004, PDF p. 5793](../../../OpenXmlSpec.pdf#page=5793).

This element specifies the properties of the equation array object, including the vertical justification of the object and layout inside the object.

**XML:** `m:eqArrPr`.

**SDK candidates:** `Math.EquationArrayProperties`.

**Schema declarations:** `CT_EqArrPr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-36"></a>

## 7.1.2.36 — f (Fraction Function)

Source: [Part 4 §7.1.2.36, printed p. 5005, PDF p. 5794](../../../OpenXmlSpec.pdf#page=5794).

This element specifies the fraction object, consisting of a numerator and denominator separated by a fraction bar. The fraction bar can be horizontal or diagonal, depending on the fraction properties. The fraction object is also used to represent the stack function, which places one element above another, with no fraction bar.

**XML:** `m:f`.

**SDK candidates:** `Math.Fraction`.

**Schema declarations:** `CT_F`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-37"></a>

## 7.1.2.37 — fName (Function Name)

Source: [Part 4 §7.1.2.37, printed p. 5006, PDF p. 5795](../../../OpenXmlSpec.pdf#page=5795).

This element specifies the name of the function in the Function-Apply object func. For example, function names are sin and cos.

**XML:** `m:fName`.

**SDK candidates:** `Math.FunctionName`.

**Schema declarations:** `CT_OMathArg`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-38"></a>

## 7.1.2.38 — fPr (Fraction Properties)

Source: [Part 4 §7.1.2.38, printed p. 5009, PDF p. 5798](../../../OpenXmlSpec.pdf#page=5798).

This element specifies the properties of the fraction function f. Properties of the Fraction function include the type or style of the fraction. The fraction bar can be horizontal or diagonal, depending on the fraction properties. The fraction object is also used to represent the stack function, which places one element above another, with no fraction bar.

**XML:** `m:fPr`.

**SDK candidates:** `Math.FractionProperties`.

**Schema declarations:** `CT_FPr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-39"></a>

## 7.1.2.39 — func (Function Apply Function)

Source: [Part 4 §7.1.2.39, printed p. 5010, PDF p. 5799](../../../OpenXmlSpec.pdf#page=5799).

This element specifies the Function-Apply function, which consists of a function name and an argument acted upon.

**XML:** `m:func`.

**SDK candidates:** `Math.MathFunction`.

**Schema declarations:** `CT_Func`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-40"></a>

## 7.1.2.40 — funcPr (Function Properties)

Source: [Part 4 §7.1.2.40, printed p. 5011, PDF p. 5800](../../../OpenXmlSpec.pdf#page=5800).

This element specifies properties such as ctrlPr that can be stored on the function apply object func.

**XML:** `m:funcPr`.

**SDK candidates:** `Math.FunctionProperties`.

**Schema declarations:** `CT_FuncPr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-41"></a>

## 7.1.2.41 — groupChr (Group-Character Function)

Source: [Part 4 §7.1.2.41, printed p. 5011, PDF p. 5800](../../../OpenXmlSpec.pdf#page=5800).

This element specifies the Group-Character function, consisting of a character drawn above or below text, often with the purpose of visually grouping items.

**XML:** `m:groupChr`.

**SDK candidates:** `Math.GroupChar`.

**Schema declarations:** `CT_GroupChr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-42"></a>

## 7.1.2.42 — groupChrPr (Group-Character Properties)

Source: [Part 4 §7.1.2.42, printed p. 5012, PDF p. 5801](../../../OpenXmlSpec.pdf#page=5801).

This element specifies the properties of the Group-Character function groupChr. These properties can be used to specify the character placed above or below the argument, and the position of the character. When omitted, U+23DF is used as the chr and its pos is set to bot.

**XML:** `m:groupChrPr`.

**SDK candidates:** `Math.GroupCharProperties`.

**Schema declarations:** `CT_GroupChrPr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-43"></a>

## 7.1.2.43 — grow (n-ary Grow)

Source: [Part 4 §7.1.2.43, printed p. 5013, PDF p. 5802](../../../OpenXmlSpec.pdf#page=5802).

This element specifies the growth property of n-ary operators at the document level. When off, n-ary operators such as integrals and summations do not grow to match the size of their operand height. When on, the n-ary operator grows vertically to match its operand height. If this property is omitted, grow is set to off.

**XML:** `m:grow`.

**SDK candidates:** `Math.GrowOperators`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-44"></a>

## 7.1.2.44 — hideBot (Hide Bottom Edge)

Source: [Part 4 §7.1.2.44, printed p. 5014, PDF p. 5803](../../../OpenXmlSpec.pdf#page=5803).

This element specifies the hidden or shown state of the bottom edge of borderBox. When this element is omitted, the bottom edge is shown. When on, the bottom border is hidden, as in 𝑎𝑏𝑐 .

**XML:** `m:hideBot`.

**SDK candidates:** `Math.HideBottom`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-45"></a>

## 7.1.2.45 — hideLeft (Hide Left Edge)

Source: [Part 4 §7.1.2.45, printed p. 5015, PDF p. 5804](../../../OpenXmlSpec.pdf#page=5804).

This element specifies the hidden or shown state of the left edge of borderBox. When this element is omitted, the edge is shown. When on, the left border is hidden, as in 𝑎𝑏𝑐 .

**XML:** `m:hideLeft`.

**SDK candidates:** `Math.HideLeft`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-46"></a>

## 7.1.2.46 — hideRight (Hide Right Edge)

Source: [Part 4 §7.1.2.46, printed p. 5015, PDF p. 5804](../../../OpenXmlSpec.pdf#page=5804).

This element specifies the hidden or shown state of the right edge of borderBox. When this element is omitted, the edge is shown. When on, the right border is hidden, as in 𝑎𝑏𝑐.

**XML:** `m:hideRight`.

**SDK candidates:** `Math.HideRight`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-47"></a>

## 7.1.2.47 — hideTop (Hide Top Edge)

Source: [Part 4 §7.1.2.47, printed p. 5016, PDF p. 5805](../../../OpenXmlSpec.pdf#page=5805).

This element specifies the hidden or shown state of the top edge of borderBox. When this element is omitted, the edge is shown. When on, the top border is hidden, as in 𝑎𝑏𝑐 .

**XML:** `m:hideTop`.

**SDK candidates:** `Math.HideTop`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-48"></a>

## 7.1.2.48 — interSp (Inter-Equation Spacing)

Source: [Part 4 §7.1.2.48, printed p. 5017, PDF p. 5806](../../../OpenXmlSpec.pdf#page=5806).

This element specifies spacing between equations within a display math paragraph, in twips.

**XML:** `m:interSp`.

**SDK candidates:** `Math.InterSpacing`.

**Schema declarations:** `CT_TwipsMeasure`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TwipsMeasure` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-49"></a>

## 7.1.2.49 — intLim (Integral Limit Locations)

Source: [Part 4 §7.1.2.49, printed p. 5018, PDF p. 5807](../../../OpenXmlSpec.pdf#page=5807).

This element specifies the document setting for the default placement of integral limits, when converted from a linear format to a two-dimensional output. Limits can be either centered above and below the integral, or positioned just to the right of the operator, as in: 𝑥 𝑑𝑥 𝑏 𝑎 𝑥 𝑑𝑥 𝑏 𝑎 When this integral object is written linearly, as ∫ _𝑎^𝑏, the placement of limits is ambiguous. intLim is a document-level property that specifies the default positioning. When this …

**XML:** `m:intLim`.

**SDK candidates:** `Math.IntegralLimitLocation`.

**Schema declarations:** `CT_LimLoc`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_LimLoc` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-50"></a>

## 7.1.2.50 — intraSp (Intra-Equation Spacing)

Source: [Part 4 §7.1.2.50, printed p. 5019, PDF p. 5808](../../../OpenXmlSpec.pdf#page=5808).

This element specifies the spacing between adjacent display math paragraphs, in twips.

**XML:** `m:intraSp`.

**SDK candidates:** `Math.IntraSpacing`.

**Schema declarations:** `CT_TwipsMeasure`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TwipsMeasure` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-51"></a>

## 7.1.2.51 — jc (Justification)

Source: [Part 4 §7.1.2.51, printed p. 5019, PDF p. 5808](../../../OpenXmlSpec.pdf#page=5808).

This element specifies justification of the math paragraph (a series of adjacent equations within the same paragraph). A math paragraph can be Left Justified, Right Justified, Centered, or Centered as Group. If this element is omitted, the math paragraph is Centered as Group. This means that the equations can be aligned with respect to each other, but the entire group of equations is centered as a whole.

**XML:** `m:jc`.

**SDK candidates:** `Math.Justification`.

**Schema declarations:** `CT_OMathJc`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Jc` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-52"></a>

## 7.1.2.52 — lim (Limit (Lower))

Source: [Part 4 §7.1.2.52, printed p. 5020, PDF p. 5809](../../../OpenXmlSpec.pdf#page=5809).

This element specifies the lower limit of the limLow function.

**XML:** `m:lim`.

**SDK candidates:** `Math.Limit`.

**Schema declarations:** `CT_OMathArg`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-53"></a>

## 7.1.2.53 — limLoc (n-ary Limit Location)

Source: [Part 4 §7.1.2.53, printed p. 5022, PDF p. 5811](../../../OpenXmlSpec.pdf#page=5811).

This element specifies the location of limits in n-ary operators. Limits can be either centered above and below the n-ary operator, or positioned just to the right of the operator, as in: 𝑥𝑛 𝑛 𝑖 = 0 𝑥𝑛 𝑛 𝑖 = 0 When this element is omitted, the default location is undOvr.

**XML:** `m:limLoc`.

**SDK candidates:** `Math.LimitLocation`.

**Schema declarations:** `CT_LimLoc`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_LimLoc` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-54"></a>

## 7.1.2.54 — limLow (Lower-Limit Function)

Source: [Part 4 §7.1.2.54, printed p. 5023, PDF p. 5812](../../../OpenXmlSpec.pdf#page=5812).

This element specifies the Lower-Limit function, consisting of text on the baseline and reduced-size text immediately below it. Examples of limLow include lim 𝑛→∞ and max 0≤𝑥≤1 .

**XML:** `m:limLow`.

**SDK candidates:** `Math.LimitLower`.

**Schema declarations:** `CT_LimLow`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-55"></a>

## 7.1.2.55 — limLowPr (Lower Limit Properties)

Source: [Part 4 §7.1.2.55, printed p. 5024, PDF p. 5813](../../../OpenXmlSpec.pdf#page=5813).

This element specifies control properties (ctrlPr) that can be stored on the Lower Limit (limLow).

**XML:** `m:limLowPr`.

**SDK candidates:** `Math.LimitLowerProperties`.

**Schema declarations:** `CT_LimLowPr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-56"></a>

## 7.1.2.56 — limUpp (Upper-Limit Function)

Source: [Part 4 §7.1.2.56, printed p. 5024, PDF p. 5813](../../../OpenXmlSpec.pdf#page=5813).

This element specifies the Upper-Limit function, consisting of text on the baseline and reduced-size text immediately above it.

**XML:** `m:limUpp`.

**SDK candidates:** `Math.LimitUpper`.

**Schema declarations:** `CT_LimUpp`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-57"></a>

## 7.1.2.57 — limUppPr (Upper Limit Properties)

Source: [Part 4 §7.1.2.57, printed p. 5025, PDF p. 5814](../../../OpenXmlSpec.pdf#page=5814).

This element specifies control properties (ctrlPr) that can be stored on the Upper Limit (limUpp).

**XML:** `m:limUppPr`.

**SDK candidates:** `Math.LimitUpperProperties`.

**Schema declarations:** `CT_LimUppPr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-58"></a>

## 7.1.2.58 — lit (Literal)

Source: [Part 4 §7.1.2.58, printed p. 5026, PDF p. 5815](../../../OpenXmlSpec.pdf#page=5815).

This element specifies that the characters in the run are literal; that is, they are to be interpreted literally and not take on any special mathematical meaning such as operators or characters that trigger conversion to a 2- dimensional format.

**XML:** `m:lit`.

**SDK candidates:** `Math.Literal`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-59"></a>

## 7.1.2.59 — lMargin (Left Margin)

Source: [Part 4 §7.1.2.59, printed p. 5027, PDF p. 5816](../../../OpenXmlSpec.pdf#page=5816).

This element specifies the left margin for math, in twips. Math margins are added to the paragraph settings for margins.

**XML:** `m:lMargin`.

**SDK candidates:** `Math.LeftMargin`.

**Schema declarations:** `CT_TwipsMeasure`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TwipsMeasure` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-60"></a>

## 7.1.2.60 — m (Matrix Function)

Source: [Part 4 §7.1.2.60, printed p. 5027, PDF p. 5816](../../../OpenXmlSpec.pdf#page=5816).

This element specifies the Matrix function, consisting of one or more elements laid out in one or more rows and one or more columns.

**XML:** `m:m`.

**SDK candidates:** `Math.Matrix`.

**Schema declarations:** `CT_M`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-61"></a>

## 7.1.2.61 — mathFont (Math Font)

Source: [Part 4 §7.1.2.61, printed p. 5029, PDF p. 5818](../../../OpenXmlSpec.pdf#page=5818).

This element specifies the default math font to be used in the document.

**XML:** `m:mathFont`.

**SDK candidates:** `Math.MathFont`.

**Schema declarations:** `CT_String`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-62"></a>

## 7.1.2.62 — mathPr (Math Properties)

Source: [Part 4 §7.1.2.62, printed p. 5030, PDF p. 5819](../../../OpenXmlSpec.pdf#page=5819).

This element specifies the document-level properties for all math in the document.

**XML:** `m:mathPr`.

**SDK candidates:** `Math.MathProperties`.

**Schema declarations:** `CT_MathPr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-63"></a>

## 7.1.2.63 — maxDist (Maximum Distribution)

Source: [Part 4 §7.1.2.63, printed p. 5031, PDF p. 5820](../../../OpenXmlSpec.pdf#page=5820).

This element specifies Equation Array Maximum Distribution. When on, the equation array is spaced to the maximum width of the containing element (page, column, cell, etc.). When this element is omitted, Equation Array Maximum Distribution is off.

**XML:** `m:maxDist`.

**SDK candidates:** `Math.MaxDistribution`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-64"></a>

## 7.1.2.64 — mc (Matrix Column)

Source: [Part 4 §7.1.2.64, printed p. 5032, PDF p. 5821](../../../OpenXmlSpec.pdf#page=5821).

This element specifies a single column in a matrix m.

**XML:** `m:mc`.

**SDK candidates:** `Math.MatrixColumn`.

**Schema declarations:** `CT_MC`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-65"></a>

## 7.1.2.65 — mcJc (Matrix Column Justification)

Source: [Part 4 §7.1.2.65, printed p. 5034, PDF p. 5823](../../../OpenXmlSpec.pdf#page=5823).

This element specifies the justification of a matrix column (or group of matrix columns) mc. When this element is omitted, the column is centered. The matrix below has three columns. The leftmost column is left-justified, the rightmost column is right-justified, and the center column is centered: 1 1 1 23 23 23 456 456 456

**XML:** `m:mcJc`.

**SDK candidates:** `Math.MatrixColumnJustification`.

**Schema declarations:** `CT_XAlign`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_XAlign` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-66"></a>

## 7.1.2.66 — mcPr (Matrix Column Properties)

Source: [Part 4 §7.1.2.66, printed p. 5036, PDF p. 5825](../../../OpenXmlSpec.pdf#page=5825).

This element specifies the properties of the matrix column mn, including the number of columns and the type of justification.

**XML:** `m:mcPr`.

**SDK candidates:** `Math.MatrixColumnProperties`.

**Schema declarations:** `CT_MCPr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-67"></a>

## 7.1.2.67 — mcs (Matrix Columns)

Source: [Part 4 §7.1.2.67, printed p. 5036, PDF p. 5825](../../../OpenXmlSpec.pdf#page=5825).

This element specifies the collection of columns of the matrix m.

**XML:** `m:mcs`.

**SDK candidates:** `Math.MatrixColumns`.

**Schema declarations:** `CT_MCS`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-68"></a>

## 7.1.2.68 — mPr (Matrix Properties)

Source: [Part 4 §7.1.2.68, printed p. 5038, PDF p. 5827](../../../OpenXmlSpec.pdf#page=5827).

This element specifies properties of the matrix m, including the justification of the matrix and the layout of elements within the matrix.

**XML:** `m:mPr`.

**SDK candidates:** `Math.MatrixProperties`.

**Schema declarations:** `CT_MPr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-69"></a>

## 7.1.2.69 — mr (Matrix Row)

Source: [Part 4 §7.1.2.69, printed p. 5039, PDF p. 5828](../../../OpenXmlSpec.pdf#page=5828).

This element specifies a single row of the matrix m.

**XML:** `m:mr`.

**SDK candidates:** `Math.MatrixRow`.

**Schema declarations:** `CT_MR`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-70"></a>

## 7.1.2.70 — nary (n-ary Operator Function)

Source: [Part 4 §7.1.2.70, printed p. 5041, PDF p. 5830](../../../OpenXmlSpec.pdf#page=5830).

This element specifies an n-ary object, consisting of an n-ary object, a base (or operand), and optional upper and lower limits. Examples of n-ary objects are: ∫ 𝑥 𝑑𝑥 1 0 , 𝑛 𝑘 𝑘 , 𝐴𝑘 𝑛 𝑘=1 , and 𝑋𝑛 ∩ 𝑌𝑛 𝑚 =1 .

**XML:** `m:nary`.

**SDK candidates:** `Math.Nary`.

**Schema declarations:** `CT_Nary`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-71"></a>

## 7.1.2.71 — naryLim (n-ary Limit Location)

Source: [Part 4 §7.1.2.71, printed p. 5042, PDF p. 5831](../../../OpenXmlSpec.pdf#page=5831).

This element specifies the document setting for the default placement of n-ary limits other than integrals (since integrals are most often written as subSup and other n-ary operators are most often written as undOvr), when converted from a linear format to a two-dimensional output. Limits can be either centered above and below the n-ary operator, or positioned just to the right of the operator, as in: 𝑥𝑖 𝑛 𝑖=0 𝑥𝑖 𝑛 𝑖=0 When this integral object is written linearly, as …

**XML:** `m:naryLim`.

**SDK candidates:** `Math.NaryLimitLocation`.

**Schema declarations:** `CT_LimLoc`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_LimLoc` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-72"></a>

## 7.1.2.72 — naryPr (n-ary Properties)

Source: [Part 4 §7.1.2.72, printed p. 5043, PDF p. 5832](../../../OpenXmlSpec.pdf#page=5832).

This element specifies the properties of the n-ary object, including the type of n-ary operator that is used, the shape and height of the operator, the location of limits, and whether limits are shown or hidden.

**XML:** `m:naryPr`.

**SDK candidates:** `Math.NaryProperties`.

**Schema declarations:** `CT_NaryPr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-73"></a>

## 7.1.2.73 — noBreak (No Break)

Source: [Part 4 §7.1.2.73, printed p. 5044, PDF p. 5833](../../../OpenXmlSpec.pdf#page=5833).

This property specifies the "unbreakable" property on the Box function box. When on, no line breaks can occur within the box. This can be important for operator emulators that consist of more than one binary operator. When this element is not specified, breaks can occur inside box.

**XML:** `m:noBreak`.

**SDK candidates:** `Math.NoBreak`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-74"></a>

## 7.1.2.74 — nor (Normal Text)

Source: [Part 4 §7.1.2.74, printed p. 5045, PDF p. 5834](../../../OpenXmlSpec.pdf#page=5834).

This element specifies that the run is normal text, i.e., math italics and math spacing are not applied. In a normal text run, no characters will trigger reformatting of a linear expression into a two-dimensional expression.

**XML:** `m:nor`.

**SDK candidates:** `Math.NormalText`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-75"></a>

## 7.1.2.75 — num (Numerator)

Source: [Part 4 §7.1.2.75, printed p. 5046, PDF p. 5835](../../../OpenXmlSpec.pdf#page=5835).

This element specifies the numerator of the Fraction function f.

**XML:** `m:num`.

**SDK candidates:** `Math.Numerator`.

**Schema declarations:** `CT_OMathArg`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-76"></a>

## 7.1.2.76 — objDist (Object Distribution)

Source: [Part 4 §7.1.2.76, printed p. 5048, PDF p. 5837](../../../OpenXmlSpec.pdf#page=5837).

This element specifies Equation Array Object Distribution. When on, the contents of the equation array are spaced to the maximum width of the equation array object. When this element is omitted, the equation array does not receive object distribution.

**XML:** `m:objDist`.

**SDK candidates:** `Math.ObjectDistribution`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-77"></a>

## 7.1.2.77 — oMath (Office Math)

Source: [Part 4 §7.1.2.77, printed p. 5049, PDF p. 5838](../../../OpenXmlSpec.pdf#page=5838).

This element specifies an equation or mathematical expression. All equations are surrounded by oMath tags.

**XML:** `m:oMath`.

**SDK candidates:** `Math.OfficeMath`.

**Schema declarations:** `CT_OMath`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-78"></a>

## 7.1.2.78 — oMathPara (Math Paragraph)

Source: [Part 4 §7.1.2.78, printed p. 5051, PDF p. 5840](../../../OpenXmlSpec.pdf#page=5840).

This element specifies a math paragraph, one or more display equations within a single paragraph.

**XML:** `m:oMathPara`.

**SDK candidates:** `Math.Paragraph`.

**Schema declarations:** `CT_OMathPara`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-79"></a>

## 7.1.2.79 — oMathParaPr (Office Math Paragraph Properties)

Source: [Part 4 §7.1.2.79, printed p. 5052, PDF p. 5841](../../../OpenXmlSpec.pdf#page=5841).

This property specifies properties of the math paragraph oMathPara, including justification jc.

**XML:** `m:oMathParaPr`.

**SDK candidates:** `Math.ParagraphProperties`.

**Schema declarations:** `CT_OMathParaPr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-80"></a>

## 7.1.2.80 — opEmu (Operator Emulator)

Source: [Part 4 §7.1.2.80, printed p. 5052, PDF p. 5841](../../../OpenXmlSpec.pdf#page=5841).

This element specifies the Operator Emulator property on box. When on, the box and its contents behave as a single operator and inherit the properties of an operator. This means, for example, that the character can serve as a point for a line break and can be aligned to other operators. Operator Emulators are often used when one or more glyphs combine to form an operator, such as ==. The following equation uses an Operator Emulator: 𝑎 == 𝑏

**XML:** `m:opEmu`.

**SDK candidates:** `Math.OperatorEmulator`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-81"></a>

## 7.1.2.81 — phant (Phantom Function)

Source: [Part 4 §7.1.2.81, printed p. 5053, PDF p. 5842](../../../OpenXmlSpec.pdf#page=5842).

This element specifies the phantom function. phant has two primary uses: adding the spacing of the phantom base e without displaying that base; and suppressing part of the glyph from spacing considerations.

**XML:** `m:phant`.

**SDK candidates:** `Math.Phantom`.

**Schema declarations:** `CT_Phant`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-82"></a>

## 7.1.2.82 — phantPr (Phantom Properties)

Source: [Part 4 §7.1.2.82, printed p. 5054, PDF p. 5843](../../../OpenXmlSpec.pdf#page=5843).

This element specifies properties of the Phantom function, including whether the phantom is hidden or visible, and the amount of space that is taken into account when laying out text and objects around phantoms.

**XML:** `m:phantPr`.

**SDK candidates:** `Math.PhantomProperties`.

**Schema declarations:** `CT_PhantPr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-83"></a>

## 7.1.2.83 — plcHide (Hide Placeholders (Matrix))

Source: [Part 4 §7.1.2.83, printed p. 5054, PDF p. 5843](../../../OpenXmlSpec.pdf#page=5843).

This element specifies the Hide Placeholders property on a matrix m. When this property is on, placeholders do not appear in the matrix. If this element is omitted, placeholders do appear such that the locations where text can be inserted are made visible.

**XML:** `m:plcHide`.

**SDK candidates:** `Math.HidePlaceholder`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-84"></a>

## 7.1.2.84 — pos (Position (Bar))

Source: [Part 4 §7.1.2.84, printed p. 5055, PDF p. 5844](../../../OpenXmlSpec.pdf#page=5844).

This element specifies the position of the bar in the bar object; the default is 'top,' signifying the mathematical overbar.

**XML:** `m:pos`.

**SDK candidates:** `Math.Position`.

**Schema declarations:** `CT_TopBot`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TopBot` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-85"></a>

## 7.1.2.85 — postSp (Post-Equation Spacing)

Source: [Part 4 §7.1.2.85, printed p. 5056, PDF p. 5845](../../../OpenXmlSpec.pdf#page=5845).

This element specifies the spacing after math paragraph, in twips

**XML:** `m:postSp`.

**SDK candidates:** `Math.PostSpacing`.

**Schema declarations:** `CT_TwipsMeasure`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TwipsMeasure` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-86"></a>

## 7.1.2.86 — preSp (Pre-Equation Spacing)

Source: [Part 4 §7.1.2.86, printed p. 5057, PDF p. 5846](../../../OpenXmlSpec.pdf#page=5846).

This element specifies the spacing before a math paragraph, in twips

**XML:** `m:preSp`.

**SDK candidates:** `Math.PreSpacing`.

**Schema declarations:** `CT_TwipsMeasure`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TwipsMeasure` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-87"></a>

## 7.1.2.87 — r (Run)

Source: [Part 4 §7.1.2.87, printed p. 5057, PDF p. 5846](../../../OpenXmlSpec.pdf#page=5846).

This element specifies a run of math text.

**XML:** `m:r`.

**SDK candidates:** `Math.Run`.

**Schema declarations:** `CT_R`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-88"></a>

## 7.1.2.88 — rad (Radical Function)

Source: [Part 4 §7.1.2.88, printed p. 5059, PDF p. 5848](../../../OpenXmlSpec.pdf#page=5848).

This element specifies the radical function, consisting of a radical, a base e, and an optional degree deg.

**XML:** `m:rad`.

**SDK candidates:** `Math.Radical`.

**Schema declarations:** `CT_Rad`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-89"></a>

## 7.1.2.89 — radPr (Radical Properties)

Source: [Part 4 §7.1.2.89, printed p. 5060, PDF p. 5849](../../../OpenXmlSpec.pdf#page=5849).

This element specifies properties of the Radical function rad, including the hidden or shown state of the degree deg.

**XML:** `m:radPr`.

**SDK candidates:** `Math.RadicalProperties`.

**Schema declarations:** `CT_RadPr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-90"></a>

## 7.1.2.90 — rMargin (Right Margin)

Source: [Part 4 §7.1.2.90, printed p. 5060, PDF p. 5849](../../../OpenXmlSpec.pdf#page=5849).

This element specifies the right margin for math, in twips. Math margins are added to the paragraph settings for margins.

**XML:** `m:rMargin`.

**SDK candidates:** `Math.RightMargin`.

**Schema declarations:** `CT_TwipsMeasure`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TwipsMeasure` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-91"></a>

## 7.1.2.91 — rPr (Run Properties)

Source: [Part 4 §7.1.2.91, printed p. 5061, PDF p. 5850](../../../OpenXmlSpec.pdf#page=5850).

This element specifies the properties of the math run r.

**XML:** `m:rPr`.

**SDK candidates:** `Math.RunProperties`.

**Schema declarations:** `CT_RPR`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-92"></a>

## 7.1.2.92 — rSp (Row Spacing (Equation Array))

Source: [Part 4 §7.1.2.92, printed p. 5062, PDF p. 5851](../../../OpenXmlSpec.pdf#page=5851).

This element specifies spacing between rows of an equation array eqArr; it is used only when rSpRule is set to 3 (exactly; in which case the unit of measure is points) or 4 (Multiple; in which case the unit of measure is lines). If this element is omitted, single line spacing is used in the equation array, and no additional spacing is used in the layout of rows.

**XML:** `m:rSp`.

**SDK candidates:** `Math.RowSpacing`.

**Schema declarations:** `CT_UnSignedInteger`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_UnSignedInteger` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-93"></a>

## 7.1.2.93 — rSpRule (Row Spacing Rule)

Source: [Part 4 §7.1.2.93, printed p. 5063, PDF p. 5852](../../../OpenXmlSpec.pdf#page=5852).

This element specifies the type of vertical spacing between columns in a matrix. The following table demonstrates possible values of rSpRule along with their definitions and examples. Value Line spacing between rows Example (non-normative) 0 Single line gap 1 2 3 4 1 1.5 line gap 1 2 3 4 2 2 line gap 1 2 3 4 3 Exactly (rely on value of rGp, measured in points) 1 2 3 4 4 Multiple (rely on value of rGp, measured …

**XML:** `m:rSpRule`.

**SDK candidates:** `Math.RowSpacingRule`.

**Schema declarations:** `CT_SpacingRule`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_SpacingRule` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-94"></a>

## 7.1.2.94 — scr (Script)

Source: [Part 4 §7.1.2.94, printed p. 5064, PDF p. 5853](../../../OpenXmlSpec.pdf#page=5853).

This element describes the script applied to the characters in the run. The XML includes the ASCII value of the character along with the script of the character. The application maps the ASCII value and script type to the appropriate Unicode range.

**XML:** `m:scr`.

**SDK candidates:** `Math.Script`.

**Schema declarations:** `CT_Script`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Script` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-95"></a>

## 7.1.2.95 — sepChr (Delimiter Separator Character)

Source: [Part 4 §7.1.2.95, printed p. 5065, PDF p. 5854](../../../OpenXmlSpec.pdf#page=5854).

This element specifies the character that separates base arguments e in the delimiter object d. If this element is omitted, the default sepChr is '|'.

**XML:** `m:sepChr`.

**SDK candidates:** `Math.SeparatorChar`.

**Schema declarations:** `CT_Char`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Char` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-96"></a>

## 7.1.2.96 — show (Phantom Show)

Source: [Part 4 §7.1.2.96, printed p. 5066, PDF p. 5855](../../../OpenXmlSpec.pdf#page=5855).

This element specifies the show property of the phantom phant. When off, the phant base e is hidden. If this element is omitted, the base e is shown.

**XML:** `m:show`.

**SDK candidates:** `Math.ShowPhantom`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-97"></a>

## 7.1.2.97 — shp (Shape (Delimiters))

Source: [Part 4 §7.1.2.97, printed p. 5067, PDF p. 5856](../../../OpenXmlSpec.pdf#page=5856).

This element specifies the shape of delimiters in the delimiter object d. Delimiters can be centered around the entire height of their contents, or their height can be altered to exactly match their contents' height. When this element is omitted, delimiters are 'centered'.

**XML:** `m:shp`.

**SDK candidates:** `Math.Shape`.

**Schema declarations:** `CT_Shp`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Shp` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-98"></a>

## 7.1.2.98 — smallFrac (Small Fraction)

Source: [Part 4 §7.1.2.98, printed p. 5067, PDF p. 5856](../../../OpenXmlSpec.pdf#page=5856).

This element specifies a reduced fraction size display math, such that the numerator and denominator are written in script size instead of at the size of regular text.

**XML:** `m:smallFrac`.

**SDK candidates:** `Math.SmallFraction`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-99"></a>

## 7.1.2.99 — sPre (Pre-Sub-Superscript Function)

Source: [Part 4 §7.1.2.99, printed p. 5068, PDF p. 5857](../../../OpenXmlSpec.pdf#page=5857).

This element specifies the Pre-Sub-Superscript function, which consists of a base e and a subscript and superscript placed to the left of the base, as in 𝐴1 2 .

**XML:** `m:sPre`.

**SDK candidates:** `Math.PreSubSuper`.

**Schema declarations:** `CT_SPre`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-100"></a>

## 7.1.2.100 — sPrePr (Pre-Sub-Superscript Properties)

Source: [Part 4 §7.1.2.100, printed p. 5069, PDF p. 5858](../../../OpenXmlSpec.pdf#page=5858).

This element specifies properties such as ctrlPr that can be stored on the Pre-Sub-Superscript object sPre.

**XML:** `m:sPrePr`.

**SDK candidates:** `Math.PreSubSuperProperties`.

**Schema declarations:** `CT_SPrePr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-101"></a>

## 7.1.2.101 — sSub (Subscript Function)

Source: [Part 4 §7.1.2.101, printed p. 5070, PDF p. 5859](../../../OpenXmlSpec.pdf#page=5859).

This element specifies the subscript function sSub, which consists of a base e and a reduced-size scr placed below and to the right, as in 𝑥𝑛.

**XML:** `m:sSub`.

**SDK candidates:** `Math.Subscript`.

**Schema declarations:** `CT_SSub`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-102"></a>

## 7.1.2.102 — sSubPr (Subscript Properties)

Source: [Part 4 §7.1.2.102, printed p. 5071, PDF p. 5860](../../../OpenXmlSpec.pdf#page=5860).

This element specifies properties such as ctrlPr that can be stored on the Subscript function sSub.

**XML:** `m:sSubPr`.

**SDK candidates:** `Math.SubscriptProperties`.

**Schema declarations:** `CT_SSubPr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-103"></a>

## 7.1.2.103 — sSubSup (Sub-Superscript Function)

Source: [Part 4 §7.1.2.103, printed p. 5071, PDF p. 5860](../../../OpenXmlSpec.pdf#page=5860).

This element specifies the sub-superscript function, which consists of a base e, a reduced-size scr placed below and to the right, and a reduced-size scr placed above and to the right, as in 𝑥𝑚𝑛 .

**XML:** `m:sSubSup`.

**SDK candidates:** `Math.SubSuperscript`.

**Schema declarations:** `CT_SSubSup`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-104"></a>

## 7.1.2.104 — sSubSupPr (Sub-Superscript Properties)

Source: [Part 4 §7.1.2.104, printed p. 5072, PDF p. 5861](../../../OpenXmlSpec.pdf#page=5861).

This element specifies properties of the Sub-Superscript function, including the alignment of scripts.

**XML:** `m:sSubSupPr`.

**SDK candidates:** `Math.SubSuperscriptProperties`.

**Schema declarations:** `CT_SSubSupPr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-105"></a>

## 7.1.2.105 — sSup (Superscript Function)

Source: [Part 4 §7.1.2.105, printed p. 5073, PDF p. 5862](../../../OpenXmlSpec.pdf#page=5862).

This element specifies the subscript function sSub, which consists of a base e and a reduced-size scr placed below and to the right, as in 𝑥𝑛.

**XML:** `m:sSup`.

**SDK candidates:** `Math.Superscript`.

**Schema declarations:** `CT_SSup`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-106"></a>

## 7.1.2.106 — sSupPr (Superscript Properties)

Source: [Part 4 §7.1.2.106, printed p. 5074, PDF p. 5863](../../../OpenXmlSpec.pdf#page=5863).

This element specifies properties such as ctrlPr that can be stored on the Superscript function sSup.

**XML:** `m:sSupPr`.

**SDK candidates:** `Math.SuperscriptProperties`.

**Schema declarations:** `CT_SSupPr`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-107"></a>

## 7.1.2.107 — strikeBLTR (Border Box Strikethrough Bottom-Left to Top-Right)

Source: [Part 4 §7.1.2.107, printed p. 5074, PDF p. 5863](../../../OpenXmlSpec.pdf#page=5863).

This element specifies the hidden or shown state of a strikethrough diagonal line from the bottom-left corner to the top-right corner of borderBox. When this element is omitted, the strikethrough is not drawn. When on, a strikethrough is drawn, as in abc.

**XML:** `m:strikeBLTR`.

**SDK candidates:** `Math.StrikeBottomLeftToTopRight`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-108"></a>

## 7.1.2.108 — strikeH (Border Box Strikethrough Horizontal)

Source: [Part 4 §7.1.2.108, printed p. 5075, PDF p. 5864](../../../OpenXmlSpec.pdf#page=5864).

This element specifies the hidden or shown state of a strikethrough horizontal line in borderBox. When this element is omitted, the strikethrough is not drawn. When on, a horizontal strikethrough is drawn, as in 𝑎𝑏𝑐.

**XML:** `m:strikeH`.

**SDK candidates:** `Math.StrikeHorizontal`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-109"></a>

## 7.1.2.109 — strikeTLBR (Border Box Strikethrough Top-Left to Bottom-Right)

Source: [Part 4 §7.1.2.109, printed p. 5076, PDF p. 5865](../../../OpenXmlSpec.pdf#page=5865).

This element specifies the hidden or shown state of a strikethrough diagonal line from the top-left corner to the bottom-right corner of borderBox. When this element is omitted, the strikethrough is not drawn. When on, a strikethrough is drawn, as in abc.

**XML:** `m:strikeTLBR`.

**SDK candidates:** `Math.StrikeTopLeftToBottomRight`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-110"></a>

## 7.1.2.110 — strikeV (Border Box Strikethrough Vertical)

Source: [Part 4 §7.1.2.110, printed p. 5077, PDF p. 5866](../../../OpenXmlSpec.pdf#page=5866).

This element specifies the hidden or shown state of a strikethrough vertical line in borderBox. When this element is omitted, the strikethrough is not drawn. When on, a strikethrough is drawn, as in 𝑎 .

**XML:** `m:strikeV`.

**SDK candidates:** `Math.StrikeVertical`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-111"></a>

## 7.1.2.111 — sty (style)

Source: [Part 4 §7.1.2.111, printed p. 5078, PDF p. 5867](../../../OpenXmlSpec.pdf#page=5867).

This element describes the script applied to the characters in the run. The XML includes the ASCII value of the character along with the style of the character. The application maps the ASCII value and style to the appropriate Unicode range.

**XML:** `m:sty`.

**SDK candidates:** `Math.Style`.

**Schema declarations:** `CT_Style`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_Style` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-112"></a>

## 7.1.2.112 — sub (Subscript (Pre-Sub-Superscript))

Source: [Part 4 §7.1.2.112, printed p. 5079, PDF p. 5868](../../../OpenXmlSpec.pdf#page=5868).

This element specifies the subscript of the Pre-Sub-Superscript function sPre.

**XML:** `m:sub`.

**SDK candidates:** `Math.SubArgument`.

**Schema declarations:** `CT_OMathArg`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-113"></a>

## 7.1.2.113 — subHide (Hide Subscript (n-ary))

Source: [Part 4 §7.1.2.113, printed p. 5081, PDF p. 5870](../../../OpenXmlSpec.pdf#page=5870).

This element specifies the n-ary Hide Subscript property. When on, the lower limit does not appear, as in ∫ 𝑥 𝑥+1 𝑑𝑥 ∞ . If this element is omitted, the lower limit appears.

**XML:** `m:subHide`.

**SDK candidates:** `Math.HideSubArgument`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-114"></a>

## 7.1.2.114 — sup (Superscript (Superscript function))

Source: [Part 4 §7.1.2.114, printed p. 5082, PDF p. 5871](../../../OpenXmlSpec.pdf#page=5871).

This element specifies the superscript of the superscript function sSup. For example, the sup in the superscript object 𝑥𝑛 is 𝑛.

**XML:** `m:sup`.

**SDK candidates:** `Math.SuperArgument`.

**Schema declarations:** `CT_OMathArg`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-115"></a>

## 7.1.2.115 — supHide (Hide Superscript (n-ary))

Source: [Part 4 §7.1.2.115, printed p. 5084, PDF p. 5873](../../../OpenXmlSpec.pdf#page=5873).

This element specifies the n-ary Hide Superscript property. When on, the upper limit does not appear, as in ∫ 𝑥 𝑥+1 𝑑𝑥0 . If this element is omitted, the lower limit appears.

**XML:** `m:supHide`.

**SDK candidates:** `Math.HideSuperArgument`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-116"></a>

## 7.1.2.116 — t (Text)

Source: [Part 4 §7.1.2.116, printed p. 5084, PDF p. 5873](../../../OpenXmlSpec.pdf#page=5873).

This element specifies the text in a math run r.

**XML:** `m:t`.

**SDK candidates:** `Math.Text`.

**Schema declarations:** `CT_Text`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `xml:space` | `reference/inline` | optional | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-117"></a>

## 7.1.2.117 — transp (Transparent (Phantom))

Source: [Part 4 §7.1.2.117, printed p. 5085, PDF p. 5874](../../../OpenXmlSpec.pdf#page=5874).

This element specifies that the phantom is transparent for spacing. This means that if the contents of the phantom are belonging to a special spacing class (such as binary operators, relational operators, differentials, etc.), the contents of that phantom are taken into consideration when laying out text. If transparency is off, then the contents of the phantom are ignored during layout. When this element is omitted, transparency is 'off'. In the following example, transparency is off on the phantom around …

**XML:** `m:transp`.

**SDK candidates:** `Math.Transparent`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-118"></a>

## 7.1.2.118 — type (Fraction type)

Source: [Part 4 §7.1.2.118, printed p. 5086, PDF p. 5875](../../../OpenXmlSpec.pdf#page=5875).

This element specifies the type of fraction f; the default is 'bar'. Fractions types are: Stacked Fraction: 𝑎 𝑏 Skewed Fraction: 𝑎 𝑏 Linear Fraction: 𝑎 𝑏 Stack Object (No-Bar Fraction): 𝑛 𝑘

**XML:** `m:type`.

**SDK candidates:** `Math.FractionType`.

**Schema declarations:** `CT_FType`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_FType` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-119"></a>

## 7.1.2.119 — vertJc (Vertical Justification)

Source: [Part 4 §7.1.2.119, printed p. 5087, PDF p. 5876](../../../OpenXmlSpec.pdf#page=5876).

This element, combined with pos of groupChrPr, specifies the vertical layout of the groupChr object. Where pos specifies the position of the grouping character, vertJc specifies the alignment of the object with respect to the baseline. For example, when the group character is above the object, vertJc of top signifies that the top of the object falls on the baseline; when vertJc is set to bot, the bottom of the object is on the baseline. The table below demonstrates the …

**XML:** `m:vertJc`.

**SDK candidates:** `Math.VerticalJustification`.

**Schema declarations:** `CT_TopBot`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TopBot` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-120"></a>

## 7.1.2.120 — wrapIndent (Wrap Indent)

Source: [Part 4 §7.1.2.120, printed p. 5087, PDF p. 5876](../../../OpenXmlSpec.pdf#page=5876).

This element specifies the indent of the wrapped line of an equation. The line or lines of a wrapped equation after the line break can either be indented by a specified amount from the left margin, or right aligned. The default indent is 1".

**XML:** `m:wrapIndent`.

**SDK candidates:** `Math.WrapIndent`.

**Schema declarations:** `CT_TwipsMeasure`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_TwipsMeasure` | required | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-121"></a>

## 7.1.2.121 — wrapRight (Wrap Right)

Source: [Part 4 §7.1.2.121, printed p. 5088, PDF p. 5877](../../../OpenXmlSpec.pdf#page=5877).

This element specifies the right justification of the wrapped line of an equation. The line or lines of a wrapped equation after the line break can either be indented by a specified amount from the left margin, or right aligned. If this element is present, the continuation is right aligned.

**XML:** `m:wrapRight`.

**SDK candidates:** `Math.WrapRight`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-122"></a>

## 7.1.2.122 — zeroAsc (Phantom Zero Ascent)

Source: [Part 4 §7.1.2.122, printed p. 5089, PDF p. 5878](../../../OpenXmlSpec.pdf#page=5878).

This element specifies that the phantom has zero ascent. The ascent of the contents of the phantom is not taken into account during layout. When this property is omitted, the phantom does have ascent (zero ascent is off). In the following example, the differential term is contained in a phantom that zero ascent. As a result, spacing is reduced between the tip of the "d" and the radical bar: 𝑥𝑑𝑥.

**XML:** `m:zeroAsc`.

**SDK candidates:** `Math.ZeroAscent`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-123"></a>

## 7.1.2.123 — zeroDesc (Phantom Zero Descent)

Source: [Part 4 §7.1.2.123, printed p. 5090, PDF p. 5879](../../../OpenXmlSpec.pdf#page=5879).

This element specifies that the phantom has zero descent. The descent of the contents of the phantom is not taken into account during layout. When this property is omitted, the phantom does have descent (zero descent is off).

**XML:** `m:zeroDesc`.

**SDK candidates:** `Math.ZeroDescent`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-2-124"></a>

## 7.1.2.124 — zeroWid (Phantom Zero Width)

Source: [Part 4 §7.1.2.124, printed p. 5091, PDF p. 5880](../../../OpenXmlSpec.pdf#page=5880).

This element specifies that the phantom has zero width. The width of the contents of the phantom is not taken into account during layout. When this property is omitted, the phantom does have width (zero width is off).

**XML:** `m:zeroWid`.

**SDK candidates:** `Math.ZeroWidth`.

**Schema declarations:** `CT_OnOff`.

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-3"></a>

## 7.1.3 — Simple Types

Source: [Part 4 §7.1.3, printed p. 5091, PDF p. 5880](../../../OpenXmlSpec.pdf#page=5880).

This is the complete list of simple types in the http://schemas.openxmlformats.org/officeDocument/2006/math namespace.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-3-1"></a>

## 7.1.3.1 — ST_BreakBin (Break Binary Operators)

Source: [Part 4 §7.1.3.1, printed p. 5092, PDF p. 5881](../../../OpenXmlSpec.pdf#page=5881).

This defines how to represent binary operators with respect to a line-wrapping break. The line can wrap before the operator or after the operator; alternately, the operator can appear both at the end of the first line and the beginning of the second. This simple type's contents are a restriction of the XML Schema string datatype. The following are possible enumeration values for this type: Enumeration Value Description after (After) When line-wrapping breaks occur on binary operators, the binary operator …

**Schema declarations:** `ST_BreakBin`.

**Enumerated lexical values:** `before`, `after`, `repeat`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-3-2"></a>

## 7.1.3.2 — ST_BreakBinSub (Break on Binary Subtraction)

Source: [Part 4 §7.1.3.2, printed p. 5092, PDF p. 5881](../../../OpenXmlSpec.pdf#page=5881).

This simple type specifies how to represent subtraction on both sides of a line-wrapping break, when the Break Binary Operators option is set to repeat. The first character represents the sign at the end of the line with the break; the second represents the sign at the start of the wrapped line. Options are --, -+, and +-. This simple type's contents are a restriction of the XML Schema string datatype. The following are possible enumeration values for this type: …

**Schema declarations:** `ST_BreakBinSub`.

**Enumerated lexical values:** `--`, `-+`, `+-`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-3-3"></a>

## 7.1.3.3 — ST_Char (Character)

Source: [Part 4 §7.1.3.3, printed p. 5093, PDF p. 5882](../../../OpenXmlSpec.pdf#page=5882).

This Simple Type specifies the single character used by the parent element.

**Schema declarations:** `ST_Char`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-3-4"></a>

## 7.1.3.4 — ST_FType (Fraction Type)

Source: [Part 4 §7.1.3.4, printed p. 5094, PDF p. 5883](../../../OpenXmlSpec.pdf#page=5883).

Fractions can be of type bar (horizontal fraction bar), skewed ("skw" - diagonal fraction bar with kerned and vertically adjusted numerator and denominator), linear ("lin" - diagonal fraction bar, takes up exactly one line of space), and the "stack" object ("noBar"). This simple type's contents are a restriction of the XML Schema string datatype. The following are possible enumeration values for this type: Enumeration Value Description bar (Bar Fraction) Fraction with a horizontal fraction bar. lin (Linear Fraction) Fraction with …

**Schema declarations:** `ST_FType`.

**Enumerated lexical values:** `bar`, `skw`, `lin`, `noBar`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-3-5"></a>

## 7.1.3.5 — ST_Integer2 (Integer value (-2 to 2))

Source: [Part 4 §7.1.3.5, printed p. 5094, PDF p. 5883](../../../OpenXmlSpec.pdf#page=5883).

This simple type contains a value from (-2,+2) which specifies the size of the argument. The effects of each value are described by the referencing element. This simple type's contents are a restriction of the XML Schema integer datatype. This simple type also specifies the following restrictions:  This simple type has a minimum value of greater than or equal to -2.  This simple type has a maximum value of less than or equal to 2. Referenced By argSz@val …

**Schema declarations:** `ST_Integer2`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-3-6"></a>

## 7.1.3.6 — ST_Integer255 (Integer value (1 to 255))

Source: [Part 4 §7.1.3.6, printed p. 5095, PDF p. 5884](../../../OpenXmlSpec.pdf#page=5884).

This simple type specifies an integer value. The semantics of each value are discussed by the referencing element. This simple type's contents are a restriction of the XML Schema integer datatype. This simple type also specifies the following restrictions:  This simple type has a minimum value of greater than or equal to 1.  This simple type has a maximum value of less than or equal to 255. Referenced By brk@alnAt (§7.1.2.15); count@val (§7.1.2.21)

**Schema declarations:** `ST_Integer255`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-3-7"></a>

## 7.1.3.7 — ST_Jc (Justification)

Source: [Part 4 §7.1.3.7, printed p. 5095, PDF p. 5884](../../../OpenXmlSpec.pdf#page=5884).

This Simple Type specifies the justification of Math Paragraphs. Justification of the Math Paragraph can be Left, Right, Centered, or Centered as Group. This simple type's contents are a restriction of the XML Schema string datatype. The following are possible enumeration values for this type: Enumeration Value Description center (Center (Equation)) Centers each equation individually with respect to Enumeration Value Description margins. centerGroup (Centered as Group (Equations)) Justifies equations with respect to each other, and centers the group of equations …

**Schema declarations:** `ST_Jc`.

**Enumerated lexical values:** `left`, `right`, `center`, `centerGroup`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-3-8"></a>

## 7.1.3.8 — ST_LimLoc (Limit Location)

Source: [Part 4 §7.1.3.8, printed p. 5096, PDF p. 5885](../../../OpenXmlSpec.pdf#page=5885).

Limits can be in one of two positions: Under-Over (undOvr - above and below the base), and Subscript- Superscript (subSup - positioned to the side of the base, in the position of subscripts and superscripts). This simple type's contents are a restriction of the XML Schema string datatype. The following are possible enumeration values for this type: Enumeration Value Description subSup (Subscript-Superscript location) Limits placed to the side of the base, as opposed to directly over and under. undOvr (Under-Over …

**Schema declarations:** `ST_LimLoc`.

**Enumerated lexical values:** `undOvr`, `subSup`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-3-9"></a>

## 7.1.3.9 — ST_OnOff (On Off)

Source: [Part 4 §7.1.3.9, printed p. 5097, PDF p. 5886](../../../OpenXmlSpec.pdf#page=5886).

The boolean value of either on or off. This simple type's contents are a restriction of the XML Schema string datatype. The following are possible enumeration values for this type: Enumeration Value Description off (Off) Off on (On) On Referenced By aln@val (§7.1.2.3); alnScr@val (§7.1.2.4); degHide@val (§7.1.2.27); diff@val (§7.1.2.29); dispDef@val (§7.1.2.30); grow@val (§7.1.2.43); hideBot@val (§7.1.2.44); hideLeft@val (§7.1.2.45); hideRight@val (§7.1.2.46); hideTop@val (§7.1.2.47); lit@val (§7.1.2.58); maxDist@val (§7.1.2.63); noBreak@val (§7.1.2.73); nor@val (§7.1.2.74); objDist@val (§7.1.2.76); opEmu@val (§7.1.2.80); plcHide@val (§7.1.2.83); show@val (§7.1.2.96); smallFrac@val (§7.1.2.98); strikeBLTR@val …

**Schema declarations:** `ST_OnOff`.

**Enumerated lexical values:** `on`, `off`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-3-10"></a>

## 7.1.3.10 — ST_Script (Script)

Source: [Part 4 §7.1.3.10, printed p. 5097, PDF p. 5886](../../../OpenXmlSpec.pdf#page=5886).

Script can be of type Roman, Script, Fraktur, Double-Struck, Sans-Serif, or Monospace. This simple type's contents are a restriction of the XML Schema string datatype. The following are possible enumeration values for this type: Enumeration Value Description Enumeration Value Description double-struck (double-struck) Double-Struck Script Type fraktur (Fraktur) Fraktur Script Type monospace (Monospace) Monospace Script Type roman (Roman) Roman Script Type sans-serif (Sans-Serif) Sans-Serif Script Type script (Script) Script Type Referenced By scr@val (§7.1.2.94)

**Schema declarations:** `ST_Script`.

**Enumerated lexical values:** `roman`, `script`, `fraktur`, `double-struck`, `sans-serif`, `monospace`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-3-11"></a>

## 7.1.3.11 — ST_Shp (Shape (Delimiters))

Source: [Part 4 §7.1.3.11, printed p. 5098, PDF p. 5887](../../../OpenXmlSpec.pdf#page=5887).

Delimiters shape can be centered around the argument, or matched to the shape of the argument. This simple type's contents are a restriction of the XML Schema string datatype. The following are possible enumeration values for this type: Enumeration Value Description centered (Centered (Delimiters)) Delimiters are centered around their argument. match (Match) Match shape of contents of delimiters. Referenced By shp@val (§7.1.2.97)

**Schema declarations:** `ST_Shp`.

**Enumerated lexical values:** `centered`, `match`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-3-12"></a>

## 7.1.3.12 — ST_SpacingRule (Spacing Rule)

Source: [Part 4 §7.1.3.12, printed p. 5099, PDF p. 5888](../../../OpenXmlSpec.pdf#page=5888).

Integer value (0 to 4), representing the type of spacing between rows. This simple type's contents are a restriction of the XML Schema integer datatype. This simple type also specifies the following restrictions:  This simple type has a minimum value of greater than or equal to 0.  This simple type has a maximum value of less than or equal to 4. Referenced By cGpRule@val (§7.1.2.19); rSpRule@val (§7.1.2.93)

**Schema declarations:** `ST_SpacingRule`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-3-13"></a>

## 7.1.3.13 — ST_String (String)

Source: [Part 4 §7.1.3.13, printed p. 5099, PDF p. 5888](../../../OpenXmlSpec.pdf#page=5888).

String This simple type's contents are a restriction of the XML Schema string datatype. Referenced By mathFont@val (§7.1.2.61)

**Schema declarations:** `ST_String`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-3-14"></a>

## 7.1.3.14 — ST_Style (Style)

Source: [Part 4 §7.1.3.14, printed p. 5099, PDF p. 5888](../../../OpenXmlSpec.pdf#page=5888).

Style of math can be plain, bold, italic, or bold-italic (p, bi, i, or bi). This simple type's contents are a restriction of the XML Schema string datatype. The following are possible enumeration values for this type: Enumeration Value Description b (Bold) Bold bi (Bold-Italic) Bold-Italic i (Italic) Italic p (Plain) Plain Referenced By sty@val (§7.1.2.111)

**Schema declarations:** `ST_Style`.

**Enumerated lexical values:** `p`, `b`, `i`, `bi`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-3-15"></a>

## 7.1.3.15 — ST_TopBot (Top-Bottom)

Source: [Part 4 §7.1.3.15, printed p. 5100, PDF p. 5889](../../../OpenXmlSpec.pdf#page=5889).

Possible values are top and bot. This simple type's contents are a restriction of the XML Schema string datatype. The following are possible enumeration values for this type: Enumeration Value Description bot (Bottom Alignment) Aligns the bottom of the function to the baseline of the surrounding text. top (Top) Aligns the top row of the function to the baseline of the surrounding text. Referenced By pos@val (§7.1.2.84); vertJc@val (§7.1.2.119)

**Schema declarations:** `ST_TopBot`.

**Enumerated lexical values:** `top`, `bot`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-3-16"></a>

## 7.1.3.16 — ST_TwipsMeasure (Twips measurement)

Source: [Part 4 §7.1.3.16, printed p. 5101, PDF p. 5890](../../../OpenXmlSpec.pdf#page=5890).

Positive measurement in twips (twentieths of a point, 1/1440 of an inch). This simple type's contents are a restriction of the XML Schema unsignedInt datatype. Referenced By interSp@val (§7.1.2.48); intraSp@val (§7.1.2.50); lMargin@val (§7.1.2.59); postSp@val (§7.1.2.85); preSp@val (§7.1.2.86); rMargin@val (§7.1.2.90); wrapIndent@val (§7.1.2.120)

**Schema declarations:** `ST_TwipsMeasure`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-3-17"></a>

## 7.1.3.17 — ST_UnSignedInteger (Unsigned integer.)

Source: [Part 4 §7.1.3.17, printed p. 5101, PDF p. 5890](../../../OpenXmlSpec.pdf#page=5890).

Unsigned Integer This simple type's contents are a restriction of the XML Schema unsignedInt datatype. Referenced By cGp@val (§7.1.2.18); cSp@val (§7.1.2.22); rSp@val (§7.1.2.92)

**Schema declarations:** `ST_UnSignedInteger`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-3-18"></a>

## 7.1.3.18 — ST_XAlign (Horizontal Alignment)

Source: [Part 4 §7.1.3.18, printed p. 5101, PDF p. 5890](../../../OpenXmlSpec.pdf#page=5890).

Possible values are left, center, and right. This simple type's contents are a restriction of the XML Schema string datatype. The following are possible enumeration values for this type: Enumeration Value Description center (Center) Centers the argument in the containing function. left (Left Justification) Aligns the argument to the left of the containing Enumeration Value Description function. right (Right) Aligns the argument to the right of the containing function. Referenced By mcJc@val (§7.1.2.65)

**Schema declarations:** `ST_XAlign`.

**Enumerated lexical values:** `left`, `center`, `right`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.

<a id="s-7-1-3-19"></a>

## 7.1.3.19 — ST_YAlign (Vertical Alignment)

Source: [Part 4 §7.1.3.19, printed p. 5102, PDF p. 5891](../../../OpenXmlSpec.pdf#page=5891).

Possible values are bot, center, and top. This simple type's contents are a restriction of the XML Schema string datatype. The following are possible enumeration values for this type: Enumeration Value Description bot (Bottom Alignment) Aligns the bottom of the function to the baseline of the surrounding text. center (Center (Function)) Centers the argument in the containing function. top (Top) Aligns the top row of the function to the baseline of the surrounding text. Referenced By baseJc@val (§7.1.2.9)

**Schema declarations:** `ST_YAlign`.

**Enumerated lexical values:** `top`, `center`, `bot`.

- [ ] Decide parser/model/layout/rendering or preservation policy for this context.
- [ ] Read the source and verify a representative fixture before marking complete.
