public class Test
{
    public static void Main()
    {
        var solution = new Solution();

        // Paste LeetCode's input block and the expected block; RunRaw parses each line as JSON
        // using the generic types (here: int[] argument -> long result).
        // Leading [] runs all cases; e.g. [0, 2] would run only cases 0 and 2.
        Utils.RunRaw<int[], long>([],
            """
            [1,4,6,8]
            [1]
            [4,15,2,10,6]
            [4,15,2,10,6,10000]
            """,
            """
            36
            1000000005
            115
            115
            """,
            solution.Func);
    }
}
