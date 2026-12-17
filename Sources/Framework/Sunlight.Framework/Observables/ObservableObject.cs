//-----------------------------------------------------------------------
// <copyright file="ObservableObject.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Sunlight.Framework.Observables
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Definition for ObservableObject
    /// </summary>
    public abstract class ObservableObject : INotifyPropertyChanged
    {
        /// <summary>
        /// Listeners per property name. A list, not a combined delegate, so adding and removing
        /// stay cheap when many rows listen to one property (#284).
        /// </summary>
        private StringDictionary<PropertyListenerList> eventHandlers = null;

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
                this.eventHandlers = new StringDictionary<PropertyListenerList>();
            }

            PropertyListenerList listeners;
            if (!this.TryGetListeners(propertyName, out listeners))
            {
                listeners = new PropertyListenerList();
                this.eventHandlers[propertyName] = listeners;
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
                    this.eventHandlers.Remove(propertyName);
                }
            }
        }

        /// <summary>
        /// The listeners of <paramref name="propertyName"/>. StringDictionary also finds
        /// Object.prototype members such as "toString", so a hit must be a listener list.
        /// </summary>
        private bool TryGetListeners(string propertyName, out PropertyListenerList listeners)
        {
            if (this.eventHandlers.TryGetValue(propertyName, out listeners)
                && listeners is PropertyListenerList)
            {
                return true;
            }

            listeners = null;
            return false;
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
                var keys = this.eventHandlers.Keys;
                foreach (var key in keys)
                {
                    var value = this.eventHandlers[key];
                    if (value != null)
                    { value.Fire(this, key); }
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
    }
}