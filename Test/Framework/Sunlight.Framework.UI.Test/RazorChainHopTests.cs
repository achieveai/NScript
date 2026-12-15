namespace Sunlight.Framework.UI.Test
{
    using System;
    using System.Collections.Generic;
    using System.Web.Html;
    using Sunlight.Framework.Observables;
    using Sunlight.Framework.UI.Attributes;
    using SunlightUnit;

    /// <summary>
    /// Observable leaf owner for issues #279 / #280. Implements INotifyPropertyChanged by hand
    /// so a test can count listener adds and removes.
    /// </summary>
    public class ChainState : INotifyPropertyChanged
    {
        private StringDictionary<Action<INotifyPropertyChanged, string>> handlers =
            new StringDictionary<Action<INotifyPropertyChanged, string>>();

        private string label;

        public int Adds;

        public int Removes;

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

        public int LiveListeners
        {
            get { return this.Adds - this.Removes; }
        }

        public void AddPropertyChangedListener(string propertyName, Action<INotifyPropertyChanged, string> callback)
        {
            this.Adds++;
            Action<INotifyPropertyChanged, string> cb;
            if (this.handlers.TryGetValue(propertyName, out cb) && cb != null)
                cb += callback;
            else
                cb = callback;
            this.handlers[propertyName] = cb;
        }

        public void RemovePropertyChangedListener(string propertyName, Action<INotifyPropertyChanged, string> callback)
        {
            this.Removes++;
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
    }
}
