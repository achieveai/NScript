namespace Sunlight.Framework.UI.Test
{
    using System;
    using System.Web.Html;
    using Sunlight.Framework.Observables;
    using Sunlight.Framework.UI.Attributes;
    using Sunlight.Framework.UI.Helpers.BindingGraph;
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

        /// <summary>Replaces State without raising it: a plain hop under an observable owner.</summary>
        public void SetStateQuietly(ChainState value)
        {
            this.state = value;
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

    /// <summary>Observable model whose Child has an int Count: <c>Model.Child?.Count &lt;= 0</c>.</summary>
    public class ChainCountHost : ObservableObject
    {
        [AutoFire] public ChainCountChild Child { get; set; }
    }

    public class ChainCountChild : ObservableObject
    {
        [AutoFire] public int Count { get; set; }
    }

    /// <summary>Nullable operands with observable read counts and order.</summary>
    public class ChainComparisonHost : ObservableObject
    {
        private int? left;
        private int? right;

        [AutoFire] public bool Evaluate { get; set; }
        public int LeftReads;
        public int RightReads;
        public string ReadOrder = "";

        public int? Left
        {
            get
            {
                this.LeftReads++;
                this.ReadOrder += "L";
                return this.left;
            }
        }

        public int? Right
        {
            get
            {
                this.RightReads++;
                this.ReadOrder += "R";
                return this.right;
            }
        }

        public void SetOperands(int? left, int? right)
        {
            this.left = left;
            this.right = right;
        }

        public void ResetReads()
        {
            this.LeftReads = 0;
            this.RightReads = 0;
            this.ReadOrder = "";
        }
    }

    /// <summary>Observable model with a nullable int: <c>Model.Count &lt;= 0</c> must be false on null.</summary>
    public class ChainNullableHost : ObservableObject
    {
        [AutoFire] public int? Count { get; set; }
    }

    /// <summary>Plain-enough model for a skin that also reads the control's chain.</summary>
    public class ChainMixedModel : ObservableObject
    {
        [AutoFire] public bool Enabled { get; set; }
    }

    /// <summary>Control whose skin reads <c>Control.Child?.Flag</c> and <c>Model.Enabled</c> in one condition.</summary>
    public class ChainMixedView : UISkinableElement
    {
        public ChainMixedView(Element element) : base(element)
        {
        }

        [AutoFire] public ChainFlagChild Child { get; set; }
        [AutoFire] public bool Flag { get; set; }

        public bool ReadFlag()
        {
            return this.Flag;
        }

        public void RebindSkinForTest(ChainMixedView newParent)
        {
            this.SkinInstance.Bind(newParent);
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainIfMixed.skin.cshtml")]
        public static Skin DefaultSkin
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainIfSafeMixed.skin.cshtml")]
        public static Skin SafeMixedSkin
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainIfRebindMixed.skin.cshtml")]
        public static Skin RebindMixedSkin
        {
            get { return null; }
        }
    }

    /// <summary>Observable model whose Relay is a counting hop with a quiet State.</summary>
    public class ChainQuietHost : ObservableObject
    {
        [AutoFire] public ChainRelay Relay { get; set; }

        public void Touch()
        {
            this.FirePropertyChanged("Relay");
        }
    }

    public class ChainItemsChild : ObservableObject
    {
        [AutoFire] public ObservableCollection<ChainState> Items { get; set; }
    }

    /// <summary>Observable model whose Child (and so its Items) may be null.</summary>
    public class ChainItemsHost : ObservableObject
    {
        [AutoFire] public ChainItemsChild Child { get; set; }
    }

    /// <summary>Middle hop whose Inner getter/remover can fail on a half-changed model.</summary>
    public class ChainTransientMid : INotifyPropertyChanged
    {
        private Action<INotifyPropertyChanged, string> innerHandlers;

        public bool ThrowInner;
        public bool ThrowInnerRemoval;
        public bool ThrowInnerRemovalOnce;
        public Action BeforeInnerRemoval;
        public int InnerReads;
        public int InnerRemovalAttempts;

        private ChainState inner;

        public ChainState Inner
        {
            get
            {
                this.InnerReads++;
                if (this.ThrowInner) throw new Exception("Inner read mid-update");
                return this.inner;
            }
        }

        public void SetInner(ChainState value)
        {
            this.inner = value;
        }

        public void AddPropertyChangedListener(string propertyName, Action<INotifyPropertyChanged, string> callback)
        {
            if (propertyName != "Inner") return;
            this.innerHandlers += callback;
        }

        public void RemovePropertyChangedListener(string propertyName, Action<INotifyPropertyChanged, string> callback)
        {
            if (propertyName != "Inner") return;
            this.InnerRemovalAttempts++;
            if (this.ThrowInnerRemoval || this.ThrowInnerRemovalOnce)
            {
                this.ThrowInnerRemovalOnce = false;
                Action beforeRemoval = this.BeforeInnerRemoval;
                this.BeforeInnerRemoval = null;
                if (beforeRemoval != null) beforeRemoval();
                throw new Exception("Inner listener removal blocked");
            }
            this.innerHandlers = (Action<INotifyPropertyChanged, string>)Delegate.Remove(this.innerHandlers, callback);
        }
    }

    /// <summary>Plain hop whose State can be replaced without a property notification.</summary>
    public class ChainPlainRelay
    {
        public ChainTransientMid State { get; set; }
    }

    public class ChainTransientHost : ObservableObject
    {
        [AutoFire] public ChainTransientMid Mid { get; set; }
        [AutoFire] public ChainTransientMid ElseMid { get; set; }
        [AutoFire] public ChainPlainRelay Relay { get; set; }
        [AutoFire] public bool Show { get; set; }
        [AutoFire] public bool Flag { get; set; }
    }

    /// <summary>Collection model whose rows retain a Relay.State.Inner chain across activation.</summary>
    public class ChainTransientRowList : ObservableObject
    {
        [AutoFire] public ObservableCollection<ChainTransientHost> Rows { get; set; }
    }

    /// <summary>Observable deep-middle used to retain a detached non-root handle.</summary>
    public class ChainDeepMid : INotifyPropertyChanged
    {
        private Action<INotifyPropertyChanged, string> nextHandlers;
        private ChainTransientMid next;

        public int NextRemovalAttempts { get; set; }
        public int LiveNextListeners { get; set; }
        public ChainTransientMid Next
        {
            get { return next; }
            set
            {
                if (next == value) return;
                next = value;
                if (nextHandlers != null) nextHandlers(this, "Next");
            }
        }

        public void SetNext(ChainTransientMid value) { next = value; }

        public void AddPropertyChangedListener(string propertyName, Action<INotifyPropertyChanged, string> callback)
        {
            if (propertyName != "Next") return;
            LiveNextListeners++;
            nextHandlers = (Action<INotifyPropertyChanged, string>)Delegate.Combine(nextHandlers, callback);
        }

        public void RemovePropertyChangedListener(string propertyName, Action<INotifyPropertyChanged, string> callback)
        {
            if (propertyName != "Next") return;
            NextRemovalAttempts++;
            nextHandlers = (Action<INotifyPropertyChanged, string>)Delegate.Remove(nextHandlers, callback);
            LiveNextListeners--;
        }
    }

    public class ChainDeepHost : ObservableObject
    {
        [AutoFire] public ChainDeepMid Root { get; set; }
    }

    public class ChainDeepRowList : ObservableObject
    {
        [AutoFire] public ObservableCollection<ChainDeepHost> Rows { get; set; }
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

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainIfNullableInt.skin.cshtml")]
        public static Skin RazorChainIfNullableInt
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainIfCount.skin.cshtml")]
        public static Skin RazorChainIfCount
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainIfComparisonOrder.skin.cshtml")]
        public static Skin RazorChainIfComparisonOrder
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainIfRootNullable.skin.cshtml")]
        public static Skin RazorChainIfRootNullable
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainQuietRelay.skin.cshtml")]
        public static Skin RazorChainQuietRelay
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainItemsNullable.skin.cshtml")]
        public static Skin RazorChainItemsNullable
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainTransient.skin.cshtml")]
        public static Skin RazorChainTransient
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainIfTransient.skin.cshtml")]
        public static Skin RazorChainIfTransient
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainIfElseTransient.skin.cshtml")]
        public static Skin RazorChainIfElseTransient
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainIfTransientNested.skin.cshtml")]
        public static Skin RazorChainIfTransientNested
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainStaleSender.skin.cshtml")]
        public static Skin RazorChainStaleSender
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainRefreshRows.skin.cshtml")]
        public static Skin RazorChainRefreshRows
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainDeepRows.skin.cshtml")]
        public static Skin RazorChainDeepRows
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

        [Test]
        public static void TestRelationalOnNullConditionalIsFalseOnNull(Assert assert)
        {
            var host = new ChainCountHost();
            var root = Mount(
                new UISkinableElement(Window.Instance.Document.CreateElement("div")),
                host,
                RazorChainGapTemplates.RazorChainIfCount);
            assert.IsTrue(!IsOn(root), "#283: @if (Model.Child?.Count <= 0) stays closed while Child is null");

            var child = new ChainCountChild();
            host.Child = child;
            assert.IsTrue(IsOn(root), "Count 0 opens it");

            child.Count = 2;
            assert.IsTrue(!IsOn(root), "A positive Count closes it");

            child.Count = 0;
            host.Child = null;
            assert.IsTrue(!IsOn(root), "#283: removing the Child closes it, not open as JavaScript's null <= 0");
        }

        [Test]
        public static void TestRelationalOperandsRunOnceLeftToRightWhenReached(Assert assert)
        {
            var host = new ChainComparisonHost();
            var root = Mount(
                new UISkinableElement(Window.Instance.Document.CreateElement("div")),
                host,
                RazorChainGapTemplates.RazorChainIfComparisonOrder);
            host.ResetReads();

            host.SetOperands(null, 2);
            host.Evaluate = true;
            assert.Equal("1|1|LR", host.LeftReads + "|" + host.RightReads + "|" + host.ReadOrder,
                "A null left still evaluates the right exactly once, after the left");
            assert.IsTrue(!IsOn(root), "The lifted comparison is false when the left is null");

            host.SetOperands(1, 2);
            host.Evaluate = false;
            host.ResetReads();
            host.Evaluate = true;
            assert.Equal("1|1|LR", host.LeftReads + "|" + host.RightReads + "|" + host.ReadOrder,
                "Two non-null operands are also read once in C# order");
            assert.IsTrue(IsOn(root), "1 < 2 opens the gate");

            host.ResetReads();
            host.Evaluate = false;
            assert.Equal("0|0|", host.LeftReads + "|" + host.RightReads + "|" + host.ReadOrder,
                "The enclosing && still skips the comparison's comma sequence");
            assert.IsTrue(!IsOn(root), "The enclosing false condition closes the gate");
        }

        [Test]
        public static void TestRootNullConditionalIfFollowsTheFlag(Assert assert)
        {
            var model = new ChainFlagChild();
            var root = Mount(
                new UISkinableElement(Window.Instance.Document.CreateElement("div")),
                model,
                RazorChainGapTemplates.RazorChainIfRootNullable);
            assert.IsTrue(!IsOn(root), "@if (Model?.Flag == true) is closed while Flag is false");

            model.Flag = true;
            assert.IsTrue(IsOn(root), "#283: a Flag change on the same model opens it");

            model.Flag = false;
            assert.IsTrue(!IsOn(root), "#283: and closes it");
        }

        [Test]
        public static void TestMixedControlAndModelIfSurvivesANullModel(Assert assert)
        {
            var view = new ChainMixedView(Window.Instance.Document.CreateElement("div"));
            view.InactiveIfNullContext = false;
            var child = new ChainFlagChild();
            child.Flag = true;
            view.Child = child;
            var root = Mount(view, null, ChainMixedView.DefaultSkin);
            assert.IsTrue(!IsOn(root), "#283: a true control flag with no model renders without throwing, closed");

            var model = new ChainMixedModel();
            view.DataContext = model;
            assert.IsTrue(!IsOn(root), "A model with Enabled false keeps it closed");

            model.Enabled = true;
            assert.IsTrue(IsOn(root), "Enabled opens it");

            child.Flag = false;
            assert.IsTrue(!IsOn(root), "Clearing the control flag closes it");
        }

        [Test]
        public static void TestSafeMixedGateRunsAndFollowsControlWithNullModel(Assert assert)
        {
            var view = new ChainMixedView(Window.Instance.Document.CreateElement("div"));
            view.InactiveIfNullContext = false;
            var child = new ChainFlagChild();
            child.Flag = true;
            view.Child = child;
            var root = Mount(view, null, ChainMixedView.SafeMixedSkin);
            assert.IsTrue(IsOn(root), "Control.Child?.Flag == true || Model?.Enabled == true opens with null Model");

            child.Flag = false;
            assert.IsTrue(!IsOn(root), "The safe mixed getter remains subscribed to the control's chain");
            child.Flag = true;
            assert.IsTrue(IsOn(root), "The same null-model gate reopens on a later Flag change");

            var model = new ChainMixedModel();
            model.Enabled = true;
            view.DataContext = model;
            child.Flag = false;
            assert.IsTrue(IsOn(root), "The null-conditional Model side opens the gate when Enabled is true");
            model.Enabled = false;
            assert.IsTrue(!IsOn(root), "The Model side remains reactive too");
        }

        [Test]
        public static void TestMixedGetterRecomputesOnSameModelTemplateParentRebind(Assert assert)
        {
            var model = new ChainMixedModel();
            model.Enabled = true;
            var first = new ChainMixedView(Window.Instance.Document.CreateElement("div"));
            first.Flag = true;
            Mount(first, model, ChainMixedView.RebindMixedSkin);
            assert.IsTrue(IsOn(first.Element), "Control.ReadFlag() && Model.Enabled initially opens");

            var second = new ChainMixedView(Window.Instance.Document.CreateElement("div"));
            second.DataContext = model;
            second.Skin = ChainMixedView.RebindMixedSkin;
            second.Flag = false;
            first.RebindSkinForTest(second);
            assert.IsTrue(!IsOn(second.Element),
                "The same Model must not suppress recomputation against the replacement Control");
        }

        [Test]
        public static void TestMixedGetterChangedModelRebindIsTheControlCase(Assert assert)
        {
            var oldModel = new ChainMixedModel();
            oldModel.Enabled = true;
            var newModel = new ChainMixedModel();
            newModel.Enabled = false;
            var first = new ChainMixedView(Window.Instance.Document.CreateElement("div"));
            first.Flag = true;
            Mount(first, oldModel, ChainMixedView.RebindMixedSkin);

            var second = new ChainMixedView(Window.Instance.Document.CreateElement("div"));
            second.DataContext = newModel;
            second.Skin = ChainMixedView.RebindMixedSkin;
            second.Flag = true;
            first.RebindSkinForTest(second);
            assert.IsTrue(!IsOn(second.Element),
                "A changed Model already invalidates the mixed getter; this distinguishes the same-Model regression");
        }

        [Test]
        public static void TestDeepMoveKeepsTheObservableIntermediateWired(Assert assert)
        {
            // Model.Relay.State.Label: Relay is observable but its State is replaced without a
            // notification. Raising Relay on the model re-reads the chain: only the State hop
            // moves, and Relay's own State listener stays exactly as it was.
            var first = NewState("a");
            var second = NewState("b");
            var relay = new ChainRelay();
            relay.SetStateQuietly(first);
            var host = new ChainQuietHost();
            host.Relay = relay;
            var root = Mount(
                new UISkinableElement(Window.Instance.Document.CreateElement("div")),
                host,
                RazorChainGapTemplates.RazorChainQuietRelay);
            assert.Equal("a", root.QuerySelector(".lbl").TextContent, "@Model.Relay.State.Label renders at mount");
            int adds = relay.StateAdds;
            int removes = relay.StateRemoves;

            relay.SetStateQuietly(second);
            host.Touch();
            assert.Equal("b", root.QuerySelector(".lbl").TextContent, "Raising Relay re-reads the chain");
            assert.Equal(adds, relay.StateAdds, "#283: Relay's State listener is not re-added");
            assert.Equal(removes, relay.StateRemoves, "#283: Relay's State listener is not removed");
            assert.Equal(0, first.LiveListeners, "#283: the old leaf keeps no listener");
            assert.Equal(1, second.LiveListeners, "#283: the new leaf gets one");

            second.Label = "c";
            assert.Equal("c", root.QuerySelector(".lbl").TextContent, "#283: a change on the new leaf renders");
        }

        [Test]
        public static void TestForeachOverNullConditionalCollectionFollowsChildAndItems(Assert assert)
        {
            var host = new ChainItemsHost();
            var root = Mount(
                new UISkinableElement(Window.Instance.Document.CreateElement("div")),
                host,
                RazorChainGapTemplates.RazorChainItemsNullable);
            assert.Equal(0, root.QuerySelectorAll(".item").Length, "No rows while Child is null");

            var a = NewState("a");
            var child = new ChainItemsChild();
            child.Items = new ObservableCollection<ChainState>();
            child.Items.Add(a);
            host.Child = child;
            assert.Equal(1, root.QuerySelectorAll(".item").Length, "#283: setting Child renders its rows");

            var b = NewState("b");
            var other = new ObservableCollection<ChainState>();
            other.Add(b);
            child.Items = other;
            var items = root.QuerySelectorAll(".item");
            assert.Equal(1, items.Length, "#283: replacing Items re-renders");
            assert.Equal("b", items[0].TextContent, "with the new rows");
            assert.Equal(0, a.LiveListeners, "#283: the old row keeps no listener");

            host.Child = null;
            assert.Equal(0, root.QuerySelectorAll(".item").Length, "#283: clearing Child removes the rows");
            assert.Equal(0, b.LiveListeners, "#283: and releases their listeners");
        }

        [Test]
        public static void TestBatchedChainChangeSurvivesATransientThrowingGetter(Assert assert)
        {
            var timer = new TestWindowTimer(true);
            TaskScheduler.Instance = new TaskScheduler(timer, 10, 10);
            GraphFlushCoordinator.Reset();
            GraphFlushCoordinator.BatchingEnabled = true;
            GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
            try
            {
                var first = NewState("a");
                var firstMid = new ChainTransientMid();
                firstMid.SetInner(first);
                var host = new ChainTransientHost();
                host.Mid = firstMid;
                var root = Mount(
                    new UISkinableElement(Window.Instance.Document.CreateElement("div")),
                    host,
                    RazorChainGapTemplates.RazorChainTransient);
                assert.Equal("a", root.QuerySelector(".lbl").TextContent, "@Model.Mid.Inner.Label renders at mount");

                var second = NewState("b");
                var secondMid = new ChainTransientMid();
                secondMid.SetInner(second);
                secondMid.ThrowInner = true;
                bool threw = false;
                try
                {
                    host.Mid = secondMid;
                }
                catch (Exception)
                {
                    threw = true;
                }

                assert.IsTrue(!threw, "#283: a transient getter throw does not escape the notification");
                secondMid.ThrowInner = false;
                timer.FlushMicrotasks();

                assert.Equal("b", root.QuerySelector(".lbl").TextContent, "#283: the queued update renders the final value");
                assert.Equal(0, first.LiveListeners, "#283: the old leaf keeps no listener");
                assert.Equal(1, second.LiveListeners, "#283: the new leaf gets its listener");

                second.Label = "c";
                timer.FlushMicrotasks();
                assert.Equal("c", root.QuerySelector(".lbl").TextContent, "#283: a change on the new leaf renders");
            }
            finally
            {
                GraphFlushCoordinator.BatchingEnabled = false;
                GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
                GraphFlushCoordinator.Reset();
                TaskScheduler.Instance = new TaskScheduler(new TestWindowTimer(), 10, 10);
            }
        }

        [Test]
        public static void TestRepeatedFlushFailuresKeepMidListenerForValidReplacement(Assert assert)
        {
            var timer = new TestWindowTimer(true);
            TaskScheduler.Instance = new TaskScheduler(timer, 10, 10);
            GraphFlushCoordinator.Reset();
            GraphFlushCoordinator.BatchingEnabled = true;
            GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
            try
            {
                var first = NewState("a");
                var firstMid = new ChainTransientMid();
                firstMid.SetInner(first);
                var host = new ChainTransientHost();
                host.Mid = firstMid;
                var root = Mount(
                    new UISkinableElement(Window.Instance.Document.CreateElement("div")),
                    host,
                    RazorChainGapTemplates.RazorChainTransient);

                var second = NewState("b");
                var secondMid = new ChainTransientMid();
                secondMid.SetInner(second);
                secondMid.ThrowInner = true;
                host.Mid = secondMid;

                // This drain runs the scheduled flush and its one bounded retry; both reads throw.
                timer.FlushMicrotasks();
                assert.Equal(3, secondMid.InnerReads,
                    "The owner scan, batched flush, and retry all reach the failing Inner getter");
                assert.Equal("a", root.QuerySelector(".lbl").TextContent, "No partial value is rendered");

                var third = NewState("c");
                var thirdMid = new ChainTransientMid();
                thirdMid.SetInner(third);
                host.Mid = thirdMid;
                timer.FlushMicrotasks();

                assert.Equal("c", root.QuerySelector(".lbl").TextContent,
                    "The retained Mid listener still observes a later valid replacement");
                assert.Equal(0, first.LiveListeners, "The first leaf stays detached");
                assert.Equal(0, second.LiveListeners, "The failed suffix never leaves a leaf listener");
                assert.Equal(1, third.LiveListeners, "The valid replacement has exactly one leaf listener");

                third.Label = "d";
                timer.FlushMicrotasks();
                assert.Equal("d", root.QuerySelector(".lbl").TextContent,
                    "The recovered suffix propagates a later leaf change");
            }
            finally
            {
                GraphFlushCoordinator.BatchingEnabled = false;
                GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
                GraphFlushCoordinator.Reset();
                TaskScheduler.Instance = new TaskScheduler(new TestWindowTimer(), 10, 10);
            }
        }

        [Test]
        public static void TestFailedGatedChainResumesAfterCloseAndReopen(Assert assert)
        {
            var timer = new TestWindowTimer(true);
            TaskScheduler.Instance = new TaskScheduler(timer, 10, 10);
            GraphFlushCoordinator.Reset();
            GraphFlushCoordinator.BatchingEnabled = true;
            GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
            try
            {
                var first = NewState("a");
                var firstMid = new ChainTransientMid();
                firstMid.SetInner(first);
                var host = new ChainTransientHost();
                host.Mid = firstMid;
                host.Show = true;
                var root = Mount(
                    new UISkinableElement(Window.Instance.Document.CreateElement("div")),
                    host,
                    RazorChainGapTemplates.RazorChainIfTransient);
                assert.Equal("a", root.QuerySelector(".lbl").TextContent, "The gated chain renders initially");

                var second = NewState("b");
                var secondMid = new ChainTransientMid();
                secondMid.SetInner(second);
                secondMid.ThrowInner = true;
                host.Mid = secondMid;
                secondMid.ThrowInner = false;
                host.Show = false;
                timer.FlushMicrotasks();
                assert.Equal(0, root.QuerySelectorAll(".lbl").Length,
                    "Closing the gate tears down the branch while chain recovery is pending");
                assert.Equal(0, second.LiveListeners, "The closed branch has no leaf listener");

                host.Show = true;
                timer.FlushMicrotasks();
                assert.Equal("b", root.QuerySelector(".lbl").TextContent,
                    "Reopening the gate wires the retained replacement chain");
                assert.Equal(1, second.LiveListeners, "The reopened branch has one live leaf listener");

                second.Label = "c";
                timer.FlushMicrotasks();
                assert.Equal("c", root.QuerySelector(".lbl").TextContent,
                    "The reopened chain propagates its next leaf change");
            }
            finally
            {
                GraphFlushCoordinator.BatchingEnabled = false;
                GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
                GraphFlushCoordinator.Reset();
                TaskScheduler.Instance = new TaskScheduler(new TestWindowTimer(), 10, 10);
            }
        }

        [Test]
        public static void TestStaleSenderRemovalFailureKeepsRootSubscription(Assert assert)
        {
            GraphFlushCoordinator.BatchingEnabled = false;
            GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
            GraphFlushCoordinator.Reset();
            try
            {
                var first = NewState("a");
                var firstMid = new ChainTransientMid();
                firstMid.SetInner(first);
                var relay = new ChainPlainRelay();
                relay.State = firstMid;
                var host = new ChainTransientHost();
                host.Relay = relay;
                var root = Mount(
                    new UISkinableElement(Window.Instance.Document.CreateElement("div")),
                    host,
                    RazorChainGapTemplates.RazorChainStaleSender);
                assert.Equal("a", root.QuerySelector(".lbl").TextContent, "The Relay.State.Inner chain renders initially");

                var second = NewState("b");
                var secondMid = new ChainTransientMid();
                secondMid.SetInner(second);
                firstMid.ThrowInnerRemovalOnce = true;
                relay.State = secondMid;
                first.Label = "stale";

                assert.Equal("b", root.QuerySelector(".lbl").TextContent,
                    "The stale-leaf notification discovers the silent State replacement");
                assert.Equal(2, firstMid.InnerRemovalAttempts,
                    "The one-shot Inner removal failure is retried by recovery");
                assert.Equal(0, first.LiveListeners, "The stale leaf is detached after recovery");
                assert.Equal(1, second.LiveListeners, "The current leaf is subscribed exactly once");

                var third = NewState("c");
                var thirdMid = new ChainTransientMid();
                thirdMid.SetInner(third);
                var replacementRelay = new ChainPlainRelay();
                replacementRelay.State = thirdMid;
                host.Relay = replacementRelay;

                assert.Equal("c", root.QuerySelector(".lbl").TextContent,
                    "The root Relay setter remains live after stale-sender recovery");
                assert.Equal(0, second.LiveListeners, "The Relay replacement detaches the previous leaf");
                assert.Equal(1, third.LiveListeners, "The Relay replacement subscribes its leaf exactly once");

                third.Label = "d";
                assert.Equal("d", root.QuerySelector(".lbl").TextContent,
                    "The replacement leaf propagates a later edit without a remount or manual flush");
            }
            finally
            {
                GraphFlushCoordinator.BatchingEnabled = false;
                GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
                GraphFlushCoordinator.Reset();
            }
        }

        [Test]
        public static void TestRefreshRemovalFailureReattachesDetachedPrefix(Assert assert)
        {
            GraphFlushCoordinator.BatchingEnabled = false;
            GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
            GraphFlushCoordinator.Reset();
            try
            {
                var first = NewState("a");
                var firstMid = new ChainTransientMid();
                firstMid.SetInner(first);
                var relay = new ChainPlainRelay();
                relay.State = firstMid;
                var row = new ChainTransientHost();
                row.Relay = relay;
                var list = new ChainTransientRowList();
                list.Rows = new ObservableCollection<ChainTransientHost>();
                list.Rows.Add(row);
                var control = new UISkinableElement(Window.Instance.Document.CreateElement("div"));
                var root = Mount(control, list, RazorChainGapTemplates.RazorChainRefreshRows);
                Element retainedLabel = root.QuerySelector(".lbl");
                assert.Equal("a", retainedLabel.TextContent, "The retained row renders initially");

                control.Deactivate();
                var second = NewState("b");
                var secondMid = new ChainTransientMid();
                secondMid.SetInner(second);
                relay.State = secondMid;
                firstMid.ThrowInnerRemovalOnce = true;
                bool refreshThrew = false;
                try { control.Activate(); }
                catch (Exception) { refreshThrew = true; }
                assert.IsTrue(refreshThrew, "The one-shot Inner remover fails the retained-row refresh");
                assert.Equal(1, firstMid.InnerRemovalAttempts, "The refresh reaches the failing Inner remover");

                first.Label = "stale";
                assert.Equal("b", root.QuerySelector(".lbl").TextContent,
                    "The old-leaf notification recovers the current value after the failed refresh");
                assert.IsTrue(retainedLabel == root.QuerySelector(".lbl"),
                    "Recovery retains the existing row DOM rather than remounting it");
                assert.Equal(2, firstMid.InnerRemovalAttempts, "Recovery retries the failed Inner removal");
                assert.Equal(0, first.LiveListeners, "The stale leaf is detached after refresh recovery");
                assert.Equal(1, second.LiveListeners, "The current leaf is subscribed exactly once");

                var third = NewState("c");
                var thirdMid = new ChainTransientMid();
                thirdMid.SetInner(third);
                var replacementRelay = new ChainPlainRelay();
                replacementRelay.State = thirdMid;
                row.Relay = replacementRelay;
                assert.Equal("c", root.QuerySelector(".lbl").TextContent,
                    "The recovered row still observes a normal Relay replacement");
                assert.Equal(0, second.LiveListeners, "The Relay replacement detaches the previous leaf");
                assert.Equal(1, third.LiveListeners, "The Relay replacement subscribes its leaf exactly once");

                third.Label = "d";
                assert.Equal("d", root.QuerySelector(".lbl").TextContent,
                    "The replacement leaf remains live without a remount or manual flush");
            }
            finally
            {
                GraphFlushCoordinator.BatchingEnabled = false;
                GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
                GraphFlushCoordinator.Reset();
            }
        }

        [Test]
        public static void TestFailedRowRemovalDoesNotResurrectDisposedChain(Assert assert)
        {
            GraphFlushCoordinator.BatchingEnabled = false;
            GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
            GraphFlushCoordinator.Reset();
            try
            {
                var first = NewState("a");
                var firstMid = new ChainTransientMid();
                firstMid.SetInner(first);
                var relay = new ChainPlainRelay();
                relay.State = firstMid;
                var row = new ChainTransientHost();
                row.Relay = relay;
                var list = new ChainTransientRowList();
                list.Rows = new ObservableCollection<ChainTransientHost>();
                list.Rows.Add(row);
                var control = new UISkinableElement(Window.Instance.Document.CreateElement("div"));
                Mount(control, list, RazorChainGapTemplates.RazorChainRefreshRows);

                var second = NewState("b");
                var secondMid = new ChainTransientMid();
                secondMid.SetInner(second);
                relay.State = secondMid;
                firstMid.ThrowInnerRemovalOnce = true;
                bool removalThrew = false;
                try { list.Rows.RemoveAt(0); }
                catch (Exception) { removalThrew = true; }
                assert.IsTrue(removalThrew, "The one-shot middle remover fails row retirement");
                assert.Equal(0, list.Rows.Count, "The row is removed from the collection");
                assert.Equal(1, firstMid.InnerRemovalAttempts, "Row retirement reaches the failing remover");
                assert.Equal(1, first.LiveListeners, "The failed teardown leaves the old leaf attached");
                int readsAfterTeardown = secondMid.InnerReads;

                first.Label = "stale";
                assert.Equal(readsAfterTeardown, secondMid.InnerReads,
                    "The disposed-row callback returns before reading the current middle hop");
                assert.Equal(1, firstMid.InnerRemovalAttempts,
                    "The disposed-row callback does not retry middle removal");
                assert.Equal(0, second.LiveListeners,
                    "A disposed row's old-leaf callback cannot attach the silently introduced leaf");
                assert.Equal(1, first.LiveListeners,
                    "The disposed-row callback does not trim or rebuild the retained suffix");

                var third = NewState("c");
                var thirdMid = new ChainTransientMid();
                thirdMid.SetInner(third);
                var thirdRelay = new ChainPlainRelay();
                thirdRelay.State = thirdMid;
                int readsBeforeReplacement = thirdMid.InnerReads;
                row.Relay = thirdRelay;
                assert.Equal(0, third.LiveListeners,
                    "A normal Relay setter is silent because the disposed row's root stays detached");
                second.Label = "ignored";
                third.Label = "also ignored";
                assert.Equal(0, second.LiveListeners, "The retired row never subscribes the second leaf");
                assert.Equal(0, third.LiveListeners, "The retired row never subscribes the replacement leaf");
                assert.Equal(readsBeforeReplacement, thirdMid.InnerReads,
                    "Later normal setters still cannot read the disposed row's current middle hop");
                assert.Equal(1, firstMid.InnerRemovalAttempts,
                    "Later normal setters do not retry the retired row's failed remover");
            }
            finally
            {
                GraphFlushCoordinator.BatchingEnabled = false;
                GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
                GraphFlushCoordinator.Reset();
            }
        }

        [Test]
        public static void TestFailedGateCloseDoesNotResurrectClosedChain(Assert assert)
        {
            GraphFlushCoordinator.BatchingEnabled = false;
            GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
            GraphFlushCoordinator.Reset();
            try
            {
                var first = NewState("a");
                var firstMid = new ChainTransientMid();
                firstMid.SetInner(first);
                var host = new ChainTransientHost();
                host.Mid = firstMid;
                host.Show = true;
                var control = new UISkinableElement(Window.Instance.Document.CreateElement("div"));
                var root = Mount(control, host, RazorChainGapTemplates.RazorChainIfTransient);
                assert.Equal("a", root.QuerySelector(".lbl").TextContent, "The gate renders initially");

                var second = NewState("b");
                firstMid.SetInner(second);
                firstMid.ThrowInnerRemovalOnce = true;
                bool closeThrew = false;
                try { host.Show = false; }
                catch (Exception) { closeThrew = true; }
                assert.IsTrue(closeThrew, "The one-shot middle remover fails gate teardown");
                assert.Equal(1, firstMid.InnerRemovalAttempts, "Gate teardown reaches the failing remover");
                assert.Equal(1, first.LiveListeners, "The failed gate teardown leaves the old leaf attached");
                int readsAfterTeardown = firstMid.InnerReads;

                first.Label = "stale";
                assert.Equal(readsAfterTeardown, firstMid.InnerReads,
                    "The closed-gate callback returns before reading chain owners");
                assert.Equal(1, firstMid.InnerRemovalAttempts,
                    "The closed-gate callback does not retry middle removal");
                assert.Equal(0, second.LiveListeners,
                    "A closed gate's old-leaf callback cannot attach its current leaf");
                assert.Equal(1, first.LiveListeners,
                    "The closed-gate callback does not trim or rebuild the retained suffix");

                var third = NewState("c");
                var thirdMid = new ChainTransientMid();
                thirdMid.SetInner(third);
                int readsBeforeReplacement = thirdMid.InnerReads;
                host.Mid = thirdMid;
                assert.Equal(0, third.LiveListeners,
                    "A normal Mid setter is silent because the closed gate's root stays detached");
                second.Label = "ignored";
                third.Label = "also ignored";
                assert.Equal(0, second.LiveListeners, "The closed branch never subscribes the second leaf");
                assert.Equal(0, third.LiveListeners, "The closed branch never subscribes the replacement leaf");
                assert.Equal(readsBeforeReplacement, thirdMid.InnerReads,
                    "Later normal setters still cannot read the closed branch's current middle hop");
                assert.Equal(1, firstMid.InnerRemovalAttempts,
                    "Later normal setters do not retry the closed branch's failed remover");

                host.Show = true;
                assert.Equal("also ignored", root.QuerySelector(".lbl").TextContent,
                    "An intentional reopen renders the current value after the failed close");
                assert.Equal(2, firstMid.InnerRemovalAttempts,
                    "Reopen retries and completes the one-shot middle removal");
                assert.Equal(0, first.LiveListeners, "Reopen releases the old leaf during full rewire");
                assert.Equal(1, third.LiveListeners, "Reopen subscribes the current leaf exactly once");
                third.Label = "live again";
                assert.Equal("live again", root.QuerySelector(".lbl").TextContent,
                    "The intentionally reopened branch is live again");
            }
            finally
            {
                GraphFlushCoordinator.BatchingEnabled = false;
                GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
                GraphFlushCoordinator.Reset();
            }
        }

        [Test]
        public static void TestFailedOuterGateCloseDoesNotResurrectNestedChain(Assert assert)
        {
            GraphFlushCoordinator.BatchingEnabled = false;
            GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
            GraphFlushCoordinator.Reset();
            try
            {
                var first = NewState("a");
                var firstMid = new ChainTransientMid();
                firstMid.SetInner(first);
                var host = new ChainTransientHost();
                host.Mid = firstMid;
                host.Show = true;
                host.Flag = true;
                var control = new UISkinableElement(Window.Instance.Document.CreateElement("div"));
                var root = Mount(control, host, RazorChainGapTemplates.RazorChainIfTransientNested);
                assert.Equal("a", root.QuerySelector(".lbl").TextContent, "Both nested gates render initially");

                var second = NewState("b");
                firstMid.SetInner(second);
                firstMid.ThrowInnerRemovalOnce = true;
                bool closeThrew = false;
                try { host.Show = false; }
                catch (Exception) { closeThrew = true; }
                assert.IsTrue(closeThrew, "The outer close fails while unwiring the inner branch's chain");
                int attemptsAfterClose = firstMid.InnerRemovalAttempts;
                int oldLeafListenersAfterClose = first.LiveListeners;
                int readsAfterTeardown = firstMid.InnerReads;

                first.Label = "stale";
                assert.Equal(readsAfterTeardown, firstMid.InnerReads,
                    "An outer closed gate stops the inner-side callback before reading its owners");
                assert.Equal(attemptsAfterClose, firstMid.InnerRemovalAttempts,
                    "The nested old-leaf callback does not retry middle removal");
                assert.Equal(0, second.LiveListeners,
                    "The nested old-leaf callback cannot attach the current leaf in the closed outer branch");
                assert.Equal(oldLeafListenersAfterClose, first.LiveListeners,
                    "The nested old-leaf callback does not trim or rebuild the retained suffix");

                var third = NewState("c");
                var thirdMid = new ChainTransientMid();
                thirdMid.SetInner(third);
                int readsBeforeReplacement = thirdMid.InnerReads;
                host.Mid = thirdMid;
                assert.Equal(0, third.LiveListeners,
                    "The nested failed close leaves the root detached, so a normal Mid setter is silent");
                second.Label = "ignored";
                third.Label = "also ignored";
                assert.Equal(0, second.LiveListeners, "The closed outer branch never subscribes the second leaf");
                assert.Equal(0, third.LiveListeners, "The closed outer branch never subscribes the replacement leaf");
                assert.Equal(readsBeforeReplacement, thirdMid.InnerReads,
                    "Later setters still cannot read the nested branch's current middle hop");
                assert.Equal(attemptsAfterClose, firstMid.InnerRemovalAttempts,
                    "Later setters do not retry the nested branch's failed remover");

                third.Label = "a";
                host.Show = true;
                assert.Equal(1, root.QuerySelectorAll(".lbl").Length,
                    "Nested failed-close reopen renders exactly one current branch");
                assert.Equal("a", root.QuerySelector(".lbl").TextContent,
                    "Nested failed-close reopen writes text unchanged from the pre-close cache");
                assert.Equal(1, third.LiveListeners,
                    "Nested failed-close reopen subscribes the current leaf exactly once");
                third.Label = "d";
                assert.Equal("d", root.QuerySelector(".lbl").TextContent,
                    "The nested same-text reopened branch remains live");

                host.Show = false;
                third.Label = "e";
                host.Show = true;
                assert.Equal("e", root.QuerySelector(".lbl").TextContent,
                    "A successful nested close/reopen renders text changed while closed");
                assert.Equal(1, third.LiveListeners,
                    "Successful nested reopen does not duplicate the current-leaf listener");
                host.Show = false;
                host.Show = true;
                assert.Equal("e", root.QuerySelector(".lbl").TextContent,
                    "A successful nested close/reopen also writes unchanged text");
                third.Label = "f";
                assert.Equal("f", root.QuerySelector(".lbl").TextContent,
                    "The successfully reopened nested branch remains live");
            }
            finally
            {
                GraphFlushCoordinator.BatchingEnabled = false;
                GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
                GraphFlushCoordinator.Reset();
            }
        }

        [Test]
        public static void TestNestedGateReopenRetriesDoubleFailedCleanup(Assert assert)
        {
            GraphFlushCoordinator.BatchingEnabled = false;
            GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
            GraphFlushCoordinator.Reset();
            try
            {
                var first = NewState("a");
                var firstMid = new ChainTransientMid();
                firstMid.SetInner(first);
                var host = new ChainTransientHost();
                host.Mid = firstMid;
                host.Show = true;
                host.Flag = true;
                var control = new UISkinableElement(Window.Instance.Document.CreateElement("div"));
                var root = Mount(control, host, RazorChainGapTemplates.RazorChainIfTransientNested);
                assert.Equal("a", root.QuerySelector(".lbl").TextContent, "Both nested gates render initially");

                // The first throw aborts the outer close; the second aborts the catch's
                // ApplyGateClosure while it is resetting the nested side.
                firstMid.ThrowInnerRemoval = true;
                firstMid.ThrowInnerRemovalOnce = true;
                bool closeThrew = false;
                try { host.Show = false; }
                catch (Exception) { closeThrew = true; }
                assert.IsTrue(closeThrew, "The failed outer close still reports the remover error");
                assert.Equal(2, firstMid.InnerRemovalAttempts,
                    "Both the original nested teardown and its catch cleanup fail");

                firstMid.ThrowInnerRemoval = false;
                host.Show = true;
                var labels = root.QuerySelectorAll(".lbl");
                assert.Equal(1, labels.Length,
                    "The next swap retries the failed side's cleanup and renders one nested branch");
                var label = root.QuerySelector(".lbl");
                assert.Equal("a", label == null ? "<missing>" : label.TextContent,
                    "The recovered nested branch renders its current text");
                assert.Equal(3, firstMid.InnerRemovalAttempts,
                    "The next swap retries the failed remover exactly once before rewiring");
                assert.Equal(1, first.LiveListeners,
                    "The recovered nested branch has exactly one live leaf listener");
                first.Label = "b";
                label = root.QuerySelector(".lbl");
                assert.Equal("b", label == null ? "<missing>" : label.TextContent,
                    "The recovered nested branch responds to live edits without another toggle");

                host.Show = false;
                host.Show = true;
                assert.Equal(1, root.QuerySelectorAll(".lbl").Length,
                    "A later successful close and reopen still renders one nested branch");
                label = root.QuerySelector(".lbl");
                assert.Equal("b", label == null ? "<missing>" : label.TextContent,
                    "The later successful reopen preserves the current text");
                assert.Equal(1, first.LiveListeners,
                    "The later successful reopen does not duplicate the leaf listener");
            }
            finally
            {
                GraphFlushCoordinator.BatchingEnabled = false;
                GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
                GraphFlushCoordinator.Reset();
            }
        }

        [Test]
        public static void TestFailedOuterGateCloseBlocksNestedCallbackDuringUnwind(Assert assert)
        {
            GraphFlushCoordinator.BatchingEnabled = false;
            GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
            GraphFlushCoordinator.Reset();
            try
            {
                var first = NewState("a");
                var firstMid = new ChainTransientMid();
                firstMid.SetInner(first);
                var third = NewState("c");
                var thirdMid = new ChainTransientMid();
                thirdMid.SetInner(third);
                var host = new ChainTransientHost();
                host.Mid = firstMid;
                host.Show = true;
                host.Flag = true;
                var control = new UISkinableElement(Window.Instance.Document.CreateElement("div"));
                Mount(control, host, RazorChainGapTemplates.RazorChainIfTransientNested);

                bool probeRan = false;
                int readsDuringUnwind = 0;
                int oldLeafListenersDuringUnwind = 0;
                int replacementListenersDuringUnwind = 0;
                int removalAttemptsDuringUnwind = 0;
                firstMid.BeforeInnerRemoval = delegate
                {
                    // The outer side is already closed, but the inner side is not reset yet.
                    // Replacing the root is silent because its hop was detached first; the old
                    // leaf is still subscribed and must not revive any part of the closed chain.
                    host.Mid = thirdMid;
                    first.Label = "during unwind";
                    probeRan = true;
                    readsDuringUnwind = thirdMid.InnerReads;
                    oldLeafListenersDuringUnwind = first.LiveListeners;
                    replacementListenersDuringUnwind = third.LiveListeners;
                    removalAttemptsDuringUnwind = firstMid.InnerRemovalAttempts;
                };
                firstMid.ThrowInnerRemovalOnce = true;
                bool closeThrew = false;
                try { host.Show = false; }
                catch (Exception) { closeThrew = true; }
                assert.IsTrue(closeThrew, "The outer close still reports the original remover failure");
                assert.IsTrue(probeRan, "The nested old leaf fires while the outer close is unwiring");
                assert.Equal(0, readsDuringUnwind,
                    "The in-unwind nested callback returns before reading the replacement middle hop");
                assert.Equal(1, oldLeafListenersDuringUnwind,
                    "The in-unwind nested callback retains, rather than trims, the old leaf");
                assert.Equal(0, replacementListenersDuringUnwind,
                    "The in-unwind nested callback does not subscribe the replacement leaf");
                assert.Equal(1, removalAttemptsDuringUnwind,
                    "The in-unwind nested callback does not re-enter the failing remover");

                first.Label = "after close";
                third.Label = "silent";
                assert.Equal(0, third.LiveListeners,
                    "Later old and replacement leaf setters cannot revive the closed nested branch");
                assert.Equal(0, thirdMid.InnerReads,
                    "Later setters still do not read the closed nested branch's owners");
            }
            finally
            {
                GraphFlushCoordinator.BatchingEnabled = false;
                GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
                GraphFlushCoordinator.Reset();
            }
        }

        [Test]
        public static void TestFailedGateCloseReopenWritesUnchangedText(Assert assert)
        {
            GraphFlushCoordinator.BatchingEnabled = false;
            GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
            GraphFlushCoordinator.Reset();
            try
            {
                var first = NewState("a");
                var firstMid = new ChainTransientMid();
                firstMid.SetInner(first);
                var host = new ChainTransientHost();
                host.Mid = firstMid;
                host.Show = true;
                var control = new UISkinableElement(Window.Instance.Document.CreateElement("div"));
                var root = Mount(control, host, RazorChainGapTemplates.RazorChainIfTransient);
                assert.Equal("a", root.QuerySelector(".lbl").TextContent, "The gate renders the initial text");

                firstMid.ThrowInnerRemovalOnce = true;
                bool closeThrew = false;
                try { host.Show = false; }
                catch (Exception) { closeThrew = true; }
                assert.IsTrue(closeThrew, "The one-shot remover fails the first close");

                host.Show = true;
                assert.Equal(1, root.QuerySelectorAll(".lbl").Length,
                    "Reopen replaces the failed close's branch instead of duplicating it");
                assert.Equal("a", root.QuerySelector(".lbl").TextContent,
                    "A fresh branch writes its text even when it equals the value cached before the failed close");
                assert.Equal(1, first.LiveListeners, "Reopen has exactly one current-leaf listener");
                first.Label = "b";
                assert.Equal("b", root.QuerySelector(".lbl").TextContent,
                    "The same-text reopened branch remains live");

                host.Show = false;
                host.Show = true;
                assert.Equal(1, root.QuerySelectorAll(".lbl").Length,
                    "A later successful close and reopen still renders one branch");
                assert.Equal("b", root.QuerySelector(".lbl").TextContent,
                    "A successful close also reopens with unchanged text");
                assert.Equal(1, first.LiveListeners, "Successful reopen does not duplicate the leaf listener");
                first.Label = "c";
                assert.Equal("c", root.QuerySelector(".lbl").TextContent,
                    "The successfully reopened branch remains live");
            }
            finally
            {
                GraphFlushCoordinator.BatchingEnabled = false;
                GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
                GraphFlushCoordinator.Reset();
            }
        }

        [Test]
        public static void TestFailedGateCloseAndReopenRetryRetainedSideOnThirdClose(Assert assert)
        {
            GraphFlushCoordinator.BatchingEnabled = false;
            GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
            GraphFlushCoordinator.Reset();
            try
            {
                var first = NewState("a");
                var firstMid = new ChainTransientMid();
                firstMid.SetInner(first);
                var host = new ChainTransientHost();
                host.Mid = firstMid;
                host.Show = true;
                var control = new UISkinableElement(Window.Instance.Document.CreateElement("div"));
                var root = Mount(control, host, RazorChainGapTemplates.RazorChainIfTransient);
                assert.Equal("a", root.QuerySelector(".lbl").TextContent, "The gate renders initially");
                assert.Equal(1, first.LiveListeners, "The original leaf is subscribed at mount");

                firstMid.ThrowInnerRemovalOnce = true;
                bool closeThrew = false;
                try { host.Show = false; }
                catch (Exception) { closeThrew = true; }
                assert.IsTrue(closeThrew, "The first close reports the one-shot remover failure");
                assert.Equal(1, firstMid.InnerRemovalAttempts, "The first close reaches the remover once");
                assert.Equal(1, first.LiveListeners, "The failed close retains the original leaf listener");

                firstMid.ThrowInnerRemovalOnce = true;
                bool reopenThrew = false;
                try { host.Show = true; }
                catch (Exception) { reopenThrew = true; }
                assert.IsTrue(reopenThrew, "The failed reopen also reports the one-shot remover failure");
                assert.Equal(2, firstMid.InnerRemovalAttempts, "The failed reopen retries the retained side once");
                assert.Equal(1, first.LiveListeners, "The failed reopen still retains the original leaf listener");

                firstMid.ThrowInnerRemoval = false;
                firstMid.ThrowInnerRemovalOnce = false;
                host.Show = false;
                assert.Equal(3, firstMid.InnerRemovalAttempts,
                    "The third close retries the actual retained @if side, not the last requested side");
                assert.Equal(0, first.LiveListeners,
                    "The recovered third close leaves zero original-leaf listeners");
                assert.Equal(0, root.QuerySelectorAll(".lbl").Length,
                    "The recovered third close leaves no gate branch rendered");

                first.Label = "closed";
                host.Show = true;
                assert.Equal("closed", root.QuerySelector(".lbl").TextContent,
                    "A normal reopen after recovery renders the current leaf value");
                assert.Equal(1, first.LiveListeners,
                    "A normal reopen after recovery subscribes the current leaf exactly once");
                first.Label = "live";
                assert.Equal("live", root.QuerySelector(".lbl").TextContent,
                    "The normally reopened branch remains live");
            }
            finally
            {
                GraphFlushCoordinator.BatchingEnabled = false;
                GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
                GraphFlushCoordinator.Reset();
            }
        }

        [Test]
        public static void TestTwoFailedElseTeardownsRecoverOnThirdIfRequest(Assert assert)
        {
            GraphFlushCoordinator.BatchingEnabled = false;
            GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
            GraphFlushCoordinator.Reset();
            try
            {
                var ifState = NewState("if");
                var ifMid = new ChainTransientMid();
                ifMid.SetInner(ifState);
                var elseState = NewState("else");
                var elseMid = new ChainTransientMid();
                elseMid.SetInner(elseState);
                var host = new ChainTransientHost();
                host.Mid = ifMid;
                host.ElseMid = elseMid;
                host.Show = true;
                var control = new UISkinableElement(Window.Instance.Document.CreateElement("div"));
                var root = Mount(control, host, RazorChainGapTemplates.RazorChainIfElseTransient);
                assert.Equal("if", root.QuerySelector(".if-lbl").TextContent,
                    "The distinct @if chain renders initially");
                assert.Equal(1, ifState.LiveListeners, "The initial @if leaf is subscribed once");
                assert.Equal(0, elseState.LiveListeners, "The unrendered @else leaf has no listener");

                host.Show = false;
                assert.Equal("else", root.QuerySelector(".else-lbl").TextContent,
                    "A normal swap renders the distinct @else chain");
                assert.Equal(0, root.QuerySelectorAll(".if-lbl").Length,
                    "The normal swap removes the @if DOM");
                assert.Equal(0, ifState.LiveListeners, "The normal swap unwires the old @if leaf");
                assert.Equal(1, elseState.LiveListeners, "The normal swap wires the @else leaf once");
                assert.Equal(0, elseMid.InnerRemovalAttempts,
                    "The normal @if to @else swap has not torn down the @else chain");

                elseMid.ThrowInnerRemovalOnce = true;
                bool firstIfThrew = false;
                try { host.Show = true; }
                catch (Exception) { firstIfThrew = true; }
                assert.IsTrue(firstIfThrew, "The first requested @if transition reports the @else teardown failure");
                assert.Equal(1, elseMid.InnerRemovalAttempts,
                    "The first requested @if transition makes the first @else removal attempt");
                assert.Equal(1, elseState.LiveListeners,
                    "The first failure retains the old @else leaf listener");

                elseMid.ThrowInnerRemovalOnce = true;
                bool elseRetryThrew = false;
                try { host.Show = false; }
                catch (Exception) { elseRetryThrew = true; }
                assert.IsTrue(elseRetryThrew, "The requested @else retry reports the second @else teardown failure");
                assert.Equal(2, elseMid.InnerRemovalAttempts,
                    "The requested @else retry makes the second @else removal attempt");
                assert.Equal(1, elseState.LiveListeners,
                    "The second failure still retains the old @else leaf listener");

                elseMid.ThrowInnerRemoval = false;
                elseMid.ThrowInnerRemovalOnce = false;
                host.Show = true;
                assert.Equal(3, elseMid.InnerRemovalAttempts,
                    "The third requested transition retries the actual retained @else side");
                assert.Equal(0, elseState.LiveListeners,
                    "The recovered @if transition leaves zero old @else listeners");
                assert.Equal(1, ifState.LiveListeners,
                    "The recovered @if transition wires its own leaf exactly once");
                assert.Equal("if", root.QuerySelector(".if-lbl").TextContent,
                    "The recovered transition renders the correct @if DOM");
                assert.Equal(0, root.QuerySelectorAll(".else-lbl").Length,
                    "The recovered transition removes the retained @else DOM");

                ifState.Label = "if-live";
                assert.Equal("if-live", root.QuerySelector(".if-lbl").TextContent,
                    "The recovered @if chain is live before another toggle");
                elseState.Label = "else-current";
                assert.Equal("if-live", root.QuerySelector(".if-lbl").TextContent,
                    "The detached @else leaf cannot dirty the recovered @if DOM");
                assert.Equal(0, elseState.LiveListeners,
                    "Writing the old @else leaf does not resurrect its listener");

                host.Show = false;
                assert.Equal("else-current", root.QuerySelector(".else-lbl").TextContent,
                    "A later normal toggle renders the current @else value");
                assert.Equal(0, root.QuerySelectorAll(".if-lbl").Length,
                    "The later normal toggle removes the @if DOM");
                assert.Equal(0, ifState.LiveListeners, "The later normal toggle unwires the @if leaf");
                assert.Equal(1, elseState.LiveListeners, "The later normal toggle rewires the @else leaf once");
                elseState.Label = "else-live";
                assert.Equal("else-live", root.QuerySelector(".else-lbl").TextContent,
                    "The later normally rendered @else chain remains live");
            }
            finally
            {
                GraphFlushCoordinator.BatchingEnabled = false;
                GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
                GraphFlushCoordinator.Reset();
            }
        }

        [Test]
        public static void TestDetachedRootRepairPreservesUnchangedMiddle(Assert assert)
        {
            GraphFlushCoordinator.BatchingEnabled = false;
            GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
            GraphFlushCoordinator.Reset();
            try
            {
                var first = NewState("a");
                var firstMid = new ChainTransientMid();
                firstMid.SetInner(first);
                var relay = new ChainPlainRelay();
                relay.State = firstMid;
                var row = new ChainTransientHost();
                row.Relay = relay;
                var list = new ChainTransientRowList();
                list.Rows = new ObservableCollection<ChainTransientHost>();
                list.Rows.Add(row);
                var control = new UISkinableElement(Window.Instance.Document.CreateElement("div"));
                var root = Mount(control, list, RazorChainGapTemplates.RazorChainRefreshRows);

                control.Deactivate();
                var second = NewState("b");
                firstMid.SetInner(second);
                firstMid.ThrowInnerRemoval = true;
                bool refreshThrew = false;
                try { control.Activate(); }
                catch (Exception) { refreshThrew = true; }
                assert.IsTrue(refreshThrew, "The persistent middle remover fails the retained-row refresh");
                assert.Equal(1, firstMid.InnerRemovalAttempts, "The refresh makes one middle removal attempt");

                first.Label = "stale";
                assert.Equal("b", root.QuerySelector(".lbl").TextContent,
                    "The old-leaf callback renders the current replacement value");
                assert.Equal(1, firstMid.InnerRemovalAttempts,
                    "Repair re-adds the detached root without retrying the unchanged live middle");
                assert.Equal(0, first.LiveListeners, "Only the stale leaf is detached");
                assert.Equal(1, second.LiveListeners, "The replacement leaf is subscribed exactly once");

                second.Label = "c";
                assert.Equal("c", root.QuerySelector(".lbl").TextContent,
                    "The replacement leaf remains live after detached-root repair");
            }
            finally
            {
                GraphFlushCoordinator.BatchingEnabled = false;
                GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
                GraphFlushCoordinator.Reset();
            }
        }

        [Test]
        public static void TestDetachedNonRootMismatchRebuildsWithoutReattachingOldMiddle(Assert assert)
        {
            GraphFlushCoordinator.BatchingEnabled = false;
            GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
            GraphFlushCoordinator.Reset();
            try
            {
                var first = NewState("a");
                var oldTail = new ChainTransientMid();
                oldTail.SetInner(first);
                var oldMiddle = new ChainDeepMid();
                oldMiddle.SetNext(oldTail);
                var row = new ChainDeepHost();
                row.Root = oldMiddle;
                var list = new ChainDeepRowList();
                list.Rows = new ObservableCollection<ChainDeepHost>();
                list.Rows.Add(row);
                var control = new UISkinableElement(Window.Instance.Document.CreateElement("div"));
                var root = Mount(control, list, RazorChainGapTemplates.RazorChainDeepRows);
                assert.Equal("a", root.QuerySelector(".lbl").TextContent, "The deep retained row renders initially");
                assert.Equal(1, oldMiddle.LiveNextListeners, "The non-root middle starts subscribed");

                control.Deactivate();
                var second = NewState("b");
                var replacementTail = new ChainTransientMid();
                replacementTail.SetInner(second);
                var replacementMiddle = new ChainDeepMid();
                replacementMiddle.SetNext(replacementTail);
                row.Root = replacementMiddle;
                oldTail.ThrowInnerRemovalOnce = true;
                bool refreshThrew = false;
                try { control.Activate(); }
                catch (Exception) { refreshThrew = true; }
                assert.IsTrue(refreshThrew, "A later remover fails after the non-root middle detached");
                assert.Equal(1, oldMiddle.NextRemovalAttempts,
                    "The non-root middle was successfully detached before the later failure");
                assert.Equal(0, oldMiddle.LiveNextListeners,
                    "The failed refresh leaves the non-root middle detached");
                assert.Equal(1, oldTail.InnerRemovalAttempts, "The following middle fails once");
                assert.Equal(1, first.LiveListeners, "The old leaf survives to trigger recovery");

                first.Label = "stale";
                assert.Equal("b", root.QuerySelector(".lbl").TextContent,
                    "The mismatched detached middle rebuilds from the current root");
                assert.Equal(1, oldMiddle.NextRemovalAttempts,
                    "Recovery does not remove the already-detached old middle twice");
                assert.Equal(0, oldMiddle.LiveNextListeners,
                    "Recovery does not reattach the mismatched old middle");
                assert.Equal(0, replacementMiddle.NextRemovalAttempts,
                    "The current middle is wired without an unnecessary removal");
                assert.Equal(1, replacementMiddle.LiveNextListeners,
                    "The current middle is subscribed exactly once");
                assert.Equal(2, oldTail.InnerRemovalAttempts,
                    "The later one-shot remover is retried once during suffix recovery");
                assert.Equal(0, first.LiveListeners, "The stale leaf is detached");
                assert.Equal(1, second.LiveListeners, "The replacement leaf is subscribed exactly once");

                second.Label = "c";
                assert.Equal("c", root.QuerySelector(".lbl").TextContent,
                    "The replacement leaf remains live after the deep mismatch recovery");
            }
            finally
            {
                GraphFlushCoordinator.BatchingEnabled = false;
                GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
                GraphFlushCoordinator.Reset();
            }
        }

        [Test]
        public static void TestThrowingListenerRemovalRetriesWithoutLosingRecovery(Assert assert)
        {
            var timer = new TestWindowTimer(true);
            TaskScheduler.Instance = new TaskScheduler(timer, 10, 10);
            GraphFlushCoordinator.Reset();
            GraphFlushCoordinator.BatchingEnabled = true;
            GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
            try
            {
                var first = NewState("a");
                var firstMid = new ChainTransientMid();
                firstMid.SetInner(first);
                firstMid.ThrowInnerRemoval = true;
                var host = new ChainTransientHost();
                host.Mid = firstMid;
                var root = Mount(
                    new UISkinableElement(Window.Instance.Document.CreateElement("div")),
                    host,
                    RazorChainGapTemplates.RazorChainTransient);

                var second = NewState("b");
                var secondMid = new ChainTransientMid();
                secondMid.SetInner(second);
                host.Mid = secondMid;
                assert.Equal(1, firstMid.InnerRemovalAttempts,
                    "The supported custom remover throws before releasing its listener");

                // Let the later settled flush retry cleanup; persistent failures need not be hidden.
                firstMid.ThrowInnerRemoval = false;
                timer.FlushMicrotasks();

                assert.Equal("b", root.QuerySelector(".lbl").TextContent,
                    "The notification still queues the replacement value");
                assert.Equal(2, firstMid.InnerRemovalAttempts,
                    "The retained failed handle is removed by the recovery pass");
                assert.Equal(0, first.LiveListeners, "The old leaf is detached");
                assert.Equal(1, second.LiveListeners, "The recovered chain reaches the new leaf");

                second.Label = "c";
                timer.FlushMicrotasks();
                assert.Equal("c", root.QuerySelector(".lbl").TextContent,
                    "The replacement remains live after removal recovery");
            }
            finally
            {
                GraphFlushCoordinator.BatchingEnabled = false;
                GraphFlushCoordinator.Mode = GraphFlushMode.Microtask;
                GraphFlushCoordinator.Reset();
                TaskScheduler.Instance = new TaskScheduler(new TestWindowTimer(), 10, 10);
            }
        }

        [Test]
        public static void TestRelationalOnNullableIntPropertyIsFalseOnNull(Assert assert)
        {
            var host = new ChainNullableHost();
            var root = Mount(
                new UISkinableElement(Window.Instance.Document.CreateElement("div")),
                host,
                RazorChainGapTemplates.RazorChainIfNullableInt);
            assert.IsTrue(!IsOn(root), "#283: @if (Model.Count <= 0) is closed while the int? is null");

            host.Count = 0;
            assert.IsTrue(IsOn(root), "0 opens it");

            host.Count = 5;
            assert.IsTrue(!IsOn(root), "5 closes it");

            host.Count = null;
            assert.IsTrue(!IsOn(root), "#283: back to null closes it");
        }
    }
}
