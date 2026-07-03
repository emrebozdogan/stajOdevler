namespace alan_cevre_hesaplayici;

public class Rectangle(double longSide, double shortSide) : IShape
{

  readonly double longSide = longSide;
  readonly double shortSide = shortSide;

  public double CalculateArea()
  {
    return longSide * shortSide;
  }

  public double CalculatePerimeter()
  {
    return (longSide + shortSide) * 2;
  }
}