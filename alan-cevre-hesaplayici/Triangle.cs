namespace alan_cevre_hesaplayici;

public class Triangle : IShape
{
  readonly double sideA;
  readonly double sideB;
  readonly double sideC;
  readonly double height;

  public Triangle(double side, double height)
  {
    sideA = side;
    sideB = side;
    sideC = side;
    this.height = height;
  }

  public Triangle(double equalSide, double diffSide, double height)
  {
    sideA = equalSide;
    sideB = equalSide;
    sideC = diffSide;
    this.height = height;
  }

  public Triangle(double sideA, double sideB, double sideC, double height)
  {
    this.sideA = sideA;
    this.sideB = sideB;
    this.sideC = sideC;
    this.height = height;
  }

  public double CalculateArea()
  {
    return (sideC * height) / 2;
  }

  public double CalculatePerimeter()
  {
    return sideA + sideB + sideC;
  }
}