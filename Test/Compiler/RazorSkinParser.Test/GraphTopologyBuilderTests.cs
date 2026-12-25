using Microsoft.VisualStudio.TestTools.UnitTesting;
using FluentAssertions;
using NScript.RazorSkin.CodeGen;
using NScript.RazorSkin.TemplateIR;
using System.Collections.Generic;
using System.Linq;
using static RazorSkinParser.Test.TopologyTestHelpers;

namespace RazorSkinParser.Test
{
    [TestClass]
    public class GraphTopologyBuilderTests
    {
        [TestMethod]
        public void SimpleTextBinding_ProducesSourcePropertyDomTarget()
        {
            // IR: @Model.Name as text content
            var template = MakeTemplate(
                MakeBinding("Model.Name", BindingMode.OneWay, ExpressionTarget.TextContent, "e0", "Name"));

            var topology = GraphTopologyBuilder.Build(template);

            // Expected: Source(0) -> Property(1) -> DomTarget(2)
            topology.NodeCount.Should().Be(3);
            topology.NodeTypes[0].Should().Be(GraphNodeTypeConstants.Source);
            topology.NodeTypes[1].Should().Be(GraphNodeTypeConstants.Property);
            topology.NodeTypes[2].Should().Be(GraphNodeTypeConstants.DomTarget);

            // Property node getter
            topology.GetterExpressions[1].Should().Be("Name");

            // Adjacency: Source -> Property, Property -> DomTarget
            topology.Consumers[0].Should().Contain(1);
            topology.Consumers[1].Should().Contain(2);

            // 1 subscription for "Name"
            topology.Subscriptions.Should().HaveCount(1);
            topology.Subscriptions[0].PropertyName.Should().Be("Name");
            topology.Subscriptions[0].NodeIdx.Should().Be(1);

            // 1 DOM target
            topology.DomTargets.Should().HaveCount(1);
            topology.DomTargets[0].NodeIdx.Should().Be(2);
            topology.DomTargets[0].Target.Should().Be(ExpressionTarget.TextContent);

            topology.ModelTypeName.Should().Be("TestModel");
        }

        [TestMethod]
        public void TwoBindings_ShareSourceAndDeduplicateProperty()
        {
            // IR: @Model.Name appears twice
            var template = MakeTemplate(
                MakeBinding("Model.Name", BindingMode.OneWay, ExpressionTarget.TextContent, "e0", "Name"),
                MakeBinding("Model.Name", BindingMode.OneWay, ExpressionTarget.TextContent, "e1", "Name"));

            var topology = GraphTopologyBuilder.Build(template);

            // Source(0) -> Property(1) -> DomTarget(2), DomTarget(3)
            topology.NodeCount.Should().Be(4);
            topology.NodeTypes[0].Should().Be(GraphNodeTypeConstants.Source);
            topology.NodeTypes[1].Should().Be(GraphNodeTypeConstants.Property);
            topology.NodeTypes[2].Should().Be(GraphNodeTypeConstants.DomTarget);
            topology.NodeTypes[3].Should().Be(GraphNodeTypeConstants.DomTarget);

            // Property node fans out to 2 DomTargets
            topology.Consumers[1].Should().HaveCount(2);
            topology.Consumers[1].Should().Contain(2);
            topology.Consumers[1].Should().Contain(3);

            // Still only 1 subscription (property is deduplicated)
            topology.Subscriptions.Should().HaveCount(1);

            // 2 DOM targets
            topology.DomTargets.Should().HaveCount(2);
        }

        [TestMethod]
        public void TwoDistinctProperties_CreateSeparatePropertyNodes()
        {
            // IR: @Model.Name and @Model.Count
            var template = MakeTemplate(
                MakeBinding("Model.Name", BindingMode.OneWay, ExpressionTarget.TextContent, "e0", "Name"),
                MakeBinding("Model.Count", BindingMode.OneWay, ExpressionTarget.TextContent, "e1", "Count"));

            var topology = GraphTopologyBuilder.Build(template);

            // Source(0) -> Property_Name(1) -> DomTarget(2)
            //           -> Property_Count(3) -> DomTarget(4)
            topology.NodeCount.Should().Be(5);
            topology.NodeTypes[0].Should().Be(GraphNodeTypeConstants.Source);
            topology.NodeTypes[1].Should().Be(GraphNodeTypeConstants.Property);
            topology.NodeTypes[2].Should().Be(GraphNodeTypeConstants.DomTarget);
            topology.NodeTypes[3].Should().Be(GraphNodeTypeConstants.Property);
            topology.NodeTypes[4].Should().Be(GraphNodeTypeConstants.DomTarget);

            // Source fans out to 2 property nodes
            topology.Consumers[0].Should().HaveCount(2);
            topology.Consumers[0].Should().Contain(1);
            topology.Consumers[0].Should().Contain(3);

            // 2 subscriptions
            topology.Subscriptions.Should().HaveCount(2);
            topology.Subscriptions.Select(s => s.PropertyName)
                .Should().BeEquivalentTo(new[] { "Name", "Count" });
        }

        [TestMethod]
        public void OneTimeBinding_HasNoSubscription()
        {
            // IR: @Model.AppVersion with Mode=OneTime
            var template = MakeTemplate(
                MakeBinding("Model.AppVersion", BindingMode.OneTime, ExpressionTarget.TextContent, "e0", "AppVersion"));

            var topology = GraphTopologyBuilder.Build(template);

            // Source(0) -> Property(1) -> DomTarget(2)
            topology.NodeCount.Should().Be(3);
            topology.NodeTypes[1].Should().Be(GraphNodeTypeConstants.Property);

            // 0 subscriptions (OneTime doesn't live-bind)
            topology.Subscriptions.Should().HaveCount(0);
        }

        [TestMethod]
        public void ComputedExpression_CreatesSeparateComputedNode()
        {
            // IR: @(Model.Price * Model.Quantity) with deps [Price, Quantity]
            var template = MakeTemplate(
                new ExpressionBindingNode
                {
                    Target = ExpressionTarget.TextContent,
                    ElementId = "e0",
                    Classification = new BindingClassification
                    {
                        CSharpExpression = "Model.Price * Model.Quantity",
                        Mode = BindingMode.OneWay,
                        SourceKind = BindingSourceKind.DataContext,
                        Dependencies = new List<ObservableDependency>
                        {
                            new ObservableDependency(BindingSourceKind.DataContext, "Price", "Price"),
                            new ObservableDependency(BindingSourceKind.DataContext, "Quantity", "Quantity")
                        }
                    }
                });

            var topology = GraphTopologyBuilder.Build(template);

            // Source(0) -> Property_Price(1)    -> Computed(3) -> DomTarget(4)
            //           -> Property_Quantity(2) -> Computed(3)
            topology.NodeCount.Should().Be(5);
            topology.NodeTypes[0].Should().Be(GraphNodeTypeConstants.Source);
            topology.NodeTypes[1].Should().Be(GraphNodeTypeConstants.Property);
            topology.NodeTypes[2].Should().Be(GraphNodeTypeConstants.Property);
            topology.NodeTypes[3].Should().Be(GraphNodeTypeConstants.Computed);
            topology.NodeTypes[4].Should().Be(GraphNodeTypeConstants.DomTarget);

            // Both property nodes feed into Computed
            topology.Consumers[1].Should().Contain(3);
            topology.Consumers[2].Should().Contain(3);

            // Computed feeds into DomTarget
            topology.Consumers[3].Should().Contain(4);

            // Computed node has the full expression
            topology.GetterExpressions[3].Should().Be("Model.Price * Model.Quantity");

            // 2 subscriptions for Price and Quantity
            topology.Subscriptions.Should().HaveCount(2);
        }

        [TestMethod]
        public void ComputedExpression_WithChainedDependency_SubscribesComputedNodeToTheChain()
        {
            // PR #105 review F-001 shape: @(Model.Child.Flag || Model.Other). The multi-dependency
            // branch used to subscribe only the root hop ("Child") on its Property node, so a
            // change to Child.Flag never re-evaluated the expression; only replacing Child did.
            var template = MakeTemplate(
                new ExpressionBindingNode
                {
                    Target = ExpressionTarget.CssClass,
                    ElementId = "e0",
                    Classification = new BindingClassification
                    {
                        CSharpExpression = "Model.Child.Flag || Model.Other ? \"on\" : \"off\"",
                        Mode = BindingMode.OneWay,
                        SourceKind = BindingSourceKind.DataContext,
                        Dependencies = new List<ObservableDependency>
                        {
                            new ObservableDependency(BindingSourceKind.DataContext, "Child", "Child.Flag"),
                            new ObservableDependency(BindingSourceKind.DataContext, "Other", "Other")
                        }
                    }
                });

            var topology = GraphTopologyBuilder.Build(template);

            // Source(0) -> Property_Child(1) -> Computed(3) -> DomTarget(4)
            //           -> Property_Other(2) -> Computed(3)
            topology.NodeTypes[3].Should().Be(GraphNodeTypeConstants.Computed);
            topology.Subscriptions.Should().HaveCount(3);
            topology.Subscriptions.Should().ContainSingle(s => s.NodeIdx == 1 && s.PropertyName == "Child" && s.PathSegments == null,
                "the root hop still dirties its Property node when Child is replaced");
            topology.Subscriptions.Should().ContainSingle(s => s.NodeIdx == 2 && s.PropertyName == "Other" && s.PathSegments == null);
            var chained = topology.Subscriptions.Single(s => s.NodeIdx == 3);
            chained.PropertyName.Should().Be("Child");
            chained.PathSegments.Should().Equal("Child", "Flag");
        }

        [TestMethod]
        public void InvocationExpression_CreatesComputedNodeNotBarePropertyRead()
        {
            // #104: an instance method call whose only detected dependency is its argument
            // (e.g. @Model.Decorate(Model.Name) depends on Name) has no operators, so the
            // complexity check used to miss it and route the DOM target straight to the
            // argument's Property node — dropping the call and rendering the receiver value.
            // The parentheses must mark it complex so the getter evaluates the whole call.
            var template = MakeTemplate(
                MakeBinding("Model.Decorate(Model.Name)", BindingMode.OneWay,
                    ExpressionTarget.TextContent, "e0", "Name"));

            var topology = GraphTopologyBuilder.Build(template);

            // The node feeding the DOM target must be a Computed node carrying the full call,
            // not a Property node that only reads Model.Name.
            int valueNode = ValueNodeOf(topology, 0);
            topology.NodeTypes[valueNode].Should().Be(GraphNodeTypeConstants.Computed);
            topology.GetterExpressions[valueNode].Should().Be("Model.Decorate(Model.Name)");

            // The argument's Property node still exists so the invocation re-evaluates on change.
            topology.Subscriptions.Should().ContainSingle(s => s.PropertyName == "Name");
        }

        [TestMethod]
        public void EventBinding_CreatesEventTopology()
        {
            var template = MakeTemplate(MakeEvent("click", "Model.OnSubmit"));

            var topology = GraphTopologyBuilder.Build(template);

            // Source(0) -> EventBinding(1)
            topology.NodeCount.Should().Be(2);
            topology.NodeTypes[1].Should().Be(GraphNodeTypeConstants.EventBinding);

            topology.Events.Should().HaveCount(1);
            topology.Events[0].EventName.Should().Be("click");
            topology.Events[0].HandlerExpression.Should().Be("Model.OnSubmit");
        }

        [TestMethod]
        public void GateNode_ForConditionalBlock()
        {
            var template = MakeTemplate(
                MakeConditional("Model.IsVisible", "IsVisible",
                    new List<IRNode>
                    {
                        MakeBinding("Model.Name", BindingMode.OneWay, ExpressionTarget.TextContent, "e0", "Name")
                    }));

            var topology = GraphTopologyBuilder.Build(template);

            // Source(0) -> Property_IsVisible(1) -> Gate(2) -> Property_Name(3) -> DomTarget(4)
            topology.NodeTypes[0].Should().Be(GraphNodeTypeConstants.Source);
            topology.NodeTypes[1].Should().Be(GraphNodeTypeConstants.Property);
            topology.NodeTypes[2].Should().Be(GraphNodeTypeConstants.Gate);

            // Top-level gate is ungated (-1) — it always evaluates.
            // Only nested gates have their parent's gateIndex set.
            topology.GateIndices[2].Should().Be(-1);

            // Child nodes have gateIndices pointing to the Gate
            topology.GateIndices[3].Should().Be(2);
            topology.GateIndices[4].Should().Be(2);

            // Gate topology entry
            topology.Gates.Should().HaveCount(1);
            topology.Gates[0].NodeIdx.Should().Be(2);

            // Default value for gate is false
            topology.DefaultValues[2].Should().Be(false);
        }

        [TestMethod]
        public void DefaultValues_MatchTargetType()
        {
            var template = MakeTemplate(
                MakeBinding("Model.Name", BindingMode.OneWay, ExpressionTarget.TextContent, "e0", "Name"));

            var topology = GraphTopologyBuilder.Build(template);

            // Source default is null, Property default is null, DomTarget default is ""
            topology.DefaultValues[0].Should().BeNull();   // Source
            topology.DefaultValues[1].Should().BeNull();   // Property
            topology.DefaultValues[2].Should().Be("");     // DomTarget (TextContent)
        }

        [TestMethod]
        public void SourceNode_AlwaysAtIndexZero()
        {
            var template = MakeTemplate();

            var topology = GraphTopologyBuilder.Build(template);

            topology.NodeCount.Should().BeGreaterOrEqualTo(1);
            topology.NodeTypes[0].Should().Be(GraphNodeTypeConstants.Source);
            topology.RootSourceSlot.Should().Be(0);
        }

        // ------------------------------------------------------------------
        // SubControlNode handling
        // ------------------------------------------------------------------

        [TestMethod]
        public void SubControlNode_HasRuntimeMarkerAndPartId()
        {
            var child = new SubControlNode
                {
                    TypeName = "ListView",
                    ResolvedTypeName = "Sunlight.Framework.UI.ListView",
                    ElementId = "myList"
                };
            var template = MakeTemplate(
                child,
                MakeBinding("Model.Name", BindingMode.OneWay, ExpressionTarget.TextContent, "e0", "Name"));

            var topology = GraphTopologyBuilder.Build(template);

            // SubControlNode should NOT add nodes — only the binding does
            // Source(0) -> Property(1) -> DomTarget(2)
            topology.NodeCount.Should().Be(3);
            topology.NodeTypes[0].Should().Be(GraphNodeTypeConstants.Source);
            topology.NodeTypes[1].Should().Be(GraphNodeTypeConstants.Property);
            topology.NodeTypes[2].Should().Be(GraphNodeTypeConstants.DomTarget);
            child.RuntimeMarkerIdx.Should().Be(topology.SubControls[0].ElemIdx);
            topology.SubControls[0].ElementId.Should().Be("myList");
        }

        [TestMethod]
        public void SubControlNode_LiteralAndEvents_ProduceBindingAndHostEvent()
        {
            var child = new SubControlNode
            {
                TypeName = "RazorProbeControl",
                PropertyBindings = new List<SubControlPropertyBinding>
                {
                    new SubControlPropertyBinding
                    {
                        PropertyName = "Text",
                        IsLiteral = true,
                        Classification = new BindingClassification
                        {
                            CSharpExpression = "hello",
                            Mode = BindingMode.OneTime
                        }
                    },
                    new SubControlPropertyBinding
                    {
                        PropertyName = "Click",
                        IsDelegate = true,
                        Classification = new BindingClassification
                        {
                            CSharpExpression = "Model.Save",
                            Mode = BindingMode.OneTime
                        }
                    }
                },
                EventBindings = new List<EventNode>
                {
                    MakeEvent("click", "Model.Save")
                }
            };

            var topology = GraphTopologyBuilder.Build(MakeTemplate(child));

            topology.SubControls[0].PropertyBindings.Should().HaveCount(2);
            topology.GetterExpressions[topology.SubControls[0].PropertyBindings[0].NodeIdx]
                .Should().Be("\"hello\"");
            topology.NodeTypes[topology.SubControls[0].PropertyBindings[1].NodeIdx]
                .Should().Be(GraphNodeTypeConstants.EventBinding);
            topology.Events.Should().ContainSingle(e => e.ElemIdx == child.RuntimeMarkerIdx
                && e.EventName == "click");
        }

        [TestMethod]
        public void SubControlNode_TwoWayBinding_KeepsSourcePropertyAndSubscription()
        {
            var child = new SubControlNode
            {
                TypeName = "InputControl",
                PropertyBindings = new List<SubControlPropertyBinding>
                {
                    new SubControlPropertyBinding
                    {
                        PropertyName = "Value",
                        Classification = new BindingClassification
                        {
                            CSharpExpression = "Model.Draft",
                            Mode = BindingMode.TwoWay,
                            Dependencies = new List<ObservableDependency>
                            {
                                new ObservableDependency(BindingSourceKind.DataContext,
                                    "Draft", "Draft")
                            }
                        }
                    }
                }
            };

            var topology = GraphTopologyBuilder.Build(MakeTemplate(child));

            topology.SubControls[0].PropertyBindings.Should().ContainSingle()
                .Which.TwoWaySourceProperty.Should().Be("Draft");
            topology.Subscriptions.Should().ContainSingle(s => s.PropertyName == "Draft");
        }

        [TestMethod]
        public void SubControlNode_WithBindings_ProcessesBothBindingsAndSubControls()
        {
            // LIMIT-006: SubControlNode property bindings are now processed.
            // The sub-control's "SearchQuery" creates a Property node,
            // and the sibling expression binding "Title" also creates nodes.
            var template = MakeTemplate(
                new SubControlNode
                {
                    TypeName = "SearchBox",
                    ResolvedTypeName = "App.SearchBox",
                    ElementId = "search",
                    PropertyBindings = new List<SubControlPropertyBinding>
                    {
                        new SubControlPropertyBinding
                        {
                            PropertyName = "Query",
                            Classification = new BindingClassification
                            {
                                CSharpExpression = "Model.SearchQuery",
                                Mode = BindingMode.OneWay,
                                SourceKind = BindingSourceKind.DataContext
                            }
                        }
                    }
                },
                MakeBinding("Model.Title", BindingMode.OneWay, ExpressionTarget.TextContent, "e1", "Title"));

            var topology = GraphTopologyBuilder.Build(template);

            // Sub-control binding creates a Property node + the expression binding creates Property + DomTarget
            // Node 0 = Source, Node 1 = Property("Model.SearchQuery"), Node 2 = Property("Title"), Node 3 = DomTarget
            topology.NodeCount.Should().Be(4);
            topology.Subscriptions.Should().HaveCount(1);
            topology.Subscriptions[0].PropertyName.Should().Be("Title");

            // LIMIT-006: Sub-control is tracked
            topology.SubControls.Should().HaveCount(1);
            topology.SubControls[0].ControlTypeName.Should().Be("SearchBox");
            topology.SubControls[0].PropertyBindings.Should().HaveCount(1);
            topology.SubControls[0].PropertyBindings[0].TargetPropertyName.Should().Be("Query");
        }

        [TestMethod]
        public void SubControlNode_WithReactiveDep_CreatesSubscription()
        {
            // Sub-control with a reactive dependency — should create subscription
            var template = MakeTemplate(
                new SubControlNode
                {
                    TypeName = "SearchBox",
                    ResolvedTypeName = "App.SearchBox",
                    ElementId = "search",
                    PropertyBindings = new List<SubControlPropertyBinding>
                    {
                        new SubControlPropertyBinding
                        {
                            PropertyName = "Query",
                            Classification = new BindingClassification
                            {
                                CSharpExpression = "Model.SearchQuery",
                                Mode = BindingMode.OneWay,
                                SourceKind = BindingSourceKind.DataContext,
                                Dependencies = new List<ObservableDependency>
                                {
                                    new ObservableDependency(BindingSourceKind.DataContext, "SearchQuery", "SearchQuery")
                                }
                            }
                        }
                    }
                });

            var topology = GraphTopologyBuilder.Build(template);

            // Should have subscription for "SearchQuery"
            topology.Subscriptions.Should().HaveCount(1);
            topology.Subscriptions[0].PropertyName.Should().Be("SearchQuery");
            topology.Subscriptions[0].PathSegments.Should().BeNull("a one-hop value keeps its plain subscription");

            // Sub-control tracked with property binding
            topology.SubControls.Should().HaveCount(1);
            topology.SubControls[0].PropertyBindings[0].NodeIdx.Should().BeGreaterThan(0);
            topology.NodeTypes[topology.SubControls[0].PropertyBindings[0].NodeIdx]
                .Should().Be(GraphNodeTypeConstants.Property, "a one-hop value reads its Property node directly");
        }

        [TestMethod]
        public void SubControlNode_MultiDependencyChainedValue_ListensOnEveryHop()
        {
            // Issue #184, compound value: @(Model.A.B ?? Model.C) must re-evaluate when B changes.
            var template = MakeTemplate(
                new SubControlNode
                {
                    TypeName = "Kid",
                    ResolvedTypeName = "App.Kid",
                    ElementId = "kid",
                    PropertyBindings = new List<SubControlPropertyBinding>
                    {
                        new SubControlPropertyBinding
                        {
                            PropertyName = "DataContext",
                            Classification = new BindingClassification
                            {
                                CSharpExpression = "Model.A.B ?? Model.C",
                                Mode = BindingMode.OneWay,
                                SourceKind = BindingSourceKind.DataContext,
                                Dependencies = new List<ObservableDependency>
                                {
                                    new ObservableDependency(BindingSourceKind.DataContext, "A", "A.B"),
                                    new ObservableDependency(BindingSourceKind.DataContext, "C", "C")
                                }
                            }
                        }
                    }
                });

            var topology = GraphTopologyBuilder.Build(template);

            int valueIdx = topology.SubControls.Single().PropertyBindings.Single().NodeIdx;
            topology.NodeTypes[valueIdx].Should().Be(GraphNodeTypeConstants.Computed);
            var chained = topology.Subscriptions.Should().ContainSingle(s => s.PathSegments != null).Subject;
            chained.NodeIdx.Should().Be(valueIdx);
            chained.PathSegments.Should().Equal("A", "B");
        }

        [TestMethod]
        public void SubControlNode_ChainedDataContext_ReadsTheFullPathAndListensOnEveryHop()
        {
            // Issue #184: DataContext="@Model.A.B" used the root Property node (Model.A) as the
            // kid's value, so the kid was bound to A instead of A.B and rendered empty.
            var template = MakeTemplate(
                new SubControlNode
                {
                    TypeName = "Kid",
                    ResolvedTypeName = "App.Kid",
                    ElementId = "kid",
                    PropertyBindings = new List<SubControlPropertyBinding>
                    {
                        new SubControlPropertyBinding
                        {
                            PropertyName = "DataContext",
                            Classification = new BindingClassification
                            {
                                CSharpExpression = "Model.A.B",
                                Mode = BindingMode.OneWay,
                                SourceKind = BindingSourceKind.DataContext,
                                Dependencies = new List<ObservableDependency>
                                {
                                    new ObservableDependency(BindingSourceKind.DataContext, "A", "A.B")
                                }
                            }
                        }
                    }
                });

            var topology = GraphTopologyBuilder.Build(template);

            int valueIdx = topology.SubControls.Single().PropertyBindings.Single().NodeIdx;
            topology.NodeTypes[valueIdx].Should().Be(GraphNodeTypeConstants.Computed);
            topology.GetterExpressions[valueIdx].Should().Be("Model.A.B");
            var subscription = topology.Subscriptions.Should().ContainSingle().Subject;
            subscription.NodeIdx.Should().Be(valueIdx);
            subscription.PathSegments.Should().Equal("A", "B");
        }

        [TestMethod]
        public void SubControlNode_NoBindings_TrackedButNoNodes()
        {
            // Sub-control with no property bindings — still tracked but no extra nodes
            var template = MakeTemplate(
                new SubControlNode
                {
                    TypeName = "StatusBar",
                    ResolvedTypeName = "App.StatusBar",
                    ElementId = "status"
                });

            var topology = GraphTopologyBuilder.Build(template);

            // Only Source node
            topology.NodeCount.Should().Be(1);
            topology.SubControls.Should().HaveCount(1);
            topology.SubControls[0].ControlTypeName.Should().Be("StatusBar");
            topology.SubControls[0].PropertyBindings.Should().BeEmpty();
        }

        // ------------------------------------------------------------------
        // Static-only template
        // ------------------------------------------------------------------

        [TestMethod]
        public void StaticHtmlOnly_ProducesMinimalTopology()
        {
            // Template with only static HTML (no bindings, no events)
            var template = MakeTemplate(new HtmlNode { HtmlContent = "<div>Hello World</div>" });

            var topology = GraphTopologyBuilder.Build(template);

            // Only Source node exists (index 0)
            topology.NodeCount.Should().Be(1);
            topology.NodeTypes[0].Should().Be(GraphNodeTypeConstants.Source);
            topology.Subscriptions.Should().HaveCount(0);
            topology.DomTargets.Should().HaveCount(0);
            topology.Events.Should().HaveCount(0);
            topology.Gates.Should().HaveCount(0);
        }

        // ------------------------------------------------------------------
        // Nested conditional gates
        // ------------------------------------------------------------------

        [TestMethod]
        public void NestedConditionals_CreateChainedGates()
        {
            // @if(Model.IsVisible) { @if(Model.ShowDetails) { @Model.Name } }
            var template = MakeTemplate(
                MakeConditional("Model.IsVisible", "IsVisible",
                    new List<IRNode>
                    {
                        MakeConditional("Model.ShowDetails", "ShowDetails",
                            new List<IRNode>
                            {
                                MakeBinding("Model.Name", BindingMode.OneWay, ExpressionTarget.TextContent, "e0", "Name")
                            })
                    }));

            var topology = GraphTopologyBuilder.Build(template);

            // Should have 2 gates
            topology.Gates.Should().HaveCount(2);

            // Find gate node indices
            var gateIndices = topology.NodeTypes
                .Select((t, i) => new { Type = t, Index = i })
                .Where(x => x.Type == GraphNodeTypeConstants.Gate)
                .Select(x => x.Index)
                .ToList();

            gateIndices.Should().HaveCount(2);

            int outerGate = gateIndices[0];
            int innerGate = gateIndices[1];

            // Outer gate is ungated (top-level, -1)
            topology.GateIndices[outerGate].Should().Be(-1);

            // Inner gate is gated by the outer gate
            topology.GateIndices[innerGate].Should().Be(outerGate);
        }

        // ------------------------------------------------------------------
        // Loop (CollectionManager) topology
        // ------------------------------------------------------------------

        [TestMethod]
        public void LoopNode_CreatesCollectionManagerTopology()
        {
            // @foreach(var item in Model.Items) { @item.Name }
            var template = MakeTemplate(
                MakeLoop("Model.Items", "item",
                    new List<IRNode>
                    {
                        MakeBinding("item.Name", BindingMode.OneWay, ExpressionTarget.TextContent, "e0", "Name")
                    }));

            var topology = GraphTopologyBuilder.Build(template);

            // Should contain a CollectionManager node
            var collManagerIndices = topology.NodeTypes
                .Select((t, i) => new { Type = t, Index = i })
                .Where(x => x.Type == GraphNodeTypeConstants.CollectionManager)
                .Select(x => x.Index)
                .ToList();

            collManagerIndices.Should().HaveCount(1);

            // CollectionManager should be connected from Source
            int cmIdx = collManagerIndices[0];
            topology.Consumers[0].Should().Contain(cmIdx);
        }

        // ------------------------------------------------------------------
        // Attribute binding targets
        // ------------------------------------------------------------------

        [TestMethod]
        public void AttributeBinding_ProducesCorrectDomTarget()
        {
            var template = MakeTemplate(
                MakeBinding("Model.Title", BindingMode.OneWay, ExpressionTarget.Attribute, "e0", "Title"));

            var topology = GraphTopologyBuilder.Build(template);

            // Source(0) -> Property(1) -> DomTarget(2)
            topology.DomTargets.Should().HaveCount(1);
            topology.DomTargets[0].Target.Should().Be(ExpressionTarget.Attribute);
        }

        [TestMethod]
        public void CssClassBinding_ProducesCorrectDomTarget()
        {
            var template = MakeTemplate(
                MakeBinding("Model.CssClass", BindingMode.OneWay, ExpressionTarget.CssClass, "e0", "CssClass"));

            var topology = GraphTopologyBuilder.Build(template);

            topology.DomTargets.Should().HaveCount(1);
            topology.DomTargets[0].Target.Should().Be(ExpressionTarget.CssClass);
        }

        [TestMethod]
        public void StyleBinding_ProducesCorrectDomTarget()
        {
            var template = MakeTemplate(
                MakeBinding("Model.DisplayStyle", BindingMode.OneWay, ExpressionTarget.Style, "e0", "DisplayStyle"));

            var topology = GraphTopologyBuilder.Build(template);

            topology.DomTargets.Should().HaveCount(1);
            topology.DomTargets[0].Target.Should().Be(ExpressionTarget.Style);
        }

        // ------------------------------------------------------------------
        // Mixed template (binding + event + conditional)
        // ------------------------------------------------------------------

        [TestMethod]
        public void MixedTemplate_BindingEventConditional_AllProcessed()
        {
            var template = MakeTemplate(
                MakeBinding("Model.Name", BindingMode.OneWay, ExpressionTarget.TextContent, "e0", "Name"),
                MakeEvent("click", "Model.OnClick"),
                MakeConditional("Model.IsActive", "IsActive",
                    new List<IRNode> { new HtmlNode { HtmlContent = "<span>Active</span>" } }));

            var topology = GraphTopologyBuilder.Build(template);

            // Should have all three: DomTarget, EventBinding, Gate
            topology.DomTargets.Should().HaveCount(1);
            topology.Events.Should().HaveCount(1);
            topology.Gates.Should().HaveCount(1);

            // Subscriptions: "Name" and "IsActive"
            topology.Subscriptions.Should().HaveCount(2);
            topology.Subscriptions.Select(s => s.PropertyName)
                .Should().BeEquivalentTo(new[] { "Name", "IsActive" });
        }

        [TestMethod]
        public void NegatedGateCondition_EvaluatesTheWholeCondition()
        {
            // Arrange — template with @if (!Model.IsEnabled)
            var template = MakeTemplate(
                MakeConditional("!Model.IsEnabled", "IsEnabled",
                    new List<IRNode>
                    {
                        MakeBinding("Model.Label", BindingMode.OneWay,
                            ExpressionTarget.TextContent, "e0", "Label")
                    }));

            var topology = GraphTopologyBuilder.Build(template);

            // Assert — the gate reads a Computed node for the whole condition, fed by IsEnabled
            var input = GateInput(topology);
            topology.NodeTypes[input].Should().Be(GraphNodeTypeConstants.Computed);
            topology.GetterExpressions[input].Should().Be("!Model.IsEnabled");
            topology.Subscriptions.Select(s => s.PropertyName).Should().Contain("IsEnabled");
        }

        // #283: a chained @if follows the leaf, not just the root hop.
        [TestMethod]
        public void ChainedGateCondition_EvaluatesTheWholeChainAndListensOnEveryHop()
        {
            var cond = MakeConditional("Model.Holder.State.Label != null", "Holder", new List<IRNode>());
            cond.Condition.Dependencies[0] = new ObservableDependency(
                BindingSourceKind.DataContext, "Holder", "Holder.State.Label");

            var topology = GraphTopologyBuilder.Build(MakeTemplate(cond));

            var input = GateInput(topology);
            topology.NodeTypes[input].Should().Be(GraphNodeTypeConstants.Computed);
            topology.GetterExpressions[input].Should().Be("Model.Holder.State.Label != null");
            topology.Subscriptions.Should().Contain(s => s.NodeIdx == input
                && s.PathSegments != null && s.PathSegments.SequenceEqual(new[] { "Holder", "State", "Label" }));
        }

        // #283: a compound @if follows every operand.
        [TestMethod]
        public void CompoundGateCondition_EvaluatesTheWholeConditionAndListensOnEachOperand()
        {
            var cond = MakeConditional("Model.Show && Model.Inner", "Show", new List<IRNode>());
            cond.Condition.Dependencies.Add(new ObservableDependency(BindingSourceKind.DataContext, "Inner", "Inner"));

            var topology = GraphTopologyBuilder.Build(MakeTemplate(cond));

            var input = GateInput(topology);
            topology.NodeTypes[input].Should().Be(GraphNodeTypeConstants.Computed);
            topology.GetterExpressions[input].Should().Be("Model.Show && Model.Inner");
            topology.Subscriptions.Select(s => s.PropertyName).Should().Contain(new[] { "Show", "Inner" });
        }

        // #283: an @if on a Control chain follows the leaf.
        [TestMethod]
        public void ControlChainGateCondition_ListensOnEveryHop()
        {
            var cond = MakeConditional("Control.State.Label != null", "State", new List<IRNode>());
            cond.Condition.Dependencies.Clear();

            var topology = GraphTopologyBuilder.Build(MakeTemplate(cond));

            var input = GateInput(topology);
            topology.GetterExpressions[input].Should().Be("Control.State.Label != null");
            topology.Subscriptions.Should().Contain(s => s.NodeIdx == input && s.SourceSlot == 1
                && s.PathSegments != null && s.PathSegments.SequenceEqual(new[] { "State", "Label" }));
        }

        /// <summary>The node, other than the source, that feeds the template's only gate.</summary>
        private static int GateInput(GraphTopology topology)
        {
            var gate = topology.Gates.Should().ContainSingle().Subject;
            return topology.ParentIndices[gate.NodeIdx].Where(i => i != 0).Should().ContainSingle().Subject;
        }

        [TestMethod]
        public void ValueAttributeBinding_ProducesDomTargetWithValueAttributeName()
        {
            // Arrange — template with <input value="@Model.Name" />
            var binding = MakeBinding("Model.Name", BindingMode.OneWay,
                ExpressionTarget.Attribute, "e0", "Name");
            binding.AttributeName = "value";
            var template = MakeTemplate(binding);

            var topology = GraphTopologyBuilder.Build(template);

            // Assert — DomTarget should have AttributeName = "value" and Target = Attribute
            topology.DomTargets.Should().HaveCount(1);
            var domTarget = topology.DomTargets[0];
            domTarget.AttributeName.Should().Be("value");
            domTarget.Target.Should().Be(ExpressionTarget.Attribute);
        }

        // ------------------------------------------------------------------
        // Issue #102: reads the Roslyn analysis misses still subscribe
        // ------------------------------------------------------------------

        private static int ValueNodeOf(GraphTopology topology, int domTargetIndex)
            => topology.ParentIndices[topology.DomTargets[domTargetIndex].NodeIdx].Single();

        [TestMethod]
        public void CompoundExpression_SubscribesEveryControlPropertyRead()
        {
            // The analysis reports no Control.* dependency for these (control stub is not
            // observable); before the fix only expressions *starting* with Control. subscribed.
            var concat = MakeBinding("\"c-\" + Control.Label", BindingMode.OneTime,
                ExpressionTarget.CssClass, "e0", "Label");
            var mixed = MakeBinding("Control.Armed && Model.Flag ? \"on\" : \"off\"", BindingMode.OneWay,
                ExpressionTarget.CssClass, "e1", "Flag");

            var topology = GraphTopologyBuilder.Build(MakeTemplate(concat, mixed));

            topology.Subscriptions.Should().ContainSingle(s =>
                s.PropertyName == "Label" && s.SourceSlot == 1 && s.NodeIdx == ValueNodeOf(topology, 0));
            topology.Subscriptions.Should().ContainSingle(s =>
                s.PropertyName == "Armed" && s.SourceSlot == 1 && s.NodeIdx == ValueNodeOf(topology, 1));
            topology.Subscriptions.Should().ContainSingle(s => s.PropertyName == "Flag" && s.SourceSlot == 0);
        }

        [TestMethod]
        public void CompoundExpressionInsideForeach_SubscribesParentModelRead()
        {
            // Inside @foreach the analysis only scans the item prefix, so Model.Flag has no dependency.
            var binding = MakeBinding("Model.Flag && row.IsEditable ? \"on\" : \"off\"", BindingMode.OneTime,
                ExpressionTarget.CssClass, "e0", "Flag");

            var itemTopology = GraphTopologyBuilder.Build(MakeTemplate(
                MakeLoop("Model.Rows", "row", new List<IRNode> { binding })))
                .Collections.Single().ItemTopology;

            itemTopology.Subscriptions.Should().ContainSingle(s =>
                s.PropertyName == "Flag" && s.SourceSlot == 0 && s.NodeIdx == ValueNodeOf(itemTopology, 0));
        }

        [TestMethod]
        public void CompoundExpressionInsideForeach_SubscribesSamePropertyFromBothSources()
        {
            // F-001: the same property read from two different sources into one value node must
            // keep both subscriptions. Deduplicating by node+property alone collapsed Control.Count
            // (slot 1) and parent Model.Count (slot 0) into one, dropping the Model subscription so
            // the row went stale when the parent Count changed. OneTime => neither read is a
            // reported dependency, matching the analysis-missed path that feeds both slots.
            var binding = MakeBinding("Model.IsActive ? Control.Count : Model.Count", BindingMode.OneTime,
                ExpressionTarget.CssClass, "e0", "Count");

            var itemTopology = GraphTopologyBuilder.Build(MakeTemplate(
                MakeLoop("Model.Rows", "row", new List<IRNode> { binding })))
                .Collections.Single().ItemTopology;

            int valueNode = ValueNodeOf(itemTopology, 0);
            itemTopology.Subscriptions.Should().ContainSingle(s =>
                s.PropertyName == "Count" && s.SourceSlot == 1 && s.NodeIdx == valueNode);
            itemTopology.Subscriptions.Should().ContainSingle(s =>
                s.PropertyName == "Count" && s.SourceSlot == 0 && s.NodeIdx == valueNode);
        }

        // ------------------------------------------------------------------
        // Issues #279 / #280: an undetected chained read listens on every hop
        // ------------------------------------------------------------------

        [TestMethod]
        public void ControlChain_SubscribesEveryHop()
        {
            // #280: the analysis never sees Control.* (no control stub), so the topology fallback
            // subscribed only "State"; a Label change on the observable State never rendered.
            var binding = MakeBinding("Control.State.Label", BindingMode.OneTime,
                ExpressionTarget.TextContent, "e0", "State");

            var topology = GraphTopologyBuilder.Build(MakeTemplate(binding));

            var subscription = topology.Subscriptions.Should().ContainSingle(s => s.SourceSlot == 1).Subject;
            subscription.PropertyName.Should().Be("State");
            subscription.PathSegments.Should().Equal("State", "Label");
            subscription.NodeIdx.Should().Be(ValueNodeOf(topology, 0));
        }

        [TestMethod]
        public void ModelChainOnPlainModel_SubscribesEveryHop()
        {
            // #279: a plain model gives no dependency for Model.Holder.State.Label, and the fallback
            // never looked at top-level Model.* reads, so nothing listened at all.
            var binding = MakeBinding("Model.Holder.State.Label", BindingMode.OneTime,
                ExpressionTarget.TextContent, "e0", "Holder");

            var topology = GraphTopologyBuilder.Build(MakeTemplate(binding));

            var subscription = topology.Subscriptions.Should().ContainSingle().Subject;
            subscription.SourceSlot.Should().Be(0);
            subscription.PathSegments.Should().Equal("Holder", "State", "Label");
            subscription.NodeIdx.Should().Be(ValueNodeOf(topology, 0));
        }

        [TestMethod]
        public void LoopVariableChainOnPlainItem_SubscribesEveryHop()
        {
            // #279 inside @foreach: r.Holder.State.Label on a plain item had no subscription.
            var binding = MakeBinding("r.Holder.State.Label", BindingMode.OneTime,
                ExpressionTarget.TextContent, "e0", "Holder");

            var itemTopology = GraphTopologyBuilder.Build(MakeTemplate(
                MakeLoop("Model.Rows", "r", new List<IRNode> { binding })))
                .Collections.Single().ItemTopology;

            var subscription = itemTopology.Subscriptions.Should().ContainSingle().Subject;
            subscription.SourceSlot.Should().Be(2);
            subscription.PathSegments.Should().Equal("Holder", "State", "Label");
        }

        [TestMethod]
        public void UndetectedChainSharingADependencysRoot_StillSubscribes()
        {
            // The dependency covers Model.A.X only. Matching it by first property ("A") dropped the
            // distinct chain Model.A.Y.Z, so a Z change never rendered.
            var binding = MakeBinding("Model.A.X + Model.A.Y.Z", BindingMode.OneWay,
                ExpressionTarget.TextContent, "e0", "A");
            binding.Classification.Dependencies[0] =
                new ObservableDependency(BindingSourceKind.DataContext, "A", "A.X");

            var topology = GraphTopologyBuilder.Build(MakeTemplate(binding));

            topology.Subscriptions.Should().ContainSingle(s => s.SourceSlot == 0
                && s.PathSegments != null && string.Join(".", s.PathSegments) == "A.Y.Z");
            topology.Subscriptions.Should().ContainSingle(s => s.SourceSlot == 0
                && s.PathSegments != null && string.Join(".", s.PathSegments) == "A.X",
                "the detected chain is not subscribed twice");
        }

        [TestMethod]
        public void SameChainFromTwoSources_SubscribesBoth()
        {
            // A Model dependency on A.B.C does not cover Control.A.B.C: the slot is part of the key.
            var binding = MakeBinding("Model.A.B.C + Control.A.B.C", BindingMode.OneWay,
                ExpressionTarget.TextContent, "e0", "A");
            binding.Classification.Dependencies[0] =
                new ObservableDependency(BindingSourceKind.DataContext, "A", "A.B.C");

            var topology = GraphTopologyBuilder.Build(MakeTemplate(binding));

            topology.Subscriptions.Should().ContainSingle(s => s.SourceSlot == 0
                && s.PathSegments != null && string.Join(".", s.PathSegments) == "A.B.C");
            topology.Subscriptions.Should().ContainSingle(s => s.SourceSlot == 1
                && s.PathSegments != null && string.Join(".", s.PathSegments) == "A.B.C");
        }

        [TestMethod]
        public void ParentModelChainInsideForeach_SubscribesEveryHop()
        {
            // Inside @foreach a parent Model.A.B read used to subscribe "A" only; it now chains.
            var binding = MakeBinding("Model.Holder.State.Label", BindingMode.OneTime,
                ExpressionTarget.TextContent, "e0", "Holder");

            var itemTopology = GraphTopologyBuilder.Build(MakeTemplate(
                MakeLoop("Model.Rows", "r", new List<IRNode> { binding })))
                .Collections.Single().ItemTopology;

            var subscription = itemTopology.Subscriptions.Should().ContainSingle().Subject;
            subscription.SourceSlot.Should().Be(0);
            subscription.PathSegments.Should().Equal("Holder", "State", "Label");
        }

        [TestMethod]
        public void ControlChainInsideForeach_ListensOnEveryHop()
        {
            // #283: a row has the control as its template parent, so Control.A.B in an item graph
            // chains like it does outside a loop.
            var binding = MakeBinding("Control.State.Label", BindingMode.OneTime,
                ExpressionTarget.TextContent, "e0", "State");

            var itemTopology = GraphTopologyBuilder.Build(MakeTemplate(
                MakeLoop("Model.Rows", "r", new List<IRNode> { binding })))
                .Collections.Single().ItemTopology;

            var subscription = itemTopology.Subscriptions.Should().ContainSingle().Subject;
            subscription.SourceSlot.Should().Be(1);
            subscription.PathSegments.Should().Equal("State", "Label");
        }

        // #283: when the analysis cannot type the loop item, r.X has no dependency of its own,
        // so a one-hop row read subscribes on the row. A typed row keeps its shape.
        [DataTestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void OneHopRowRead_IsSubscribedOnlyWhenTheItemIsUntyped(bool itemTypeUnknown)
        {
            var binding = MakeBinding("r.Label", BindingMode.OneTime,
                ExpressionTarget.TextContent, "e0", "Label");
            binding.Classification.Dependencies.Clear();
            var loop = MakeLoop("Control.Items", "r", new List<IRNode> { binding });
            loop.ItemTypeUnknown = itemTypeUnknown;

            var itemTopology = GraphTopologyBuilder.Build(MakeTemplate(loop))
                .Collections.Single().ItemTopology;

            if (!itemTypeUnknown)
            {
                itemTopology.Subscriptions.Should().BeEmpty();
                return;
            }

            var subscription = itemTopology.Subscriptions.Should().ContainSingle().Subject;
            subscription.SourceSlot.Should().Be(2);
            subscription.PropertyName.Should().Be("Label");
            subscription.PathSegments.Should().BeNull();
        }

        [TestMethod]
        public void OneHopModelReadOnPlainModel_StaysUnsubscribed()
        {
            // A one-hop read on a plain model has nothing to listen to; its shape must not change.
            var binding = MakeBinding("Model.Name", BindingMode.OneTime,
                ExpressionTarget.TextContent, "e0", "Name");

            var topology = GraphTopologyBuilder.Build(MakeTemplate(binding));

            topology.Subscriptions.Should().BeEmpty();
        }

        [DataTestMethod]
        [DataRow("(Control.Flag)", BindingSourceKind.TemplateParent, 1)]
        [DataRow("!(Control.Flag)", BindingSourceKind.TemplateParent, 1)]
        [DataRow("(Control.Flag) && Model.On", BindingSourceKind.Mixed, 0)]
        [DataRow("Control.Child?.Flag == true && Model.Enabled", BindingSourceKind.Mixed, 0)]
        [DataRow("Control.Child?.Flag == true || Model.Enabled", BindingSourceKind.Mixed, 0)]
        [DataRow("Control.Child?.Flag == true || Model?.Enabled == true", BindingSourceKind.Mixed, 1)]
        [DataRow("Model?.Enabled == true || Control.Child?.Flag == true", BindingSourceKind.Mixed, 1)]
        [DataRow("Control.Flag && Model?.Enabled == true", BindingSourceKind.Mixed, 1)]
        [DataRow("Control.Flag && Model.Child?.Enabled == true", BindingSourceKind.Mixed, 0)]
        [DataRow("!Control.Flag || Model.Enabled", BindingSourceKind.Mixed, 0)]
        [DataRow("Control.Flag && Model.Enabled", BindingSourceKind.Mixed, 0)]
        [DataRow("Control.Child?.Flag == true", BindingSourceKind.TemplateParent, 1)]
        public void GroupedControlCondition_ReadsTheTemplateParent(
            string condition, BindingSourceKind kind, int expectedSlot)
        {
            // #283: a Control-only getter must run with no model, even when it is not a bare
            // "Control." path; one that also reads Model keeps the data-context slot.
            var gate = new ConditionalNode
            {
                IsReactive = true,
                Condition = new BindingClassification
                {
                    CSharpExpression = condition, Mode = BindingMode.OneWay, SourceKind = kind,
                    Dependencies = { new ObservableDependency(BindingSourceKind.TemplateParent, "Flag", "Flag") }
                }
            };

            var topology = GraphTopologyBuilder.Build(MakeTemplate(gate));

            int getter = System.Array.FindIndex(topology.GetterExpressions, e => e == condition);
            getter.Should().BeGreaterThan(0);
            topology.GetterSourceSlots[getter].Should().Be(expectedSlot);
            topology.GetterReadsTemplateParent[getter].Should().BeTrue(
                "both safe and unsafe mixed getters must be invalidated when the template parent changes");
        }

        [TestMethod]
        public void ForeachOverNullConditionalCollection_SubscribesEveryHopWithoutQuestionMark()
        {
            // #283: Model.Child?.Items listens on Child, then Items; `Child?` is not a property.
            var topology = GraphTopologyBuilder.Build(new SkinTemplateNode
            {
                ModelTypeName = "Parent",
                Children = { new LoopNode
                {
                    ItemVariableName = "r", CollectionExpression = "Model.Child?.Items",
                    ItemTemplate = new List<IRNode>()
                } }
            });

            var subscription = topology.Subscriptions.Should().ContainSingle().Subject;
            subscription.PropertyName.Should().Be("Child");
            subscription.PathSegments.Should().Equal("Child", "Items");
        }

        [TestMethod]
        public void RootNullConditionalGate_SubscribesTheFlagOnSlotZero()
        {
            // #283: the analysis reports only `Model.P`, so `Model?.Flag` needs its own listener.
            var gate = new ConditionalNode
            {
                IsReactive = true,
                Condition = new BindingClassification
                {
                    CSharpExpression = "Model?.Flag == true", Mode = BindingMode.OneWay,
                    SourceKind = BindingSourceKind.DataContext
                }
            };

            var topology = GraphTopologyBuilder.Build(MakeTemplate(gate));

            var subscription = topology.Subscriptions.Should().ContainSingle().Subject;
            subscription.SourceSlot.Should().Be(0);
            subscription.PropertyName.Should().Be("Flag");
        }
    }
}
