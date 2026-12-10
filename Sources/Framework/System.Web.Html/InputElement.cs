//-----------------------------------------------------------------------
// <copyright file="InputElement.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web.Html
{
    using System.Runtime.CompilerServices;

    /// <summary>
    /// Definition for InputElement.
    /// </summary>
    [IgnoreNamespace, ScriptName("HTMLInputElement")]
    public class InputElement : Element
    {
        /// <summary>
        /// Name of the on change event.
        /// </summary>
        public const string OnChangeEvtName = "change";

        /// <summary>
        /// Default constructor.
        /// </summary>
        internal extern InputElement();

        /// <summary>
        /// Gets the on change event handler.
        /// </summary>
        /// <value>
        /// The on change event handler.
        /// </value>
        public extern event Action<InputElement, ElementEvent> OnChange;

        public extern string AutoComplete
        { get; set; }

        public extern bool AutoFocus
        { get; set; }

        /// <summary>
        /// The default value.
        /// </summary>
        public extern string DefaultValue
        { get; }

        /// <summary>
        /// The form.
        /// </summary>
        public extern FormElement Form
        { get; }

        /// <summary>
        /// The name.
        /// </summary>
        public extern string Name
        { get; set; }

        /// <summary>
        /// The type.
        /// </summary>
        public extern string Type
        { get; set; }

        /// <summary>
        /// The value.
        /// </summary>
        public extern string Value
        { get; set; }

        /// <summary>
        /// Index of the first selected character, or of the caret when nothing is selected.
        /// Only textarea and inputs of type text, search, url, tel and password have a selection:
        /// on other types (email, number, checkbox, ...) it is null and a set throws.
        /// </summary>
        public extern int? SelectionStart
        { get; set; }

        /// <summary>
        /// Index just past the last selected character, or of the caret when nothing is selected.
        /// Null on input types with no selection, as for <see cref="SelectionStart"/>.
        /// </summary>
        public extern int? SelectionEnd
        { get; set; }

        /// <summary>
        /// The direction of the selection: "forward", "backward" or "none".
        /// Null on input types with no selection.
        /// </summary>
        public extern string SelectionDirection
        { get; set; }

        /// <summary>
        /// Selects the text from <paramref name="start"/> up to <paramref name="end"/>;
        /// equal indices place the caret.
        /// </summary>
        public extern void SetSelectionRange(int start, int end);

        /// <summary>
        /// Selects the text from <paramref name="start"/> up to <paramref name="end"/> in a
        /// <paramref name="direction"/> of "forward", "backward" or "none".
        /// </summary>
        public extern void SetSelectionRange(int start, int end, string direction);

        /// <summary>
        /// Selects this object.
        /// </summary>
        public extern void Select();
    }
}