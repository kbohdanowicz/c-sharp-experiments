using System.Collections.Immutable;

namespace CsExamples;

public static class ListExt
{
   extension<T>(ImmutableList<T> value)
   {
      public string JoinToString() =>
         "[" + string.Join(", ", value) + "]";
   }
}