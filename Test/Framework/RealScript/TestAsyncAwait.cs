namespace RealScript
{
    using System;
    using System.Runtime.CompilerServices;
    using System.Threading;

    public class TestAsyncAwait
    {
        public static async void Main()
        {
            var res = await Test3();
            Console.WriteLine(res);
            await Test4();
            await Test5();
            await Test6();
            await Test7();
            await Test8();
            await Test9();
            await Test10();
            await Test11();
        }

        public static async Promise<int> Test1()
        {
            await Utilities.Delay(200);
            return 12;
        }

        public static async Promise<int> Test2()
        {
            return await Test1();
        }

        public static async Promise<string> Test3()
        {
            Console.WriteLine("Test3");
            var cls = new MyClass(Test2());
            var nativeArray = new NativeArray<Promise<int>>(2);
            nativeArray[0] = Test1();
            nativeArray[1] = Test2();
            var tmp = await nativeArray;
            return (await cls).ToString() + tmp;
        }

        public static async Promise Test4()
        {
            Func<Promise<int>> func = async () => 1;

            Compare(1, await func(), (a, b) => a == b);
        }

        public static async Promise Test5()
        {
            async Promise<int> LocalFunc() => 1;

            Compare(1, await LocalFunc(), (a, b) => a == b);
        }

        public static async Promise Test6()
        {
            Func<Promise<string>> ff = async () =>
            {
                await Utilities.Delay(100);
                return "asdf";
            };

            var (a, b) = await Utilities.WhenAll(Test1(), ff());
            Console.WriteLine(a);
            Console.WriteLine(b);
        }

        public static async Promise Test7()
        {
            Console.WriteLine(await Sum(
                await Test1(),
                await Sum(
                    await Test1() + 22,
                    await Test2() + 78)));
        }

        public static async Promise Test8()
        {
            var nativeArray = new NativeArray<Promise<int>>(2);
            nativeArray[0] = Test1();
            nativeArray[1] = Test2();
            var tmp = (await nativeArray)[0];
            var tmp2 = (await nativeArray).Join(",").Length;
            Compare(tmp2, 5, (a, b) => a == b);
            Compare(tmp, 12, (a, b) => a == b);
        }

        public static async Promise Test9()
        {
            var (x, y) = (await Test1(), await GetInt());
            Compare(x, 12, (a, b) => a == b);
            Compare(y, 678, (a, b) => a == b);
        }

        public static async Task Test10()
        {
            await Type.AS<Promise, Task>(Test9());
        }

        // PR #172: + cannot read the type of an awaitable that is not generic.
        public static async Promise Test11()
        {
            string text = "assign ";
            text += await new TextAwaitable();
            Console.WriteLine(text);
            Console.WriteLine("choice " + (text == null ? "none" : await new TextAwaitable()));
            text = null;
            Console.WriteLine("coalesce " + (text ?? await new TextAwaitable()));
        }

        /// <summary>
        /// Tests that awaiting an imported type method gets wrapped
        /// in CallContext.WrapPromise for context propagation.
        /// </summary>
        public static async Promise<string> TestExternalAwait()
        {
            return await JsScriptImport.FetchData("test");
        }

        /// <summary>
        /// Tests that awaiting an internal method does NOT get wrapped
        /// in CallContext.WrapPromise (no wrapping needed).
        /// </summary>
        public static async Promise<int> TestInternalAwait()
        {
            return await Test1();
        }

        public static async Promise<int> Sum(int a, int b)
            => a + b;

        public static async Promise<int> GetInt()
        {
            await Utilities.Delay(0);
            return 678;
        }

        private static void Compare<T>(T lhs, T rhs, Func<T, T, bool> compare)
        {
            if (!compare(lhs, rhs))
            {
                Console.WriteLine("This should not be printed");
            }
        }
    }

    public class MyClass
    {
        Promise<int> promise;

        public MyClass(Promise<int> promise)
        {
            this.promise = promise;
        }

        public TaskAwaiter<int> GetAwaiter()
        {
            return promise.GetAwaiter();
        }

        public void Deconstruct(out int item1, out string item2)
        {
            item1 = 1;
            item2 = "asdf";
        }
    }

    public class TextAwaitable
    {
        public TaskAwaiter<string> GetAwaiter() { return TextAwaitable.Text().GetAwaiter(); }

        private static async Promise<string> Text() { return "text"; }
    }

    public static class ArrayExtensions
    {
        public static TaskAwaiter<NativeArray<T>> GetAwaiter<T>(this NativeArray<Promise<T>> nativeArray)
        {
            return Promise<T>.All(nativeArray).GetAwaiter();
        }
    }

    public static class Utilities
    {
        public static Promise Delay(int delay)
        {
            return new Promise((resolve, reject) =>
            {
                Console.SetTimeout(() => resolve(), delay);
            });
        }

        public static async Promise<(T1, T2)> WhenAll<T1, T2>(Promise<T1> p1, Promise<T2> p2)
        {
            await Promise.All(p1, p2);
            return (await p1, await p2);
        }
    }
}
