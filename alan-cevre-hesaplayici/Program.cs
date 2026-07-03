using alan_cevre_hesaplayici;

Console.WriteLine("Welcom to the area and perimeter calculator!");

bool isProgramRunning = true;

while (isProgramRunning)
{
  string startingInput = InputHelper.GetValidMenuOption("For calculate -> Enter 1\nFor exit -> Enter 0", "1", "0");

  switch (startingInput)
  {
    case "1":

      string calculateOption = InputHelper.GetValidMenuOption("For area -> 1\nFor Perimeter -> 2", "1", "2");

      string shapeToCalculate = InputHelper.GetValidMenuOption("Triangle -> 1\nSquare -> 2\nRectangle -> 3\nCircle -> 4\n", "1", "2", "3", "4");

      IShape? shape = null;

      switch (shapeToCalculate)
      {
        case "1":
          string triangleType = InputHelper.GetValidMenuOption("For Equilateral Triangle -> 1\nFor Isosceles Triangle -> 2\nFor Scalene Triangle -> 3", "1", "2", "3");
          double triangleHeight = 0;

          switch (triangleType)
          {
            case "1":
              double equiletarelTriangleSide = InputHelper.GetValidDouble("Enter length of a side for equilateral triangle:");

              if (calculateOption == "1")
              {
                triangleHeight = InputHelper.GetValidDouble("Enter height for equilateral triangle:");
              }

              shape = new Triangle(equiletarelTriangleSide, triangleHeight);

              break;
            case "2":
              double isoscelesTriangleSideA = InputHelper.GetValidDouble("Enter the equal side length for isosceles triangle:");
              double isoscelesTriangleSideB = InputHelper.GetValidDouble("Enter the different side length for isosceles triangle:");

              if (calculateOption == "1")
              {
                triangleHeight = InputHelper.GetValidDouble("Enter height for isosceles triangle:");
              }

              shape = new Triangle(isoscelesTriangleSideA, isoscelesTriangleSideB, triangleHeight);

              break;
            case "3":
              double scaleneTriangleSideA = InputHelper.GetValidDouble("Enter the first length for scalene triangle:");
              double scaleneTriangleSideB = InputHelper.GetValidDouble("Enter the second length for scalene triangle:");
              double scaleneTriangleSideC = InputHelper.GetValidDouble("Enter the third length (this will be base side) for scalene triangle:");

              if (calculateOption == "1")
              {
                triangleHeight = InputHelper.GetValidDouble("Enter height for scalene triangle:");
              }

              shape = new Triangle(scaleneTriangleSideA, scaleneTriangleSideB, scaleneTriangleSideC, triangleHeight);

              break;
          }
          break;
        case "2":
          double squareSide = InputHelper.GetValidDouble("Enter the length of a side for square:");
          shape = new Square(squareSide);
          break;
        case "3":
          double rectangleLongSide = InputHelper.GetValidDouble("Enter the length of long side for rectangle:");
          double rectangleShortSide = InputHelper.GetValidDouble("Enter the length of short side for rectangle:");
          shape = new Rectangle(rectangleLongSide, rectangleShortSide);
          break;
        case "4":
          double radius = InputHelper.GetValidDouble("Enter a radius for circle:");
          shape = new Circle(radius);
          break;
      }

      if (calculateOption == "1")
      {
        Console.WriteLine($"Area: {shape!.CalculateArea()}");
      }
      else if (calculateOption == "2")
      {
        Console.WriteLine($"Perimeter: {shape!.CalculatePerimeter()}");
      }
      break;
    case "0":
      Console.WriteLine("Exiting program...");
      isProgramRunning = false;
      break;
  }
}


