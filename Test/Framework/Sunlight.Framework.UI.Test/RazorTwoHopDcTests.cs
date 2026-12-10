namespace Sunlight.Framework.UI.Test
{
    using System.Web.Html;
    using Sunlight.Framework.Observables;
    using Sunlight.Framework.UI.Attributes;
    using SunlightUnit;

    /// <summary>Kid view model for issue #184.</summary>
    public class TwoHopProbeVm : ObservableObject
    {
        [AutoFire] public string Text { get; set; }

        public int Hits { get; set; }

        public void Hit(Element elem, ElementEvent evt)
        {
            this.Hits++;
        }
    }

    /// <summary>Middle hop whose B is a plain property.</summary>
    public class TwoHopMiddle : ObservableObject
    {
        public TwoHopProbeVm B { get; set; }
    }

    /// <summary>Middle hop whose B raises PropertyChanged.</summary>
    public class TwoHopFired : ObservableObject
    {
        [AutoFire] public TwoHopProbeVm B { get; set; }
    }

    /// <summary>Parent view model for issue #184.</summary>
    public class TwoHopOuter : ObservableObject
    {
        public TwoHopMiddle A { get; set; }

        public TwoHopFired F { get; set; }

        [AutoFire] public TwoHopFired H { get; set; }

        public ObservableCollection<TwoHopOuter> Rows { get; set; }

        public TwoHopProbeVm AB
        {
            get { return this.A == null ? null : this.A.B; }
        }
    }

    /// <summary>Sub-control whose DataContext is bound through two hops.</summary>
    public class TwoHopKidView : UISkinableElement
    {
        public TwoHopKidView(Element element) : base(element)
        {
        }

        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorTwoHopKid.skin.cshtml")]
        public static Skin DefaultSkin
        {
            get { return null; }
        }
    }

    /// <summary>Skin registration for the issue #184 fixture.</summary>
    public class RazorTwoHopDcTemplates
    {
        [Skin("Sunlight.Framework.UI.Test.RazorTemplates.RazorTwoHopDc.skin.cshtml")]
        public static Skin RazorTwoHopDc
        {
            get { return null; }
        }
    }

    /// <summary>
    /// Issue #184: a sub-control DataContext="@Model.A.B" (two hops) must bind to A.B, follow
    /// changes on every hop and stay null-safe, like a chained text binding.
    /// </summary>
    [TestFixture]
    public class RazorTwoHopDcTests
    {
        private static TwoHopOuter NewOuter(TwoHopProbeVm probe)
        {
            var outer = new TwoHopOuter();
            outer.A = new TwoHopMiddle();
            outer.A.B = probe;
            outer.F = new TwoHopFired();
            outer.F.B = probe;
            outer.H = new TwoHopFired();
            outer.H.B = probe;
            outer.Rows = new ObservableCollection<TwoHopOuter>();
            return outer;
        }

        private static Element Mount(TwoHopOuter outer)
        {
            var element = Window.Instance.Document.CreateElement("div");
            var control = new UISkinableElement(element);
            control.DataContext = outer;
            control.Skin = RazorTwoHopDcTemplates.RazorTwoHopDc;
            control.Activate();
            return element;
        }

        private static string KidText(Element root, string slot)
        {
            var span = root.QuerySelector("[data-test=" + slot + "] [data-test=kid-text]");
            return span == null ? "<missing>" : span.TextContent;
        }

        [Test]
        public static void TestTwoHopDataContextBindsLikeOneHop(Assert assert)
        {
            var probe = new TwoHopProbeVm();
            probe.Text = "inner";
            var root = Mount(NewOuter(probe));

            assert.Equal("inner", KidText(root, "two-plain"), "Model.A.B with a plain B binds the kid");
            assert.Equal("inner", KidText(root, "two-fired"), "Model.F.B with an [AutoFire] B binds the kid");
            assert.Equal("inner", KidText(root, "one"), "Model.AB (one hop) binds the kid");
            assert.Equal("inner", KidText(root, "two-root-fired"), "Model.H.B binds the kid");

            root.QuerySelector("[data-test=two-plain] [data-test=kid-hit]").Click();
            assert.Equal(1, probe.Hits, "A two-hop kid's onclick reaches A.B");

            probe.Text = "changed";
            assert.Equal("changed", KidText(root, "two-plain"), "The two-hop kid follows its own model");
        }

        [Test]
        public static void TestTwoHopDataContextFollowsEveryHopAndIsNullSafe(Assert assert)
        {
            var probe = new TwoHopProbeVm();
            probe.Text = "inner";
            var outer = NewOuter(probe);
            var root = Mount(outer);

            var second = new TwoHopProbeVm();
            second.Text = "second";
            outer.F.B = second;
            assert.Equal("second", KidText(root, "two-fired"), "Replacing the second hop rebinds the kid");

            outer.F.B = null;
            assert.Equal("", KidText(root, "two-fired"), "A null second hop clears the kid without throwing");

            outer.F.B = second;
            assert.Equal("second", KidText(root, "two-fired"), "The kid recovers when the second hop is set again");

            var third = new TwoHopProbeVm();
            third.Text = "third";
            var middle = new TwoHopFired();
            middle.B = third;
            outer.H = middle;
            assert.Equal("third", KidText(root, "two-root-fired"), "Replacing the first hop rebinds the kid");

            var fourth = new TwoHopProbeVm();
            fourth.Text = "fourth";
            middle.B = fourth;
            assert.Equal("fourth", KidText(root, "two-root-fired"), "The listener moved to the new first hop");

            outer.H = null;
            assert.Equal("", KidText(root, "two-root-fired"), "A null first hop clears the kid without throwing");
        }

        [Test]
        public static void TestTwoHopDataContextMountsWithNullMiddle(Assert assert)
        {
            var outer = new TwoHopOuter();
            outer.Rows = new ObservableCollection<TwoHopOuter>();
            var root = Mount(outer);
            // A kid whose DataContext is null at mount is not skinned yet; one hop or two alike.
            assert.Equal(KidText(root, "one"), KidText(root, "two-plain"),
                "A null first hop at mount behaves like a null one-hop DataContext");
            assert.Equal(KidText(root, "one"), KidText(root, "two-root-fired"),
                "A null [AutoFire] first hop at mount behaves like a null one-hop DataContext");

            var probe = new TwoHopProbeVm();
            probe.Text = "late";
            var middle = new TwoHopFired();
            middle.B = probe;
            outer.H = middle;
            assert.Equal("late", KidText(root, "two-root-fired"), "Setting the first hop after mount binds the kid");
        }

        [Test]
        public static void TestTwoHopDataContextInsideForeachFollowsTheItem(Assert assert)
        {
            var outer = NewOuter(new TwoHopProbeVm());
            var rowProbe = new TwoHopProbeVm();
            rowProbe.Text = "row";
            var row = NewOuter(rowProbe);
            outer.Rows.Add(row);
            var root = Mount(outer);

            assert.Equal("row", KidText(root, "rows"), "@r.H.B inside @foreach binds the kid to the item's H.B");

            var next = new TwoHopProbeVm();
            next.Text = "row-next";
            row.H.B = next;
            assert.Equal("row-next", KidText(root, "rows"), "Replacing the item's second hop rebinds the kid");

            row.H = null;
            assert.Equal("", KidText(root, "rows"), "A null first hop on the item clears the kid without throwing");
        }
    }
}
