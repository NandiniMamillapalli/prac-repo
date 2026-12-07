using System;
using System.Collections.Generic;

public static class SearchAlgo
{
    public static int LinearSearch<T>(IReadOnlyList<T> values, T target)
        where T : IEquatable<T>
    {
        if (values == null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        for (int index = 0; index < values.Count; index++)
        {
            if (values[index].Equals(target))
            {
                return index;
            }
        }

        return -1;
    }

    public static int LinearSearch(int[] values, int target)
    {
        if (values == null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        for (int index = 0; index < values.Length; index++)
        {
            if (values[index] == target)
            {
                return index;
            }
        }

        return -1;
    }
}