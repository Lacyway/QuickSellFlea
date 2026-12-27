using Il2CppInterop.Runtime.InteropTypes;

namespace QuickSellFlea.Utils;

internal static class Il2CppUtils
{
    /// <summary>
    /// Enumerates an IL2CPP collection as a managed one
    /// </summary>
    public static IEnumerable<T> AsManaged<T>(this Il2CppSystem.Collections.Generic.IEnumerable<T> source)
    {
        var enumerator = source.GetEnumerator();
        var baseEnumerator = enumerator.Cast<Il2CppSystem.Collections.IEnumerator>();
        while (baseEnumerator.MoveNext())
        {
            yield return enumerator.Current;
        }
    }

    /// <summary>
    /// The same IL2CPP object can have several managed wrappers, so references can't be compared
    /// </summary>
    public static bool IsSame(this Il2CppObjectBase first, Il2CppObjectBase second)
    {
        return first?.Pointer == second?.Pointer;
    }
}
