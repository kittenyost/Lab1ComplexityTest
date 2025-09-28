using System;
using System.Diagnostics;

namespace Lab1_ComplexityTest
{
    class Program
    {
        // Prevents the JIT from optimizing away results in tight loops
        static long Sink = 0;

        static void Main()
        {
            // --- Test data ---
            int[] arr1 = new int[1000];
            int[] arr2 = new int[10000];
            int[] arr3 = new int[100000];
            // --- Warm-up (JIT) ---
            _ = FirstElement(arr1);
            Sink += SumArray(arr1);
            Sink += CountPairs_N2(arr1, capN: 200); // small cap, just to warm

            Console.WriteLine("== Timings (ms) ==");
            Console.WriteLine("Build: Run in RELEASE (Ctrl+F5) for stable numbers.\n");

            // O(1)
            Time("O(1) with 1,000 items", () => Sink += FirstElement(arr1));
            Time("O(1) with 10,000 items", () => Sink += FirstElement(arr2));
            Time("O(1) with 100,000 items", () => Sink += FirstElement(arr3));

            // O(n)
            Time("O(n) with 1,000 items", () => Sink += SumArray(arr1));
            Time("O(n) with 10,000 items", () => Sink += SumArray(arr2));
            Time("O(n) with 100,000 items", () => Sink += SumArray(arr3));

            // O(n^2) — WARNING: n=100,000 => 10^10 iterations (impractical).
            // Run full n^2 for 1,000 and (optionally) 10,000 if your PC is fast.
            Time("O(n^2) with 1,000 items", () => Sink += CountPairs_N2(arr1));
            // For 10,000, consider commenting this if it’s too slow on your machine:
            // Time("O(n^2) with 10,000 items", () => Sink += CountPairs_N2(arr2));

            // For 100,000, demonstrate trend using a CAP (e.g., first 2,000 elems).
            // Still O(n^2) relative to the capped n, but finishes fast.
            Time("O(n^2) with 100,000 items (capped to 2,000)",
                 () => Sink += CountPairs_N2(arr3, capN: 2_000));

            Console.WriteLine($"\nIgnore me (prevents opt): {Sink}");
        }

        // O(1)
        static int FirstElement(int[] a) => a.Length == 0 ? 0 : a[0];

        // O(n)
        static long SumArray(int[] a)
        {
            long sum = 0;
            for (int i = 0; i < a.Length; i++) sum += a[i];
            return sum;
        }

        // O(n^2): counts pairwise comparisons for first capN elements (or all if null)
        static long CountPairs_N2(int[] a, int? capN = null)
        {
            int n = capN ?? a.Length;
            long count = 0;
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    count++; // minimal work; still Theta(n^2)
            return count;
        }

        static int[] CreateArray(int n)
        {
            var r = new Random(42 + n);
            var a = new int[n];
            for (int i = 0; i < n; i++) a[i] = r.Next(0, 100);
            return a;
        }

        static void Time(string label, Action action)
        {
            // micro-stability: run twice and take the faster (reduces random hiccups)
            long bestMs = long.MaxValue;
            for (int i = 0; i < 2; i++)
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();

                var sw = Stopwatch.StartNew();
                action();
                sw.Stop();
                bestMs = Math.Min(bestMs, sw.ElapsedMilliseconds);
            }
            Console.WriteLine($"{label}: {bestMs} ms");
        }
    }
}