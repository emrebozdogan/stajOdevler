namespace alan_cevre_hesaplayici;

public class Square(double side) : IShape
{

  readonly double side = side;

  public double CalculateArea()
  {
    return side * side;
  }

  public double CalculatePerimeter()
  {
    return side * 4;
  }
}