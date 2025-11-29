namespace CsExamples.Shape.ADT;

public abstract record Shape
{
   private Shape() {}
   public sealed record Circle(double Radius) : Shape;
   public sealed record Rectangle(double Width, double Height) : Shape;
   public sealed record Square(double Side) : Shape;
}
