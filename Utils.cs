using System.Collections;
using System.Text;
using System.Text.Json;

/// <summary>
/// Debug-printing helpers for the collections that show up most in LeetCode:
/// enumerables (incl. nested/jagged), rectangular multi-dimensional arrays, and dictionaries.
/// </summary>
public static class Utils
{
    /// <summary>Prints any enumerable, e.g. [1, 2, 3] or ["a", "b"]. Nested collections are formatted recursively.</summary>
    public static void Print<T>(IEnumerable<T> source, string? label = null)
        => WriteLine(label, Format(source));

    /// <summary>Prints a rectangular 2-D array, one row per line.</summary>
    public static void Print<T>(T[,] grid, string? label = null)
    {
        if (label is not null) Console.WriteLine($"{label}:");

        int rows = grid.GetLength(0), cols = grid.GetLength(1);
        for (int r = 0; r < rows; r++)
        {
            var row = new object?[cols];
            for (int c = 0; c < cols; c++) row[c] = grid[r, c];
            Console.WriteLine(Format(row));
        }
    }

    /// <summary>Prints a rectangular array of any rank (3-D, 4-D, ...) via its indices.</summary>
    public static void Print(Array array, string? label = null)
    {
        if (label is not null) Console.WriteLine($"{label}:");

        foreach (var (indices, value) in Enumerate(array))
            Console.WriteLine($"[{string.Join(", ", indices)}] = {Format(value)}");
    }

    /// <summary>Prints a dictionary as { key: value, ... }.</summary>
    public static void Print<TKey, TValue>(IDictionary<TKey, TValue> dict, string? label = null)
        => WriteLine(label, Format(dict));

    // --- logging & assertions ---------------------------------------------

    /// <summary>
    /// Logs any number of values on one space-separated line. Top-level strings print raw
    /// (so they work as labels), while collections/dictionaries are formatted recursively.
    /// e.g. Utils.Log("result:", new[] { 1, 2, 3 })  ->  result: [1, 2, 3]
    /// </summary>
    public static void Log(params object?[] args)
    {
        var parts = new string[args.Length];
        for (int i = 0; i < args.Length; i++)
            parts[i] = args[i] is string s ? s : Format(args[i]);
        Console.WriteLine(string.Join(" ", parts));
    }

    /// <summary>
    /// Asserts two values are structurally equal and prints PASS/FAIL. Values may be scalars,
    /// (nested) collections, or dictionaries — equality is compared by contents, not reference.
    /// </summary>
    public static bool Assert(object? expected, object? actual, string? label = null)
    {
        bool equal = DeepEquals(expected, actual);
        string tag = label is null ? "" : $"{label}: ";
        Console.WriteLine(equal
            ? $"{tag}PASS  {Format(actual)}"
            : $"{tag}FAIL  expected {Format(expected)} but got {Format(actual)}");
        return equal;
    }

    /// <summary>Structural (deep) equality: element-wise for collections, key/value for dictionaries.</summary>
    public static bool DeepEquals(object? a, object? b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;

        if (a is IDictionary da && b is IDictionary db)
        {
            if (da.Count != db.Count) return false;
            foreach (DictionaryEntry e in da)
                if (!db.Contains(e.Key) || !DeepEquals(e.Value, db[e.Key])) return false;
            return true;
        }

        // Strings are IEnumerable<char>; compare them as scalars, not char sequences.
        if (a is IEnumerable ea && b is IEnumerable eb && a is not string && b is not string)
        {
            IEnumerator itA = ea.GetEnumerator(), itB = eb.GetEnumerator();
            while (true)
            {
                bool hasA = itA.MoveNext(), hasB = itB.MoveNext();
                if (hasA != hasB) return false;          // different lengths
                if (!hasA) return true;                   // both exhausted, all matched
                if (!DeepEquals(itA.Current, itB.Current)) return false;
            }
        }

        return a.Equals(b);
    }

    // --- test runner ------------------------------------------------------

    // Each Run prints per-case pass/FAIL with the case index, isolates exceptions per case, and
    // prints a final tally. The first argument selects which cases to run: pass [] to run all, or
    // e.g. [0, 2, 5] to run only those indices. Overloads cover methods taking 1..5 arguments; the
    // case tuple is (arg1, ..., argN, expected). Comparison uses DeepEquals, so any result type works.

    /// <summary><code>Utils.Run([], solution.Func, ([1, 2], 3), ([4], 4));  // [] = all, [0,2] = only those</code></summary>
    public static void Run<TIn, TOut>(int[] which, Func<TIn, TOut> func, params (TIn Input, TOut Expected)[] cases)
        => RunSelected(which, cases.Length, i => RunCase(i, () => func(cases[i].Input), cases[i].Expected));

    /// <summary><code>Utils.Run([], solution.Func, ("abc", "ad", true));</code> — for two-argument methods.</summary>
    public static void Run<T1, T2, TOut>(int[] which, Func<T1, T2, TOut> func, params (T1 A, T2 B, TOut Expected)[] cases)
        => RunSelected(which, cases.Length, i => RunCase(i, () => func(cases[i].A, cases[i].B), cases[i].Expected));

    /// <summary><code>Utils.Run([], solution.Func, (nums, 3, true));</code> — for three-argument methods.</summary>
    public static void Run<T1, T2, T3, TOut>(int[] which, Func<T1, T2, T3, TOut> func, params (T1 A, T2 B, T3 C, TOut Expected)[] cases)
        => RunSelected(which, cases.Length, i => RunCase(i, () => func(cases[i].A, cases[i].B, cases[i].C), cases[i].Expected));

    /// <summary><code>Utils.Run([], solution.Func, (a, b, c, d, expected));</code> — for four-argument methods.</summary>
    public static void Run<T1, T2, T3, T4, TOut>(int[] which, Func<T1, T2, T3, T4, TOut> func, params (T1 A, T2 B, T3 C, T4 D, TOut Expected)[] cases)
        => RunSelected(which, cases.Length, i => RunCase(i, () => func(cases[i].A, cases[i].B, cases[i].C, cases[i].D), cases[i].Expected));

    /// <summary><code>Utils.Run([], solution.Func, (a, b, c, d, e, expected));</code> — for five-argument methods.</summary>
    public static void Run<T1, T2, T3, T4, T5, TOut>(int[] which, Func<T1, T2, T3, T4, T5, TOut> func, params (T1 A, T2 B, T3 C, T4 D, T5 E, TOut Expected)[] cases)
        => RunSelected(which, cases.Length, i => RunCase(i, () => func(cases[i].A, cases[i].B, cases[i].C, cases[i].D, cases[i].E), cases[i].Expected));

    /// <summary>Runs the selected case indices (empty = all), printing a tally of what actually ran.</summary>
    private static void RunSelected(int[] which, int count, Func<int, bool> runCase)
    {
        int passed = 0, run = 0;
        foreach (int i in Selected(which, count))
        {
            run++;
            if (runCase(i)) passed++;   // runCase runs synchronously, so capturing i is safe
        }
        Log($"--- {passed}/{run} passed ---");
    }

    /// <summary>Yields the requested case indices (empty selection = all), skipping/reporting out-of-range ones.</summary>
    private static IEnumerable<int> Selected(int[] which, int count)
    {
        foreach (int i in which.Length == 0 ? Enumerable.Range(0, count) : which)
        {
            if (i < 0 || i >= count)
                Log($"case {i}: out of range (valid: 0..{count - 1})");
            else
                yield return i;
        }
    }

    /// <summary>Invokes one case, prints its result, and returns whether it passed.</summary>
    private static bool RunCase<TOut>(int i, Func<TOut> invoke, TOut expected)
    {
        try
        {
            var got = invoke();
            if (DeepEquals(got, expected))
            {
                Log($"case {i}: pass");
                return true;
            }
            Log($"case {i}: FAIL — got:", got, "expected:", expected);
        }
        catch (Exception ex)
        {
            Log($"case {i}: ERROR — {ex.GetType().Name}: {ex.Message}");
        }
        return false;
    }

    // --- paste-and-run (LeetCode raw input) -------------------------------
    //
    // LeetCode shows each argument on its own line in JSON form, e.g.
    //     [1,4,6,8]        <- an int[] argument
    //     2                <- an int argument
    // For a K-argument method, every K lines is one case. Paste the input block and the expected
    // block (one expected value per line) as raw strings and RunRaw parses them via System.Text.Json
    // using the generic types you supply. The leading int[] selects which cases to run ([] = all,
    // [0, 2] = only those). Leave `expected` empty ("") to just print each result.
    //
    //     Utils.RunRaw<int[], long>([],
    //         """
    //         [1,4,6,8]
    //         [1]
    //         """,
    //         """
    //         36
    //         1000000005
    //         """,
    //         solution.Func);

    public static void RunRaw<T1, TOut>(int[] which, string inputs, string expected, Func<T1, TOut> func)
        => RunRawImpl<TOut>(which, inputs, expected, 1, (r, i) => func(Parse<T1>(r[i][0])));

    public static void RunRaw<T1, T2, TOut>(int[] which, string inputs, string expected, Func<T1, T2, TOut> func)
        => RunRawImpl<TOut>(which, inputs, expected, 2, (r, i) => func(Parse<T1>(r[i][0]), Parse<T2>(r[i][1])));

    public static void RunRaw<T1, T2, T3, TOut>(int[] which, string inputs, string expected, Func<T1, T2, T3, TOut> func)
        => RunRawImpl<TOut>(which, inputs, expected, 3, (r, i) => func(Parse<T1>(r[i][0]), Parse<T2>(r[i][1]), Parse<T3>(r[i][2])));

    public static void RunRaw<T1, T2, T3, T4, TOut>(int[] which, string inputs, string expected, Func<T1, T2, T3, T4, TOut> func)
        => RunRawImpl<TOut>(which, inputs, expected, 4, (r, i) => func(Parse<T1>(r[i][0]), Parse<T2>(r[i][1]), Parse<T3>(r[i][2]), Parse<T4>(r[i][3])));

    public static void RunRaw<T1, T2, T3, T4, T5, TOut>(int[] which, string inputs, string expected, Func<T1, T2, T3, T4, T5, TOut> func)
        => RunRawImpl<TOut>(which, inputs, expected, 5, (r, i) => func(Parse<T1>(r[i][0]), Parse<T2>(r[i][1]), Parse<T3>(r[i][2]), Parse<T4>(r[i][3]), Parse<T5>(r[i][4])));

    private static void RunRawImpl<TOut>(int[] which, string inputs, string expected, int argsPerCase, Func<string[][], int, TOut> invoke)
    {
        var lines = NonEmptyLines(inputs);
        if (lines.Length % argsPerCase != 0)
        {
            Log($"raw: {lines.Length} input line(s) is not a multiple of {argsPerCase} arg(s) per case");
            return;
        }

        int n = lines.Length / argsPerCase;
        var rows = new string[n][];
        for (int i = 0; i < n; i++)
        {
            rows[i] = new string[argsPerCase];
            Array.Copy(lines, i * argsPerCase, rows[i], 0, argsPerCase);
        }

        var exp = NonEmptyLines(expected);

        // No expected values → just compute and print each result (handy for generating them).
        if (exp.Length == 0)
        {
            foreach (int i in Selected(which, n))
                try { Log($"case {i}:", invoke(rows, i)); }
                catch (Exception ex) { Log($"case {i}: ERROR — {ex.GetType().Name}: {ex.Message}"); }
            return;
        }

        if (exp.Length != n)
        {
            Log($"raw: {n} case(s) but {exp.Length} expected value(s) — counts must match");
            return;
        }

        RunSelected(which, n, i => RunCaseRaw(i, () => invoke(rows, i), exp[i]));
    }

    /// <summary>Like <see cref="RunCase"/> but parses the expected value from JSON, reporting a bad expected cleanly.</summary>
    private static bool RunCaseRaw<TOut>(int i, Func<TOut> invoke, string expectedJson)
    {
        TOut expected;
        try { expected = Parse<TOut>(expectedJson); }
        catch (Exception ex) { Log($"case {i}: ERROR — bad expected {Format(expectedJson)}: {ex.Message}"); return false; }
        return RunCase(i, invoke, expected);
    }

    private static readonly JsonSerializerOptions RawJson =
        new() { AllowTrailingCommas = true, ReadCommentHandling = JsonCommentHandling.Skip };

    /// <summary>Parses one line of LeetCode-style JSON into <typeparamref name="T"/>.</summary>
    private static T Parse<T>(string json) => JsonSerializer.Deserialize<T>(json, RawJson)!;

    /// <summary>Splits text into trimmed, non-blank lines (tolerates CRLF and stray indentation).</summary>
    private static string[] NonEmptyLines(string text) =>
        text.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).ToArray();

    // --- formatting core --------------------------------------------------

    /// <summary>Returns a readable string for a value: scalars as-is, collections bracketed, dictionaries braced.</summary>
    public static string Format(object? value)
    {
        switch (value)
        {
            case null:
                return "null";
            case string s:
                return $"\"{s}\"";
            case char c:
                return $"'{c}'";
            case IDictionary dict:
            {
                var sb = new StringBuilder("{");
                bool first = true;
                foreach (DictionaryEntry e in dict)
                {
                    if (!first) sb.Append(", ");
                    sb.Append(Format(e.Key)).Append(": ").Append(Format(e.Value));
                    first = false;
                }
                return sb.Append('}').ToString();
            }
            case IEnumerable seq:
            {
                var items = new List<string>();
                foreach (var item in seq) items.Add(Format(item));
                return $"[{string.Join(", ", items)}]";
            }
            default:
                return value.ToString() ?? "null";
        }
    }

    private static void WriteLine(string? label, string body)
        => Console.WriteLine(label is null ? body : $"{label}: {body}");

    private static IEnumerable<(int[] Indices, object? Value)> Enumerate(Array array)
    {
        var indices = new int[array.Rank];
        var lengths = new int[array.Rank];
        for (int d = 0; d < array.Rank; d++) lengths[d] = array.GetLength(d);

        long total = array.LongLength;
        for (long i = 0; i < total; i++)
        {
            yield return ((int[])indices.Clone(), array.GetValue(indices));

            for (int d = array.Rank - 1; d >= 0; d--)
            {
                if (++indices[d] < lengths[d]) break;
                indices[d] = 0;
            }
        }
    }
}
