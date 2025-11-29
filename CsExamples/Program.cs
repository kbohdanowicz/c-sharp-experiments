using System.Collections.Immutable;
using CsExamples;
using CsExamples.Shape.Abstract;
using CsExamples.Shape.ADT;

void NaturalExample()
{
   var nat = 1.ToNatural()!;
   var scoreA = new Score(nat);

   var scoreB = Score(1);

   Console.WriteLine(scoreA);
   Console.WriteLine(scoreB);
   Console.WriteLine(scoreA == scoreB);

   Score Score(int value) =>
      new(value.ToNatural()!);
}

void SortedExample()
{
   var numbers = ImmutableList.Create(2, 1, 3, 7);
   var sorted1 = numbers.Sorted();
   var sorted2 =
      numbers.SortedWith((prev, curr) =>
         curr.CompareTo(prev)
      );
}

void ScopeFunctionsExample()
{
   1.Let(it => it + 1); // => 2

   1.Also(Console.WriteLine);
}

void QueryExample()
{
   var query =
      from number in ImmutableList.Create(1, 2, 3)
      where number % 2 == 0
      select number;

   var result =
      query
         .ToImmutableList()
         .Sort()
         .JoinToString();

   Console.WriteLine(result);
}

void AlgebraicDataTypeExample()
{
   new Shape.Circle(12.0).DrawFilled();
}

void AbstractFactoryExample()
{
   new FilledShapeFactory()
      .CreateCircle(12.0)
      .Draw();
}