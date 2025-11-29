namespace CsExamples.Shape.Abstract;

public interface IShape
{
    double Area { get; }
    void Draw();
}

public interface IShapeFactory
{
    IShape CreateSquare(double side);
    IShape CreateCircle(double radius);
    IShape CreateRectangle(double width, double height);
}