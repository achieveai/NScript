namespace Sunlight.Framework.UI.Test
{
    using System;
    using System.Web.Html;
    using Sunlight.Framework.Observables;
    using Sunlight.Framework.UI.Attributes;
    using SunlightUnit;

    /// <summary>Control whose skin gates on <c>Control.State.Label</c>: a chained <c>@if</c> (#283).</summary>
    public class ChainIfView : UISkinableElement
    {
        public ChainIfView(Element element) : base(element)
        {
        }

        [AutoFire] public ChainState State { get; set; }

        [AutoFire] public bool Flag { get; set; }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainIfControl.skin.cshtml")]
        public static Skin DefaultSkin
        {
            get { return null; }
        }
    }

    /// <summary>Control whose skin reads <c>@Control.Title</c> inside a <c>@foreach</c> row (#283).</summary>
    public class ChainRowsView : UISkinableElement
    {
        public ChainRowsView(Element element) : base(element)
        {
        }

        [AutoFire] public string Title { get; set; }

        [AutoFire] public ChainState State { get; set; }

        [AutoFire] public ObservableCollection<ChainState> Items { get; set; }

        [AutoFire] public ChainRelay Relay { get; set; }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainControlInRows.skin.cshtml")]
        public static Skin DefaultSkin
        {
            get { return null; }
        }
    }

    /// <summary>
    /// Observable middle hop that counts the State listeners added and removed, so a test can see
    /// whether a hop before the one that changed was re-wired.
    /// </summary>
    public class ChainRelay : INotifyPropertyChanged
    {
        private Action<INotifyPropertyChanged, string> stateHandlers;

        private ChainState state;

        public int StateAdds;

        public int StateRemoves;

        public ChainState State
        {
            get { return this.state; }
            set
            {
                this.state = value;
                if (this.stateHandlers != null) this.stateHandlers(this, "State");
            }
        }

        public void AddPropertyChangedListener(string propertyName, Action<INotifyPropertyChanged, string> callback)
        {
            if (propertyName != "State") return;
            this.StateAdds++;
            this.stateHandlers += callback;
        }

        public void RemovePropertyChangedListener(string propertyName, Action<INotifyPropertyChanged, string> callback)
        {
            if (propertyName != "State") return;
            this.StateRemoves++;
            this.stateHandlers = (Action<INotifyPropertyChanged, string>)Delegate.Remove(this.stateHandlers, callback);
        }
    }

    /// <summary>Observable model over a plain Holder; Touch raises Holder without replacing it.</summary>
    public class ChainRelayHost : ObservableObject
    {
        public ChainHolder Holder { get; set; }

        public void Touch()
        {
            this.FirePropertyChanged("Holder");
        }
    }

    /// <summary>Observable model whose Child may be null: <c>Model.Child?.Flag</c>.</summary>
    public class ChainFlagHost : ObservableObject
    {
        [AutoFire] public ChainFlagChild Child { get; set; }
    }

    public class ChainFlagChild : ObservableObject
    {
        [AutoFire] public bool Flag { get; set; }
    }

    /// <summary>Model whose rows are an array: the analysis cannot type the loop item.</summary>
    public class ChainArrayHost : ObservableObject
    {
        [AutoFire] public ChainState[] Items { get; set; }
    }

    /// <summary>Skin registration for the #283 fixture.</summary>
    public class RazorChainGapTemplates
    {
        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainIfModel.skin.cshtml")]
        public static Skin RazorChainIfModel
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainIfBoth.skin.cshtml")]
        public static Skin RazorChainIfBoth
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainUntypedRows.skin.cshtml")]
        public static Skin RazorChainUntypedRows
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainLength.skin.cshtml")]
        public static Skin RazorChainLength
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainIfGrouped.skin.cshtml")]
        public static Skin RazorChainIfGrouped
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainIfNullConditional.skin.cshtml")]
        public static Skin RazorChainIfNullConditional
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainDeepMove.skin.cshtml")]
        public static Skin RazorChainDeepMove
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainArrayRows.skin.cshtml")]
        public static Skin RazorChainArrayRows
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainRelayRows.skin.cshtml")]
        public static Skin RazorChainRelayRows
        {
            get { return null; }
        }
    }

    /// <summary>
    /// Issue #283: an <c>@if</c> on a chained or compound condition follows every part of it, and
    /// <c>@Control.X</c> inside a <c>@foreach</c> row reads the control.
    /// </summary>
    [TestFixture]
    public class RazorChainGapTests
    {
        private static ChainState NewState(string label)
        {
            var state = new ChainState();
            state.Label = label;
            return state;
        }

        private static Element Mount(UISkinableElement control, object model, Skin skin)
        {
            control.DataContext = model;
            control.Skin = skin;
            control.Activate();
            return control.Element;
        }

        private static bool IsOn(Element root)
        {
            return root.QuerySelector(".on") != null;
        }

        [Test]
        public static void TestChainedIfThroughPlainModelFollowsTheLeaf(Assert assert)
        {
            var state = NewState(null);
            var row = new ChainRow();
            row.Holder = new ChainHolder();
            row.Holder.State = state;
            var root = Mount(
                new UISkinableElement(Window.Instance.Document.CreateElement("div")),
                row,
                RazorChainGapTemplates.RazorChainIfModel);
            assert.IsTrue(!IsOn(root), "@if (Model.Holder.State.Label != null) is closed at mount");

            state.Label = "x";
            assert.IsTrue(IsOn(root), "#283: a Label change on observable State opens the branch");

            state.Label = null;
            assert.IsTrue(!IsOn(root), "#283: clearing Label closes it again");
        }

        [Test]
        public static void TestChainedIfOnControlFollowsTheLeaf(Assert assert)
        {
            var view = new ChainIfView(Window.Instance.Document.CreateElement("div"));
            var root = Mount(view, new object(), ChainIfView.DefaultSkin);
            var state = NewState(null);
            view.State = state;
            assert.IsTrue(!IsOn(root), "@if (Control.State.Label != null) is closed while Label is null");

            state.Label = "x";
            assert.IsTrue(IsOn(root), "#283: a Label change on observable Control.State opens the branch");

            view.State = NewState(null);
            assert.IsTrue(!IsOn(root), "Replacing Control.State with a null Label closes it");
        }

        [Test]
        public static void TestCompoundIfFollowsBothSides(Assert assert)
        {
            var host = new ChainGateHost();
            var root = Mount(
                new UISkinableElement(Window.Instance.Document.CreateElement("div")),
                host,
                RazorChainGapTemplates.RazorChainIfBoth);
            assert.IsTrue(!IsOn(root), "@if (Model.Show && Model.Inner) is closed at mount");

            host.Show = true;
            assert.IsTrue(!IsOn(root), "Show alone keeps it closed");

            host.Inner = true;
            assert.IsTrue(IsOn(root), "#283: Inner, the second operand, opens it");

            host.Show = false;
            assert.IsTrue(!IsOn(root), "#283: Show, the first operand, closes it");
        }

        [Test]
        public static void TestControlInsideForeachRendersAndFollows(Assert assert)
        {
            var view = new ChainRowsView(Window.Instance.Document.CreateElement("div"));
            view.Title = "t";
            var list = new ChainRowList();
            list.Rows = new ObservableCollection<ChainRow>();
            list.Rows.Add(new ChainRow());
            list.Rows.Add(new ChainRow());
            var root = Mount(view, list, ChainRowsView.DefaultSkin);

            var rows = root.QuerySelectorAll(".row");
            assert.Equal(2, rows.Length, "One row per item");
            assert.Equal("t", rows[0].TextContent, "#283: @Control.Title renders inside a row");
            assert.Equal("t", rows[1].TextContent, "#283: and in every row");

            view.Title = "u";
            rows = root.QuerySelectorAll(".row");
            assert.Equal("u", rows[0].TextContent, "#283: a Title change renders inside the rows");
            assert.Equal("u", rows[1].TextContent, "#283: in every row");
        }

        [Test]
        public static void TestOneHopReadOnAnUntypedLoopItemFollowsTheItem(Assert assert)
        {
            // The analysis types a loop only from Model, so a loop over Control.Items has no
            // item type and r.Label has no dependency of its own.
            var view = new ChainRowsView(Window.Instance.Document.CreateElement("div"));
            var state = NewState("a");
            view.Items = new ObservableCollection<ChainState>();
            view.Items.Add(state);
            var root = Mount(view, new object(), RazorChainGapTemplates.RazorChainUntypedRows);
            assert.Equal("a", root.QuerySelector(".item").TextContent, "@r.Label renders at mount");

            state.Label = "b";
            assert.Equal("b", root.QuerySelector(".item").TextContent,
                "#283: a Label change on an untyped observable item renders");

            view.Items.Clear();
            assert.Equal(0, state.LiveListeners, "#283: a removed row releases its item listener");
        }

        [Test]
        public static void TestChangeBeforeAPlainValueLeafRewiresNoListener(Assert assert)
        {
            // Length's owner is the Label string, so Label is not the chain's last listener. A
            // Label change moves only the string, and no listener is re-added.
            var state = NewState("a");
            var row = new ChainRow();
            row.Holder = new ChainHolder();
            row.Holder.State = state;
            var root = Mount(
                new UISkinableElement(Window.Instance.Document.CreateElement("div")),
                row,
                RazorChainGapTemplates.RazorChainLength);
            assert.Equal("1", root.QuerySelector(".len").TextContent, "@Model.Holder.State.Label.Length renders at mount");
            int adds = state.Adds;

            state.Label = "bbb";
            assert.Equal("3", root.QuerySelector(".len").TextContent, "A Label change renders the new length");
            state.Label = "bbb";
            assert.Equal(adds, state.Adds, "#283: Label changes re-add no listener");
            assert.Equal(1, state.LiveListeners, "#283: State keeps exactly one Label listener");
        }

        [Test]
        public static void TestControlChainInsideForeachFollowsTheLeaf(Assert assert)
        {
            var view = new ChainRowsView(Window.Instance.Document.CreateElement("div"));
            var state = NewState("a");
            view.State = state;
            var list = new ChainRowList();
            list.Rows = new ObservableCollection<ChainRow>();
            list.Rows.Add(new ChainRow());
            list.Rows.Add(new ChainRow());
            var root = Mount(view, list, ChainRowsView.DefaultSkin);

            var chains = root.QuerySelectorAll(".chain");
            assert.Equal("a", chains[0].TextContent, "@Control.State.Label renders inside a row");

            state.Label = "b";
            chains = root.QuerySelectorAll(".chain");
            assert.Equal("b", chains[0].TextContent, "#283: a Label change on Control.State renders inside the rows");
            assert.Equal("b", chains[1].TextContent, "#283: in every row");

            view.State = NewState("c");
            chains = root.QuerySelectorAll(".chain");
            assert.Equal("c", chains[1].TextContent, "Replacing Control.State renders inside the rows");
            assert.Equal(0, state.LiveListeners, "#283: the replaced State keeps no row listener");

            list.Rows.Clear();
            assert.Equal(0, view.State.LiveListeners, "#283: removed rows release their Control.State listeners");
        }

        [Test]
        public static void TestDeeperOwnerMovedUnderTheSameNextOwnerRewires(Assert assert)
        {
            // Holder is plain: replacing its State raises nothing. When Model later raises
            // Holder with the same Holder, the State hop must still move to the new State.
            var first = NewState("a");
            var second = NewState("b");
            var host = new ChainRelayHost();
            host.Holder = new ChainHolder();
            host.Holder.State = first;
            var root = Mount(
                new UISkinableElement(Window.Instance.Document.CreateElement("div")),
                host,
                RazorChainGapTemplates.RazorChainDeepMove);
            assert.Equal("a", root.QuerySelector(".lbl").TextContent, "@Model.Holder.State.Label renders at mount");

            host.Holder.State = second;
            host.Touch();
            assert.Equal("b", root.QuerySelector(".lbl").TextContent, "Raising Holder re-reads the chain");
            assert.Equal(0, first.LiveListeners, "#283: the old State keeps no listener");
            assert.Equal(1, second.LiveListeners, "#283: the new State gets the Label listener");

            second.Label = "c";
            assert.Equal("c", root.QuerySelector(".lbl").TextContent, "#283: a Label change on the new State renders");
        }

        [Test]
        public static void TestGroupedControlOnlyIfOpensWithoutAModel(Assert assert)
        {
            var view = new ChainIfView(Window.Instance.Document.CreateElement("div"));
            // A null model blocks activation by default; this view must run without one.
            view.InactiveIfNullContext = false;
            view.Flag = true;
            var root = Mount(view, null, RazorChainGapTemplates.RazorChainIfGrouped);
            assert.IsTrue(IsOn(root), "#283: @if ((Control.Flag)) opens at mount with no model");

            view.Flag = false;
            assert.IsTrue(!IsOn(root), "#283: clearing Flag closes it");

            view.Flag = true;
            assert.IsTrue(IsOn(root), "#283: setting Flag opens it again");
        }

        [Test]
        public static void TestNullConditionalIfFollowsTheChild(Assert assert)
        {
            var host = new ChainFlagHost();
            var root = Mount(
                new UISkinableElement(Window.Instance.Document.CreateElement("div")),
                host,
                RazorChainGapTemplates.RazorChainIfNullConditional);
            assert.IsTrue(!IsOn(root), "@if (Model.Child?.Flag == true) is closed while Child is null");

            var child = new ChainFlagChild();
            host.Child = child;
            assert.IsTrue(!IsOn(root), "A Child with Flag false keeps it closed");

            child.Flag = true;
            assert.IsTrue(IsOn(root), "#283: Child.Flag opens it");

            child.Flag = false;
            assert.IsTrue(!IsOn(root), "#283: and closes it");

            child.Flag = true;
            host.Child = null;
            assert.IsTrue(!IsOn(root), "#283: a null Child closes it");
        }

        [Test]
        public static void TestOneHopReadOnAnUntypedModelLoopItemFollowsTheItem(Assert assert)
        {
            // Model.Items is an array: the analysis cannot type r, so r.Label has no dependency
            // of its own.
            var state = NewState("a");
            var host = new ChainArrayHost();
            host.Items = new ChainState[] { state };
            var root = Mount(
                new UISkinableElement(Window.Instance.Document.CreateElement("div")),
                host,
                RazorChainGapTemplates.RazorChainArrayRows);
            assert.Equal("a", root.QuerySelector(".item").TextContent, "@r.Label renders at mount");

            state.Label = "b";
            assert.Equal("b", root.QuerySelector(".item").TextContent,
                "#283: a Label change on an untyped item of a Model loop renders");

            host.Items = new ChainState[0];
            assert.IsTrue(root.QuerySelector(".item") == null, "The row is removed");
            assert.Equal(0, state.LiveListeners, "#283: the removed row releases its item listener");
        }

        [Test]
        public static void TestReplacingAMiddleOwnerKeepsThePrefixWired(Assert assert)
        {
            // Rows read Control.Relay.State.Label. Replacing Relay.State moves only the last hop:
            // Relay's State listener (the prefix) stays as it is.
            var view = new ChainRowsView(Window.Instance.Document.CreateElement("div"));
            var first = NewState("a");
            var relay = new ChainRelay();
            relay.State = first;
            view.Relay = relay;
            var list = new ChainRowList();
            list.Rows = new ObservableCollection<ChainRow>();
            list.Rows.Add(new ChainRow());
            list.Rows.Add(new ChainRow());
            var root = Mount(view, list, RazorChainGapTemplates.RazorChainRelayRows);
            assert.Equal("a", root.QuerySelectorAll(".chain")[0].TextContent, "@Control.Relay.State.Label renders in a row");
            int adds = relay.StateAdds;
            int removes = relay.StateRemoves;

            var second = NewState("b");
            relay.State = second;
            var chains = root.QuerySelectorAll(".chain");
            assert.Equal("b", chains[0].TextContent, "Replacing Relay.State renders the new Label");
            assert.Equal("b", chains[1].TextContent, "in every row");
            assert.Equal(adds, relay.StateAdds, "#283: no prefix listener is re-added");
            assert.Equal(removes, relay.StateRemoves, "#283: no prefix listener is removed");
            assert.Equal(0, first.LiveListeners, "#283: the old State keeps no listener");
            assert.Equal(2, second.LiveListeners, "#283: the new State gets one listener per row");

            second.Label = "c";
            chains = root.QuerySelectorAll(".chain");
            assert.Equal("c", chains[0].TextContent, "#283: a Label change on the new State renders");
            assert.Equal("c", chains[1].TextContent, "in every row");
        }
    }
}
