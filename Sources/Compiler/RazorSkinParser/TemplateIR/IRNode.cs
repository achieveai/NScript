using System.Collections.Generic;
using NScript.Utils;

namespace NScript.RazorSkin.TemplateIR
{
    public abstract class IRNode
    {
        public List<IRNode> Children { get; set; } = new List<IRNode>();

        /// <summary>
        /// Optional source position of this IR node in the originating
        /// <c>.skin.cshtml</c> template. Populated by
        /// <see cref="TemplateIRBuilder"/> from the upstream Razor
        /// <c>IntermediateNode.Source</c> span and forwarded by the JST
        /// code generators onto emitted <c>JST</c> nodes so the final
        /// source map can trace generated JavaScript back to the template.
        /// Null when the Razor parser could not attribute a position to
        /// the node (e.g. synthetic / whitespace-only nodes); callers must
        /// short-circuit on null.
        /// </summary>
        public Location Location { get; set; }
    }

    /// <summary>Root of a skin template IR tree.</summary>
    public class SkinTemplateNode : IRNode
    {
        public string TemplateName { get; set; }
        public string ModelTypeName { get; set; }
        public string ControlTypeName { get; set; }
        public List<string> UsingNamespaces { get; set; } = new List<string>();
        public List<FunctionNode> Functions { get; set; } = new List<FunctionNode>();
        /// <summary>
        /// For item templates inside foreach loops, this is the prefix to strip from
        /// property expressions (e.g., "item." for @foreach(var item in ...)).
        /// </summary>
        public string ItemVariablePrefix { get; set; }
        /// <summary>
        /// For an item template: the analysis could not type the loop item, so its reads carry
        /// no dependencies of their own (#283).
        /// </summary>
        public bool ItemTypeUnknown { get; set; }
        /// <summary>
        /// Ordered list of CSS stylesheet resource names referenced via @styles directives.
        /// Used for CSS class validation and output emission.
        /// </summary>
        public List<string> StylesheetResourceNames { get; set; } = new List<string>();
    }

    /// <summary>Static HTML content (no bindings).</summary>
    public class HtmlNode : IRNode
    {
        public string HtmlContent { get; set; }
    }

    /// <summary>An @ expression bound to a DOM target (text, attribute, style, CSS class).</summary>
    public class ExpressionBindingNode : IRNode
    {
        public BindingClassification Classification { get; set; }
        public ExpressionTarget Target { get; set; }
        public string ElementId { get; set; } // Part ID if element has id= attribute
        public string AttributeName { get; set; } // For Attribute/Style targets: "title", "data-count", etc.
        public string AttributePrefix { get; set; } // Static text before the expression: "display: " in style="display: @expr"

        /// <summary>
        /// A TextContent binding that is the only content of a raw-text element
        /// (&lt;textarea&gt;, &lt;option&gt;, &lt;title&gt;). Such content cannot hold a placeholder
        /// span, so the binding sets the owner element's textContent instead.
        /// </summary>
        public bool TargetsOwnerElement { get; set; }
    }

    public enum ExpressionTarget
    {
        TextContent,    // @Model.Name as text node
        Attribute,      // value="@Model.X"
        CssClass,       // class="@expr"
        Style           // style="display: @expr"
    }

    public class AttributeExpressionInfo
    {
        public string AttributeName { get; set; }
    }

    /// <summary>Reactive @if / @else block.</summary>
    public class ConditionalNode : IRNode
    {
        public BindingClassification Condition { get; set; }
        public List<IRNode> TrueBranch { get; set; } = new List<IRNode>();
        public List<IRNode> FalseBranch { get; set; } = new List<IRNode>();
        public bool IsReactive { get; set; } // true if condition has observable dependencies
    }

    /// <summary>Reactive @foreach block.</summary>
    public class LoopNode : IRNode
    {
        public string ItemVariableName { get; set; }       // "order" in @foreach(var order in ...)
        public string CollectionExpression { get; set; }   // "Model.Orders"
        public bool IsObservableCollection { get; set; }   // true → incremental DOM updates
        public bool ItemTypeUnknown { get; set; }          // analysis could not type the item
        public BindingSourceKind CollectionSourceKind { get; set; }
        public List<IRNode> ItemTemplate { get; set; } = new List<IRNode>(); // Loop body IR
    }

    /// <summary>DOM event handler (onclick, onchange, etc.).</summary>
    public class EventNode : IRNode
    {
        public string DomEventName { get; set; }           // "click", "change", etc.
        public string HandlerExpression { get; set; }      // "Model.OnSubmit" or "(evt) => ..."
        public bool IsLambda { get; set; }                 // true if inline lambda
    }

    /// <summary>Helper function from @functions block.</summary>
    public class FunctionNode : IRNode
    {
        public string FunctionName { get; set; }
        public string CSharpSource { get; set; }
        public bool IsPure { get; set; }                   // true if no Model/Control references
        public List<ObservableDependency> Dependencies { get; set; } = new List<ObservableDependency>();
    }

    /// <summary>Child UIElement declared as PascalCase tag.</summary>
    public class SubControlNode : IRNode
    {
        public string TypeName { get; set; }               // "ListView", "SearchBox"
        public int RuntimeMarkerIdx { get; set; } = -1;    // Assigned by topology builder
        public string ResolvedTypeName { get; set; }       // Fully qualified type name
        public string ElementId { get; set; }              // Part ID from id= attribute
        public string TagName { get; set; } = "div";       // Custom HTML tag from [TagName] attribute
        public List<KeyValuePair<string, string>> DomAttributes { get; set; } // From [DomAttribute] attributes

        /// <summary>
        /// Static <c>id</c>, <c>data-*</c> and <c>aria-*</c> attributes written on the control tag,
        /// in source order, with their markup values. They go on the host element as written.
        /// Bound ones are <see cref="SubControlPropertyBinding.IsHostAttribute"/> bindings.
        /// </summary>
        public List<KeyValuePair<string, string>> HostAttributes { get; set; } = new List<KeyValuePair<string, string>>();
        public List<SubControlPropertyBinding> PropertyBindings { get; set; } = new List<SubControlPropertyBinding>();
        public List<EventNode> EventBindings { get; set; } = new List<EventNode>();

        /// <summary>
        /// The tag has caller content (<c>&lt;X&gt;...&lt;/X&gt;</c>). The content follows as
        /// ordinary sibling IR nodes up to the matching <see cref="SubControlEndNode"/>; the host
        /// emits only its open tag (marked <c>data-ns-content</c>) and the child skin projects
        /// the content into its <c>@RenderBody()</c> / <c>@RenderSlot("name")</c> outlet.
        /// </summary>
        public bool HasContent { get; set; }
    }

    /// <summary>
    /// Closes the host of the nearest open <see cref="SubControlNode"/> with content at the same
    /// IR level. Field-less on purpose: the HTML emitters pair it with its open tag by a stack.
    /// </summary>
    public class SubControlEndNode : IRNode
    {
    }

    public class SubControlPropertyBinding
    {
        public string PropertyName { get; set; }           // "ObservableList", "Query"
        public BindingClassification Classification { get; set; }
        public bool IsLiteral { get; set; }                 // Value has no Razor @ expression
        public bool IsDelegate { get; set; }                // Resolved target property is a delegate

        /// <summary>
        /// A bound <c>id</c>, <c>data-*</c> or <c>aria-*</c> on the control tag: an attribute of the
        /// host element (<see cref="PropertyName"/> is the attribute name), never a C# property.
        /// </summary>
        public bool IsHostAttribute { get; set; }
    }
}
