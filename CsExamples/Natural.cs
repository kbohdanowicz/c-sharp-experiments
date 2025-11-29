namespace CsExamples;

public record Natural
{
   public int Value { get; }

   private Natural(int value)
   {
      Value = value;
   }

   public static Natural? Create(int value) =>
      value >= 0 ? new Natural(value) : null;

   public override string ToString() =>
      Value.ToString();
}

public static class PositiveExt
{
   extension(int value)
   {
      public Natural? ToNatural() =>
         Natural.Create(value);
   }
   
   // public static Natural? ToNatural(this int value) =>
   //    Natural.Create(value);
}
