namespace CsExamples.Shape.ADT;

public static class ShapeFunctions
{
   extension(Shape shape)
   {
      public void DrawOutline()
      {
         Console.WriteLine("Drawing Outline of " + shape.ToDrawing());
      }

      public void DrawFilled()
      {
         Console.WriteLine("Drawing Filled " + shape.ToDrawing());
      }

      public string ToDrawing() =>
         shape switch
         {
            Shape.Square square =>
               $"Square (s={square.Side}, Area={shape.Area():F2}) 🟥",
            
            Shape.Circle(var radius) =>
               $"Circle (r={radius}, Area={shape.Area():F2}) 🔴",
            
            Shape.Rectangle
               {
                  Height: var height,
                  Width: var width
               } => 
               $"Rectangle (w={width}, h={height}, Area={shape.Area():F2}",
           
            _ =>
               throw new NotImplementedException()
         };

      public double Area() =>
         shape switch
         {
            Shape.Square square =>
               square.Side * 2,
         
            Shape.Circle (var radius) =>
               Math.PI * radius.Pow(2),
         
            Shape.Rectangle
            {
               Height: var height,
               Width: var width
            } => height * width,

            _ =>
               throw new NotImplementedException()
         };
   }
}