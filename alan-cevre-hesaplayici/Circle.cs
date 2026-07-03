namespace alan_cevre_hesaplayici;

public class Circle : IShape
{

  readonly double radius;
  const double pi = Math.PI;

  public Circle(double radius)
  {
    this.radius = radius;
  }


  public double CalculateArea()
  {
    return pi * Math.Pow(radius, 2);
  }

  public double CalculatePerimeter()
  {
    return 2 * pi * radius;
  }
}