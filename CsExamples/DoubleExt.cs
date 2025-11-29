namespace CsExamples;

public static class DoubleExt
{
   extension(double value)
   {
      public double Pow(double power) =>
         Math.Pow(value, power);
   }
}