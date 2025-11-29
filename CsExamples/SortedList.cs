using System.Collections.Immutable;

namespace CsExamples;

public class SortedList<T>(
   ImmutableList<T> value,
   IComparer<T>? comparer = null
)
   where T : IComparable<T>
{
   private readonly IComparer<T> _comparer =
      comparer ?? Comparer<T>.Default;

   public ImmutableList<T> Value =>
      value.Sort(_comparer);
}

public static class SortedListExt
{
   extension<T>(ImmutableList<T> value) where T : IComparable<T>
   {
      public SortedList<T> Sorted() =>
         new(value);

      public SortedList<T> SortedWith(Comparison<T> comparison) =>
         new(value, Comparer<T>.Create(comparison));
   }
}