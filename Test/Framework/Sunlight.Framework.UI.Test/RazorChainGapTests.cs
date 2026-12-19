namespace Sunlight.Framework.UI.Test
{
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

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorChainControlInRows.skin.cshtml")]
        public static Skin DefaultSkin
        {
            get { return null; }
        }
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
    }
}
