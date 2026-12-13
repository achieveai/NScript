//-----------------------------------------------------------------------
// <copyright file="Element.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web.Html
{
    using System;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Web.Html.Filters;

    /// <summary>
    /// Definition for Element.
    /// </summary>
    [IgnoreNamespace, ScriptName("HTMLElement")]
    public class Element : Node
    {
        /// <summary>
        /// Name of the on key up event.
        /// </summary>
        public const string OnKeyUpEvtName = "keyup";

        /// <summary>
        /// Name of the on key down event.
        /// </summary>
        public const string OnKeyDownEvtName = "keydown";

        /// <summary>
        /// The on key press evtname.
        /// </summary>
        public const string OnKeyPressEvtName = "keypress";

        /// <summary>
        /// Name of the on mouse up event.
        /// </summary>
        public const string OnMouseUpEvtName = "mouseup";

        /// <summary>
        /// Name of the on mouse down event.
        /// </summary>
        public const string OnMouseDownEvtName = "mousedown";

        /// <summary>
        /// Name of the on mouse enter event.
        /// </summary>
        public const string OnMouseEnterEvtName = "mouseenter";

        /// <summary>
        /// Name of the on mouse out event.
        /// </summary>
        public const string OnMouseOutEvtName = "mouseout";

        /// <summary>
        /// Name of the on mouse move event.
        /// </summary>
        public const string OnMouseMoveEvtName = "mousemove";

        /// <summary>
        /// Name of the on mouse wheel event.
        /// </summary>
        public const string OnMouseWheelEvtName = "mousewheel";

        /// <summary>
        /// Name of the on click event.
        /// </summary>
        public const string OnClickEvtName = "click";

        /// <summary>
        /// Name of the on focus event.
        /// </summary>
        public const string OnFocusEvtName = "focus";

        /// <summary>
        /// Name of the on blur event.
        /// </summary>
        public const string OnBlurEvtName = "blur";

        /// <summary>
        /// Name of the on scroll event.
        /// </summary>
        public const string OnScrollEvtName = "scroll";

        /// <summary>
        /// Name of the on paste event.
        /// </summary>
        public const string OnPasteEvtName = "paste";

        /// <summary>
        /// Name of the on touch start event.
        /// </summary>
        public const string OnTouchStartEvtName = "touchstart";

        /// <summary>
        /// Name of the on touch end event.
        /// </summary>
        public const string OnTouchEndEvtName = "touchend";

        /// <summary>
        /// Name of the on touch move event.
        /// </summary>
        public const string OnTouchMoveEvtName = "touchmove";

        /// <summary>
        /// Name of the on animation start event.
        /// </summary>
        public const string OnAnimationStartEvtName = "animationstart";

        /// <summary>
        /// Name of the on animation end event.
        /// </summary>
        public const string OnAnimationEndEvtName = "animationend";

        /// <summary>
        /// Name of the on web kit animation start event.
        /// </summary>
        public const string OnWebKitAnimationStartEvtName = "webkitAnimationStart";

        /// <summary>
        /// Name of the on web kit animation end event.
        /// </summary>
        public const string OnWebKitAnimationEndEvtName = "webkitAnimationEnd";

        /// <summary>
        /// Default constructor.
        /// </summary>
        protected extern Element();

        /// <summary>
        /// Gets or sets the first element child.
        /// </summary>
        /// <value>
        /// The first element child.
        /// </value>
        public extern Element FirstElementChild
        { get; set; }

        /// <summary>
        /// Gets or sets the last element child.
        /// </summary>
        /// <value>
        /// The last element child.
        /// </value>
        public extern Element LastElementChild
        { get; set; }

        /// <summary>
        /// The previous element sibling.
        /// </summary>
        public extern Element PreviousElementSibling
        { get; }

        /// <summary>
        /// The next element sibling.
        /// </summary>
        public extern Element NextElementSibling
        { get; }

        /// <summary>
        /// The access key.
        /// </summary>
        public extern string AccessKey
        { get; set; }

        /// <summary>
        /// Name of the class.
        /// </summary>
        public extern string ClassName
        { get; set; }

        /// <summary>
        /// Synchronous height of the client — reads directly from the DOM and
        /// triggers layout. Kept internal as an escape hatch for framework
        /// primitives; public callers must use the batched <see cref="ClientHeight"/>.
        /// </summary>
        [ScriptName("clientHeight")]
        internal extern double ClientHeightSync
        { get; }

        /// <summary>
        /// Batched client height. Returns a <see cref="Task{Double}"/> that
        /// resolves after the next <c>requestAnimationFrame</c>. All layout
        /// reads scheduled in the same frame share a single browser layout
        /// pass. See ADR 0015.
        /// </summary>
        public Task<double> ClientHeight
        {
            get { return Element.ReadDoubleAsync(this, ClientHeightMeasurer); }
        }

        /// <summary>
        /// The client left.
        /// </summary>
        public extern double ClientLeft
        { get; }

        /// <summary>
        /// The client top.
        /// </summary>
        public extern double ClientTop
        { get; }

        /// <summary>
        /// Synchronous width of the client — see <see cref="ClientHeightSync"/>.
        /// </summary>
        [ScriptName("clientWidth")]
        internal extern double ClientWidthSync
        { get; }

        /// <summary>
        /// Batched client width. See <see cref="ClientHeight"/>.
        /// </summary>
        public Task<double> ClientWidth
        {
            get { return Element.ReadDoubleAsync(this, ClientWidthMeasurer); }
        }

        /// <summary>
        /// The current style.
        /// </summary>
        [ScriptName("currentStyle")]
        private extern Style CurrentStyleInternal
        { get; }

        public Style CurrentStyle
        {
            get
            {
                var win = Window.Instance;
                Style rv;
                if (win.HasGetComputedStyle)
                { rv = win.GetComputedStyle(this); }
                else
                { rv = this.CurrentStyleInternal; }

                if (object.IsNullOrUndefined(rv))
                { return null; }

                return rv;
            }
        }

        /// <summary>
        /// Gets a list of class.
        /// </summary>
        /// <value>
        /// A List of class.
        /// </value>
        public extern TokenList ClassList
        { get; }

        /// <summary>
        /// The dir.
        /// </summary>
        public extern string Dir
        { get; set; }

        // TODO: Is this on Element or just some types of elements?

        /// <summary>
        /// true to disable, false to enable.
        /// </summary>
        public extern bool Disabled
        { get; set; }

        /// <summary>
        /// The identifier.
        /// </summary>
        [ScriptName("id")]
        public extern string ID
        { get; set; }

        /// <summary>
        /// The inner html.
        /// </summary>
        public extern string InnerHTML
        { get; set; }

        /// <summary>
        /// The inner text.
        /// </summary>
        public extern string InnerText
        { get; set; }

        /// <summary>
        /// Gets the outer HTML.
        /// </summary>
        /// <value>
        /// The outer HTML.
        /// </value>
        public extern string OuterHTML
        { get; }

        /// <summary>
        /// Synchronous offset height — see <see cref="ClientHeightSync"/>.
        /// </summary>
        [ScriptName("offsetHeight")]
        internal extern double OffsetHeightSync
        { get; }

        /// <summary>
        /// Batched offset height. See <see cref="ClientHeight"/>.
        /// </summary>
        public Task<double> OffsetHeight
        {
            get { return Element.ReadDoubleAsync(this, OffsetHeightMeasurer); }
        }

        /// <summary>
        /// The offset left.
        /// </summary>
        public extern double OffsetLeft
        { get; }

        /// <summary>
        /// The offset parent.
        /// </summary>
        public extern Element OffsetParent
        { get; }

        /// <summary>
        /// The offset top.
        /// </summary>
        public extern double OffsetTop
        { get; }

        /// <summary>
        /// Synchronous offset width — see <see cref="ClientHeightSync"/>.
        /// </summary>
        [ScriptName("offsetWidth")]
        internal extern double OffsetWidthSync
        { get; }

        /// <summary>
        /// Batched offset width. See <see cref="ClientHeight"/>.
        /// </summary>
        public Task<double> OffsetWidth
        {
            get { return Element.ReadDoubleAsync(this, OffsetWidthMeasurer); }
        }

        /// <summary>
        /// The runtime style.
        /// </summary>
        public extern Style RuntimeStyle
        { get; }

        /// <summary>
        /// Synchronous scroll height — see <see cref="ClientHeightSync"/>.
        /// </summary>
        [ScriptName("scrollHeight")]
        internal extern double ScrollHeightSync
        { get; }

        /// <summary>
        /// Batched scroll height. See <see cref="ClientHeight"/>.
        /// </summary>
        public Task<double> ScrollHeight
        {
            get { return Element.ReadDoubleAsync(this, ScrollHeightMeasurer); }
        }

        /// <summary>
        /// The scroll left.
        /// </summary>
        public extern double ScrollLeft
        { get; set; }

        /// <summary>
        /// The scroll top.
        /// </summary>
        public extern double ScrollTop
        { get; set; }

        /// <summary>
        /// Synchronous scroll width — see <see cref="ClientHeightSync"/>.
        /// </summary>
        [ScriptName("scrollWidth")]
        internal extern double ScrollWidthSync
        { get; }

        /// <summary>
        /// Batched scroll width. See <see cref="ClientHeight"/>.
        /// </summary>
        public Task<double> ScrollWidth
        {
            get { return Element.ReadDoubleAsync(this, ScrollWidthMeasurer); }
        }

        /// <summary>
        /// The style.
        /// </summary>
        public extern Style Style
        { get; }

        /// <summary>
        /// Zero-based index of the tab.
        /// </summary>
        public extern int TabIndex
        { get; set; }

        /// <summary>
        /// Name of the tag.
        /// </summary>
        public extern string TagName
        { get; }

        /// <summary>
        /// The title.
        /// </summary>
        public extern string Title
        { get; set; }

        /// <summary>
        /// Need support for static instance methods for filters. the return type is List&lt;
        /// VisualFilter&gt;
        /// </summary>
        private extern NativeArray<VisualFilter> filters
        { get; }

        /// <summary>
        /// Gets the on key down.
        /// </summary>
        /// <value>
        /// The on key down.
        /// </value>
        public extern event Action<Element, ElementEvent> OnKeyDown;

        /// <summary>
        /// Gets the on key up.
        /// </summary>
        /// <value>
        /// The on key up.
        /// </value>
        public extern event Action<Element, ElementEvent> OnKeyUp;

        /// <summary>
        /// Gets the on key press.
        /// </summary>
        /// <value>
        /// The on key press.
        /// </value>
        public extern event Action<Element, ElementEvent> OnKeyPress;

        /// <summary>
        /// Gets the on mouse up.
        /// </summary>
        /// <value>
        /// The on mouse up.
        /// </value>
        public extern event Action<Element, ElementEvent> OnMouseUp;

        /// <summary>
        /// Gets the on mouse down.
        /// </summary>
        /// <value>
        /// The on mouse down.
        /// </value>
        public extern event Action<Element, ElementEvent> OnMouseDown;

        /// <summary>
        /// Gets the on mouse enter.
        /// </summary>
        /// <value>
        /// The on mouse enter.
        /// </value>
        public extern event Action<Element, ElementEvent> OnMouseEnter;

        /// <summary>
        /// Gets the on mouse out.
        /// </summary>
        /// <value>
        /// The on mouse out.
        /// </value>
        public extern event Action<Element, ElementEvent> OnMouseOut;

        /// <summary>
        /// Gets the on mouse move event.
        /// </summary>
        /// <value>
        /// The on mouse move event.
        /// </value>
        public extern event Action<Element, ElementEvent> OnMouseMove;

        /// <summary>
        /// Gets the on mouse wheel event handler.
        /// </summary>
        /// <value>
        /// The on mouse wheel event handler.
        /// </value>
        public extern event Action<Element, ElementEvent> OnMouseWheel;

        /// <summary>
        /// Gets the on click.
        /// </summary>
        /// <value>
        /// The on click.
        /// </value>
        public extern event Action<Element, ElementEvent> OnClick;

        /// <summary>
        /// Gets the on focus event handler.
        /// </summary>
        /// <value>
        /// The on focus event handler.
        /// </value>
        public extern event Action<Element, ElementEvent> OnFocus;

        /// <summary>
        /// Gets the on blur event handler.
        /// </summary>
        /// <value>
        /// The on blur event handler.
        /// </value>
        public extern event Action<Element, ElementEvent> OnBlur;

        /// <summary>
        /// Gets the on touch start event handler.
        /// </summary>
        /// <value>
        /// The on touch start event handler.
        /// </value>
        public extern event Action<Element, ElementEvent> OnTouchStart;

        /// <summary>
        /// Gets the on touch cancel event handler.
        /// </summary>
        /// <value>
        /// The on touch cancel event handler.
        /// </value>
        public extern event Action<Element, ElementEvent> OnTouchCancel;

        /// <summary>
        /// Gets the on touch end event handler.
        /// </summary>
        /// <value>
        /// The on touch end event handler.
        /// </value>
        public extern event Action<Element, ElementEvent> OnTouchEnd;

        /// <summary>
        /// Gets the on touch move event handler.
        /// </summary>
        /// <value>
        /// The on touch move event handler.
        /// </value>
        public extern event Action<Element, ElementEvent> OnTouchMove;

        /// <summary>
        /// Gets the on scroll event handler.
        /// </summary>
        /// <value>
        /// The on scroll event handler.
        /// </value>
        public extern event Action<Element, ElementEvent> OnScroll;

        /// <summary>
        /// Event queue for all listeners interested in OnPaste events.
        /// </summary>
        public extern event Action<Element, ElementEvent> OnPaste;

        public extern event Action<Element, ElementEvent> OnTransitionEnd;

        public extern event Action<Element, ElementEvent> OnTransitionStart;

        /// <summary>
        /// Gets the on animation start event handler.
        /// </summary>
        /// <value>
        /// The on animation start event handler.
        /// </value>
        public event Action<Element, ElementEvent> OnAnimationStart
        {
            add
            {
                this.Bind(OnAnimationStartEvtName, value);
                this.Bind(OnWebKitAnimationStartEvtName, value);
            }

            remove
            {
                this.UnBind(OnAnimationStartEvtName, value);
                this.UnBind(OnWebKitAnimationStartEvtName, value);
            }
        }

        /// <summary>
        /// Gets the on animation end event handler.
        /// </summary>
        /// <value>
        /// The on animation end event handler.
        /// </value>
        public event Action<Element, ElementEvent> OnAnimationEnd
        {
            add
            {
                this.Bind(OnAnimationEndEvtName, value);
                this.Bind(OnWebKitAnimationEndEvtName, value);
            }

            remove
            {
                this.UnBind(OnAnimationEndEvtName, value);
                this.UnBind(OnWebKitAnimationEndEvtName, value);
            }
        }

        /// <summary>
        /// Appends a child.
        /// </summary>
        /// <param name="child"> The child. </param>
        /// <returns>
        /// .
        /// </returns>
        public extern Element AppendChild(Node child);

        /// <summary>
        /// Appends a child.
        /// </summary>
        /// <param name="child"> The child. </param>
        /// <returns>
        /// The child element itself.
        /// </returns>
        public extern Element AppendChild(DocumentFragment child);

        /// <summary>
        /// Blurs this object.
        /// </summary>
        public extern void Blur();

        /// <summary>
        /// Clicks this object.
        /// </summary>
        public extern void Click();

        /// <summary>
        /// Gets the clone node.
        /// </summary>
        /// <returns>
        /// .
        /// </returns>
        public extern Element CloneNode();

        /// <summary>
        /// Clone node.
        /// </summary>
        /// <param name="deep"> true to deep. </param>
        /// <returns>
        /// .
        /// </returns>
        public extern Element CloneNode(bool deep);

        /// <summary>
        /// Query if this object contains the given element.
        /// </summary>
        /// <param name="element"> The Element to test for containment. </param>
        /// <returns>
        /// true if the object is in this collection, false if not.
        /// </returns>
        public extern bool Contains(Element element);

        /// <summary>
        /// Dispatch event.
        /// </summary>
        /// <param name="eventObject"> The event object. </param>
        /// <returns>
        /// true if it succeeds, false if it fails.
        /// </returns>
        public extern bool DispatchEvent(MutableEvent eventObject);

        /// <summary>
        /// Dispatches an event built with a constructor, such as <c>new KeyboardEvent(type, init)</c>.
        /// </summary>
        /// <param name="eventObject"> The event. </param>
        /// <returns>
        /// false if the event is canceled, else true. An event canceled before this dispatch
        /// (for example, dispatched again after a handler canceled it) returns false even when
        /// no handler runs.
        /// </returns>
        public extern bool DispatchEvent(Event eventObject);

        /// <summary>
        /// Determines if we can drag drop.
        /// </summary>
        /// <returns>
        /// true if it succeeds, false if it fails.
        /// </returns>
        public extern bool DragDrop();

        /// <summary>
        /// Focus this object.
        /// </summary>
        public extern void Focus();

        /// <summary>
        /// Focuses this element, for example without scrolling it into view.
        /// </summary>
        /// <param name="options"> The options, such as <c>PreventScroll</c>. </param>
        public extern void Focus(FocusOptions options);

        /// <summary>
        /// Queries a selector.
        /// </summary>
        /// <param name="selector"> The selector. </param>
        /// <returns>
        /// The selector.
        /// </returns>
        public extern Element QuerySelector(string selector);

        /// <summary>
        /// Tests whether the element matches the given CSS selector.
        /// </summary>
        /// <param name="selector">CSS selector to test.</param>
        /// <returns>true if the element matches the selector.</returns>
        public extern bool Matches(string selector);

        /// <summary>
        /// Returns the nearest ancestor (or this element) that matches the given CSS selector.
        /// </summary>
        /// <param name="selector">CSS selector to test.</param>
        /// <returns>The matching element, or null when none matches.</returns>
        public extern Element Closest(string selector);

        /// <summary>
        /// Sends later events for this pointer to this element, even when it moves outside.
        /// Throws when the pointer is not active.
        /// </summary>
        /// <param name="pointerId">The event's <see cref="ElementEvent.PointerId"/>.</param>
        public extern void SetPointerCapture(int pointerId);

        /// <summary>
        /// Ends a capture started by <see cref="SetPointerCapture"/>. Throws when the pointer is not active.
        /// </summary>
        /// <param name="pointerId">The event's <see cref="ElementEvent.PointerId"/>.</param>
        public extern void ReleasePointerCapture(int pointerId);

        /// <summary>
        /// Returns true when this element has captured the pointer.
        /// </summary>
        /// <param name="pointerId">The event's <see cref="ElementEvent.PointerId"/>.</param>
        public extern bool HasPointerCapture(int pointerId);

        /// <summary>
        /// Scroll into view.
        /// </summary>
        public extern void ScrollIntoView();

        /// <summary>
        /// Scroll into view.
        /// </summary>
        /// <param name="alignTop"> true to align top. </param>
        public extern void ScrollIntoView(bool alignTop);

        /// <summary>
        /// Scroll into view with alignment and behavior options.
        /// </summary>
        /// <param name="options"> The options; see <see cref="ScrollLogicalPosition"/> and <see cref="ScrollIntoViewBehavior"/>. </param>
        public extern void ScrollIntoView(ScrollIntoViewOptions options);

        /// <summary>
        /// Gets the open shadow root; null when there is none or it is closed.
        /// </summary>
        public extern ShadowRoot ShadowRoot
        { get; }

        /// <summary>
        /// Attaches a shadow tree to this element.
        /// </summary>
        /// <param name="init"> The options; see <see cref="ShadowRootMode"/>. </param>
        /// <returns> The shadow root, also for a closed one. </returns>
        public extern ShadowRoot AttachShadow(ShadowRootInit init);

        /// <summary>
        /// Sets the active.
        /// </summary>
        public extern void SetActive();

        /// <summary>
        /// Gets the filters.
        /// </summary>
        /// <returns>
        /// The filters.
        /// </returns>
        public DomList<VisualFilter> GetFilters()
        {
            return new DomList<VisualFilter>(this.filters);
        }

        /// <summary>
        /// Gets the client rects list.
        /// </summary>
        /// <returns>
        /// The client rects list.
        /// </returns>
        public DomList<ClientRect> GetClientRectsList()
        {
            return new DomList<ClientRect>(this.GetClientRects());
        }

        /// <summary>
        /// Adds the class name.
        /// </summary>
        /// <param name="className"> The name of the event such as 'load'. </param>
        /// <returns>
        /// true if it succeeds, false if it fails.
        /// </returns>
        public void AddClassName(string className)
        {
            if (!object.IsNullOrUndefined(this.ClassList))
            {
                this.ClassList.Add(className);
                return;
            }

            if (className == null
                || (className = className.Trim()).Length == 0)
            {
                return;
            }

            if (this.ClassName == null
                || this.ClassName.Length == 0)
            {
                this.ClassName = className;
                return;
            }

            int index = 0;
            while ((index = this.ClassName.IndexOf(className, index)) != -1)
            {
                if ((index == 0 || this.ClassName[index - 1] == ' ')
                    && (index == this.ClassName.Length - className.Length || this.ClassName[index + className.Length] == ' '))
                {
                    return;
                }

                index++;
            }

            this.ClassName = this.ClassName + " " + className;
            return;
        }

        /// <summary>
        /// Query if 'className' has class name.
        /// </summary>
        /// <param name="className"> The name of the event such as 'load'. </param>
        /// <returns>
        /// true if class name, false if not.
        /// </returns>
        public bool HasClassName(string className)
        {
            if (!object.IsNullOrUndefined(this.ClassList))
            {
                return this.ClassList.Contains(className);
            }

            int index = 0;
            while ((index = this.ClassName.IndexOf(className, index + 1)) != -1)
            {
                if ((index == 0 || this.ClassName[index - 1] == ' ')
                    && (index == this.ClassName.Length - className.Length || this.ClassName[index + className.Length] == ' '))
                {
                    return true;
                }

                index++;
            }

            return false;
        }

        /// <summary>
        /// Removes the class name described by className.
        /// </summary>
        /// <param name="className"> The name of the event such as 'load'. </param>
        /// <returns>
        /// true if it succeeds, false if it fails.
        /// </returns>
        public void RemoveClassName(string className)
        {
            if (!object.IsNullOrUndefined(this.ClassList))
            {
                this.ClassList.Remove(className);
                return;
            }

            if (className == null
                || (className = className.Trim()).Length == 0
                || this.ClassName == null
                || this.ClassName.Length == 0)
            {
                return;
            }

            int index = 0;
            while ((index = this.ClassName.IndexOf(className, index)) != -1)
            {
                if ((index == 0 || this.ClassName[index - 1] == ' ')
                    && (index == this.ClassName.Length - className.Length || this.ClassName[index + className.Length] == ' '))
                {
                    this.ClassName = this.ClassName.Substring(0, index > 0 ? index - 1 : 0) + this.ClassName.Substring(index + className.Length);
                    return;
                }

                index++;
            }

            return;
        }

        /// <summary>
        /// Toggle class name.
        /// </summary>
        /// <param name="className"> Name of the class. </param>
        public void ToggleClassName(string className)
        {
            if (!object.IsNullOrUndefined(this.ClassList))
            {
                this.ClassList.Toggle(className);
            }

            if (this.HasClassName(className))
            {
                this.RemoveClassName(className);
            }
            else
            {
                this.AddClassName(className);
            }
        }

        /// <summary>
        /// Binds.
        /// </summary>
        /// <param name="eventName"> The name of the event such as 'load'. </param>
        /// <param name="handler">   The handler. </param>
        /// <param name="capture">   (optional) the capture. </param>
        public void Bind(string eventName, Action<Element, ElementEvent> handler, bool capture = false)
        {
            EventBinder.AddEvent(this, eventName, handler, capture);
        }

        /// <summary>
        /// Un bind.
        /// </summary>
        /// <param name="eventName"> The name of the event such as 'load'. </param>
        /// <param name="handler">   The handler. </param>
        /// <param name="capture">   (optional) the capture. </param>
        public void UnBind(string eventName, Action<Element, ElementEvent> handler, bool capture = false)
        {
            EventBinder.RemoveEvent(this, eventName, handler, capture);
        }

        /// <summary>
        /// Un bind.
        /// </summary>
        /// <param name="eventName"> The name of the event such as 'load'. </param>
        public void UnBind(string eventName)
        {
            EventBinder.RemoveEvent(this, eventName, true);
            EventBinder.RemoveEvent(this, eventName, false);
        }

        /// <summary>
        /// Unbinds all events registered through Bind.
        /// </summary>
        public void UnBindAll()
        {
            EventBinder.CleanUp(this);
        }

        /// <summary>
        /// Hides this element by setting display to none.
        /// </summary>
        public void Hide()
        {
            this.Style.Display = "none";
        }

        /// <summary>
        /// Shows this object by setting display to default.
        /// </summary>
        public void Show()
        {
            this.Style.Display = string.Empty;
        }

        /// <summary>
        /// Gets the client rects.
        /// </summary>
        /// <returns>
        /// The client rects.
        /// </returns>
        private extern NativeArray<ClientRect> GetClientRects();

        /// <summary>
        /// Synchronous bounding rect — reads directly from the DOM and triggers
        /// layout. Kept internal for framework primitives; public callers must
        /// use the batched <see cref="GetBoundingClientRect"/> overload.
        /// </summary>
        [ScriptName("getBoundingClientRect")]
        internal extern ClientRect GetBoundingClientRectSync();

        /// <summary>
        /// Batched bounding rect. Returns a <see cref="Task{ClientRect}"/> that
        /// resolves after the next <c>requestAnimationFrame</c>. See ADR 0015.
        /// </summary>
        public Task<ClientRect> GetBoundingClientRect()
        {
            return Element.ReadClientRectAsync(this, BoundingClientRectMeasurer);
        }

        /// <summary>
        /// Gets the elements by class name internal.
        /// </summary>
        /// <param name="className"> Name of the class. </param>
        /// <returns>
        /// The elements by class name internal.
        /// </returns>
        [ScriptName("getElementsByClassName")]
        public extern NativeArray<Element> GetElementsByClassName(string className);

        /// <summary>
        /// Gets the elements by tag name internal.
        /// </summary>
        /// <param name="tagName"> Name of the tag. </param>
        /// <returns>
        /// The elements by tag name internal.
        /// </returns>
        [ScriptName("getElementsByTagName")]
        public extern NativeArray<Element> GetElementsByTagName(string tagName);

        /// <summary>
        /// Queries a selector all internal.
        /// </summary>
        /// <param name="selector"> The selector. </param>
        /// <returns>
        /// The selector all internal.
        /// </returns>
        [ScriptName("querySelectorAll")]
        public extern NativeArray<Element> QuerySelectorAll(string selector);

        /// <summary>
        /// Attach event.
        /// </summary>
        /// <param name="eventName"> Name of the event. </param>
        /// <param name="handler">   The handler. </param>
        internal extern void AttachEvent(string eventName, Action handler);

        /// <summary>
        /// Detach event.
        /// </summary>
        /// <param name="eventName"> Name of the event. </param>
        /// <param name="handler">   The handler. </param>
        internal extern void DetachEvent(string eventName, Action handler);

        /// <summary>
        /// Adds a listener for the specified event.
        /// </summary>
        /// <param name="eventName">  The name of the event such as 'load'. </param>
        /// <param name="listener">   The listener to be invoked in response to the event. </param>
        /// <param name="useCapture"> Whether the listener wants to initiate capturing the event. </param>
        internal extern void AddEventListener(string eventName, Action<ElementEvent> listener, bool useCapture);

        /// <summary>
        /// Removes a listener for the specified event.
        /// </summary>
        /// <param name="eventName">  The name of the event such as 'load'. </param>
        /// <param name="listener">   The listener to be invoked in response to the event. </param>
        /// <param name="useCapture"> Whether the listener wants to initiate capturing the event. </param>
        internal extern void RemoveEventListener(string eventName, Action<ElementEvent> listener, bool useCapture);

        // ----------------------------------------------------------------
        //   Layout-read batching hooks (ADR 0015)
        // ----------------------------------------------------------------
        //
        // System.Web.Html sits below Sunlight.Framework in the dependency
        // graph, so Element cannot reference LayoutBatcher directly. Instead
        // LayoutBatcher installs delegate hooks at startup (same pattern as
        // EventBinder.OnEventDispatch). The synchronous *Sync accessors above
        // remain as the escape hatch the hooks ultimately call during the
        // rAF measurement phase.

        /// <summary>
        /// Hook installed by <c>Sunlight.Framework.LayoutBatcher</c> that
        /// routes <c>double</c>-valued layout reads through the batcher.
        /// </summary>
        public static Func<Element, Func<Element, double>, Promise<double>> AsyncReadDouble;

        /// <summary>
        /// Hook installed by <c>Sunlight.Framework.LayoutBatcher</c> that
        /// routes <see cref="ClientRect"/> reads through the batcher.
        /// </summary>
        public static Func<Element, Func<Element, ClientRect>, Promise<ClientRect>> AsyncReadClientRect;

        // Static measurer delegates — reused across every call-site so each
        // async property access does not allocate a fresh closure.
        private static readonly Func<Element, double> ClientHeightMeasurer = e => e.ClientHeightSync;
        private static readonly Func<Element, double> ClientWidthMeasurer = e => e.ClientWidthSync;
        private static readonly Func<Element, double> OffsetHeightMeasurer = e => e.OffsetHeightSync;
        private static readonly Func<Element, double> OffsetWidthMeasurer = e => e.OffsetWidthSync;
        private static readonly Func<Element, double> ScrollHeightMeasurer = e => e.ScrollHeightSync;
        private static readonly Func<Element, double> ScrollWidthMeasurer = e => e.ScrollWidthSync;
        private static readonly Func<Element, ClientRect> BoundingClientRectMeasurer = e => e.GetBoundingClientRectSync();

        /// <summary>
        /// Routes a double measurement through the installed
        /// <see cref="AsyncReadDouble"/> hook and returns the result as a
        /// <see cref="Task{Double}"/>.
        /// </summary>
        internal static Task<double> ReadDoubleAsync(Element el, Func<Element, double> measurer)
        {
            var hook = AsyncReadDouble;
            if (hook == null)
            {
                throw new Exception(
                    "LayoutBatcher hook is not installed. Call Sunlight.Framework.LayoutBatcher.Init() during startup.");
            }
            return ToTask<double>(hook(el, measurer));
        }

        /// <summary>
        /// Routes a <see cref="ClientRect"/> measurement through the
        /// installed <see cref="AsyncReadClientRect"/> hook.
        /// </summary>
        internal static Task<ClientRect> ReadClientRectAsync(Element el, Func<Element, ClientRect> measurer)
        {
            var hook = AsyncReadClientRect;
            if (hook == null)
            {
                throw new Exception(
                    "LayoutBatcher hook is not installed. Call Sunlight.Framework.LayoutBatcher.Init() during startup.");
            }
            return ToTask<ClientRect>(hook(el, measurer));
        }

        /// <summary>
        /// Zero-cost compile-time bridge from <see cref="Promise{T}"/> to
        /// <see cref="Task{T}"/>. Both carry <c>[ScriptName("Promise")]</c>,
        /// so the runtime object is identical — only the CLR type differs.
        /// </summary>
        [Script("return p;")]
        private static extern Task<T> ToTask<T>(Promise<T> p);
    }
}