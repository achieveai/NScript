namespace Sunlight.Framework.UI.Test
{
    using System;
    using System.Collections.Generic;
    using System.Web.Html;
    using Sunlight.Framework.Observables;
    using Sunlight.Framework.UI.Attributes;
    using Sunlight.Framework.UI.Helpers.BindingGraph;
    using SunlightUnit;

    /// <summary>
    /// Observable leaf owner for issues #279 / #280. Implements INotifyPropertyChanged by hand
    /// so a test can count listener adds and the Label callbacks actually attached.
    /// </summary>
    public class ChainState : INotifyPropertyChanged
    {
        private StringDictionary<Action<INotifyPropertyChanged, string>> handlers =
            new StringDictionary<Action<INotifyPropertyChanged, string>>();

        private StringDictionary<List<Action<INotifyPropertyChanged, string>>> attached =
            new StringDictionary<List<Action<INotifyPropertyChanged, string>>>();

        private string label;

        public int Adds;

        public string Label
        {
            get { return this.label; }
            set
            {
                this.label = value;
                Action<INotifyPropertyChanged, string> cb;
                if (this.handlers.TryGetValue("Label", out cb) && cb != null)
                    cb(this, "Label");
            }
        }

        /// <summary>
        /// Callbacks attached under "Label" and not yet detached from it; a remove under another
        /// property name, or of an unknown callback, does not count.
        /// </summary>
        public int LiveListeners
        {
            get
            {
                List<Action<INotifyPropertyChanged, string>> list;
                return this.attached.TryGetValue("Label", out list) ? list.Count : 0;
            }
        }

        public void AddPropertyChangedListener(string propertyName, Action<INotifyPropertyChanged, string> callback)
        {
            this.Adds++;
            List<Action<INotifyPropertyChanged, string>> list;
            if (!this.attached.TryGetValue(propertyName, out list))
            {
                list = new List<Action<INotifyPropertyChanged, string>>();
                this.attached[propertyName] = list;
            }
            list.Add(callback);
            Action<INotifyPropertyChanged, string> cb;
            if (this.handlers.TryGetValue(propertyName, out cb) && cb != null)
                cb += callback;
            else
                cb = callback;
            this.handlers[propertyName] = cb;
        }

        public void RemovePropertyChangedListener(string propertyName, Action<INotifyPropertyChanged, string> callback)
        {
            List<Action<INotifyPropertyChanged, string>> list;
            if (this.attached.TryGetValue(propertyName, out list)) list.Remove(callback);
            Action<INotifyPropertyChanged, string> cb;
            if (this.handlers.TryGetValue(propertyName, out cb))
                this.handlers[propertyName] = (Action<INotifyPropertyChanged, string>)Delegate.Remove(cb, callback);
        }
    }

    /// <summary>Plain (not observable) middle hop.</summary>
    public class ChainHolder
    {
        public ChainState State { get; set; }
    }

    /// <summary>Plain (not observable) skin model: the #279 shape.</summary>
    public class ChainRow
    {
        public ChainHolder Holder { get; set; }

        public TwoHopFired Fired { get; set; }
    }

    /// <summary>Plain model with rows, for the loop-variable chain.</summary>
    public class ChainRowList
    {
        public ObservableCollection<ChainRow> Rows { get; set; }
    }

    /// <summary>Observable model whose Holder getter throws unless Show is set: a closed-branch read.</summary>
    public class ChainGateHost : ObservableObject
    {
        private ChainHolder holder;

        public int HolderReads;

        [AutoFire] public bool Show { get; set; }

        [AutoFire] public bool Inner { get; set; }

        public string Tag { get; set; }

        private ChainHolder other;

        public int OtherReads;

        /// <summary>Second gated chain's hop; throws unless Inner is set.</summary>
        public ChainHolder Other
        {
            get
            {
                this.OtherReads++;
                if (!this.Inner) throw new Exception("Other read while its branch is closed");
                return this.other;
            }
        }

        public void SetOther(ChainHolder value)
        {
            this.other = value;
        }

        /// <summary>When set, reading Boom throws: a node that keeps failing every Flush.</summary>
        public bool BoomThrows;

        public int BoomReads;

        public string Boom
        {
            get
            {
                this.BoomReads++;
                if (this.BoomThrows) throw new Exception("boom getter");
                return "ok";
            }
        }

        public void RaiseBoom()
        {
            this.FirePropertyChanged("Boom");
        }

        public ChainHolder Holder
        {
            get
            {
                this.HolderReads++;
                if (!this.Show) throw new Exception("Holder read while the branch is closed");
                return this.holder;
            }
        }

        public void SetHolder(ChainHolder value)
        {
            this.holder = value;
        }
    }

    /// <summary>Plain model whose rows are observable: a retained row's chain across suspension.</summary>
    public class ChainFiredList
    {
        public ObservableCollection<TwoHopFired> Rows { get; set; }
    }

    /// <summary>Plain model read as the parent <c>Model</c> from inside a <c>@foreach</c> row.</summary>
    public class ChainParentHost
    {
        public ObservableCollection<ChainRow> Rows { get; set; }

        public ChainHolder Holder { get; set; }
    }

    /// <summary>
    /// Node whose Next is linked to Label (a Label change announces a Next change too) and is
    /// itself until a successor is set silently: the leaf owner and an earlier hop's owner are
    /// one object, and FirePropertyChanged passes "Label" to the linked Next listener.
    /// </summary>
    public class ChainLinkedNode : ObservableObject
    {
        private string label;
        private ChainLinkedNode next;

        public ChainLinkedNode()
        {
            this.AddLinkedProperty("Label", "Next");
        }

        public string Label
        {
            get { return this.label; }
            set
            {
                this.label = value;
                this.FirePropertyChanged("Label");
            }
        }

        public ChainLinkedNode Next
        {
            get { return this.next == null ? this : this.next; }
        }

        public void SetNextSilently(ChainLinkedNode value)
        {
            this.next = value;
        }
    }

    /// <summary>Plain root for the linked-dispatch chain.</summary>
    public class ChainLinkedRoot
    {
        public ChainLinkedNode Node { get; set; }
    }

    /// <summary>Plain model whose rows gate a chain whose Holder getter throws while closed.</summary>
    public class ChainGateRowList
    {
        public ObservableCollection<ChainGateHost> Rows { get; set; }
    }

    /// <summary>
    /// Sub-control that sets <see cref="DisposeTarget"/>'s Label, then runs <see cref="DisposeAction"/>,
    /// as it is disposed.
    /// </summary>
    public class ChainDisposeNotifier : RazorProbeControl
    {
        public static ChainState DisposeTarget;

        public static Action DisposeAction;

        public ChainDisposeNotifier(Element element)
            : base(element)
        {
        }

        protected override void InternalDispose()
        {
            if (DisposeTarget != null) DisposeTarget.Label = "disposed";
            if (DisposeAction != null) DisposeAction();
            base.InternalDispose();
        }
    }

    /// <summary>Plain model whose hop is named with a C# keyword, bound as <c>Model.@class</c>.</summary>
    public class ChainKeywordRow
    {
        public ChainHolder @class { get; set; }
    }

    /// <summary>Control whose skin binds <c>@Control.State.Label</c>: the #280 shape.</summary>
    public class ChainHopView : UISkinableElement
    {
        public ChainHopView(Element element) : base(element)
        {
        }

        [AutoFire] public ChainState State { get; set; }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainHopControl.skin.cshtml")]
        public static Skin DefaultSkin
        {
            get { return null; }
        }
    }

    /// <summary>Skin registration for the #279 / #280 fixture.</summary>
    public class RazorChainHopTemplates
    {
        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainHopModel.skin.cshtml")]
        public static Skin RazorChainHopModel
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainHopRows.skin.cshtml")]
        public static Skin RazorChainHopRows
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainHopGate.skin.cshtml")]
        public static Skin RazorChainHopGate
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainHopFiredRows.skin.cshtml")]
        public static Skin RazorChainHopFiredRows
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainHopParentRows.skin.cshtml")]
        public static Skin RazorChainHopParentRows
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainHopLinked.skin.cshtml")]
        public static Skin RazorChainHopLinked
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainHopKeyword.skin.cshtml")]
        public static Skin RazorChainHopKeyword
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainHopLinkedRoute.skin.cshtml")]
        public static Skin RazorChainHopLinkedRoute
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainHopGateRows.skin.cshtml")]
        public static Skin RazorChainHopGateRows
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainHopGateDispose.skin.cshtml")]
        public static Skin RazorChainHopGateDispose
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainHopNestedDispose.skin.cshtml")]
        public static Skin RazorChainHopNestedDispose
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainHopGateSetter.skin.cshtml")]
        public static Skin RazorChainHopGateSetter
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainHopNestedElseDispose.skin.cshtml")]
        public static Skin RazorChainHopNestedElseDispose
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainHopTwoGates.skin.cshtml")]
        public static Skin RazorChainHopTwoGates
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainHopDisposeThrowGate.skin.cshtml")]
        public static Skin RazorChainHopDisposeThrowGate
        {
            get { return null; }
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainHopBoom.skin.cshtml")]
        public static Skin RazorChainHopBoom
        {
            get { return null; }
        }
    }

    /// <summary>
    /// Issues #279 / #280: a chained binding must listen on every observable hop it can reach,
    /// even when the root (a plain model, the control) does not see the leaf change.
    /// </summary>
    [TestFixture]
    public class RazorChainHopTests
    {
        private static ChainState NewState(string label)
        {
            var state = new ChainState();
            state.Label = label;
            return state;
        }

        private static ChainRow NewRow(ChainState state)
        {
            var row = new ChainRow();
            row.Holder = new ChainHolder();
            row.Holder.State = state;
            return row;
        }

        private static Element MountModel(object model, Skin skin)
        {
            var element = Window.Instance.Document.CreateElement("div");
            var control = new UISkinableElement(element);
            control.DataContext = model;
            control.Skin = skin;
            control.Activate();
            return element;
        }

        private static string Text(Element root, string selector)
        {
            var element = root.QuerySelector(selector);
            return element == null ? "<missing>" : element.TextContent;
        }

        [Test]
        public static void TestModelChainThroughPlainModelFollowsTheLeaf(Assert assert)
        {
            var state = NewState("a");
            var root = MountModel(NewRow(state), RazorChainHopTemplates.RazorChainHopModel);
            assert.Equal("a", Text(root, "[data-test=label]"), "@Model.Holder.State.Label renders at mount");

            state.Label = "b";
            assert.Equal("b", Text(root, "[data-test=label]"),
                "#279: a Label change on observable State renders through a plain model and holder");
        }

        [Test]
        public static void TestSubControlChainThroughPlainModelFollowsTheObservableHop(Assert assert)
        {
            var row = NewRow(NewState("a"));
            var first = new TwoHopProbeVm();
            first.Text = "first";
            row.Fired = new TwoHopFired();
            row.Fired.B = first;
            var root = MountModel(row, RazorChainHopTemplates.RazorChainHopModel);
            assert.Equal("first", Text(root, "[data-test=kid] [data-test=kid-text]"),
                "DataContext=@Model.Fired.B binds the kid at mount");

            var second = new TwoHopProbeVm();
            second.Text = "second";
            row.Fired.B = second;
            assert.Equal("second", Text(root, "[data-test=kid] [data-test=kid-text]"),
                "#279: replacing B on observable Fired rebinds the kid through a plain model");
        }

        [Test]
        public static void TestControlChainFollowsTheLeaf(Assert assert)
        {
            var element = Window.Instance.Document.CreateElement("div");
            var view = new ChainHopView(element);
            view.DataContext = new object();
            view.Skin = ChainHopView.DefaultSkin;
            view.Activate();

            var state = NewState("a");
            view.State = state;
            assert.Equal("a", Text(element, "[data-test=label]"), "Setting Control.State renders its Label");

            state.Label = "b";
            assert.Equal("b", Text(element, "[data-test=label]"),
                "#280: a Label change on observable Control.State renders");

            view.State = NewState("c");
            assert.Equal("c", Text(element, "[data-test=label]"), "Replacing Control.State still renders");

            var replacement = view.State;
            replacement.Label = "d";
            assert.Equal("d", Text(element, "[data-test=label]"),
                "The Label listener moved to the new Control.State");
            assert.Equal(0, state.LiveListeners, "The replaced State keeps no listener");
        }

        [Test]
        public static void TestLoopVariableChainThroughPlainItemFollowsTheLeaf(Assert assert)
        {
            var state = NewState("a");
            var list = new ChainRowList();
            list.Rows = new ObservableCollection<ChainRow>();
            list.Rows.Add(NewRow(state));
            var root = MountModel(list, RazorChainHopTemplates.RazorChainHopRows);
            assert.Equal("a", Text(root, ".row"), "@r.Holder.State.Label renders at mount");

            state.Label = "b";
            assert.Equal("b", Text(root, ".row"),
                "#279: a Label change renders through a plain loop item and holder");
        }

        [Test]
        public static void TestSharedLeafAcrossRowsRendersOnceWithoutRewiring(Assert assert)
        {
            const int rowCount = 5;
            const int changes = 3;
            var state = NewState("v0");
            var list = new ChainRowList();
            list.Rows = new ObservableCollection<ChainRow>();
            for (int i = 0; i < rowCount; i++)
                list.Rows.Add(NewRow(state));
            var root = MountModel(list, RazorChainHopTemplates.RazorChainHopRows);

            assert.Equal(rowCount, state.LiveListeners, "Each row listens on the shared State once");
            int addsAtMount = state.Adds;

            for (int k = 1; k <= changes; k++)
                state.Label = "v" + k;

            var rows = root.QuerySelectorAll(".row");
            int current = 0;
            for (int i = 0; i < rows.Length; i++)
                if (((Element)rows[i]).TextContent == "v" + changes) current++;
            assert.Equal(rowCount, current, "Every row shows the latest Label");
            assert.Equal(rowCount, state.LiveListeners, "Leaf changes leave one listener per row");
            assert.Equal(addsAtMount, state.Adds, "A leaf change does not unhook and re-hook the rows");
        }

        [Test]
        public static void TestSharedLeafListenersAreReleasedOnRowRemovalAndDispose(Assert assert)
        {
            const int rowCount = 3;
            var state = NewState("v");
            var list = new ChainRowList();
            list.Rows = new ObservableCollection<ChainRow>();
            for (int i = 0; i < rowCount; i++)
                list.Rows.Add(NewRow(state));
            var control = MountControl(list, RazorChainHopTemplates.RazorChainHopRows);
            assert.Equal(rowCount, state.LiveListeners, "One listener per row at mount");

            list.Rows.Remove(list.Rows[0]);
            assert.Equal(rowCount - 1, state.LiveListeners, "Removing a row releases its leaf listener");

            control.Dispose();
            assert.Equal(0, state.LiveListeners, "Disposing the host releases every row's leaf listener");
        }

        [Test]
        public static void TestParentModelChainInsideForeachFollowsTheLeaf(Assert assert)
        {
            var state = NewState("a");
            var host = new ChainParentHost();
            host.Holder = new ChainHolder();
            host.Holder.State = state;
            host.Rows = new ObservableCollection<ChainRow>();
            host.Rows.Add(new ChainRow());
            host.Rows.Add(new ChainRow());
            var root = MountModel(host, RazorChainHopTemplates.RazorChainHopParentRows);
            assert.Equal("a|a", RowTexts(root), "Parent @Model.Holder.State.Label renders in every row");

            state.Label = "b";
            assert.Equal("b|b", RowTexts(root), "A parent-model leaf change reaches every row");
        }

        [Test]
        public static void TestSilentMiddleHopSwapRewiresOnTheOldLeafsNextChange(Assert assert)
        {
            var first = NewState("first");
            var row = NewRow(first);
            var root = MountModel(row, RazorChainHopTemplates.RazorChainHopModel);

            // Holder is plain: replacing its State raises nothing.
            var second = NewState("second");
            row.Holder.State = second;
            first.Label = "stale";
            assert.Equal("second", Text(root, "[data-test=label]"),
                "The old leaf's change re-reads the chain and finds the new State");

            second.Label = "fresh";
            assert.Equal("fresh", Text(root, "[data-test=label]"),
                "The listener moved to the new State, so its change renders");
            assert.Equal(0, first.LiveListeners, "The old State keeps no listener");
        }

        [Test]
        public static void TestLinkedPropertyDispatchRewiresWhenTheLeafOwnerMoves(Assert assert)
        {
            var node = new ChainLinkedNode();
            node.Label = "a";
            var root = new ChainLinkedRoot();
            root.Node = node;
            var element = MountModel(root, RazorChainHopTemplates.RazorChainHopLinked);
            assert.Equal("a", Text(element, "[data-test=linked]"), "Node.Next is Node itself at mount");

            var other = new ChainLinkedNode();
            other.Label = "o";
            node.SetNextSilently(other);
            node.Label = "b";
            assert.Equal("o", Text(element, "[data-test=linked]"),
                "A Label change (linked to Next) re-reads Next");

            other.Label = "p";
            assert.Equal("p", Text(element, "[data-test=linked]"),
                "The leaf listener moved to the new Next");
        }

        [Test]
        public static void TestRetainedRowResumesOnTheReplacedHop(Assert assert)
        {
            var first = new TwoHopProbeVm();
            first.Text = "first";
            var fired = new TwoHopFired();
            fired.B = first;
            var list = new ChainFiredList();
            list.Rows = new ObservableCollection<TwoHopFired>();
            list.Rows.Add(fired);
            var control = MountControl(list, RazorChainHopTemplates.RazorChainHopFiredRows);
            assert.Equal("first", RowTexts(control.Element), "@r.B.Text renders at mount");

            control.Deactivate();
            var second = new TwoHopProbeVm();
            second.Text = "second";
            fired.B = second;
            control.Activate();
            assert.Equal("second", RowTexts(control.Element), "The row resumes on the replaced B");

            second.Text = "third";
            assert.Equal("third", RowTexts(control.Element),
                "The resumed row listens on the replaced B, not the old one");
        }

        [Test]
        public static void TestClosedBranchChainIsWiredOnlyWhileOpen(Assert assert)
        {
            var state = NewState("a");
            var holder = new ChainHolder();
            holder.State = state;
            var host = new ChainGateHost();
            host.SetHolder(holder);

            UISkinableElement control = null;
            string mountError = null;
            try
            {
                control = MountControl(host, RazorChainHopTemplates.RazorChainHopGate);
            }
            catch (Exception ex)
            {
                mountError = ex.Message;
            }
            assert.Equal(null, mountError, "Mounting with the branch closed does not run its getters");
            assert.Equal(0, host.HolderReads, "No Holder read while the branch is closed");
            if (control == null) return;

            host.Show = true;
            assert.Equal("a", Text(control.Element, ".gated"), "Opening the branch renders the chain");
            assert.Equal(1, state.LiveListeners, "Opening the branch wires the chain to the leaf");

            state.Label = "b";
            assert.Equal("b", Text(control.Element, ".gated"), "A leaf change renders while open");

            host.Show = false;
            assert.Equal(0, state.LiveListeners, "Closing the branch unwires the chain");
        }

        [Test]
        public static void TestChainThroughKeywordNamedHopFollowsTheLeaf(Assert assert)
        {
            // The chain's owner getters are built from C# text: "Model.class" does not parse, so
            // the keyword segment must keep its "@" ("Model.@class").
            var state = NewState("a");
            var row = new ChainKeywordRow();
            row.@class = new ChainHolder();
            row.@class.State = state;
            var root = MountModel(row, RazorChainHopTemplates.RazorChainHopKeyword);
            assert.Equal("a", Text(root, "[data-test=kw]"), "@(Model.@class.State.Label) renders");

            state.Label = "b";
            assert.Equal("b", Text(root, "[data-test=kw]"), "A leaf change renders through a keyword hop");
        }

        [Test]
        public static void TestLinkedDispatchMovesAnEarlierHopWhenTheLeafOwnerStays(Assert assert)
        {
            // @Model.Node.Next.Next.Label: owners are a (Next), a.Next (Next), a.Next.Next (Label).
            var a = new ChainLinkedNode();
            a.Label = "a";
            var root = new ChainLinkedRoot();
            root.Node = a;
            var element = MountModel(root, RazorChainHopTemplates.RazorChainHopLinkedRoute);
            assert.Equal("a", Text(element, "[data-test=route]"), "Every Next is a itself at mount");

            // a -> b -> a: the middle owner moves to b, the leaf owner is still a.
            var b = new ChainLinkedNode();
            b.Label = "b";
            a.SetNextSilently(b);
            b.SetNextSilently(a);
            a.Label = "x";
            assert.Equal("x", Text(element, "[data-test=route]"), "The leaf owner a renders its new Label");

            // b -> c: only a listener on b (the middle owner now) hears this.
            var c = new ChainLinkedNode();
            c.Label = "c";
            b.SetNextSilently(c);
            b.Label = "q";
            assert.Equal("c", Text(element, "[data-test=route]"),
                "The linked Next notification on a moved the middle listener to b");
        }

        [Test]
        public static void TestRetainedRowResumesWithoutReadingABranchThatClosedWhileInactive(Assert assert)
        {
            var state = NewState("a");
            var holder = new ChainHolder();
            holder.State = state;
            var row = new ChainGateHost();
            row.SetHolder(holder);
            row.Show = true;
            var list = new ChainGateRowList();
            list.Rows = new ObservableCollection<ChainGateHost>();
            list.Rows.Add(row);
            var control = MountControl(list, RazorChainHopTemplates.RazorChainHopGateRows);
            assert.Equal("a", RowTexts(control.Element), "The open branch renders the chain");

            control.Deactivate();
            row.Show = false;
            int reads = row.HolderReads;
            string resumeError = null;
            try
            {
                control.Activate();
            }
            catch (Exception ex)
            {
                resumeError = ex.Message;
            }
            assert.Equal(null, resumeError, "Resuming does not run the closed branch's getters");
            assert.Equal(reads, row.HolderReads, "No Holder read while resuming into a closed branch");
            assert.Equal("", RowTexts(control.Element), "The branch closed on resume");
            assert.Equal(0, state.LiveListeners, "The closed branch keeps no leaf listener");

            row.Show = true;
            state.Label = "b";
            assert.Equal("b", RowTexts(control.Element), "Reopening wires the chain again");
        }

        [Test]
        public static void TestClosingBranchUnwiresItsChainBeforeDisposingSubControls(Assert assert)
        {
            var state = NewState("a");
            var holder = new ChainHolder();
            holder.State = state;
            var host = new ChainGateHost();
            host.SetHolder(holder);
            host.Show = true;
            var control = MountControl(host, RazorChainHopTemplates.RazorChainHopGateDispose);
            assert.Equal("a", Text(control.Element, ".gated"), "The open branch renders the chain");

            int reads = host.HolderReads;
            string closeError = null;
            ChainDisposeNotifier.DisposeTarget = state;
            try
            {
                host.Show = false;
            }
            catch (Exception ex)
            {
                closeError = ex.Message;
            }
            finally
            {
                ChainDisposeNotifier.DisposeTarget = null;
            }
            assert.Equal("disposed", state.Label, "The sub-control notified the leaf while disposing");
            assert.Equal(null, closeError, "Closing does not run the branch's getters");
            assert.Equal(reads, host.HolderReads, "No Holder read while the branch closes");
            assert.Equal("<missing>", Text(control.Element, ".gated"), "The branch is gone");
            assert.Equal(0, state.LiveListeners, "The closed branch keeps no leaf listener");
        }

        [Test]
        public static void TestNotificationInFlightSkipsAChainUnwiredByAClosingBranch(Assert assert)
        {
            var state = NewState("a");
            var holder = new ChainHolder();
            holder.State = state;
            var host = new ChainGateHost();
            host.SetHolder(holder);
            host.Show = true;
            // Attached before mount, so it runs before the chain's listener: it closes the branch
            // while the same Label notification is still on its way to the chain.
            state.AddPropertyChangedListener("Label", delegate(INotifyPropertyChanged sender, string prop)
            {
                if (state.Label == "close") host.Show = false;
            });
            var control = MountControl(host, RazorChainHopTemplates.RazorChainHopGate);
            assert.Equal("a", Text(control.Element, ".gated"), "The open branch renders the chain");

            int reads = host.HolderReads;
            string closeError = null;
            try
            {
                state.Label = "close";
            }
            catch (Exception ex)
            {
                closeError = ex.Message;
            }
            assert.Equal(null, closeError, "The in-flight notification does not reach the closed branch");
            assert.Equal(reads, host.HolderReads, "No Holder read after the branch closed");
            assert.Equal("<missing>", Text(control.Element, ".gated"), "The branch is gone");
            assert.Equal(1, state.LiveListeners, "Only the test's own listener is left");
        }

        [Test]
        public static void TestClosingOuterBranchUnwiresNestedChainsBeforeDisposingSubControls(Assert assert)
        {
            var state = NewState("a");
            var holder = new ChainHolder();
            holder.State = state;
            var host = new ChainGateHost();
            host.SetHolder(holder);
            host.Show = true;
            host.Inner = true;
            var control = MountControl(host, RazorChainHopTemplates.RazorChainHopNestedDispose);
            assert.Equal("a", Text(control.Element, ".gated"), "The nested branch renders the chain");

            int reads = host.HolderReads;
            string closeError = null;
            ChainDisposeNotifier.DisposeTarget = state;
            try
            {
                host.Show = false;
            }
            catch (Exception ex)
            {
                closeError = ex.Message;
            }
            finally
            {
                ChainDisposeNotifier.DisposeTarget = null;
            }
            assert.Equal("disposed", state.Label, "The outer sub-control notified the leaf while disposing");
            assert.Equal(null, closeError, "Closing the outer branch does not run the nested chain's getters");
            assert.Equal(reads, host.HolderReads, "No Holder read while the outer branch closes");
            assert.Equal("<missing>", Text(control.Element, ".gated"), "The nested branch is gone");
            assert.Equal(0, state.LiveListeners, "The nested chain keeps no leaf listener");
        }

        [Test]
        public static void TestOpenBranchDataContextSwapRendersALeafChangedByASetter(Assert assert)
        {
            var first = new ChainGateHost();
            var firstHolder = new ChainHolder();
            firstHolder.State = NewState("one");
            first.SetHolder(firstHolder);
            first.Show = true;
            first.Tag = "one";
            var control = MountControl(first, RazorChainHopTemplates.RazorChainHopGateSetter);
            assert.Equal("one", Text(control.Element, ".gated"), "The open branch renders the chain");

            var secondState = NewState("fresh");
            var second = new ChainGateHost();
            var secondHolder = new ChainHolder();
            secondHolder.State = secondState;
            second.SetHolder(secondHolder);
            second.Show = true;
            second.Tag = "two";
            // The probe's Text setter runs after the label was read in the same flush.
            RazorProbeControl.TextChangedForTest = delegate(RazorProbeControl probe)
            {
                if (probe.Text == "two") secondState.Label = "set";
            };
            try
            {
                control.DataContext = second;
            }
            finally
            {
                RazorProbeControl.TextChangedForTest = null;
            }
            assert.Equal("set", Text(control.Element, ".gated"),
                "The label shows the leaf the setter changed during the swap");
            assert.Equal(1, secondState.LiveListeners, "The new leaf is wired once");
            assert.Equal(0, firstHolder.State.LiveListeners, "The old leaf keeps no listener");

            secondState.Label = "later";
            assert.Equal("later", Text(control.Element, ".gated"), "Later leaf changes render");
        }

        [Test]
        public static void TestLiveListenersCountsOnlyListenersKeyedToLabel(Assert assert)
        {
            var state = NewState("a");
            Action<INotifyPropertyChanged, string> callback = delegate(INotifyPropertyChanged s, string p) { };
            state.AddPropertyChangedListener("Label", callback);
            state.RemovePropertyChangedListener("Other", callback);
            assert.Equal(1, state.LiveListeners, "A remove under the wrong property keeps the Label listener");
            state.RemovePropertyChangedListener("Label", callback);
            assert.Equal(0, state.LiveListeners, "A remove under Label detaches it");
        }

        [Test]
        public static void TestClosingOuterBranchUnwiresANestedElseChainBeforeDisposingSubControls(Assert assert)
        {
            var state = NewState("a");
            var holder = new ChainHolder();
            holder.State = state;
            var host = new ChainGateHost();
            host.SetHolder(holder);
            host.Show = true;
            host.Inner = false;
            var control = MountControl(host, RazorChainHopTemplates.RazorChainHopNestedElseDispose);
            assert.Equal("a", Text(control.Element, ".gated"), "The nested @else renders the chain");
            assert.Equal(1, state.LiveListeners, "The nested @else chain listens on the leaf before the close");

            int reads = host.HolderReads;
            string closeError = null;
            ChainDisposeNotifier.DisposeTarget = state;
            try
            {
                host.Show = false;
            }
            catch (Exception ex)
            {
                closeError = ex.Message;
            }
            finally
            {
                ChainDisposeNotifier.DisposeTarget = null;
            }
            assert.Equal("disposed", state.Label, "The outer sub-control notified the leaf while disposing");
            assert.Equal(null, closeError, "Closing the outer branch does not run the @else chain's getters");
            assert.Equal(reads, host.HolderReads, "No Holder read while the outer branch closes");
            assert.Equal(0, state.LiveListeners, "The nested @else chain keeps no leaf listener");
        }

        [Test]
        public static void TestSetterThatClosesTheBranchDuringASwapLeavesItsChainUnwired(Assert assert)
        {
            var first = new ChainGateHost();
            var firstHolder = new ChainHolder();
            firstHolder.State = NewState("one");
            first.SetHolder(firstHolder);
            first.Show = true;
            first.Tag = "one";
            var control = MountControl(first, RazorChainHopTemplates.RazorChainHopGateSetter);
            assert.Equal("one", Text(control.Element, ".gated"), "The open branch renders the chain");

            var secondState = NewState("two");
            var second = new ChainGateHost();
            var secondHolder = new ChainHolder();
            secondHolder.State = secondState;
            second.SetHolder(secondHolder);
            second.Show = true;
            second.Tag = "close";
            // The probe's Text setter closes the branch in the same flush that swapped the model.
            RazorProbeControl.TextChangedForTest = delegate(RazorProbeControl probe)
            {
                if (probe.Text == "close") second.Show = false;
            };
            string swapError = null;
            try
            {
                control.DataContext = second;
            }
            catch (Exception ex)
            {
                swapError = ex.Message;
            }
            finally
            {
                RazorProbeControl.TextChangedForTest = null;
            }
            assert.Equal(null, swapError, "Wiring waits until the closed gate is re-evaluated");
            assert.Equal("<missing>", Text(control.Element, ".gated"), "The branch closed");
            assert.Equal(0, secondState.LiveListeners, "The closed branch's chain stays unwired");
            assert.Equal(0, firstHolder.State.LiveListeners, "The old leaf keeps no listener");
        }

        private static ChainGateHost NewTwoGateHost(ChainState label, ChainState other, string tag)
        {
            var host = new ChainGateHost();
            var holder = new ChainHolder();
            holder.State = label;
            host.SetHolder(holder);
            var otherHolder = new ChainHolder();
            otherHolder.State = other;
            host.SetOther(otherHolder);
            host.Show = true;
            host.Inner = true;
            host.Tag = tag;
            return host;
        }

        [Test]
        public static void TestDataContextSwapWiresEveryPendingChainInTheGraph(Assert assert)
        {
            var oldLabel = NewState("one");
            var oldOther = NewState("uno");
            var control = MountControl(NewTwoGateHost(oldLabel, oldOther, "one"),
                RazorChainHopTemplates.RazorChainHopTwoGates);
            assert.Equal("one|uno", Text(control.Element, ".gated") + "|" + Text(control.Element, ".other"),
                "Both gated chains render at mount");

            var label = NewState("two");
            var other = NewState("dos");
            control.DataContext = NewTwoGateHost(label, other, "two");
            assert.Equal(1, label.LiveListeners, "The first pending chain is wired");
            assert.Equal(1, other.LiveListeners, "The second pending chain is wired");
            assert.Equal(0, oldLabel.LiveListeners + oldOther.LiveListeners, "The old leaves keep no listener");

            label.Label = "two!";
            other.Label = "dos!";
            assert.Equal("two!|dos!", Text(control.Element, ".gated") + "|" + Text(control.Element, ".other"),
                "Both new leaves render their changes");
        }

        [Test]
        public static void TestCascadingClosesDuringASwapLeaveBothChainsUnwired(Assert assert)
        {
            var control = MountControl(NewTwoGateHost(NewState("one"), NewState("uno"), "one"),
                RazorChainHopTemplates.RazorChainHopTwoGates);

            var label = NewState("two");
            var other = NewState("dos");
            var second = NewTwoGateHost(label, other, "close");
            // Stage 1: the probe's setter closes the Show branch. Stage 2: that branch's teardown
            // disposes the notifier, which closes the Inner branch, a gate the pass already
            // visited: one more pass must run before the graph settles.
            RazorProbeControl.TextChangedForTest = delegate(RazorProbeControl probe)
            {
                if (probe.Text == "close") second.Show = false;
            };
            ChainDisposeNotifier.DisposeAction = delegate { second.Inner = false; };
            string swapError = null;
            try
            {
                control.DataContext = second;
            }
            catch (Exception ex)
            {
                swapError = ex.Message;
            }
            finally
            {
                RazorProbeControl.TextChangedForTest = null;
                ChainDisposeNotifier.DisposeAction = null;
            }
            assert.Equal(null, swapError, "Neither closed branch's getters run");
            assert.Equal("<missing>|<missing>", Text(control.Element, ".gated") + "|" + Text(control.Element, ".other"),
                "Both branches closed");
            assert.Equal(0, label.LiveListeners, "The first closed chain stays unwired");
            assert.Equal(0, other.LiveListeners, "The second closed chain stays unwired");
        }

        [Test]
        public static void TestFailedSwapRetriesWiringOnceTheGatesReEvaluate(Assert assert)
        {
            var control = MountControl(NewTwoGateHost(NewState("one"), NewState("uno"), "one"),
                RazorChainHopTemplates.RazorChainHopTwoGates);

            var label = NewState("two");
            var other = NewState("dos");
            RazorProbeControl.TextChangedForTest = delegate(RazorProbeControl probe)
            {
                if (probe.Text == "boom") throw new Exception("setter boom");
            };
            string swapError = null;
            try
            {
                control.DataContext = NewTwoGateHost(label, other, "boom");
            }
            catch (Exception ex)
            {
                swapError = ex.Message;
            }
            finally
            {
                RazorProbeControl.TextChangedForTest = null;
            }
            assert.IsTrue(swapError != null && swapError.IndexOf("setter boom") >= 0,
                "The setter's error leaves the swap's flush");

            // The failed flush scheduled a retry; run it now instead of on the next task.
            GraphFlushCoordinator.FlushNow();
            assert.Equal(1, label.LiveListeners, "The retry wires the first open chain");
            assert.Equal(1, other.LiveListeners, "The retry wires the second open chain");

            label.Label = "two!";
            other.Label = "dos!";
            assert.Equal("two!|dos!", Text(control.Element, ".gated") + "|" + Text(control.Element, ".other"),
                "Leaf changes render after the retry");
        }

        [Test]
        public static void TestRetryAfterAThrowingTeardownDoesNotWireTheUnrenderedElse(Assert assert)
        {
            var first = NewTwoGateHost(NewState("one"), NewState("uno"), "dispose-boom-chain");
            var control = MountControl(first, RazorChainHopTemplates.RazorChainHopDisposeThrowGate);
            assert.Equal("one", Text(control.Element, ".gated"), "The @if side renders at mount");

            var label = NewState("two");
            var other = NewState("dos");
            var second = NewTwoGateHost(label, other, "two");
            second.Show = false;
            int throwsLeft = FuDisposeThrowControl.DisposeThrowsLeft;
            FuDisposeThrowControl.DisposeThrowsLeft = 1;
            string swapError = null;
            try
            {
                control.DataContext = second;
            }
            catch (Exception ex)
            {
                swapError = ex.Message;
            }
            finally
            {
                FuDisposeThrowControl.DisposeThrowsLeft = throwsLeft;
            }
            assert.IsTrue(swapError != null && swapError.IndexOf("dispose boom") >= 0,
                "The @if side's teardown throws while the gate closes");

            GraphFlushCoordinator.FlushNow();
            // A retry that saw the half-switched @if side as live would read Holder (Show is false);
            // the coordinator only logs that throw, so count the reads.
            assert.Equal(0, second.HolderReads, "The retry does not read the closed @if side's getters");
            assert.Equal("<missing>", Text(control.Element, ".other"), "The @else side was never rendered");
            assert.Equal(0, other.LiveListeners, "The retry does not wire the unrendered @else chain");
            assert.Equal(0, label.LiveListeners, "The closed @if chain stays unwired");
        }

        [Test]
        public static void TestFailedCloseDoesNotDirtyUnrenderedElse(Assert assert)
        {
            var first = NewTwoGateHost(NewState("one"), NewState("uno"), "dispose-boom-chain");
            var control = MountControl(first, RazorChainHopTemplates.RazorChainHopDisposeThrowGate);
            assert.Equal("one", Text(control.Element, ".gated"), "The @if side renders at mount");

            var label = NewState("two");
            var other = NewState("dos");
            var second = NewTwoGateHost(label, other, "two");
            second.Show = false;
            second.Inner = false;
            int throwsLeft = FuDisposeThrowControl.DisposeThrowsLeft;
            try
            {
                FuDisposeThrowControl.DisposeThrowsLeft = 1;
                string closeError = null;
                try
                {
                    control.DataContext = second;
                }
                catch (Exception ex)
                {
                    closeError = ex.Message;
                }
                finally
                {
                    // The next swap retries the failed side's Dispose; let that retry recover.
                    FuDisposeThrowControl.DisposeThrowsLeft = 0;
                }
                assert.IsTrue(closeError != null && closeError.IndexOf("dispose boom") >= 0,
                    "The @if teardown fails before the @else side is inserted");
                int readsAfterFailedClose = second.OtherReads;

                string notificationError = null;
                try
                {
                    second.RaiseBoom();
                }
                catch (Exception ex)
                {
                    notificationError = ex.Message;
                }
                assert.Equal(null, notificationError,
                    "An independent notification does not throw by reading the unrendered @else getter");
                assert.Equal(readsAfterFailedClose, second.OtherReads,
                    "The failed close leaves zero @else reads for an independent notification");
                assert.Equal("<missing>", Text(control.Element, ".other"),
                    "The failed close still has no rendered @else branch");
                assert.Equal(0, other.LiveListeners,
                    "The independent notification does not wire the unrendered @else chain");

                second.Inner = true;
                second.Show = true;
                second.Show = false;
                assert.Equal("dos", Text(control.Element, ".other"),
                    "A later successful transition renders the @else side");
                assert.Equal(1, other.LiveListeners,
                    "The successfully rendered @else side wires its current leaf exactly once");
                assert.Equal(0, label.LiveListeners,
                    "The successfully rendered @else side leaves the @if leaf detached");
                other.Label = "tres";
                assert.Equal("tres", Text(control.Element, ".other"),
                    "The successfully recovered @else side remains live");
            }
            finally
            {
                // Recovery setters may throw too; never leak the disabled budget to another test.
                FuDisposeThrowControl.DisposeThrowsLeft = throwsLeft;
            }
        }

        [Test]
        public static void TestANodeThatKeepsThrowingGetsOneRetryUntilAFlushSettles(Assert assert)
        {
            var first = NewTwoGateHost(NewState("one"), NewState("uno"), "one");
            var control = MountControl(first, RazorChainHopTemplates.RazorChainHopBoom);

            var label = NewState("two");
            var second = NewTwoGateHost(label, NewState("dos"), "two");
            second.BoomThrows = true;
            string swapError = null;
            try
            {
                control.DataContext = second;
            }
            catch (Exception ex)
            {
                swapError = ex.Message;
            }
            assert.IsTrue(swapError != null && swapError.IndexOf("boom getter") >= 0, "The swap's flush throws");

            // The test timer runs the scheduled retry inline; FlushNow runs it when it is queued.
            GraphFlushCoordinator.FlushNow();
            assert.Equal(2, second.BoomReads, "The swap's read plus exactly one retry");
            GraphFlushCoordinator.FlushNow();
            assert.Equal(2, second.BoomReads, "The failed retry scheduled no further retry");
            assert.Equal(0, label.LiveListeners, "No flush settled, so the gated chain is still unwired");

            second.BoomThrows = false;
            second.RaiseBoom();
            assert.Equal("ok", Text(control.Element, ".boom"), "A later change settles the flush");
            assert.Equal(1, label.LiveListeners, "The settled flush wires the pending chain");

            var third = NewTwoGateHost(NewState("three"), NewState("tres"), "three");
            third.BoomThrows = true;
            try
            {
                control.DataContext = third;
            }
            catch (Exception)
            {
            }
            GraphFlushCoordinator.FlushNow();
            assert.Equal(2, third.BoomReads, "After a settled flush, a new failure gets its retry again");
        }

        private static UISkinableElement MountControl(object model, Skin skin)
        {
            var element = Window.Instance.Document.CreateElement("div");
            var control = new UISkinableElement(element);
            control.DataContext = model;
            control.Skin = skin;
            control.Activate();
            return control;
        }

        private static string RowTexts(Element root)
        {
            var rows = root.QuerySelectorAll(".row");
            string text = "";
            for (int i = 0; i < rows.Length; i++)
                text += (i == 0 ? "" : "|") + ((Element)rows[i]).TextContent;
            return text;
        }
    }
}
