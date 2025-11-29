namespace CsExamples.Shape.Abstract;

public record FilledCircle(double Radius) : IShape
{
    public double Area => Math.PI * Radius * Radius;
    public void Draw() =>
        Console.WriteLine($"Drawing Filled Circle (r={Radius}, Area={Area:F2}) 🔴");
}

public record FilledSquare(double Side) : IShape
{
    public double Area => Side * Side;
    public void Draw() => 
        Console.WriteLine($"Drawing Filled Square (s={Side}, Area={Area:F2}) 🟥");
}

public record FilledRectangle(double Width, double Height) : IShape
{
    public double Area => Width * Height;
    public void Draw() => 
        Console.WriteLine($"Drawing Filled Rectangle (w={Width}, h={Height}, Area={Area:F2}) ▬");
}

public class FilledShapeFactory : IShapeFactory
{
    public IShape CreateCircle(double radius) =>
        new FilledCircle(radius);
    
    public IShape CreateSquare(double side) => 
        new FilledSquare(side);
    
    public IShape CreateRectangle(double width, double height) => 
        new FilledRectangle(width, height);
}