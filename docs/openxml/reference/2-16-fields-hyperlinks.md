# 2.16 — Fields & Hyperlinks

[Reference home](../README.md) · [Implementation roadmap](../IMPLEMENTATION-ROADMAP.md)

Source: ECMA-376 first edition, Part 4, §2.16. Printed pages and one-based PDF pages are recorded for every entry.

## How to implement this family

Distinguish field instructions from cached display results. Define an explicit field-update policy; do not execute commands or fetch external data merely because a document contains a field.

Attribute tables below report local XML Schema declarations extracted from the PDF. They do not expand inherited types, attribute groups, defaults described only in prose, or relationship constraints. Read the linked source before implementing those rules.

SDK candidates come from the installed OpenXML SDK 3.0.2 XML documentation. Multiple names mean context must decide; this 2006 PDF does not document all later SDK extensions.

## Subfamilies

- [2.16.1 — Syntax](2-16-1-syntax.md)
- [2.16.2 — XML representation](2-16-2-xml-representation.md)
- [2.16.3 — Formulas and expressions](2-16-3-formulas-and-expressions.md)
- [2.16.4 — Field formatting](2-16-4-field-formatting.md)
- [2.16.5 — Field definitions](2-16-5-field-definitions.md)

## Checklist

| Section | Type / topic | Kind |
|---|---|---|
| [2.16](#s-2-16) | Fields & Hyperlinks | topic |
| [2.16.6](#s-2-16-6) | calcOnExit (Recalculate Fields When Current Field Is Modified) | element |
| [2.16.7](#s-2-16-7) | checkBox (Checkbox Form Field Properties) | element |
| [2.16.8](#s-2-16-8) | checked (Checkbox Form Field State) | element |
| [2.16.9](#s-2-16-9) | ddList (Drop-Down List Form Field Properties) | element |
| [2.16.10](#s-2-16-10) | default (Default Text Box Form Field String) | element |
| [2.16.11](#s-2-16-11) | default (Default Drop-Down List Item Index) | element |
| [2.16.12](#s-2-16-12) | default (Default Checkbox Form Field State) | element |
| [2.16.13](#s-2-16-13) | delInstrText (Deleted Field Code) | element |
| [2.16.14](#s-2-16-14) | enabled (Form Field Enabled) | element |
| [2.16.15](#s-2-16-15) | entryMacro (Script Function to Execute on Form Field Entry) | element |
| [2.16.16](#s-2-16-16) | exitMacro (Script Function to Execute on Form Field Exit) | element |
| [2.16.17](#s-2-16-17) | ffData (Form Field Properties) | element |
| [2.16.18](#s-2-16-18) | fldChar (Complex Field Character) | element |
| [2.16.19](#s-2-16-19) | fldData (Custom Field Data) | element |
| [2.16.20](#s-2-16-20) | fldData (Custom Field Data) | element |
| [2.16.21](#s-2-16-21) | fldSimple (Simple Field) | element |
| [2.16.22](#s-2-16-22) | format (Text Box Form Field Formatting) | element |
| [2.16.23](#s-2-16-23) | helpText (Associated Help Text) | element |
| [2.16.24](#s-2-16-24) | hyperlink (Hyperlink) | element |
| [2.16.25](#s-2-16-25) | instrText (Field Code) | element |
| [2.16.26](#s-2-16-26) | listEntry (Drop-Down List Entry) | element |
| [2.16.27](#s-2-16-27) | maxLength (Text Box Form Field Maximum Length) | element |
| [2.16.28](#s-2-16-28) | name (Form Field Name) | element |
| [2.16.29](#s-2-16-29) | result (Drop-Down List Selection) | element |
| [2.16.30](#s-2-16-30) | size (Checkbox Form Field Size) | element |
| [2.16.31](#s-2-16-31) | sizeAuto (Automatically Size Form Field) | element |
| [2.16.32](#s-2-16-32) | statusText (Associated Status Text) | element |
| [2.16.33](#s-2-16-33) | textInput (Text Box Form Field Properties) | element |
| [2.16.34](#s-2-16-34) | type (Text Box Form Field Type) | element |

<a id="s-2-16"></a>

## 2.16 — Fields & Hyperlinks

Source: [Part 4 §2.16, printed p. 1487, PDF p. 2276](../../../OpenXmlSpec.pdf#page=2276).

**Kind:** topic. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

Most text in a word processing document is static; that is, unless it is directly changed as the result of editing, its contents remain the same, no matter how the rest of the document might change. However, certain useful pieces of information can change value over the life of a document. Consider the case of a reference to a page number, as in "For more information on this topic, see page 56." Clearly, hard coding the page number as 56 means that that number will need to be manually replaced as the document's size or layout is changed. Even a …

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-6"></a>

## 2.16.6 — calcOnExit (Recalculate Fields When Current Field Is Modified)

Source: [Part 4 §2.16.6, printed p. 1573, PDF p. 2362](../../../OpenXmlSpec.pdf#page=2362).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the current contents of all fields within the current WordprocessingML document shall be recalculated from their field codes when the contents of the parent form field are modified.

**XML:** `w:calcOnExit`.

**SDK candidates:** `Wordprocessing.CalculateOnExit`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** ffData (§2.16.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-7"></a>

## 2.16.7 — checkBox (Checkbox Form Field Properties)

Source: [Part 4 §2.16.7, printed p. 1574, PDF p. 2363](../../../OpenXmlSpec.pdf#page=2363).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a set of properties which shall be associated with the parent FORMCHECKBOX checkbox form field (§2.16.5.26) within the document. If the parent form field is not a checkbox (i.e. its field code does not have a value of FORMCHECKBOX), then these properties may be ignored.

**XML:** `w:checkBox`.

**SDK candidates:** `Wordprocessing.CheckBox`.

**Schema type declarations:** `CT_FFCheckBox`.

**Referenced schema/base types:** `CT_HpsMeasure`, `CT_OnOff`.

**Parent contexts:** ffData (§2.16.17).

**Child element references:** `checked` (§2.16.8); `default` (§2.16.12); `size` (§2.16.30); `sizeAuto` (§2.16.31).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-8"></a>

## 2.16.8 — checked (Checkbox Form Field State)

Source: [Part 4 §2.16.8, printed p. 1575, PDF p. 2364](../../../OpenXmlSpec.pdf#page=2364).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the current state for a checkbox form field. This value shall be used to specify the current value for a checkbox as explicitly chosen for that checkbox, as opposed its default value, which is specified using the default element (§2.16.12). If this element is omitted, then the parent form field checkbox has no state, and its state shall be determined based on the value of the default element in the checkbox form field properties.

**XML:** `w:checked`.

**SDK candidates:** `Wordprocessing.Checked`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** Parent Elements checkBox (§2.16.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-9"></a>

## 2.16.9 — ddList (Drop-Down List Form Field Properties)

Source: [Part 4 §2.16.9, printed p. 1576, PDF p. 2365](../../../OpenXmlSpec.pdf#page=2365).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a set of properties which shall be associated with the parent FORMDROPDOWN drop-down list form field (§2.16.5.27) within the document. If the parent form field is not a drop-down list (i.e. its field code does not have a value of FORMDROPDOWN), then these properties may be ignored.

**XML:** `w:ddList`.

**SDK candidates:** `Wordprocessing.DropDownListFormField`.

**Schema type declarations:** `CT_FFDDList`.

**Referenced schema/base types:** `CT_DecimalNumber`, `CT_String`.

**Parent contexts:** ffData (§2.16.17).

**Child element references:** `default` (§2.16.11); `listEntry` (§2.16.26); `result` (§2.16.29).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-10"></a>

## 2.16.10 — default (Default Text Box Form Field String)

Source: [Part 4 §2.16.10, printed p. 1577, PDF p. 2366](../../../OpenXmlSpec.pdf#page=2366).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the default string for the parent text box form field. This string is the content which shall be displayed in the document story within this form field if its current run contents are empty (i.e. there is not actual content within the text box). If the type (§2.16.34) of the current form field is calculation, then this string shall hold the calculation to be performed. If this element is omitted, then the current text box form field shall not have a default value.

**XML:** `w:default`.

**SDK candidates:** `Wordprocessing.DefaultCheckBoxFormFieldState`, `Wordprocessing.DefaultDropDownListItemIndex`, `Wordprocessing.DefaultTextBoxFormFieldString`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** textInput (§2.16.33).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-11"></a>

## 2.16.11 — default (Default Drop-Down List Item Index)

Source: [Part 4 §2.16.11, printed p. 1578, PDF p. 2367](../../../OpenXmlSpec.pdf#page=2367).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the zero-based index of the default entry for the parent drop-down list form field. This index value is the value within the drop-down list which shall be displayed in the document story within this form field if no element is selected (i.e. the result element (§2.16.29) is omitted). If this element is omitted, then the current drop-down list form field shall have a default value of 0 (its first entry). If the attribute value references an index value which does not exist (i.e. a negative number or a number that exceeds the number of items in the …

**XML:** `w:default`.

**SDK candidates:** `Wordprocessing.DefaultCheckBoxFormFieldState`, `Wordprocessing.DefaultDropDownListItemIndex`, `Wordprocessing.DefaultTextBoxFormFieldString`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** ddList (§2.16.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-12"></a>

## 2.16.12 — default (Default Checkbox Form Field State)

Source: [Part 4 §2.16.12, printed p. 1580, PDF p. 2369](../../../OpenXmlSpec.pdf#page=2369).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the default checkbox state for the parent checkbox form field. This value determines the checkbox state when its current run contents are empty (i.e. there is not actual content within the drop-down list). If this element is omitted, then the current checkbox form field shall have a default value of 0 (unchecked).

**XML:** `w:default`.

**SDK candidates:** `Wordprocessing.DefaultCheckBoxFormFieldState`, `Wordprocessing.DefaultDropDownListItemIndex`, `Wordprocessing.DefaultTextBoxFormFieldString`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** checkBox (§2.16.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-13"></a>

## 2.16.13 — delInstrText (Deleted Field Code)

Source: [Part 4 §2.16.13, printed p. 1581, PDF p. 2370](../../../OpenXmlSpec.pdf#page=2370).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that this run contains deleted field codes (§2.16.5) within a complex field in the document. The delInstrText element shall be used for all runs containing field codes which are part of a region of text that is contained in a deleted region using the del element (§2.13.5.12). If this element is not contained within a del element, then the document is invalid. If this element is contained within a run which is not part of a complex field's field codes, then it should be handled as regular deleted text.

**XML:** `w:delInstrText`.

**SDK candidates:** `Wordprocessing.DeletedFieldCode`.

**Schema type declarations:** `CT_Text`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `xml:space` | `reference/inline` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-14"></a>

## 2.16.14 — enabled (Form Field Enabled)

Source: [Part 4 §2.16.14, printed p. 1582, PDF p. 2371](../../../OpenXmlSpec.pdf#page=2371).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies whether the parent form field shall behave as though it is enabled or disabled when it is displayed in the document. This setting shall have no effect on the behavior of this form field unless the document's Settings part specifies that the documentProtection element for the current document is in a state allowing the filling in of form fields. If this element is omitted, then the parent form field shall be in its enabled state when the document settings specify that the document allows the filling-in of form fields.

**XML:** `w:enabled`.

**SDK candidates:** `Wordprocessing.Enabled`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** Parent Elements ffData (§2.16.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-15"></a>

## 2.16.15 — entryMacro (Script Function to Execute on Form Field Entry)

Source: [Part 4 §2.16.15, printed p. 1583, PDF p. 2372](../../../OpenXmlSpec.pdf#page=2372).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a subroutine in a scripting language which should be executed when the when the run contents of the parent form field are entered. The language and location of this subroutine may be determined using any method desired by an application.

**XML:** `w:entryMacro`.

**SDK candidates:** `Wordprocessing.EntryMacro`.

**Schema type declarations:** `CT_MacroName`.

**Referenced schema/base types:** `ST_MacroName`.

**Parent contexts:** ffData (§2.16.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_MacroName` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-16"></a>

## 2.16.16 — exitMacro (Script Function to Execute on Form Field Exit)

Source: [Part 4 §2.16.16, printed p. 1584, PDF p. 2373](../../../OpenXmlSpec.pdf#page=2373).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a subroutine in a scripting language which should be executed when the when the run contents of the parent form field are exited. The language and location of this subroutine may be determined using any method desired by an application.

**XML:** `w:exitMacro`.

**SDK candidates:** `Wordprocessing.ExitMacro`.

**Schema type declarations:** `CT_MacroName`.

**Referenced schema/base types:** `ST_MacroName`.

**Parent contexts:** ffData (§2.16.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_MacroName` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-17"></a>

## 2.16.17 — ffData (Form Field Properties)

Source: [Part 4 §2.16.17, printed p. 1585, PDF p. 2374](../../../OpenXmlSpec.pdf#page=2374).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a set of properties which shall be associated with the parent form field within the document. This form field may be of any of the following types (with the associated field codes in parentheses):  Checkbox (FORMCHECKBOX)  Drop-down List (FORMDROPDOWN)  Text box (FORMTEXT) If this element is present and the field codes for the document do not specify a form field of one of these types, then the document shall be considered invalid. If this element is omitted, then the properties associated with the parent form field shall be determined based on their default values.

**XML:** `w:ffData`.

**SDK candidates:** `Wordprocessing.FormFieldData`.

**Schema type declarations:** `CT_FFData`.

**Referenced schema/base types:** `CT_FFCheckBox`, `CT_FFDDList`, `CT_FFHelpText`, `CT_FFName`, `CT_FFStatusText`, `CT_FFTextInput`, `CT_MacroName`, `CT_OnOff`.

**Parent contexts:** fldChar (§2.16.18).

**Child element references:** `calcOnExit` (§2.16.6); `checkBox` (§2.16.7); `ddList` (§2.16.9); `enabled` (§2.16.14); `entryMacro` (§2.16.15); `exitMacro` (§2.16.16); `helpText` (§2.16.23); `name` (§2.16.28); `statusText` (§2.16.32); `textInput` (§2.16.33).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-18"></a>

## 2.16.18 — fldChar (Complex Field Character)

Source: [Part 4 §2.16.18, printed p. 1587, PDF p. 2376](../../../OpenXmlSpec.pdf#page=2376).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a complex field character at the current location in the parent run. A complex field character is a special character which delimits the start and end of a complex field or separates its field codes from its current field result. A complex field is defined via the use of the two required complex field characters: a start character, which specifies the beginning of a complex field within the document content; and an end character, which specifies the end of a complex field. This syntax allows multiple fields to be embedded (or "nested") within each …

**XML:** `w:fldChar`.

**SDK candidates:** `Wordprocessing.FieldChar`.

**Schema type declarations:** `CT_FldChar`.

**Referenced schema/base types:** `CT_FFData`, `CT_Text`, `CT_TrackChangeNumbering`, `ST_FldCharType`, `ST_OnOff`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

**Child element references:** `ffData` (§2.16.17); `fldData` (§2.16.19); `numberingChange` (§2.13.5.29).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `fldCharType` | `ST_FldCharType` | required | — |
| `fldLock` | `ST_OnOff` | not stated | — |
| `dirty` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-19"></a>

## 2.16.19 — fldData (Custom Field Data)

Source: [Part 4 §2.16.19, printed p. 1590, PDF p. 2379](../../../OpenXmlSpec.pdf#page=2379).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies custom field data which shall be associated with the parent field. No information or semantics are applied to the contents of this data by this Office Open XML Standard, and therefore this field may be used as desired to store additional application-specific data with the field. However, applications should not lose the contents of this custom data if they do not understand or utilize it (i.e. the information should continue to be saved with the file). If this element is omitted, then no custom field data is stored with the parent field. If the type attribute of …

**XML:** `w:fldData`.

**SDK candidates:** `Wordprocessing.FieldData`.

**Schema type declarations:** `CT_Text`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** fldChar (§2.16.18).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `xml:space` | `reference/inline` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-20"></a>

## 2.16.20 — fldData (Custom Field Data)

Source: [Part 4 §2.16.20, printed p. 1591, PDF p. 2380](../../../OpenXmlSpec.pdf#page=2380).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies custom field data which shall be associated with the parent field. No information or semantics are applied to the contents of this data by this Office Open XML Standard, and therefore this field may be used as desired to store additional application-specific data with the field. However, applications should not lose the contents of this custom data if they do not understand or utilize it (i.e. the information should continue to be saved with the file). If this element is omitted, then no custom field data is stored with the parent field.

**XML:** `w:fldData`.

**SDK candidates:** `Wordprocessing.FieldData`.

**Schema type declarations:** `CT_Text`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** fldSimple (§2.16.21).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `xml:space` | `reference/inline` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-21"></a>

## 2.16.21 — fldSimple (Simple Field)

Source: [Part 4 §2.16.21, printed p. 1592, PDF p. 2381](../../../OpenXmlSpec.pdf#page=2381).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a simple field at the current location in the document. The semantics of this field are defined via its field codes (§2.16.5).

**XML:** `w:fldSimple`.

**SDK candidates:** `Wordprocessing.SimpleField`, `Wordprocessing.SimpleFieldRuby`.

**Schema type declarations:** `CT_SimpleField`.

**Referenced schema/base types:** `CT_Text`, `ST_OnOff`, `ST_String`.

**Parent contexts:** customXml (§2.5.1.5); fldSimple (§2.16.21); hyperlink (§2.16.24); p (§2.3.1.22); sdtContent (§2.5.2.35); smartTag (§2.5.1.9).

**Child element references:** `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.5); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `fldData` (§2.16.20); `fldSimple` (§2.16.21); `hyperlink` (§2.16.24); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `r` (§2.3.2.23); `sdt` (§2.5.2.29); `smartTag` (§2.5.1.9); `subDoc` (§2.17.2.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `instr` | `ST_String` | required | — |
| `fldLock` | `ST_OnOff` | not stated | — |
| `dirty` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-22"></a>

## 2.16.22 — format (Text Box Form Field Formatting)

Source: [Part 4 §2.16.22, printed p. 1595, PDF p. 2384](../../../OpenXmlSpec.pdf#page=2384).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the field formatting which shall be applied to the contents of the parent form field whenever those contents are modified. The type of formatting which is applied to the field depends on the value of its type element (§2.16.34), as follows:  When the type is equal to currentDate, currentTime, or date, a date formatting string using the syntax defined in §2.16.4.1  When the type is equal to calculated or number, a number formatting string using the syntax defined in §2.16.4.2  When the type is equal to regular, a text formatting string defined as follows: …

**XML:** `w:format`.

**SDK candidates:** `Wordprocessing.Format`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** textInput (§2.16.33).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-23"></a>

## 2.16.23 — helpText (Associated Help Text)

Source: [Part 4 §2.16.23, printed p. 1597, PDF p. 2386](../../../OpenXmlSpec.pdf#page=2386).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies optional help text which shall be associated with the parent form field. The method or user interface by which this help text may be surfaced is not defined by this Office Open XML Standard. If this element is omitted, then no help text shall be associated with the current form field.

**XML:** `w:helpText`.

**SDK candidates:** `Wordprocessing.HelpText`.

**Schema type declarations:** `CT_FFHelpText`.

**Referenced schema/base types:** `ST_FFHelpTextVal`, `ST_InfoTextType`.

**Parent contexts:** Parent Elements ffData (§2.16.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `type` | `ST_InfoTextType` | not stated | — |
| `val` | `ST_FFHelpTextVal` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-24"></a>

## 2.16.24 — hyperlink (Hyperlink)

Source: [Part 4 §2.16.24, printed p. 1599, PDF p. 2388](../../../OpenXmlSpec.pdf#page=2388).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a hyperlink at the current location in the document.

**XML:** `w:hyperlink`.

**SDK candidates:** `Wordprocessing.Hyperlink`, `Wordprocessing.HyperlinkRuby`.

**Schema type declarations:** `CT_Hyperlink`.

**Referenced schema/base types:** `ST_OnOff`, `ST_String`.

**Parent contexts:** customXml (§2.5.1.5); fldSimple (§2.16.21); hyperlink (§2.16.24); p (§2.3.1.22); sdtContent (§2.5.2.35); smartTag (§2.5.1.9).

**Child element references:** `bookmarkEnd` (§2.13.6.1); `bookmarkStart` (§2.13.6.2); `commentRangeEnd` (§2.13.4.3); `commentRangeStart` (§2.13.4.4); `customXml` (§2.5.1.5); `customXmlDelRangeEnd` (§2.13.5.4); `customXmlDelRangeStart` (§2.13.5.5); `customXmlInsRangeEnd` (§2.13.5.6); `customXmlInsRangeStart` (§2.13.5.7); `customXmlMoveFromRangeEnd` (§2.13.5.8); `customXmlMoveFromRangeStart` (§2.13.5.9); `customXmlMoveToRangeEnd` (§2.13.5.10); `customXmlMoveToRangeStart` (§2.13.5.11); `del` (§2.13.5.12); `fldSimple` (§2.16.21); `hyperlink` (§2.16.24); `ins` (§2.13.5.20); `moveFrom` (§2.13.5.21); `moveFromRangeEnd` (§2.13.5.23); `moveFromRangeStart` (§2.13.5.24); `moveTo` (§2.13.5.26); `moveToRangeEnd` (§2.13.5.27); `moveToRangeStart` (§2.13.5.28); `permEnd` (§2.13.7.1); `permStart` (§2.13.7.2); `proofErr` (§2.13.8.1); `r` (§2.3.2.23); `sdt` (§2.5.2.29); `smartTag` (§2.5.1.9); `subDoc` (§2.17.2.1).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `tgtFrame` | `ST_String` | optional | — |
| `tooltip` | `ST_String` | optional | — |
| `docLocation` | `ST_String` | optional | — |
| `history` | `ST_OnOff` | optional | — |
| `anchor` | `ST_String` | optional | — |
| `r:id` | `reference/inline` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-25"></a>

## 2.16.25 — instrText (Field Code)

Source: [Part 4 §2.16.25, printed p. 1604, PDF p. 2393](../../../OpenXmlSpec.pdf#page=2393).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that this run contains field codes (§2.16.5) within a complex field in the document. If this element is contained within a run which is not part of a complex field's field codes, then it and its contents should be treated as regular text. If this element is contained within a del element, then the document is invalid.

**XML:** `w:instrText`.

**SDK candidates:** `Wordprocessing.FieldCode`.

**Schema type declarations:** `CT_Text`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** r (§7.1.2.87); r (§2.3.2.23).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `xml:space` | `reference/inline` | optional | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-26"></a>

## 2.16.26 — listEntry (Drop-Down List Entry)

Source: [Part 4 §2.16.26, printed p. 1605, PDF p. 2394](../../../OpenXmlSpec.pdf#page=2394).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the presence of a single drop-down list entry within the parent drop-down list form field in the document. The order of appearance of the series of listEntry elements in the WordprocessingML markup shall dictate the order of the entries in the drop-down list when it is displayed.

**XML:** `w:listEntry`.

**SDK candidates:** `Wordprocessing.ListEntryFormField`.

**Schema type declarations:** `CT_String`.

**Referenced schema/base types:** `ST_String`.

**Parent contexts:** ddList (§2.16.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_String` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-27"></a>

## 2.16.27 — maxLength (Text Box Form Field Maximum Length)

Source: [Part 4 §2.16.27, printed p. 1606, PDF p. 2395](../../../OpenXmlSpec.pdf#page=2395).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the maximum length of text which should be allowed within the parent text box form field before any formatting specified by the format element (§2.16.22). If the current contents of this field exceed the specified value when the document is loaded, that violation shall not result in an error, but the application shall prevent the addition of any additional characters until the contents are brought below that limit. If this element is omitted, then there shall be no limit on the number of characters in the parent text box form field.

**XML:** `w:maxLength`.

**SDK candidates:** `Wordprocessing.MaxLength`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** textInput (§2.16.33).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-28"></a>

## 2.16.28 — name (Form Field Name)

Source: [Part 4 §2.16.28, printed p. 1607, PDF p. 2396](../../../OpenXmlSpec.pdf#page=2396).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the name of the current form field.

**XML:** `w:name`.

**SDK candidates:** `Wordprocessing.AbstractNumDefinitionName`, `Wordprocessing.DocPartName`, `Wordprocessing.FormFieldName`, `Wordprocessing.FrameName`, `Wordprocessing.Name`, `Wordprocessing.StyleName`.

**Schema type declarations:** `CT_FFName`.

**Referenced schema/base types:** `ST_FFName`.

**Parent contexts:** ffData (§2.16.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_FFName` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-29"></a>

## 2.16.29 — result (Drop-Down List Selection)

Source: [Part 4 §2.16.29, printed p. 1608, PDF p. 2397](../../../OpenXmlSpec.pdf#page=2397).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the zero-based index of the currently selected entry for the parent drop-down list form field. If this element is omitted, then the current drop-down list form field shall have the selection specified by the value of the default element (§2.16.11). If the attribute value references an index value which does not exist (i.e. a negative number or a number that exceeds the number of items in the drop-down list), then this value may be ignored and the current drop-down list form field shall have the selection specified by the value of the default element.

**XML:** `w:result`.

**SDK candidates:** `Wordprocessing.DropDownListSelection`.

**Schema type declarations:** `CT_DecimalNumber`.

**Referenced schema/base types:** `ST_DecimalNumber`.

**Parent contexts:** ddList (§2.16.9).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_DecimalNumber` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-30"></a>

## 2.16.30 — size (Checkbox Form Field Size)

Source: [Part 4 §2.16.30, printed p. 1609, PDF p. 2398](../../../OpenXmlSpec.pdf#page=2398).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the exact size for the parent checkbox form field. The resulting field shall be displayed in this point size regardless of the size specified by the formatting of its corresponding content in the document via the style hierarchy.

**XML:** `w:size`.

**SDK candidates:** `Wordprocessing.FormFieldSize`.

**Schema type declarations:** `CT_HpsMeasure`.

**Referenced schema/base types:** `ST_HpsMeasure`.

**Parent contexts:** checkBox (§2.16.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_HpsMeasure` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-31"></a>

## 2.16.31 — sizeAuto (Automatically Size Form Field)

Source: [Part 4 §2.16.31, printed p. 1610, PDF p. 2399](../../../OpenXmlSpec.pdf#page=2399).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies that the parent checkbox form field shall be formatted using the point size which is applied to its field characters via the style hierarchy.

**XML:** `w:sizeAuto`.

**SDK candidates:** `Wordprocessing.AutomaticallySizeFormField`.

**Schema type declarations:** `CT_OnOff`.

**Referenced schema/base types:** `ST_OnOff`.

**Parent contexts:** checkBox (§2.16.7).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_OnOff` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-32"></a>

## 2.16.32 — statusText (Associated Status Text)

Source: [Part 4 §2.16.32, printed p. 1612, PDF p. 2401](../../../OpenXmlSpec.pdf#page=2401).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies optional status text which shall be associated with the parent form field. The method or user interface by which this status text may be surfaced is not defined by this Office Open XML Standard. If this element is omitted, then no status text shall be associated with the current form field.

**XML:** `w:statusText`.

**SDK candidates:** `Wordprocessing.StatusText`.

**Schema type declarations:** `CT_FFStatusText`.

**Referenced schema/base types:** `ST_FFStatusTextVal`, `ST_InfoTextType`.

**Parent contexts:** ffData (§2.16.17).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `type` | `ST_InfoTextType` | not stated | — |
| `val` | `ST_FFStatusTextVal` | not stated | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-33"></a>

## 2.16.33 — textInput (Text Box Form Field Properties)

Source: [Part 4 §2.16.33, printed p. 1613, PDF p. 2402](../../../OpenXmlSpec.pdf#page=2402).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies a set of properties which shall be associated with the parent FORMTEXT text box form field (§2.16.5.28) within the document. If the parent form field is not a text box (i.e. its field code does not have a value of FORMTEXT), then these properties may be ignored.

**XML:** `w:textInput`.

**SDK candidates:** `Wordprocessing.TextInput`.

**Schema type declarations:** `CT_FFTextInput`.

**Referenced schema/base types:** `CT_DecimalNumber`, `CT_FFTextType`, `CT_String`.

**Parent contexts:** Parent Elements ffData (§2.16.17).

**Child element references:** `default` (§2.16.10); `format` (§2.16.22); `maxLength` (§2.16.27); `type` (§2.16.34).

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.

<a id="s-2-16-34"></a>

## 2.16.34 — type (Text Box Form Field Type)

Source: [Part 4 §2.16.34, printed p. 1614, PDF p. 2403](../../../OpenXmlSpec.pdf#page=2403).

**Kind:** element. **Project status:** Not assessed individually; inclusion in this catalog does not mean the project supports it.

This element specifies the type of the contents of the current text box form field. This element shall not be used to prevent the successful loading of any contents in the field, but shall be used to parse the formatting specified in the format element (§2.16.22) and should be used to prevent the addition of illegal content when its contents are edited by an application. If this element is omitted, then its default value shall be assumed to be regular.

**XML:** `w:type`.

**SDK candidates:** `Wordprocessing.DocPartType`, `Wordprocessing.MailMergeFieldType`, `Wordprocessing.MailMergeSource`, `Wordprocessing.SectionType`, `Wordprocessing.TextBoxFormFieldType`.

**Schema type declarations:** `CT_FFTextType`.

**Referenced schema/base types:** `ST_FFTextType`.

**Parent contexts:** textInput (§2.16.33).

### Local schema attributes

| Attribute | Schema type | Use | Default / fixed |
|---|---|---|---|
| `val` | `ST_FFTextType` | required | — |

- [ ] Read the source, including omitted-value, inheritance, unit, and context rules.
- [ ] Implement or explicitly document a deliberate preservation/rejection policy; add a focused fixture before marking complete.
