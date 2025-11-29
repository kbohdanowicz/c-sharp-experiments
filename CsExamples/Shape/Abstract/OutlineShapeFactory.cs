namespace CsExamples.Shape.Abstract;

public record OutlineCircle(double Radius) : IShape
{
    public double Area => Math.PI * Radius * Radius;
    public void Draw() => 
        Console.WriteLine($"Drawing Outline Circle (r={Radius}, Area={Area:F2}) ⭕");
}

public record OutlineSquare(double Side) : IShape
{
    public double Area => Side * Side;
    public void Draw() =>
        Console.WriteLine($"Drawing Outline Square (s={Side}, Area={Area:F2}) ⬜");
}

public record OutlineRectangle(double Width, double Height) : IShape
{
    public double Area => Width * Height;
    public void Draw() => 
        Console.WriteLine($"Drawing Outline Rectangle (w={Width}, h={Height}, Area={Area:F2}) ▭");
}

public class OutlineShapeFactory : IShapeFactory
{
    public IShape CreateCircle(double radius) =>
        new OutlineCircle(radius);
    
    public IShape CreateSquare(double side) =>
        new OutlineSquare(side);
    
    public IShape CreateRectangle(double width, double height) => 
        new OutlineRectangle(width, height);
}