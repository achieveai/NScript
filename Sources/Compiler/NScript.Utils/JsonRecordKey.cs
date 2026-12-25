namespace NScript.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;

    /// <summary>
    /// The JSON keys that a record marked [JsonType] can have (ADR 0027). The C# compiler step and
    /// the converter both check them.
    /// </summary>
    public static class JsonRecordKey
    {
        // toString and toLocaleString would hide the functions that a call through object needs.
        private static readonly HashSet<string> reserved = new HashSet<string>(StringComparer.Ordinal)
        {
            "importedExtension", "toJSON", "__proto__", "toString", "toLocaleString",
        };

        /// <summary>
        /// Whether the key is a JS identifier name, because it is written without quotes, and is not
        /// one that the object needs. JS keywords are identifier names.
        /// </summary>
        public static bool IsValid(string key)
        {
            if (string.IsNullOrEmpty(key) || reserved.Contains(key))
            {
                return false;
            }

            var isStart = true;
            foreach (var rune in key.EnumerateRunes())
            {
                if (!IsIdentifierStart(rune) && (isStart || !IsIdentifierPart(rune)))
                {
                    return false;
                }

                isStart = false;
            }

            return true;
        }

        // ECMAScript's ID_Start: the letters and Other_ID_Start, without Pattern_Syntax, whose only
        // letter is U+2E2F. A letter newer than .NET's Unicode tables is rejected.
        private static bool IsIdentifierStart(Rune rune)
            => rune.Value is '$' or '_' or 0x1885 or 0x1886 or 0x2118 or 0x212E or 0x309B or 0x309C
                || (rune.Value != 0x2E2F
                    && Rune.GetUnicodeCategory(rune) is UnicodeCategory.UppercaseLetter
                        or UnicodeCategory.LowercaseLetter
                        or UnicodeCategory.TitlecaseLetter
                        or UnicodeCategory.ModifierLetter
                        or UnicodeCategory.OtherLetter
                        or UnicodeCategory.LetterNumber);

        // What ID_Continue adds: marks, digits, connectors and Other_ID_Continue; and the two joiners.
        private static bool IsIdentifierPart(Rune rune)
            => rune.Value is 0x200C or 0x200D or 0x00B7 or 0x0387 or (>= 0x1369 and <= 0x1371) or 0x19DA or 0x30FB or 0xFF65
                || Rune.GetUnicodeCategory(rune) is UnicodeCategory.NonSpacingMark
                    or UnicodeCategory.SpacingCombiningMark
                    or UnicodeCategory.DecimalDigitNumber
                    or UnicodeCategory.ConnectorPunctuation;
    }
}