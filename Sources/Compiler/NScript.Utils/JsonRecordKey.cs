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

        private static bool IsIdentifierStart(Rune rune)
            => rune.Value is '$' or '_'
                || Rune.GetUnicodeCategory(rune) is UnicodeCategory.UppercaseLetter
                    or UnicodeCategory.LowercaseLetter
                    or UnicodeCategory.TitlecaseLetter
                    or UnicodeCategory.ModifierLetter
                    or UnicodeCategory.OtherLetter
                    or UnicodeCategory.LetterNumber;

        private static bool IsIdentifierPart(Rune rune)
            => rune.Value is 0x200C or 0x200D
                || Rune.GetUnicodeCategory(rune) is UnicodeCategory.NonSpacingMark
                    or UnicodeCategory.SpacingCombiningMark
                    or UnicodeCategory.DecimalDigitNumber
                    or UnicodeCategory.ConnectorPunctuation;
    }
}