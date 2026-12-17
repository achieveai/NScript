//-----------------------------------------------------------------------
// <copyright file="ObservableObject.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Sunlight.Framework.Observables
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// Definition for ObservableObject
    /// </summary>
    public abstract class ObservableObject : INotifyPropertyChanged
    {
        /// <summary>
        /// Listeners per property name. A list, not a combined delegate, so adding and removing
        /// stay cheap when many rows listen to one property (#284).
        /// A native Map, not a StringDictionary: any name is an own key, "toString" and
        /// "__proto__" included.
        /// </summary>
        private object eventHandlers = null;

        /// <summary>
        /// The linked properties.
        /// </summary>
        private StringDictionary<List<string>> linkedProperties = null;

        public event Action<INotifyPropertyChanged, string> AnyPropertyListener;

        /// <summary>
        /// Add a callback listening for property changes
        /// </summary>
        /// <param name="propertyName">Property name</param>
        /// <param name="callback">Callback method</param>
        public void AddPropertyChangedListener(
            string propertyName,
            Action<INotifyPropertyChanged, string> callback)
        {
            if (callback == null)
            {
                return;
            }

            if (this.eventHandlers == null)
            {
                this.eventHandlers = NewListenerTable();
            }

            PropertyListenerList listeners;
            if (!this.TryGetListeners(propertyName, out listeners))
            {
                listeners = new PropertyListenerList();
                SetListeners(this.eventHandlers, propertyName, listeners);
            }

            listeners.Add(callback);
        }

        /// <summary>
        /// Removes a callback listening for property changes
        /// </summary>
        /// <param name="propertyName">Property name</param>
        /// <param name="callback">Callback method</param>
        public void RemovePropertyChangedListener(
            string propertyName,
            Action<INotifyPropertyChanged, string> callback)
        {
            if (this.eventHandlers == null)
            {
                return;
            }

            PropertyListenerList listeners;
            if (this.TryGetListeners(propertyName, out listeners))
            {
                listeners.Remove(callback);
                if (listeners.Count == 0)
                {
                    DeleteListeners(this.eventHandlers, propertyName);
                }
            }
        }

        /// <summary>The listeners of <paramref name="propertyName"/>, if it has any.</summary>
        private bool TryGetListeners(string propertyName, out PropertyListenerList listeners)
        {
            listeners = GetListeners(this.eventHandlers, propertyName);
            return listeners != null;
        }

        /// <summary>
        /// Clears all listeners
        /// </summary>
        protected void ClearListeners()
        {
            this.eventHandlers = null;
            this.AnyPropertyListener = null;
        }

        /// <summary>
        /// Adds a linked property to 'otherProperty'.
        /// </summary>
        /// <param name="sourceProperty"> Source property. </param>
        /// <param name="otherProperty">  The other property. </param>
        protected void AddLinkedProperty(string sourceProperty, string otherProperty)
        {
            if (this.linkedProperties == null)
            { this.linkedProperties = new StringDictionary<List<string>>(); }

            List<string> propertyNames = null;
            if (!this.linkedProperties.TryGetValue(sourceProperty, out propertyNames))
            {
                propertyNames = new List<string>();
                this.linkedProperties.Add(sourceProperty, propertyNames);
            }

            propertyNames.Add(otherProperty);
        }

        /// <summary>
        /// Fires properties changed for all handlers.
        /// </summary>
        protected void FireAllPropertiesChanged()
        {
            if (this.eventHandlers != null)
            {
                // Names as of now; a list removed by an earlier listener is skipped.
                NativeArray<string> keys = ListenerNames(this.eventHandlers);
                for (int iKey = 0; iKey < keys.Length; iKey++)
                {
                    PropertyListenerList value;
                    if (this.TryGetListeners(keys[iKey], out value))
                    { value.Fire(this, keys[iKey]); }
                }
            }

            if (AnyPropertyListener != null)
            { this.AnyPropertyListener(this, null); }
        }

        /// <summary>
        /// Fires the property changed1.
        /// </summary>
        /// <param name="propertyName">Name of the property.</param>
        protected void FirePropertyChanged(
            string propertyName)
        {
            if (this.eventHandlers != null)
            {
                PropertyListenerList listeners;
                if (this.TryGetListeners(propertyName, out listeners))
                {
                    listeners.Fire(this, propertyName);
                }

                if (this.linkedProperties != null)
                {
                    List<string> linkedProperties;
                    if (this.linkedProperties.TryGetValue(propertyName, out linkedProperties))
                    {
                        for (int iProp = 0; iProp < linkedProperties.Count; iProp++)
                        {
                            if (this.TryGetListeners(linkedProperties[iProp], out listeners))
                            {
                                listeners.Fire(this, propertyName);
                            }
                        }
                    }
                }
            }

            if (this.AnyPropertyListener != null)
            { this.AnyPropertyListener(this, propertyName); }
        }

        /// <summary>
        /// Fires the property changed2.
        /// </summary>
        /// <param name="propertyName1">The property name1.</param>
        /// <param name="propertyName2">The property name2.</param>
        protected void FirePropertyChanged(
            string propertyName1,
            string propertyName2)
        {
            this.FirePropertyChanged(propertyName1);
            this.FirePropertyChanged(propertyName2);
        }

        /// <summary>
        /// Fires the property changed3.
        /// </summary>
        /// <param name="propertyName1">The property name1.</param>
        /// <param name="propertyName2">The property name2.</param>
        /// <param name="propertyName3">The property name3.</param>
        protected void FirePropertyChanged(
            string propertyName1,
            string propertyName2,
            string propertyName3)
        {
            this.FirePropertyChanged(propertyName1);
            this.FirePropertyChanged(propertyName2);
            this.FirePropertyChanged(propertyName3);
        }

        /// <summary>
        /// Fires the property changed3.
        /// </summary>
        /// <param name="propertyName1"> The property name1. </param>
        /// <param name="propertyName2"> The property name2. </param>
        /// <param name="propertyName3"> The property name3. </param>
        /// <param name="propertyName4"> The fourth property name. </param>
        protected void FirePropertyChanged(
            string propertyName1,
            string propertyName2,
            string propertyName3,
            string propertyName4)
        {
            this.FirePropertyChanged(propertyName1);
            this.FirePropertyChanged(propertyName2);
            this.FirePropertyChanged(propertyName3);
            this.FirePropertyChanged(propertyName4);
        }

        /// <summary>
        /// Fires the property changed3.
        /// </summary>
        /// <param name="propertyName1"> The property name1. </param>
        /// <param name="propertyName2"> The property name2. </param>
        /// <param name="propertyName3"> The property name3. </param>
        /// <param name="propertyName4"> The fourth property name. </param>
        /// <param name="propertyName5"> The fifth property name. </param>
        protected void FirePropertyChanged(
            string propertyName1,
            string propertyName2,
            string propertyName3,
            string propertyName4,
            string propertyName5)
        {
            this.FirePropertyChanged(propertyName1);
            this.FirePropertyChanged(propertyName2);
            this.FirePropertyChanged(propertyName3);
            this.FirePropertyChanged(propertyName4);
            this.FirePropertyChanged(propertyName5);
        }

        /// <summary>
        /// Raises PropertyChanged event
        /// </summary>
        /// <param name="propertyNames">An array of properties that are changed.</param>
        protected void FirePropertyChanged(
            params string[] propertyNames)
        {
            if (this.eventHandlers != null)
            {
                PropertyListenerList listeners;

                for (int iProp = 0; iProp < propertyNames.Length; iProp++)
                {
                    string propertyName = propertyNames[iProp];
                    if (this.TryGetListeners(propertyName, out listeners))
                    {
                        listeners.Fire(this, propertyName);
                    }
                }

                if (this.linkedProperties != null)
                {
                    List<string> linkedProperties;
                    for (int iProp = 0; iProp < propertyNames.Length; iProp++)
                    {
                        string propertyName = propertyNames[iProp];
                        if (this.linkedProperties.TryGetValue(propertyName, out linkedProperties))
                        {
                            for (int jProp = 0; jProp < linkedProperties.Count; jProp++)
                            {
                                if (this.TryGetListeners(linkedProperties[jProp], out listeners))
                                {
                                    listeners.Fire(this, propertyName);
                                }
                            }
                        }
                    }
                }
            }

            if (this.AnyPropertyListener != null)
            {
                for (int iProp = 0; iProp < propertyNames.Length; iProp++)
                { this.AnyPropertyListener(this, propertyNames[iProp]); }

            }
        }

        [Script("return new window.Map();")]
        private static extern object NewListenerTable();

        [Script("return table.get(name) || null;")]
        private static extern PropertyListenerList GetListeners(object table, string name);

        [Script("table.set(name, listeners);")]
        private static extern void SetListeners(object table, string name, PropertyListenerList listeners);

        [Script("table[\"delete\"](name);")]
        private static extern void DeleteListeners(object table, string name);

        [Script("return Array.from(table.keys());")]
        private static extern NativeArray<string> ListenerNames(object table);
    }
}
