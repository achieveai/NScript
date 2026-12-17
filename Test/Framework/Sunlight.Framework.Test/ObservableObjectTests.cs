//-----------------------------------------------------------------------
// <copyright file="ObservableObjectTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Sunlight.Framework.Test
{
    using System;
    using System.Collections.Generic;
    using Sunlight.Framework.Observables;
    using Sunlight.Framework.UI.Attributes;
    using SunlightUnit;

    /// <summary>
    /// Definition for ObservableObjectTests
    /// </summary>
    [TestFixture]
    public class ObservableObjectTests
    {
        private class ObservableTestObject : ObservableObject
        {
            string strField;
            int intProp;

            public int IntProp
            {
                get { return this.intProp; }

                set
                {
                    if (value != this.intProp)
                    {
                        this.intProp = value;
                        this.FirePropertyChanged("IntProp");
                    }
                }
            }

            public string StringProp
            {
                get { return this.strField; }

                set
                {
                    if (value != this.strField)
                    {
                        this.strField = value;
                        this.FirePropertyChanged("StringProp");
                    }
                }
            }

            public KeyValuePair<int, string> DualProp
            {
                get { return new KeyValuePair<int, string>(this.intProp, this.strField); }

                set
                {
                    if (this.strField != value.Value
                        || this.intProp != value.Key)
                    {
                        this.intProp = value.Key;
                        this.strField = value.Value;

                        this.FirePropertyChanged("StringProp", "IntProp");
                    }
                }
            }

            [AutoFire]
            public string AutoFiredProp { get; set; }

            [AutoFire(nameof(AutoFiredProp))]
            public string AutoFiredProp1 { get; set; }

            [AutoFire]
            public List<int> GenericProp { get; set; }

            public void LinkProperty(string sourceProperty, string otherProperty)
            {
                this.AddLinkedProperty(sourceProperty, otherProperty);
            }

            public void Fire(string propertyName)
            {
                this.FirePropertyChanged(propertyName);
            }

            public void FireMany(string propertyName1, string propertyName2, string propertyName3, string propertyName4, string propertyName5, string propertyName6)
            {
                this.FirePropertyChanged(propertyName1, propertyName2, propertyName3, propertyName4, propertyName5, propertyName6);
            }

            public void FireAll()
            {
                this.FireAllPropertiesChanged();
            }

            public void Clear()
            {
                this.ClearListeners();
            }
        }

        /// <summary>Accumulates listener calls so a test can assert their order.</summary>
        private class CallLog
        {
            public string Text = "";

            public Action<INotifyPropertyChanged, string> Listener(string name)
            {
                return (sender, propName) => this.Text += name + ":" + (propName == null ? "(null)" : propName) + " ";
            }
        }

        [Test]
        public static void TestCreateNewObservableObject(Assert assert)
        {
            ObservableTestObject observableObject = new ObservableTestObject();

            assert.NotEqual(null, observableObject, "ObservableObject should be created");
        }

        [Test]
        public static void TestFirePropertyChanged(Assert assert)
        {
            ObservableTestObject observableObject = new ObservableTestObject();
            bool strChanged = false;
            bool cbCalled = false;
            Action<INotifyPropertyChanged, string> cb1 =
                (sender, propName) =>
                {
                    strChanged = propName == "StringProp" && sender == observableObject;
                    cbCalled = true;
                };

            observableObject.AddPropertyChangedListener("StringProp", cb1);
            observableObject.StringProp = "1";

            assert.IsTrue(strChanged, "change callback called");

            strChanged = false;
            cbCalled = false;

            observableObject.IntProp = 1;
            assert.IsTrue(!strChanged, "String change callback not called.");
            assert.IsTrue(!cbCalled, "Callback should not be called for different property change");
        }

        [Test]
        public static void TestRemovePropertyChangeCallback(Assert assert)
        {
            ObservableTestObject observableObject = new ObservableTestObject();
            bool cbCalled = false;
            Action<INotifyPropertyChanged, string> cb1 =
                (sender, propName) => cbCalled = true;

            observableObject.AddPropertyChangedListener("StringProp", cb1);
            observableObject.StringProp = "1";

            assert.IsTrue(cbCalled, "change callback called");
            cbCalled = false;

            observableObject.RemovePropertyChangedListener("StringProp", cb1);

            observableObject.StringProp = "2";
            assert.IsTrue(!cbCalled, "after removing change listner, callback should not be called.");
        }

        [Test]
        public static void TestAutoFirePropertyChanged(Assert assert)
        {
            ObservableTestObject observableObject = new ObservableTestObject();
            bool strChanged = false;
            bool cbCalled = false;
            Action<INotifyPropertyChanged, string> cb1 =
                (sender, propName) =>
                {
                    strChanged = propName == "AutoFiredProp" && sender == observableObject;
                    cbCalled = true;
                };

            observableObject.AddPropertyChangedListener("AutoFiredProp", cb1);
            observableObject.AutoFiredProp = "1";

            assert.IsTrue(strChanged, "change callback called");

            strChanged = false;
            cbCalled = false;

            observableObject.IntProp = 1;
            assert.IsTrue(!strChanged, "Auto fire change callback not called.");
        }

        [Test]
        public static void TestAlsoFirePropertyChanged(Assert assert)
        {
            ObservableTestObject observableObject = new ObservableTestObject();
            var strChanged = false;
            var strChanged1 = false;

            observableObject.GenericProp = null;
            var yyy = observableObject.GenericProp;

            observableObject.AddPropertyChangedListener(
                "AutoFiredProp",
                (sender, propName) =>
                {
                    strChanged = propName == "AutoFiredProp" && sender == observableObject;
                });

            observableObject.AddPropertyChangedListener(
                "AutoFiredProp1",
                (sender, propName) =>
                {
                    strChanged1 = propName == "AutoFiredProp1" && sender == observableObject;
                });

            observableObject.AutoFiredProp1 = "2";

            assert.IsTrue(strChanged, "change callback called");
            assert.IsTrue(strChanged1, "change callback called");

            strChanged = false;
            strChanged1 = false;

            observableObject.IntProp = 1;
            assert.IsTrue(!strChanged, "Auto fire change callback not called.");
            assert.IsTrue(!strChanged1, "Auto fire change callback not called.");
        }

        [Test]
        public static void TestGenericPropertyFirePropertyChanged(Assert assert)
        {
            ObservableTestObject observableObject = new ObservableTestObject();
            var changed = false;

            observableObject.AddPropertyChangedListener(
                "GenericProp",
                (sender, propName) =>
                {
                    changed = propName == "GenericProp" && sender == observableObject;
                });

            observableObject.GenericProp = new List<int>();

            assert.IsTrue(changed, "change callback called");

            changed = false;

            observableObject.IntProp = 1;
            assert.IsTrue(!changed, "Auto fire change callback not called.");
        }

        [Test]
        public static void ListenersFireInAddOrderAndRemoveTakesTheLastDuplicate(Assert assert)
        {
            var obj = new ObservableTestObject();
            var log = new CallLog();
            var a = log.Listener("a");
            var b = log.Listener("b");

            obj.AddPropertyChangedListener("IntProp", a);
            obj.AddPropertyChangedListener("IntProp", b);
            obj.AddPropertyChangedListener("IntProp", a);
            obj.Fire("IntProp");
            assert.Equal(log.Text, "a:IntProp b:IntProp a:IntProp ", "Listeners run in the order they were added, duplicates included");

            obj.RemovePropertyChangedListener("IntProp", a);
            log.Text = "";
            obj.Fire("IntProp");
            assert.Equal(log.Text, "a:IntProp b:IntProp ", "Removing a duplicate removes its last occurrence");

            obj.RemovePropertyChangedListener("IntProp", log.Listener("never added"));
            obj.RemovePropertyChangedListener("StringProp", a);
            log.Text = "";
            obj.Fire("IntProp");
            assert.Equal(log.Text, "a:IntProp b:IntProp ", "Removing an unknown listener or property changes nothing");

            obj.RemovePropertyChangedListener("IntProp", a);
            obj.RemovePropertyChangedListener("IntProp", b);
            log.Text = "";
            obj.Fire("IntProp");
            assert.Equal(log.Text, "", "No listener runs once all are removed");

            obj.AddPropertyChangedListener("IntProp", b);
            obj.Fire("IntProp");
            assert.Equal(log.Text, "b:IntProp ", "A property listens again after its list emptied");
        }

        [Test]
        public static void AFireUsesTheListenersPresentWhenItStarted(Assert assert)
        {
            var obj = new ObservableTestObject();
            var log = new CallLog();
            var late = log.Listener("late");
            var second = log.Listener("second");
            bool mutate = true;
            Action<INotifyPropertyChanged, string> first = (sender, propName) =>
            {
                log.Text += "first:" + propName + " ";
                if (mutate)
                {
                    mutate = false;
                    obj.AddPropertyChangedListener("IntProp", late);
                    obj.RemovePropertyChangedListener("IntProp", second);
                }
            };

            obj.AddPropertyChangedListener("IntProp", first);
            obj.AddPropertyChangedListener("IntProp", second);
            obj.Fire("IntProp");
            assert.Equal(log.Text, "first:IntProp second:IntProp ", "A listener added mid-fire waits; one removed mid-fire still runs this fire");

            log.Text = "";
            obj.Fire("IntProp");
            assert.Equal(log.Text, "first:IntProp late:IntProp ", "The next fire sees both changes");
        }

        [Test]
        public static void AReentrantFireSeesChangesMadeBeforeIt(Assert assert)
        {
            var obj = new ObservableTestObject();
            var log = new CallLog();
            var added = log.Listener("added");
            int depth = 0;
            Action<INotifyPropertyChanged, string> outer = (sender, propName) =>
            {
                log.Text += "outer" + depth + " ";
                if (depth == 0)
                {
                    depth = 1;
                    obj.AddPropertyChangedListener("IntProp", added);
                    obj.Fire("IntProp");
                    depth = 2;
                }
            };

            obj.AddPropertyChangedListener("IntProp", outer);
            obj.Fire("IntProp");
            assert.Equal(log.Text, "outer0 outer1 added:IntProp ", "The inner fire runs the listener added before it; the outer one does not");

            log.Text = "";
            obj.RemovePropertyChangedListener("IntProp", added);
            obj.Fire("IntProp");
            assert.Equal(log.Text, "outer2 ", "Changes after a nested fire still apply");
        }

        [Test]
        public static void AThrowingListenerStopsTheFireButNotLaterFires(Assert assert)
        {
            var obj = new ObservableTestObject();
            var log = new CallLog();
            var after = log.Listener("after");
            var added = log.Listener("added");
            Action<INotifyPropertyChanged, string> thrower = (sender, propName) =>
            {
                log.Text += "throw ";
                throw new Exception("listener failed");
            };

            obj.AddPropertyChangedListener("IntProp", thrower);
            obj.AddPropertyChangedListener("IntProp", after);
            bool threw = false;
            try
            {
                obj.Fire("IntProp");
            }
            catch (Exception)
            {
                threw = true;
            }

            assert.IsTrue(threw, "The listener's exception reaches the caller");
            assert.Equal(log.Text, "throw ", "Listeners after the throwing one do not run");

            obj.RemovePropertyChangedListener("IntProp", thrower);
            obj.AddPropertyChangedListener("IntProp", added);
            log.Text = "";
            obj.Fire("IntProp");
            assert.Equal(log.Text, "after:IntProp added:IntProp ", "Add and remove work normally after the failed fire");
        }

        [Test]
        public static void LinkedAndMultiPropertyFiresReachTheRightListeners(Assert assert)
        {
            var obj = new ObservableTestObject();
            var log = new CallLog();
            obj.LinkProperty("IntProp", "Total");
            obj.AddPropertyChangedListener("IntProp", log.Listener("int"));
            obj.AddPropertyChangedListener("Total", log.Listener("total"));
            obj.AddPropertyChangedListener("StringProp", log.Listener("str"));

            obj.Fire("IntProp");
            assert.Equal(log.Text, "int:IntProp total:IntProp ", "A linked listener runs after the source, with the source's name");

            log.Text = "";
            obj.FireMany("StringProp", "IntProp", "Nobody", "StringProp", "Total", "Nobody");
            assert.Equal(
                log.Text,
                "str:StringProp int:IntProp str:StringProp total:Total total:IntProp ",
                "A many-name fire runs direct listeners in name order, then linked ones");

            log.Text = "";
            obj.FireAll();
            assert.Equal(log.Text, "int:IntProp total:Total str:StringProp ", "Fire-all runs every property's listeners with its own name");

            obj.Clear();
            log.Text = "";
            obj.Fire("IntProp");
            obj.FireAll();
            assert.Equal(log.Text, "", "Cleared listeners never run");
        }

        [Test]
        public static void ManyListenersSurviveScatteredRemoval(Assert assert)
        {
            var obj = new ObservableTestObject();
            int count = 3000;
            var listeners = new List<Action<INotifyPropertyChanged, string>>();
            string expected = "";
            string seen = "";
            for (int i = 0; i < count; i++)
            {
                int id = i;
                listeners.Add((sender, propName) => seen += id + ",");
            }

            for (int i = 0; i < count; i++)
            {
                obj.AddPropertyChangedListener("IntProp", listeners[i]);
            }

            for (int i = 0; i < count; i++)
            {
                if (i % 3 != 2)
                {
                    obj.RemovePropertyChangedListener("IntProp", listeners[i]);
                }
                else
                {
                    expected += i + ",";
                }
            }

            obj.Fire("IntProp");
            assert.Equal(seen, expected, "Only the kept listeners run, in their original order");

            for (int i = 0; i < count; i += 3)
            {
                obj.AddPropertyChangedListener("IntProp", listeners[i]);
                expected += i + ",";
            }

            seen = "";
            obj.Fire("IntProp");
            assert.Equal(seen, expected, "Re-added listeners run after the kept ones");

            for (int i = count - 1; i >= 0; i--)
            {
                obj.RemovePropertyChangedListener("IntProp", listeners[i]);
            }

            seen = "";
            obj.Fire("IntProp");
            assert.Equal(seen, "", "Removing every listener leaves none");
        }

        [Test]
        public static void PrototypeNamedPropertiesListenLikeAnyOther(Assert assert)
        {
            var obj = new ObservableTestObject();
            var log = new CallLog();
            var a = log.Listener("a");

            obj.Fire("constructor");
            obj.Fire("toString");
            obj.FireMany("toString", "valueOf", "hasOwnProperty", "constructor", "IntProp", "__proto__");
            assert.Equal(log.Text, "", "Firing a prototype-named property with no listeners is a no-op");

            obj.AddPropertyChangedListener("toString", a);
            obj.Fire("toString");
            obj.Fire("toString");
            assert.Equal(log.Text, "a:toString a:toString ", "A toString listener runs on every fire");

            log.Text = "";
            obj.FireAll();
            assert.Equal(log.Text, "a:toString ", "Fire-all reaches the toString listener");

            obj.RemovePropertyChangedListener("toString", a);
            obj.RemovePropertyChangedListener("constructor", a);
            log.Text = "";
            obj.Fire("toString");
            obj.FireAll();
            assert.Equal(log.Text, "", "A removed toString listener stops running");

            var p = log.Listener("p");
            obj.AddPropertyChangedListener("IntProp", a);
            obj.AddPropertyChangedListener("__proto__", p);
            obj.Fire("__proto__");
            assert.Equal(log.Text, "p:__proto__ ", "A __proto__ listener runs on a direct fire");

            log.Text = "";
            obj.FireAll();
            assert.Equal(log.Text, "a:IntProp p:__proto__ ", "Fire-all reaches __proto__ like any other name, in add order");

            obj.RemovePropertyChangedListener("__proto__", p);
            log.Text = "";
            obj.Fire("__proto__");
            obj.FireAll();
            assert.Equal(log.Text, "a:IntProp ", "A removed __proto__ listener stops running");

            obj.AddPropertyChangedListener("StringProp", log.Listener("s"));
            obj.AddPropertyChangedListener("__proto__", p);
            log.Text = "";
            obj.FireAll();
            assert.Equal(log.Text, "a:IntProp s:StringProp p:__proto__ ", "The last removal dropped __proto__: re-adding puts it after newer names");
        }

        [Test]
        public static void CombinedListenersJoinAsPartsAndLeaveAsAWholeRun(Assert assert)
        {
            var obj = new ObservableTestObject();
            var log = new CallLog();
            var a = log.Listener("a");
            var b = log.Listener("b");
            var c = log.Listener("c");
            Action<INotifyPropertyChanged, string> ab = a;
            ab += b;

            obj.AddPropertyChangedListener("IntProp", ab);
            obj.AddPropertyChangedListener("IntProp", c);
            obj.Fire("IntProp");
            assert.Equal(log.Text, "a:IntProp b:IntProp c:IntProp ", "A combined listener runs its parts in order");

            obj.RemovePropertyChangedListener("IntProp", b);
            log.Text = "";
            obj.Fire("IntProp");
            assert.Equal(log.Text, "a:IntProp c:IntProp ", "One part can leave on its own");

            obj.AddPropertyChangedListener("IntProp", b);
            obj.RemovePropertyChangedListener("IntProp", ab);
            log.Text = "";
            obj.Fire("IntProp");
            assert.Equal(log.Text, "a:IntProp c:IntProp b:IntProp ", "A combined removal needs its parts in one unbroken run");

            obj.RemovePropertyChangedListener("IntProp", a);
            obj.RemovePropertyChangedListener("IntProp", b);
            obj.AddPropertyChangedListener("IntProp", ab);
            Action<INotifyPropertyChanged, string> rebuilt = a;
            rebuilt += b;
            obj.RemovePropertyChangedListener("IntProp", rebuilt);
            log.Text = "";
            obj.Fire("IntProp");
            assert.Equal(log.Text, "c:IntProp ", "A rebuilt combination removes the run its twin added");
        }

        [Test]
        public static void ACombinedListenerOnTwoPropertiesSurvivesANestedFire(Assert assert)
        {
            var obj = new ObservableTestObject();
            var log = new CallLog();
            bool nested = false;
            Action<INotifyPropertyChanged, string> a = (sender, propName) =>
            {
                log.Text += "A ";
                if (!nested)
                {
                    nested = true;
                    obj.Fire("StringProp");
                }
            };
            Action<INotifyPropertyChanged, string> b = (sender, propName) => log.Text += "B ";
            Action<INotifyPropertyChanged, string> ab = a;
            ab += b;

            obj.AddPropertyChangedListener("IntProp", ab);
            obj.AddPropertyChangedListener("IntProp", (sender, propName) => log.Text += "first-tail ");
            obj.AddPropertyChangedListener("StringProp", ab);
            obj.AddPropertyChangedListener("StringProp", (sender, propName) => log.Text += "second-tail ");
            obj.Fire("IntProp");
            assert.Equal(log.Text, "A A B second-tail B first-tail ", "The outer fire still runs B after the nested fire");
        }

        [Test]
        public static void ANestedFireLeavesTheOuterSnapshotIntact(Assert assert)
        {
            var obj = new ObservableTestObject();
            var log = new CallLog();
            var second = log.Listener("second");
            bool nested = false;
            Action<INotifyPropertyChanged, string> first = (sender, propName) =>
            {
                log.Text += "first ";
                if (!nested)
                {
                    nested = true;
                    obj.Fire("IntProp");
                    obj.RemovePropertyChangedListener("IntProp", second);
                }
            };

            obj.AddPropertyChangedListener("IntProp", first);
            obj.AddPropertyChangedListener("IntProp", second);
            obj.Fire("IntProp");
            assert.Equal(log.Text, "first first second:IntProp second:IntProp ", "A removal after the nested fire still leaves the outer fire's listeners");

            log.Text = "";
            obj.Fire("IntProp");
            assert.Equal(log.Text, "first ", "The removal applies from the next fire");
        }

        [Test]
        public static void DuplicateRemovalSurvivesCompaction(Assert assert)
        {
            var obj = new ObservableTestObject();
            var log = new CallLog();
            var a = log.Listener("a");
            var b = log.Listener("b");
            var fillers = new List<Action<INotifyPropertyChanged, string>>();
            obj.AddPropertyChangedListener("IntProp", a);
            obj.AddPropertyChangedListener("IntProp", b);
            obj.AddPropertyChangedListener("IntProp", a);
            for (int i = 0; i < 40; i++)
            {
                fillers.Add(log.Listener("f" + i));
                obj.AddPropertyChangedListener("IntProp", fillers[i]);
            }

            // Drop all but f38 and f39: well past half the slots, so the list compacts.
            for (int i = 0; i < 38; i++)
            {
                obj.RemovePropertyChangedListener("IntProp", fillers[i]);
            }

            obj.RemovePropertyChangedListener("IntProp", a);
            obj.Fire("IntProp");
            assert.Equal(log.Text, "a:IntProp b:IntProp f38:IntProp f39:IntProp ", "The last a leaves; the first a and the survivors keep their order");

            obj.RemovePropertyChangedListener("IntProp", a);
            log.Text = "";
            obj.Fire("IntProp");
            assert.Equal(log.Text, "b:IntProp f38:IntProp f39:IntProp ", "The remaining a leaves next");

            obj.RemovePropertyChangedListener("IntProp", a);
            log.Text = "";
            obj.Fire("IntProp");
            assert.Equal(log.Text, "b:IntProp f38:IntProp f39:IntProp ", "A third removal of a changes nothing");
        }

        [Test]
        public static void AnyPropertyListenerHearsEveryFireUntilCleared(Assert assert)
        {
            var obj = new ObservableTestObject();
            var log = new CallLog();
            obj.AnyPropertyListener += log.Listener("any");
            obj.AddPropertyChangedListener("IntProp", log.Listener("int"));

            obj.Fire("IntProp");
            obj.Fire("StringProp");
            assert.Equal(log.Text, "int:IntProp any:IntProp any:StringProp ", "The catch-all runs after property listeners, for any name");

            log.Text = "";
            obj.FireMany("StringProp", "IntProp", "Nobody", "StringProp", "Total", "Nobody");
            assert.Equal(
                log.Text,
                "int:IntProp any:StringProp any:IntProp any:Nobody any:StringProp any:Total any:Nobody ",
                "A many-name fire reaches the catch-all once per name");

            log.Text = "";
            obj.FireAll();
            assert.Equal(log.Text, "int:IntProp any:(null) ", "Fire-all reaches the catch-all once, with no name");

            obj.Clear();
            log.Text = "";
            obj.Fire("IntProp");
            obj.FireAll();
            assert.Equal(log.Text, "", "Clearing removes the catch-all too");
        }
    }
}
