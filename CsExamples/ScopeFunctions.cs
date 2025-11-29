namespace CsExamples;

public static class ScopeFunctions
{
   extension<T>(T self)
   {
      // Let: Transformation (returns the result)
      public R Let<R>(Func<T, R> block) =>
         block(self);

      // Also/Apply: Side effect/Object configuration (returns the object)
      public T Also(Action<T> block)
      {
         block(self);
         return self;
      }
   }
}
