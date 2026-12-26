namespace Sunlight.Framework.UI.Helpers.BindingGraph
{
    using System;
    using System.Web.Html;
    using Sunlight.Framework.Observables;

    /// <summary>
    /// Per-instance mutable state for a binding graph. Created when SkinInstance
    /// is instantiated. Disposed with the instance.
    /// </summary>
    public class GraphState
    {
        /// <summary>Cached output value per node.</summary>
        public NativeArray Values;

        /// <summary>Dirty flag per node.</summary>
        public NativeArray<bool> Dirty;

        /// <summary>Gate-open flag per node (only meaningful for Gate nodes).</summary>
        public NativeArray<bool> GateOpen;

        /// <summary>Source objects: [0]=DataContext, [1]=TemplateParent.</summary>
        public NativeArray Sources;

        /// <summary>DOM element references resolved from the cloned template.</summary>
        public NativeArray ElemRefs;

        /// <summary>Active PropertyChanged listener handles for cleanup.</summary>
        public NativeArray Listeners;

        /// <summary>
        /// Per-subscription chained-path listeners: entry <c>i</c> holds a NativeArray of
        /// <see cref="ChainListenerHandle"/> for a chained subscription (null otherwise), so the
        /// leaf-level listeners can be removed and re-attached when a mid-path object changes.
        /// </summary>
        public NativeArray<NativeArray<ChainListenerHandle>> ChainListeners;

        /// <summary>
        /// Per-subscription flag for a chain whose owner scan, listener removal, or suffix wiring
        /// failed. Its retained handles must be reconciled after a flush settles.
        /// </summary>
        public NativeArray<bool> ChainRewirePending;

        /// <summary>
        /// Set when a chain inside an @if was left unwired because its gate had not been
        /// evaluated for the current sources; the end of the evaluation pass wires it.
        /// </summary>
        public bool ChainWirePending;

        /// <summary>
        /// Set when a failed Flush scheduled a retry for <see cref="ChainWirePending"/> chains;
        /// cleared when a Flush settles. Bounds the retries to one per failure streak.
        /// </summary>
        public bool ChainWireRetried;

        /// <summary>Number of active listeners (for cleanup iteration).</summary>
        public int ListenerCount;

        /// <summary>Whether subscriptions have been wired (Phase 2 complete).</summary>
        public bool SubscriptionsActive;

        /// <summary>Whether a flush is scheduled for this graph.</summary>
        public bool FlushScheduled;

        /// <summary>Reentrancy guard: true while Flush is executing on this state.</summary>
        public bool Flushing;

        /// <summary>Depth in the skin nesting hierarchy (0 = root).</summary>
        public int Depth;

        /// <summary>Back-reference to the static descriptor.</summary>
        public GraphDescriptor Descriptor;

        /// <summary>Active cloned DOM element per Gate node (null for non-gate nodes).</summary>
        public NativeArray GateElements;

        /// <summary>
        /// Side of each gate whose branch is fully rendered: 1 for @if, 2 for @else, anything else
        /// for none. Set once a branch is set up, cleared as its teardown starts, so a teardown
        /// that throws does not leave a half-switched gate looking rendered to chain wiring.
        /// </summary>
        public NativeArray<int> GateRenderedSides;

        /// <summary>
        /// Side of each gate whose teardown has started but whose branch has not yet been removed:
        /// 1 for @if, 2 for @else, 0 when no cleanup is retained. Unlike GateOpen, this continues
        /// to identify the actual retained branch across any number of failed requested transitions.
        /// </summary>
        public NativeArray<int> GateCleanupSides;

        /// <summary>
        /// All top-level nodes of the active branch per Gate node, when the
        /// branch template has more than one (e.g. a void root element followed
        /// by its event marker span). Null when the branch is a single element.
        /// </summary>
        public NativeArray GateExtraElements;

        /// <summary>Active event listener handles per EventBinding node (for cleanup).</summary>
        public NativeArray EventListeners;

        /// <summary>
        /// Two-way <c>value=</c> DomTarget nodes: the input/change handler per node index and
        /// the element it is bound to. Allocated on first use.
        /// </summary>
        public NativeArray TwoWayListeners;
        public NativeArray TwoWayElements;

        /// <summary>Per-CollectionManager: child graph states per item.</summary>
        public NativeArray<NativeArray<GraphState>> ChildGraphStates;

        /// <summary>Per-CollectionManager: item element arrays per item.</summary>
        public NativeArray<NativeArray> ItemElements;

        /// <summary>Per-CollectionManager: collection change listener reference.</summary>
        public NativeArray CollectionListeners;

        /// <summary>Controls owned by this graph, in descriptor order.</summary>
        public NativeArray<UIElement> SubControlInstances;

        /// <summary>Reverse property listeners for two-way sub-control bindings.</summary>
        public NativeArray<NativeArray> SubControlPropertyListeners;

        /// <summary>Last values written to each child, so unrelated flushes leave child state alone.</summary>
        public NativeArray<NativeArray> SubControlAppliedValues;

        /// <summary>Whether each child has received its initial property values.</summary>
        public NativeArray<bool> SubControlBindingsInitialized;

        /// <summary>Whether child controls should be active during a graph flush.</summary>
        public bool SubControlsActive;

        /// <summary>Whether this graph is suspended by parent deactivation.</summary>
        public bool Suspended;

        /// <summary>Set by Dispose so a pending batched flush skips this graph.</summary>
        public bool Disposed;

        /// <summary>Collection changes to replay when the graph reactivates.</summary>
        public NativeArray<NativeArray<CollectionChangedEventArgs>> PendingCollectionChanges;

        /// <summary>Per-collection guard while DOM rows and item arrays are being updated.</summary>
        public NativeArray<bool> CollectionChangesInProgress;

        /// <summary>
        /// The caller content this skin projects, one entry per slot name (null when the
        /// control has no caller content). See GraphEngine.PlaceProjections.
        /// </summary>
        public NativeArray<SlotProjection> Projections;

        /// <summary>
        /// Creates a new GraphState for the given descriptor.
        /// </summary>
        public GraphState(GraphDescriptor descriptor, NativeArray elemRefs, int depth)
        {
            this.Descriptor = descriptor;
            this.ElemRefs = elemRefs;
            this.Depth = depth;

            int n = descriptor.NodeCount;
            this.Values = new NativeArray(n);
            this.Dirty = new NativeArray<bool>(n);
            this.Sources = new NativeArray(2);
            this.Listeners = new NativeArray(0);
            this.ListenerCount = 0;
            this.SubscriptionsActive = false;
            this.FlushScheduled = false;
            if (!object.IsNullOrUndefined(descriptor.SubControls))
            {
                this.SubControlInstances = new NativeArray<UIElement>(descriptor.SubControls.Length);
                this.SubControlPropertyListeners = new NativeArray<NativeArray>(descriptor.SubControls.Length);
                this.SubControlAppliedValues = new NativeArray<NativeArray>(descriptor.SubControls.Length);
                this.SubControlBindingsInitialized = new NativeArray<bool>(descriptor.SubControls.Length);
            }

            // Only allocate sparse arrays when the descriptor has nodes of the relevant type.
            bool hasGates = false;
            bool hasEvents = false;
            bool hasCollections = false;
            for (int i = 0; i < n; i++)
            {
                int nodeType = descriptor.NodeTypes[i];
                if (nodeType == GraphNodeType.Gate) hasGates = true;
                else if (nodeType == GraphNodeType.EventBinding) hasEvents = true;
                else if (nodeType == GraphNodeType.CollectionManager) hasCollections = true;
            }

            if (hasGates)
            {
                this.GateElements = new NativeArray(n);
                this.GateRenderedSides = new NativeArray<int>(n);
                this.GateCleanupSides = new NativeArray<int>(n);
                this.GateExtraElements = new NativeArray(n);
                this.GateOpen = new NativeArray<bool>(n);
                // All gates start open (true). Gate.Evaluate during initial push
                // will close gates whose condition is false.
                for (int i = 0; i < n; i++)
                {
                    this.GateOpen[i] = true;
                }
            }

            this.EventListeners = hasEvents ? new NativeArray(n) : null;

            if (hasCollections)
            {
                this.ChildGraphStates = new NativeArray<NativeArray<GraphState>>(n);
                this.ItemElements = new NativeArray<NativeArray>(n);
                this.CollectionListeners = new NativeArray(n);
                this.PendingCollectionChanges =
                    new NativeArray<NativeArray<CollectionChangedEventArgs>>(n);
                this.CollectionChangesInProgress = new NativeArray<bool>(n);
            }
        }
    }

    /// <summary>
    /// Caller content for one slot of a skin. The nodes stay bound by the caller's graph; they
    /// only move. Placed: between <see cref="Start"/> and <see cref="End"/>, the skin's outlet
    /// anchors. Parked (no outlet in the DOM, e.g. its @if is closed): in <see cref="Holder"/>,
    /// a detached element, with Start and End null.
    /// </summary>
    public class SlotProjection
    {
        /// <summary>"" for @RenderBody(); otherwise the @RenderSlot name.</summary>
        public string Name;
        public Element Holder;
        public Element Start;
        public Element End;

        /// <summary>
        /// A named slot's caller boundary markers (from &lt;Slot Name="x"&gt;), kept out of the
        /// outlet and put back around the content when the host gets its content back.
        /// </summary>
        public Element ContentStart;
        public Element ContentEnd;
    }

    /// <summary>
    /// One attached PropertyChanged listener for a chained-path subscription: the observable it is
    /// attached to, the property name, and the callback, so it can be detached and re-attached when
    /// a mid-path object in the chain changes.
    /// </summary>
    public class ChainListenerHandle
    {
        /// <summary>The object that owned this hop when it was wired; null past a null hop.</summary>
        public object Owner;

        /// <summary>The owner, when it is observable and has the listener attached.</summary>
        public INotifyPropertyChanged Observable;

        /// <summary>
        /// Set after a full unwire successfully removes this listener. If a later hop throws, the
        /// retained handle distinguishes this detached observable hop from plain hops, which stay
        /// false, and from still-subscribed hops. Resume wires it again even when its owner is unchanged.
        /// </summary>
        public bool ListenerDetached;

        public string PropertyName;
        public Action<INotifyPropertyChanged, string> Callback;
    }
}
